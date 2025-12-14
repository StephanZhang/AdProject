using FrameWork.Tools;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace FrameWork.Kits.Sdk
{
    using System;
    using System.Collections.Generic;
    using global::FrameWork.Kits.Sdk.FrameWork.Kits.Sdk;
    using UnityEngine;
    using UnityEngine.UIElements;

    namespace FrameWork.Kits.Sdk
    {
        public static class AdRequestTracker
        {
            private static Dictionary<string, string> lastRequest = new Dictionary<string, string>();
            private static Dictionary<string, string> placementMap = new Dictionary<string, string>();

            /// <summary>
            /// 创建 requestId，并绑定广告位 placementId
            /// </summary>
            public static string NewRequest(string adType, string placementId)
            {
                string id = Guid.NewGuid().ToString();
                lastRequest[adType] = id;
                placementMap[adType] = placementId;
                return id;
            }

            public static string Current(string adType)
            {
                return lastRequest.ContainsKey(adType) ? lastRequest[adType] : "";
            }

            public static string Placement(string adType)
            {
                return placementMap.ContainsKey(adType) ? placementMap[adType] : "";
            }

            /// <summary>
            /// 发送广告生命周期日志
            /// </summary>
            public static void Log(string adType, string eventType, string extra = "")
            {
                string requestId = Current(adType);
                string placementId = Placement(adType);

                AdLogManager.GetInstance.SendAdEvent(
                    requestId: requestId,
                    eventType: eventType,
                    adType: adType,
                    placementId: placementId,
                    extra: extra
                );

                Debug.Log($"[AdLog] {adType} | {eventType} | {requestId} | {extra}");
            }
        }
    }



    /// <summary>
    /// 振动类型
    /// </summary>
    public enum VibrateType
    {
        Light,
        Medium,
        Heavy,
    }

    public partial class SdkKit : Singleton<SdkKit>
    {
        public const int Sdk_Weixin = 1 << 0;
        public const int Sdk_Douyin = 1 << 1;
        public const int Sdk_Facebook = 1 << 2;
        public const int Sdk_Admob = 1 << 3;
        public const int Sdk_Levelplay = 1 << 4;
        public const int Sdk_Pangle = 1 << 5;
		public const int Sdk_Vungle = 1 << 6;

        public UnityAction<int, bool> OnInitSdk;

        public UnityAction<int, bool> OnLoadBannerAd;
        public UnityAction<int, bool> OnShowBannerAd;
        public UnityAction<int, bool> OnClickBannerAd;

        public UnityAction<int, bool> OnLoadRectangleBannerAd;
        public UnityAction<int, bool> OnShowRectangleBannerAd;
        public UnityAction<int, bool> OnClickRectangleBannerAd;

        public UnityAction<int, bool> OnLoadInterstitialAd;
        public UnityAction<int, bool> OnShowInterstitialAd;
        public UnityAction<int, bool> OnClickInterstitialAd;
        public UnityAction<int, bool> OnCloseInterstitialAd;

        public UnityAction<int, bool> OnLoadRewardedVideoAd;
        public UnityAction<int, bool> OnShowRewardedVideoAd;
        public UnityAction<int, bool> OnClickRewardedVideoAd;
        public UnityAction<int, bool> OnCloseRewardedVideoAd;

        public UnityAction<int, bool> OnLoadRewardedInterstitialAd;
        public UnityAction<int, bool> OnShowRewardedInterstitialAd;
        public UnityAction<int, bool> OnClickRewardedInterstitialAd;

        public UnityAction<int, bool> OnLoadOpenAd;
        public UnityAction<int, bool> OnShowOpenAd;
        public UnityAction<int, bool> OnClickOpenAd;

        public UnityAction<int, bool> OnLoadNativeAd;
        public UnityAction<int, bool> OnShowNativeAd;
        public UnityAction<int, bool> OnClickNativeAd;

        public UnityAction<int, bool> OnLoadNativeBannerAd;
        public UnityAction<int, bool> OnShowNativeBannerAd;
        public UnityAction<int, bool> OnClickNativeBannerAd;

        /// <summary>
        /// 初始化SDK
        /// </summary>
        public void InitSdk(int mask)
        {
#if DOUYIN
            if (mask & Sdk_Douyin != 0)
                 InitSdkDouYin();
#endif

#if FACEBOOK
            if ((mask & Sdk_Facebook) != 0)
                InitSdkFacebook();
#endif

#if ADMOB
            if ((mask & Sdk_Admob) != 0)
                InitSdkAdmob();
#endif

#if LEVELPLAY
            if ((mask & Sdk_Levelplay) != 0)
                InitSdkLevelplay();
#endif

#if PANGLE
            if ((mask & Sdk_Pangle) != 0)
                InitSdkPangle();
#endif

#if VUNGLE
            if ((mask & Sdk_Vungle) != 0)
                InitSdkVungle();
#endif

            //
            OnLoadInterstitialAd += (sdk, result) =>
            {
                AdRequestTracker.Log("interstitial", result ? "load_success" : "load_fail");
            };

            OnShowInterstitialAd += (sdk, result) =>
            {
                AdRequestTracker.Log("interstitial", "impression");
            };

            OnClickInterstitialAd += (sdk, result) =>
            {
                AdRequestTracker.Log("interstitial", "click");
            };

            OnCloseInterstitialAd += (sdk, result) =>
            {
                AdRequestTracker.Log("interstitial", "close");
            };

            //
            OnLoadRewardedVideoAd += (sdk, result) =>
            {
                AdRequestTracker.Log("rewarded", result ? "load_success" : "load_fail");
            };

            OnShowRewardedVideoAd += (sdk, result) =>
            {
                AdRequestTracker.Log("rewarded", "impression");
            };

            OnClickRewardedVideoAd += (sdk, result) =>
            {
                AdRequestTracker.Log("rewarded", "click");
            };

            OnCloseRewardedVideoAd += (sdk, result) =>
            {
                AdRequestTracker.Log("rewarded", "close");
            };

            //
            OnLoadBannerAd += (sdk, result) =>
            {
                AdRequestTracker.Log("banner", result ? "load_success" : "load_fail");
            };

            OnShowBannerAd += (sdk, result) =>
            {
                AdRequestTracker.Log("banner", "impression");
            };

            OnClickBannerAd += (sdk, result) =>
            {
                AdRequestTracker.Log("banner", "click");
            };

            //
            OnLoadOpenAd += (sdk, result) =>
            {
                AdRequestTracker.Log("open", result ? "load_success" : "load_fail");
            };

            OnShowOpenAd += (sdk, result) =>
            {
                AdRequestTracker.Log("open", "impression");
            };

            OnClickOpenAd += (sdk, result) =>
            {
                AdRequestTracker.Log("open", "click");
            };

            //
            OnLoadRewardedInterstitialAd += (sdk, result) =>
            {
                AdRequestTracker.Log("rewarded_interstitial", result ? "load_success" : "load_fail");
            };

            OnShowRewardedInterstitialAd += (sdk, result) =>
            {
                AdRequestTracker.Log("rewarded_interstitial", "impression");
            };

            OnClickRewardedInterstitialAd += (sdk, result) =>
            {
                AdRequestTracker.Log("rewarded_interstitial", "click");
            };
        }

        /// <summary>
        /// 长振动
        /// </summary>
        /// <returns>无</returns>
        public void VibrateLong()
        {
#if DOUYIN
            VibrateLongDouYin();
#elif WEIXIN
            VibrateLongWeiXin();
#endif
        }

        /// <summary>
        /// 短振动
        /// </summary>
        /// <param name="type">振动类型</param>
        /// <returns>无</returns>
        public void VibrateShort(VibrateType type)
        {
#if DOUYIN
            VibrateShortDouYin(type);
#elif WEIXIN
            VibrateShortWeiXin(type);
#endif
        }

        /// <summary>
        /// 获取安全区域
        /// </summary>
        /// <returns>Rect类型</returns>
        public Rect GetSafeArea()
        {
#if DOUYIN
            return GetSafeAreaDouYin();
#elif WEIXIN
            return GetSafeAreaWeiXin();
#else
            return Screen.safeArea;
#endif
        }

        /// <summary>
        /// 获取窗口宽度
        /// </summary>
        /// <returns>float类型</returns>
        public float GetScreenWidth()
        {
#if DOUYIN
            return GetScreenWidthDouYin();
#elif WEIXIN
            return GetScreenWidthWeiXin();
#else
            return Screen.width;
#endif
        }

        /// <summary>
        /// 获取窗口高度
        /// </summary>
        /// <returns>float类型</returns>
        public float GetScreenHeight()
        {
#if DOUYIN
            return GetScreenHeightDouYin();
#elif WEIXIN
            return GetScreenHeightWeiXin();
#else
            return Screen.height;
#endif
        }

        /// <summary>
        /// 进入侧边栏
        /// </summary>
        /// <param name="callback"></param>
        public void GoToSideBar(UnityAction<bool> callback)
        {
#if DOUYIN
            GoToSideBarDouYin(callback);
#elif WEIXIN
#endif
        }

        /// <summary>
        /// 加载Banner广告
        /// </summary>
        public void LoadBannerAd(int mask, string position)
        {

            AdRequestTracker.NewRequest("banner", position);
            AdRequestTracker.Log("banner", "load_start");

#if DOUYIN
#endif

#if WEIXIN
#endif

#if FACEBOOK
            if ((mask & Sdk_Facebook) != 0)
                LoadBannerAdFacebook(position);
#endif

#if ADMOB
            if ((mask & Sdk_Admob) != 0)
                LoadBannerAdAdmob(position);
#endif

#if LEVELPLAY
            if ((mask & Sdk_Levelplay) != 0)
                LoadBannerAdLevelplay(position);
#endif

#if PANGLE
            if ((mask & Sdk_Pangle) != 0)
                LoadBannerAdPangle(position);
#endif

#if VUNGLE
            if ((mask & Sdk_Vungle) != 0)
                LoadBannerAdVungle(position);
#endif
        }

        /// <summary>
        /// 展示Banner广告
        /// </summary>
        public void ShowBannerAd(int mask)
        {
            AdRequestTracker.Log("banner", "show_start");

#if DOUYIN
#endif

#if WEIXIN
#endif

#if FACEBOOK
            if ((mask & Sdk_Facebook) != 0)
                ShowBannerAdFacebook();
#endif

#if ADMOB
            if ((mask & Sdk_Admob) != 0)
                ShowBannerAdAdmob();
#endif

#if LEVELPLAY
            if ((mask & Sdk_Levelplay) != 0)
                ShowBannerAdLevelplay();
#endif

#if PANGLE
            if ((mask & Sdk_Pangle) != 0)
                ShowBannerAdPangle();
#endif

#if VUNGLE
            if ((mask & Sdk_Vungle) != 0)
                ShowBannerAdVungle();
#endif
        }

        /// <summary>
        /// 隐藏Banner广告
        /// </summary>
        public void HideBannerAd(int mask)
        {
#if DOUYIN
#endif

#if WEIXIN
#endif

#if FACEBOOK
            if ((mask & Sdk_Facebook) != 0)
                HideBannerAdFacebook();
#endif

#if ADMOB
            if ((mask & Sdk_Admob) != 0)
                HideBannerAdAdmob();
#endif

#if LEVELPLAY
            if ((mask & Sdk_Levelplay) != 0)
                HideBannerAdLevelplay();
#endif

#if PANGLE
            if ((mask & Sdk_Pangle) != 0)
                HideBannerAdPangle();
#endif

#if VUNGLE
            if ((mask & Sdk_Vungle) != 0)
                HideBannerAdVungle();
#endif
        }

        /// <summary>
        /// 加载矩形Banner广告
        /// </summary>
        public void LoadRectangleBannerAd(int mask, string position)
        {
#if DOUYIN
#endif

#if WEIXIN
#endif

#if FACEBOOK
            if ((mask & Sdk_Facebook) != 0)
                LoadRectangleBannerAdFacebook(position);
#endif

#if ADMOB
#endif

#if PANGLE
#endif

#if VUNGLE
#endif
        }

        /// <summary>
        /// 展示矩形Banner广告
        /// </summary>
        public void ShowRectangleBannerAd(int mask)
        {
#if DOUYIN
#endif

#if WEIXIN
#endif

#if FACEBOOK
            if ((mask & Sdk_Facebook) != 0)
                ShowRectangleBannerAdFacebook();
#endif

#if ADMOB
#endif

#if PANGLE
#endif

#if VUNGLE
#endif
        }

        /// <summary>
        /// 隐藏矩形Banner广告
        /// </summary>
        public void HideRectangleBannerAd(int mask)
        {
#if DOUYIN
#endif

#if WEIXIN
#endif

#if FACEBOOK
            if ((mask & Sdk_Facebook) != 0)
                HideRectangleBannerAdFacebook();
#endif

#if ADMOB
#endif

#if PANGLE
#endif

#if VUNGLE
#endif
        }

        /// <summary>
        /// 加载插屏广告
        /// </summary>
        public void LoadInterstitialAd(int mask)
        {
            // ⭐ 指定广告类型
            string adType = "interstitial";
            string placement = "interstitial_default";  // 可按你的项目自定义

            // ⭐ 创建 requestId + placement 绑定
            AdRequestTracker.NewRequest(adType, placement);

            // ⭐ 记录加载开始
            AdRequestTracker.Log(adType, "load_start");

#if DOUYIN
#endif

#if WEIXIN
#endif

#if FACEBOOK
            if ((mask & Sdk_Facebook) != 0)
                LoadInterstitialAdFacebook();
#endif

#if ADMOB
            if ((mask & Sdk_Admob) != 0)
                LoadInterstitialAdAdmob();
#endif

#if LEVELPLAY
            if ((mask & Sdk_Levelplay) != 0)
                LoadInterstitialAdLevelplay();
#endif

#if PANGLE
            if ((mask & Sdk_Pangle) != 0)
                LoadInterstitialAdPangle();
#endif

#if VUNGLE
            if ((mask & Sdk_Vungle) != 0)
                LoadInterstitialAdVungle();
#endif
        }

        /// <summary>
        /// 展示插屏广告
        /// </summary>
        public void ShowInterstitialAd(int mask)
        {
            AdRequestTracker.Log("interstitial", "show_start");

#if DOUYIN
#endif

#if WEIXIN
#endif

#if FACEBOOK
            if ((mask & Sdk_Facebook) != 0)
                ShowInterstitialAdFacebook();
#endif

#if ADMOB
            if ((mask & Sdk_Admob) != 0)
                ShowInterstitialAdAdmob();
#endif

#if LEVELPLAY
            if ((mask & Sdk_Levelplay) != 0)
                ShowInterstitialAdLevelplay();
#endif

#if PANGLE
            if ((mask & Sdk_Pangle) != 0)
                ShowInterstitialAdPangle();
#endif

#if VUNGLE
            if ((mask & Sdk_Vungle) != 0)
                ShowInterstitialAdVungle();
#endif
        }

        /// <summary>
        /// 加载激励视频广告
        /// </summary>
        public void LoadRewardedVideoAd(int mask)
        {
            AdRequestTracker.NewRequest("rewarded", "rewarded_default");
            AdRequestTracker.Log("rewarded", "load_start"); 

#if DOUYIN
#endif

#if WEIXIN
#endif

#if FACEBOOK
            if ((mask & Sdk_Facebook) != 0)
                LoadRewardedVideoAdFacebook();
#endif

#if ADMOB
            if ((mask & Sdk_Admob) != 0)
                LoadRewardedVideoAdAdmob();
#endif

#if LEVELPLAY
            if ((mask & Sdk_Levelplay) != 0)
                LoadRewardedVideoAdLevelplay();
#endif

#if PANGLE
            if ((mask & Sdk_Pangle) != 0)
                LoadRewardedVideoAdPangle();
#endif

#if VUNGLE
            if ((mask & Sdk_Vungle) != 0)
                LoadRewardedVideoAdVungle();
#endif
        }

        /// <summary>
        /// 展示激励视频广告
        /// </summary>
        public void ShowRewardedVideoAd(int mask)
        {
            AdRequestTracker.Log("rewarded", "show_start");

#if DOUYIN
#endif

#if WEIXIN
#endif

#if FACEBOOK
            if ((mask & Sdk_Facebook) != 0)
                ShowRewardedVideoAdFacebook();
#endif

#if ADMOB
            if ((mask & Sdk_Admob) != 0)
                ShowRewardedVideoAdAdmob();
#endif

#if LEVELPLAY
            if ((mask & Sdk_Levelplay) != 0)
                ShowRewardedVideoAdLevelplay();
#endif

#if PANGLE
            if ((mask & Sdk_Pangle) != 0)
                ShowRewardedVideoAdPangle();
#endif

#if VUNGLE
            if ((mask & Sdk_Vungle) != 0)
                ShowRewardedVideoAdVungle();
#endif
        }

        /// <summary>
        /// 加载激励插屏广告
        /// </summary>
        public void LoadRewardedInterstitialAd(int mask)
        {
            AdRequestTracker.NewRequest("rewarded_interstitial", "rewarded_interstitial_default");
            AdRequestTracker.Log("rewarded_interstitial", "load_start");

#if DOUYIN
#endif

#if WEIXIN
#endif

#if FACEBOOK
            if ((mask & Sdk_Facebook) != 0)
                LoadRewardedInterstitialAdFacebook();
#endif

#if ADMOB
            if ((mask & Sdk_Admob) != 0)
                LoadRewardedInterstitialAdAdmob();
#endif

#if PANGLE
#endif

#if VUNGLE
#endif
        }

        /// <summary>
        /// 展示激励插屏广告
        /// </summary>
        public void ShowRewardedInterstitialAd(int mask)
        {
            AdRequestTracker.Log("rewarded_interstitial", "show_start");

#if DOUYIN
#endif

#if WEIXIN
#endif

#if FACEBOOK
            if ((mask & Sdk_Facebook) != 0)
                ShowRewardedInterstitialAdFacebook();
#endif

#if ADMOB
            if ((mask & Sdk_Admob) != 0)
                ShowRewardedInterstitialAdAdmob();
#endif

#if PANGLE
#endif

#if VUNGLE
#endif
        }

        /// <summary>
        /// 加载开屏广告
        /// </summary>
        public void LoadOpenAd(int mask)
        {
            AdRequestTracker.NewRequest("open", "open_default");
            AdRequestTracker.Log("open", "load_start");

#if DOUYIN
#endif

#if WEIXIN
#endif

#if FACEBOOK
#endif

#if ADMOB
            if ((mask & Sdk_Admob) != 0)
                LoadOpenAdAdmob();
#endif

#if PANGLE
            if ((mask & Sdk_Pangle) != 0)
                LoadOpenAdPangle();
#endif

#if VUNGLE
#endif
        }

        /// <summary>
        /// 展示开屏广告
        /// </summary>
        public void ShowOpenAd(int mask)
        {
            AdRequestTracker.Log("open", "open_start");

#if DOUYIN
#endif

#if WEIXIN
#endif

#if FACEBOOK
#endif

#if ADMOB
            if ((mask & Sdk_Admob) != 0)
                ShowOpenAdAdmob();
#endif

#if PANGLE
            if ((mask & Sdk_Pangle) != 0)
                ShowOpenAdPangle();
#endif

#if VUNGLE
#endif
        }

        /// <summary>
        /// 加载原生广告
        /// </summary>
        public void LoadNativeAd(int mask)
        {
#if DOUYIN
#endif

#if WEIXIN
#endif

#if FACEBOOK
            if ((mask & Sdk_Facebook) != 0)
                LoadNativeAdFacebook();
#endif

#if ADMOB
            if ((mask & Sdk_Admob) != 0)
                LoadNativeOverlayAdAdmob();
#endif

#if PANGLE
#endif

#if VUNGLE
#endif
        }

        /// <summary>
        /// 展示原生广告
        /// </summary>
        public void ShowNativeAd(int mask)
        {
#if DOUYIN
#endif

#if WEIXIN
#endif

#if FACEBOOK
            if ((mask & Sdk_Facebook) != 0)
                ShowNativeAdFacebook();
#endif

#if ADMOB
            if ((mask & Sdk_Admob) != 0)
                ShowNativeOverlayAdAdmob();
#endif

#if PANGLE
#endif

#if VUNGLE
#endif
        }

        /// <summary>
        /// 隐藏原生广告
        /// </summary>
        public void HideNativeAd(int mask)
        {
#if DOUYIN
#endif

#if WEIXIN
#endif

#if FACEBOOK
#endif

#if ADMOB
            if ((mask & Sdk_Admob) != 0)
                HideNativeOverlayAdAdmob();
#endif

#if PANGLE
#endif

#if VUNGLE
#endif
        }

        /// <summary>
        /// 渲染原生广告
        /// </summary>
        public void RenderNativeAd(int mask)
        {
#if DOUYIN
#endif

#if WEIXIN
#endif

#if FACEBOOK
#endif

#if ADMOB
            if ((mask & Sdk_Admob) != 0)
                RenderNativeOverlayAdAdmob();
#endif

#if PANGLE
#endif

#if VUNGLE
#endif
        }

        /// <summary>
        /// 加载原生Banner广告
        /// </summary>
        public void LoadNativeBannerAd(int mask)
        {
#if DOUYIN
#endif

#if WEIXIN
#endif

#if FACEBOOK
            if ((mask & Sdk_Facebook) != 0)
                LoadNativeBannerAdFacebook();
#endif

#if ADMOB
#endif

#if PANGLE
#endif

#if VUNGLE
#endif
        }

        /// <summary>
        /// 展示原生Banner广告
        /// </summary>
        public void ShowNativeBannerAd(int mask)
        {
#if DOUYIN
#endif

#if WEIXIN
#endif

#if FACEBOOK
            if ((mask & Sdk_Facebook) != 0)
                ShowNativeBannerAdFacebook();
#endif

#if ADMOB
#endif

#if PANGLE
#endif

#if VUNGLE
#endif
        }
    }
}

