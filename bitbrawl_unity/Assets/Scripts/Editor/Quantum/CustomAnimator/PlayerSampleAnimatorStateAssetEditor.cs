using System.Collections.Generic;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace QTA.Editor
{
    /// <summary>
    /// Editor for QTAnimator State Assets
    /// </summary>
    [CustomEditor(typeof(PlayerAnimatorStateAsset), true)]
    public class PlayerSampleAnimatorStateAssetEditor : OdinEditor
    {
        /// <summary>
        /// A dictionary of existing editors
        /// </summary>
        private readonly Dictionary<int, UnityEditor.Editor> _behaviourEditors = new();

        /// <summary>
        /// The current behaviour being focused on.
        /// </summary>
        private int _behaviourIndex = 0;

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            var container = target as PlayerAnimatorStateAsset;

            container.stateBehaviours ??= new List<CustomAnimatorBehaviourAsset>();

            foreach (var behaviourAsset in container.stateBehaviours)
            {
                if (ReferenceEquals(behaviourAsset, null))
                    continue;

                if (!_behaviourEditors.TryGetValue(behaviourAsset.GetInstanceID(), out var editor))
                {
                    editor = CreateEditor(behaviourAsset);
                    _behaviourEditors.Add(behaviourAsset.GetInstanceID(), editor);
                }

                if (ReferenceEquals(editor, null))
                {
                    continue;
                }

                //editor.DrawHeader();
                //editor.OnInspectorGUI();
            }
        }
    }
}