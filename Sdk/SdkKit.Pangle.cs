using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Events;
using FrameWork.Tools;
using ByteDance.Pangle;

namespace FrameWork.Kits.Sdk
{
    public partial class SdkKit : Singleton<SdkKit>
    {
#if PANGLE

#if UNITY_ANDROID
        private const string PangleAppId = "8721548";
        private const string PangleRewardUnit = "982409611";
        private const string PangleInterstitialUnit = "982409610";
        private const string PangleBannerUnit = "982409627";
        private const string PangleAppOpenUnit = "890111227";

        // 测试ID
        //private const string PangleAppId = "8025677";
        //private const string PangleRewardUnit = "980088192";
        //private const string PangleInterstitialUnit = "980088188";
        //private const string PangleBannerUnit = "980099802";
        //private const string PangleAppOpenUnit = "890000078";
#elif UNITY_IOS
		private const string PangleAppId = "8719750";
        private const string PangleRewardUnit = "982395397";
        private const string PangleInterstitialUnit = "982395390";
        private const string PangleBannerUnit = "982395399";
        private const string PangleAppOpenUnit = "unused";
#else
		private const string PangleAppId = "000000";
        private const string PangleRewardUnit = "unused";
        private const string PangleInterstitialUnit = "unused";
        private const string PangleBannerUnit = "unused";
        private const string PangleAppOpenUnit = "unused";
#endif

        private PAGRewardedAd Pangle_RewardedAd = null;

        private PAGInterstitialAd Pangle_InterstitialAd = null;

        private PAGBannerAd Pangle_BannerAd = null;

        private PAGAppOpenAd Pangle_AppOpenAd = null;

        private void InitSdkPangle()
        {
            PAGSdk.OnInitFinish += (success, code, message) =>
			{
                Debug.Log($"InitSdkPangle success : {success}, {code}");
                OnInitSdk?.Invoke(Sdk_Pangle, success);
                if (!success)
                    Logger.Instance.Report($"InitSdkPangle ErrCode:{code} ErrMsg:{message}");
            };

            var config = new PAGConfig.Builder()
                    .SetAppId(PangleAppId)
                    .SetDebugLog(false)
                    .Build();

            PAGSdk.Init(config);
        }

        private void VibrateLongPangle()
        {
            //var option = new WeChatWASM.VibrateLongOption();
            //WeChatWASM.WX.VibrateLong(option);
        }

        private void VibrateShortPangle(VibrateType type)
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

        private void LoadBannerAdPangle(string position)
        {
            if (Pangle_BannerAd == null)
            {
                // Create the banner object and set the ad unit id 
                Pangle_BannerAd = new PAGBannerAd();

                // Register to the events 
                Pangle_BannerAd.OnLoad += () =>
                {
                    Debug.Log("Pangle_BannerAd.OnLoad");
                    OnLoadBannerAd?.Invoke(Sdk_Pangle, true);
                };
                Pangle_BannerAd.OnLoadFailed += (int code, string message) =>
                {
                    Debug.Log($"Pangle_BannerAd.OnLoadFailed : {code}, {message}");
                    OnLoadBannerAd?.Invoke(Sdk_Pangle, true);
                    //OnLoadBannerAd?.Invoke(Sdk_Pangle, false);
                    Logger.Instance.Report($"LoadBannerAdPangle ErrCode:{code} ErrMsg:{message}");
                };
                Pangle_BannerAd.OnAdShowed += () =>
                {
                    Debug.Log("Pangle_BannerAd.OnAdShowed");
                };
                Pangle_BannerAd.OnAdDismissed += () =>
                {
                    Debug.Log($"Pangle_BannerAd.OnAdDismissed");
                };
                Pangle_BannerAd.OnAdClicked += () =>
                {
                    Debug.Log("Pangle_BannerAd.OnAdClicked");
                    OnClickBannerAd.Invoke(Sdk_Pangle, true);
                };
            }

            Pangle_BannerAd.Load(PangleBannerUnit);
        }

        private void ShowBannerAdPangle()
        {
            if (Pangle_BannerAd != null)
            {
                Pangle_BannerAd.Show();
                OnShowBannerAd?.Invoke(Sdk_Pangle, true);
            }
            else
            {
				Debug.Log("ShowBannerAdPangle : Pangle_BannerAd is null");
                OnShowBannerAd?.Invoke(Sdk_Pangle, false);
            }
        }

        private void HideBannerAdPangle()
        {
            if (Pangle_BannerAd != null)
                Pangle_BannerAd.Hide();
        }

        private void LoadInterstitialAdPangle()
        {
            if (Pangle_InterstitialAd == null)
            {
                Pangle_InterstitialAd = new PAGInterstitialAd();

                // Register to interstitial events
                Pangle_InterstitialAd.OnLoad += () =>
                {
                    Debug.Log("Pangle_InterstitialAd.OnLoad");
                    OnLoadInterstitialAd?.Invoke(Sdk_Pangle, true);
                };
                Pangle_InterstitialAd.OnLoadFailed += (int code, string message) =>
                {
                    Debug.Log($"Pangle_InterstitialAd.OnLoadFailed {code}, {message}");
                    OnLoadInterstitialAd?.Invoke(Sdk_Pangle, false);
                    Logger.Instance.Report($"LoadInterstitialAdPangle ErrCode:{code} ErrMsg:{message}");
                };
                Pangle_InterstitialAd.OnAdShowed += () =>
                {
                    Debug.Log("Pangle_InterstitialAd.OnAdShowed");
                };
                Pangle_InterstitialAd.OnAdDismissed += () =>
                {
                    Debug.Log("Pangle_InterstitialAd.OnAdDismissed");
                    OnCloseInterstitialAd?.Invoke(Sdk_Pangle, true);
                };
                Pangle_InterstitialAd.OnAdClicked += () =>
                {
                    Debug.Log("Pangle_InterstitialAd.OnAdClicked");
                    OnClickInterstitialAd?.Invoke(Sdk_Pangle, true);
                };
            }

            // Load interstitial ad
            Pangle_InterstitialAd.Load(PangleInterstitialUnit);
        }

