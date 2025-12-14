using UnityEngine;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AOT;
using AudienceNetwork.Utility;

namespace AudienceNetwork
{
    public delegate void FBRewardedInterstitialAdBridgeCallback();
    public delegate void FBRewardedInterstitialAdBridgeErrorCallback(string error);
    internal delegate void FBRewardedInterstitialAdBridgeExternalCallback(int uniqueId);
    internal delegate void FBRewardedInterstitialAdBridgeErrorExternalCallback(int uniqueId, string error);

    public sealed class RewardedInterstitialAd : IDisposable
    {
        private readonly int uniqueId;
        private bool isLoaded;
        private AdHandler handler;

        public string PlacementId { get; private set; }

        public FBRewardedInterstitialAdBridgeCallback RewardedInterstitialAdDidLoad
        {
            internal get
            {
                return rewardedInterstitialAdDidLoad;
            }
            set
            {
                rewardedInterstitialAdDidLoad = value;
                RewardedInterstitialAdBridge.Instance.OnLoad(uniqueId, rewardedInterstitialAdDidLoad);
            }
        }

        public FBRewardedInterstitialAdBridgeCallback RewardedInterstitialAdWillLogImpression
        {
            internal get
            {
                return rewardedInterstitialAdWillLogImpression;
            }
            set
            {
                rewardedInterstitialAdWillLogImpression = value;
                RewardedInterstitialAdBridge.Instance.OnImpression(uniqueId, rewardedInterstitialAdWillLogImpression);
            }
        }

        public FBRewardedInterstitialAdBridgeErrorCallback RewardedInterstitialAdDidFailWithError
        {
            internal get
            {
                return rewardedInterstitialAdDidFailWithError;
            }
            set
            {
                rewardedInterstitialAdDidFailWithError = value;
                RewardedInterstitialAdBridge.Instance.OnError(uniqueId, rewardedInterstitialAdDidFailWithError);
            }
        }

        public FBRewardedInterstitialAdBridgeCallback RewardedInterstitialAdDidClick
        {
            internal get
            {
                return rewardedInterstitialAdDidClick;
            }
            set
            {
                rewardedInterstitialAdDidClick = value;
                RewardedInterstitialAdBridge.Instance.OnClick(uniqueId, rewardedInterstitialAdDidClick);
            }
        }

        public FBRewardedInterstitialAdBridgeCallback RewardedInterstitialAdWillClose
        {
            internal get
            {
                return rewardedInterstitialAdWillClose;
            }
            set
            {
                rewardedInterstitialAdWillClose = value;
                RewardedInterstitialAdBridge.Instance.OnWillClose(uniqueId, rewardedInterstitialAdWillClose);
            }
        }

        public FBRewardedInterstitialAdBridgeCallback RewardedInterstitialAdDidClose
        {
            internal get
            {
                return rewardedInterstitialAdDidClose;
            }
            set
            {
                rewardedInterstitialAdDidClose = value;
                RewardedInterstitialAdBridge.Instance.OnDidClose(uniqueId, rewardedInterstitialAdDidClose);
            }
        }

        public FBRewardedInterstitialAdBridgeCallback RewardedInterstitialAdComplete
        {
            internal get
            {
                return rewardedInterstitialAdComplete;
            }
            set
            {
                rewardedInterstitialAdComplete = value;
                RewardedInterstitialAdBridge.Instance.OnComplete(uniqueId, rewardedInterstitialAdComplete);
            }
        }

        public FBRewardedInterstitialAdBridgeCallback RewardedInterstitialAdDidSucceed
        {
            internal get
            {
                return rewardedInterstitialAdDidSucceed;
            }
            set
            {
                rewardedInterstitialAdDidSucceed = value;
                RewardedInterstitialAdBridge.Instance.OnDidSucceed(uniqueId, rewardedInterstitialAdDidSucceed);
            }
        }

        public FBRewardedInterstitialAdBridgeCallback RewardedInterstitialAdDidFail
        {
            internal get
            {
                return rewardedInterstitialAdDidFail;
            }
            set
            {
                rewardedInterstitialAdDidFail = value;
                RewardedInterstitialAdBridge.Instance.OnDidFail(uniqueId, rewardedInterstitialAdDidFail);
            }
        }

        public FBRewardedInterstitialAdBridgeCallback RewardedInterstitialAdActivityDestroyed
        {
            internal get
            {
                return rewardedInterstitialAdActivityDestroyed;
            }
            set
            {
                rewardedInterstitialAdActivityDestroyed = value;
                RewardedInterstitialAdBridge.Instance.OnActivityDestroyed(uniqueId, rewardedInterstitialAdActivityDestroyed);
            }
        }

        public FBRewardedInterstitialAdBridgeCallback rewardedInterstitialAdDidLoad;
        public FBRewardedInterstitialAdBridgeCallback rewardedInterstitialAdWillLogImpression;
        public FBRewardedInterstitialAdBridgeErrorCallback rewardedInterstitialAdDidFailWithError;
        public FBRewardedInterstitialAdBridgeCallback rewardedInterstitialAdDidClick;
        public FBRewardedInterstitialAdBridgeCallback rewardedInterstitialAdWillClose;
        public FBRewardedInterstitialAdBridgeCallback rewardedInterstitialAdDidClose;
		public FBRewardedInterstitialAdBridgeCallback rewardedInterstitialAdComplete;
        public FBRewardedInterstitialAdBridgeCallback rewardedInterstitialAdDidSucceed;
        public FBRewardedInterstitialAdBridgeCallback rewardedInterstitialAdDidFail;
        public FBRewardedInterstitialAdBridgeCallback rewardedInterstitialAdActivityDestroyed;

