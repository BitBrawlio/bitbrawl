using iLogosEditor.Core;
using Spine.Unity;
using UniRx;
using UnityEngine;

namespace iLogosEditor.HitboxEditor.Components
{
    public class HitboxEditorComponent : ComponentNode<NoneArgs>
    {
        private const string SceneViewControlName = "SceneView";

        private readonly ReactiveProperty<SkeletonDataAsset> _skeletonDataAsset = new ReactiveProperty<SkeletonDataAsset>();
        private readonly ReactiveProperty<Spine.Animation> _animation = new ReactiveProperty<Spine.Animation>();

        private readonly CompositeDisposable _disposables = new CompositeDisposable();

        public HitboxEditorComponent(NoneArgs props) : base(props)
        {
            _skeletonDataAsset.Subscribe(_ => _animation.Value = null).AddTo(_disposables); // reset animation when skeleton data asset changes
        }

        protected override void OnRender()
        {
            const int leftColumnWidth = 256;

            GUILayout.BeginHorizontal();

            RenderFoldableColumn(leftColumnWidth);

            RenderPreview();

            GUILayout.EndHorizontal();
        }

        private void RenderPreview()
        {
            GUI.SetNextControlName(SceneViewControlName);
            GUILayout.BeginVertical();

            RenderSceneView();

            GUILayout.EndVertical();

            var previewRect = GUILayoutUtility.GetLastRect();

            if (Event.current.isMouse && previewRect.Contains(Event.current.mousePosition))
            {
                GUI.FocusControl(SceneViewControlName);
            }
        }

        private void RenderSceneView()
        {
            if (_skeletonDataAsset.Value != null && _animation.Value != null)
            {
                RenderComponent<SceneViewComponent, SceneViewComponent.Input>(
                    new SceneViewComponent.Input
                    {
                        Animation = _animation,
                        SkeletonDataAsset = _skeletonDataAsset.Value
                    });
            }
        }

        private void RenderFoldableColumn(int leftColumnWidth)
        {
            RenderComponent<FoldableColumnComponent, FoldableColumnComponent.Input>(new FoldableColumnComponent.Input
            {
                MaxWidth = leftColumnWidth,
                InnerComponent = ComponentInfo.Create<SkeletonInspectorComponent, SkeletonInspectorComponent.Input>
                (
                    new SkeletonInspectorComponent.Input
                    {
                        Animation = _animation,
                        SkeletonDataAsset = _skeletonDataAsset
                    }
                )
            });
        }

        protected override void OnDispose()
        {
            _skeletonDataAsset.Dispose();
            _animation.Dispose();

            _disposables.Dispose();
        }
    }
}