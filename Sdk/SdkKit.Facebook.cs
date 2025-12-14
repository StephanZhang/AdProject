using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Events;
using FrameWork.Tools;
#if FACEBOOK
using AudienceNetwork;
using AudienceNetwork.Utility;
#endif

namespace FrameWork.Kits.Sdk
{
    public partial class SdkKit : Singleton<SdkKit>
    {
#if FACEBOOK

#if UNITY_WEBGL
        FacebookInstantGameSdk facebookSdk;

        [DllImport("__Internal")]
        private static extern void LoadBannerAdFacebookWeb(string position);

        [DllImport("__Internal")]
        private static extern void ShowBannerAdFacebookWeb();

        [DllImport("__Internal")]
        private static extern void HideBannerAdFacebookWeb();

        //[DllImport("__Internal")]
        //private static extern void LoadRectangleBannerAdFacebookWeb(string position);

        //[DllImport("__Internal")]
        //private static extern void ShowRectangleBannerAdFacebookWeb();

        //[DllImport("__Internal")]
        //private static extern void HideRectangleBannerAdFacebookWeb();

        [DllImport("__Internal")]
        private static extern void LoadInterstitialAdFacebookWeb();

        [DllImport("__Internal")]
        private static extern void ShowInterstitialAdFacebookWeb();

        [DllImport("__Internal")]
        private static extern void LoadRewardedVideoAdFacebookWeb();

        [DllImport("__Internal")]
        private static extern void ShowRewardedVideoAdFacebookWeb();

        [DllImport("__Internal")]
        private static extern void LoadRewardedInterstitialAdFacebookWeb();

        [DllImport("__Internal")]
        private static extern void ShowRewardedInterstitialAdFacebookWeb();

#elif UNITY_ANDROID || UNITY_IOS
        private GameObject facebookGO;

        private AdPosition adPosition = AdPosition.BOTTOM;
        private AdView adView = null;

        private AdPosition rectanglePosition = AdPosition.BOTTOM;
        private AdView rectangleAdView = null;

        private InterstitialAd interstitialAd = null;
        private bool interstitialIsLoaded;
        private bool interstitialDidClose;

        private RewardedVideoAd rewardedVideoAd = null;
        private bool rewardedVideoIsLoaded;
        private bool rewardedVideoDidClose;

        private RewardedInterstitialAd rewardedInterstitialAd = null;
        private bool rewardedInterstitialIsLoaded;
        private bool rewardedInterstitialDidClose;

        private NativeAd nativeAd = null;

        private NativeBannerAd nativeBannerAd = null;
#endif

#if UNITY_ANDROID
        private const string FacebookRewardUnit = "1473270013692834_1476184756734693";
        private const string FacebookInterstitialUnit = "1473270013692834_1473354907017678";
        private const string FacebookBannerUnit = "1473270013692834_1476181173401718";
        private const string FacebookRectangleBannerUnit = "1473270013692834_1476183976734771";
        private const string FacebookRewardedInterstitialUnit = "1473270013692834_1476185073401328";
        private const string FacebookNativeUnit = "1473270013692834_1476184373401398";
        private const string FacebookNativeBannerUnit = "1473270013692834_1476184583401377";
        //private const string FacebookRewardUnit = "VID_HD_16_9_15S_LINK#1473270013692834_1476184756734693";
        //private const string FacebookInterstitialUnit = "VID_HD_16_9_15S_LINK#1473270013692834_1473354907017678";
        //private const string FacebookBannerUnit = "IMG_16_9_APP_INSTALL#1473270013692834_1476181173401718";
        //private const string FacebookRectangleBannerUnit = "1473270013692834_1476183976734771";
        //private const string FacebookRewardedInterstitialUnit = "1473270013692834_1476185073401328";
        //private const string FacebookNativeUnit = "1473270013692834_1476184373401398";
        //private const string FacebookNativeBannerUnit = "1473270013692834_1476184583401377";
#elif UNITY_IOS
        private const string FacebookRewardUnit = "1451477165902171_1484046959311858";
        private const string FacebookInterstitialUnit = "1451477165902171_1484047212645166";
        private const string FacebookBannerUnit = "1451477165902171_1484046729311881";
        private const string FacebookRectangleBannerUnit = "1451477165902171_1484047409311813";
        private const string FacebookRewardedInterstitialUnit = "1451477165902171_1484047709311783";
        private const string FacebookNativeUnit = "1451477165902171_1484047499311804";
        private const string FacebookNativeBannerUnit = "1451477165902171_1484047632645124";
#else
        private const string FacebookRewardUnit = "unused";
        private const string FacebookInterstitialUnit = "unused";
        private const string FacebookBannerUnit = "unused";
        private const string FacebookRectangleBannerUnit = "unused";
        private const string FacebookRewardedInterstitialUnit = "unused";
        private const string FacebookNativeUnit = "unused";
        private const string FacebookNativeBannerUnit = "unused";
#endif

