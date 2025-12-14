using System.Collections.Generic;
using UnityEngine;

namespace ByteDance.Pangle
{
#if !UNITY_EDITOR && UNITY_ANDROID
    public class Utils
    {
        public static AndroidJavaObject GetMapFromDictionary(Dictionary<string, System.Object> dict)
        {
            if (dict == null)
            {
                return null;
            }

            var jMap = new AndroidJavaObject("java.util.HashMap");
            foreach(KeyValuePair<string, System.Object> kvp in dict)
            {
                if (kvp.Value is bool)
                {
                    jMap.Call<AndroidJavaObject>("put", kvp.Key, new AndroidJavaObject("java.lang.Boolean", kvp.Value));
                }
                else if (kvp.Value is int || kvp.Value is long)
                {
                    jMap.Call<AndroidJavaObject>("put", kvp.Key, new AndroidJavaObject("java.lang.Integer", kvp.Value));
                }
                else if (kvp.Value is float || kvp.Value is double)
                {
                    jMap.Call<AndroidJavaObject>("put", kvp.Key, new AndroidJavaObject("java.lang.Float", kvp.Value));
                }
                else
                {
                    jMap.Call<AndroidJavaObject>("put", kvp.Key, kvp.Value);
                }
            }

            return jMap;
        }
        public static AndroidJavaObject GetMapFromDictionary(Dictionary<string, string> dict)
        {
            if (dict == null)
            {
                return null;
            }

            var jMap = new AndroidJavaObject("java.util.HashMap");
            foreach(KeyValuePair<string, string> kvp in dict)
            {
                jMap.Call<AndroidJavaObject>("put", kvp.Key, kvp.Value);
            }

            return jMap;
        }

        public static AndroidJavaObject GetJsonObjFromJsonStr(string jsonStr)
        {
            if (jsonStr == null || jsonStr.Length <= 0)
            {
                return null;
            }

            Debug.Log("CSJM_Unity, start json, localConfigJsonStr: " + jsonStr);
            var javaJsonObj = new AndroidJavaObject("org.json.JSONObject", jsonStr);
            Debug.Log("CSJM_Unity, after json, localConfigJsonStr: " + javaJsonObj.Call<string>("toString"));
            return javaJsonObj;
        }

        public static AndroidJavaObject GetJavaListFromList(List<string> list)
        {
            if (list == null)
            {
                return null;
            }
            var jList = new AndroidJavaObject("java.util.ArrayList");
            foreach (string str in list)
            {
                jList.Call<bool>("add", str);
            }

            return jList;
        }
        
        public static AndroidJavaObject GetActivity()
        {
            var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            return unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
        }
    }
#endif
}