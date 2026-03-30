using iLogosEditor.Core;
using iLogosEditor.HitboxEditor.Utils;
using JetBrains.Annotations;
using Spine.Unity;
using Spine.Unity.Editor;
using UniRx;
using UnityEditor;
using UnityEngine;


namespace iLogosEditor.HitboxEditor.Components
{
    [UsedImplicitly]
    class SceneViewComponent : ComponentNode<SceneViewComponent.Input>
    {
        public struct Input
        {
            public SkeletonDataAsset SkeletonDataAsset;
            public ReactiveProperty<Spine.Animation> Animation;
        }

        private static readonly Color BackgroundColor = new Color(0.6f, 0.6f, 0.6f, 1f);

        private readonly CompositeDisposable _disposables = new CompositeDisposable();
        private readonly PreviewRenderUtility _previewRenderUtility;
        private readonly GameObject _gameObject;
        private readonly SkeletonAnimation _skeletonAnimation;
        private readonly Camera _camera;
        private readonly HitboxEditorContext _context = new HitboxEditorContext();

        private Rect? _lastRect;
        private Texture2D _chessTexture;
        private bool _isDragging;

        public SceneViewComponent(Input props) : base(props)
        {
            _previewRenderUtility = new PreviewRenderUtility(true);
            _disposables.Add(Disposable.CreateWithState(_previewRenderUtility, utility => utility.Cleanup()));

            _gameObject = ProduceSkeletonGameObject(props.SkeletonDataAsset);
            _skeletonAnimation = _gameObject.GetComponent<SkeletonAnimation>();
            _camera = ProduceCamera();

            _context.NormalizedTime.SubscribeWithState(_skeletonAnimation, (t, skeletonAnimation) =>
            {
                var track = skeletonAnimation.AnimationState.GetCurrent(0);

                if (track != null)
                {
                    float duration = track.Animation?.Duration ?? 0f;
                    track.TrackTime = Mathf.Lerp(0, duration, t);
                }

                skeletonAnimation.LateUpdate();
            }).AddTo(_disposables);

            props.Animation.SubscribeWithState(_skeletonAnimation, (selectedAnimation, skeletonAnimation) =>
            {
                skeletonAnimation.AnimationState.ClearTrack(0);
                if (selectedAnimation != null)
                {
                    skeletonAnimation.skeleton.SetToSetupPose();
                    skeletonAnimation.AnimationState.SetAnimation(0, selectedAnimation, true);
                }

                skeletonAnimation.loop = true;

                _context.NormalizedTime.Value = 0;
            }).AddTo(_disposables);
        }

        private GameObject ProduceSkeletonGameObject(SkeletonDataAsset skeletonDataAsset)
        {
            var skeletonAnimation = EditorInstantiation.InstantiateSkeletonAnimation
            (
                skeletonDataAsset,
                useObjectFactory: false
            );

            var obj = skeletonAnimation.gameObject;
            obj.hideFlags = HideFlags.HideAndDontSave;
            skeletonAnimation.initialSkinName = "";
            skeletonAnimation.LateUpdate();
            _previewRenderUtility.AddSingleGO(obj);

            return obj;
        }

        private Camera ProduceCamera()
        {
            var cam = _previewRenderUtility.camera;

            cam.clearFlags = CameraClearFlags.Nothing;
            cam.orthographic = true;
            cam.orthographicSize = 3;
            cam.nearClipPlane = -100f;
            cam.farClipPlane = 100f;
            cam.useOcclusionCulling = false;
            cam.enabled = false;

            return cam;
        }

        protected override void OnUpdate(float deltaTime)
        {
            if (!_context.IsPlaying.Value) return;

            var track = _skeletonAnimation.AnimationState.GetCurrent(0);
            var duration = track.Animation.Duration;

            var dt = deltaTime / duration * _context.TimeScale.Value;
            _context.NormalizedTime.Value = Mathf.Repeat(_context.NormalizedTime.Value + dt, 1f);
        }

