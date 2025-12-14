using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FrameWork.Tools;
using UnityEngine.Events;
using FrameWork.Kits.Sdk;



namespace Game.Managers
{
    public class AdManager : MonoSingleton<AdManager>
    {
        public struct AdReqInfo
        {
            public int sdk;
            public int loadIndex;
            public string eventName;
            public string bannerPosition;
            public UnityAction<bool> callback;

            //zhangpeng add
            public List<int> tryList;
            public int currentSdk;
        }

        #region zhangpeng add
        private Dictionary<int, int> weightMap = new Dictionary<int, int>()
        {
                { SdkKit.Sdk_Facebook, 40 },
                { SdkKit.Sdk_Levelplay, 30 },
                //{ SdkKit.Sdk_UnityAds, 10 },
                { SdkKit.Sdk_Vungle, 15 },
                { SdkKit.Sdk_Pangle, 15 },
        };

        private int GetSdkByWeight(List<int> candidates)
        {
            int total = 0;
            foreach (var sdk in candidates)
                total += weightMap[sdk];

            int rand = UnityEngine.Random.Range(0, total);
            int sum = 0;

            foreach (var sdk in candidates)
            {
                sum += weightMap[sdk];
                if (rand < sum)
                    return sdk;
            }

            return candidates[0];
        }

        #endregion


        // banner、激励、插屏广告加载失败后，按这个顺序逐一尝试加载。
#if UNITY_EDITOR || WEIXIN || DOUYIN
        private List<int> sdkList = new List<int>() { };
#elif UNITY_ANDROID
        //private List<int> sdkList = new List<int>() { SdkKit.Sdk_Admob, SdkKit.Sdk_Levelplay, SdkKit.Sdk_Facebook, SdkKit.Sdk_Pangle, SdkKit.Sdk_Vungle };
        private List<int> sdkList = new List<int>() { SdkKit.Sdk_Levelplay, SdkKit.Sdk_Pangle, SdkKit.Sdk_Vungle };
#elif UNITY_IOS
        //private List<int> sdkList = new List<int>() { SdkKit.Sdk_Levelplay };
        private List<int> sdkList = new List<int>() { SdkKit.Sdk_Levelplay, SdkKit.Sdk_Pangle, SdkKit.Sdk_Vungle };
#elif UNITY_WEBGL
        private List<int> sdkList = new List<int>() { SdkKit.Sdk_Facebook };
#endif

        public override void _Start()
        {
        }

        public override void _Update()
        {
            
        }

        private int initSdkCount = 0;
        public void InitSdk()
        {
            SdkKit.Instance.OnInitSdk = OnInitSdkCallback;

            SdkKit.Instance.OnLoadBannerAd = OnLoadBannerAdCallback;
            SdkKit.Instance.OnShowBannerAd = OnShowBannerAdCallback;
            SdkKit.Instance.OnClickBannerAd = OnClickBannerAdCallback;

            SdkKit.Instance.OnLoadInterstitialAd = OnLoadInterstitialAdCallback;
            SdkKit.Instance.OnShowInterstitialAd = OnShowInterstitialAdCallback;
            SdkKit.Instance.OnClickInterstitialAd = OnClickInterstitialAdCallback;
            SdkKit.Instance.OnCloseInterstitialAd = OnCloseInterstitialAdCallback;

            SdkKit.Instance.OnLoadRewardedVideoAd = OnLoadRewardedVideoAdCallback;
            SdkKit.Instance.OnShowRewardedVideoAd = OnShowRewardedVideoAdCallback;
            SdkKit.Instance.OnClickRewardedVideoAd = OnClickRewardedVideoAdCallback;
            SdkKit.Instance.OnCloseRewardedVideoAd = OnCloseRewardedVideoAdCallback;

            SdkKit.Instance.OnLoadRewardedInterstitialAd = OnLoadRewardedInterstitialAdCallback;
            SdkKit.Instance.OnShowRewardedInterstitialAd = OnShowRewardedInterstitialAdCallback;
            SdkKit.Instance.OnClickRewardedInterstitialAd = OnClickRewardedInterstitialAdCallback;

            SdkKit.Instance.OnLoadOpenAd = OnLoadOpenAdCallback;
            SdkKit.Instance.OnShowOpenAd = OnShowOpenAdCallback;
            SdkKit.Instance.OnClickOpenAd = OnClickOpenAdCallback;

            initSdkCount = sdkList.Count;

            int initSdkMask = 0;
            for (int i = 0; i < sdkList.Count; i++)
            {
                initSdkMask |= sdkList[i];
            }

            SdkKit.Instance.InitSdk(initSdkMask);
        }

