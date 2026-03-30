using System;
using System.Collections.Generic;
using System.Linq;
using Cinemachine;
using Core.Audio;
using Core.Manager;
using MoreMountains.Feedbacks;
using Photon.Deterministic;
using Quantum;
using UnityEngine;
using Zenject;
namespace Gameplay.Game
{
    public class CameraController : MonoBehaviour, IInitializable, IDisposable
    {
        [Header("Targets")]
        [SerializeField] private CinemachineTargetGroup _targetGroup;
        [SerializeField] private CinemachineTargetGroup _targetGroupTeamA;
        [SerializeField] private CinemachineTargetGroup _targetGroupTeamB;
        
        [Header("References")]
        [SerializeField] private CinemachineVirtualCamera _virtualCamera;
        [SerializeField] private Transform _mapBoundsContainer;
        [SerializeField] private SoundClipAsset deathSFX;
        
        [Header("UI")]
        [SerializeField] private Transform vfxParent;
        [SerializeField] private RectTransform topLeftScreen;
        [SerializeField] private RectTransform bottomRightScreen;
        
        // Gets filled based on the Cinemachine TargetGroup
        private readonly List<EntityPrefab> _allTarget = new List<EntityPrefab>();
        private readonly List<Transform> _targets = new List<Transform>();
        private readonly List<Transform> _targetsOfTeamA = new List<Transform>();
        private readonly List<Transform> _targetsOfTeamB = new List<Transform>();
        
        private RuntimeConfig _config;
        private PolygonCollider2D _mapBounds;
        
        private MapSelector _mapSelector;
        private CinemachineConfiner _confiner;
        private CinemachineFramingTransposer _transposer;
        
        // Some KO effect logic
        List<string> tempDeathEntity = new List<string>();
        private float topLimit = 0;
        private float botLimit = 0;
        private float rightLimit = 0;
        private float leftLimit = 0;

        // To prevent 2 coroutines happening at the same time
        Coroutine pauseCinemachineCoroutine;

        // Feedback for KO
        private MMFeedbacks _feedback;
        
        // Optimise some logic by checking if current count is the player in session count to early exit
        private int targetCount = 4;
        
        // PUBLIC MEMBERS
        
        public void Dispose()
        {
            _mapSelector.OnMapChange -= OnMapChanged;
            
            _targetGroup.m_Targets = null;
            _targets.Clear();
            
            QuantumEvent.UnsubscribeListener(this);
        }
        
        public void Initialize()
        {
            _mapSelector.OnMapChange += OnMapChanged;
            
            QuantumEvent.Subscribe<EventGameEnd>(this, OnGameEnd);
            QuantumEvent.Subscribe<EventOnCharacterDead>(this, OnCharacterDead);
            QuantumEvent.Subscribe<EventOnCharacterRespawn>(this, OnCharacterRespawn);
            
            _transposer = _virtualCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
            _confiner = _virtualCamera.GetComponent<CinemachineConfiner>();
            
            var mmfHits = GameObject.FindGameObjectsWithTag("MMFDeath");
            foreach (GameObject mmfHit in mmfHits)
            {
                _feedback = mmfHit.GetComponent<MMFeedbacks>();
            }
        }
        
        public void SetPlayerCount(int playerCount)
        {
            targetCount = playerCount;
        }
        
        // PRIVATE MEMBERS
        
        [Inject]
        private void Construct(MapSelector mapSelector, RuntimeConfig config)
        {
            _mapSelector = mapSelector;
            _config = config;
        }

        #region Target related 
        
        public void AddTargetToTeamA(EntityView target)
        {
            _targetsOfTeamA.Add(target.transform);
            _targetGroupTeamA.m_Targets = _targetsOfTeamA.Select(t => new CinemachineTargetGroup.Target {
                radius = 0,
                weight = 1,
                target = t
            }).ToArray();
        }

        public void AddTargetToTeamB(EntityView target)
        {
            _targetsOfTeamB.Add(target.transform);
            _targetGroupTeamB.m_Targets = _targetsOfTeamB.Select(t => new CinemachineTargetGroup.Target {
                radius = 0,
                weight = 1,
                target = t
            }).ToArray();
        }

