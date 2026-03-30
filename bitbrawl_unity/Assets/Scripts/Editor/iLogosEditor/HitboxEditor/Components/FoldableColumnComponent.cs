using System;
using iLogosEditor.Core;
using JetBrains.Annotations;
using UnityEngine;

namespace iLogosEditor.HitboxEditor.Components
{
    [UsedImplicitly]
    public class FoldableColumnComponent : ComponentNode<FoldableColumnComponent.Input>
    {
        public struct Input
        {
            public int MaxWidth;
            public ComponentInfo InnerComponent;
        }

        private bool _leftColumnFolded = false;

        public FoldableColumnComponent(Input props) : base(props)
        {
        }

        protected override void OnRender()
        {
            var options = _leftColumnFolded ? Array.Empty<GUILayoutOption>() : new[] {GUILayout.MaxWidth(Props.MaxWidth)};
            GUILayout.BeginVertical(GUI.skin.box, options);
            {
                _leftColumnFolded = DrawLeftColumnToggleButton(_leftColumnFolded);

                if (!_leftColumnFolded)
                {
                    RenderComponent(Props.InnerComponent);
                }
            }
            GUILayout.EndVertical();
        }

        private bool DrawLeftColumnToggleButton(bool toggled)
        {
            if (toggled)
            {
                if (GUILayout.Button(">", GUILayout.ExpandWidth(false)))
                {
                    toggled = false;
                }
            }
            else
            {
                GUILayout.BeginHorizontal();

                GUILayout.FlexibleSpace();
                if (GUILayout.Button("<"))
                {
                    toggled = true;
                }

                GUILayout.EndHorizontal();
            }

            return toggled;
        }
    }
}