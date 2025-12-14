using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Events;
using FrameWork.Tools;
#if ADMOB
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
#endif

namespace FrameWork.Kits.Sdk
{
    public partial class SdkKit : Singleton<SdkKit>
    {
#if ADMOB
        private int admobSdkInitializedState = -1;//0--unconsent 1--consen

#if UNITY_ANDROID
        private const string ADMobRewardUnit = "ca-app-pub-1137579069224148/8036371644";
        private const string ADMobInterstitialUnit = "ca-app-pub-1137579069224148/7772949089";
        private const string ADMobBannerUnit = "ca-app-pub-1137579069224148/2129740167";
        private const string ADMobRewardedInterstitialUnit = "ca-app-pub-1137579069224148/5366293502";
        private const string ADMobOpenUnit = "ca-app-pub-1137579069224148/8401287438";
        private const string ADMobNativeOverlayUnit = "ca-app-pub-1137579069224148/8085592662";
#elif UNITY_IOS
        private const string ADMobRewardUnit = "ca-app-pub-1137579069224148/8036371644";
        private const string ADMobInterstitialUnit = "ca-app-pub-1137579069224148/7772949089";
        private const string ADMobBannerUnit = "ca-app-pub-1137579069224148/2129740167";
        private const string ADMobRewardedInterstitialUnit = "ca-app-pub-1137579069224148/5366293502";
        private const string ADMobOpenUnit = "ca-app-pub-1137579069224148/8401287438";
        private const string ADMobNativeOverlayUnit = "ca-app-pub-1137579069224148/8085592662";
#else
        private const string ADMobRewardUnit = "unused";
        private const string ADMobInterstitialUnit = "unused";
        private const string ADMobBannerUnit = "unused";
        private const string ADMobRewardedInterstitialUnit = "unused";
        private const string ADMobOpenUnit = "unused";
        private const string ADMobNativeOverlayUnit = "unused";
#endif

        private RewardedAd admobRewardedAd = null;

        private InterstitialAd admobInterstitialAd = null;

        private BannerView _bannerView = null;

        private RewardedInterstitialAd _rewardedInterstitialAd = null;

        private AppOpenAd _appOpenAd = null;

        private NativeOverlayAd _nativeOverlayAd = null;

        GoogleMobileAdsConsentController consentController;
        private void InitSdkAdmob()
        {
            GameObject gameObject = new GameObject("GoogleMobileAdsConsentController");
            gameObject.AddComponent<DontDestroyIt>();
            consentController = gameObject.AddComponent<GoogleMobileAdsConsentController>();
            consentController.GatherConsent((string error) =>
            {
                if (error != null)
                {
                    Debug.LogError("Failed to gather consent with error: " +
                        error);
                    Logger.Instance.Report($"InitSdkAdmob ErrCode:0 ErrMsg:{error}");
                }
                else
                {
                    Debug.Log("Google Mobile Ads consent updated: "
                        + ConsentInformation.ConsentStatus);
                }

                //if (consentController.CanRequestAds)
                {
                    MobileAds.RaiseAdEventsOnUnityMainThread = true;
                    MobileAds.Initialize((InitializationStatus initStatus) =>
                    {
                        // This callback is called once the MobileAds SDK is initialized.
                        admobSdkInitializedState = 1;
                        OnInitSdk?.Invoke(Sdk_Admob, true);

                        //PrepareLoadRewardedVideoAdAdmob();
                    });
                }
            });
        }

        private void VibrateLongAdmob()
        {
            //var option = new WeChatWASM.VibrateLongOption();
            //WeChatWASM.WX.VibrateLong(option);
        }

        private void VibrateShortAdmob(VibrateType type)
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

