using System.Collections.Generic;

namespace Liftoff.Vungle
{
#if !UNITY_EDITOR && UNITY_IOS
	using System.Runtime.InteropServices;
    using UnityEngine;
	using UnityEngine.Events;
	using AOT;

    public class VungleSdk
    {
        public static UnityAction<bool, int, string> OnInitFinish;

        private delegate void VungleSdk_OnInitFinish(bool success, int code, string message);

		[DllImport("__Internal")]
        private static extern void VungleSdk_Init(string appId,
											VungleSdk_OnInitFinish onInitFinish);
		
		private static bool callbackOnMainThread;

        public static void Init(string appId, bool callbackOnMainThread = true)
        {
			VungleSdk.callbackOnMainThread = callbackOnMainThread;
			VungleSdk_Init(appId, OnInitFinishMethod);
        }
		
		[AOT.MonoPInvokeCallback(typeof(VungleSdk_OnInitFinish))]
		private static void OnInitFinishMethod(bool success, int code, string message)
		{
			UnityDispatcher.PostTask(
				() => OnInitFinish?.Invoke(success, code, message), VungleSdk.callbackOnMainThread);
		}
    }
#endif
}
