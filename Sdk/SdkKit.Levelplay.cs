using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Events;
using FrameWork.Tools;
using Unity.Services.Core;



#if LEVELPLAY
using Unity.Services.LevelPlay;
#endif


namespace FrameWork.Kits.Sdk
{
    public partial class SdkKit : Singleton<SdkKit>
    {
#if LEVELPLAY
        private int sdkInitializedState = -1;//0--unconsent 1--consen

#if UNITY_ANDROID
		private const string LevelplayAppId = "233ac492d";
        private const string LevelplayRewardUnit = "ggl1old5k13ix882";
        private const string LevelplayInterstitialUnit = "isbnfz6kpnrkowq1";
        private const string LevelplayBannerUnit = "9sebzuyteabx4sh3";
        //private const string LevelplayRewardUnit = "vazz7ormtrgxiy3m";
        //private const string LevelplayInterstitialUnit = "zlchl9szu1agnr7h";
        //private const string LevelplayBannerUnit = "hzo3ilpxo4xd3ywt";
#elif UNITY_IOS
		private const string LevelplayAppId = "239d453d5";
        private const string LevelplayRewardUnit = "rox64llqz82jvalw";
        private const string LevelplayInterstitialUnit = "22ysdmj42hnnpf8t";
        private const string LevelplayBannerUnit = "kblpqhk7s9r86qb2";
#else
		private const string LevelplayAppId = "233ac492d";
        private const string LevelplayRewardUnit = "unused";
        private const string LevelplayInterstitialUnit = "unused";
        private const string LevelplayBannerUnit = "unused";
#endif

        private LevelPlayRewardedAd _rewardedAd = null;

        private LevelPlayInterstitialAd _interstitialAd = null;

        private LevelPlayBannerAd _bannerAd = null;

        private void InitSdkLevelplay()
        {
            LevelPlay.OnInitSuccess += (config) =>
			{
                //LevelPlay.ValidateIntegration();
                //LevelPlay.SetMetaData("is_test_suite", "enable");
                //LevelPlay.SetMetaData("UnityAds_coppa", "true");
                //LevelPlay.LaunchTestSuite();
                Debug.Log("--------------OnInitSuccess----------------");
                OnInitSdk?.Invoke(Sdk_Levelplay, true);
            };
			LevelPlay.OnInitFailed += (error) =>
			{
                Debug.Log($"--------------OnInitFailed---------------- : {error.ErrorMessage}");
                OnInitSdk?.Invoke(Sdk_Levelplay, false);
                Logger.Instance.Report($"InitSdkLevelplay ErrCode:{error.ErrorCode} ErrMsg:{error.ErrorMessage}");
            };

			UnityServices.InitializeAsync();
			UnityServices.Initialized += () =>
			{
                Debug.Log("UnityServices success");
                LevelPlay.Init(LevelplayAppId);
            };
            UnityServices.InitializeFailed += (e) =>
            {
                Debug.Log("UnityServices failed");
                Debug.Log(e.StackTrace);
            };
        }

        private void VibrateLongLevelplay()
        {
            //var option = new WeChatWASM.VibrateLongOption();
            //WeChatWASM.WX.VibrateLong(option);
        }

        private void VibrateShortLevelplay(VibrateType type)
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

