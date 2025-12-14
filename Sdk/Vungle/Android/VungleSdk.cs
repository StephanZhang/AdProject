using System.Collections.Generic;

namespace Liftoff.Vungle
{
#if !UNITY_EDITOR && UNITY_ANDROID
    using UnityEngine;
    using UnityEngine.Events;

    public class VungleSdk
    {
        public static UnityAction<bool, int, string> OnInitFinish;

        public static void Init(string appId, bool callbackOnMainThread = true)
        {
            Debug.Log("CSJM_Unity "+"VungleSdk Init" );
            var activity = Utils.GetActivity();
            var runnable = new AndroidJavaRunnable(() => initTTSdk(appId));
            activity.Call("runOnUiThread", runnable);
        }

        private static void initTTSdk(string appId)
        {
            var initCallback = new VungleInitCallback();
            var jc = new AndroidJavaClass("com.vungle.ads.VungleAds");
            jc.CallStatic("init", Utils.GetActivity(), appId, initCallback);
        }

        private sealed class VungleInitCallback : AndroidJavaProxy
        {
            public VungleInitCallback()
                : base("com.vungle.ads.InitializationListener")
            {
            }

            public void onError(AndroidJavaObject error)
            {
                int code = error.Call<int>("getCode");
                string message = error.Call<string>("getErrorMessage");
                UnityDispatcher.PostTask(
                    () => VungleSdk.OnInitFinish?.Invoke(false, code, message), true);
            }

            public void onSuccess()
            {
                UnityDispatcher.PostTask(
                    () => VungleSdk.OnInitFinish?.Invoke(true, 0, null), true);
            }
        }

    }
#endif
}