        public RewardedInterstitialAd(string placementId)
        {
            //AudienceNetworkAds.Initialize();

            PlacementId = placementId;

            if (Application.platform != RuntimePlatform.OSXEditor)
            {
                uniqueId = RewardedInterstitialAdBridge.Instance.Create(placementId, this);

                RewardedInterstitialAdBridge.Instance.OnLoad(uniqueId, RewardedInterstitialAdDidLoad);
                RewardedInterstitialAdBridge.Instance.OnImpression(uniqueId, RewardedInterstitialAdWillLogImpression);
                RewardedInterstitialAdBridge.Instance.OnClick(uniqueId, RewardedInterstitialAdDidClick);
                RewardedInterstitialAdBridge.Instance.OnError(uniqueId, RewardedInterstitialAdDidFailWithError);
                RewardedInterstitialAdBridge.Instance.OnWillClose(uniqueId, RewardedInterstitialAdWillClose);
                RewardedInterstitialAdBridge.Instance.OnDidClose(uniqueId, RewardedInterstitialAdDidClose);
                RewardedInterstitialAdBridge.Instance.OnComplete(uniqueId, RewardedInterstitialAdComplete);
                RewardedInterstitialAdBridge.Instance.OnDidSucceed(uniqueId, RewardedInterstitialAdDidSucceed);
                RewardedInterstitialAdBridge.Instance.OnDidFail(uniqueId, RewardedInterstitialAdDidFail);
                RewardedInterstitialAdBridge.Instance.OnActivityDestroyed(uniqueId, RewardedInterstitialAdActivityDestroyed);
            }
        }

        ~RewardedInterstitialAd()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        private void Dispose(Boolean iAmBeingCalledFromDisposeAndNotFinalize)
        {
            Debug.Log("Interstitial Ad Disposed.");
            RewardedInterstitialAdBridge.Instance.Release(uniqueId);
        }

        public override string ToString()
        {
            return string.Format(
                       "[RewardedInterstitialAd: " +
                       "PlacementId={0}, " +
                       "InterstitialAdDidLoad={1}, " +
                       "InterstitialAdWillLogImpression={2}, " +
                       "InterstitialAdDidFailWithError={3}, " +
                       "InterstitialAdDidClick={4}, " +
                       "InterstitialAdWillClose={5}, " +
                       "InterstitialAdDidClose={6}], " +
                       "InterstitialAdActivityDestroyed={7}]",
                       PlacementId,
                       RewardedInterstitialAdDidLoad,
                       RewardedInterstitialAdWillLogImpression,
                       RewardedInterstitialAdDidFailWithError,
                       RewardedInterstitialAdDidClick,
                       RewardedInterstitialAdWillClose,
                       RewardedInterstitialAdDidClose,
                       RewardedInterstitialAdActivityDestroyed);
        }

        public void Register(GameObject gameObject)
        {
            handler = gameObject.AddComponent<AdHandler>();
        }

        public void LoadAd()
        {
            if (Application.platform != RuntimePlatform.OSXEditor)
            {
                RewardedInterstitialAdBridge.Instance.Load(uniqueId);
            }
            else
            {
                RewardedInterstitialAdDidLoad();
            }
        }

        public void LoadAd(String bidPayload)
        {
            if (Application.platform != RuntimePlatform.OSXEditor)
            {
                RewardedInterstitialAdBridge.Instance.Load(uniqueId, bidPayload);
            }
            else
            {
                RewardedInterstitialAdDidLoad();
            }
        }

        public bool IsValid()
        {
            if (Application.platform != RuntimePlatform.OSXEditor)
            {
                return (isLoaded && RewardedInterstitialAdBridge.Instance.IsValid(uniqueId));
            }
            else
            {
                return true;
            }
        }

        internal void LoadAdFromData()
        {
            isLoaded = true;

            if (RewardedInterstitialAdDidLoad != null)
            {
                handler.ExecuteOnMainThread(() =>
                {
                    RewardedInterstitialAdDidLoad();
                });
            }
        }

        public bool Show()
        {
            return RewardedInterstitialAdBridge.Instance.Show(uniqueId);
        }

        public void SetExtraHints(ExtraHints extraHints)
        {
            RewardedInterstitialAdBridge.Instance.SetExtraHints(uniqueId, extraHints);
        }

        internal void ExecuteOnMainThread(Action action)
        {
            if (handler)
            {
                handler.ExecuteOnMainThread(action);
            }
        }

        public static implicit operator bool(RewardedInterstitialAd obj)
        {
            return !(object.ReferenceEquals(obj, null));
        }
    }

    internal interface IRewardedInterstitialAdBridge
    {
        int Create(string placementId,
                   RewardedInterstitialAd rewardedInterstitialAd);

        int Load(int uniqueId);

        int Load(int uniqueId, String bidPayload);

        bool IsValid(int uniqueId);

        bool Show(int uniqueId);

        void SetExtraHints(int uniqueId, ExtraHints extraHints);

        void Release(int uniqueId);

        void OnLoad(int uniqueId,
                    FBRewardedInterstitialAdBridgeCallback callback);