        public void AddTarget(EntityView target)
        {
            if (_allTarget.Count == targetCount)
                return;
            
            _targets.Add(target.transform);
            _allTarget.Add(new EntityPrefab() {
                entityView = target, transform = target.transform
            });

            if (_allTarget.Count == targetCount)
                SetTargets(_targets);
        }
        
        private void SetTargets(IList<Transform> targets)
        {
            _targetGroup.m_Targets = targets.Select(t => new CinemachineTargetGroup.Target {
                radius = 0,
                weight = 1,
                target = t
            }).ToArray();

            _virtualCamera.enabled = true;
        }
        
        #endregion

        #region Events
        
        private void OnMapChanged(int index)
        {
            // Get the information about the current level
            var levelsContainerAsset = UnityDB.FindAsset<LevelsContainerAsset>(_config.Levels.Id);
            var levelsContainer = levelsContainerAsset.Settings;
            var level = levelsContainer.Levels[index];
            
            _transposer.m_MaximumOrthoSize = level.MaxOrthoSize.AsFloat;
            
            var staticLoaderImageGameObject = GameObject.FindGameObjectsWithTag("StaticLoaderImage");
            foreach (GameObject staticLoader in staticLoaderImageGameObject)
            {
                staticLoader.GetComponent<UnityEngine.UI.Image>().enabled = false;
            }

            if (!ReferenceEquals(_mapBounds, null))
                Destroy(_mapBounds.gameObject);

            var mapObject = new GameObject(string.Empty, typeof(PolygonCollider2D));
            mapObject.transform.SetParent(_mapBoundsContainer);
            _mapBounds = mapObject.GetComponent<PolygonCollider2D>();

            _mapBounds.gameObject.name = $"{level.Name}Bounds";
            _confiner.m_BoundingShape2D = null;
            _confiner.m_BoundingShape2D = GetPolyFromBounds(level.MapBounds, _mapBounds);

            var mobileGameInputCanvas = GameObject.FindWithTag("MobileGameInputCanvas");
            if(mobileGameInputCanvas != null)
            {
                mobileGameInputCanvas.SetActive(true);
            }
        }
        
        private void OnCharacterDead(EventOnCharacterDead callback)
        {
            // Shake the camera 
            CameraShake();
            
            // Play the death sound if found
            IAudioManager[] audioManagers = FindObjectsOfType<MonoBehaviour>(true).OfType<IAudioManager>().ToArray();
            audioManagers[0]?.Play(deathSFX);
            
            foreach (var currentTarget in _allTarget)
            {
                if (currentTarget.entityView.EntityRef == callback.DeadEntity)
                {
                    if (tempDeathEntity.Contains(currentTarget.entityView.gameObject.name))
                        return;
                    
                    var deathVFX = ObjectPooling.ObjectPools.Instance.ActivateObject("death", currentTarget.transform, vfxParent);
                    deathVFX.transform.position = _confiner.m_BoundingShape2D.ClosestPoint(currentTarget.transform.position);
                    int closestPoint = 0;
                    float lowestValue = Mathf.Abs(rightLimit - deathVFX.transform.position.x);
                    float leftValue = Mathf.Abs(leftLimit - deathVFX.transform.position.x);
                   
                    if (leftValue < lowestValue)
                    {
                        closestPoint = 1;
                        lowestValue = leftValue;
                    }
                    float topValue = Mathf.Abs(topLimit - deathVFX.transform.position.y);
                    if (topValue < lowestValue)
                    {
                        closestPoint = 2;
                        lowestValue = topValue;
                    }
                    float botValue = Mathf.Abs(botLimit - deathVFX.transform.position.y);
                    if (botValue < lowestValue)
                    {
                        closestPoint = 3;
                    }
                    switch (closestPoint)
                    {
                        case 0:
                        {
                            deathVFX.transform.GetChild(0).eulerAngles = new Vector3(0, 0, 0);
                            deathVFX.transform.localPosition = new Vector3(bottomRightScreen.localPosition.x, deathVFX.transform.localPosition.y, deathVFX.transform.localPosition.z);
                            break;
                        }
                        case 1:
                        {
                            deathVFX.transform.GetChild(0).eulerAngles = new Vector3(0, 0, 180);
                            deathVFX.transform.localPosition = new Vector3(topLeftScreen.localPosition.x, deathVFX.transform.localPosition.y, deathVFX.transform.localPosition.z);
                            break;
                        }
                        case 2:
                        {
                            deathVFX.transform.GetChild(0).eulerAngles = new Vector3(0, 0, 90);
                            deathVFX.transform.localPosition = new Vector3(deathVFX.transform.localPosition.x, topLeftScreen.localPosition.y, deathVFX.transform.localPosition.z);
                            break;
                        }
                        case 3:
                        {
                            deathVFX.transform.GetChild(0).eulerAngles = new Vector3(0, 0, 270);
                            deathVFX.transform.localPosition = new Vector3(deathVFX.transform.localPosition.x, bottomRightScreen.localPosition.y, deathVFX.transform.localPosition.z);
                            break;
                        }
                    }

                    if (_targets.Remove(currentTarget.transform))
                    {
                        SetTargets(_targets);
                    }
                    
                    tempDeathEntity.Add(currentTarget.entityView.gameObject.name);
                   
                    break;
                }
            }
        }
        
