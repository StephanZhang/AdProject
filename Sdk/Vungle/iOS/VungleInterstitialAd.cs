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
    public class VungleInterstitialAd : IDisposable
    {
		public UnityAction OnAdClicked;
		public UnityAction OnAdEnd;
		public UnityAction<int, string> OnAdFailedToLoad;
		public UnityAction<int, string> OnAdFailedToPlay;
		public UnityAction OnAdImpression;
		public UnityAction OnAdLeftApplication;
		public UnityAction OnAdLoaded;
		public UnityAction OnAdStart;

        private delegate void VungleInterstitialAd_OnAdClicked();
        private delegate void VungleInterstitialAd_OnAdEnd();
        private delegate void VungleInterstitialAd_OnAdFailedToLoad(int code, string message);
        private delegate void VungleInterstitialAd_OnAdFailedToPlay(int code, string message);
        private delegate void VungleInterstitialAd_OnAdImpression();
        private delegate void VungleInterstitialAd_OnAdLeftApplication();
        private delegate void VungleInterstitialAd_OnAdLoaded(IntPtr interstitialAd);
        private delegate void VungleInterstitialAd_OnAdStart();

		[DllImport("__Internal")]
        private static extern void VungleInterstitialAd_Load(string slotID,
														VungleInterstitialAd_OnAdLoaded onAdLoaded,
														VungleInterstitialAd_OnAdFailedToLoad onAdFailedToLoad);
						
		[DllImport("__Internal")]
		private static extern void VungleInterstitialAd_SetInteractionListener(IntPtr interstitialAd,
													VungleInterstitialAd_OnAdClicked onAdClicked,
													VungleInterstitialAd_OnAdEnd onAdEnd,
													VungleInterstitialAd_OnAdFailedToPlay onAdFailedToPlay,
													VungleInterstitialAd_OnAdImpression onAdImpression,
													VungleInterstitialAd_OnAdLeftApplication onAdLeftApplication,
													VungleInterstitialAd_OnAdStart onAdStart);

		[DllImport("__Internal")]
		private static extern void VungleInterstitialAd_Show(IntPtr interstitialAd);

		[DllImport("__Internal")]
		private static extern void VungleInterstitialAd_Dispose(IntPtr interstitialAd);

		private IntPtr nativeAd;
		private bool callbackOnMainThread;

		private static VungleInterstitialAd instance;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdNative"/> class.
        /// </summary>
        public VungleInterstitialAd()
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
			VungleInterstitialAd_Load(adSlot, OnAdLoadedMethod, OnAdFailedToLoadMethod);
        }

        public void Show(bool callbackOnMainThread = true)
        {
			this.callbackOnMainThread = callbackOnMainThread;
			VungleInterstitialAd_SetInteractionListener(this.nativeAd,
											OnAdClickedMethod,
											OnAdEndMethod,
											OnAdFailedToPlayMethod,
											OnAdImpressionMethod,
											OnAdLeftApplicationMethod,
											OnAdStartMethod);
			VungleInterstitialAd_Show(this.nativeAd);
        }

        public void Dispose()
        {
			if (this.nativeAd != IntPtr.Zero)
            	VungleInterstitialAd_Dispose(this.nativeAd);

			this.nativeAd = IntPtr.Zero;
        }
		
		[AOT.MonoPInvokeCallback(typeof(VungleInterstitialAd_OnAdClicked))]
		private static void OnAdClickedMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdClicked?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(VungleInterstitialAd_OnAdEnd))]
		private static void OnAdEndMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdEnd?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(VungleInterstitialAd_OnAdFailedToLoad))]
		private static void OnAdFailedToLoadMethod(int code, string message)
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdFailedToLoad?.Invoke(code, message), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(VungleInterstitialAd_OnAdFailedToPlay))]
		private static void OnAdFailedToPlayMethod(int code, string message)
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdFailedToPlay?.Invoke(code, message), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(VungleInterstitialAd_OnAdImpression))]
		private static void OnAdImpressionMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdImpression?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(VungleInterstitialAd_OnAdLeftApplication))]
		private static void OnAdLeftApplicationMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdLeftApplication?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(VungleInterstitialAd_OnAdLoaded))]
		private static void OnAdLoadedMethod(IntPtr interstitialAd)
		{
			instance.nativeAd = interstitialAd;

			UnityDispatcher.PostTask(
				() => instance.OnAdLoaded?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(VungleInterstitialAd_OnAdStart))]
		private static void OnAdStartMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdStart?.Invoke(), instance.callbackOnMainThread);
		}
    }
#endif
}
