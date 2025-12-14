using System.Collections;
using System.Collections.Generic;
using FrameWork.Kits.Sdk;
using UnityEngine;
using UnityEngine.Events;

#if FACEBOOK
public class FacebookInstantGameSdk : MonoBehaviour
{
    public UnityAction<int, bool> OnLoadBannerAdEvent;
    public UnityAction<int, bool> OnShowBannerAdEvent;
    public UnityAction<int, bool> OnLoadInterstitialAdEvent;
    public UnityAction<int, bool> OnShowInterstitialAdEvent;
    public UnityAction<int, bool> OnLoadRewardedVideoAdEvent;
    public UnityAction<int, bool> OnShowRewardedVideoAdEvent;
    public UnityAction<int, bool> OnLoadRewardedInterstitialAdEvent;
    public UnityAction<int, bool> OnShowRewardedInterstitialAdEvent;

    /// <summary>
    /// 查询是否启用facebook sdk的回调 0.不启用 1.启用
    /// </summary>
    /// <param name="state"></param>
    private void OnGetWebSaveState(int state)
    {
        if (state == 1)
        {
            Debug.Log("启用facebook sdk");
        }
        else
        {
            Debug.Log("不启用facebook sdk");
        }
    }

    /// <summary>
    /// facebook sdk的打印信息
    /// </summary>
    /// <param name="str"></param>
    private void OnUnityConsoleLog(string str)
    {
        Debug.Log(str);
    }

    /// <summary>
    /// facebook sdk的错误信息
    /// </summary>
    /// <param name="str"></param>
    private void OnUnityConsoleError(string str)
    {
        Debug.LogError(str);
    }

    /// <summary>
    /// Banner广告的加载回调
    /// </summary>
    private void OnLoadBannerAd(int success)
    {
        OnLoadBannerAdEvent?.Invoke(SdkKit.Sdk_Facebook, success == 1);
        OnLoadBannerAdEvent = null;
    }

    /// <summary>
    /// Banner广告的展示回调
    /// </summary>
    private void OnShowBannerAd(int success)
    {
        OnShowBannerAdEvent?.Invoke(SdkKit.Sdk_Facebook, success == 1);
        OnShowBannerAdEvent = null;
    }

    /// <summary>
    /// 插屏广告的加载回调
    /// </summary>
    private void OnLoadInterstitialAd(int success)
    {
        OnLoadInterstitialAdEvent?.Invoke(SdkKit.Sdk_Facebook, success == 1);
        OnLoadInterstitialAdEvent = null;
    }

    /// <summary>
    /// 插屏广告的展示回调
    /// </summary>
    private void OnShowInterstitialAd(int success)
    {
        OnShowInterstitialAdEvent?.Invoke(SdkKit.Sdk_Facebook, success == 1);
        OnShowInterstitialAdEvent = null;
    }

    /// <summary>
    /// 激励视频广告的加载回调
    /// </summary>
    private void OnLoadRewardedVideoAd(int success)
    {
        OnLoadRewardedVideoAdEvent?.Invoke(SdkKit.Sdk_Facebook, success == 1);
        OnLoadRewardedVideoAdEvent = null;
    }

    /// <summary>
    /// 激励视频广告的展示回调
    /// </summary>
    private void OnShowRewardedVideoAd(int success)
    {
        OnShowRewardedVideoAdEvent?.Invoke(SdkKit.Sdk_Facebook, success == 1);
        OnShowRewardedVideoAdEvent = null;
    }

    /// <summary>
    /// 激励插屏广告的加载回调
    /// </summary>
    private void OnLoadRewardedInterstitialAd(int success)
    {
        OnLoadRewardedInterstitialAdEvent?.Invoke(SdkKit.Sdk_Facebook, success == 1);
        OnLoadRewardedInterstitialAdEvent = null;
    }

    /// <summary>
    /// 激励插屏广告的展示回调
    /// </summary>
    private void OnShowRewardedInterstitialAd(int success)
    {
        OnShowRewardedInterstitialAdEvent?.Invoke(SdkKit.Sdk_Facebook, success == 1);
        OnShowRewardedInterstitialAdEvent = null;
    }
}
#endif
