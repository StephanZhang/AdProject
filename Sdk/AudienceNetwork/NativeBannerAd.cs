using UnityEngine;
using System;
using System.Collections.Generic;
using AudienceNetwork.Utility;
using System.Runtime.InteropServices;
using AOT;

namespace AudienceNetwork
{
    public delegate void FBNativeBannerAdBridgeCallback();
    public delegate void FBNativeBannerAdBridgeErrorCallback(string error);
    internal delegate void FBNativeBannerAdBridgeExternalCallback(int uniqueId);
    internal delegate void FBNativeBannerAdBridgeErrorExternalCallback(int uniqueId, string error);

    public sealed class NativeBannerAd : IDisposable
    {

        private readonly int uniqueId;
        private bool isLoaded;
        private readonly AdSize size;
        private AdHandler handler;

        public string PlacementId { get; private set; }

        public FBNativeBannerAdBridgeCallback NativeBannerAdDidLoad
        {
            internal get
            {
                return nativeBannerAdDidLoad;
            }
            set
            {
                nativeBannerAdDidLoad = value;
                NativeBannerAdBridge.Instance.OnLoad(uniqueId, nativeBannerAdDidLoad);
            }
        }

        public FBNativeBannerAdBridgeCallback NativeBannerAdWillLogImpression
        {
            internal get
            {
                return nativeBannerAdWillLogImpression;
            }
            set
            {
                nativeBannerAdWillLogImpression = value;
                NativeBannerAdBridge.Instance.OnImpression(uniqueId, nativeBannerAdWillLogImpression);
            }
        }

        public FBNativeBannerAdBridgeErrorCallback NativeBannerAdDidFailWithError
        {
            internal get
            {
                return nativeBannerAdDidFailWithError;
            }
            set
            {
                nativeBannerAdDidFailWithError = value;
                NativeBannerAdBridge.Instance.OnError(uniqueId, nativeBannerAdDidFailWithError);
            }
        }

        public FBNativeBannerAdBridgeCallback NativeBannerAdDidClick
        {
            internal get
            {
                return nativeBannerAdDidClick;
            }
            set
            {
                nativeBannerAdDidClick = value;
                NativeBannerAdBridge.Instance.OnClick(uniqueId, nativeBannerAdDidClick);
            }
        }

        public FBNativeBannerAdBridgeCallback NativeBannerAdDidFinishClick
        {
            internal get
            {
                return nativeBannerAdDidFinishClick;
            }
            set
            {
                nativeBannerAdDidFinishClick = value;
                NativeBannerAdBridge.Instance.OnFinishedClick(uniqueId, nativeBannerAdDidFinishClick);
            }
        }

        public FBNativeBannerAdBridgeCallback nativeBannerAdDidLoad;
        public FBNativeBannerAdBridgeCallback nativeBannerAdWillLogImpression;
        public FBNativeBannerAdBridgeErrorCallback nativeBannerAdDidFailWithError;
        public FBNativeBannerAdBridgeCallback nativeBannerAdDidClick;
        public FBNativeBannerAdBridgeCallback nativeBannerAdDidFinishClick;

        public NativeBannerAd(string placementId,
                      AdSize size)
        {
            //AudienceNetworkAds.Initialize();

            PlacementId = placementId;
            this.size = size;

            if (Application.platform != RuntimePlatform.OSXEditor)
            {
                uniqueId = NativeBannerAdBridge.Instance.Create(placementId, this, size);

                NativeBannerAdBridge.Instance.OnLoad(uniqueId, NativeBannerAdDidLoad);
                NativeBannerAdBridge.Instance.OnImpression(uniqueId, NativeBannerAdWillLogImpression);
                NativeBannerAdBridge.Instance.OnClick(uniqueId, NativeBannerAdDidClick);
                NativeBannerAdBridge.Instance.OnError(uniqueId, NativeBannerAdDidFailWithError);
                NativeBannerAdBridge.Instance.OnFinishedClick(uniqueId, NativeBannerAdDidFinishClick);
            }
        }

        ~NativeBannerAd()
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
            Debug.Log("Banner Ad Disposed.");
            NativeBannerAdBridge.Instance.Release(uniqueId);
        }

