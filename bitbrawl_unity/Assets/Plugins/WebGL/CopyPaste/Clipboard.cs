using UnityEngine;
#if !UNITY_EDITOR && UNITY_WEBGL
using System.Runtime.InteropServices;
#endif
 
namespace WebGLNative
{
    public static class Clipboard
    {
        #if !UNITY_EDITOR && UNITY_WEBGL
        [DllImport("__Internal")]
        private static extern void CopyToClipboard(string text);
        
        [DllImport("__Internal")]
        public static extern void CopyPasteReader(string gObj, string vName);
        #endif
     
        public static void SetText(string text)
        {          
            #if !UNITY_EDITOR && UNITY_WEBGL
            CopyToClipboard(text);
            #else
            GUIUtility.systemCopyBuffer = text;
            #endif
        }
        
        public static void GetPasteText(string gameObjectName, string methodName)
        {
            #if !UNITY_EDITOR && UNITY_WEBGL
            CopyPasteReader(gameObjectName, methodName);
            #endif
        }
    }
}