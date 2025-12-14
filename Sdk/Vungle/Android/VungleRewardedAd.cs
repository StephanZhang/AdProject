//------------------------------------------------------------------------------
// Copyright (c) 2018-2019 Beijing Bytedance Technology Co., Ltd.
// All Right Reserved.
// Unauthorized copying of this file, via any medium is strictly prohibited.
// Proprietary and confidential.
//------------------------------------------------------------------------------

namespace Liftoff.Vungle
{
#if !UNITY_EDITOR && UNITY_ANDROID
    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.Events;

    /// <summary>
    /// The advertisement native object for android.
    /// </summary>
    public class VungleRewardedAd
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

		public AndroidJavaObject nativeAd;

        /// <summary>
        /// Load the reward video Ad asynchronously and notice on listener.
        /// </summary>
        public void Load(string adSlot, bool callbackOnMainThread = true)
        {
            var config = new AndroidJavaObject("com.vungle.ads.AdConfig");

            var listener = new VungleRewardedAdListener(this, callbackOnMainThread);

			this.nativeAd = new AndroidJavaObject("com.vungle.ads.RewardedAd", Utils.GetActivity(), adSlot, config);
			this.nativeAd.Call("setAdListener", listener);
            this.nativeAd.Call("load", "");
        }

        public void Show(bool callbackOnMainThread = true)
        {
			if (this.nativeAd != null)
			{
				AndroidJavaObject canPlayAd = this.nativeAd.Call<AndroidJavaObject>("canPlayAd");
                if (canPlayAd.Call<bool>("booleanValue"))
                {
                    var activity = Utils.GetActivity();
                    activity.Call("runOnUiThread", new AndroidJavaRunnable(() => {
				        this.nativeAd.Call("play", activity);
                    }));
                }
                else
                {
                    OnAdFailedToPlay?.Invoke(0, "VungleRewardedAd canPlayAd false");
                }
			}
        }

        private sealed class VungleRewardedAdListener : AndroidJavaProxy
        {
            private readonly VungleRewardedAd rewardedAd;
            private bool callbackOnMainThread;
            public VungleRewardedAdListener(VungleRewardedAd rewardedAd, bool callbackOnMainThread)
                : base("com.vungle.ads.RewardedAdListener")
            {
                this.rewardedAd = rewardedAd;
                this.callbackOnMainThread = callbackOnMainThread;
            }

			public void onAdClicked(AndroidJavaObject ad)
			{
				//Debug.Log("Callback --> rewardedAd onAdClicked");
                UnityDispatcher.PostTask(
                    () => this.rewardedAd.OnAdClicked?.Invoke(),callbackOnMainThread);
			}

			public void onAdEnd(AndroidJavaObject ad)
			{
				//Debug.Log("Callback --> rewardedAd onAdEnd");
                UnityDispatcher.PostTask(
                    () => this.rewardedAd.OnAdEnd?.Invoke(),callbackOnMainThread);
			}

            public void onAdFailedToLoad(AndroidJavaObject ad, AndroidJavaObject error)
            {
				var code = error.Call<int>("getCode");
				var message = error.Call<string>("getErrorMessage");
                //Debug.Log($"Callback --> rewardedAd onAdFailedToLoad {code} {message}");
                UnityDispatcher.PostTask(
                    () => this.rewardedAd.OnAdFailedToLoad?.Invoke(code, message),callbackOnMainThread);
            }

			public void onAdFailedToPlay(AndroidJavaObject ad, AndroidJavaObject error)
			{
				var code = error.Call<int>("getCode");
				var message = error.Call<string>("getErrorMessage");
                //Debug.Log($"Callback --> rewardedAd onAdFailedToPlay {code} {message}");
                UnityDispatcher.PostTask(
                    () => this.rewardedAd.OnAdFailedToPlay?.Invoke(code, message),callbackOnMainThread);
			}

			public void onAdImpression(AndroidJavaObject ad)
			{
				//Debug.Log("Callback --> rewardedAd onAdImpression");
                UnityDispatcher.PostTask(
                    () => this.rewardedAd.OnAdImpression?.Invoke(),callbackOnMainThread);
			}

			public void onAdLeftApplication(AndroidJavaObject ad)
			{
                //Debug.Log("Callback --> rewardedAd onAdLeftApplication");
                UnityDispatcher.PostTask(
                    () => this.rewardedAd.OnAdLeftApplication?.Invoke(),callbackOnMainThread);
			}

			public void onAdLoaded(AndroidJavaObject ad)
			{
                //Debug.Log("Callback --> rewardedAd onAdLoaded");
                UnityDispatcher.PostTask(
                    () => this.rewardedAd.OnAdLoaded?.Invoke(),callbackOnMainThread);
			}

			public void onAdStart(AndroidJavaObject ad)
			{
                //Debug.Log("Callback --> rewardedAd onAdStart");
                UnityDispatcher.PostTask(
                    () => this.rewardedAd.OnAdStart?.Invoke(),callbackOnMainThread);
			}

            public void onAdRewarded(AndroidJavaObject ad)
            {
                //Debug.Log("Callback --> rewardedAd onAdRewarded");
                UnityDispatcher.PostTask(
                    () => this.rewardedAd.OnAdRewarded?.Invoke(),callbackOnMainThread);
            }
        }
    }
#endif
}