        public bool IsInited = false;
        public UnityAction<bool> InitSdkCallback;
        private void OnInitSdkCallback(int sdk, bool success)
        {
            initSdkCount--;
            if (initSdkCount == 0)
            {
                IsInited = true;
                InitSdkCallback?.Invoke(success);
            }
        }

        private AdReqInfo bannerAdReq;
        public void LoadBannerAd(string eventName, string position, UnityAction<bool> callback)
        {
            if (IsSupportBannerAd())
            {
                bannerAdReq.sdk = 0;
                bannerAdReq.loadIndex = 0;
                bannerAdReq.bannerPosition = position;
                bannerAdReq.callback = callback;
                bannerAdReq.eventName = eventName;

                AnalyticsManager.GetInstance.ReportAd(sdkList[0], $"{eventName}_HF_LOAD");

                //zhangpeng remove
                //SdkKit.Instance.LoadBannerAd(sdkList[0], position);
                //zhangpeng add
#if UNITY_ANDROID || UNITY_IOS
                List<int> candidates = new List<int>(sdkList);
                int sdk = GetSdkByWeight(candidates);

                bannerAdReq.tryList = candidates;     // 记录剩余
                bannerAdReq.currentSdk = sdk;

                SdkKit.Instance.LoadBannerAd(sdk, position);
#else
        SdkKit.Instance.LoadBannerAd(sdkList[0], position);
#endif
            }
        }

        private void OnLoadBannerAdCallback_Old(int sdk, bool success)
        {
            if (!success)
            {
                if (bannerAdReq.loadIndex == -1)
                    return;

                bannerAdReq.loadIndex++;
                if (bannerAdReq.loadIndex < sdkList.Count)
                {
                    sdk = sdkList[bannerAdReq.loadIndex];
                    AnalyticsManager.GetInstance.ReportAd(sdk, $"{bannerAdReq.eventName}_HF_LOAD");

                    SdkKit.Instance.LoadBannerAd(sdk, bannerAdReq.bannerPosition);
                }
                else
                {
                    bannerAdReq.loadIndex = -1;
                    bannerAdReq.callback?.Invoke(false);
                }
            }
            else
            {
                AnalyticsManager.GetInstance.ReportAd(sdk, $"{bannerAdReq.eventName}_HF_LOAD_OK");

                bannerAdReq.sdk = sdk;
                bannerAdReq.callback?.Invoke(true);
            }
        }

        private void OnLoadBannerAdCallback(int sdk, bool success)
        {
#if UNITY_ANDROID || UNITY_IOS
            if (!success)
            {
                bannerAdReq.tryList.Remove(sdk);

                if (bannerAdReq.tryList.Count > 0)
                {
                    int next = GetSdkByWeight(bannerAdReq.tryList);
                    bannerAdReq.currentSdk = next;
                    SdkKit.Instance.LoadBannerAd(next, bannerAdReq.bannerPosition);

                    AnalyticsManager.GetInstance.ReportAd(sdk, $"{bannerAdReq.eventName}_HF_LOAD");
                }
                else
                {
                    bannerAdReq.callback?.Invoke(false);
                }
            }
            else
            {
                AnalyticsManager.GetInstance.ReportAd(sdk, $"{bannerAdReq.eventName}_HF_LOAD_OK");
                bannerAdReq.currentSdk = sdk;
                bannerAdReq.callback?.Invoke(true);
            }
#else
        OnLoadBannerAdCallback_Old(sdk,success);
#endif
        }

        public void ShowBannerAd(UnityAction<bool> callback)
        {
            bannerAdReq.callback = callback;
            SdkKit.Instance.ShowBannerAd(bannerAdReq.sdk);
        }

        private void OnShowBannerAdCallback(int sdk, bool success)
        {
            if (success)
                AnalyticsManager.GetInstance.ReportAd(sdk, $"{bannerAdReq.eventName}_HF_SHOW_OK");

            bannerAdReq.callback?.Invoke(success);
        }

        private void OnClickBannerAdCallback(int sdk, bool success)
        {
            AnalyticsManager.GetInstance.ReportAd(sdk, $"{bannerAdReq.eventName}_HF_CLICK");
        }

        public void HideBannerAd()
        {
            SdkKit.Instance.HideBannerAd(bannerAdReq.sdk);
        }