        private void OnCharacterRespawn(EventOnCharacterRespawn callback)
        {
            for (var i = 0; i < _allTarget.Count; i++)
            {
                if (_allTarget[i].entityView.EntityRef == callback.RevivedEntity)
                {
                    if (!_targets.Contains(_allTarget[i].transform))
                    {
                        _targets.Add(_allTarget[i].transform);
                        SetTargets(_targets);
                    }
                    tempDeathEntity.Remove(_allTarget[i].entityView.gameObject.name);
                    break;
                }
            }
        }

        private void OnGameEnd(EventGameEnd callback)
        {
            _targetGroup.m_Targets = Array.Empty<CinemachineTargetGroup.Target>();
            _targets.Clear();
            _allTarget.Clear();
        }

        #endregion
        
        #region Helpers
        
        private PolygonCollider2D GetPolyFromBounds(FPBounds2 bounds, PolygonCollider2D poly)
        {
            var points = new Vector2[4];

            poly.offset = bounds.Center.ToUnityVector2();
            var extents = bounds.Extents.ToUnityVector2();

            for (var i = 0; i < points.Length; i++)
                switch (i)
                {
                    case 0:
                        points[0] = extents;
                        break;
                    case 1:
                        points[1] = new Vector2(-extents.x, extents.y);
                        break;
                    case 2:
                        points[2] = new Vector2(-extents.x, -extents.y);
                        break;
                    case 3:
                        points[3] = new Vector2(extents.x, -extents.y);
                        break;
                }

            poly.SetPath(0, points);

            for (var i = 0; i < poly.points.Length; i++)
            {
                if (poly.points[i].y > topLimit)
                {
                    topLimit = poly.points[i].y;
                }
                else if (poly.points[i].y < botLimit)
                {
                    botLimit = poly.points[i].y;
                }

                if (poly.points[i].x > rightLimit)
                {
                    rightLimit = poly.points[i].x;
                }
                else if (poly.points[i].x < leftLimit)
                {
                    leftLimit = poly.points[i].x;
                }
            }

            return poly;
        }
        
        private void CameraShake()
        {
            if (_feedback == null)
            {
                var mmfHits = GameObject.FindGameObjectsWithTag("MMFDeath");
                foreach (GameObject mmfHit in mmfHits)
                {
                    _feedback = mmfHit.GetComponent<MMFeedbacks>();
                }
            }

            if (_feedback != null)
            {
                _feedback.PlayFeedbacks();
            }
        }
        
        #endregion
        
        private class EntityPrefab
        {
            public EntityView entityView;
            public Transform transform;
        }
    }
}