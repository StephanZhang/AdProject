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
    public class PAGInterstitialAd
    {
		public UnityAction OnLoad;
		public UnityAction<int, string> OnLoadFailed;
		public UnityAction OnAdShowed;
		public UnityAction OnAdClicked;
		public UnityAction OnAdDismissed;

		private readonly AndroidJavaClass nativeClass;
		public AndroidJavaObject nativeAd;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdNative"/> class.
        /// </summary>
        public PAGInterstitialAd()
        {
            this.nativeClass = new AndroidJavaClass("com.bytedance.sdk.openadsdk.api.interstitial.PAGInterstitialAd");
        }

        /// <summary>
        /// Load the interstitial Ad asynchronously and notice on listener.
        /// </summary>
        public void Load(string adSlot, bool callbackOnMainThread = true)
        {
			var request = new AndroidJavaObject("com.bytedance.sdk.openadsdk.api.interstitial.PAGInterstitialRequest");
            var loadListener = new PAGInterstitialAdLoadListener(this, callbackOnMainThread);
            this.nativeClass.CallStatic("loadAd", adSlot, request, loadListener);
        }

        public void Show(bool callbackOnMainThread = true)
        {
			if (this.nativeAd != null)
			{
				var interactionListener = new PAGInterstitialAdInteractionListener(this, callbackOnMainThread);
				this.nativeAd.Call("setAdInteractionListener", interactionListener);

                var activity = Utils.GetActivity();
                activity.Call("runOnUiThread", new AndroidJavaRunnable(() => {
				    this.nativeAd.Call("show", activity);
                }));
			}
        }

        private sealed class PAGInterstitialAdLoadListener : AndroidJavaProxy
        {
            private readonly PAGInterstitialAd interstitialAd;
            private bool callbackOnMainThread;
            public PAGInterstitialAdLoadListener(PAGInterstitialAd interstitialAd, bool callbackOnMainThread)
                : base("com.bytedance.sdk.openadsdk.api.interstitial.PAGInterstitialAdLoadListener")
            {
                this.interstitialAd = interstitialAd;
                this.callbackOnMainThread = callbackOnMainThread;
            }

            public void onError(int code, string message)
            {
				this.interstitialAd.nativeAd = null;
                UnityDispatcher.PostTask(
                    () => this.interstitialAd.OnLoadFailed?.Invoke(code, message),callbackOnMainThread);
            }

			public void onAdLoaded(AndroidJavaObject ad)
			{
				this.interstitialAd.nativeAd = ad;
                UnityDispatcher.PostTask(
                    () => this.interstitialAd.OnLoad?.Invoke(),callbackOnMainThread);
			}
        }

		private sealed class PAGInterstitialAdInteractionListener : AndroidJavaProxy
		{
			private readonly PAGInterstitialAd interstitialAd;
			private bool callbackOnMainThread;

            public PAGInterstitialAdInteractionListener(PAGInterstitialAd interstitialAd, bool callbackOnMainThread)
                : base("com.bytedance.sdk.openadsdk.api.interstitial.PAGInterstitialAdInteractionListener")
            {
                this.interstitialAd = interstitialAd;
                this.callbackOnMainThread = callbackOnMainThread;
            }

			public void onAdShowed()
			{
				//Debug.Log("Callback --> interstitialAd onAdShowed");
                UnityDispatcher.PostTask(
                    () => this.interstitialAd.OnAdShowed?.Invoke(),callbackOnMainThread);
			}

			public void onAdClicked()
			{
				//Debug.Log("Callback --> interstitialAd onAdClicked");
                UnityDispatcher.PostTask(
                    () => this.interstitialAd.OnAdClicked?.Invoke(),callbackOnMainThread);
			}

			public void onAdDismissed()
			{
				//Debug.Log("Callback --> interstitialAd onAdDismissed");
                UnityDispatcher.PostTask(
                    () => this.interstitialAd.OnAdDismissed?.Invoke(),callbackOnMainThread);
			}
		}
    }
#endif
}
