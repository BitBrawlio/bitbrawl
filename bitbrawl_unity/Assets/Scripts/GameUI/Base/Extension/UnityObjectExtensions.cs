using UnityEngine;

namespace GameUI.Base.Extension
{
    public static class UnityObjectExtensions
    {
        public static void Destroy(this GameObject obj)
        {
            if (Application.isPlaying)
            {
                Object.Destroy(obj);
            }
            else
            {
                Object.DestroyImmediate(obj);
            }
        }

        public static void DestroyObject(this MonoBehaviour component)
        {
            if (Application.isPlaying)
            {
                Object.Destroy(component.gameObject);
            }
            else
            {
                Object.DestroyImmediate(component.gameObject);
            }
        }
    }
}