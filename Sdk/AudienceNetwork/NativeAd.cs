using UnityEngine;
using System;
using System.Collections.Generic;
using AudienceNetwork.Utility;
using System.Runtime.InteropServices;
using AOT;

namespace AudienceNetwork
{
    public delegate void FBNativeAdBridgeCallback();
    public delegate void FBNativeAdBridgeErrorCallback(string error);
    internal delegate void FBNativeAdBridgeExternalCallback(int uniqueId);
    internal delegate void FBNativeAdBridgeErrorExternalCallback(int uniqueId, string error);

    public sealed class NativeAd : IDisposable
    {

        private readonly int uniqueId;
        private bool isLoaded;
        private readonly AdSize size;
        private AdHandler handler;

        public string PlacementId { get; private set; }

        public FBNativeAdBridgeCallback NativeAdDidLoad
        {
            internal get
            {
                return nativeAdDidLoad;
            }
            set
            {
                nativeAdDidLoad = value;
                NativeAdBridge.Instance.OnLoad(uniqueId, nativeAdDidLoad);
            }
        }

        public FBNativeAdBridgeCallback NativeAdWillLogImpression
        {
            internal get
            {
                return nativeAdWillLogImpression;
            }
            set
            {
                nativeAdWillLogImpression = value;
                NativeAdBridge.Instance.OnImpression(uniqueId, nativeAdWillLogImpression);
            }
        }

        public FBNativeAdBridgeErrorCallback NativeAdDidFailWithError
        {
            internal get
            {
                return nativeAdDidFailWithError;
            }
            set
            {
                nativeAdDidFailWithError = value;
                NativeAdBridge.Instance.OnError(uniqueId, nativeAdDidFailWithError);
            }
        }

        public FBNativeAdBridgeCallback NativeAdDidClick
        {
            internal get
            {
                return nativeAdDidClick;
            }
            set
            {
                nativeAdDidClick = value;
                NativeAdBridge.Instance.OnClick(uniqueId, nativeAdDidClick);
            }
        }

        public FBNativeAdBridgeCallback NativeAdDidFinishClick
        {
            internal get
            {
                return nativeAdDidFinishClick;
            }
            set
            {
                nativeAdDidFinishClick = value;
                NativeAdBridge.Instance.OnFinishedClick(uniqueId, nativeAdDidFinishClick);
            }
        }

        public FBNativeAdBridgeCallback nativeAdDidLoad;
        public FBNativeAdBridgeCallback nativeAdWillLogImpression;
        public FBNativeAdBridgeErrorCallback nativeAdDidFailWithError;
        public FBNativeAdBridgeCallback nativeAdDidClick;
        public FBNativeAdBridgeCallback nativeAdDidFinishClick;

        public NativeAd(string placementId,
                      AdSize size)
        {
            //AudienceNetworkAds.Initialize();

            PlacementId = placementId;
            this.size = size;

            if (Application.platform != RuntimePlatform.OSXEditor)
            {
                uniqueId = NativeAdBridge.Instance.Create(placementId, this, size);

                NativeAdBridge.Instance.OnLoad(uniqueId, NativeAdDidLoad);
                NativeAdBridge.Instance.OnImpression(uniqueId, NativeAdWillLogImpression);
                NativeAdBridge.Instance.OnClick(uniqueId, NativeAdDidClick);
                NativeAdBridge.Instance.OnError(uniqueId, NativeAdDidFailWithError);
                NativeAdBridge.Instance.OnFinishedClick(uniqueId, NativeAdDidFinishClick);
            }
        }

        ~NativeAd()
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
            Debug.Log("Native Ad Disposed.");
            NativeAdBridge.Instance.Release(uniqueId);
        }

        public override string ToString()
        {
            return string.Format(
                       "[NativeAd: " +
                       "PlacementId={0}, " +
                       "NativeAdDidLoad={1}, " +
                       "NativeAdWillLogImpression={2}, " +
                       "NativeAdDidFailWithError={3}, " +
                       "NativeAdDidClick={4}, " +
                       "nativeAdDidFinishClick={5}]",
                       PlacementId,
                       NativeAdDidLoad,
                       NativeAdWillLogImpression,
                       NativeAdDidFailWithError,
                       NativeAdDidClick,
                       nativeAdDidFinishClick);
        }

        public void Register(GameObject gameObject)
        {
            handler = gameObject.AddComponent<AdHandler>();
        }

