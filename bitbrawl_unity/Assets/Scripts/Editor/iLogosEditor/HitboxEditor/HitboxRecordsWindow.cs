using UnityEditor;
using UnityEngine;

namespace iLogosEditor.HitboxEditor
{
    public class HitboxRecordsWindow : EditorWindow
    {
        private HitboxEditorContext _context;

        [MenuItem("Hitbox/Hitbox Records Window")]
        static void Init()
        {
            HitboxRecordsWindow window = (HitboxRecordsWindow) GetWindow(typeof(HitboxRecordsWindow));
            window.Show();
        }

        public void SetContext(HitboxEditorContext context)
        {
            _context = context;
        }

        private void OnGUI()
        {
            if (_context?.Records == null || _context.Records.Count == 0)
            {
                EditorGUILayout.LabelField("No records found");
                return;
            }

            _context.SelectedIndex.Value = Mathf.Clamp(_context.SelectedIndex.Value, 0, _context.Records.Count - 1);

            DrawNavigationBar();

            _context.Records[_context.SelectedIndex.Value] = DrawRecord(_context.Records[_context.SelectedIndex.Value]);
        }

        private void DrawNavigationBar()
        {
            GUILayout.BeginHorizontal();

            EditorGUI.BeginChangeCheck();

            if (GUILayout.Button("<"))
            {
                _context.SelectedIndex.Value--;
                if (_context.SelectedIndex.Value < 0)
                {
                    _context.SelectedIndex.Value = _context.Records.Count - 1;
                }
            }

            GUILayout.Label($"{_context.SelectedIndex.Value + 1}/{_context.Records.Count}");

            if (GUILayout.Button(">"))
            {
                _context.SelectedIndex.Value++;
                if (_context.SelectedIndex.Value >= _context.Records.Count)
                {
                    _context.SelectedIndex.Value = 0;
                }
            }

            if (EditorGUI.EndChangeCheck()) // set normalized time to selected record
            {
                var record = _context.Records[_context.SelectedIndex.Value];
                _context.NormalizedTime.Value = record.FromTime;
            }

            GUILayout.EndHorizontal();
        }

        private HitboxRecord DrawRecord(HitboxRecord record)
        {
            EditorGUILayout.MinMaxSlider(ref record.FromTime, ref record.ToTime, 0, 1);

            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("Set Start to current time"))
            {
                record.FromTime = _context.NormalizedTime.Value;
            }

            if (GUILayout.Button("Set End to current time"))
            {
                record.ToTime = _context.NormalizedTime.Value;
            }

            EditorGUILayout.EndHorizontal();

            record.Data.Center = EditorGUILayout.Vector2Field("Center", record.Data.Center);
            record.Data.Size = EditorGUILayout.Vector2Field("Size", record.Data.Size);

            return record;
        }
    }
}