        public override string ToString()
        {
            return string.Format(
                       "[NativeBannerAd: " +
                       "PlacementId={0}, " +
                       "NativeBannerAdDidLoad={1}, " +
                       "NativeBannerAdWillLogImpression={2}, " +
                       "NativeBannerAdDidFailWithError={3}, " +
                       "NativeBannerAdDidClick={4}, " +
                       "nativeBannerAdDidFinishClick={5}]",
                       PlacementId,
                       NativeBannerAdDidLoad,
                       NativeBannerAdWillLogImpression,
                       NativeBannerAdDidFailWithError,
                       NativeBannerAdDidClick,
                       nativeBannerAdDidFinishClick);
        }

        public void Register(GameObject gameObject)
        {
            handler = gameObject.AddComponent<AdHandler>();
        }

        public void LoadAd()
        {
            if (Application.platform != RuntimePlatform.OSXEditor)
            {
                NativeBannerAdBridge.Instance.Load(uniqueId);
            }
            else
            {
                NativeBannerAdDidLoad();
            }
        }

        public void LoadAd(String bidPayload)
        {
            if (Application.platform != RuntimePlatform.OSXEditor)
            {
                NativeBannerAdBridge.Instance.Load(uniqueId, bidPayload);
            }
            else
            {
                NativeBannerAdDidLoad();
            }
        }

        public bool IsValid()
        {
            if (Application.platform != RuntimePlatform.OSXEditor)
            {
                return (isLoaded && NativeBannerAdBridge.Instance.IsValid(uniqueId));
            }
            else
            {
                return true;
            }
        }

        internal void LoadAdFromData()
        {
            isLoaded = true;

            if (NativeBannerAdDidLoad != null)
            {
                handler.ExecuteOnMainThread(() =>
                {
                    NativeBannerAdDidLoad();
                });
            }
        }

        private static double HeightFromType(NativeBannerAd instance, AdSize size)
        {
            switch (size)
            {
                case AdSize.BANNER_HEIGHT_50:
                    {
                        return 50;
                    }
                case AdSize.BANNER_HEIGHT_90:
                    {
                        return 90;
                    }
                case AdSize.RECTANGLE_HEIGHT_250:
                    {
                        return 250;
                    }
            }
            return 0;
        }

        public bool Show(AdPosition position)
        {
            double y = 0; // default y-asix to 0
            switch (position)
            {
                case AdPosition.TOP:
                    {
                        break;
                    }
                case AdPosition.BOTTOM:
                    {
                        y = AdUtility.Height() - NativeBannerAd.HeightFromType(this, size);
                        break;
                    }
                case AdPosition.CUSTOM:
                    {
                        Debug.LogWarning("Use Show(double y) instead");
                        break;
                    }
            }
            return Show(y);
        }

        public bool Show(double y)
        {
            return Show(0, y);
        }

        public bool Show(double x,
                         double y)
        {
            return Show(x, y, AdUtility.Width(), NativeBannerAd.HeightFromType(this, size));
        }

        private bool Show(double x,
                          double y,
                          double width,
                          double height)
        {
            return NativeBannerAdBridge.Instance.Show(uniqueId, x, y, width, height);
        }

        public void SetExtraHints(ExtraHints extraHints)
        {
            NativeBannerAdBridge.Instance.SetExtraHints(uniqueId, extraHints);
        }

        internal void ExecuteOnMainThread(Action action)
        {
            if (handler)
            {
                handler.ExecuteOnMainThread(action);
            }
        }

