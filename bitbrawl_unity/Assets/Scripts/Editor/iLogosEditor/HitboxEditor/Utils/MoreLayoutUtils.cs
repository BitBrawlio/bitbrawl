using UnityEngine;

namespace iLogosEditor.HitboxEditor.Utils
{
    public static class MoreLayoutUtils
    {
        public static Rect ReserveAllAvailableRect()
        {
            return GUILayoutUtility.GetRect
            (
                0, 0,
                GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)
            );
        }
    }
}