using System.Collections.Generic;
using System.IO;
using iLogosEditor.Core;
using JetBrains.Annotations;
using Unity.Plastic.Newtonsoft.Json;
using UnityEditor;
using UnityEngine;

namespace iLogosEditor.HitboxEditor.Components
{
    [UsedImplicitly]
    public class HitboxesToolbarComponent : ComponentNode<HitboxesToolbarComponent.Input>
    {
        public struct Input
        {
            public HitboxEditorContext Context;
            public Camera Camera;
            public GameObject SkeletonGameObject;
        }

        private readonly HitboxEditorContext _context;

        public HitboxesToolbarComponent(Input props) : base(props)
        {
            _context = props.Context;
        }

        protected override void OnRender()
        {
            GUILayout.BeginHorizontal();

            GUILayout.BeginHorizontal(GUILayout.MaxWidth(128));

            if (GUILayout.Button("+"))
            {
                _context.AddNewHitbox(Props.Camera.transform.position);
            }

            var old = GUI.enabled;

            var anyHitboxSelected =
                _context.SelectedIndex.Value != -1 && _context.SelectedIndex.Value < _context.Records.Count;
            GUI.enabled = anyHitboxSelected;

            if (GUILayout.Button("-"))
            {
                _context.DeleteCurrentHitbox();
            }

            GUI.enabled = old;

            GUILayout.EndHorizontal();

            if (GUILayout.Button("Center Camera", GUILayout.ExpandWidth(false)))
            {
                CenterCameraPositionAndSize();
            }

            if (GUILayout.Button("Clear all"))
            {
                if (EditorUtility.DisplayDialog("Clear all", "Are you sure you want to clear all hitboxes?", "Yes", "No"))
                {
                    ClearAllHitboxes();
                }
            }

            if (GUILayout.Button("Load from file"))
            {
                var path = EditorUtility.OpenFilePanel("Load hitbox file", "", "json");
                if (path.Length != 0)
                {
                    LoadHitboxesFromFile(path);
                }
            }

            if (GUILayout.Button("Save to file"))
            {
                var path = EditorUtility.SaveFilePanel("Save hitbox file", "", "", "json");
                if (path.Length != 0)
                {
                    SaveHitboxesToFile(path);
                }
            }

            GUILayout.FlexibleSpace();

            _context.IsPlaying.Value = GUILayout.Toggle(_context.IsPlaying.Value, "Play");
            _context.TimeScale.Value =
                EditorGUILayout.Slider("TimeScale:", _context.TimeScale.Value, 0.01f, 2f, GUILayout.MinWidth(256));


            GUILayout.EndHorizontal();
        }

        private void CenterCameraPositionAndSize()
        {
            var bounds = Props.SkeletonGameObject.GetComponent<Renderer>().bounds;

            Props.Camera.transform.position = bounds.center;
            Props.Camera.orthographicSize = Mathf.Max(bounds.size.y, bounds.size.x) / 2f * 1.5f;
        }

        private void SaveHitboxesToFile(string path)
        {
            var json = JsonConvert.SerializeObject(_context.Records, Formatting.Indented, new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            });

            File.WriteAllText(path, json);
        }

        private void LoadHitboxesFromFile(string path)
        {
            var json = File.ReadAllText(path);

            var records = JsonConvert.DeserializeObject<List<HitboxRecord>>(json, new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            });

            _context.Records.Clear();
            if (records != null) _context.Records.AddRange(records);
            _context.SelectHitbox(-1);
        }

        private void ClearAllHitboxes()
        {
            _context.Records.Clear();
            _context.SelectHitbox(-1);
        }
    }
}