        public static implicit operator bool(NativeBannerAd obj)
        {
            return !(object.ReferenceEquals(obj, null));
        }
    }

    internal interface INativeBannerAdBridge
    {
        int Create(string placementId,
                   NativeBannerAd nativeBannerAd,
                   AdSize size);

        int Load(int uniqueId);

        int Load(int uniqueId, String bidPayload);

        bool IsValid(int uniqueId);

        bool Show(int uniqueId,
                  double x,
                  double y,
                  double width,
                  double height);

        void SetExtraHints(int uniqueId, ExtraHints extraHints);

        void Release(int uniqueId);

        void OnLoad(int uniqueId,
                    FBNativeBannerAdBridgeCallback callback);

        void OnImpression(int uniqueId,
                          FBNativeBannerAdBridgeCallback callback);

        void OnClick(int uniqueId,
                     FBNativeBannerAdBridgeCallback callback);

        void OnError(int uniqueId,
                     FBNativeBannerAdBridgeErrorCallback callback);

        void OnFinishedClick(int uniqueId,
                             FBNativeBannerAdBridgeCallback callback);
    }

    internal class NativeBannerAdBridge : INativeBannerAdBridge
    {

        /* Interface to Interstitial implementation */

        public static readonly INativeBannerAdBridge Instance;

        internal NativeBannerAdBridge()
        {
        }

        static NativeBannerAdBridge()
        {
            Instance = NativeBannerAdBridge.CreateInstance();
        }

        private static INativeBannerAdBridge CreateInstance()
        {
            if (Application.platform != RuntimePlatform.OSXEditor)
            {
#if UNITY_IOS
                return new NativeBannerAdBridgeIOS();
#elif UNITY_ANDROID
                return new NativeBannerAdBridgeAndroid();
#endif
            }
            return new NativeBannerAdBridge();

        }

        public virtual int Create(string placementId,
                                  NativeBannerAd NativeBannerAd,
                                  AdSize size)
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

        public virtual bool Show(int uniqueId,
                                 double x,
                                 double y,
                                 double width,
                                 double height)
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
                                   FBNativeBannerAdBridgeCallback callback)
        {
        }

        public virtual void OnImpression(int uniqueId,
                                         FBNativeBannerAdBridgeCallback callback)
        {
        }

        public virtual void OnClick(int uniqueId,
                                    FBNativeBannerAdBridgeCallback callback)
        {
        }

        public virtual void OnError(int uniqueId,
                                    FBNativeBannerAdBridgeErrorCallback callback)
        {
        }

        public virtual void OnFinishedClick(int uniqueId,
                                            FBNativeBannerAdBridgeCallback callback)
        {
        }

    }