        private AdPosition admobPosition = AdPosition.Bottom;
        private void LoadBannerAdAdmob(string position)
        {
            if (position == "bottom")
            {
                admobPosition = AdPosition.Bottom;
            }
            else if (position == "top")
            {
                admobPosition = AdPosition.Top;
            }
            else if (position == "center")
            {
                admobPosition = AdPosition.Center;
            }
            else if (position == "top_left")
            {
                admobPosition = AdPosition.TopLeft;
            }
            else if (position == "top_right")
            {
                admobPosition = AdPosition.TopRight;
            }
            else if (position == "bottom_left")
            {
                admobPosition = AdPosition.BottomLeft;
            }
            else if (position == "bottom_right")
            {
                admobPosition = AdPosition.BottomRight;
            }

            // create an instance of a banner view first.
            //if (_bannerView == null)
            {
                CreateBannerView();
            }

            _bannerView.OnBannerAdLoaded += () =>
            {
                //Debug.Log("Banner view loaded an ad with response : "
                //    + _bannerView.GetResponseInfo());

                // Inform the UI that the ad is ready.
                OnLoadBannerAd?.Invoke(Sdk_Admob, true);
            };

            _bannerView.OnBannerAdLoadFailed += (LoadAdError error) =>
            {
                //Debug.LogError("Banner view failed to load an ad with error : " + error);
                OnLoadBannerAd?.Invoke(Sdk_Admob, false);
                Logger.Instance.Report($"LoadBannerAdAdmob ErrCode:{error.GetCode()} ErrMsg:{error.GetMessage()}");
            };

            _bannerView.OnAdClicked += () =>
            {
                Debug.Log("Banner view was clicked.");
                OnClickBannerAd?.Invoke(Sdk_Admob, true);
            };

            // create our request used to load the ad.
            var adRequest = new AdRequest();

            // send the request to load the ad.
            Debug.Log("Loading banner ad.");
            _bannerView.LoadAd(adRequest);
        }

        private void CreateBannerView()
        {
            Debug.Log("Creating banner view");

            // If we already have a banner, destroy the old one.
            if (_bannerView != null)
            {
                _bannerView.Destroy();
            }

            // Create a 320x50 banner at top of the screen
            _bannerView = new BannerView(ADMobBannerUnit, AdSize.Banner, admobPosition);
        }

        private void ShowBannerAdAdmob()
        {
            if (_bannerView != null)
            {
                _bannerView.Show();
                OnShowBannerAd?.Invoke(Sdk_Admob, true);
            }
            else
            {
                OnShowBannerAd?.Invoke(Sdk_Admob, false);
            }
        }

        private void HideBannerAdAdmob()
        {
            if (_bannerView != null)
                _bannerView.Hide();
        }

        private void LoadInterstitialAdAdmob()
        {
            if (admobInterstitialAd != null)
            {
                admobInterstitialAd.Destroy();
            }

            Debug.Log("Loading interstitial ad.");

            // Create our request used to load the ad.
            var adRequest = new AdRequest();

            // Send the request to load the ad.
            InterstitialAd.Load(ADMobInterstitialUnit, adRequest, (InterstitialAd ad, LoadAdError error) =>
            {
                // If the operation failed with a reason.
                if (error != null)
                {
                    Debug.LogError("Interstitial ad failed to load an ad with error : " + error);
                    OnLoadInterstitialAd?.Invoke(Sdk_Admob, false);
                    Logger.Instance.Report($"LoadInterstitialAdAdmob ErrCode:{error.GetCode()} ErrMsg:{error.GetMessage()}");
                    return;
                }
                // If the operation failed for unknown reasons.
                // This is an unexpected error, please report this bug if it happens.
                if (ad == null)
                {
                    Debug.LogError("Unexpected error: Interstitial load event fired with null ad and null error.");
                    OnLoadInterstitialAd?.Invoke(Sdk_Admob, false);
                    return;
                }

                // The operation completed successfully.
                Debug.Log("Interstitial ad loaded with response : " + ad.GetResponseInfo());
                admobInterstitialAd = ad;

                // Raised when an ad opened full screen content.
                ad.OnAdFullScreenContentOpened += () =>
                {
                    Debug.Log("Interstitial ad full screen content opened.");
                };
                // Raised when the ad closed full screen content.
                ad.OnAdFullScreenContentClosed += () =>
                {
                    Debug.Log("Interstitial ad full screen content closed.");
                    OnCloseInterstitialAd?.Invoke(Sdk_Admob, true);
                };
                // Raised when the ad failed to open full screen content.
                ad.OnAdFullScreenContentFailed += (AdError error) =>
                {
                    Debug.LogError("Interstitial ad failed to open full screen content with error : "
                        + error);
                    OnCloseInterstitialAd?.Invoke(Sdk_Admob, false);
                    Logger.Instance.Report($"ShowInterstitialAdAdmob ErrCode:{error.GetCode()} ErrMsg:{error.GetMessage()}");
                };
                // Raised when a click is recorded for an ad.
                ad.OnAdClicked += () =>
                {
                    Debug.Log("Interstitial ad was clicked.");
                    OnClickInterstitialAd?.Invoke(Sdk_Admob, true);
                };

                OnLoadInterstitialAd?.Invoke(Sdk_Admob, true);
            });

            
        }

