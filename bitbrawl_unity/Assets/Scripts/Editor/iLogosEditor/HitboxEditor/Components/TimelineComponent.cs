using System.Collections.Generic;
using iLogosEditor.Core;
using iLogosEditor.HitboxEditor.Utils;
using JetBrains.Annotations;
using UniRx;
using UnityEditor;
using UnityEngine;

namespace iLogosEditor.HitboxEditor.Components
{
    [UsedImplicitly]
    public class TimelineComponent : ComponentNode<TimelineComponent.Input>
    {
        public struct Input
        {
            public HitboxEditorContext Context;
            public ReactiveProperty<Spine.Animation> Animation;
            public Rect Rect;
        }

        const int HeaderHeight = 16;
        const int SliderHeight = 12;
        const int SpacingY = 4;
        const int SpacingX = 2;

        private GUIStyle _currentTimeLabelStyle;
        private bool _draggingTimeline;
        private int _lastLinesCount = 0;
        private Rect? _lastRect;

        public TimelineComponent(Input props) : base(props)
        {
        }

        protected override void OnRender()
        {
            GUILayout.BeginArea(Props.Rect);

            DrawTimeline();

            GUILayout.EndArea();
        }

        private void DrawTimeline()
        {
            int height = HeaderHeight + (SliderHeight + SpacingY) * _lastLinesCount;

            var lines = new List<float>(_lastLinesCount);

            var componentRect = GUILayoutUtility.GetRect(0, height, GUILayout.ExpandWidth(true));

            if (componentRect.width < 2)
            {
                if (_lastRect.HasValue)
                {
                    componentRect = _lastRect.Value;
                }
            }
            else
            {
                _lastRect = componentRect;
            }

            var timelineRect = MoreRectUtils.ShrinkX(componentRect, 8);

            DrawLinesBackground(timelineRect);

            var startY = SpacingY + HeaderHeight + timelineRect.y;

            for (var hIndex = 0; hIndex < Props.Context.Records.Count; hIndex++)
            {
                var record = Props.Context.Records[hIndex];
                bool isSelected = Props.Context.SelectedIndex.Value == hIndex;

                float x = Mathf.Lerp(timelineRect.x, timelineRect.x + timelineRect.width, record.FromTime);
                float width = Mathf.Lerp(0, timelineRect.width, record.ToTime - record.FromTime);

                int foundIndex = -1;
                for (int i = 0; i < lines.Count; i++)
                {
                    if (lines[i] <= x)
                    {
                        foundIndex = i;
                        lines[i] = x + width + SpacingX * 2;
                        break;
                    }
                }

                if (foundIndex == -1)
                {
                    lines.Add(x + width + SpacingX * 2);
                    foundIndex = lines.Count - 1;
                }


                float y = startY + foundIndex * (SliderHeight + SpacingY) - SpacingY / 2f;

                var color = isSelected ? new Color(1, 0, 0, .5f) : new Color(0, 1, 0, 0.5f);

                var sliderRect = new Rect(x, y, width, SliderHeight);

                DrawSlider(sliderRect, color);

                if (!isSelected)
                {
                    EditorGUIUtility.AddCursorRect(sliderRect, MouseCursor.Link);
                    HandleSliderMouseEvent(timelineRect, sliderRect, hIndex);
                }
            }

            EditorGUIUtility.AddCursorRect(timelineRect, MouseCursor.SlideArrow);

            var headerRect = new Rect(timelineRect.x, timelineRect.y, timelineRect.width, HeaderHeight);

            EditorGUI.DrawRect(headerRect, Color.gray);

            DrawAlignLeftHeaderLabel("0.0s", headerRect);
            DrawAlignRightHeaderLabel($"{Props.Animation.Value.Duration:F2}s", headerRect);

            DrawHeaderSeparator(headerRect);

            DrawCaret(Props.Context.NormalizedTime.Value, 3, timelineRect, new Color(1, 0, 0, 0.5f));
            DrawCaret(Props.Context.NormalizedTime.Value, 1, timelineRect, Color.yellow);

            var currentTime = Props.Context.NormalizedTime.Value * Props.Animation.Value.Duration;
            var timeText = $"{currentTime:F2}s";
            DrawLabelUnderCaret(timeText, timelineRect);

            HandleTimelineMouseEvent(componentRect, timelineRect);

            _lastLinesCount = lines.Count;
        }