        void OnImpression(int uniqueId,
                          FBRewardedInterstitialAdBridgeCallback callback);

        void OnClick(int uniqueId,
                     FBRewardedInterstitialAdBridgeCallback callback);

        void OnError(int uniqueId,
                     FBRewardedInterstitialAdBridgeErrorCallback callback);

        void OnWillClose(int uniqueId,
                         FBRewardedInterstitialAdBridgeCallback callback);

        void OnDidClose(int uniqueId,
                        FBRewardedInterstitialAdBridgeCallback callback);

        void OnComplete(int uniqueId,
                        FBRewardedInterstitialAdBridgeCallback callback);

        void OnDidSucceed(int uniqueId,
                          FBRewardedInterstitialAdBridgeCallback callback);

        void OnDidFail(int uniqueId,
                       FBRewardedInterstitialAdBridgeCallback callback);

        void OnActivityDestroyed(int uniqueId,
                                 FBRewardedInterstitialAdBridgeCallback callback);
    }

    internal class RewardedInterstitialAdBridge : IRewardedInterstitialAdBridge
    {

        /* Interface to Interstitial implementation */

        public static readonly IRewardedInterstitialAdBridge Instance;

        internal RewardedInterstitialAdBridge()
        {
        }

        static RewardedInterstitialAdBridge()
        {
            Instance = RewardedInterstitialAdBridge.CreateInstance();
        }

        private static IRewardedInterstitialAdBridge CreateInstance()
        {
            if (Application.platform != RuntimePlatform.OSXEditor)
            {
#if UNITY_IOS
                return new RewardedInterstitialAdBridgeIOS();
#elif UNITY_ANDROID
                return new RewardedInterstitialAdBridgeAndroid();
#endif
            }
            return new RewardedInterstitialAdBridge();

        }

        public virtual int Create(string placementId,
                                  RewardedInterstitialAd rewardedInterstitialAd)
        {
            return 123;
        }

        public virtual int Load(int uniqueId)
        {
            return 123;
        }

        public virtual int Load(int uniqueId, String bidPayload)
        {
            return 123;
        }

        public virtual bool IsValid(int uniqueId)
        {
            return true;
        }

        public virtual bool Show(int uniqueId)
        {
            return true;
        }

        public virtual void SetExtraHints(int uniqueId, ExtraHints extraHints)
        {
        }

        public virtual void Release(int uniqueId)
        {
        }

        public virtual void OnLoad(int uniqueId,
                                   FBRewardedInterstitialAdBridgeCallback callback)
        {
        }

        public virtual void OnImpression(int uniqueId,
                                         FBRewardedInterstitialAdBridgeCallback callback)
        {
        }

        public virtual void OnClick(int uniqueId,
                                    FBRewardedInterstitialAdBridgeCallback callback)
        {
        }

        public virtual void OnError(int uniqueId,
                                    FBRewardedInterstitialAdBridgeErrorCallback callback)
        {
        }

        public virtual void OnWillClose(int uniqueId,
                                        FBRewardedInterstitialAdBridgeCallback callback)
        {
        }

        public virtual void OnDidClose(int uniqueId,
                                       FBRewardedInterstitialAdBridgeCallback callback)
        {
        }

        public virtual void OnComplete(int uniqueId,
                                       FBRewardedInterstitialAdBridgeCallback callback)
        {
        }

        public virtual void OnDidSucceed(int uniqueId,
                                         FBRewardedInterstitialAdBridgeCallback callback)
        {
        }

        public virtual void OnDidFail(int uniqueId,
                                      FBRewardedInterstitialAdBridgeCallback callback)
        {
        }

        public virtual void OnActivityDestroyed(int uniqueId,
                                                FBRewardedInterstitialAdBridgeCallback callback)
        {
        }
    }

#if UNITY_ANDROID
    internal class RewardedInterstitialAdBridgeAndroid : RewardedInterstitialAdBridge
    {

        private static Dictionary<int, RewardedInterstitialAdContainer> rewardedInterstitialAds = new Dictionary<int, RewardedInterstitialAdContainer>();
        private static int lastKey;

        private AndroidJavaObject RewardedInterstitialAdForuniqueId(int uniqueId)
        {
            RewardedInterstitialAdContainer rewardedInterstitialAdContainer = null;
            bool success = RewardedInterstitialAdBridgeAndroid.rewardedInterstitialAds.TryGetValue(uniqueId, out rewardedInterstitialAdContainer);
            if (success)
            {
                return rewardedInterstitialAdContainer.bridgedRewardedInterstitialAd;
            }
            else
            {
                return null;
            }
        }

        private RewardedInterstitialAdContainer RewardedInterstitialAdContainerForuniqueId(int uniqueId)
        {
            RewardedInterstitialAdContainer rewardedInterstitialAdContainer = null;
            bool success = RewardedInterstitialAdBridgeAndroid.rewardedInterstitialAds.TryGetValue(uniqueId, out rewardedInterstitialAdContainer);
            if (success)
            {
                return rewardedInterstitialAdContainer;
            }
            else
            {
                return null;
            }
        }

        private string GetStringForuniqueId(int uniqueId,
                                            string method)
        {
            AndroidJavaObject rewardedInterstitialAd = RewardedInterstitialAdForuniqueId(uniqueId);
            if (rewardedInterstitialAd != null)
            {
                return rewardedInterstitialAd.Call<string>(method);
            }
            else
            {
                return null;
            }
        }

