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
    public class PAGBannerAd
    {
		public UnityAction OnLoad;
		public UnityAction<int, string> OnLoadFailed;
		public UnityAction OnAdShowed;
		public UnityAction OnAdClicked;
		public UnityAction OnAdDismissed;

		private readonly AndroidJavaClass nativeClass;
		public AndroidJavaObject nativeAd;
		public AndroidJavaObject nativeAdLayout;
		
		private const int Banner_Width = 320;
		private const int Banner_Height = 50;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdNative"/> class.
        /// </summary>
        public PAGBannerAd()
        {
            this.nativeClass = new AndroidJavaClass("com.bytedance.sdk.openadsdk.api.banner.PAGBannerAd");
        }

        /// <summary>
        /// Load the banner Ad asynchronously and notice on listener.
        /// </summary>
        public void Load(string adSlot, bool callbackOnMainThread = true)
        {
			var size = new AndroidJavaObject("com.bytedance.sdk.openadsdk.api.banner.PAGBannerSize", Banner_Width, Banner_Height);
			var request = new AndroidJavaObject("com.bytedance.sdk.openadsdk.api.banner.PAGBannerRequest", size);
			var loadListener = new PAGBannerAdLoadListener(this, callbackOnMainThread);
			this.nativeClass.CallStatic("loadAd", adSlot, request, loadListener);
        }

        public void Show(bool callbackOnMainThread = true)
        {
			if (this.nativeAd != null)
			{
				var interactionListener = new PAGBannerAdInteractionListener(this, callbackOnMainThread);
				this.nativeAd.Call("setAdInteractionListener", interactionListener);

				AndroidJavaObject activity = Utils.GetActivity();
				activity.Call("runOnUiThread", new AndroidJavaRunnable(() =>
				{
					if (this.nativeAdLayout == null)
					{
						this.nativeAdLayout = new AndroidJavaObject("android.widget.LinearLayout", activity);
						this.nativeAdLayout.Call("setBackgroundColor", 0);

						AndroidJavaClass R = new AndroidJavaClass("android.R$id");
						AndroidJavaObject view = activity.Call<AndroidJavaObject> ("findViewById", R.GetStatic<int> ("content"));

						view.Call("addView", this.nativeAdLayout);
					}
					else
					{
						this.nativeAdLayout.Call("removeAllViews");
					}

					AndroidJavaObject context = activity.Call<AndroidJavaObject>("getApplicationContext");
					AndroidJavaObject resources = context.Call<AndroidJavaObject> ("getResources");
					AndroidJavaObject displayMetrics =
						resources.Call<AndroidJavaObject> ("getDisplayMetrics");
					float density = displayMetrics.Get<float> ("density");

					AndroidJavaObject layoutParams = new AndroidJavaObject("android.widget.LinearLayout$LayoutParams",
							(int)(Banner_Width * density),
							(int)(Banner_Height * density));

					float x = (Screen.width / density - Banner_Width) / 2;
					float y = Screen.height / density - Banner_Height;

					layoutParams.Call("setMargins", (int)(x * density), (int)(y * density), 0, 0);
					var adView = this.nativeAd.Call<AndroidJavaObject>("getBannerView");
					this.nativeAdLayout.Call("addView", adView, layoutParams);
				}));
			}
        }
		
		public void Hide()
		{
			AndroidJavaObject activity = Utils.GetActivity();
			activity.Call("runOnUiThread", new AndroidJavaRunnable(() =>
			{
				if (this.nativeAdLayout != null)
				{
					this.nativeAdLayout.Call("removeAllViews");
				}
				if (this.nativeAd != null)
				{
					this.nativeAd.Call("destroy");
				}
			}));
		}

        private sealed class PAGBannerAdLoadListener : AndroidJavaProxy
        {
            private readonly PAGBannerAd bannerAd;
            private bool callbackOnMainThread;
            public PAGBannerAdLoadListener(PAGBannerAd bannerAd, bool callbackOnMainThread)
                : base("com.bytedance.sdk.openadsdk.api.banner.PAGBannerAdLoadListener")
            {
                this.bannerAd = bannerAd;
                this.callbackOnMainThread = callbackOnMainThread;
            }

            public void onError(int code, string message)
            {
				this.bannerAd.nativeAd = null;
                UnityDispatcher.PostTask(
                    () => this.bannerAd.OnLoadFailed?.Invoke(code, message),callbackOnMainThread);
            }

			public void onAdLoaded(AndroidJavaObject ad)
			{
				this.bannerAd.nativeAd = ad;
                UnityDispatcher.PostTask(
                    () => this.bannerAd.OnLoad?.Invoke(),callbackOnMainThread);
			}
        }

		private sealed class PAGBannerAdInteractionListener : AndroidJavaProxy
		{
			private readonly PAGBannerAd bannerAd;
			private bool callbackOnMainThread;

            public PAGBannerAdInteractionListener(PAGBannerAd bannerAd, bool callbackOnMainThread)
                : base("com.bytedance.sdk.openadsdk.api.banner.PAGBannerAdInteractionListener")
            {
                this.bannerAd = bannerAd;
                this.callbackOnMainThread = callbackOnMainThread;
            }

			public void onAdShowed()
			{
				//Debug.Log("Callback --> bannerAd onAdShowed");
                UnityDispatcher.PostTask(
                    () => this.bannerAd.OnAdShowed?.Invoke(),callbackOnMainThread);
			}

			public void onAdClicked()
			{
				//Debug.Log("Callback --> bannerAd onAdClicked");
                UnityDispatcher.PostTask(
                    () => this.bannerAd.OnAdClicked?.Invoke(),callbackOnMainThread);
			}

			public void onAdDismissed()
			{
				//Debug.Log("Callback --> bannerAd onAdDismissed");
                UnityDispatcher.PostTask(
                    () => this.bannerAd.OnAdDismissed?.Invoke(),callbackOnMainThread);
			}
		}
    }
#endif
}
