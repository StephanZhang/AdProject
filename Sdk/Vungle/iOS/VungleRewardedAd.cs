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
    public class VungleRewardedAd : IDisposable
    {
		public UnityAction OnAdClicked;
		public UnityAction OnAdEnd;
		public UnityAction<int, string> OnAdFailedToLoad;
		public UnityAction<int, string> OnAdFailedToPlay;
		public UnityAction OnAdImpression;
		public UnityAction OnAdLeftApplication;
		public UnityAction OnAdLoaded;
		public UnityAction OnAdStart;
		public UnityAction OnAdRewarded;

        private delegate void VungleRewardedAd_OnAdClicked();
		private delegate void VungleRewardedAd_OnAdEnd();
        private delegate void VungleRewardedAd_OnAdFailedToLoad(int code, string message);
		private delegate void VungleRewardedAd_OnAdFailedToPlay(int code, string message);
        private delegate void VungleRewardedAd_OnAdImpression();
        private delegate void VungleRewardedAd_OnAdLeftApplication();
		private delegate void VungleRewardedAd_OnAdLoaded(IntPtr rewardedAd);
        private delegate void VungleRewardedAd_OnAdStart();
        private delegate void VungleRewardedAd_OnAdRewarded();

		[DllImport("__Internal")]
        private static extern void VungleRewardedAd_Load(string slotID,
														VungleRewardedAd_OnAdLoaded onAdLoaded,
														VungleRewardedAd_OnAdFailedToLoad onAdFailedToLoad);
						
		[DllImport("__Internal")]
		private static extern void VungleRewardedAd_SetInteractionListener(IntPtr rewardedAd,
													VungleRewardedAd_OnAdClicked onAdClicked,
													VungleRewardedAd_OnAdEnd onAdEnd,
													VungleRewardedAd_OnAdFailedToPlay onAdFailedToPlay,
													VungleRewardedAd_OnAdImpression onAdImpression,
													VungleRewardedAd_OnAdLeftApplication onAdLeftApplication,
													VungleRewardedAd_OnAdStart onAdStart,
													VungleRewardedAd_OnAdRewarded onAdRewarded);

		[DllImport("__Internal")]
		private static extern void VungleRewardedAd_Show(IntPtr rewardedAd);

		[DllImport("__Internal")]
		private static extern void VungleRewardedAd_Dispose(IntPtr rewardedAd);

		private IntPtr nativeAd;
		private bool callbackOnMainThread;

		private static VungleRewardedAd instance;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdNative"/> class.
        /// </summary>
        public VungleRewardedAd()
        {
			instance = this;
        }

        /// <summary>
        /// Load the reward Ad asynchronously and notice on listener.
        /// </summary>
        public void Load(string adSlot, bool callbackOnMainThread = true)
        {
			Dispose();
			
			this.callbackOnMainThread = callbackOnMainThread;
			VungleRewardedAd_Load(adSlot, OnAdLoadedMethod, OnAdFailedToLoadMethod);
        }

        public void Show(bool callbackOnMainThread = true)
        {
			this.callbackOnMainThread = callbackOnMainThread;
			VungleRewardedAd_SetInteractionListener(this.nativeAd,
											OnAdClickedMethod,
											OnAdEndMethod,
											OnAdFailedToPlayMethod,
											OnAdImpressionMethod,
											OnAdLeftApplicationMethod,
											OnAdStartMethod,
											OnAdRewardedMethod);
			VungleRewardedAd_Show(this.nativeAd);
        }

        public void Dispose()
        {
			if (this.nativeAd != IntPtr.Zero)
            	VungleRewardedAd_Dispose(this.nativeAd);

			this.nativeAd = IntPtr.Zero;
        }

		[AOT.MonoPInvokeCallback(typeof(VungleRewardedAd_OnAdClicked))]
		private static void OnAdClickedMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdClicked?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(VungleRewardedAd_OnAdEnd))]
		private static void OnAdEndMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdEnd?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(VungleRewardedAd_OnAdFailedToLoad))]
		private static void OnAdFailedToLoadMethod(int code, string message)
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdFailedToLoad?.Invoke(code, message), instance.callbackOnMainThread);
		}
		
		[AOT.MonoPInvokeCallback(typeof(VungleRewardedAd_OnAdFailedToPlay))]
		private static void OnAdFailedToPlayMethod(int code, string message)
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdFailedToPlay?.Invoke(code, message), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(VungleRewardedAd_OnAdImpression))]
		private static void OnAdImpressionMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdImpression?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(VungleRewardedAd_OnAdLeftApplication))]
		private static void OnAdLeftApplicationMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdLeftApplication?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(VungleRewardedAd_OnAdLoaded))]
		private static void OnAdLoadedMethod(IntPtr rewardedAd)
		{
			instance.nativeAd = rewardedAd;

			UnityDispatcher.PostTask(
				() => instance.OnAdLoaded?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(VungleRewardedAd_OnAdStart))]
		private static void OnAdStartMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdStart?.Invoke(), instance.callbackOnMainThread);
		}
		
		[AOT.MonoPInvokeCallback(typeof(VungleRewardedAd_OnAdRewarded))]
		private static void OnAdRewardedMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdRewarded?.Invoke(), instance.callbackOnMainThread);
		}


    }
#endif
}
