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
    public class VungleBannerAd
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
		public AndroidJavaObject nativeAdLayout;
		
		private const int Banner_Width = 320;
		private const int Banner_Height = 50;

        /// <summary>
        /// Load the banner Ad asynchronously and notice on listener.
        /// </summary>
        public void Load(string adSlot, bool callbackOnMainThread = true)
        {
			var size = new AndroidJavaObject("com.vungle.ads.VungleAdSize", Banner_Width, Banner_Height);

			var listener = new VungleBannerAdListener(this, callbackOnMainThread);

			this.nativeAd = new AndroidJavaObject("com.vungle.ads.VungleBannerView", Utils.GetActivity(), adSlot, size);
			this.nativeAd.Call("setAdListener", listener);
			this.nativeAd.Call("load", "");
        }

        public void Show()
        {
			if (this.nativeAd != null)
			{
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
					this.nativeAdLayout.Call("addView", this.nativeAd, layoutParams);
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
					this.nativeAd.Call("finishAd");
					this.nativeAd = null;
				}
			}));
		}

        private sealed class VungleBannerAdListener : AndroidJavaProxy
        {
            private readonly VungleBannerAd bannerAd;
            private bool callbackOnMainThread;
            public VungleBannerAdListener(VungleBannerAd bannerAd, bool callbackOnMainThread)
                : base("com.vungle.ads.BannerAdListener")
            {
                this.bannerAd = bannerAd;
                this.callbackOnMainThread = callbackOnMainThread;
            }

			public void onAdClicked(AndroidJavaObject ad)
			{
				//Debug.Log("Callback --> bannerAd onAdClicked");
                UnityDispatcher.PostTask(
                    () => this.bannerAd.OnAdClicked?.Invoke(),callbackOnMainThread);
			}

			public void onAdEnd(AndroidJavaObject ad)
			{
				//Debug.Log("Callback --> bannerAd onAdEnd");
                UnityDispatcher.PostTask(
                    () => this.bannerAd.OnAdEnd?.Invoke(),callbackOnMainThread);
			}

            public void onAdFailedToLoad(AndroidJavaObject ad, AndroidJavaObject error)
            {
				var code = error.Call<int>("getCode");
				var message = error.Call<string>("getErrorMessage");
				//Debug.Log($"Callback --> bannerAd onAdFailedToLoad {code} {message}");
                UnityDispatcher.PostTask(
                    () => this.bannerAd.OnAdFailedToLoad?.Invoke(code, message),callbackOnMainThread);
            }

			public void onAdFailedToPlay(AndroidJavaObject ad, AndroidJavaObject error)
			{
				var code = error.Call<int>("getCode");
				var message = error.Call<string>("getErrorMessage");
				//Debug.Log($"Callback --> bannerAd onAdFailedToPlay {code} {message}");
                UnityDispatcher.PostTask(
                    () => this.bannerAd.OnAdFailedToPlay?.Invoke(code, message),callbackOnMainThread);
			}

			public void onAdImpression(AndroidJavaObject ad)
			{
				//Debug.Log("Callback --> bannerAd onAdImpression");
                UnityDispatcher.PostTask(
                    () => this.bannerAd.OnAdImpression?.Invoke(),callbackOnMainThread);
			}

			public void onAdLeftApplication(AndroidJavaObject ad)
			{
				//Debug.Log("Callback --> bannerAd onAdLeftApplication");
                UnityDispatcher.PostTask(
                    () => this.bannerAd.OnAdLeftApplication?.Invoke(),callbackOnMainThread);
			}

			public void onAdLoaded(AndroidJavaObject ad)
			{
				//Debug.Log("Callback --> bannerAd onAdLoaded");
                UnityDispatcher.PostTask(
                    () => this.bannerAd.OnAdLoaded?.Invoke(),callbackOnMainThread);
			}

			public void onAdStart(AndroidJavaObject ad)
			{
				//Debug.Log("Callback --> bannerAd onAdStart");
                UnityDispatcher.PostTask(
                    () => this.bannerAd.OnAdStart?.Invoke(),callbackOnMainThread);
			}
        }
    }
#endif
}