        private void InitSdkFacebook()
        {
#if UNITY_WEBGL
            GameObject gameObject = new GameObject("FacebookInstantGameSdk");
            gameObject.AddComponent<DontDestroyIt>();
            facebookSdk = gameObject.AddComponent<FacebookInstantGameSdk>();

            facebookSdk.OnLoadBannerAdEvent = OnLoadBannerAd;
            facebookSdk.OnShowBannerAdEvent = OnShowBannerAd;
            //facebookSdk.OnLoadRectangleBannerAdEvent = OnLoadRectangleBannerAd;
            //facebookSdk.OnShowRectangleBannerAdEvent = OnShowRectangleBannerAd;
            facebookSdk.OnLoadInterstitialAdEvent = OnLoadInterstitialAd;
            facebookSdk.OnShowInterstitialAdEvent = OnShowInterstitialAd;
            facebookSdk.OnLoadRewardedVideoAdEvent = OnLoadRewardedVideoAd;
            facebookSdk.OnShowRewardedVideoAdEvent = OnShowRewardedVideoAd;
            facebookSdk.OnLoadRewardedInterstitialAdEvent = OnLoadRewardedInterstitialAd;
            facebookSdk.OnShowRewardedInterstitialAdEvent = OnShowRewardedInterstitialAd;

#elif UNITY_ANDROID || UNITY_IOS
            facebookGO = new GameObject("FacebookGameSdk");
            facebookGO.AddComponent<DontDestroyIt>();
            facebookGO.AddComponent<AdHandler>();
            AudienceNetworkAds.Initialize();
            //AdSettings.AddTestDevice("028aaa5b-439d-4d8b-9fde-f05c71bcb29e");
#endif
            OnInitSdk?.Invoke(Sdk_Facebook, true);
        }

        private void VibrateLongFacebook()
        {
            //var option = new WeChatWASM.VibrateLongOption();
            //WeChatWASM.WX.VibrateLong(option);
        }

        private void VibrateShortFacebook(VibrateType type)
        {
            //var option = new WeChatWASM.VibrateShortOption();
            //switch (type)
            //{
            //    case VibrateType.Light:
            //        option.type = "light";
            //        break;
            //    case VibrateType.Medium:
            //        option.type = "medium";
            //        break;
            //    case VibrateType.Heavy:
            //        option.type = "heavy";
            //        break;
            //}

            //WeChatWASM.WX.VibrateShort(option);
        }

        private Rect GetSafeAreaFacebook()
        {
            //var info = WeChatWASM.WX.GetWindowInfo();
            //if (info != null)
            //{
            //    float left = (float)info.safeArea.left;
            //    float right = (float)info.safeArea.right;
            //    float bottom = (float)info.safeArea.bottom;
            //    float top = (float)info.safeArea.top;
            //    if (bottom > top)
            //    {
            //        top = (float)info.safeArea.bottom;
            //        bottom = (float)info.safeArea.top;
            //    }
            //    return new Rect(left, bottom, right - left, top - bottom);
            //}
            //else
            {
                return Screen.safeArea;
            }
        }