        private void LoadBannerAdLevelplay(string position)
        {
            if (_bannerAd == null)
            {
                var adPosition = com.unity3d.mediation.LevelPlayBannerPosition.TopCenter;
                if (position == "bottom")
                {
                    adPosition = com.unity3d.mediation.LevelPlayBannerPosition.BottomCenter;
                }
                else if (position == "top")
                {
                    adPosition = com.unity3d.mediation.LevelPlayBannerPosition.TopCenter;
                }
                else if (position == "center")
                {
                    adPosition = com.unity3d.mediation.LevelPlayBannerPosition.Center;
                }
                else if (position == "top_left")
                {
                    adPosition = com.unity3d.mediation.LevelPlayBannerPosition.TopLeft;
                }
                else if (position == "top_right")
                {
                    adPosition = com.unity3d.mediation.LevelPlayBannerPosition.TopRight;
                }
                else if (position == "bottom_left")
                {
                    adPosition = com.unity3d.mediation.LevelPlayBannerPosition.BottomLeft;
                }
                else if (position == "bottom_right")
                {
                    adPosition = com.unity3d.mediation.LevelPlayBannerPosition.BottomRight;
                }
                else if (position == "center_right")
                {
                    adPosition = com.unity3d.mediation.LevelPlayBannerPosition.CenterLeft;
                }
                else if (position == "center_left")
                {
                    adPosition = com.unity3d.mediation.LevelPlayBannerPosition.CenterRight;
                }

                //            _bannerAd.DestroyAd();
                //_bannerAd = null;

                // Create the banner object and set the ad unit id 
                _bannerAd = new LevelPlayBannerAd(LevelplayBannerUnit, com.unity3d.mediation.LevelPlayAdSize.BANNER, adPosition);

                //LevelPlayAdSize adSize = LevelPlayAdSize.CreateAdaptiveAdSize();
                //int width = adSize.Width;
                //int height = adSize.Height;

                //LevelPlayAdSize adSize = LevelPlayAdSize.CreateAdaptiveAdSize();
                //LevelPlayAdSize adSize = LevelPlayAdSize.BANNER;

                //_bannerAd = new LevelPlayBannerAd(LevelplayBannerUnit, LevelPlayAdSize.BANNER
                //, LevelPlayBannerPosition.TopLeft);

                //LevelPlayBannerPosition position = New LevelPlayBannerPosition(new Vector2(x, y));
                //_bannerAd = new LevelPlayBannerAd(LevelplayBannerUnit, adSize, position, placementName, displayOnLoad, respectSafeArea);

                //LevelPlayBannerAd _bannerAd = new LevelPlayBannerAd("LevelplayBannerUnit", LevelPlayAdSize.BANNER, placementName: "placementName");
                // Register to the events 
                _bannerAd.OnAdLoaded += (adInfo) =>
                {
                    Debug.Log("bannerAd.OnAdLoaded");
                    OnLoadBannerAd?.Invoke(Sdk_Levelplay, true);
                };
                _bannerAd.OnAdLoadFailed += (ironSourceError) =>
                {
                    Debug.Log($"bannerAd.OnAdLoadFailed : {ironSourceError.ErrorMessage}");
                    OnLoadBannerAd?.Invoke(Sdk_Levelplay, false);
                    Logger.Instance.Report($"LoadBannerAdLevelplay ErrCode:{ironSourceError.ErrorCode} ErrMsg:{ironSourceError.ErrorMessage}");
                };
                _bannerAd.OnAdDisplayed += (adInfo) =>
                {
                    Debug.Log("bannerAd.OnAdDisplayed");
                };
                _bannerAd.OnAdDisplayFailed += (adInfoError) =>
                {
                    Debug.Log($"bannerAd.OnAdDisplayFailed : {adInfoError.LevelPlayError.ErrorMessage}");
                    Logger.Instance.Report($"ShowBannerAdLevelplay ErrCode:{adInfoError.LevelPlayError.ErrorCode} ErrMsg:{adInfoError.LevelPlayError.ErrorMessage}");
                };
                _bannerAd.OnAdClicked += (adInfo) =>
                {
                    Debug.Log("bannerAd.OnAdClicked");
                    OnClickBannerAd.Invoke(Sdk_Levelplay, true);
                };
                _bannerAd.OnAdCollapsed += (adInfo) =>
                {
                    Debug.Log("bannerAd.OnAdCollapsed");
                };
                _bannerAd.OnAdLeftApplication += (adInfo) =>
                {
                    Debug.Log("bannerAd.OnAdLeftApplication");
                };
                _bannerAd.OnAdExpanded += (adInfo) =>
                {
                    Debug.Log("bannerAd.OnAdExpanded");
                };
            }

			_bannerAd.LoadAd();
        }

        private void ShowBannerAdLevelplay()
        {
            if (_bannerAd != null)
            {
                _bannerAd.ShowAd();
                OnShowBannerAd?.Invoke(Sdk_Levelplay, true);
            }
            else
            {
				Debug.Log("ShowBannerAdLevelplay : _bannerAd is null");
                OnShowBannerAd?.Invoke(Sdk_Levelplay, false);
            }
        }

        private void HideBannerAdLevelplay()
        {
            if (_bannerAd != null)
                _bannerAd.HideAd();
        }

        private void LoadInterstitialAdLevelplay()
        {
            if (_interstitialAd == null)
            {
                //            _interstitialAd.DestroyAd();
                //_interstitialAd = null;

                Debug.Log("Loading interstitial ad.");

                _interstitialAd = new LevelPlayInterstitialAd(LevelplayInterstitialUnit);

                // Register to interstitial events
                _interstitialAd.OnAdLoaded += (adInfo) =>
                {
                    Debug.Log("interstitialAd.OnAdLoaded");
                    OnLoadInterstitialAd?.Invoke(Sdk_Levelplay, true);
                };
                _interstitialAd.OnAdLoadFailed += (error) =>
                {
                    Debug.Log("interstitialAd.OnAdLoadFailed");
                    OnLoadInterstitialAd?.Invoke(Sdk_Levelplay, false);
                    Logger.Instance.Report($"LoadInterstitialAdLevelplay ErrCode:{error.ErrorCode} ErrMsg:{error.ErrorMessage}");
                };
                _interstitialAd.OnAdDisplayed += (adInfo) =>
                {
                    Debug.Log("interstitialAd.OnAdDisplayed");
                };
                _interstitialAd.OnAdDisplayFailed += (infoError) =>
                {
                    Debug.Log("interstitialAd.OnAdDisplayFailed");
                    OnCloseInterstitialAd?.Invoke(Sdk_Levelplay, false);
                    Logger.Instance.Report($"ShowInterstitialAdLevelplay ErrCode:{infoError.LevelPlayError.ErrorCode} ErrMsg:{infoError.LevelPlayError.ErrorMessage}");
                };
                _interstitialAd.OnAdClicked += (adInfo) =>
                {
                    Debug.Log("interstitialAd.OnAdClicked");
                    OnClickInterstitialAd?.Invoke(Sdk_Levelplay, true);
                };
                _interstitialAd.OnAdClosed += (adInfo) =>
                {
                    Debug.Log("interstitialAd.OnAdClosed");
                    OnCloseInterstitialAd?.Invoke(Sdk_Levelplay, true);
                };
                _interstitialAd.OnAdInfoChanged += (adInfo) =>
                {
                    Debug.Log("interstitialAd.OnAdInfoChanged");
                };
            }

			// Load interstitial ad
			_interstitialAd.LoadAd();
        }