#if UNITY_ANDROID
    internal class NativeBannerAdBridgeAndroid : NativeBannerAdBridge
    {

        private static Dictionary<int, NativeBannerAdContainer> nativeBannerAds = new Dictionary<int, NativeBannerAdContainer>();
        private static int lastKey;
		private AdSize size;

        private AndroidJavaObject NativeBannerAdForuniqueId(int uniqueId)
        {
            NativeBannerAdContainer nativeBannerAdContainer = null;
            bool success = NativeBannerAdBridgeAndroid.nativeBannerAds.TryGetValue(uniqueId, out nativeBannerAdContainer);
            if (success) {
                return nativeBannerAdContainer.bridgedNativeBannerAd;
            } else {
                return null;
            }
        }

        private NativeBannerAdContainer NativeBannerAdContainerForuniqueId(int uniqueId)
        {
            NativeBannerAdContainer nativeBannerAdContainer = null;
            bool success = NativeBannerAdBridgeAndroid.nativeBannerAds.TryGetValue(uniqueId, out nativeBannerAdContainer);
            if (success)
            {
                return nativeBannerAdContainer;
            }
            else
            {
                return null;
            }
        }

        private string GetStringForuniqueId(int uniqueId,
                                            string method)
        {
            AndroidJavaObject nativeBannerAd = NativeBannerAdForuniqueId(uniqueId);
            if (nativeBannerAd != null) {
                return nativeBannerAd.Call<string> (method);
            } else {
                return null;
            }
        }

        private string GetImageURLForuniqueId(int uniqueId,
                                              string method)
        {
            AndroidJavaObject nativeBannerAd = NativeBannerAdForuniqueId(uniqueId);
            if (nativeBannerAd != null) {
                AndroidJavaObject image = nativeBannerAd.Call<AndroidJavaObject> (method);
                if (image != null) {
                    return image.Call<string> ("getUrl");
                }
            }
            return null;
        }

        private AndroidJavaObject JavaAdSizeFromAdSize(AdSize size)
        {
            AndroidJavaObject retValue = null;
            AndroidJavaClass sizeEnum = new AndroidJavaClass("com.facebook.ads.NativeBannerAdView$Type");
            switch (size) {
            case AdSize.BANNER_HEIGHT_50:
                retValue = sizeEnum.GetStatic<AndroidJavaObject>("HEIGHT_50");
                break;
            case AdSize.BANNER_HEIGHT_100:
                retValue = sizeEnum.GetStatic<AndroidJavaObject>("HEIGHT_100");
                break;
            case AdSize.BANNER_HEIGHT_120:
                retValue = sizeEnum.GetStatic<AndroidJavaObject>("HEIGHT_120");
                break;
            }
            return retValue;
        }

        public override int Create(string placementId,
                                   NativeBannerAd nativeBannerAd,
                                   AdSize size)
        {
			this.size = size;

            AdUtility.Prepare();
            AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
            AndroidJavaObject context = currentActivity.Call<AndroidJavaObject>("getApplicationContext");

            AndroidJavaObject bridgedNativeBannerAd = new AndroidJavaObject("com.facebook.ads.NativeBannerAd",
                    context,
                    placementId);

            NativeBannerAdBridgeListenerProxy proxy = new NativeBannerAdBridgeListenerProxy(nativeBannerAd, bridgedNativeBannerAd);

            NativeBannerAdContainer nativeBannerAdContainer = new NativeBannerAdContainer(nativeBannerAd)
            {
                bridgedNativeBannerAd = bridgedNativeBannerAd,
                listenerProxy = proxy
            };

            int key = NativeBannerAdBridgeAndroid.lastKey;
            NativeBannerAdBridgeAndroid.nativeBannerAds.Add(key, nativeBannerAdContainer);
            NativeBannerAdBridgeAndroid.lastKey++;
            return key;
        }

        public override int Load(int uniqueId)
        {
            AdUtility.Prepare();
            NativeBannerAdContainer nativeBannerAdContainer = NativeBannerAdContainerForuniqueId(uniqueId);
            if (nativeBannerAdContainer != null) {
                nativeBannerAdContainer.Load();
            }
            return uniqueId;
        }

        public override int Load(int uniqueId, String bidPayload)
        {
            AdUtility.Prepare();
            NativeBannerAdContainer nativeBannerAdContainer = NativeBannerAdContainerForuniqueId(uniqueId);
            if (nativeBannerAdContainer != null)
            {
                nativeBannerAdContainer.Load(bidPayload);
            }
            return uniqueId;
        }

        public override bool IsValid(int uniqueId)
        {
            AndroidJavaObject nativeBannerAd = NativeBannerAdForuniqueId(uniqueId);
            if (nativeBannerAd != null)
            {
                return !nativeBannerAd.Call<bool>("isAdInvalidated");
            }
            else
            {
                return false;
            }
        }

        public override bool Show(int uniqueId,
                                  double x,
                                  double y,
                                  double width,
                                  double height)
        {
            AndroidJavaObject nativeBannerAd = NativeBannerAdForuniqueId(uniqueId);
            if (nativeBannerAd == null) {
                return false;
            }
            AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
            activity.Call("runOnUiThread", new AndroidJavaRunnable(() => {
                AndroidJavaObject context = activity.Call<AndroidJavaObject>("getApplicationContext");
                AndroidJavaObject resources = context.Call<AndroidJavaObject> ("getResources");
                AndroidJavaObject displayMetrics =
                    resources.Call<AndroidJavaObject> ("getDisplayMetrics");
                float density = displayMetrics.Get<float> ("density");

                AndroidJavaObject layoutParams = new AndroidJavaObject("android.widget.LinearLayout$LayoutParams",
                        (int)(width * density),
                        (int)(height * density));
                AndroidJavaObject linearLayout = new AndroidJavaObject("android.widget.LinearLayout", activity);
                AndroidJavaClass R = new AndroidJavaClass("android.R$id");
                AndroidJavaObject view = activity.Call<AndroidJavaObject> ("findViewById", R.GetStatic<int> ("content"));

				AndroidJavaObject parent2 = null;
                AndroidJavaObject parent  = nativeBannerAd.Call<AndroidJavaObject>("getParent");
                if (parent != null) {
					parent2 = parent.Call<AndroidJavaObject>("getParent");
					
                    IntPtr ptr = AndroidJNI.GetMethodID(parent.GetRawClass(), "removeView", "(Landroid/view/View;)V");
                    if (ptr != IntPtr.Zero) {
                        parent.Call("removeView", nativeBannerAd);
                    } else {
                        AndroidJNI.ExceptionClear();
                    }
                }

				if (parent2 != null)
				{
					IntPtr ptr = AndroidJNI.GetMethodID(parent2.GetRawClass(), "removeView", "(Landroid/view/View;)V");
                    if (ptr != IntPtr.Zero) {
                        parent2.Call("removeView", parent);
                    } else {
                        AndroidJNI.ExceptionClear();
                    }
				}
				
				AndroidJavaClass nativeBannerAdViewClass = new AndroidJavaClass("com.facebook.ads.NativeBannerAdView");
				AndroidJavaObject nativeBannerAdView = nativeBannerAdViewClass.CallStatic<AndroidJavaObject>("render", context, nativeBannerAd, JavaAdSizeFromAdSize(this.size));

                layoutParams.Call("setMargins", (int)(x * density), (int)(y * density), 0, 0);
                linearLayout.Call("addView", nativeBannerAdView, layoutParams);
				//linearLayout.Call("setBackgroundColor", 0);
                view.Call("addView", linearLayout);
            }));
            return true;
        }

        public override void SetExtraHints(int uniqueId, ExtraHints extraHints)
        {
            AndroidJavaObject nativeBannerAd = NativeBannerAdForuniqueId(uniqueId);

            if (nativeBannerAd != null)
            {
                nativeBannerAd.Call("setExtraHints", extraHints.GetAndroidObject());
            }
        }

        public override void Release(int uniqueId)
        {
            AndroidJavaObject activity =
                new AndroidJavaClass("com.unity3d.player.UnityPlayer")
            .GetStatic<AndroidJavaObject>("currentActivity");
            AndroidJavaObject nativeBannerAd = NativeBannerAdForuniqueId(uniqueId);
            NativeBannerAdBridgeAndroid.nativeBannerAds.Remove(uniqueId);
            if (nativeBannerAd != null) {
                activity.Call("runOnUiThread", new AndroidJavaRunnable(() => {
                    nativeBannerAd.Call("destroy");
                    AndroidJavaObject parent = nativeBannerAd.Call<AndroidJavaObject> ("getParent");
                    parent.Call("removeView", nativeBannerAd);
                }));
            }
        }

        public override void OnLoad(int uniqueId,
                                    FBNativeBannerAdBridgeCallback callback) {}
        public override void OnImpression(int uniqueId,
                                          FBNativeBannerAdBridgeCallback callback) {}
        public override void OnClick(int uniqueId,
                                     FBNativeBannerAdBridgeCallback callback) {}
        public override void OnError(int uniqueId,
                                     FBNativeBannerAdBridgeErrorCallback callback) {}
        public override void OnFinishedClick(int uniqueId,
                                             FBNativeBannerAdBridgeCallback callback) {}

    }

