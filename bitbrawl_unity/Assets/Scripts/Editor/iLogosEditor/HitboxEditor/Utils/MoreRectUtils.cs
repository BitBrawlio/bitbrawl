using UnityEngine;

namespace iLogosEditor.HitboxEditor.Utils
{
    public static class MoreRectUtils
    {
        public static Rect SquareRectByMinSide(Rect rect)
        {
            var size = Mathf.Min(rect.size.x, rect.size.y);

            return new Rect
            (
                rect.center.x - size / 2,
                rect.center.y - size / 2,
                size,
                size
            );
        }

        public static Rect AddPaddings(Rect rect, float xPadding, float yPadding)
        {
            return new Rect
            (
                rect.x - xPadding,
                rect.y - yPadding,
                rect.width + xPadding * 2f,
                rect.height + yPadding * 2f
            );
        }

        public static Rect AddPaddings(Rect rect, float padding)
        {
            return AddPaddings(rect, padding, padding);
        }

        public static Rect ShrinkX(Rect rect, float pixels)
        {
            float newWidth = rect.width - pixels;

            return new Rect(rect.center.x - newWidth / 2f, rect.y, newWidth, rect.height);
        }
    }
}