        private float GetScreenWidthFacebook()
        {
            //var info = WeChatWASM.WX.GetWindowInfo();
            //if (info != null)
            //{
            //    return (float)info.windowWidth;
            //}
            //else
            {
                return Screen.width;
            }
        }

        private float GetScreenHeightFacebook()
        {
            //var info = WeChatWASM.WX.GetWindowInfo();
            //if (info != null)
            //{
            //    return (float)info.windowHeight;
            //}
            //else
            {
                return Screen.height;
            }
        }

        private void LoadBannerAdFacebook(string position)
        {
#if UNITY_WEBGL
            LoadBannerAdFacebookWeb(position);
#elif UNITY_ANDROID || UNITY_IOS
            if (position == "bottom")
            {
                adPosition = AdPosition.BOTTOM;
            }
            else if (position == "top")
            {
                adPosition = AdPosition.TOP;
            }

            if (adView != null)
            {
                adView.Dispose();
                adView = null;
            }

            adView = new AdView(FacebookBannerUnit, AdSize.BANNER_HEIGHT_50);
            adView.Register(facebookGO);

            // Set delegates to get notified on changes or when the user interacts
            // with the ad.
            adView.AdViewDidLoad = delegate ()
            {
                OnLoadBannerAd?.Invoke(Sdk_Facebook, true);
                Debug.Log("Banner loaded");
            };
            adView.AdViewDidFailWithError = delegate (string error)
            {
                OnLoadBannerAd?.Invoke(Sdk_Facebook, false);
                Debug.Log("Banner failed to load with error: " + error);
                Logger.Instance.Report($"LoadBannerAdFacebook ErrCode:0 ErrMsg:{error}");
            };
            adView.AdViewWillLogImpression = delegate ()
            {
                Debug.Log("Banner logged impression.");
            };
            adView.AdViewDidClick = delegate ()
            {
                Debug.Log("Banner clicked.");
                OnClickBannerAd?.Invoke(Sdk_Facebook, true);
            };

            // Initiate a request to load an ad.
            adView.LoadAd();
#endif
        }

        private void ShowBannerAdFacebook()
        {
#if UNITY_WEBGL
            ShowBannerAdFacebookWeb();
#elif UNITY_ANDROID || UNITY_IOS
            if (adView != null)
            {
                adView.Show(adPosition);
                OnShowBannerAd?.Invoke(Sdk_Facebook, true);
            }
            else
            {
                OnShowBannerAd?.Invoke(Sdk_Facebook, false);
            }
#endif
        }

        private void HideBannerAdFacebook()
        {
#if UNITY_WEBGL
            HideBannerAdFacebookWeb();
#elif UNITY_ANDROID || UNITY_IOS
#endif
        }

        private void LoadRectangleBannerAdFacebook(string position)
        {
#if UNITY_WEBGL
            //LoadRectangleBannerAdFacebook(position);
#elif UNITY_ANDROID || UNITY_IOS
            if (position == "bottom")
            {
                rectanglePosition = AdPosition.BOTTOM;
            }
            else if (position == "top")
            {
                rectanglePosition = AdPosition.TOP;
            }

            if (rectangleAdView != null)
            {
                rectangleAdView.Dispose();
                rectangleAdView = null;
            }

            rectangleAdView = new AdView(FacebookBannerUnit, AdSize.RECTANGLE_HEIGHT_250);
            rectangleAdView.Register(facebookGO);

            // Set delegates to get notified on changes or when the user interacts
            // with the ad.
            rectangleAdView.AdViewDidLoad = delegate ()
            {
                Debug.Log("Banner loaded");
                OnLoadRectangleBannerAd?.Invoke(Sdk_Facebook, true);
            };
            rectangleAdView.AdViewDidFailWithError = delegate (string error)
            {
                Debug.Log("Banner failed to load with error: " + error);
                OnLoadRectangleBannerAd?.Invoke(Sdk_Facebook, false);
                Logger.Instance.Report($"LoadRectangleBannerAdFacebook ErrCode:0 ErrMsg:{error}");
            };
            rectangleAdView.AdViewWillLogImpression = delegate ()
            {
                Debug.Log("Banner logged impression.");
            };
            rectangleAdView.AdViewDidClick = delegate ()
            {
                Debug.Log("Banner clicked.");
                OnClickRectangleBannerAd?.Invoke(Sdk_Facebook, true);
            };

            // Initiate a request to load an ad.
            rectangleAdView.LoadAd();
#endif
        }

