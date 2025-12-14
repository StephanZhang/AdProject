//------------------------------------------------------------------------------
// Copyright (c) 2018-2019 Beijing Bytedance Technology Co., Ltd.
// All Right Reserved.
// Unauthorized copying of this file, via any medium is strictly prohibited.
// Proprietary and confidential.
//------------------------------------------------------------------------------

#import <PAGAdSDK/PAGLAppOpenAd.h>
#import "UnityAppController.h"

static const char* PAGAppOpenAd_AutonomousStringCopy(const char* string);

static const char* PAGAppOpenAd_AutonomousStringCopy(const char* string)
{
    if (string == NULL) {
        return NULL;
    }
    
    char* res = (char*)malloc(strlen(string) + 1);
    strcpy(res, string);
    return res;
}

typedef void(*PAGAppOpenAd_OnLoad)(void* appOpenAdBridge);
typedef void(*PAGAppOpenAd_OnLoadFailed)(int code, const char* message);

typedef void(*PAGAppOpenAd_OnAdShowed)();
typedef void(*PAGAppOpenAd_OnAdClicked)();
typedef void(*PAGAppOpenAd_OnAdDismissed)();


@interface PAGAppOpenAdBridge : NSObject
@end

@interface PAGAppOpenAdBridge () <PAGLAppOpenAdDelegate>
@property (nonatomic, strong) PAGLAppOpenAd *appOpenAd;

@property (nonatomic, assign) PAGAppOpenAd_OnAdShowed onAdShowed;
@property (nonatomic, assign) PAGAppOpenAd_OnAdClicked onAdClicked;
@property (nonatomic, assign) PAGAppOpenAd_OnAdDismissed onAdDismissed;

//@property (nonatomic, assign) BOOL triggerShow;

@end

@implementation PAGAppOpenAdBridge
#pragma mark - PAGAppOpenAdDelegate
- (void)adDidShow:(PAGLAppOpenAd *)ad {
    //[self _logWithSEL:_cmd msg:nil];
    if (self.onAdShowed) {
        self.onAdShowed();
    }
}

- (void)adDidClick:(PAGLAppOpenAd *)ad {
    //[self _logWithSEL:_cmd msg:nil];
    if (self.onAdClicked) {
        self.onAdClicked();
    }
}

- (void)adDidDismiss:(PAGLAppOpenAd *)ad {
    //[self _logWithSEL:_cmd msg:nil];
    if (self.onAdDismissed) {
        self.onAdDismissed();
    }
}

@end

#if defined (__cplusplus)
extern "C" {
#endif

void PAGAppOpenAd_Load(const char * slotID,
					PAGAppOpenAd_OnLoad onLoad,
					PAGAppOpenAd_OnLoadFailed onLoadFailed) {    
    PAGAppOpenAdBridge* instance = [[PAGAppOpenAdBridge alloc] init];

    (__bridge_retained void*)instance;

	PAGAppOpenRequest *request = [PAGAppOpenRequest request];
	[PAGLAppOpenAd loadAdWithSlotID:[NSString stringWithUTF8String:slotID] request:request completionHandler:^(PAGLAppOpenAd * _Nullable appOpenAd, NSError * _Nullable error) {
		if (error) {
			NSLog(@"reward ad load fail : %@",error);
			onLoadFailed((int)error.code, [[error localizedDescription] UTF8String]);
			return;
		}

		appOpenAd.delegate = instance;
		instance.appOpenAd = appOpenAd;

		onLoad((__bridge void*)instance);
	}];
}

void PAGAppOpenAd_SetInteractionListener(void* appOpenAdPtr,
									PAGAppOpenAd_OnAdShowed onAdShowed,
									PAGAppOpenAd_OnAdClicked onAdClicked,
									PAGAppOpenAd_OnAdDismissed onAdDismissed) {
    PAGAppOpenAdBridge* appOpenAdBridge = (__bridge PAGAppOpenAdBridge*)appOpenAdPtr;
    appOpenAdBridge.onAdShowed = onAdShowed;
    appOpenAdBridge.onAdClicked = onAdClicked;
    appOpenAdBridge.onAdDismissed = onAdDismissed;
}

void PAGAppOpenAd_Show(void* appOpenAdPtr) {
    PAGAppOpenAdBridge* appOpenAdBridge = (__bridge PAGAppOpenAdBridge*)appOpenAdPtr;
	if (appOpenAdBridge && appOpenAdBridge.appOpenAd)
	{
		[appOpenAdBridge.appOpenAd presentFromRootViewController:GetAppController().rootViewController];
	}
}

void PAGAppOpenAd_Dispose(void* appOpenAdPtr) {
    (__bridge_transfer PAGAppOpenAdBridge*)appOpenAdPtr;
}

#if defined (__cplusplus)
}
#endif