        private string GetImageURLForuniqueId(int uniqueId,
                                              string method)
        {
            AndroidJavaObject rewardedInterstitialAd = RewardedInterstitialAdForuniqueId(uniqueId);
            if (rewardedInterstitialAd != null)
            {
                AndroidJavaObject image = rewardedInterstitialAd.Call<AndroidJavaObject>(method);
                if (image != null)
                {
                    return image.Call<string>("getUrl");
                }
            }
            return null;
        }

        public override int Create(string placementId,
                                   RewardedInterstitialAd rewardedInterstitialAd)
        {
            AdUtility.Prepare();
            AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
            AndroidJavaObject context = currentActivity.Call<AndroidJavaObject>("getApplicationContext");
            AndroidJavaObject bridgedRewardedInterstitialAd = new AndroidJavaObject("com.facebook.ads.RewardedInterstitialAd", context, placementId);

            RewardedInterstitialAdBridgeListenerProxy proxy = new RewardedInterstitialAdBridgeListenerProxy(rewardedInterstitialAd, bridgedRewardedInterstitialAd);

            RewardedInterstitialAdContainer rewardedInterstitialAdContainer = new RewardedInterstitialAdContainer(rewardedInterstitialAd)
            {
                bridgedRewardedInterstitialAd = bridgedRewardedInterstitialAd,
                listenerProxy = proxy
            };

            int key = RewardedInterstitialAdBridgeAndroid.lastKey;
            RewardedInterstitialAdBridgeAndroid.rewardedInterstitialAds.Add(key, rewardedInterstitialAdContainer);
            RewardedInterstitialAdBridgeAndroid.lastKey++;
            return key;
        }

        public override int Load(int uniqueId)
        {
            AdUtility.Prepare();
            RewardedInterstitialAdContainer rewardedInterstitialAdContainer = RewardedInterstitialAdContainerForuniqueId(uniqueId);
            if (rewardedInterstitialAdContainer != null)
            {
                rewardedInterstitialAdContainer.Load();
            }
            return uniqueId;
        }

        public override int Load(int uniqueId, String bidPayload)
        {
            AdUtility.Prepare();
            RewardedInterstitialAdContainer rewardedInterstitialAdContainer = RewardedInterstitialAdContainerForuniqueId(uniqueId);
            if (rewardedInterstitialAdContainer != null)
            {
                rewardedInterstitialAdContainer.Load(bidPayload);
            }
            return uniqueId;
        }

        public override bool IsValid(int uniqueId)
        {
            AndroidJavaObject rewardedInterstitialAd = RewardedInterstitialAdForuniqueId(uniqueId);
            if (rewardedInterstitialAd != null)
            {
                return !rewardedInterstitialAd.Call<bool>("isAdInvalidated");
            }
            else
            {
                return false;
            }
        }

        public override bool Show(int uniqueId)
        {
            AndroidJavaObject rewardedInterstitialAd = RewardedInterstitialAdForuniqueId(uniqueId);
            if (rewardedInterstitialAd != null)
            {
                return rewardedInterstitialAd.Call<bool>("show");
            }
            else
            {
                return false;
            }
        }

        public override void Release(int uniqueId)
        {
            AndroidJavaObject rewardedInterstitialAd = RewardedInterstitialAdForuniqueId(uniqueId);
            if (rewardedInterstitialAd != null)
            {
                rewardedInterstitialAd.Call("destroy");
            }
            RewardedInterstitialAdBridgeAndroid.rewardedInterstitialAds.Remove(uniqueId);
        }

        public override void SetExtraHints(int uniqueId, ExtraHints extraHints)
        {
            AdUtility.Prepare();
            AndroidJavaObject rewardedInterstitialAd = RewardedInterstitialAdForuniqueId(uniqueId);

            if (rewardedInterstitialAd != null)
            {
                rewardedInterstitialAd.Call("setExtraHints", extraHints.GetAndroidObject());
            }
        }

        public override void OnLoad(int uniqueId, FBRewardedInterstitialAdBridgeCallback callback) { }
        public override void OnImpression(int uniqueId, FBRewardedInterstitialAdBridgeCallback callback) { }
        public override void OnClick(int uniqueId, FBRewardedInterstitialAdBridgeCallback callback) { }
        public override void OnError(int uniqueId, FBRewardedInterstitialAdBridgeErrorCallback callback) { }
        public override void OnWillClose(int uniqueId, FBRewardedInterstitialAdBridgeCallback callback) { }
        public override void OnDidClose(int uniqueId, FBRewardedInterstitialAdBridgeCallback callback) { }
        public override void OnActivityDestroyed(int uniqueId, FBRewardedInterstitialAdBridgeCallback callback) { }

    }

#endif

#if UNITY_IOS
    internal class RewardedInterstitialAdBridgeIOS : RewardedInterstitialAdBridge
    {

        //private static Dictionary<int, RewardedInterstitialAdContainer> rewardedInterstitialAds = new Dictionary<int, RewardedInterstitialAdContainer>();

        //private static RewardedInterstitialAdContainer RewardedInterstitialAdContainerForuniqueId(int uniqueId)
        //{
        //    RewardedInterstitialAdContainer rewardedInterstitialAd = null;
        //    bool success = RewardedInterstitialAdBridgeIOS.rewardedInterstitialAds.TryGetValue(uniqueId, out rewardedInterstitialAd);
        //    if (success)
        //    {
        //        return rewardedInterstitialAd;
        //    }
        //    else
        //    {
        //        return null;
        //    }
        //}