        private void ShowRectangleBannerAdFacebook()
        {
#if UNITY_WEBGL
            //ShowRectangleBannerAdFacebook();
#elif UNITY_ANDROID || UNITY_IOS
            if (rectangleAdView != null)
            {
                rectangleAdView.Show(rectanglePosition);
                OnShowRectangleBannerAd?.Invoke(Sdk_Facebook, true);
            }
            else
            {
                OnShowRectangleBannerAd?.Invoke(Sdk_Facebook, false);
            }
#endif
        }

        private void HideRectangleBannerAdFacebook()
        {
        }

        private void LoadInterstitialAdFacebook()
        {
#if UNITY_WEBGL
            LoadInterstitialAdFacebookWeb();
#elif UNITY_ANDROID || UNITY_IOS

            if (interstitialAd != null)
            {
                interstitialAd.Dispose();
                interstitialAd = null;
            }

            interstitialAd = new InterstitialAd(FacebookInterstitialUnit);
            interstitialAd.Register(facebookGO);

            // Set delegates to get notified on changes or when the user interacts with the ad.
            interstitialAd.InterstitialAdDidLoad = delegate ()
            {
                Debug.Log("Interstitial ad loaded.");
                interstitialIsLoaded = true;
                interstitialDidClose = false;
                OnLoadInterstitialAd?.Invoke(Sdk_Facebook, true);
            };
            interstitialAd.InterstitialAdDidFailWithError = delegate (string error)
            {
                Debug.Log("Interstitial ad failed to load with error: " + error);
                OnLoadInterstitialAd?.Invoke(Sdk_Facebook, false);
                Logger.Instance.Report($"LoadInterstitialAdFacebook ErrCode:0 ErrMsg:{error}");
            };
            interstitialAd.InterstitialAdWillLogImpression = delegate ()
            {
                Debug.Log("Interstitial ad logged impression.");
            };
            interstitialAd.InterstitialAdDidClick = delegate ()
            {
                Debug.Log("Interstitial ad clicked.");
                OnClickInterstitialAd?.Invoke(Sdk_Facebook, true);
            };
            interstitialAd.InterstitialAdDidClose = delegate ()
            {
                Debug.Log("Interstitial ad did close.");
                interstitialDidClose = true;
                if (interstitialAd != null)
                {
                    interstitialAd.Dispose();
                    interstitialAd = null;
                }
                OnCloseInterstitialAd?.Invoke(Sdk_Facebook, true);
            };

#if UNITY_ANDROID
            /*
             * Only relevant to Android.
             * This callback will only be triggered if the Interstitial activity has
             * been destroyed without being properly closed. This can happen if an
             * app with launchMode:singleTask (such as a Unity game) goes to
             * background and is then relaunched by tapping the icon.
             */
            interstitialAd.interstitialAdActivityDestroyed = delegate() {
                if (!interstitialDidClose) {
                    Debug.Log("Interstitial activity destroyed without being closed first.");
                    Debug.Log("Game should resume.");
                }
            };
#endif

            // Initiate the request to load the ad.
            interstitialAd.LoadAd();
#endif
        }

        private void ShowInterstitialAdFacebook()
        {
#if UNITY_WEBGL
            ShowInterstitialAdFacebookWeb();
#elif UNITY_ANDROID || UNITY_IOS
            if (interstitialIsLoaded)
            {
                interstitialAd.Show();
                interstitialIsLoaded = false;
                OnShowInterstitialAd?.Invoke(Sdk_Facebook, true);
            }
            else
            {
                OnShowInterstitialAd?.Invoke(Sdk_Facebook, false);
            }
#endif
        }