#endif

#if UNITY_IOS
    internal class NativeBannerAdBridgeIOS : NativeBannerAdBridge
    {

        //private static Dictionary<int, NativeBannerAdContainer> nativeBannerAds = new Dictionary<int, NativeBannerAdContainer>();

        //private static NativeBannerAdContainer nativeBannerAdContainerForuniqueId(int uniqueId)
        //{
        //    NativeBannerAdContainer nativeBannerAd = null;
        //    bool success = NativeBannerAdBridgeIOS.nativeBannerAds.TryGetValue(uniqueId, out nativeBannerAd);
        //    if (success)
        //    {
        //        return nativeBannerAd;
        //    }
        //    else
        //    {
        //        return null;
        //    }
        //}

        //[DllImport("__Internal")]
        //private static extern int FBNativeBannerAdBridgeCreate(string placementId,
        //        int size);

        //[DllImport("__Internal")]
        //private static extern int FBNativeBannerAdBridgeLoad(int uniqueId);

        //[DllImport("__Internal")]
        //private static extern int FBNativeBannerAdBridgeLoadWithBidPayload(int uniqueId, string bidPayload);

        //[DllImport("__Internal")]
        //private static extern bool FBNativeBannerAdBridgeIsValid(int uniqueId);

        //[DllImport("__Internal")]
        //private static extern bool FBNativeBannerAdBridgeShow(int uniqueId,
        //        double x,
        //        double y,
        //        double width,
        //        double height);

        //[DllImport("__Internal")]
        //private static extern void FBNativeBannerAdBridgeSetExtraHints(int uniqueId, string extraHints);

        //[DllImport("__Internal")]
        //private static extern void FBNativeBannerAdBridgeRelease(int uniqueId);

        //[DllImport("__Internal")]
        //private static extern void FBNativeBannerAdBridgeOnLoad(int uniqueId,
        //        FBNativeBannerAdBridgeExternalCallback callback);

        //[DllImport("__Internal")]
        //private static extern void FBNativeBannerAdBridgeOnImpression(int uniqueId,
        //        FBNativeBannerAdBridgeExternalCallback callback);

        //[DllImport("__Internal")]
        //private static extern void FBNativeBannerAdBridgeOnClick(int uniqueId,
        //        FBNativeBannerAdBridgeExternalCallback callback);

        //[DllImport("__Internal")]
        //private static extern void FBNativeBannerAdBridgeOnError(int uniqueId,
        //        FBNativeBannerAdBridgeErrorExternalCallback callback);

        //[DllImport("__Internal")]
        //private static extern void FBNativeBannerAdBridgeOnFinishedClick(int uniqueId,
        //        FBNativeBannerAdBridgeExternalCallback callback);

        //[DllImport("__Internal")]
        //private static extern int FBNativeBannerAdBridgeSizeHeight50Banner();
        //[DllImport("__Internal")]
        //private static extern int FBNativeBannerAdBridgeSizeHeight90Banner();
        //[DllImport("__Internal")]
        //private static extern int FBNativeBannerAdBridgeSizeInterstital();
        //[DllImport("__Internal")]
        //private static extern int FBNativeBannerAdBridgeSizeHeight250Rectangle();

        //int intFromAdSize(AdSize size)
        //{
        //    int retValue = -1;
        //    switch (size)
        //    {
        //        case AdSize.BANNER_HEIGHT_50:
        //            retValue = NativeBannerAdBridgeIOS.FBNativeBannerAdBridgeSizeHeight50Banner();
        //            break;
        //        case AdSize.BANNER_HEIGHT_90:
        //            retValue = NativeBannerAdBridgeIOS.FBNativeBannerAdBridgeSizeHeight90Banner();
        //            break;
        //        case AdSize.RECTANGLE_HEIGHT_250:
        //            retValue = NativeBannerAdBridgeIOS.FBNativeBannerAdBridgeSizeHeight250Rectangle();
        //            break;
        //    }
        //    return retValue;
        //}

        public override int Create(string placementId,
                                   NativeBannerAd nativeBannerAd,
                                   AdSize size)
        {
            //int uniqueId = NativeBannerAdBridgeIOS.FBNativeBannerAdBridgeCreate(placementId, intFromAdSize(size));
            //NativeBannerAdBridgeIOS.nativeBannerAds.Add(uniqueId, new NativeBannerAdContainer(nativeBannerAd));
            //NativeBannerAdBridgeIOS.FBNativeBannerAdBridgeOnLoad(uniqueId, nativeBannerAdDidLoadBridgeCallback);
            //NativeBannerAdBridgeIOS.FBNativeBannerAdBridgeOnImpression(uniqueId, nativeBannerAdWillLogImpressionBridgeCallback);
            //NativeBannerAdBridgeIOS.FBNativeBannerAdBridgeOnClick(uniqueId, nativeBannerAdDidClickBridgeCallback);
            //NativeBannerAdBridgeIOS.FBNativeBannerAdBridgeOnError(uniqueId, nativeBannerAdDidFailWithErrorBridgeCallback);
            //NativeBannerAdBridgeIOS.FBNativeBannerAdBridgeOnFinishedClick(uniqueId, nativeBannerAdDidFinishClickBridgeCallback);

            return -1;//return uniqueId;
        }

        public override int Load(int uniqueId)
        {
            return -1;//return NativeBannerAdBridgeIOS.FBNativeBannerAdBridgeLoad(uniqueId);
        }

        public override int Load(int uniqueId, string bidPayload)
        {
            return -1;//return NativeBannerAdBridgeIOS.FBNativeBannerAdBridgeLoadWithBidPayload(uniqueId, bidPayload);
        }

        public override bool IsValid(int uniqueId)
        {
            return false;//return NativeBannerAdBridgeIOS.FBNativeBannerAdBridgeIsValid(uniqueId);
        }

        public override bool Show(int uniqueId,
                                  double x,
                                  double y,
                                  double width,
                                  double height)
        {
            return false;//return NativeBannerAdBridgeIOS.FBNativeBannerAdBridgeShow(uniqueId, x, y, width, height);
        }

        public override void SetExtraHints(int uniqueId, ExtraHints extraHints)
        {
            //NativeBannerAdBridgeIOS.FBNativeBannerAdBridgeSetExtraHints(uniqueId, JsonUtility.ToJson(extraHints));
        }

        public override void Release(int uniqueId)
        {
            //NativeBannerAdBridgeIOS.nativeBannerAds.Remove(uniqueId);
            //NativeBannerAdBridgeIOS.FBNativeBannerAdBridgeRelease(uniqueId);
        }

        // Sets up internal managed callbacks

        public override void OnLoad(int uniqueId,
                                    FBNativeBannerAdBridgeCallback callback)
        {
            //NativeBannerAdContainer container = NativeBannerAdBridgeIOS.nativeBannerAdContainerForuniqueId(uniqueId);
            //if (container)
            //{
            //    container.onLoad = (container.nativeBannerAd.LoadAdFromData);
            //}
        }

        public override void OnImpression(int uniqueId,
                                          FBNativeBannerAdBridgeCallback callback)
        {
            //NativeBannerAdContainer container = NativeBannerAdBridgeIOS.nativeBannerAdContainerForuniqueId(uniqueId);
            //if (container)
            //{
            //    container.onImpression = callback;
            //}
        }

        public override void OnClick(int uniqueId,
                                     FBNativeBannerAdBridgeCallback callback)
        {
            //NativeBannerAdContainer container = NativeBannerAdBridgeIOS.nativeBannerAdContainerForuniqueId(uniqueId);
            //if (container)
            //{
            //    container.onClick = callback;
            //}
        }

        public override void OnError(int uniqueId,
                                     FBNativeBannerAdBridgeErrorCallback callback)
        {
            //NativeBannerAdContainer container = NativeBannerAdBridgeIOS.nativeBannerAdContainerForuniqueId(uniqueId);
            //if (container)
            //{
            //    container.onError = callback;
            //}
        }

        public override void OnFinishedClick(int uniqueId,
                                             FBNativeBannerAdBridgeCallback callback)
        {
            //NativeBannerAdContainer container = NativeBannerAdBridgeIOS.nativeBannerAdContainerForuniqueId(uniqueId);
            //if (container)
            //{
            //    container.onFinishedClick = callback;
            //}
        }

        // External unmanaged callbacks (must be static)

        [MonoPInvokeCallback(typeof(FBNativeBannerAdBridgeExternalCallback))]
        private static void nativeBannerAdDidLoadBridgeCallback(int uniqueId)
        {
            //NativeBannerAdContainer container = NativeBannerAdBridgeIOS.nativeBannerAdContainerForuniqueId(uniqueId);
            //if (container && container.onLoad != null)
            //{
            //    container.onLoad();
            //}
        }

        [MonoPInvokeCallback(typeof(FBNativeBannerAdBridgeExternalCallback))]
        private static void nativeBannerAdWillLogImpressionBridgeCallback(int uniqueId)
        {
            //NativeBannerAdContainer container = NativeBannerAdBridgeIOS.nativeBannerAdContainerForuniqueId(uniqueId);
            //if (container && container.onImpression != null)
            //{
            //    container.onImpression();
            //}
        }

        [MonoPInvokeCallback(typeof(FBNativeBannerAdBridgeErrorExternalCallback))]
        private static void nativeBannerAdDidFailWithErrorBridgeCallback(int uniqueId, string error)
        {
            //NativeBannerAdContainer container = NativeBannerAdBridgeIOS.nativeBannerAdContainerForuniqueId(uniqueId);
            //if (container && container.onError != null)
            //{
            //    container.onError(error);
            //}
        }

        [MonoPInvokeCallback(typeof(FBNativeBannerAdBridgeExternalCallback))]
        private static void nativeBannerAdDidClickBridgeCallback(int uniqueId)
        {
            //NativeBannerAdContainer container = NativeBannerAdBridgeIOS.nativeBannerAdContainerForuniqueId(uniqueId);
            //if (container && container.onClick != null)
            //{
            //    container.onClick();
            //}
        }

        [MonoPInvokeCallback(typeof(FBNativeBannerAdBridgeExternalCallback))]
        private static void nativeBannerAdDidFinishClickBridgeCallback(int uniqueId)
        {
            //NativeBannerAdContainer container = NativeBannerAdBridgeIOS.nativeBannerAdContainerForuniqueId(uniqueId);
            //if (container && container.onFinishedClick != null)
            //{
            //    container.onFinishedClick();
            //}
        }

    }
