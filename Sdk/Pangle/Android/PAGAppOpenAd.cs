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
    public class PAGAppOpenAd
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
        public PAGAppOpenAd()
        {
            this.nativeClass = new AndroidJavaClass("com.bytedance.sdk.openadsdk.api.open.PAGAppOpenAd");
        }

        /// <summary>
        /// Load the open Ad asynchronously and notice on listener.
        /// </summary>
        public void Load(string adSlot, bool callbackOnMainThread = true)
        {
			var request = new AndroidJavaObject("com.bytedance.sdk.openadsdk.api.open.PAGAppOpenRequest");
			request.Call("setTimeout", 3000);
            var loadListener = new PAGAppOpenAdLoadListener(this, callbackOnMainThread);
            this.nativeClass.CallStatic("loadAd", adSlot, request, loadListener);
        }

        public void Show(bool callbackOnMainThread = true)
        {
			if (this.nativeAd != null)
			{
				var interactionListener = new PAGAppOpenAdInteractionListener(this, callbackOnMainThread);
				this.nativeAd.Call("setAdInteractionListener", interactionListener);

                var activity = Utils.GetActivity();
                activity.Call("runOnUiThread", new AndroidJavaRunnable(() => {
				    this.nativeAd.Call("show", activity);
                }));
			}
        }

        private sealed class PAGAppOpenAdLoadListener : AndroidJavaProxy
        {
            private readonly PAGAppOpenAd appOpenAd;
            private bool callbackOnMainThread;
            public PAGAppOpenAdLoadListener(PAGAppOpenAd appOpenAd, bool callbackOnMainThread)
                : base("com.bytedance.sdk.openadsdk.api.open.PAGAppOpenAdLoadListener")
            {
                this.appOpenAd = appOpenAd;
                this.callbackOnMainThread = callbackOnMainThread;
            }

            public void onError(int code, string message)
            {
				this.appOpenAd.nativeAd = null;
                UnityDispatcher.PostTask(
                    () => this.appOpenAd.OnLoadFailed?.Invoke(code, message),callbackOnMainThread);
            }

			public void onAdLoaded(AndroidJavaObject ad)
			{
				this.appOpenAd.nativeAd = ad;
                UnityDispatcher.PostTask(
                    () => this.appOpenAd.OnLoad?.Invoke(),callbackOnMainThread);
			}
        }

		private sealed class PAGAppOpenAdInteractionListener : AndroidJavaProxy
		{
			private readonly PAGAppOpenAd appOpenAd;
			private bool callbackOnMainThread;

            public PAGAppOpenAdInteractionListener(PAGAppOpenAd appOpenAd, bool callbackOnMainThread)
                : base("com.bytedance.sdk.openadsdk.api.open.PAGAppOpenAdInteractionListener")
            {
                this.appOpenAd = appOpenAd;
                this.callbackOnMainThread = callbackOnMainThread;
            }

			public void onAdShowed()
			{
				//Debug.Log("Callback --> appOpenAd onAdShowed");
                UnityDispatcher.PostTask(
                    () => this.appOpenAd.OnAdShowed?.Invoke(),callbackOnMainThread);
			}

			public void onAdClicked()
			{
				//Debug.Log("Callback --> appOpenAd onAdClicked");
                UnityDispatcher.PostTask(
                    () => this.appOpenAd.OnAdClicked?.Invoke(),callbackOnMainThread);
			}

			public void onAdDismissed()
			{
				//Debug.Log("Callback --> appOpenAd onAdDismissed");
                UnityDispatcher.PostTask(
                    () => this.appOpenAd.OnAdDismissed?.Invoke(),callbackOnMainThread);
			}
		}
    }
#endif
}