        //[DllImport("__Internal")]
        //private static extern int FBRewardedInterstitialAdBridgeCreate(string placementId);

        //[DllImport("__Internal")]
        //private static extern int FBRewardedInterstitialAdBridgeLoad(int uniqueId);

        //[DllImport("__Internal")]
        //private static extern int FBRewardedInterstitialAdBridgeLoadWithBidPayload(int uniqueId, string bidPayload);

        //[DllImport("__Internal")]
        //private static extern bool FBRewardedInterstitialAdBridgeIsValid(int uniqueId);

        //[DllImport("__Internal")]
        //private static extern bool FBRewardedInterstitialAdBridgeShow(int uniqueId);

        //[DllImport("__Internal")]
        //private static extern void FBRewardedInterstitialAdBridgeSetExtraHints(int uniqueId, string extraHints);

        //[DllImport("__Internal")]
        //private static extern void FBRewardedInterstitialAdBridgeRelease(int uniqueId);

        //[DllImport("__Internal")]
        //private static extern void FBRewardedInterstitialAdBridgeOnLoad(int uniqueId,
        //        FBRewardedInterstitialAdBridgeExternalCallback callback);

        //[DllImport("__Internal")]
        //private static extern void FBRewardedInterstitialAdBridgeOnImpression(int uniqueId,
        //        FBRewardedInterstitialAdBridgeExternalCallback callback);

        //[DllImport("__Internal")]
        //private static extern void FBRewardedInterstitialAdBridgeOnClick(int uniqueId,
        //        FBRewardedInterstitialAdBridgeExternalCallback callback);

        //[DllImport("__Internal")]
        //private static extern void FBRewardedInterstitialAdBridgeOnError(int uniqueId,
        //        FBRewardedInterstitialAdBridgeErrorExternalCallback callback);

        //[DllImport("__Internal")]
        //private static extern void FBRewardedInterstitialAdBridgeOnDidClose(int uniqueId,
        //        FBRewardedInterstitialAdBridgeExternalCallback callback);

        //[DllImport("__Internal")]
        //private static extern void FBRewardedInterstitialAdBridgeOnWillClose(int uniqueId,
        //        FBRewardedInterstitialAdBridgeExternalCallback callback);

        //[DllImport("__Internal")]
        //private static extern void FBRewardedInterstitialAdBridgeOnVideoComplete(int uniqueId,
        //        FBRewardedInterstitialAdBridgeExternalCallback callback);

        //[DllImport("__Internal")]
        //private static extern void FBRewardedInterstitialAdBridgeOnServerRewardSuccess(int uniqueId,
        //        FBRewardedInterstitialAdBridgeExternalCallback callback);

        //[DllImport("__Internal")]
        //private static extern void FBRewardedInterstitialAdBridgeOnServerRewardFailure(int uniqueId,
        //        FBRewardedInterstitialAdBridgeExternalCallback callback);

        public override int Create(string placementId,
                                   RewardedInterstitialAd rewardedInterstitialAd)
        {
            //int uniqueId = RewardedInterstitialAdBridgeIOS.FBRewardedInterstitialAdBridgeCreate(placementId);
            //RewardedInterstitialAdBridgeIOS.rewardedInterstitialAds.Add(uniqueId, new RewardedInterstitialAdContainer(rewardedInterstitialAd));
            //RewardedInterstitialAdBridgeIOS.FBRewardedInterstitialAdBridgeOnLoad(uniqueId, rewardedInterstitialAdDidLoadBridgeCallback);
            //RewardedInterstitialAdBridgeIOS.FBRewardedInterstitialAdBridgeOnImpression(uniqueId, rewardedInterstitialAdWillLogImpressionBridgeCallback);
            //RewardedInterstitialAdBridgeIOS.FBRewardedInterstitialAdBridgeOnClick(uniqueId, rewardedInterstitialAdDidClickBridgeCallback);
            //RewardedInterstitialAdBridgeIOS.FBRewardedInterstitialAdBridgeOnError(uniqueId, rewardedInterstitialAdDidFailWithErrorBridgeCallback);
            //RewardedInterstitialAdBridgeIOS.FBRewardedInterstitialAdBridgeOnDidClose(uniqueId, rewardedInterstitialAdDidCloseBridgeCallback);
            //RewardedInterstitialAdBridgeIOS.FBRewardedInterstitialAdBridgeOnWillClose(uniqueId, rewardedInterstitialAdWillCloseBridgeCallback);
            //RewardedInterstitialAdBridgeIOS.FBRewardedInterstitialAdBridgeOnVideoComplete(uniqueId, rewardedInterstitialAdCompleteBridgeCallback);
            //RewardedInterstitialAdBridgeIOS.FBRewardedInterstitialAdBridgeOnServerRewardSuccess(uniqueId, rewardedInterstitialAdDidSucceedBridgeCallback);
            //RewardedInterstitialAdBridgeIOS.FBRewardedInterstitialAdBridgeOnServerRewardFailure(uniqueId, rewardedInterstitialAdDidFailBridgeCallback);


            return -1;//return uniqueId;
        }

