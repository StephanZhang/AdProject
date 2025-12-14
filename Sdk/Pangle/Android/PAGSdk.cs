using System.Collections.Generic;

namespace ByteDance.Pangle
{
#if !UNITY_EDITOR && UNITY_ANDROID
    using UnityEngine;
    using UnityEngine.Events;

    public class PAGSdk
    {
        public static UnityAction<bool, int, string> OnInitFinish;

        public static void Init(PAGConfig config)
        {
            Debug.Log("CSJM_Unity "+"PAGSdk Init" );
            var activity = Utils.GetActivity();
            var runnable = new AndroidJavaRunnable(() => initTTSdk(config));
            activity.Call("runOnUiThread", runnable);
        }

        private static void initTTSdk(PAGConfig config)
        {
            Debug.Log("CSJM_Unity "+"Pangle initTTSdk " );
            AndroidJavaObject adConfigBuilder = new AndroidJavaObject("com.bytedance.sdk.openadsdk.api.init.PAGConfig$Builder");
            Debug.Log("CSJM_Unity "+"Pangle InitializeSDK 开始设置config");
            adConfigBuilder.Call<AndroidJavaObject>("appId", config.appId)
                .Call<AndroidJavaObject>("debugLog", config.debugLog);
                //.Call<AndroidJavaObject>("supportMultiProcess", config.supportMultiProcess)
                //.Call<AndroidJavaObject>("titleBarTheme", config.titleBarTheme);

            AndroidJavaObject adConfig = adConfigBuilder.Call<AndroidJavaObject>("build");
            var initCallback = new PAGInitCallback();
            var jc = new AndroidJavaClass("com.bytedance.sdk.openadsdk.api.init.PAGSdk");
            jc.CallStatic("init", Utils.GetActivity(), adConfig, initCallback);
        }

        private sealed class PAGInitCallback : AndroidJavaProxy
        {
            public PAGInitCallback()
                : base("com.bytedance.sdk.openadsdk.api.init.PAGSdk$PAGInitCallback")
            {
            }

            public void fail(int code, string message)
            {
                UnityDispatcher.PostTask(
                    () => PAGSdk.OnInitFinish?.Invoke(false, code, message), true);
            }

            public void success()
            {
                UnityDispatcher.PostTask(
                    () => PAGSdk.OnInitFinish?.Invoke(true, 0, null), true);
            }
        }

    }
#endif
}
