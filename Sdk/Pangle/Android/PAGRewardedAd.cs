//------------------------------------------------------------------------------
// Copyright (c) 2018-2019 Beijing Bytedance Technology Co., Ltd.
// All Right Reserved.
// Unauthorized copying of this file, via any medium is strictly prohibited.
// Proprietary and confidential.
//------------------------------------------------------------------------------

namespace ByteDance.Pangle
{
#if !UNITY_EDITOR && UNITY_ANDROID
    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.Events;

    /// <summary>
    /// The advertisement native object for android.
    /// </summary>
    public class PAGRewardedAd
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

		private readonly AndroidJavaClass nativeClass;
		public AndroidJavaObject nativeAd;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdNative"/> class.
        /// </summary>
        public PAGRewardedAd()
        {
            this.nativeClass = new AndroidJavaClass("com.bytedance.sdk.openadsdk.api.reward.PAGRewardedAd");
        }

        /// <summary>
        /// Load the reward video Ad asynchronously and notice on listener.
        /// </summary>
        public void Load(string adSlot, bool callbackOnMainThread = true)
        {
			var request = new AndroidJavaObject("com.bytedance.sdk.openadsdk.api.reward.PAGRewardedRequest");
            var loadListener = new PAGRewardedAdLoadListener(this, callbackOnMainThread);
            this.nativeClass.CallStatic("loadAd", adSlot, request, loadListener);
        }

        public void Show(bool callbackOnMainThread = true)
        {
			if (this.nativeAd != null)
			{
				var interactionListener = new PAGRewardedAdInteractionListener(this, callbackOnMainThread);
				this.nativeAd.Call("setAdInteractionListener", interactionListener);

                var activity = Utils.GetActivity();
                activity.Call("runOnUiThread", new AndroidJavaRunnable(() => {
				    this.nativeAd.Call("show", activity);
                }));
			}
        }

        private sealed class PAGRewardedAdLoadListener : AndroidJavaProxy
        {
            private readonly PAGRewardedAd rewardedAd;
            private bool callbackOnMainThread;
            public PAGRewardedAdLoadListener(PAGRewardedAd rewardedAd, bool callbackOnMainThread)
                : base("com.bytedance.sdk.openadsdk.api.reward.PAGRewardedAdLoadListener")
            {
                this.rewardedAd = rewardedAd;
                this.callbackOnMainThread = callbackOnMainThread;
            }

            public void onError(int code, string message)
            {
				this.rewardedAd.nativeAd = null;
                UnityDispatcher.PostTask(
                    () => this.rewardedAd.OnLoadFailed?.Invoke(code, message),callbackOnMainThread);
            }

			public void onAdLoaded(AndroidJavaObject ad)
			{
				this.rewardedAd.nativeAd = ad;
                UnityDispatcher.PostTask(
                    () => this.rewardedAd.OnLoad?.Invoke(),callbackOnMainThread);
			}
        }

		private sealed class PAGRewardedAdInteractionListener : AndroidJavaProxy
		{
			private readonly PAGRewardedAd rewardedAd;
			private bool callbackOnMainThread;

            public PAGRewardedAdInteractionListener(PAGRewardedAd rewardedAd, bool callbackOnMainThread)
                : base("com.bytedance.sdk.openadsdk.api.reward.PAGRewardedAdInteractionListener")
            {
                this.rewardedAd = rewardedAd;
                this.callbackOnMainThread = callbackOnMainThread;
            }

			public void onAdShowed()
			{
				//Debug.Log("Callback --> rewardVideoAd onAdShowed");
                UnityDispatcher.PostTask(
                    () => this.rewardedAd.OnAdShowed?.Invoke(),callbackOnMainThread);
			}

			public void onAdClicked()
			{
				//Debug.Log("Callback --> rewardVideoAd onAdClicked");
                UnityDispatcher.PostTask(
                    () => this.rewardedAd.OnAdClicked?.Invoke(),callbackOnMainThread);
			}

			public void onAdDismissed()
			{
				//Debug.Log("Callback --> rewardVideoAd onAdDismissed");
                UnityDispatcher.PostTask(
                    () => this.rewardedAd.OnAdDismissed?.Invoke(),callbackOnMainThread);
			}

			public void onUserEarnedReward(AndroidJavaObject reward)
			{
				//Debug.Log("Callback --> " + logString);
				var item = new PAGRewardItem();
				item.RewardAmount = reward.Call<int>("getRewardAmount");
				item.RewardName = reward.Call<string>("getRewardName");
                UnityDispatcher.PostTask(
                    () => this.rewardedAd.OnUserEarnedReward?.Invoke(item),callbackOnMainThread);
			}

			public void onUserEarnedRewardFail(int errorCode, string errorMsg)
			{
				//string logString =" errorCode:" + errorCode + " errorMsg:" + errorMsg;
				//Debug.Log("Callback --> " + logString);
                UnityDispatcher.PostTask(
                    () => this.rewardedAd.OnUserEarnedRewardFail?.Invoke(errorCode, errorMsg),callbackOnMainThread);
			}
		}
    }
#endif
}
