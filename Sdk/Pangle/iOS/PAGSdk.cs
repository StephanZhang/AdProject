using System.Collections.Generic;

namespace ByteDance.Pangle
{
#if !UNITY_EDITOR && UNITY_IOS
	using System.Runtime.InteropServices;
    using UnityEngine;
	using UnityEngine.Events;
	using AOT;

    public class PAGSdk
    {
        public static UnityAction<bool, int, string> OnInitFinish;

        private delegate void PAGSdk_OnInitFinish(bool success, int code, string message);

		[DllImport("__Internal")]
        private static extern void PAGSdk_Init(string appId,
											PAGSdk_OnInitFinish onInitFinish);
		
		private static bool callbackOnMainThread;

        public static void Init(PAGConfig config, bool callbackOnMainThread = true)
        {
			PAGSdk.callbackOnMainThread = callbackOnMainThread;
			PAGSdk_Init(config.appId, OnInitFinishMethod);
        }
		
		[AOT.MonoPInvokeCallback(typeof(PAGSdk_OnInitFinish))]
		private static void OnInitFinishMethod(bool success, int code, string message)
		{
			UnityDispatcher.PostTask(
				() => OnInitFinish?.Invoke(success, code, message), PAGSdk.callbackOnMainThread);
		}
    }
#endif
}
