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
    public class VungleInterstitialAd
    {
		public UnityAction OnAdClicked;
		public UnityAction OnAdEnd;
		public UnityAction<int, string> OnAdFailedToLoad;
		public UnityAction<int, string> OnAdFailedToPlay;
		public UnityAction OnAdImpression;
		public UnityAction OnAdLeftApplication;
		public UnityAction OnAdLoaded;
		public UnityAction OnAdStart;

		public AndroidJavaObject nativeAd;

        /// <summary>
        /// Load the interstitial Ad asynchronously and notice on listener.
        /// </summary>
        public void Load(string adSlot, bool callbackOnMainThread = true)
        {
            var config = new AndroidJavaObject("com.vungle.ads.AdConfig");

            var listener = new VungleInterstitialAdListener(this, callbackOnMainThread);

			this.nativeAd = new AndroidJavaObject("com.vungle.ads.InterstitialAd", Utils.GetActivity(), adSlot, config);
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
                    OnAdFailedToPlay?.Invoke(0, "VungleInterstitialAd canPlayAd false");
                }
			}
        }

        private sealed class VungleInterstitialAdListener : AndroidJavaProxy
        {
            private readonly VungleInterstitialAd interstitialAd;
            private bool callbackOnMainThread;
            public VungleInterstitialAdListener(VungleInterstitialAd interstitialAd, bool callbackOnMainThread)
                : base("com.vungle.ads.InterstitialAdListener")
            {
                this.interstitialAd = interstitialAd;
                this.callbackOnMainThread = callbackOnMainThread;
            }

			public void onAdClicked(AndroidJavaObject ad)
			{
				//Debug.Log("Callback --> interstitialAd onAdClicked");
                UnityDispatcher.PostTask(
                    () => this.interstitialAd.OnAdClicked?.Invoke(),callbackOnMainThread);
			}

			public void onAdEnd(AndroidJavaObject ad)
			{
				//Debug.Log("Callback --> interstitialAd onAdEnd");
                UnityDispatcher.PostTask(
                    () => this.interstitialAd.OnAdEnd?.Invoke(),callbackOnMainThread);
			}

            public void onAdFailedToLoad(AndroidJavaObject ad, AndroidJavaObject error)
            {
				var code = error.Call<int>("getCode");
				var message = error.Call<string>("getErrorMessage");
                //Debug.Log($"Callback --> interstitialAd onAdFailedToLoad {code} {message}");
                UnityDispatcher.PostTask(
                    () => this.interstitialAd.OnAdFailedToLoad?.Invoke(code, message),callbackOnMainThread);
            }

			public void onAdFailedToPlay(AndroidJavaObject ad, AndroidJavaObject error)
			{
				var code = error.Call<int>("getCode");
				var message = error.Call<string>("getErrorMessage");
                //Debug.Log($"Callback --> interstitialAd onAdFailedToPlay {code} {message}");
                UnityDispatcher.PostTask(
                    () => this.interstitialAd.OnAdFailedToPlay?.Invoke(code, message),callbackOnMainThread);
			}

			public void onAdImpression(AndroidJavaObject ad)
			{
				//Debug.Log("Callback --> interstitialAd onAdImpression");
                UnityDispatcher.PostTask(
                    () => this.interstitialAd.OnAdImpression?.Invoke(),callbackOnMainThread);
			}

			public void onAdLeftApplication(AndroidJavaObject ad)
			{
                //Debug.Log("Callback --> interstitialAd onAdLeftApplication");
                UnityDispatcher.PostTask(
                    () => this.interstitialAd.OnAdLeftApplication?.Invoke(),callbackOnMainThread);
			}

			public void onAdLoaded(AndroidJavaObject ad)
			{
                //Debug.Log("Callback --> interstitialAd onAdLoaded");
                UnityDispatcher.PostTask(
                    () => this.interstitialAd.OnAdLoaded?.Invoke(),callbackOnMainThread);
			}

			public void onAdStart(AndroidJavaObject ad)
			{
                //Debug.Log("Callback --> interstitialAd onAdStart");
                UnityDispatcher.PostTask(
                    () => this.interstitialAd.OnAdStart?.Invoke(),callbackOnMainThread);
			}
        }
    }
#endif
}
