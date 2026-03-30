#if !UNITY_EDITOR && UNITY_WEBGL
using System.Runtime.InteropServices;

namespace WebGLNative
{
    public static class WebGLStatus
    {
        #if !UNITY_EDITOR && UNITY_WEBGL
        [DllImport("__Internal")]
        private static extern bool IsMobile();
        #endif

        public static bool isMobile()
        {
            #if !UNITY_EDITOR && UNITY_WEBGL
            return IsMobile();
            #endif
            return false;
        }
    }
}
#endif