        //public void LoadRectangleBannerAd(string position, UnityAction<bool> callback)
        //{
        //}

        //public void ShowRectangleBannerAd(UnityAction<bool> callback)
        //{
        //}

        //public void HideRectangleBannerAd()
        //{
        //}

        private AdReqInfo interstitialAdReq;
        public void LoadInterstitialAd(string eventName, UnityAction<bool> callback)
        {
            if (IsSupportInterstitialAd())
            {
                interstitialAdReq.sdk = 0;
                interstitialAdReq.loadIndex = 0;
                interstitialAdReq.callback = callback;
                interstitialAdReq.eventName = eventName;

                AnalyticsManager.GetInstance.ReportAd(sdkList[0], $"{eventName}_CP_LOAD");

                SdkKit.Instance.LoadInterstitialAd(sdkList[0]);
            }
        }

        private void OnLoadInterstitialAdCallback(int sdk, bool success)
        {
            if (!success)
            {
                if (interstitialAdReq.loadIndex == -1)
                    return;

                interstitialAdReq.loadIndex++;
                if (interstitialAdReq.loadIndex < sdkList.Count)
                {
                    sdk = sdkList[interstitialAdReq.loadIndex];
                    AnalyticsManager.GetInstance.ReportAd(sdk, $"{interstitialAdReq.eventName}_CP_LOAD");

                    SdkKit.Instance.LoadInterstitialAd(sdk);
                }
                else
                {
                    interstitialAdReq.loadIndex = -1;
                    interstitialAdReq.callback?.Invoke(false);
                }
            }
            else
            {
                AnalyticsManager.GetInstance.ReportAd(sdk, $"{interstitialAdReq.eventName}_CP_LOAD_OK");

                interstitialAdReq.sdk = sdk;
                interstitialAdReq.callback?.Invoke(true);
            }
        }

        public void ShowInterstitialAd(UnityAction<bool> callback)
        {
            interstitialAdReq.callback = callback;
            SdkKit.Instance.ShowInterstitialAd(interstitialAdReq.sdk);
#if UNITY_IOS
            // 音量设置为最小
            SoundManager.GetInstance.SetVolume(0);
#endif
        }

        private void OnShowInterstitialAdCallback(int sdk, bool success)
        {
            if (success)
                AnalyticsManager.GetInstance.ReportAd(sdk, $"{interstitialAdReq.eventName}_CP_SHOW_OK");

            interstitialAdReq.callback?.Invoke(success);
        }

        private void OnClickInterstitialAdCallback(int sdk, bool success)
        {
            AnalyticsManager.GetInstance.ReportAd(sdk, $"{interstitialAdReq.eventName}_CP_CLICK");
        }

        private void OnCloseInterstitialAdCallback(int sdk, bool success)
        {
#if UNITY_IOS
            // 恢复音量
            SoundManager.GetInstance.SetVolume(1);
#endif
        }

        private AdReqInfo rewardedVideoAdReq;
        public void LoadRewardedVideoAd(string eventName, UnityAction<bool> callback)
        {
            if (IsSupportRewardedVideoAd())
            {
                rewardedVideoAdReq.sdk = 0;
                rewardedVideoAdReq.loadIndex = 0;
                rewardedVideoAdReq.callback = callback;
                rewardedVideoAdReq.eventName = eventName;

                AnalyticsManager.GetInstance.ReportAd(sdkList[0], $"{eventName}_JL_LOAD");

                SdkKit.Instance.LoadRewardedVideoAd(sdkList[0]);
            }
            else
            {
#if UNITY_EDITOR || WEIXIN
                callback?.Invoke(true);
#endif
            }
        }

        private void OnLoadRewardedVideoAdCallback(int sdk, bool success)
        {
            if (!success)
            {
                if (rewardedVideoAdReq.loadIndex == -1)
                    return;

                rewardedVideoAdReq.loadIndex++;
                if (rewardedVideoAdReq.loadIndex < sdkList.Count)
                {
                    sdk = sdkList[rewardedVideoAdReq.loadIndex];
                    AnalyticsManager.GetInstance.ReportAd(sdk, $"{rewardedVideoAdReq.eventName}_JL_LOAD");

                    SdkKit.Instance.LoadRewardedVideoAd(sdk);
                }
                else
                {
                    rewardedVideoAdReq.loadIndex = -1;
                    rewardedVideoAdReq.callback?.Invoke(false);
                }
            }
            else
            {
                AnalyticsManager.GetInstance.ReportAd(sdk, $"{rewardedVideoAdReq.eventName}_JL_LOAD_OK");

                rewardedVideoAdReq.sdk = sdk;
                rewardedVideoAdReq.callback?.Invoke(true);
            }
        }