        private void ShowInterstitialAdLevelplay()
        {
			if (_interstitialAd != null && _interstitialAd.IsAdReady())
			{
				_interstitialAd.ShowAd();
				OnShowInterstitialAd?.Invoke(Sdk_Levelplay, true);
			}
            else
            {
				Debug.Log("ShowInterstitialAdLevelplay : interstitialAd is null or not ready");
                OnShowInterstitialAd?.Invoke(Sdk_Levelplay, false);
            }
        }

        private void LoadRewardedVideoAdLevelplay()
        {
            if (_rewardedAd == null)
            {
                //_rewardedAd.DestroyAd();
                //_rewardedAd = null;

                _rewardedAd = new LevelPlayRewardedAd(LevelplayRewardUnit);
                // Register to Rewarded events
                _rewardedAd.OnAdLoaded += (adInfo) =>
                {
                    Debug.Log("rewardedAd.OnAdLoaded");
                    OnLoadRewardedVideoAd?.Invoke(Sdk_Levelplay, true);
                };
                _rewardedAd.OnAdLoadFailed += (error) =>
                {
                    Debug.Log($"rewardedAd.OnAdLoadFailed : {error.ErrorMessage}");
                    OnLoadRewardedVideoAd?.Invoke(Sdk_Levelplay, false);
                    Logger.Instance.Report($"LoadRewardedVideoAdLevelplay ErrCode:{error.ErrorCode} ErrMsg:{error.ErrorMessage}");
                };
                _rewardedAd.OnAdDisplayed += (adInfo) =>
                {
                    Debug.Log("rewardedAd.OnAdDisplayed");
                };
                _rewardedAd.OnAdDisplayFailed += (infoError) =>
                {
                    Debug.Log($"rewardedAd.OnAdDisplayFailed : {infoError.LevelPlayError.ErrorMessage}");
                    OnShowRewardedVideoAd?.Invoke(Sdk_Levelplay, false);
                    OnCloseRewardedVideoAd?.Invoke(Sdk_Levelplay, false);
                    Logger.Instance.Report($"ShowRewardedVideoAdLevelplay ErrCode:{infoError.LevelPlayError.ErrorCode} ErrMsg:{infoError.LevelPlayError.ErrorMessage}");
                };
                _rewardedAd.OnAdRewarded += (adInfo, adReward) =>
                {
                    Debug.Log("rewardedAd.OnAdRewarded");
                    OnShowRewardedVideoAd?.Invoke(Sdk_Levelplay, true);
                    // Grant the reward to the user
                    //Debug.Log($"Ad Completed: {adInfo.PlacementName}, Reward: {adReward.Name} - {adReward.Amount}");
                    //GrantReward(adReward.Name, adReward.Amount);
                };
                _rewardedAd.OnAdClosed += (adInfo) =>
                {
                    Debug.Log("rewardedAd.OnAdClosed");
                    OnCloseRewardedVideoAd?.Invoke(Sdk_Levelplay, true);
                };
                // Optional 
                _rewardedAd.OnAdClicked += (adInfo) =>
                {
                    Debug.Log("rewardedAd.OnAdClicked");
                    OnClickRewardedVideoAd?.Invoke(Sdk_Levelplay, true);
                };
                _rewardedAd.OnAdInfoChanged += (adInfo) =>
                {
                    Debug.Log("rewardedAd.OnAdInfoChanged");
                };
            }

			// Load rewarded ad
			_rewardedAd.LoadAd();
        }

        private void ShowRewardedVideoAdLevelplay()
        {
            if (_rewardedAd != null && _rewardedAd.IsAdReady())
			{
                _rewardedAd.ShowAd();
			}
			else
			{
                Debug.Log("ShowRewardedVideoAdLevelplay : rewardedAd is null or not ready");
                OnShowRewardedVideoAd?.Invoke(Sdk_Levelplay, false);
			}
        }
#endif
    }
}