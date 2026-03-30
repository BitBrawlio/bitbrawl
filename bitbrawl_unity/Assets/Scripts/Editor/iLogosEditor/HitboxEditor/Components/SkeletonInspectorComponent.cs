using iLogosEditor.Core;
using Spine.Unity;
using UniRx;
using UnityEditor;
using UnityEngine;

namespace iLogosEditor.HitboxEditor.Components
{
    public class SkeletonInspectorComponent : ComponentNode<SkeletonInspectorComponent.Input>
    {
        public struct Input
        {
            public ReactiveProperty<SkeletonDataAsset> SkeletonDataAsset;
            public ReactiveProperty<Spine.Animation> Animation;
        }

        private Vector2 _animationsScrollPosition;

        public SkeletonInspectorComponent(Input props) : base(props)
        {
        }

        protected override void OnRender()
        {
            ReactiveObjectField(Props.SkeletonDataAsset, false);

            if (Props.SkeletonDataAsset.Value != null)
            {
                DrawAnimationButtons();
            }
        }

        private void DrawAnimationButtons()
        {
            _animationsScrollPosition = GUILayout.BeginScrollView
            (
                _animationsScrollPosition,
                false,
                false,
                GUIStyle.none,
                GUI.skin.verticalScrollbar
            );

            foreach (var animation in Props.SkeletonDataAsset.Value.GetSkeletonData(false).Animations)
            {
                GUI.enabled = Props.Animation.Value != animation;

                if (GUILayout.Button(animation.Name))
                {
                    Props.Animation.Value = animation;
                }

                GUI.enabled = true;
            }

            GUILayout.EndScrollView();
        }

        private static void ReactiveObjectField<T>(IReactiveProperty<T> property, bool allowSceneObjects)
            where T : Object
        {
            property.Value = (T) EditorGUILayout.ObjectField(property.Value, typeof(T), allowSceneObjects);
        }
    }
}