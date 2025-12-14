//------------------------------------------------------------------------------
// Copyright (c) 2018-2019 Beijing Bytedance Technology Co., Ltd.
// All Right Reserved.
// Unauthorized copying of this file, via any medium is strictly prohibited.
// Proprietary and confidential.
//------------------------------------------------------------------------------

#import <PAGAdSDK/PAGAdSDK.h>
#import "UnityAppController.h"

static const char* PAGInterstitialAd_AutonomousStringCopy(const char* string);

static const char* PAGInterstitialAd_AutonomousStringCopy(const char* string)
{
    if (string == NULL) {
        return NULL;
    }
    
    char* res = (char*)malloc(strlen(string) + 1);
    strcpy(res, string);
    return res;
}

typedef void(*PAGInterstitialAd_OnLoad)(void* interstitialAdBridge);
typedef void(*PAGInterstitialAd_OnLoadFailed)(int code, const char* message);

typedef void(*PAGInterstitialAd_OnAdShowed)();
typedef void(*PAGInterstitialAd_OnAdClicked)();
typedef void(*PAGInterstitialAd_OnAdDismissed)();


@interface PAGInterstitialAdBridge : NSObject
@end

@interface PAGInterstitialAdBridge () <PAGLInterstitialAdDelegate>
@property (nonatomic, strong) PAGLInterstitialAd *interstitialAd;

@property (nonatomic, assign) PAGInterstitialAd_OnAdShowed onAdShowed;
@property (nonatomic, assign) PAGInterstitialAd_OnAdClicked onAdClicked;
@property (nonatomic, assign) PAGInterstitialAd_OnAdDismissed onAdDismissed;

//@property (nonatomic, assign) BOOL triggerShow;

@end

@implementation PAGInterstitialAdBridge
#pragma mark - PAGInterstitialAdDelegate
- (void)adDidShow:(PAGLInterstitialAd *)ad {
    //[self _logWithSEL:_cmd msg:nil];
    if (self.onAdShowed) {
        self.onAdShowed();
    }
}

- (void)adDidClick:(PAGLInterstitialAd *)ad {
    //[self _logWithSEL:_cmd msg:nil];
    if (self.onAdClicked) {
        self.onAdClicked();
    }
}

- (void)adDidDismiss:(PAGLInterstitialAd *)ad {
    //[self _logWithSEL:_cmd msg:nil];
    if (self.onAdDismissed) {
        self.onAdDismissed();
    }
}

@end

#if defined (__cplusplus)
extern "C" {
#endif

void PAGInterstitialAd_Load(const char * slotID,
							PAGInterstitialAd_OnLoad onLoad,
							PAGInterstitialAd_OnLoadFailed onLoadFailed) {    
    PAGInterstitialAdBridge* instance = [[PAGInterstitialAdBridge alloc] init];

    (__bridge_retained void*)instance;

	PAGInterstitialRequest *request = [PAGInterstitialRequest request];
	[PAGLInterstitialAd loadAdWithSlotID:[NSString stringWithUTF8String:slotID] request:request completionHandler:^(PAGLInterstitialAd * _Nullable interstitialAd, NSError * _Nullable error) {
		if (error) {
			NSLog(@"reward ad load fail : %@",error);
			onLoadFailed((int)error.code, [[error localizedDescription] UTF8String]);
			return;
		}

		interstitialAd.delegate = instance;
		instance.InterstitialAd = interstitialAd;

		onLoad((__bridge void*)instance);
	}];
}

void PAGInterstitialAd_SetInteractionListener(void* interstitialAdPtr,
											PAGInterstitialAd_OnAdShowed onAdShowed,
											PAGInterstitialAd_OnAdClicked onAdClicked,
											PAGInterstitialAd_OnAdDismissed onAdDismissed) {
    PAGInterstitialAdBridge* interstitialAdBridge = (__bridge PAGInterstitialAdBridge*)interstitialAdPtr;
    interstitialAdBridge.onAdShowed = onAdShowed;
    interstitialAdBridge.onAdClicked = onAdClicked;
    interstitialAdBridge.onAdDismissed = onAdDismissed;
}

void PAGInterstitialAd_Show(void* interstitialAdPtr) {
    PAGInterstitialAdBridge* interstitialAdBridge = (__bridge PAGInterstitialAdBridge*)interstitialAdPtr;
	if (interstitialAdBridge && interstitialAdBridge.interstitialAd)
	{
		[interstitialAdBridge.interstitialAd presentFromRootViewController:GetAppController().rootViewController];
	}
}

void PAGInterstitialAd_Dispose(void* interstitialAdPtr) {
    (__bridge_transfer PAGInterstitialAdBridge*)interstitialAdPtr;
}

#if defined (__cplusplus)
}
#endif