        private void DrawHitboxesHandles()
        {
            Color hitboxFillColor = new Color(1, 0, 0, 0.25f);

            for (var index = 0; index < _context.Records.Count; index++)
            {
                var record = _context.Records[index];

                bool selected = index == _context.SelectedIndex.Value;
                bool visible = record.FromTime <= _context.NormalizedTime.Value && _context.NormalizedTime.Value <= record.ToTime;

                var center = record.Data.Center;
                var size = record.Data.Size;

                // create rect
                var rect = new Rect(center.x - size.x / 2, center.y - size.y / 2, size.x, size.y);

                if (!visible)
                {
                    var closestColor = new Color
                    (
                        hitboxFillColor.r / 2f,
                        hitboxFillColor.g / 2f,
                        hitboxFillColor.b / 2f,
                        hitboxFillColor.a / 2f
                    );

                    var farthestColor = new Color(0, 0, 0, 0.05f);

                    Color color;

                    if (_context.NormalizedTime.Value < record.FromTime)
                    {
                        var t = Mathf.InverseLerp(record.FromTime, 0, _context.NormalizedTime.Value);
                        color = Color.Lerp(closestColor, farthestColor, t);
                    }
                    else
                    {
                        var t = Mathf.InverseLerp(record.ToTime, 1, _context.NormalizedTime.Value);
                        color = Color.Lerp(closestColor, farthestColor, t);
                    }

                    Handles.DrawSolidRectangleWithOutline(rect, color, Color.black);

                    continue;
                }

                Handles.DrawSolidRectangleWithOutline(rect, hitboxFillColor, selected ? Color.yellow : Color.white);

                if (!selected)
                {
                    var buttonSize = Mathf.Min(size.x, size.y) * 0.5f * 0.8f;
                    if (Handles.Button
                        (
                            new Vector3(center.x, center.y, 0),
                            Quaternion.identity,
                            buttonSize,
                            buttonSize,
                            Handles.ConeHandleCap
                        ))
                    {
                        _context.SelectHitbox(index);
                    }
                }
                else
                {
                    var newPosition = (Vector3) center;
                    var newSize = (Vector3) size;

                    Handles.TransformHandle(ref newPosition, Quaternion.identity, ref newSize);
                    var positionChanged = Mathf.Abs(center.sqrMagnitude - newPosition.sqrMagnitude) > Mathf.Epsilon;
                    var sizeChanged = Mathf.Abs(size.sqrMagnitude - newSize.sqrMagnitude) > Mathf.Epsilon;
                    if (positionChanged || sizeChanged)
                    {
                        newSize.x = Mathf.Abs(newSize.x);
                        newSize.y = Mathf.Abs(newSize.y);

                        record.Data = new Hitbox
                        {
                            Center = newPosition,
                            Size = newSize
                        };
                        _context.Records[index] = record;
                    }
                }
            }
        }


        protected override void OnRender()
        {
            if (HandleKeyboardEvents()) return;

            RenderToolbarComponent();

            var componentRect = FilterAvailableRect(MoreLayoutUtils.ReserveAllAvailableRect());
            // var canvasRect = MoreRectUtils.SquareRectByMinSide(componentRect);
            var canvasRect = componentRect;

            EditorGUI.DrawRect(componentRect, BackgroundColor);

            DrawCanvas(canvasRect);

            RenderTimelineComponent(componentRect);

            EditorGUIUtility.AddCursorRect(canvasRect, MouseCursor.Pan);

            HandleMouseEvents(canvasRect);
        }

        private void HandleMouseEvents(Rect canvasRect)
        {
            var used = HandleMouseScroll(canvasRect);
            used |= HandleMouseDrag(canvasRect);

            if (used) Event.current.Use();
        }

