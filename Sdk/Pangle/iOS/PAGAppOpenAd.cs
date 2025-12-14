//------------------------------------------------------------------------------
// Copyright (c) 2018-2019 Beijing Bytedance Technology Co., Ltd.
// All Right Reserved.
// Unauthorized copying of this file, via any medium is strictly prohibited.
// Proprietary and confidential.
//------------------------------------------------------------------------------

namespace ByteDance.Pangle
{
#if !UNITY_EDITOR && UNITY_IOS
    using System;
    using System.Collections.Generic;
	using System.Runtime.InteropServices;
    using UnityEngine;
	using UnityEngine.Events;
	using AOT;

    /// <summary>
    /// The advertisement native object for android.
    /// </summary>
    public class PAGAppOpenAd : IDisposable
    {
		public UnityAction OnLoad;
		public UnityAction<int, string> OnLoadFailed;
		public UnityAction OnAdShowed;
		public UnityAction OnAdClicked;
		public UnityAction OnAdDismissed;

        private delegate void PAGAppOpenAd_OnLoad(IntPtr AppOpenAd);
        private delegate void PAGAppOpenAd_OnLoadFailed(int code, string message);

        private delegate void PAGAppOpenAd_OnAdShowed();
        private delegate void PAGAppOpenAd_OnAdClicked();
        private delegate void PAGAppOpenAd_OnAdDismissed();

		[DllImport("__Internal")]
        private static extern void PAGAppOpenAd_Load(string slotID,
														PAGAppOpenAd_OnLoad onLoad,
														PAGAppOpenAd_OnLoadFailed onLoadFailed);
						
		[DllImport("__Internal")]
		private static extern void PAGAppOpenAd_SetInteractionListener(IntPtr AppOpenAd,
													PAGAppOpenAd_OnAdShowed onAdShowed,
													PAGAppOpenAd_OnAdClicked onAdClicked,
													PAGAppOpenAd_OnAdDismissed onAdDismissed);

		[DllImport("__Internal")]
		private static extern void PAGAppOpenAd_Show(IntPtr AppOpenAd);

		[DllImport("__Internal")]
		private static extern void PAGAppOpenAd_Dispose(IntPtr AppOpenAd);

		private IntPtr nativeAd;
		private bool callbackOnMainThread;

		private static PAGAppOpenAd instance;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdNative"/> class.
        /// </summary>
        public PAGAppOpenAd()
        {
			instance = this;
        }

        /// <summary>
        /// Load the app open Ad asynchronously and notice on listener.
        /// </summary>
        public void Load(string adSlot, bool callbackOnMainThread = true)
        {
			Dispose();

			this.callbackOnMainThread = callbackOnMainThread;
			PAGAppOpenAd_Load(adSlot, OnLoadMethod, OnLoadFailedMethod);
        }

        public void Show(bool callbackOnMainThread = true)
        {
			this.callbackOnMainThread = callbackOnMainThread;
			PAGAppOpenAd_SetInteractionListener(this.nativeAd,
											OnAdShowedMethod,
											OnAdClickedMethod,
											OnAdDismissedMethod);
			PAGAppOpenAd_Show(this.nativeAd);
        }

        public void Dispose()
        {
			if (this.nativeAd != IntPtr.Zero)
            	PAGAppOpenAd_Dispose(this.nativeAd);

			this.nativeAd = IntPtr.Zero;
        }
		
		[AOT.MonoPInvokeCallback(typeof(PAGAppOpenAd_OnLoad))]
		private static void OnLoadMethod(IntPtr AppOpenAd)
		{
			instance.nativeAd = AppOpenAd;

			UnityDispatcher.PostTask(
				() => instance.OnLoad?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(PAGAppOpenAd_OnLoadFailed))]
		private static void OnLoadFailedMethod(int code, string message)
		{
			UnityDispatcher.PostTask(
				() => instance.OnLoadFailed?.Invoke(code, message), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(PAGAppOpenAd_OnAdShowed))]
		private static void OnAdShowedMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdShowed?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(PAGAppOpenAd_OnAdClicked))]
		private static void OnAdClickedMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdClicked?.Invoke(), instance.callbackOnMainThread);
		}
	
		[AOT.MonoPInvokeCallback(typeof(PAGAppOpenAd_OnAdDismissed))]
		private static void OnAdDismissedMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdDismissed?.Invoke(), instance.callbackOnMainThread);
		}
    }
#endif
}