        private void LoadRewardedVideoAdFacebook()
        {
#if UNITY_WEBGL
            LoadRewardedVideoAdFacebookWeb();
#elif UNITY_ANDROID || UNITY_IOS

            if (rewardedVideoAd != null)
            {
                rewardedVideoAd.Dispose();
                rewardedVideoAd = null;
            }

            rewardedVideoAd = new RewardedVideoAd(FacebookRewardUnit);

            rewardedVideoAd.Register(facebookGO);

            // Set delegates to get notified on changes or when the user interacts with the ad.
            rewardedVideoAd.RewardedVideoAdDidLoad = delegate ()
            {
                Debug.Log("RewardedVideo ad loaded.");
                rewardedVideoIsLoaded = true;
                rewardedVideoDidClose = false;
                OnLoadRewardedVideoAd?.Invoke(Sdk_Facebook, true);
            };
            rewardedVideoAd.RewardedVideoAdDidFailWithError = delegate (string error)
            {
                Debug.Log("RewardedVideo ad failed to load with error: " + error);
                OnLoadRewardedVideoAd?.Invoke(Sdk_Facebook, false);
                Logger.Instance.Report($"LoadRewardedVideoAdFacebook ErrCode:0 ErrMsg:{error}");
            };
            rewardedVideoAd.RewardedVideoAdWillLogImpression = delegate ()
            {
                Debug.Log("RewardedVideo ad logged impression.");
            };
            rewardedVideoAd.RewardedVideoAdDidClick = delegate ()
            {
                Debug.Log("RewardedVideo ad clicked.");
                OnClickRewardedVideoAd?.Invoke(Sdk_Facebook, true);
            };

            // For S2S validation you need to register the following two callback
            // Refer to documentation here:
            // https://developers.facebook.com/docs/audience-network/android/rewarded-video#server-side-reward-validation
            // https://developers.facebook.com/docs/audience-network/ios/rewarded-video#server-side-reward-validation
            rewardedVideoAd.RewardedVideoAdDidSucceed = delegate ()
            {
                Debug.Log("Rewarded video ad validated by server");
            };

            rewardedVideoAd.rewardedVideoAdComplete = delegate ()
            {
                Debug.Log("Rewarded video ad complete");
                OnShowRewardedVideoAd?.Invoke(Sdk_Facebook, true);
            };

            rewardedVideoAd.RewardedVideoAdDidFail = delegate ()
            {
                Debug.Log("Rewarded video ad not validated, or no response from server");
                OnShowRewardedVideoAd?.Invoke(Sdk_Facebook, false);
            };

            rewardedVideoAd.RewardedVideoAdDidClose = delegate ()
            {
                Debug.Log("Rewarded video ad did close.");
                rewardedVideoDidClose = true;
                if (rewardedVideoAd != null)
                {
                    rewardedVideoAd.Dispose();
                    rewardedVideoAd = null;
                }
                OnCloseRewardedVideoAd?.Invoke(Sdk_Facebook, true);
            };

#if UNITY_ANDROID
            /*
             * Only relevant to Android.
             * This callback will only be triggered if the Rewarded Video activity
             * has been destroyed without being properly closed. This can happen if
             * an app with launchMode:singleTask (such as a Unity game) goes to
             * background and is then relaunched by tapping the icon.
             */
            rewardedVideoAd.RewardedVideoAdActivityDestroyed = delegate ()
            {
                if (!rewardedVideoDidClose)
                {
                    Debug.Log("Rewarded video activity destroyed without being closed first.");
                    Debug.Log("Game should resume. User should not get a reward.");
                }
            };
#endif

            // Initiate the request to load the ad.
            rewardedVideoAd.LoadAd();
#endif
        }

