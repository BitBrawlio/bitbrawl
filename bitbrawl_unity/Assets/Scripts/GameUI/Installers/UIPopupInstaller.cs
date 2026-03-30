using System;
using System.Collections.Generic;
using GameUI.Base;
using UnityEngine;
using Zenject;

namespace GameUI.Installers
{
    [CreateAssetMenu(menuName = "Installers/UIPopupInstaller")]
    public class UIPopupInstaller : ScriptableObjectInstaller
    {
        [SerializeField]
        public GameObject[] _popups;

        public override void InstallBindings()
        {
            var monoViewPopup = new DynamicMonoViewPopups(_popups);

            Container.Bind<DynamicMonoViewPopups>().FromInstance(monoViewPopup).AsSingle();
            Container.Bind<PopupsFactory>().FromNew().AsSingle();
        }
    }

    public struct DynamicMonoViewPopups
    {
        public Dictionary<Type, GameObject> Popups { get; }

        public DynamicMonoViewPopups(params GameObject[] popupObject)
        {
            Popups = new Dictionary<Type, GameObject>();

            foreach (var gameObject in popupObject)
                if (gameObject.TryGetComponent(out IPopup iPopup))
                {
                    Popups.TryAdd(iPopup.GetType(), gameObject);
                }
                else
                {
                    Debug.LogWarning($"Object {gameObject.name} doesnt inherit IPopup!");
                }
        }
    }
}