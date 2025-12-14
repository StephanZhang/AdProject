using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Events;
using FrameWork.Tools;
using Liftoff.Vungle;

namespace FrameWork.Kits.Sdk
{
    public partial class SdkKit : Singleton<SdkKit>
    {
#if VUNGLE

#if UNITY_ANDROID
        private const string VungleAppId = "68d033e117467b6bd1369a00";
        private const string VungleRewardUnit = "____VUNGLE__ANDROID_JL-1237226";
        private const string VungleInterstitialUnit = "____VUNGLE__ANDROID_CYSGG-9099224";
        private const string VungleBannerUnit = "____VUNGLE__ANDROID_HF-7671438";

        // 测试ID
        //private const string VungleAppId = "643d1db1143d3bfd6bcf6510";
        //private const string VungleRewardUnit = "REWARDED_VIDEO_NON_BIDDING-0010836";
        //private const string VungleInterstitialUnit = "INTERSTITIAL_NON_BIDDING-5048200";
        //private const string VungleBannerUnit = "BANNER_NON_BIDDING-4570799";
#elif UNITY_IOS
		private const string VungleAppId = "68f8908e99569462272ec7e6";
        private const string VungleRewardUnit = "VUNGLE__IOS_JL-0973772";
        private const string VungleInterstitialUnit = "VUNGLE__IOS_CYSGG-8159191";
        private const string VungleBannerUnit = "VUNGLE__IOS_HF-2985094";

        // 测试ID
        //private const string VungleAppId = "5e13cc9d61880b27a65bf735";
        //private const string VungleRewardUnit = "REWARDED03-2663131";
        //private const string VungleInterstitialUnit = "INTERSTITIAL02-1468016";
        //private const string VungleBannerUnit = "BANNER04-8166553";
#else
		private const string VungleAppId = "000000";
        private const string VungleRewardUnit = "unused";
        private const string VungleInterstitialUnit = "unused";
        private const string VungleBannerUnit = "unused";
#endif

        private VungleRewardedAd Vungle_RewardedAd = null;

        private VungleInterstitialAd Vungle_InterstitialAd = null;

        private VungleBannerAd Vungle_BannerAd = null;

        private void InitSdkVungle()
        {
            VungleSdk.OnInitFinish += (success, code, message) =>
			{
                Debug.Log($"InitSdkVungle success : {success}, {code}");

                OnInitSdk?.Invoke(Sdk_Vungle, success);

                if (!success)
                    Logger.Instance.Report($"InitSdkVungle ErrCode:{code} ErrMsg:{message}");
            };

            VungleSdk.Init(VungleAppId);
        }

        private void VibrateLongVungle()
        {
            //var option = new WeChatWASM.VibrateLongOption();
            //WeChatWASM.WX.VibrateLong(option);
        }

        private void VibrateShortVungle(VibrateType type)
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

        private void LoadBannerAdVungle(string position)
        {
            if (Vungle_BannerAd == null)
            {
                // Create the banner object and set the ad unit id 
                Vungle_BannerAd = new VungleBannerAd();

                // Register to the events 
                Vungle_BannerAd.OnAdLoaded += () =>
                {
                    Debug.Log("Vungle_BannerAd.OnAdLoaded");
                    OnLoadBannerAd?.Invoke(Sdk_Vungle, true);
                };
                Vungle_BannerAd.OnAdFailedToLoad += (int code, string message) =>
                {
                    Debug.Log($"Vungle_BannerAd.OnAdFailedToLoad : {code}, {message}");
                    OnLoadBannerAd?.Invoke(Sdk_Vungle, true);
                    //OnLoadBannerAd?.Invoke(Sdk_Vungle, false);
                    Logger.Instance.Report($"LoadBannerAdVungle ErrCode:{code} ErrMsg:{message}");
                };
				// 横幅没有 OnAdFailedToPlay 回调
                // Vungle_BannerAd.OnAdFailedToPlay += () =>
                // {
                    // Debug.Log("Vungle_BannerAd.OnAdFailedToPlay");
                // };
                Vungle_BannerAd.OnAdImpression += () =>
                {
                    Debug.Log("Vungle_BannerAd.OnAdShowed");
                };
                Vungle_BannerAd.OnAdEnd += () =>
                {
                    Debug.Log($"Vungle_BannerAd.OnAdDismissed");
                };
                Vungle_BannerAd.OnAdClicked += () =>
                {
                    Debug.Log("Vungle_BannerAd.OnAdClicked");
                    OnClickBannerAd.Invoke(Sdk_Vungle, true);
                };
				Vungle_BannerAd.OnAdLeftApplication += () =>
                {
                    Debug.Log("Vungle_BannerAd.OnAdLeftApplication");
                };
				Vungle_BannerAd.OnAdStart += () =>
                {
                    Debug.Log("Vungle_BannerAd.OnAdStart");
                };
            }

            Vungle_BannerAd.Load(VungleBannerUnit);
        }

        private void ShowBannerAdVungle()
        {
            if (Vungle_BannerAd != null)
            {
                Vungle_BannerAd.Show();
                OnShowBannerAd?.Invoke(Sdk_Vungle, true);
            }
            else
            {
				Debug.Log("ShowBannerAdVungle : Vungle_BannerAd is null");
                OnShowBannerAd?.Invoke(Sdk_Vungle, false);
            }
        }

        private void HideBannerAdVungle()
        {
            if (Vungle_BannerAd != null)
                Vungle_BannerAd.Hide();
        }