        public override int Load(int uniqueId)
        {
            return -1;//return RewardedInterstitialAdBridgeIOS.FBRewardedInterstitialAdBridgeLoad(uniqueId);
        }

        public override int Load(int uniqueId, string bidPayload)
        {
            return -1;//return RewardedInterstitialAdBridgeIOS.FBRewardedInterstitialAdBridgeLoadWithBidPayload(uniqueId, bidPayload);
        }

        public override bool IsValid(int uniqueId)
        {
            return false;//return RewardedInterstitialAdBridgeIOS.FBRewardedInterstitialAdBridgeIsValid(uniqueId);
        }

        public override bool Show(int uniqueId)
        {
            return false;//return RewardedInterstitialAdBridgeIOS.FBRewardedInterstitialAdBridgeShow(uniqueId);
        }

        public override void SetExtraHints(int uniqueId, ExtraHints extraHints)
        {
            //RewardedInterstitialAdBridgeIOS.FBRewardedInterstitialAdBridgeSetExtraHints(uniqueId, JsonUtility.ToJson(extraHints));
        }

        public override void Release(int uniqueId)
        {
            //RewardedInterstitialAdBridgeIOS.rewardedInterstitialAds.Remove(uniqueId);
            //RewardedInterstitialAdBridgeIOS.FBRewardedInterstitialAdBridgeRelease(uniqueId);
        }

        // Sets up internal managed callbacks

        public override void OnLoad(int uniqueId,
                                    FBRewardedInterstitialAdBridgeCallback callback)
        {
            //RewardedInterstitialAdContainer container = RewardedInterstitialAdBridgeIOS.RewardedInterstitialAdContainerForuniqueId(uniqueId);
            //if (container)
            //{
            //    container.onLoad = container.rewardedInterstitialAd.LoadAdFromData;
            //}
        }

        public override void OnImpression(int uniqueId,
                                          FBRewardedInterstitialAdBridgeCallback callback)
        {
            //RewardedInterstitialAdContainer container = RewardedInterstitialAdBridgeIOS.RewardedInterstitialAdContainerForuniqueId(uniqueId);
            //if (container)
            //{
            //    container.onImpression = callback;
            //}
        }

        public override void OnClick(int uniqueId,
                                     FBRewardedInterstitialAdBridgeCallback callback)
        {
            //RewardedInterstitialAdContainer container = RewardedInterstitialAdBridgeIOS.RewardedInterstitialAdContainerForuniqueId(uniqueId);
            //if (container)
            //{
            //    container.onClick = callback;
            //}
        }

        public override void OnError(int uniqueId,
                                     FBRewardedInterstitialAdBridgeErrorCallback callback)
        {
            //RewardedInterstitialAdContainer container = RewardedInterstitialAdBridgeIOS.RewardedInterstitialAdContainerForuniqueId(uniqueId);
            //if (container)
            //{
            //    container.onError = callback;
            //}
        }

        public override void OnDidClose(int uniqueId,
                                        FBRewardedInterstitialAdBridgeCallback callback)
        {
            //RewardedInterstitialAdContainer container = RewardedInterstitialAdBridgeIOS.RewardedInterstitialAdContainerForuniqueId(uniqueId);
            //if (container)
            //{
            //    container.onDidClose = callback;
            //}
        }

        public override void OnWillClose(int uniqueId,
                                         FBRewardedInterstitialAdBridgeCallback callback)
        {
            //RewardedInterstitialAdContainer container = RewardedInterstitialAdBridgeIOS.RewardedInterstitialAdContainerForuniqueId(uniqueId);
            //if (container)
            //{
            //    container.onWillClose = callback;
            //}
        }

        public override void OnComplete(int uniqueId,
                                        FBRewardedInterstitialAdBridgeCallback callback)
        {
            //RewardedInterstitialAdContainer container = RewardedInterstitialAdBridgeIOS.RewardedInterstitialAdContainerForuniqueId(uniqueId);
            //if (container)
            //{
            //    container.onComplete = callback;
            //}
        }

        public override void OnDidSucceed(int uniqueId,
                                          FBRewardedInterstitialAdBridgeCallback callback)
        {
            //RewardedInterstitialAdContainer container = RewardedInterstitialAdBridgeIOS.RewardedInterstitialAdContainerForuniqueId(uniqueId);
            //if (container)
            //{
            //    container.onDidSucceed = callback;
            //}
        }

        public override void OnDidFail(int uniqueId,
                                       FBRewardedInterstitialAdBridgeCallback callback)
        {
            //RewardedInterstitialAdContainer container = RewardedInterstitialAdBridgeIOS.RewardedInterstitialAdContainerForuniqueId(uniqueId);
            //if (container)
            //{
            //    container.onDidFail = callback;
            ///}
        }

        // External unmanaged callbacks (must be static)

        [MonoPInvokeCallback(typeof(FBRewardedInterstitialAdBridgeExternalCallback))]
        private static void rewardedInterstitialAdDidLoadBridgeCallback(int uniqueId)
        {
            //RewardedInterstitialAdContainer container = RewardedInterstitialAdBridgeIOS.RewardedInterstitialAdContainerForuniqueId(uniqueId);
            //if (container && container.onLoad != null)
            //{
            //    container.onLoad();
            //}
        }