        public void ShowRewardedVideoAd(UnityAction<bool> callback)
        {
#if UNITY_EDITOR || WEIXIN
            callback?.Invoke(true);
                return;
#endif
            rewardedVideoAdReq.callback = callback;
            SdkKit.Instance.ShowRewardedVideoAd(rewardedVideoAdReq.sdk);
#if UNITY_IOS
            // 音量设置为最小
            SoundManager.GetInstance.SetVolume(0);
#endif
        }

        private UnityAction<bool> showRewardedVideoAdCallback;
        private void OnShowRewardedVideoAdCallback(int sdk, bool success)
        {
            if (success)
                AnalyticsManager.GetInstance.ReportAd(sdk, $"{rewardedVideoAdReq.eventName}_JL_SHOW_OK");

            rewardedVideoAdReq.callback?.Invoke(success);
        }

        private void OnClickRewardedVideoAdCallback(int sdk, bool success)
        {
            AnalyticsManager.GetInstance.ReportAd(sdk, $"{rewardedVideoAdReq.eventName}_JL_CLICK");
        }

        private void OnCloseRewardedVideoAdCallback(int sdk, bool success)
        {
#if UNITY_IOS
            // 恢复音量
            SoundManager.GetInstance.SetVolume(1);
#endif
        }

        private AdReqInfo rewardedInterstitialAdReq;
        public void LoadRewardedInterstitialAd(string eventName, UnityAction<bool> callback)
        {
            if (IsSupportRewardedInterstitialAd())
            {
                rewardedInterstitialAdReq.sdk = 0;
                rewardedInterstitialAdReq.loadIndex = 0;
                rewardedInterstitialAdReq.callback = callback;
                rewardedInterstitialAdReq.eventName = eventName;

                int sdk = GetRewardedInterstitialAdSdk(0);

                AnalyticsManager.GetInstance.ReportAd(sdk, $"{eventName}_JLCP_LOAD");

                SdkKit.Instance.LoadRewardedInterstitialAd(sdk);
            }
        }

        private void OnLoadRewardedInterstitialAdCallback(int sdk, bool success)
        {
            if (!success)
            {
                if (rewardedInterstitialAdReq.loadIndex == -1)
                    return;

                rewardedInterstitialAdReq.loadIndex++;
                int nextSdk = GetRewardedInterstitialAdSdk(rewardedInterstitialAdReq.loadIndex);
                if (nextSdk != -1)
                {
                    rewardedInterstitialAdReq.loadIndex = sdkList.IndexOf(nextSdk);
                    AnalyticsManager.GetInstance.ReportAd(nextSdk, $"{rewardedInterstitialAdReq.eventName}_JLCP_LOAD");

                    SdkKit.Instance.LoadRewardedInterstitialAd(nextSdk);
                }
                else
                {
                    rewardedInterstitialAdReq.loadIndex = -1;
                    rewardedInterstitialAdReq.callback?.Invoke(false);
                }
            }
            else
            {
                AnalyticsManager.GetInstance.ReportAd(sdk, $"{rewardedInterstitialAdReq.eventName}_JLCP_LOAD_OK");

                rewardedInterstitialAdReq.sdk = sdk;
                rewardedInterstitialAdReq.callback?.Invoke(true);
            }
        }

        public void ShowRewardedInterstitialAd(UnityAction<bool> callback)
        {
            rewardedInterstitialAdReq.callback = callback;
            SdkKit.Instance.ShowRewardedInterstitialAd(rewardedInterstitialAdReq.sdk);
        }

        private void OnShowRewardedInterstitialAdCallback(int sdk, bool success)
        {
            if (success)
                AnalyticsManager.GetInstance.ReportAd(sdk, $"{rewardedInterstitialAdReq.eventName}_JLCP_SHOW_OK");

            rewardedInterstitialAdReq.callback?.Invoke(success);
        }

        private void OnClickRewardedInterstitialAdCallback(int sdk, bool success)
        {
            AnalyticsManager.GetInstance.ReportAd(sdk, $"{rewardedInterstitialAdReq.eventName}_JLCP_CLICK");
        }