        public void LoadAd()
        {
            if (Application.platform != RuntimePlatform.OSXEditor)
            {
                NativeAdBridge.Instance.Load(uniqueId);
            }
            else
            {
                NativeAdDidLoad();
            }
        }

        public void LoadAd(String bidPayload)
        {
            if (Application.platform != RuntimePlatform.OSXEditor)
            {
                NativeAdBridge.Instance.Load(uniqueId, bidPayload);
            }
            else
            {
                NativeAdDidLoad();
            }
        }

        public bool IsValid()
        {
            if (Application.platform != RuntimePlatform.OSXEditor)
            {
                return (isLoaded && NativeAdBridge.Instance.IsValid(uniqueId));
            }
            else
            {
                return true;
            }
        }

        internal void LoadAdFromData()
        {
            isLoaded = true;

            if (NativeAdDidLoad != null)
            {
                handler.ExecuteOnMainThread(() =>
                {
                    NativeAdDidLoad();
                });
            }
        }

        private static double HeightFromType(NativeAd instance, AdSize size)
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
				case AdSize.BANNER_HEIGHT_350:
					{
						return 350;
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
                        y = AdUtility.Height() - NativeAd.HeightFromType(this, size);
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
            return Show(x, y, AdUtility.Width(), NativeAd.HeightFromType(this, size));
        }

        private bool Show(double x,
                          double y,
                          double width,
                          double height)
        {
            return NativeAdBridge.Instance.Show(uniqueId, x, y, width, height);
        }

        public void SetExtraHints(ExtraHints extraHints)
        {
            NativeAdBridge.Instance.SetExtraHints(uniqueId, extraHints);
        }

        internal void ExecuteOnMainThread(Action action)
        {
            if (handler)
            {
                handler.ExecuteOnMainThread(action);
            }
        }

        public static implicit operator bool(NativeAd obj)
        {
            return !(object.ReferenceEquals(obj, null));
        }
    }

    internal interface INativeAdBridge
    {
        int Create(string placementId,
                   NativeAd nativeAd,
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
                    FBNativeAdBridgeCallback callback);

        void OnImpression(int uniqueId,
                          FBNativeAdBridgeCallback callback);

        void OnClick(int uniqueId,
                     FBNativeAdBridgeCallback callback);

        void OnError(int uniqueId,
                     FBNativeAdBridgeErrorCallback callback);

        void OnFinishedClick(int uniqueId,
                             FBNativeAdBridgeCallback callback);
    }

    internal class NativeAdBridge : INativeAdBridge
    {

        /* Interface to Interstitial implementation */

        public static readonly INativeAdBridge Instance;

        internal NativeAdBridge()
        {
        }

        static NativeAdBridge()
        {
            Instance = NativeAdBridge.CreateInstance();
        }

        private static INativeAdBridge CreateInstance()
        {
            if (Application.platform != RuntimePlatform.OSXEditor)
            {
#if UNITY_IOS
                return new NativeAdBridgeIOS();
#elif UNITY_ANDROID
                return new NativeAdBridgeAndroid();
#endif
            }
            return new NativeAdBridge();

        }

        public virtual int Create(string placementId,
                                  NativeAd NativeAd,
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
                                   FBNativeAdBridgeCallback callback)
        {
        }

        public virtual void OnImpression(int uniqueId,
                                         FBNativeAdBridgeCallback callback)
        {
        }

        public virtual void OnClick(int uniqueId,
                                    FBNativeAdBridgeCallback callback)
        {
        }

        public virtual void OnError(int uniqueId,
                                    FBNativeAdBridgeErrorCallback callback)
        {
        }

        public virtual void OnFinishedClick(int uniqueId,
                                            FBNativeAdBridgeCallback callback)
        {
        }

    }

