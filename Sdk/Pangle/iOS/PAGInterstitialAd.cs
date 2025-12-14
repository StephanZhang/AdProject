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
    public class PAGInterstitialAd : IDisposable
    {
		public UnityAction OnLoad;
		public UnityAction<int, string> OnLoadFailed;
		public UnityAction OnAdShowed;
		public UnityAction OnAdClicked;
		public UnityAction OnAdDismissed;

        private delegate void PAGInterstitialAd_OnLoad(IntPtr interstitialAd);
        private delegate void PAGInterstitialAd_OnLoadFailed(int code, string message);

        private delegate void PAGInterstitialAd_OnAdShowed();
        private delegate void PAGInterstitialAd_OnAdClicked();
        private delegate void PAGInterstitialAd_OnAdDismissed();

		[DllImport("__Internal")]
        private static extern void PAGInterstitialAd_Load(string slotID,
														PAGInterstitialAd_OnLoad onLoad,
														PAGInterstitialAd_OnLoadFailed onLoadFailed);
						
		[DllImport("__Internal")]
		private static extern void PAGInterstitialAd_SetInteractionListener(IntPtr interstitialAd,
													PAGInterstitialAd_OnAdShowed onAdShowed,
													PAGInterstitialAd_OnAdClicked onAdClicked,
													PAGInterstitialAd_OnAdDismissed onAdDismissed);

		[DllImport("__Internal")]
		private static extern void PAGInterstitialAd_Show(IntPtr interstitialAd);

		[DllImport("__Internal")]
		private static extern void PAGInterstitialAd_Dispose(IntPtr interstitialAd);

		private IntPtr nativeAd;
		private bool callbackOnMainThread;

		private static PAGInterstitialAd instance;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdNative"/> class.
        /// </summary>
        public PAGInterstitialAd()
        {
			instance = this;
        }

        /// <summary>
        /// Load the interstitial Ad asynchronously and notice on listener.
        /// </summary>
        public void Load(string adSlot, bool callbackOnMainThread = true)
        {
			Dispose();

			this.callbackOnMainThread = callbackOnMainThread;
			PAGInterstitialAd_Load(adSlot, OnLoadMethod, OnLoadFailedMethod);
        }

        public void Show(bool callbackOnMainThread = true)
        {
			this.callbackOnMainThread = callbackOnMainThread;
			PAGInterstitialAd_SetInteractionListener(this.nativeAd,
											OnAdShowedMethod,
											OnAdClickedMethod,
											OnAdDismissedMethod);
			PAGInterstitialAd_Show(this.nativeAd);
        }

        public void Dispose()
        {
			if (this.nativeAd != IntPtr.Zero)
            	PAGInterstitialAd_Dispose(this.nativeAd);

			this.nativeAd = IntPtr.Zero;
        }
		
		[AOT.MonoPInvokeCallback(typeof(PAGInterstitialAd_OnLoad))]
		private static void OnLoadMethod(IntPtr interstitialAd)
		{
			instance.nativeAd = interstitialAd;

			UnityDispatcher.PostTask(
				() => instance.OnLoad?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(PAGInterstitialAd_OnLoadFailed))]
		private static void OnLoadFailedMethod(int code, string message)
		{
			UnityDispatcher.PostTask(
				() => instance.OnLoadFailed?.Invoke(code, message), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(PAGInterstitialAd_OnAdShowed))]
		private static void OnAdShowedMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdShowed?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(PAGInterstitialAd_OnAdClicked))]
		private static void OnAdClickedMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdClicked?.Invoke(), instance.callbackOnMainThread);
		}
	
		[AOT.MonoPInvokeCallback(typeof(PAGInterstitialAd_OnAdDismissed))]
		private static void OnAdDismissedMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdDismissed?.Invoke(), instance.callbackOnMainThread);
		}
    }
#endif
}
