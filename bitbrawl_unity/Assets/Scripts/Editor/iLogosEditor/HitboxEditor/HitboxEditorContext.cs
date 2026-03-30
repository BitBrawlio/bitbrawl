using System;
using System.Collections.Generic;
using UniRx;
using UnityEditor;
using UnityEngine;

namespace iLogosEditor.HitboxEditor
{
    public class HitboxEditorContext : IDisposable
    {
        public ReactiveProperty<float> NormalizedTime { get; set; } = new ReactiveProperty<float>();
        public ReactiveProperty<int> SelectedIndex { get; } = new ReactiveProperty<int>(-1);
        public ReactiveProperty<float> TimeScale { get; } = new ReactiveProperty<float>(1);
        public ReactiveProperty<bool> IsPlaying { get; } = new ReactiveProperty<bool>(false);
        public List<HitboxRecord> Records { get; set; } = new List<HitboxRecord>();

        public void AddNewHitbox(Vector2 position)
        {
            Records.Add(new HitboxRecord
            {
                FromTime = NormalizedTime.Value,
                ToTime = Mathf.Clamp01(NormalizedTime.Value + 0.15f),
                Data = new Hitbox {Center = position, Size = new Vector2(1, 1)},
            });
            SelectHitbox(Records.Count - 1);
        }

        public void DeleteCurrentHitbox()
        {
            Records.RemoveAt(SelectedIndex.Value);
            SelectHitbox(-1);
        }
        
        
        public void SelectHitbox(int index)
        {
            SelectedIndex.Value = index;
            OpenRecordsWindow();
        }

        private void OpenRecordsWindow()
        {
            var recordsWindows = EditorWindow.GetWindow<HitboxRecordsWindow>();

            recordsWindows.SetContext(this);
            recordsWindows.Show();
        }
        
        public void Dispose()
        {
            SelectedIndex?.Dispose();
            TimeScale?.Dispose();
            IsPlaying?.Dispose();
            Records?.Clear();
            Records = null;
        }
    }
}