        private void ShowInterstitialAdAdmob()
        {
            if (admobInterstitialAd != null && admobInterstitialAd.CanShowAd())
            {
                admobInterstitialAd.Show();
                OnShowInterstitialAd.Invoke(Sdk_Admob, true);
            }
            else
            {
                OnShowInterstitialAd.Invoke(Sdk_Admob, false);
            }
        }

        private void PrepareLoadRewardedVideoAdAdmob()
        {
            Debug.Log("Loading rewarded ad.");

            // Create our request used to load the ad.
            var adRequest = new AdRequest();

            // Send the request to load the ad.
            RewardedAd.Load(ADMobRewardUnit, adRequest, (RewardedAd ad, LoadAdError error) =>
            {
                // If the operation failed with a reason.
                if (error != null)
                {
                    Debug.LogError("Rewarded ad failed to load an ad with error : " + error);
                    OnLoadRewardedVideoAd?.Invoke(Sdk_Admob, false);
                    Logger.Instance.Report($"LoadRewardedVideoAdAdmob ErrCode:{error.GetCode()} ErrMsg:{error.GetMessage()}");
                    return;
                }
                // If the operation failed for unknown reasons.
                // This is an unexpected error, please report this bug if it happens.
                if (ad == null)
                {
                    Debug.LogError("Unexpected error: Rewarded load event fired with null ad and null error.");
                    OnLoadRewardedVideoAd?.Invoke(Sdk_Admob, false);
                    return;
                }

                // The operation completed successfully.
                Debug.Log("Rewarded ad loaded with response : " + ad.GetResponseInfo());
                admobRewardedAd = ad;

                // Raised when the ad opened full screen content.
                ad.OnAdFullScreenContentOpened += () =>
                {
                    Debug.Log("Rewarded ad full screen content opened.");
                };
                // Raised when the ad closed full screen content.
                ad.OnAdFullScreenContentClosed += () =>
                {
                    Debug.Log("Rewarded ad full screen content closed.");
                    OnCloseRewardedVideoAd?.Invoke(Sdk_Admob, true);
                };
                // Raised when the ad failed to open full screen content.
                ad.OnAdFullScreenContentFailed += (AdError error) =>
                {
                    Debug.LogError("Rewarded ad failed to open full screen content with error : "
                        + error);
                    OnShowRewardedVideoAd?.Invoke(Sdk_Admob, false);
                    OnCloseRewardedVideoAd?.Invoke(Sdk_Admob, false);
                    Logger.Instance.Report($"ShowRewardedVideoAdAdmob ErrCode:{error.GetCode()} ErrMsg:{error.GetMessage()}");
                };
                // Raised when a click is recorded for an ad.
                ad.OnAdClicked += () =>
                {
                    Debug.Log("Rewarded ad was clicked.");
                    OnClickRewardedVideoAd?.Invoke(Sdk_Admob, true);
                };

                OnLoadRewardedVideoAd?.Invoke(Sdk_Admob, true);
            });
        }

