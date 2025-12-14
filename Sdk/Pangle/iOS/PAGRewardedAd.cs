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
    public class PAGRewardedAd : IDisposable
    {
		public struct PAGRewardItem
		{
			public int RewardAmount;
			public string RewardName;
		};

		public UnityAction OnLoad;
		public UnityAction<int, string> OnLoadFailed;
		public UnityAction OnAdShowed;
		public UnityAction OnAdClicked;
		public UnityAction OnAdDismissed;
		public UnityAction<PAGRewardItem> OnUserEarnedReward;
		public UnityAction<int, string> OnUserEarnedRewardFail;

        private delegate void PAGRewardedAd_OnLoad(IntPtr rewardedAd);
        private delegate void PAGRewardedAd_OnLoadFailed(int code, string message);

        private delegate void PAGRewardedAd_OnAdShowed();
        private delegate void PAGRewardedAd_OnAdClicked();
        private delegate void PAGRewardedAd_OnAdDismissed();
        private delegate void PAGRewardedAd_OnUserEarnedReward(int rewardAmount, string rewardName);
        private delegate void PAGRewardedAd_OnUserEarnedRewardFail(int code, string message);

		[DllImport("__Internal")]
        private static extern void PAGRewardedAd_Load(string slotID,
														PAGRewardedAd_OnLoad onLoad,
														PAGRewardedAd_OnLoadFailed onLoadFailed);
						
		[DllImport("__Internal")]
		private static extern void PAGRewardedAd_SetInteractionListener(IntPtr rewardedAd,
													PAGRewardedAd_OnAdShowed onAdShowed,
													PAGRewardedAd_OnAdClicked onAdClicked,
													PAGRewardedAd_OnAdDismissed onAdDismissed,
													PAGRewardedAd_OnUserEarnedReward onUserEarnedReward,
													PAGRewardedAd_OnUserEarnedRewardFail onUserEarnedRewardFail);

		[DllImport("__Internal")]
		private static extern void PAGRewardedAd_Show(IntPtr rewardedAd);

		[DllImport("__Internal")]
		private static extern void PAGRewardedAd_Dispose(IntPtr rewardedAd);

		private IntPtr nativeAd;
		private bool callbackOnMainThread;

		private static PAGRewardedAd instance;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdNative"/> class.
        /// </summary>
        public PAGRewardedAd()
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
			PAGRewardedAd_Load(adSlot, OnLoadMethod, OnLoadFailedMethod);
        }

        public void Show(bool callbackOnMainThread = true)
        {
			this.callbackOnMainThread = callbackOnMainThread;
			PAGRewardedAd_SetInteractionListener(this.nativeAd,
											OnAdShowedMethod,
											OnAdClickedMethod,
											OnAdDismissedMethod,
											OnUserEarnedRewardMethod,
											OnUserEarnedRewardFailMethod);
			PAGRewardedAd_Show(this.nativeAd);
        }

        public void Dispose()
        {
			if (this.nativeAd != IntPtr.Zero)
            	PAGRewardedAd_Dispose(this.nativeAd);

			this.nativeAd = IntPtr.Zero;
        }

		[AOT.MonoPInvokeCallback(typeof(PAGRewardedAd_OnLoad))]
		private static void OnLoadMethod(IntPtr rewardedAd)
		{
			instance.nativeAd = rewardedAd;

			UnityDispatcher.PostTask(
				() => instance.OnLoad?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(PAGRewardedAd_OnLoadFailed))]
		private static void OnLoadFailedMethod(int code, string message)
		{
			UnityDispatcher.PostTask(
				() => instance.OnLoadFailed?.Invoke(code, message), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(PAGRewardedAd_OnAdShowed))]
		private static void OnAdShowedMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdShowed?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(PAGRewardedAd_OnAdClicked))]
		private static void OnAdClickedMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdClicked?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(PAGRewardedAd_OnAdDismissed))]
		private static void OnAdDismissedMethod()
		{
			UnityDispatcher.PostTask(
				() => instance.OnAdDismissed?.Invoke(), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(PAGRewardedAd_OnUserEarnedReward))]
		private static void OnUserEarnedRewardMethod(int rewardAmount, string rewardName)
		{
			var item = new PAGRewardItem();
			item.RewardAmount = rewardAmount;
			item.RewardName = rewardName;
			UnityDispatcher.PostTask(
				() => instance.OnUserEarnedReward?.Invoke(item), instance.callbackOnMainThread);
		}

		[AOT.MonoPInvokeCallback(typeof(PAGRewardedAd_OnUserEarnedRewardFail))]
		private static void OnUserEarnedRewardFailMethod(int code, string message)
		{
			UnityDispatcher.PostTask(
				() => instance.OnUserEarnedRewardFail?.Invoke(code, message), instance.callbackOnMainThread);
		}
    }
#endif
}