        private void ShowInterstitialAdPangle()
        {
			if (Pangle_InterstitialAd != null)
			{
                Pangle_InterstitialAd.Show();
                OnShowInterstitialAd?.Invoke(Sdk_Pangle, true);
            }
            else
            {
				Debug.Log("ShowInterstitialAdPangle : Pangle_InterstitialAd is null or not ready");
                OnShowInterstitialAd?.Invoke(Sdk_Pangle, false);
            }
        }

        private void LoadRewardedVideoAdPangle()
        {
            if (Pangle_RewardedAd == null)
            {
                Pangle_RewardedAd = new PAGRewardedAd();
                // Register to Rewarded events
                Pangle_RewardedAd.OnLoad += () =>
                {
                    Debug.Log("Pangle_RewardedAd.OnLoad");
                    OnLoadRewardedVideoAd?.Invoke(Sdk_Pangle, true);
                };
                Pangle_RewardedAd.OnLoadFailed += (int code, string message) =>
                {
                    Debug.Log($"Pangle_RewardedAd.OnLoadFailed : {code}, {message}");
                    OnLoadRewardedVideoAd?.Invoke(Sdk_Pangle, false);
                    Logger.Instance.Report($"LoadRewardedVideoAdPangle ErrCode:{code} ErrMsg:{message}");
                };
                Pangle_RewardedAd.OnAdShowed += () =>
                {
                    Debug.Log("Pangle_RewardedAd.OnAdShowed");
                };
                Pangle_RewardedAd.OnAdDismissed += () =>
                {
                    Debug.Log($"Pangle_RewardedAd.OnAdDismissed");
                    OnCloseRewardedVideoAd?.Invoke(Sdk_Pangle, true);
                };
                Pangle_RewardedAd.OnAdClicked += () =>
                {
                    Debug.Log("Pangle_RewardedAd.OnAdClicked");
                    OnClickRewardedVideoAd?.Invoke(Sdk_Pangle, true);
                    // Grant the reward to the user
                    //Debug.Log($"Ad Completed: {adInfo.PlacementName}, Reward: {adReward.Name} - {adReward.Amount}");
                    //GrantReward(adReward.Name, adReward.Amount);
                };
                Pangle_RewardedAd.OnUserEarnedReward += (item) =>
                {
                    Debug.Log("Pangle_RewardedAd.OnUserEarnedReward");
                    OnShowRewardedVideoAd?.Invoke(Sdk_Pangle, true);
                };
                // Optional 
                Pangle_RewardedAd.OnUserEarnedRewardFail += (int code, string message) =>
                {
                    Debug.Log("Pangle_RewardedAd.OnUserEarnedRewardFail");
                    OnShowRewardedVideoAd?.Invoke(Sdk_Pangle, false);
                    Logger.Instance.Report($"UserEarnedRewardedVideoAdPangle ErrCode:{code} ErrMsg:{message}");
                };
            }

            // Load rewarded ad
            Pangle_RewardedAd.Load(PangleRewardUnit);
        }

        private void ShowRewardedVideoAdPangle()
        {
            if (Pangle_RewardedAd != null)
			{
                Pangle_RewardedAd.Show();
			}
			else
			{
                Debug.Log("ShowRewardedVideoAdPangle : Pangle_RewardedAd is null or not ready");
                OnShowRewardedVideoAd?.Invoke(Sdk_Pangle, false);
			}
        }

        private void LoadOpenAdPangle()
        {
            if (Pangle_AppOpenAd == null)
            {
                Pangle_AppOpenAd = new PAGAppOpenAd();

                // Register to open events
                Pangle_AppOpenAd.OnLoad += () =>
                {
                    Debug.Log("Pangle_AppOpenAd.OnLoad");
                    OnLoadOpenAd?.Invoke(Sdk_Pangle, true);
                };
                Pangle_AppOpenAd.OnLoadFailed += (int code, string message) =>
                {
                    Debug.Log($"Pangle_AppOpenAd.OnLoadFailed {code}, {message}");
                    OnLoadOpenAd?.Invoke(Sdk_Pangle, false);
                    Logger.Instance.Report($"LoadOpenAdPangle ErrCode:{code} ErrMsg:{message}");
                };
                Pangle_AppOpenAd.OnAdShowed += () =>
                {
                    Debug.Log("Pangle_AppOpenAd.OnAdShowed");
                };
                Pangle_AppOpenAd.OnAdDismissed += () =>
                {
                    Debug.Log("Pangle_AppOpenAd.OnAdDismissed");
                };
                Pangle_AppOpenAd.OnAdClicked += () =>
                {
                    Debug.Log("Pangle_AppOpenAd.OnAdClicked");
                    OnClickOpenAd?.Invoke(Sdk_Pangle, true);
                };
            }

            // Load open ad
            Pangle_AppOpenAd.Load(PangleAppOpenUnit);
        }

        private void ShowOpenAdPangle()
        {
            if (Pangle_AppOpenAd != null)
            {
                Pangle_AppOpenAd.Show();
                OnShowOpenAd?.Invoke(Sdk_Pangle, true);
            }
            else
            {
                Debug.Log("ShowOpenAdPangle : Pangle_AppOpenAd is null or not ready");
                OnShowOpenAd?.Invoke(Sdk_Pangle, false);
            }
        }
#endif
    }
}