        private void LoadRewardedVideoAdAdmob()
        {
            DestroyRewardedVideoAdAdmob();

            PrepareLoadRewardedVideoAdAdmob();
        }

        private void ShowRewardedVideoAdAdmob()
        {
            if (admobRewardedAd != null && admobRewardedAd.CanShowAd())
            {
                Debug.Log("Showing rewarded ad.");
                admobRewardedAd.Show((Reward reward) =>
                {
                    Debug.Log(String.Format("Rewarded ad granted a reward: {0} {1}",
                                            reward.Amount,
                                            reward.Type));
                    OnShowRewardedVideoAd?.Invoke(Sdk_Admob, true);
                });
            }
            else
            {
                OnShowRewardedVideoAd?.Invoke(Sdk_Admob, false);
            }
        }

        private void DestroyRewardedVideoAdAdmob()
        {
            if (admobRewardedAd != null)
                admobRewardedAd.Destroy();

            admobRewardedAd = null;
        }

        private void LoadRewardedInterstitialAdAdmob()
        {
            // Clean up the old ad before loading a new one.
            if (_rewardedInterstitialAd != null)
            {
                _rewardedInterstitialAd.Destroy();
            }

            // Create our request used to load the ad.
            var adRequest = new AdRequest();

            // Send the request to load the ad.
            RewardedInterstitialAd.Load(ADMobRewardedInterstitialUnit, adRequest,
                (RewardedInterstitialAd ad, LoadAdError error) =>
                {
                    // If the operation failed with a reason.
                    if (error != null)
                    {
                        Debug.LogError("Rewarded interstitial ad failed to load an ad with error : "
                                        + error);
                        OnLoadRewardedInterstitialAd?.Invoke(Sdk_Admob, false);
                        Logger.Instance.Report($"LoadRewardedInterstitialAdAdmob ErrCode:{error.GetCode()} ErrMsg:{error.GetMessage()}");
                        return;
                    }
                    // If the operation failed for unknown reasons.
                    // This is an unexpexted error, please report this bug if it happens.
                    if (ad == null)
                    {
                        Debug.LogError("Unexpected error: Rewarded interstitial load event fired with null ad and null error.");
                        OnLoadRewardedInterstitialAd?.Invoke(Sdk_Admob, false);
                        return;
                    }

                    // The operation completed successfully.
                    Debug.Log("Rewarded interstitial ad loaded with response : "
                        + ad.GetResponseInfo());
                    _rewardedInterstitialAd = ad;

                    // Raised when an ad opened full screen content.
                    ad.OnAdFullScreenContentOpened += () =>
                    {
                        Debug.Log("Rewarded interstitial ad full screen content opened.");
                    };
                    // Raised when the ad closed full screen content.
                    ad.OnAdFullScreenContentClosed += () =>
                    {
                        Debug.Log("Rewarded interstitial ad full screen content closed.");
                        OnShowRewardedInterstitialAd?.Invoke(Sdk_Admob, false);
                    };
                    // Raised when the ad failed to open full screen content.
                    ad.OnAdFullScreenContentFailed += (AdError error) =>
                    {
                        Debug.LogError("Rewarded interstitial ad failed to open full screen content" +
                                       " with error : " + error);
                        OnShowRewardedInterstitialAd?.Invoke(Sdk_Admob, false);
                        Logger.Instance.Report($"ShowRewardedInterstitialAdAdmob ErrCode:{error.GetCode()} ErrMsg:{error.GetMessage()}");
                    };
                    // Raised when a click is recorded for an ad.
                    ad.OnAdClicked += () =>
                    {
                        Debug.Log("Rewarded interstitial ad was clicked.");
                        OnClickRewardedInterstitialAd?.Invoke(Sdk_Admob, true);
                    };

                    OnLoadRewardedInterstitialAd?.Invoke(Sdk_Admob, true);
                });
        }