#endif

    internal class NativeBannerAdContainer
    {
        internal NativeBannerAd nativeBannerAd { get; set; }

        // iOS
        //internal FBNativeBannerAdBridgeCallback onLoad { get; set; }
        //internal FBNativeBannerAdBridgeCallback onImpression { get; set; }
        //internal FBNativeBannerAdBridgeCallback onClick { get; set; }
        //internal FBNativeBannerAdBridgeErrorCallback onError { get; set; }
        //internal FBNativeBannerAdBridgeCallback onFinishedClick { get; set; }

        // Android
#if UNITY_ANDROID
        internal AndroidJavaProxy listenerProxy;
        internal AndroidJavaObject bridgedNativeBannerAd;
#endif

        internal NativeBannerAdContainer(NativeBannerAd nativeBannerAd)
        {
            this.nativeBannerAd = nativeBannerAd;
        }

        public override string ToString()
        {
            return string.Empty;//return string.Format("[NativeBannerAdContainer: nativeBannerAd={0}, onLoad={1}]", nativeBannerAd, onLoad);
        }

        public static implicit operator bool(NativeBannerAdContainer obj)
        {
            return !(object.ReferenceEquals(obj, null));
        }
#if UNITY_ANDROID
        internal AndroidJavaObject LoadAdConfig(String bidPayload)
        {
            AndroidJavaObject configBuilder = bridgedNativeBannerAd.Call<AndroidJavaObject>("buildLoadAdConfig");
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
            bridgedNativeBannerAd.Call("loadAd", loadConfig);

        }
#endif
    }