        private void DrawLinesBackground(Rect timelineRect)
        {
            var backgroundColor = new Color(0, 0, 0, 0.3f);
            Color linesSeparatorColor = new Color(1, 1, 1, 0.2f);

            EditorGUI.DrawRect(timelineRect, backgroundColor);

            for (int i = 0; i < _lastLinesCount; i++)
            {
                DrawHorizontalLine(timelineRect, HeaderHeight + (i + 1) * (SliderHeight + SpacingY), 1, linesSeparatorColor);
            }
        }

        private static void DrawHeaderSeparator(Rect headerRect)
        {
            const float separatorThickness = 2f;

            DrawHorizontalLine(headerRect, headerRect.height, separatorThickness, Color.black);
        }

        private static void DrawHorizontalLine(Rect rect, float localPositionY, float thickness, Color color)
        {
            var lineRect = new Rect
            (
                rect.x,
                rect.y + localPositionY - thickness / 2f,
                rect.width,
                thickness
            );

            EditorGUI.DrawRect(lineRect, color);
        }

        private static void DrawAlignLeftHeaderLabel(string text, Rect headerRect)
        {
            var labelRect = new Rect(headerRect.x, headerRect.y, headerRect.width, headerRect.height);
            GUI.Label(labelRect, text);
        }

        private static void DrawAlignRightHeaderLabel(string text, Rect headerRect)
        {
            Rect labelRect;
            var size = GUI.skin.label.CalcSize(new GUIContent(text));
            labelRect = new Rect
            (
                headerRect.x + headerRect.width - size.x,
                headerRect.y,
                size.x,
                headerRect.height
            );

            GUI.Label(labelRect, text);
        }

        private void DrawLabelUnderCaret(string text, Rect timelineRect)
        {
            var size = GUI.skin.label.CalcSize(new GUIContent(text));

            var center = timelineRect.x + timelineRect.width * Props.Context.NormalizedTime.Value;

            var labelRect = new Rect
            (
                Mathf.Clamp(center - size.x / 2f, timelineRect.x, timelineRect.x + timelineRect.width - size.x),
                timelineRect.y + timelineRect.height + 2,
                size.x + 2,
                size.y
            );

            _currentTimeLabelStyle ??= new GUIStyle(GUI.skin.label)
            {
                fontStyle = FontStyle.Bold,
                normal =
                {
                    textColor = Color.black
                }
            };

            GUI.Label(labelRect, text, _currentTimeLabelStyle);
        }

        private static void DrawSlider(Rect sliderRect, Color color)
        {
            const float innerPadding = -2;

            EditorGUI.DrawRect(sliderRect, color);
            EditorGUI.DrawRect(MoreRectUtils.AddPaddings(sliderRect, innerPadding), color);
        }

        private void HandleSliderMouseEvent(Rect timelineRect, Rect sliderRect, int sliderIndex)
        {
            if (Event.current.type != EventType.MouseDown ||
                !sliderRect.Contains(Event.current.mousePosition))
                return;

            Event.current.Use();

            Props.Context.SelectHitbox(sliderIndex);
            SetTimelineToMousePosition(timelineRect);
        }

        private void HandleTimelineMouseEvent(Rect componentRect, Rect timelineRect)
        {
            if (!Event.current.isMouse) return;

            if (Event.current.type == EventType.MouseDown && componentRect.Contains(Event.current.mousePosition))
            {
                _draggingTimeline = true;
            }

            if (_draggingTimeline && Event.current.type == EventType.MouseUp)
            {
                _draggingTimeline = false;
                return;
            }

            if (_draggingTimeline)
            {
                Event.current.Use();
                SetTimelineToMousePosition(timelineRect);
            }
        }

        private void SetTimelineToMousePosition(Rect timelineRect)
        {
            var t = (Event.current.mousePosition.x - timelineRect.x) / timelineRect.width;
            Props.Context.NormalizedTime.Value = Mathf.Clamp01(t);
        }

        private void DrawCaret(float position, float width, Rect timelineRect, Color color)
        {
            var caretRect = new Rect(
                timelineRect.x + position * timelineRect.width - width / 2f,
                timelineRect.y,
                width,
                timelineRect.height
            );

            EditorGUI.DrawRect(caretRect, color);
        }
    }
}