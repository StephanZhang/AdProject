//------------------------------------------------------------------------------
// Copyright (c) 2018-2019 Beijing Bytedance Technology Co., Ltd.
// All Right Reserved.
// Unauthorized copying of this file, via any medium is strictly prohibited.
// Proprietary and confidential.
//------------------------------------------------------------------------------

namespace Liftoff.Vungle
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
    public class VungleBannerAd : IDisposable
    {
		public UnityAction OnAdClicked;
		public UnityAction OnAdEnd;
		public UnityAction<int, string> OnAdFailedToLoad;
		public UnityAction<int, string> OnAdFailedToPlay;
		public UnityAction OnAdImpression;
		public UnityAction OnAdLeftApplication;
		public UnityAction OnAdLoaded;
		public UnityAction OnAdStart;

        private delegate void VungleBannerAd_OnAdClicked();
        private delegate void VungleBannerAd_OnAdEnd();
        private delegate void VungleBannerAd_OnAdFailedToLoad(int code, string message);
        private delegate void VungleBannerAd_OnAdImpression();
        private delegate void VungleBannerAd_OnAdLeftApplication();
        private delegate void VungleBannerAd_OnAdLoaded(IntPtr bannerAd);
        private delegate void VungleBannerAd_OnAdStart();

		[DllImport("__Internal")]
        private static extern void VungleBannerAd_Load(string slotID,
														VungleBannerAd_OnAdLoaded onAdLoaded,
														VungleBannerAd_OnAdFailedToLoad onAdFailedToLoad);
						
		[DllImport("__Internal")]
		private static extern void VungleBannerAd_SetInteractionListener(IntPtr bannerAd,
													VungleBannerAd_OnAdClicked onAdClicked,
													VungleBannerAd_OnAdEnd onAdEnd,
													VungleBannerAd_OnAdImpression onAdImpression,
													VungleBannerAd_OnAdLeftApplication onAdLeftApplication,
													VungleBannerAd_OnAdStart onAdStart);

		[DllImport("__Internal")]
		private static extern void VungleBannerAd_Show(IntPtr bannerAd);

		[DllImport("__Internal")]
		private static extern void VungleBannerAd_Dispose(IntPtr bannerAd);

		private IntPtr nativeAd;
		private bool callbackOnMainThread;

		private static VungleBannerAd instance;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdNative"/> class.
        /// </summary>
        public VungleBannerAd()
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
			VungleBannerAd_Load(adSlot, OnAdLoadedMethod, OnAdFailedToLoadMethod);
        }

        public void Show(bool callbackOnMainThread = true)
        {
			this.callbackOnMainThread = callbackOnMainThread;
			VungleBannerAd_SetInteractionListener(this.nativeAd,
											OnAdClickedMethod,
											OnAdEndMethod,
											OnAdImpressionMethod,
											OnAdLeftApplicationMethod,
											OnAdStartMethod);
			VungleBannerAd_Show(this.nativeAd);
        }

		public void Hide()
		{
			Dispose();
		}

        public void Dispose()
        {
			if (this.nativeAd != IntPtr.Zero)
            	VungleBannerAd_Dispose(this.nativeAd);

			this.nativeAd = IntPtr.Zero;
        }
		
		[AOT.MonoPInvokeCallback(typeof(VungleBannerAd_OnAdClicked))]
		private static void OnAdClickedMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdClicked?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(VungleBannerAd_OnAdEnd))]
		private static void OnAdEndMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdEnd?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(VungleBannerAd_OnAdFailedToLoad))]
		private static void OnAdFailedToLoadMethod(int code, string message)
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdFailedToLoad?.Invoke(code, message), instance.callbackOnMainThread);
		}

		//[AOT.MonoPInvokeCallback(typeof(VungleBannerAd_OnAdFailedToPlay))]
		//private static void OnAdFailedToPlayMethod(int code, string message)
		//{
		//	UnityDispatcher.PostTask(
		//		() => instance.OnAdFailedToPlay?.Invoke(code, message), instance.callbackOnMainThread);
		//}

		[AOT.MonoPInvokeCallback(typeof(VungleBannerAd_OnAdImpression))]
		private static void OnAdImpressionMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdImpression?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(VungleBannerAd_OnAdLeftApplication))]
		private static void OnAdLeftApplicationMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdLeftApplication?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(VungleBannerAd_OnAdLoaded))]
		private static void OnAdLoadedMethod(IntPtr bannerAd)
		{
			instance.nativeAd = bannerAd;

			UnityDispatcher.PostTask(
				() => instance.OnAdLoaded?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(VungleBannerAd_OnAdStart))]
		private static void OnAdStartMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdStart?.Invoke(), instance.callbackOnMainThread);
		}
    }
#endif
}