#if UNITY_ANDROID
    internal class NativeBannerAdBridgeListenerProxy : AndroidJavaProxy
    {
#pragma warning disable 0414
        private NativeBannerAd nativeBannerAd;
        private readonly AndroidJavaObject bridgedNativeBannerAd;
#pragma warning restore 0414

        public NativeBannerAdBridgeListenerProxy(NativeBannerAd nativeBannerAd, AndroidJavaObject bridgedNativeBannerAd)
            : base("com.facebook.ads.NativeAdListener")
        {
            this.nativeBannerAd = nativeBannerAd;
            this.bridgedNativeBannerAd = bridgedNativeBannerAd;
        }

        void onError(AndroidJavaObject ad,
                     AndroidJavaObject error)
        {
            string errorMessage = error.Call<string> ("getErrorMessage");
            if (nativeBannerAd.NativeBannerAdDidFailWithError != null) {
                nativeBannerAd.ExecuteOnMainThread(() => {
                    nativeBannerAd.NativeBannerAdDidFailWithError(errorMessage);
                });
            }
        }

        void onAdLoaded(AndroidJavaObject ad)
        {
            nativeBannerAd.LoadAdFromData();
        }

        void onAdClicked(AndroidJavaObject ad)
        {
            if (nativeBannerAd.NativeBannerAdDidClick != null) {
                nativeBannerAd.ExecuteOnMainThread(() => {
                    nativeBannerAd.NativeBannerAdDidClick();
                });
            }
        }

        void onLoggingImpression(AndroidJavaObject ad)
        {
            if (nativeBannerAd.NativeBannerAdWillLogImpression != null) {
                nativeBannerAd.ExecuteOnMainThread(() => {
                    nativeBannerAd.NativeBannerAdWillLogImpression();
                });
            }
        }

		void onMediaDownloaded(AndroidJavaObject ad)
		{
			Debug.Log("onMediaDownloaded");
		}
    }
#endif
}