        private AdReqInfo openAdReq;
        public void LoadOpenAd(string eventName, UnityAction<bool> callback)
        {
            if (IsSupportOpenAd())
            {
                openAdReq.sdk = 0;
                openAdReq.loadIndex = 0;
                openAdReq.callback = callback;
                openAdReq.eventName = eventName;

                int sdk = GetOpenAdSdk(0);

                AnalyticsManager.GetInstance.ReportAd(sdk, $"{eventName}_KP_LOAD");

                SdkKit.Instance.LoadOpenAd(sdk);
            }
        }

        private void OnLoadOpenAdCallback(int sdk, bool success)
        {
            if (!success)
            {
                if (openAdReq.loadIndex == -1)
                    return;

                openAdReq.loadIndex++;
                int nextSdk = GetOpenAdSdk(openAdReq.loadIndex);
                if (nextSdk != -1)
                {
                    openAdReq.loadIndex = sdkList.IndexOf(nextSdk);
                    AnalyticsManager.GetInstance.ReportAd(nextSdk, $"{openAdReq.eventName}_KP_LOAD");

                    SdkKit.Instance.LoadOpenAd(nextSdk);
                }
                else
                {
                    openAdReq.loadIndex = -1;
                    openAdReq.callback?.Invoke(false);
                }
            }
            else
            {
                AnalyticsManager.GetInstance.ReportAd(sdk, $"{openAdReq.eventName}_KP_LOAD_OK");

                openAdReq.sdk = sdk;
                openAdReq.callback?.Invoke(true);
            }
        }

        public void ShowOpenAd(UnityAction<bool> callback)
        {
            openAdReq.callback = callback;
            SdkKit.Instance.ShowOpenAd(SdkKit.Sdk_Admob);
        }

        private void OnShowOpenAdCallback(int sdk, bool success)
        {
            if (success)
                AnalyticsManager.GetInstance.ReportAd(SdkKit.Sdk_Admob, $"{openAdReq.eventName}_KP_SHOW_OK");

            openAdReq.callback?.Invoke(success);
        }

        private void OnClickOpenAdCallback(int sdk, bool success)
        {
            AnalyticsManager.GetInstance.ReportAd(SdkKit.Sdk_Admob, $"{openAdReq.eventName}_KP_CLICK");
        }

        //public void LoadNativeAd(UnityAction<bool> callback)
        //{
        //}

        //public void ShowNativeAd(UnityAction<bool> callback)
        //{
        //}

        //public void HideNativeAd(UnityAction<bool> callback)
        //{
        //}

        //public void RenderNativeAd(UnityAction<bool> callback)
        //{
        //}

        //public void LoadNativeBannerAd(UnityAction<bool> callback)
        //{
        //}

        //public void ShowNativeBannerAd(UnityAction<bool> callback)
        //{
        //}

        public bool IsSupportAd()
        {
            return sdkList.Count > 0;
        }

        public bool IsSupportBannerAd()
        {
            return sdkList.Count > 0;
        }

        public bool IsSupportInterstitialAd()
        {
            return sdkList.Count > 0;
        }

        public bool IsSupportRewardedVideoAd()
        {
            return sdkList.Count > 0;
        }

        public bool IsSupportRewardedInterstitialAd()
        {
#if UNITY_IOS
            return sdkList.Contains(SdkKit.Sdk_Admob);
#elif UNITY_ANDROID
            return sdkList.Contains(SdkKit.Sdk_Admob) || sdkList.Contains(SdkKit.Sdk_Facebook);
#else
            return false;
#endif
        }

        public bool IsSupportOpenAd()
        {
            return sdkList.Contains(SdkKit.Sdk_Admob) || sdkList.Contains(SdkKit.Sdk_Pangle);
        }

        private int GetRewardedInterstitialAdSdk(int start)
        {
            for (int i = 0; i < sdkList.Count; i++)
            {
                int sdk = sdkList[i];
#if UNITY_IOS
                if (i >= start && sdk == SdkKit.Sdk_Admob)
#elif UNITY_ANDROID
                if (i >= start && (sdk == SdkKit.Sdk_Admob || sdk == SdkKit.Sdk_Facebook))
#endif
                {
                    return sdk;
                }
            }
            return -1;
        }

        private int GetOpenAdSdk(int start)
        {
            for (int i = 0; i < sdkList.Count; i++)
            {
                int sdk = sdkList[i];
                if (i >= start && (sdk == SdkKit.Sdk_Admob || sdk == SdkKit.Sdk_Pangle))
                {
                    return sdk;
                }
            }
            return -1;
        }
    }
}