        private void ShowRewardedVideoAdFacebook()
        {
#if UNITY_WEBGL
            ShowRewardedVideoAdFacebookWeb();
#elif UNITY_ANDROID || UNITY_IOS
            if (rewardedVideoIsLoaded)
            {
                rewardedVideoAd.Show();
                rewardedVideoIsLoaded = false;
            }
            else
            {
                OnShowRewardedVideoAd?.Invoke(Sdk_Facebook, false);
            }
#endif
        }

        private void LoadRewardedInterstitialAdFacebook()
        {
#if UNITY_WEBGL
            LoadRewardedInterstitialAdFacebookWeb();
#elif UNITY_ANDROID || UNITY_IOS
            if (rewardedInterstitialAd != null)
            {
                rewardedInterstitialAd.Dispose();
                rewardedInterstitialAd = null;
            }

            rewardedInterstitialAd = new RewardedInterstitialAd(FacebookRewardedInterstitialUnit);

            rewardedInterstitialAd.Register(facebookGO);

            // Set delegates to get notified on changes or when the user interacts with the ad.
            rewardedInterstitialAd.RewardedInterstitialAdDidLoad = delegate ()
            {
                Debug.Log("RewardedInterstitial ad loaded.");
                rewardedInterstitialIsLoaded = true;
                rewardedInterstitialDidClose = false;
                OnLoadRewardedInterstitialAd?.Invoke(Sdk_Facebook, true);
            };
            rewardedInterstitialAd.RewardedInterstitialAdDidFailWithError = delegate (string error)
            {
                Debug.Log("RewardedInterstitial ad failed to load with error: " + error);
                OnLoadRewardedInterstitialAd?.Invoke(Sdk_Facebook, false);
                Logger.Instance.Report($"LoadRewardedInterstitialAdFacebook ErrCode:0 ErrMsg:{error}");
            };
            rewardedInterstitialAd.RewardedInterstitialAdWillLogImpression = delegate ()
            {
                Debug.Log("RewardedInterstitial ad logged impression.");
            };
            rewardedInterstitialAd.RewardedInterstitialAdDidClick = delegate ()
            {
                Debug.Log("RewardedInterstitial ad clicked.");
                OnClickRewardedInterstitialAd?.Invoke(Sdk_Facebook, true);
            };

            rewardedInterstitialAd.RewardedInterstitialAdDidSucceed = delegate ()
            {
                Debug.Log("Rewarded interstitial ad validated by server");
                OnShowRewardedInterstitialAd?.Invoke(Sdk_Facebook, false);
            };

            rewardedInterstitialAd.RewardedInterstitialAdDidFail = delegate ()
            {
                Debug.Log("Rewarded interstitial ad not validated, or no response from server");
                OnShowRewardedInterstitialAd?.Invoke(Sdk_Facebook, false);
            };

            rewardedInterstitialAd.RewardedInterstitialAdDidClose = delegate ()
            {
                Debug.Log("Rewarded interstitial ad did close.");
                rewardedInterstitialDidClose = true;
                if (rewardedInterstitialAd != null)
                {
                    rewardedInterstitialAd.Dispose();
                    rewardedInterstitialAd = null;
                }
            };

#if UNITY_ANDROID
            rewardedInterstitialAd.RewardedInterstitialAdActivityDestroyed = delegate ()
            {
                if (!rewardedInterstitialDidClose)
                {
                    Debug.Log("Rewarded interstitial activity destroyed without being closed first.");
                    Debug.Log("Game should resume. User should not get a reward.");
                }
            };
#endif

            // Initiate the request to load the ad.
            rewardedInterstitialAd.LoadAd();
#endif
        }

        private void ShowRewardedInterstitialAdFacebook()
        {
#if UNITY_WEBGL
            ShowRewardedInterstitialAdFacebookWeb();
#elif UNITY_ANDROID || UNITY_IOS
            if (rewardedInterstitialIsLoaded)
            {
                rewardedInterstitialAd.Show();
                rewardedInterstitialIsLoaded = false;
            }
            else
            {
                OnShowRewardedInterstitialAd?.Invoke(Sdk_Facebook, false);
            }
#endif
        }