        private void LoadInterstitialAdVungle()
        {
            if (Vungle_InterstitialAd == null)
            {
                Vungle_InterstitialAd = new VungleInterstitialAd();

                // Register to interstitial events
                Vungle_InterstitialAd.OnAdLoaded += () =>
                {
                    Debug.Log("Vungle_InterstitialAd.OnAdLoaded");
                    OnLoadInterstitialAd?.Invoke(Sdk_Vungle, true);
                };
                Vungle_InterstitialAd.OnAdFailedToLoad += (int code, string message) =>
                {
                    Debug.Log($"Vungle_InterstitialAd.OnAdFailedToLoad {code}, {message}");
                    OnLoadInterstitialAd?.Invoke(Sdk_Vungle, false);
                    Logger.Instance.Report($"LoadInterstitialAdVungle ErrCode:{code} ErrMsg:{message}");
                };
				Vungle_InterstitialAd.OnAdFailedToPlay += (int code, string message) =>
                {
                    Debug.Log($"Vungle_InterstitialAd.OnAdFailedToPlay {code}, {message}");
                    OnShowInterstitialAd?.Invoke(Sdk_Vungle, false);
                    Logger.Instance.Report($"ShowInterstitialAdVungle ErrCode:{code} ErrMsg:{message}");
                };
                Vungle_InterstitialAd.OnAdImpression += () =>
                {
                    Debug.Log("Vungle_InterstitialAd.OnAdImpression");
                };
                Vungle_InterstitialAd.OnAdEnd += () =>
                {
                    Debug.Log("Vungle_InterstitialAd.OnAdEnd");
                    OnCloseInterstitialAd?.Invoke(Sdk_Vungle, true);
                };
                Vungle_InterstitialAd.OnAdClicked += () =>
                {
                    Debug.Log("Vungle_InterstitialAd.OnAdClicked");
                    OnClickInterstitialAd?.Invoke(Sdk_Vungle, true);
                };
				Vungle_InterstitialAd.OnAdLeftApplication += () =>
                {
                    Debug.Log("Vungle_InterstitialAd.OnAdLeftApplication");
                };
				Vungle_InterstitialAd.OnAdStart += () =>
                {
                    Debug.Log("Vungle_InterstitialAd.OnAdStart");
                };
            }

            // Load interstitial ad
            Vungle_InterstitialAd.Load(VungleInterstitialUnit);
        }

        private void ShowInterstitialAdVungle()
        {
			if (Vungle_InterstitialAd != null)
			{
                Vungle_InterstitialAd.Show();
                OnShowInterstitialAd?.Invoke(Sdk_Vungle, true);
            }
            else
            {
				Debug.Log("ShowInterstitialAdVungle : Vungle_InterstitialAd is null or not ready");
                OnShowInterstitialAd?.Invoke(Sdk_Vungle, false);
            }
        }

        private void LoadRewardedVideoAdVungle()
        {
            if (Vungle_RewardedAd == null)
            {
                Vungle_RewardedAd = new VungleRewardedAd();
                // Register to Rewarded events
                Vungle_RewardedAd.OnAdLoaded += () =>
                {
                    Debug.Log("Vungle_RewardedAd.OnAdLoaded");
                    OnLoadRewardedVideoAd?.Invoke(Sdk_Vungle, true);
                };
                Vungle_RewardedAd.OnAdFailedToLoad += (int code, string message) =>
                {
                    Debug.Log($"Vungle_RewardedAd.OnAdFailedToLoad : {code}, {message}");
                    OnLoadRewardedVideoAd?.Invoke(Sdk_Vungle, false);
                    Logger.Instance.Report($"LoadRewardedVideoAdVungle ErrCode:{code} ErrMsg:{message}");
                };
                Vungle_RewardedAd.OnAdFailedToPlay += (int code, string message) =>
                {
                    Debug.Log("Vungle_RewardedAd.OnAdFailedToPlay");
                    OnShowRewardedVideoAd?.Invoke(Sdk_Vungle, false);
                    Logger.Instance.Report($"ShowRewardedVideoAdVungle ErrCode:{code} ErrMsg:{message}");
                };
                Vungle_RewardedAd.OnAdImpression += () =>
                {
                    Debug.Log("Vungle_RewardedAd.OnAdImpression");
                };
                Vungle_RewardedAd.OnAdEnd += () =>
                {
                    Debug.Log($"Vungle_RewardedAd.OnAdEnd");
                    OnCloseRewardedVideoAd?.Invoke(Sdk_Vungle, true);
                };
                Vungle_RewardedAd.OnAdClicked += () =>
                {
                    Debug.Log("Vungle_RewardedAd.OnAdClicked");
                    OnClickRewardedVideoAd?.Invoke(Sdk_Vungle, true);
                    // Grant the reward to the user
                    //Debug.Log($"Ad Completed: {adInfo.PlacementName}, Reward: {adReward.Name} - {adReward.Amount}");
                    //GrantReward(adReward.Name, adReward.Amount);
                };
				Vungle_RewardedAd.OnAdLeftApplication += () =>
                {
                    Debug.Log("Vungle_RewardedAd.OnAdLeftApplication");
                };
				Vungle_RewardedAd.OnAdStart += () =>
                {
                    Debug.Log("Vungle_RewardedAd.OnAdStart");
                };
                Vungle_RewardedAd.OnAdRewarded += () =>
                {
                    Debug.Log("Vungle_RewardedAd.OnAdRewarded");
                    OnShowRewardedVideoAd?.Invoke(Sdk_Vungle, true);
                };

            }

            // Load rewarded ad
            Vungle_RewardedAd.Load(VungleRewardUnit);
        }

        private void ShowRewardedVideoAdVungle()
        {
            if (Vungle_RewardedAd != null)
			{
                Vungle_RewardedAd.Show();
			}
			else
			{
                Debug.Log("ShowRewardedVideoAdVungle : Vungle_RewardedAd is null or not ready");
                OnShowRewardedVideoAd?.Invoke(Sdk_Vungle, false);
			}
        }
#endif
    }
}