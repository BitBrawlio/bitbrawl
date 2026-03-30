using iLogosEditor.Core;
using iLogosEditor.HitboxEditor.Components;
using UnityEditor;
using UnityEngine;

namespace iLogosEditor.HitboxEditor
{
    public class HitboxEditorWindow : EditorWindow
    {
        [MenuItem("Hitbox/Hitbox Editor")]
        static void Init()
        {
            var window = GetWindow<HitboxEditorWindow>();
            window.Show();
        }

        private IComponentIMGUI _component;

        private void OnEnable()
        {
            _component = new HitboxEditorComponent(new NoneArgs());
        }

        private void OnDisable()
        {
            _component?.Dispose();
            _component = null;
        }

        private void OnGUI()
        {
            _component?.Render();
        }

        private void Update()
        {
            Repaint();
            _component?.Update(Time.deltaTime);
        }
    }
}