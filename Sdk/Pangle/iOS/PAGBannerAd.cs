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
    public class PAGBannerAd : IDisposable
    {
		public UnityAction OnLoad;
		public UnityAction<int, string> OnLoadFailed;
		public UnityAction OnAdShowed;
		public UnityAction OnAdClicked;
		public UnityAction OnAdDismissed;

        private delegate void PAGBannerAd_OnLoad(IntPtr bannerAd);
        private delegate void PAGBannerAd_OnLoadFailed(int code, string message);

        private delegate void PAGBannerAd_OnAdShowed();
        private delegate void PAGBannerAd_OnAdClicked();
        private delegate void PAGBannerAd_OnAdDismissed();

		[DllImport("__Internal")]
        private static extern void PAGBannerAd_Load(string slotID,
														PAGBannerAd_OnLoad onLoad,
														PAGBannerAd_OnLoadFailed onLoadFailed);
						
		[DllImport("__Internal")]
		private static extern void PAGBannerAd_SetInteractionListener(IntPtr bannerAd,
													PAGBannerAd_OnAdShowed onAdShowed,
													PAGBannerAd_OnAdClicked onAdClicked,
													PAGBannerAd_OnAdDismissed onAdDismissed);

		[DllImport("__Internal")]
		private static extern void PAGBannerAd_Show(IntPtr bannerAd);

		[DllImport("__Internal")]
		private static extern void PAGBannerAd_Dispose(IntPtr bannerAd);

		private IntPtr nativeAd;
		private bool callbackOnMainThread;

		private static PAGBannerAd instance;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdNative"/> class.
        /// </summary>
        public PAGBannerAd()
        {
			instance = this;
        }

        /// <summary>
        /// Load the banner Ad asynchronously and notice on listener.
        /// </summary>
        public void Load(string adSlot, bool callbackOnMainThread = true)
        {
			Dispose();

			this.callbackOnMainThread = callbackOnMainThread;
			PAGBannerAd_Load(adSlot, OnLoadMethod, OnLoadFailedMethod);
        }

        public void Show(bool callbackOnMainThread = true)
        {
			this.callbackOnMainThread = callbackOnMainThread;
			PAGBannerAd_SetInteractionListener(this.nativeAd,
											OnAdShowedMethod,
											OnAdClickedMethod,
											OnAdDismissedMethod);
			PAGBannerAd_Show(this.nativeAd);
        }

		public void Hide()
		{
			Dispose();
		}

        public void Dispose()
        {
			if (this.nativeAd != IntPtr.Zero)
            	PAGBannerAd_Dispose(this.nativeAd);

			this.nativeAd = IntPtr.Zero;
        }
		
		[AOT.MonoPInvokeCallback(typeof(PAGBannerAd_OnLoad))]
		private static void OnLoadMethod(IntPtr bannerAd)
		{
			instance.nativeAd = bannerAd;

			UnityDispatcher.PostTask(
				() => instance.OnLoad?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(PAGBannerAd_OnLoadFailed))]
		private static void OnLoadFailedMethod(int code, string message)
		{
			UnityDispatcher.PostTask(
				() => instance.OnLoadFailed?.Invoke(code, message), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(PAGBannerAd_OnAdShowed))]
		private static void OnAdShowedMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdShowed?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(PAGBannerAd_OnAdClicked))]
		private static void OnAdClickedMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdClicked?.Invoke(), instance.callbackOnMainThread);
		}
	
		[AOT.MonoPInvokeCallback(typeof(PAGBannerAd_OnAdDismissed))]
		private static void OnAdDismissedMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdDismissed?.Invoke(), instance.callbackOnMainThread);
		}
    }
#endif
}