        [MonoPInvokeCallback(typeof(FBRewardedInterstitialAdBridgeExternalCallback))]
        private static void rewardedInterstitialAdWillLogImpressionBridgeCallback(int uniqueId)
        {
            //RewardedInterstitialAdContainer container = RewardedInterstitialAdBridgeIOS.RewardedInterstitialAdContainerForuniqueId(uniqueId);
            //if (container && container.onImpression != null)
            //{
            //    container.onImpression();
            //}
        }

        [MonoPInvokeCallback(typeof(FBRewardedInterstitialAdBridgeErrorExternalCallback))]
        private static void rewardedInterstitialAdDidFailWithErrorBridgeCallback(int uniqueId, string error)
        {
            //RewardedInterstitialAdContainer container = RewardedInterstitialAdBridgeIOS.RewardedInterstitialAdContainerForuniqueId(uniqueId);
            //if (container && container.onError != null)
            //{
            //    container.onError(error);
            //}
        }

        [MonoPInvokeCallback(typeof(FBRewardedInterstitialAdBridgeExternalCallback))]
        private static void rewardedInterstitialAdDidClickBridgeCallback(int uniqueId)
        {
            //RewardedInterstitialAdContainer container = RewardedInterstitialAdBridgeIOS.RewardedInterstitialAdContainerForuniqueId(uniqueId);
            //if (container && container.onClick != null)
            //{
            //    container.onClick();
            //}
        }

        [MonoPInvokeCallback(typeof(FBRewardedInterstitialAdBridgeExternalCallback))]
        private static void rewardedInterstitialAdDidCloseBridgeCallback(int uniqueId)
        {
            //RewardedInterstitialAdContainer container = RewardedInterstitialAdBridgeIOS.RewardedInterstitialAdContainerForuniqueId(uniqueId);
            //if (container && container.onDidClose != null)
            //{
            //    container.onDidClose();
            //}
        }

        [MonoPInvokeCallback(typeof(FBRewardedInterstitialAdBridgeExternalCallback))]
        private static void rewardedInterstitialAdWillCloseBridgeCallback(int uniqueId)
        {
            //RewardedInterstitialAdContainer container = RewardedInterstitialAdBridgeIOS.RewardedInterstitialAdContainerForuniqueId(uniqueId);
            //if (container && container.onWillClose != null)
            //{
            //    container.onWillClose();
            //}
        }

        [MonoPInvokeCallback(typeof(FBRewardedInterstitialAdBridgeExternalCallback))]
        private static void rewardedInterstitialAdCompleteBridgeCallback(int uniqueId)
        {
            //RewardedInterstitialAdContainer container = RewardedInterstitialAdBridgeIOS.RewardedInterstitialAdContainerForuniqueId(uniqueId);
            //if (container && container.onComplete != null)
            //{
            //    container.onComplete();
            //}
        }

        [MonoPInvokeCallback(typeof(FBRewardedInterstitialAdBridgeExternalCallback))]
        private static void rewardedInterstitialAdDidSucceedBridgeCallback(int uniqueId)
        {
            //RewardedInterstitialAdContainer container = RewardedInterstitialAdBridgeIOS.RewardedInterstitialAdContainerForuniqueId(uniqueId);
            //if (container && container.onDidSucceed != null)
            //{
            //    container.onDidSucceed();
            //}
        }

        [MonoPInvokeCallback(typeof(FBRewardedInterstitialAdBridgeExternalCallback))]
        private static void rewardedInterstitialAdDidFailBridgeCallback(int uniqueId)
        {
            //RewardedInterstitialAdContainer container = RewardedInterstitialAdBridgeIOS.RewardedInterstitialAdContainerForuniqueId(uniqueId);
            //if (container && container.onDidFail != null)
            //{
            //    container.onDidFail();
            //}
        }
    }
#endif

    internal class RewardedInterstitialAdContainer
    {
        internal RewardedInterstitialAd rewardedInterstitialAd { get; set; }

        // iOS
        //internal FBRewardedInterstitialAdBridgeCallback onLoad { get; set; }
        //internal FBRewardedInterstitialAdBridgeCallback onImpression { get; set; }
        //internal FBRewardedInterstitialAdBridgeCallback onClick { get; set; }
        //internal FBRewardedInterstitialAdBridgeErrorCallback onError { get; set; }
        //internal FBRewardedInterstitialAdBridgeCallback onDidClose { get; set; }
        //internal FBRewardedInterstitialAdBridgeCallback onWillClose { get; set; }
        //internal FBRewardedInterstitialAdBridgeCallback onComplete { get; set; }

        //internal FBRewardedInterstitialAdBridgeCallback onDidSucceed { get; set; }

        //internal FBRewardedInterstitialAdBridgeCallback onDidFail { get; set; }
        //internal FBRewardedInterstitialAdBridgeCallback onActivityDestroyed { get; set; }

        // Android
#if UNITY_ANDROID
        internal AndroidJavaProxy listenerProxy;
        internal AndroidJavaObject bridgedRewardedInterstitialAd;
#endif

        internal RewardedInterstitialAdContainer(RewardedInterstitialAd rewardedInterstitialAd)
        {
            this.rewardedInterstitialAd = rewardedInterstitialAd;
        }

        public override string ToString()
        {
            return string.Empty;//return string.Format("[InterstitialAdContainer: rewardedInterstitialAd={0}, onLoad={1}]", rewardedInterstitialAd, onLoad);
        }