        private void ShowRewardedInterstitialAdAdmob()
        {
            if (_rewardedInterstitialAd != null && _rewardedInterstitialAd.CanShowAd())
            {
                _rewardedInterstitialAd.Show((Reward reward) =>
                {
                    Debug.Log("Rewarded interstitial ad rewarded : " + reward.Amount);
                });
                OnShowRewardedInterstitialAd.Invoke(Sdk_Admob, true);
            }
            else
            {
                Debug.LogError("Rewarded interstitial ad is not ready yet.");
                OnShowRewardedInterstitialAd?.Invoke(Sdk_Admob, false);
            }
        }


        // App open ads can be preloaded for up to 4 hours.
        private readonly TimeSpan TIMEOUT = TimeSpan.FromHours(4);
        private DateTime _expireTime;
        private void LoadOpenAdAdmob()
        {
            // Clean up the old ad before loading a new one.
            if (_appOpenAd != null)
            {
                _appOpenAd.Destroy();
                _appOpenAd = null;
            }

            Debug.Log("Loading app open ad.");

            // Create our request used to load the ad.
            var adRequest = new AdRequest();

            // Send the request to load the ad.
            AppOpenAd.Load(ADMobOpenUnit, adRequest, (AppOpenAd ad, LoadAdError error) =>
                {
                    // If the operation failed with a reason.
                    if (error != null)
                    {
                        Debug.LogError("App open ad failed to load an ad with error : "
                                        + error);
                        OnLoadOpenAd?.Invoke(Sdk_Admob, false);
                        Logger.Instance.Report($"LoadOpenAdAdmob ErrCode:{error.GetCode()} ErrMsg:{error.GetMessage()}");
                        return;
                    }

                    // If the operation failed for unknown reasons.
                    // This is an unexpected error, please report this bug if it happens.
                    if (ad == null)
                    {
                        Debug.LogError("Unexpected error: App open ad load event fired with " +
                                       " null ad and null error.");
                        OnLoadOpenAd?.Invoke(Sdk_Admob, false);
                        return;
                    }

                    // The operation completed successfully.
                    Debug.Log("App open ad loaded with response : " + ad.GetResponseInfo());
                    _appOpenAd = ad;

                    // App open ads can be preloaded for up to 4 hours.
                    _expireTime = DateTime.Now + TIMEOUT;

                    // Raised when an ad opened full screen content.
                    ad.OnAdFullScreenContentOpened += () =>
                    {
                        Debug.Log("App open ad full screen content opened.");

                        // Inform the UI that the ad is consumed and not ready.
                    };
                    // Raised when the ad closed full screen content.
                    ad.OnAdFullScreenContentClosed += () =>
                    {
                        Debug.Log("App open ad full screen content closed.");

                        // It may be useful to load a new ad when the current one is complete.
                        OnShowOpenAd?.Invoke(Sdk_Admob, false);
                    };
                    // Raised when the ad failed to open full screen content.
                    ad.OnAdFullScreenContentFailed += (AdError error) =>
                    {
                        Debug.LogError("App open ad failed to open full screen content with error : "
                                        + error);
                        OnShowOpenAd?.Invoke(Sdk_Admob, false);
                        Logger.Instance.Report($"ShowOpenAdAdmob ErrCode:{error.GetCode()} ErrMsg:{error.GetMessage()}");
                    };
                    // Raised when a click is recorded for an ad.
                    ad.OnAdClicked += () =>
                    {
                        Debug.Log("App open ad was clicked.");
                        OnClickOpenAd?.Invoke(Sdk_Admob, true);
                    };

                    OnLoadOpenAd?.Invoke(Sdk_Admob, true);
                });
        }

        private void ShowOpenAdAdmob()
        {
            // App open ads can be preloaded for up to 4 hours.
            if (_appOpenAd != null && _appOpenAd.CanShowAd() && DateTime.Now < _expireTime)
            {
               Debug.Log("Showing app open ad.");
                _appOpenAd.Show();
                OnShowOpenAd?.Invoke(Sdk_Admob, true);
            }
            else
            {
                Debug.LogError("App open ad is not ready yet.");
                OnShowOpenAd?.Invoke(Sdk_Admob, false);
            }
        }