#if UNITY_ANDROID
    internal class NativeAdBridgeAndroid : NativeAdBridge
    {

        private static Dictionary<int, NativeAdContainer> nativeAds = new Dictionary<int, NativeAdContainer>();
        private static int lastKey;

        private AndroidJavaObject NativeAdForuniqueId(int uniqueId)
        {
            NativeAdContainer nativeAdContainer = null;
            bool success = NativeAdBridgeAndroid.nativeAds.TryGetValue(uniqueId, out nativeAdContainer);
            if (success) {
                return nativeAdContainer.bridgedNativeAd;
            } else {
                return null;
            }
        }

        private NativeAdContainer NativeAdContainerForuniqueId(int uniqueId)
        {
            NativeAdContainer nativeAdContainer = null;
            bool success = NativeAdBridgeAndroid.nativeAds.TryGetValue(uniqueId, out nativeAdContainer);
            if (success)
            {
                return nativeAdContainer;
            }
            else
            {
                return null;
            }
        }

        private string GetStringForuniqueId(int uniqueId,
                                            string method)
        {
            AndroidJavaObject nativeAd = NativeAdForuniqueId(uniqueId);
            if (nativeAd != null) {
                return nativeAd.Call<string> (method);
            } else {
                return null;
            }
        }

        private string GetImageURLForuniqueId(int uniqueId,
                                              string method)
        {
            AndroidJavaObject nativeAd = NativeAdForuniqueId(uniqueId);
            if (nativeAd != null) {
                AndroidJavaObject image = nativeAd.Call<AndroidJavaObject> (method);
                if (image != null) {
                    return image.Call<string> ("getUrl");
                }
            }
            return null;
        }

        public override int Create(string placementId,
                                   NativeAd nativeAd,
                                   AdSize size)
        {
            AdUtility.Prepare();
            AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
            AndroidJavaObject context = currentActivity.Call<AndroidJavaObject>("getApplicationContext");

            AndroidJavaObject bridgedNativeAd = new AndroidJavaObject("com.facebook.ads.NativeAd",
                    context,
                    placementId);

            NativeAdBridgeListenerProxy proxy = new NativeAdBridgeListenerProxy(nativeAd, bridgedNativeAd);

            NativeAdContainer nativeAdContainer = new NativeAdContainer(nativeAd)
            {
                bridgedNativeAd = bridgedNativeAd,
                listenerProxy = proxy
            };

            int key = NativeAdBridgeAndroid.lastKey;
            NativeAdBridgeAndroid.nativeAds.Add(key, nativeAdContainer);
            NativeAdBridgeAndroid.lastKey++;
            return key;
        }

        public override int Load(int uniqueId)
        {
            AdUtility.Prepare();
            NativeAdContainer nativeAdContainer = NativeAdContainerForuniqueId(uniqueId);
            if (nativeAdContainer != null) {
                nativeAdContainer.Load();
            }
            return uniqueId;
        }

        public override int Load(int uniqueId, String bidPayload)
        {
            AdUtility.Prepare();
            NativeAdContainer nativeAdContainer = NativeAdContainerForuniqueId(uniqueId);
            if (nativeAdContainer != null)
            {
                nativeAdContainer.Load(bidPayload);
            }
            return uniqueId;
        }

        public override bool IsValid(int uniqueId)
        {
            AndroidJavaObject nativeAd = NativeAdForuniqueId(uniqueId);
            if (nativeAd != null)
            {
                return !nativeAd.Call<bool>("isAdInvalidated");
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
            AndroidJavaObject nativeAd = NativeAdForuniqueId(uniqueId);
            if (nativeAd == null) {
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
                AndroidJavaObject parent  = nativeAd.Call<AndroidJavaObject>("getParent");
                if (parent != null) {
					parent2 = parent.Call<AndroidJavaObject>("getParent");
					
                    IntPtr ptr = AndroidJNI.GetMethodID(parent.GetRawClass(), "removeView", "(Landroid/view/View;)V");
                    if (ptr != IntPtr.Zero) {
                        parent.Call("removeView", nativeAd);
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
				
				AndroidJavaClass nativeAdViewClass = new AndroidJavaClass("com.facebook.ads.NativeAdView");
				AndroidJavaObject nativeAdView = nativeAdViewClass.CallStatic<AndroidJavaObject>("render", context, nativeAd);

                layoutParams.Call("setMargins", (int)(x * density), (int)(y * density), 0, 0);
                linearLayout.Call("addView", nativeAdView, layoutParams);
				//linearLayout.Call("setBackgroundColor", 0);
                view.Call("addView", linearLayout);
            }));
            return true;
        }

        public override void SetExtraHints(int uniqueId, ExtraHints extraHints)
        {
            AndroidJavaObject nativeAd = NativeAdForuniqueId(uniqueId);

            if (nativeAd != null)
            {
                nativeAd.Call("setExtraHints", extraHints.GetAndroidObject());
            }
        }

        public override void Release(int uniqueId)
        {
            AndroidJavaObject activity =
                new AndroidJavaClass("com.unity3d.player.UnityPlayer")
            .GetStatic<AndroidJavaObject>("currentActivity");
            AndroidJavaObject nativeAd = NativeAdForuniqueId(uniqueId);
            NativeAdBridgeAndroid.nativeAds.Remove(uniqueId);
            if (nativeAd != null) {
                activity.Call("runOnUiThread", new AndroidJavaRunnable(() => {
                    nativeAd.Call("destroy");
                    AndroidJavaObject parent = nativeAd.Call<AndroidJavaObject> ("getParent");
                    parent.Call("removeView", nativeAd);
                }));
            }
        }

        public override void OnLoad(int uniqueId,
                                    FBNativeAdBridgeCallback callback) {}
        public override void OnImpression(int uniqueId,
                                          FBNativeAdBridgeCallback callback) {}
        public override void OnClick(int uniqueId,
                                     FBNativeAdBridgeCallback callback) {}
        public override void OnError(int uniqueId,
                                     FBNativeAdBridgeErrorCallback callback) {}
        public override void OnFinishedClick(int uniqueId,
                                             FBNativeAdBridgeCallback callback) {}

    }

#endif

#if UNITY_IOS
    internal class NativeAdBridgeIOS : NativeAdBridge
    {

        private static Dictionary<int, NativeAdContainer> nativeAds = new Dictionary<int, NativeAdContainer>();

        //private static NativeAdContainer nativeAdContainerForuniqueId(int uniqueId)
        //{
        //    NativeAdContainer nativeAd = null;
        //    bool success = NativeAdBridgeIOS.nativeAds.TryGetValue(uniqueId, out nativeAd);
        //    if (success)
        //    {
        //        return nativeAd;
        //    }
        //    else
        //    {
        //        return null;
        //    }
        //}

        //[DllImport("__Internal")]
        //private static extern int FBNativeAdBridgeCreate(string placementId,
        //        int size);

        //[DllImport("__Internal")]
        //private static extern int FBNativeAdBridgeLoad(int uniqueId);

        //[DllImport("__Internal")]
        //private static extern int FBNativeAdBridgeLoadWithBidPayload(int uniqueId, string bidPayload);

        //[DllImport("__Internal")]
        //private static extern bool FBNativeAdBridgeIsValid(int uniqueId);

        //[DllImport("__Internal")]
        //private static extern bool FBNativeAdBridgeShow(int uniqueId,
        //        double x,
        //        double y,
        //        double width,
        //        double height);

        //[DllImport("__Internal")]
        //private static extern void FBNativeAdBridgeSetExtraHints(int uniqueId, string extraHints);

        //[DllImport("__Internal")]
        //private static extern void FBNativeAdBridgeRelease(int uniqueId);

        //[DllImport("__Internal")]
        //private static extern void FBNativeAdBridgeOnLoad(int uniqueId,
        //        FBNativeAdBridgeExternalCallback callback);

        //[DllImport("__Internal")]
        //private static extern void FBNativeAdBridgeOnImpression(int uniqueId,
        //        FBNativeAdBridgeExternalCallback callback);

        //[DllImport("__Internal")]
        //private static extern void FBNativeAdBridgeOnClick(int uniqueId,
        //        FBNativeAdBridgeExternalCallback callback);

        //[DllImport("__Internal")]
        //private static extern void FBNativeAdBridgeOnError(int uniqueId,
        //        FBNativeAdBridgeErrorExternalCallback callback);

        //[DllImport("__Internal")]
        //private static extern void FBNativeAdBridgeOnFinishedClick(int uniqueId,
        //        FBNativeAdBridgeExternalCallback callback);

        //[DllImport("__Internal")]
        //private static extern int FBNativeAdBridgeSizeHeight50Banner();
        //[DllImport("__Internal")]
        //private static extern int FBNativeAdBridgeSizeHeight90Banner();
        //[DllImport("__Internal")]
        //private static extern int FBNativeAdBridgeSizeInterstital();
        //[DllImport("__Internal")]
        //private static extern int FBNativeAdBridgeSizeHeight250Rectangle();

        //int intFromAdSize(AdSize size)
        //{
        //    int retValue = -1;
        //    switch (size)
        //    {
        //        case AdSize.BANNER_HEIGHT_50:
        //            retValue = NativeAdBridgeIOS.FBNativeAdBridgeSizeHeight50Banner();
        //            break;
        //        case AdSize.BANNER_HEIGHT_90:
        //            retValue = NativeAdBridgeIOS.FBNativeAdBridgeSizeHeight90Banner();
        //            break;
        //        case AdSize.RECTANGLE_HEIGHT_250:
        //            retValue = NativeAdBridgeIOS.FBNativeAdBridgeSizeHeight250Rectangle();
        //            break;
        //    }
        //    return retValue;
        //}

        public override int Create(string placementId,
                                   NativeAd nativeAd,
                                   AdSize size)
        {
            //int uniqueId = NativeAdBridgeIOS.FBNativeAdBridgeCreate(placementId, intFromAdSize(size));
            //NativeAdBridgeIOS.nativeAds.Add(uniqueId, new NativeAdContainer(nativeAd));
            //NativeAdBridgeIOS.FBNativeAdBridgeOnLoad(uniqueId, nativeAdDidLoadBridgeCallback);
            //NativeAdBridgeIOS.FBNativeAdBridgeOnImpression(uniqueId, nativeAdWillLogImpressionBridgeCallback);
            //NativeAdBridgeIOS.FBNativeAdBridgeOnClick(uniqueId, nativeAdDidClickBridgeCallback);
            //NativeAdBridgeIOS.FBNativeAdBridgeOnError(uniqueId, nativeAdDidFailWithErrorBridgeCallback);
            //NativeAdBridgeIOS.FBNativeAdBridgeOnFinishedClick(uniqueId, nativeAdDidFinishClickBridgeCallback);

            return -1;//return uniqueId;
        }

        public override int Load(int uniqueId)
        {
            return -1;//return NativeAdBridgeIOS.FBNativeAdBridgeLoad(uniqueId);
        }

        public override int Load(int uniqueId, string bidPayload)
        {
            return -1;//return NativeAdBridgeIOS.FBNativeAdBridgeLoadWithBidPayload(uniqueId, bidPayload);
        }

        public override bool IsValid(int uniqueId)
        {
            return false;//return NativeAdBridgeIOS.FBNativeAdBridgeIsValid(uniqueId);
        }

        public override bool Show(int uniqueId,
                                  double x,
                                  double y,
                                  double width,
                                  double height)
        {
            return false;//return NativeAdBridgeIOS.FBNativeAdBridgeShow(uniqueId, x, y, width, height);
        }

        public override void SetExtraHints(int uniqueId, ExtraHints extraHints)
        {
            //NativeAdBridgeIOS.FBNativeAdBridgeSetExtraHints(uniqueId, JsonUtility.ToJson(extraHints));
        }

        public override void Release(int uniqueId)
        {
            //NativeAdBridgeIOS.nativeAds.Remove(uniqueId);
            //NativeAdBridgeIOS.FBNativeAdBridgeRelease(uniqueId);
        }

        // Sets up internal managed callbacks

        public override void OnLoad(int uniqueId,
                                    FBNativeAdBridgeCallback callback)
        {
            //NativeAdContainer container = NativeAdBridgeIOS.nativeAdContainerForuniqueId(uniqueId);
            //if (container)
            //{
            //    container.onLoad = (container.nativeAd.LoadAdFromData);
            //}
        }

        public override void OnImpression(int uniqueId,
                                          FBNativeAdBridgeCallback callback)
        {
            //NativeAdContainer container = NativeAdBridgeIOS.nativeAdContainerForuniqueId(uniqueId);
            //if (container)
            //{
            //    container.onImpression = callback;
            //}
        }

        public override void OnClick(int uniqueId,
                                     FBNativeAdBridgeCallback callback)
        {
            //NativeAdContainer container = NativeAdBridgeIOS.nativeAdContainerForuniqueId(uniqueId);
            //if (container)
            //{
            //    container.onClick = callback;
            //}
        }

        public override void OnError(int uniqueId,
                                     FBNativeAdBridgeErrorCallback callback)
        {
            //NativeAdContainer container = NativeAdBridgeIOS.nativeAdContainerForuniqueId(uniqueId);
            //if (container)
            //{
            //    container.onError = callback;
            //}
        }

        public override void OnFinishedClick(int uniqueId,
                                             FBNativeAdBridgeCallback callback)
        {
            //NativeAdContainer container = NativeAdBridgeIOS.nativeAdContainerForuniqueId(uniqueId);
            //if (container)
            //{
            //    container.onFinishedClick = callback;
            //}
        }

        // External unmanaged callbacks (must be static)

        [MonoPInvokeCallback(typeof(FBNativeAdBridgeExternalCallback))]
        private static void nativeAdDidLoadBridgeCallback(int uniqueId)
        {
            //NativeAdContainer container = NativeAdBridgeIOS.nativeAdContainerForuniqueId(uniqueId);
            //if (container && container.onLoad != null)
            //{
            //    container.onLoad();
            //}
        }

        [MonoPInvokeCallback(typeof(FBNativeAdBridgeExternalCallback))]
        private static void nativeAdWillLogImpressionBridgeCallback(int uniqueId)
        {
            //NativeAdContainer container = NativeAdBridgeIOS.nativeAdContainerForuniqueId(uniqueId);
            //if (container && container.onImpression != null)
            //{
            //    container.onImpression();
            //}
        }

        [MonoPInvokeCallback(typeof(FBNativeAdBridgeErrorExternalCallback))]
        private static void nativeAdDidFailWithErrorBridgeCallback(int uniqueId, string error)
        {
            //NativeAdContainer container = NativeAdBridgeIOS.nativeAdContainerForuniqueId(uniqueId);
            //if (container && container.onError != null)
            //{
            //    container.onError(error);
            //}
        }

        [MonoPInvokeCallback(typeof(FBNativeAdBridgeExternalCallback))]
        private static void nativeAdDidClickBridgeCallback(int uniqueId)
        {
            //NativeAdContainer container = NativeAdBridgeIOS.nativeAdContainerForuniqueId(uniqueId);
            //if (container && container.onClick != null)
            //{
            //    container.onClick();
            //}
        }

        [MonoPInvokeCallback(typeof(FBNativeAdBridgeExternalCallback))]
        private static void nativeAdDidFinishClickBridgeCallback(int uniqueId)
        {
            //NativeAdContainer container = NativeAdBridgeIOS.nativeAdContainerForuniqueId(uniqueId);
            //if (container && container.onFinishedClick != null)
            //{
            //    container.onFinishedClick();
            //}
        }

    }
#endif

    internal class NativeAdContainer
    {
        internal NativeAd nativeAd { get; set; }

        // iOS
        //internal FBNativeAdBridgeCallback onLoad { get; set; }
        //internal FBNativeAdBridgeCallback onImpression { get; set; }
        //internal FBNativeAdBridgeCallback onClick { get; set; }
        //internal FBNativeAdBridgeErrorCallback onError { get; set; }
        //internal FBNativeAdBridgeCallback onFinishedClick { get; set; }

        // Android
#if UNITY_ANDROID
        internal AndroidJavaProxy listenerProxy;
        internal AndroidJavaObject bridgedNativeAd;
#endif

        internal NativeAdContainer(NativeAd nativeAd)
        {
            this.nativeAd = nativeAd;
        }

        public override string ToString()
        {
            return string.Empty;//return string.Format("[NativeAdContainer: nativeAd={0}, onLoad={1}]", nativeAd, onLoad);
        }

        public static implicit operator bool(NativeAdContainer obj)
        {
            return !(object.ReferenceEquals(obj, null));
        }
#if UNITY_ANDROID
        internal AndroidJavaObject LoadAdConfig(String bidPayload)
        {
            AndroidJavaObject configBuilder = bridgedNativeAd.Call<AndroidJavaObject>("buildLoadAdConfig");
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
            bridgedNativeAd.Call("loadAd", loadConfig);

        }
#endif
    }

#if UNITY_ANDROID
    internal class NativeAdBridgeListenerProxy : AndroidJavaProxy
    {
#pragma warning disable 0414
        private NativeAd nativeAd;
        private readonly AndroidJavaObject bridgedNativeAd;
#pragma warning restore 0414

        public NativeAdBridgeListenerProxy(NativeAd nativeAd, AndroidJavaObject bridgedNativeAd)
            : base("com.facebook.ads.NativeAdListener")
        {
            this.nativeAd = nativeAd;
            this.bridgedNativeAd = bridgedNativeAd;
        }

        void onError(AndroidJavaObject ad,
                     AndroidJavaObject error)
        {
            string errorMessage = error.Call<string> ("getErrorMessage");
            if (nativeAd.NativeAdDidFailWithError != null) {
                nativeAd.ExecuteOnMainThread(() => {
                    nativeAd.NativeAdDidFailWithError(errorMessage);
                });
            }
        }

        void onAdLoaded(AndroidJavaObject ad)
        {
            nativeAd.LoadAdFromData();
        }

        void onAdClicked(AndroidJavaObject ad)
        {
            if (nativeAd.NativeAdDidClick != null) {
                nativeAd.ExecuteOnMainThread(() => {
                    nativeAd.NativeAdDidClick();
                });
            }
        }

        void onLoggingImpression(AndroidJavaObject ad)
        {
            if (nativeAd.NativeAdWillLogImpression != null) {
                nativeAd.ExecuteOnMainThread(() => {
                    nativeAd.NativeAdWillLogImpression();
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