        public static implicit operator bool(RewardedInterstitialAdContainer obj)
        {
            return !(object.ReferenceEquals(obj, null));
        }

#if UNITY_ANDROID
        internal AndroidJavaObject LoadAdConfig(String bidPayload)
        {
            AndroidJavaObject configBuilder = bridgedRewardedInterstitialAd.Call<AndroidJavaObject>("buildLoadAdConfig");
            configBuilder.Call<AndroidJavaObject>("withAdListener", listenerProxy);
            if (bidPayload != null)
            {
                configBuilder.Call<AndroidJavaObject>("withBid", bidPayload);
            }
            return configBuilder.Call<AndroidJavaObject>("build");
        }

        public void Load()
        {
            Load(null);
        }
        public void Load(String bidPayload)
        {
            AndroidJavaObject loadConfig = LoadAdConfig(bidPayload);
            bridgedRewardedInterstitialAd.Call("loadAd", loadConfig);
        }
#endif
    }

#if UNITY_ANDROID
    internal class RewardedInterstitialAdBridgeListenerProxy : AndroidJavaProxy
    {
        private RewardedInterstitialAd rewardedInterstitialAd;
#pragma warning disable 0414
        private readonly AndroidJavaObject bridgedRewardedInterstitialAd;
#pragma warning restore 0414

        public RewardedInterstitialAdBridgeListenerProxy(RewardedInterstitialAd rewardedInterstitialAd,
                AndroidJavaObject bridgedRewardedInterstitialAd)
            : base("com.facebook.ads.S2SRewardedInterstitialAdListener")
        {
            this.rewardedInterstitialAd = rewardedInterstitialAd;
            this.bridgedRewardedInterstitialAd = bridgedRewardedInterstitialAd;
        }

        void onError(AndroidJavaObject ad,
                     AndroidJavaObject error)
        {
            string errorMessage = error.Call<string>("getErrorMessage");
            if (rewardedInterstitialAd.RewardedInterstitialAdDidFailWithError != null)
            {
                rewardedInterstitialAd.ExecuteOnMainThread(() =>
                {
                    rewardedInterstitialAd.RewardedInterstitialAdDidFailWithError(errorMessage);
                });
            }
        }

        void onAdLoaded(AndroidJavaObject ad)
        {
            rewardedInterstitialAd.LoadAdFromData();
        }

        // Not executing on the main thread - otherwise InterstitialAdDidClick
        // will only be called after the Interstitial activity be destroyed
        void onAdClicked(AndroidJavaObject ad)
        {
            if (rewardedInterstitialAd.RewardedInterstitialAdDidClick != null)
            {
                rewardedInterstitialAd.ExecuteOnMainThread(() =>
                {
                    rewardedInterstitialAd.RewardedInterstitialAdDidClick();
                });
            }
        }

        //void onRewardedInterstitialDisplayed(AndroidJavaObject ad)
        //{
            // Not reporting anything so it won't double with InterstitialAdWillLogImpression
        //}

        //void onRewardedInterstitialDismissed(AndroidJavaObject ad)
        //{
        //    if (interstitialAd.RewardedInterstitialAdDidClose != null)
        //    {
        //        interstitialAd.ExecuteOnMainThread(() =>
        //        {
        //            interstitialAd.RewardedInterstitialAdDidClose();
        //        });
        //    }
        //}

        // Not executing on the main thread - otherwise InterstitialAdWillLogImpression
        // will only be called after the Interstitial activity be destroyed
        void onLoggingImpression(AndroidJavaObject ad)
        {
            if (rewardedInterstitialAd.RewardedInterstitialAdWillLogImpression != null)
            {
                rewardedInterstitialAd.ExecuteOnMainThread(() =>
                {
                    rewardedInterstitialAd.RewardedInterstitialAdWillLogImpression();
                });
            }
        }

        //void onRewardedInterstitialActivityDestroyed()
        //{
        //    if (interstitialAd.RewardedInterstitialAdActivityDestroyed != null)
        //    {
        //        interstitialAd.ExecuteOnMainThread(() =>
        //        {
        //            interstitialAd.RewardedInterstitialAdActivityDestroyed();
        //        });
        //    }
        //}

		void onRewardedInterstitialCompleted()
		{
            if (rewardedInterstitialAd.RewardedInterstitialAdComplete != null)
            {
                rewardedInterstitialAd.ExecuteOnMainThread(() =>
                {
                    rewardedInterstitialAd.RewardedInterstitialAdComplete();
                });
            }
		}
		
		void onRewardedInterstitialClosed()
		{
            if (rewardedInterstitialAd.RewardedInterstitialAdDidClose != null)
            {
                rewardedInterstitialAd.ExecuteOnMainThread(() =>
                {
                    rewardedInterstitialAd.RewardedInterstitialAdDidClose();
                });
            }
		}
		
		void onRewardServerFailed()
		{
            if (rewardedInterstitialAd.RewardedInterstitialAdDidFail != null)
            {
                rewardedInterstitialAd.ExecuteOnMainThread(() =>
                {
                    rewardedInterstitialAd.RewardedInterstitialAdDidFail();
                });
            }
		}
		
		void onRewardServerSuccess()
		{
            if (rewardedInterstitialAd.RewardedInterstitialAdDidSucceed != null)
            {
                rewardedInterstitialAd.ExecuteOnMainThread(() =>
                {
                    rewardedInterstitialAd.RewardedInterstitialAdDidSucceed();
                });
            }
		}
    }
#endif
}