        private bool HandleMouseScroll(Rect canvasRect)
        {
            if (Event.current.type != EventType.ScrollWheel) return false;

            const float zoomSpeed = 0.1f;
            var bounds = GetTargetBounds();

            float minSize = Mathf.Min(bounds.size.x, bounds.size.y) / 4f;
            float maxSize = Mathf.Max(bounds.size.x, bounds.size.y) * 2f;

            var zoomDelta = Event.current.delta.y * zoomSpeed;
            var cameraSize = _camera.orthographicSize + zoomDelta;
            _camera.orthographicSize = Mathf.Clamp(cameraSize, minSize, maxSize);

            if (cameraSize > minSize && cameraSize < maxSize)
            {
                var worldPoint = RectPointToWorld(canvasRect, Event.current.mousePosition);
                var cameraPosition = _camera.transform.position;

                var movementPower = Vector3.Distance(cameraPosition, worldPoint) / _camera.orthographicSize;

                _camera.transform.position = Vector3.MoveTowards(cameraPosition, worldPoint, -zoomDelta * movementPower);
            }

            return true;
        }

        private bool HandleMouseDrag(Rect previewRect)
        {
            if (!Event.current.isMouse) return false;

            if (Event.current.type == EventType.MouseDown && previewRect.Contains(Event.current.mousePosition))
            {
                _isDragging = true;
            }

            if (_isDragging && Event.current.type == EventType.MouseUp)
            {
                _isDragging = false;
                return false;
            }

            if (!_isDragging) return false;

            var current = RectPointToWorld(previewRect, Event.current.mousePosition);
            var previous = RectPointToWorld(previewRect, Event.current.mousePosition - Event.current.delta);
            var movement = (current - previous);

            _camera.transform.position -= (Vector3) movement;

            return true;
        }

        private void RenderTimelineComponent(Rect rect)
        {
            RenderComponent<TimelineComponent, TimelineComponent.Input>
            (
                new TimelineComponent.Input
                {
                    Context = _context,
                    Animation = Props.Animation,
                    Rect = rect,
                }
            );
        }

        private void RenderToolbarComponent()
        {
            RenderComponent<HitboxesToolbarComponent, HitboxesToolbarComponent.Input>
            (
                new HitboxesToolbarComponent.Input
                {
                    Camera = _camera,
                    Context = _context,
                    SkeletonGameObject = _gameObject
                }
            );
        }

        private Rect FilterAvailableRect(Rect rect)
        {
            if (rect.width < 2 && _lastRect.HasValue)
            {
                rect = _lastRect.Value;
            }

            if (rect.width > 2)
            {
                _lastRect = rect;
            }

            return rect;
        }


        Bounds GetTargetBounds()
        {
            return _gameObject.GetComponent<Renderer>().bounds;
        }

        Vector2 RectPointToWorld(Rect rect, Vector2 gui)
        {
            var normalized = Rect.PointToNormalized(rect, gui);
            normalized.y = 1 - normalized.y;
            var viewport = normalized;

            return _camera.ViewportToWorldPoint(viewport);
        }

        private void DrawChessBackground(Rect canvasRect)
        {
            if (_chessTexture == null)
            {
                var a = new Color(0.87f, 0.87f, 0.87f);
                var b = new Color(0.73f, 0.73f, 0.73f);

                _chessTexture = new Texture2D(2, 2);
                _chessTexture.SetPixels(new[] {a, b, b, a});
                _chessTexture.filterMode = FilterMode.Point;
                _chessTexture.Apply();
            }

            var pos = _camera.transform.position;
            var size = _camera.orthographicSize;

            var aspect = canvasRect.width / canvasRect.height;

            var width = size * aspect;
            var texCoords = new Rect
            (
                pos.x / 2f - width / 2f + 0.25f,
                pos.y / 2f - size / 2f + 0.25f,
                width,
                size
            );

            GUI.DrawTextureWithTexCoords(canvasRect, _chessTexture, texCoords);
        }

        private void DrawCanvas(Rect canvasRect)
        {
            DrawChessBackground(canvasRect);

            Handles.SetCamera(canvasRect, _camera);
            Handles.DrawCamera(canvasRect, _camera);

            DrawHitboxesHandles();
        }

        private bool HandleKeyboardEvents()
        {
            if (Event.current.type == EventType.KeyDown &&
                Event.current.keyCode == KeyCode.Delete)
            {
                Event.current.Use();

                _context.DeleteCurrentHitbox();
                return true;
            }

            return false;
        }

        protected override void OnDispose()
        {
            _context.Dispose();
            _disposables.Dispose();
        }
    }
}