        /// <summary>
        /// Define our native ad advanced options.
        /// </summary>
        private NativeAdOptions Option = new NativeAdOptions
        {
            AdChoicesPlacement = AdChoicesPlacement.TopRightCorner,
            MediaAspectRatio = MediaAspectRatio.Any,
        };
        /// <summary>
        /// Define our native ad template style.
        /// </summary>
        private NativeTemplateStyle Style = new NativeTemplateStyle
        {
            TemplateId = NativeTemplateId.Medium,
        };
        private void LoadNativeOverlayAdAdmob()
        {
            // Clean up the old ad before loading a new one.
            if (_nativeOverlayAd != null)
            {
                _nativeOverlayAd.Destroy();
                _nativeOverlayAd = null;
            }

            Debug.Log("Loading native overlay ad.");

            // Create our request used to load the ad.
            var adRequest = new AdRequest();

            // Send the request to load the ad.
            NativeOverlayAd.Load(ADMobNativeOverlayUnit, adRequest, Option,
                (NativeOverlayAd ad, LoadAdError error) =>
                {
                    // If the operation failed with a reason.
                    if (error != null)
                    {
                        Debug.LogError("Native Overlay ad failed to load an ad with error : " + error);
                        OnLoadNativeAd?.Invoke(Sdk_Admob, false);
                        Logger.Instance.Report($"LoadNativeOverlayAdAdmob ErrCode:{error.GetCode()} ErrMsg:{error.GetMessage()}");
                        return;
                    }
                    // If the operation failed for unknown reasons.
                    // This is an unexpected error, please report this bug if it happens.
                    if (ad == null)
                    {
                        Debug.LogError("Unexpected error: Native Overlay ad load event fired with " +
                        " null ad and null error.");
                        OnLoadNativeAd?.Invoke(Sdk_Admob, false);
                        return;
                    }

                    // The operation completed successfully.
                    Debug.Log("Native Overlay ad loaded with response : " + ad.GetResponseInfo());
                    _nativeOverlayAd = ad;

                    // Raised when the ad opened full screen content.
                    ad.OnAdFullScreenContentOpened += () =>
                    {
                        Debug.Log("Native Overlay ad full screen content opened.");
                    };
                    // Raised when the ad closed full screen content.
                    ad.OnAdFullScreenContentClosed += () =>
                    {
                        Debug.Log("Native Overlay ad full screen content closed.");
                        OnShowNativeAd?.Invoke(Sdk_Admob, false);
                    };
                    // Raised when a click is recorded for an ad.
                    ad.OnAdClicked += () =>
                    {
                        Debug.Log("Native Overlay ad was clicked.");
                        OnClickNativeAd?.Invoke(Sdk_Admob, true);
                    };

                    OnLoadNativeAd?.Invoke(Sdk_Admob, true);
                });
        }

        private void ShowNativeOverlayAdAdmob()
        {
            if (_nativeOverlayAd != null)
            {
                Debug.Log("Showing Native Overlay ad.");
                _nativeOverlayAd.Show();
                OnShowNativeAd?.Invoke(Sdk_Admob, true);
            }
            else
            {
                OnShowNativeAd?.Invoke(Sdk_Admob, false);
            }
        }

        private void HideNativeOverlayAdAdmob()
        {
            if (_nativeOverlayAd != null)
            {
                Debug.Log("Hiding Native Overlay ad.");
                _nativeOverlayAd.Hide();
            }
        }

        private void RenderNativeOverlayAdAdmob()
        {
            if (_nativeOverlayAd != null)
            {
                Debug.Log("Rendering Native Overlay ad.");

                // Renders a native overlay ad at the default size
                // and anchored to the bottom of the screne.
                _nativeOverlayAd.RenderTemplate(Style, AdPosition.Bottom);
            }
        }
#endif
    }
}