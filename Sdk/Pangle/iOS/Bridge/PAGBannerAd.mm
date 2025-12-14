//------------------------------------------------------------------------------
// Copyright (c) 2018-2019 Beijing Bytedance Technology Co., Ltd.
// All Right Reserved.
// Unauthorized copying of this file, via any medium is strictly prohibited.
// Proprietary and confidential.
//------------------------------------------------------------------------------

#import <PAGAdSDK/PAGBannerAd.h>
#import "UnityAppController.h"

static const char* PAGBannerAd_AutonomousStringCopy(const char* string);

static const char* PAGBannerAd_AutonomousStringCopy(const char* string)
{
    if (string == NULL) {
        return NULL;
    }
    
    char* res = (char*)malloc(strlen(string) + 1);
    strcpy(res, string);
    return res;
}

typedef void(*PAGBannerAd_OnLoad)(void* bannerAdBridge);
typedef void(*PAGBannerAd_OnLoadFailed)(int code, const char* message);

typedef void(*PAGBannerAd_OnAdShowed)();
typedef void(*PAGBannerAd_OnAdClicked)();
typedef void(*PAGBannerAd_OnAdDismissed)();


@interface PAGBannerAdBridge : NSObject
@end

@interface PAGBannerAdBridge () <PAGBannerAdDelegate>
@property (nonatomic, strong) PAGBannerAd *bannerAd;

@property (nonatomic, assign) PAGBannerAd_OnAdShowed onAdShowed;
@property (nonatomic, assign) PAGBannerAd_OnAdClicked onAdClicked;
@property (nonatomic, assign) PAGBannerAd_OnAdDismissed onAdDismissed;

//@property (nonatomic, assign) BOOL triggerShow;

@end

@implementation PAGBannerAdBridge
#pragma mark - PAGBannerAdDelegate
- (void)adDidShow:(PAGBannerAd *)ad {
    //[self _logWithSEL:_cmd msg:nil];
    if (self.onAdShowed) {
        self.onAdShowed();
    }
}

- (void)adDidClick:(PAGBannerAd *)ad {
    //[self _logWithSEL:_cmd msg:nil];
    if (self.onAdClicked) {
        self.onAdClicked();
    }
}

- (void)adDidDismiss:(PAGBannerAd *)ad {
    //[self _logWithSEL:_cmd msg:nil];
    if (self.onAdDismissed) {
        self.onAdDismissed();
    }
}

@end

#if defined (__cplusplus)
extern "C" {
#endif

void PAGBannerAd_Load(const char * slotID,
					PAGBannerAd_OnLoad onLoad,
					PAGBannerAd_OnLoadFailed onLoadFailed) {    
    PAGBannerAdBridge* instance = [[PAGBannerAdBridge alloc] init];

    (__bridge_retained void*)instance;

    CGFloat bottom = 0.0;

    PAGBannerAdSize size = kPAGBannerSize320x50;
    PAGBannerRequest *request = [PAGBannerRequest requestWithBannerSize:size];
	[PAGBannerAd loadAdWithSlotID:[NSString stringWithUTF8String:slotID] request:request completionHandler:^(PAGBannerAd * _Nullable bannerAd, NSError * _Nullable error) {
		if (error) {
			NSLog(@"reward ad load fail : %@",error);
			onLoadFailed((int)error.code, [[error localizedDescription] UTF8String]);
			return;
		}

        UIViewController* viewController = GetAppController().rootViewController;
        UIView* view = viewController.view;
        CGFloat width = view.frame.size.width;
        CGFloat height = view.frame.size.height;
		bannerAd.delegate = instance;
        bannerAd.rootViewController = viewController;
        bannerAd.bannerView.frame = CGRectMake((width-size.size.width)/2.0, height-size.size.height-bottom, size.size.width, size.size.height);
        
		instance.bannerAd = bannerAd;

		onLoad((__bridge void*)instance);
	}];
}

void PAGBannerAd_SetInteractionListener(void* bannerAdPtr,
									PAGBannerAd_OnAdShowed onAdShowed,
									PAGBannerAd_OnAdClicked onAdClicked,
									PAGBannerAd_OnAdDismissed onAdDismissed) {
    PAGBannerAdBridge* bannerAdBridge = (__bridge PAGBannerAdBridge*)bannerAdPtr;
    bannerAdBridge.onAdShowed = onAdShowed;
    bannerAdBridge.onAdClicked = onAdClicked;
    bannerAdBridge.onAdDismissed = onAdDismissed;
}

void PAGBannerAd_Show(void* bannerAdPtr) {
    PAGBannerAdBridge* bannerAdBridge = (__bridge PAGBannerAdBridge*)bannerAdPtr;
	if (bannerAdBridge && bannerAdBridge.bannerAd)
	{
		//[bannerAdBridge.bannerAd presentFromRootViewController:GetAppController().rootViewController];
		[GetAppController().rootViewController.view addSubview:bannerAdBridge.bannerAd.bannerView];
	}
}

void PAGBannerAd_Dispose(void* bannerAdPtr) {
    (__bridge_transfer PAGBannerAdBridge*)bannerAdPtr;
}

#if defined (__cplusplus)
}
#endif