        private void LoadNativeAdFacebook()
        {
#if UNITY_WEBGL
#elif UNITY_ANDROID || UNITY_IOS

            if (nativeAd != null)
            {
                nativeAd.Dispose();
                nativeAd = null;
            }

            nativeAd = new NativeAd(FacebookNativeUnit, AdSize.BANNER_HEIGHT_50);
            nativeAd.Register(facebookGO);

            // Set delegates to get notified on changes or when the user interacts
            // with the ad.
            nativeAd.NativeAdDidLoad = delegate ()
            {
                Debug.Log("Native loaded");
                OnLoadNativeAd?.Invoke(Sdk_Facebook, true);
            };
            nativeAd.NativeAdDidFailWithError = delegate (string error)
            {
                Debug.Log("Native failed to load with error: " + error);
                OnLoadNativeAd?.Invoke(Sdk_Facebook, false);
                Logger.Instance.Report($"LoadNativeAdFacebook ErrCode:0 ErrMsg:{error}");
            };
            nativeAd.NativeAdWillLogImpression = delegate ()
            {
                Debug.Log("Native logged impression.");
            };
            nativeAd.NativeAdDidClick = delegate ()
            {
                Debug.Log("Native clicked.");
                OnClickNativeAd.Invoke(Sdk_Facebook, true);
            };

            // Initiate a request to load an ad.
            nativeAd.LoadAd();
#endif
        }

        private void ShowNativeAdFacebook()
        {
#if UNITY_WEBGL
#elif UNITY_ANDROID || UNITY_IOS
            if (nativeAd != null)
            {
                nativeAd.Show(AdPosition.BOTTOM);
                OnShowNativeAd?.Invoke(Sdk_Facebook, true);
            }
            else
            {
                OnShowNativeAd?.Invoke(Sdk_Facebook, false);
            }
#endif
        }

        private void LoadNativeBannerAdFacebook()
        {
#if UNITY_WEBGL
#elif UNITY_ANDROID || UNITY_IOS

            if (nativeBannerAd != null)
            {
                nativeBannerAd.Dispose();
                nativeBannerAd = null;
            }

            nativeBannerAd = new NativeBannerAd(FacebookNativeBannerUnit, AdSize.BANNER_HEIGHT_50);
            nativeBannerAd.Register(facebookGO);

            // Set delegates to get notified on changes or when the user interacts
            // with the ad.
            nativeBannerAd.NativeBannerAdDidLoad = delegate ()
            {
                Debug.Log("Native Banner loaded");
                OnLoadNativeBannerAd?.Invoke(Sdk_Facebook, true);
            };
            nativeBannerAd.NativeBannerAdDidFailWithError = delegate (string error)
            {
                Debug.Log("Native Banner failed to load with error: " + error);
                OnLoadNativeBannerAd?.Invoke(Sdk_Facebook, false);
                Logger.Instance.Report($"LoadNativeBannerAdFacebook ErrCode:0 ErrMsg:{error}");
            };
            nativeBannerAd.NativeBannerAdWillLogImpression = delegate ()
            {
                Debug.Log("Native Banner logged impression.");
            };
            nativeBannerAd.NativeBannerAdDidClick = delegate ()
            {
                Debug.Log("Native Banner clicked.");
                OnClickNativeBannerAd?.Invoke(Sdk_Facebook, true);
            };

            // Initiate a request to load an ad.
            nativeBannerAd.LoadAd();
#endif
        }

        private void ShowNativeBannerAdFacebook()
        {
#if UNITY_WEBGL
#elif UNITY_ANDROID || UNITY_IOS
            if (nativeBannerAd != null)
            {
                nativeBannerAd.Show(AdPosition.BOTTOM);
                OnShowNativeBannerAd?.Invoke(Sdk_Facebook, true);
            }
            else
            {
                OnShowNativeBannerAd?.Invoke(Sdk_Facebook, false);
            }
#endif
        }

#endif
    }
}