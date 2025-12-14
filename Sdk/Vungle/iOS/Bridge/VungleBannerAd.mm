//------------------------------------------------------------------------------
// Copyright (c) 2018-2019 Beijing Bytedance Technology Co., Ltd.
// All Right Reserved.
// Unauthorized copying of this file, via any medium is strictly prohibited.
// Proprietary and confidential.
//------------------------------------------------------------------------------

#import <VungleAdsSDK/VungleAdsSDK-Swift.h>
#import "UnityAppController.h"

static const char* VungleBannerAd_AutonomousStringCopy(const char* string);

static const char* VungleBannerAd_AutonomousStringCopy(const char* string)
{
    if (string == NULL) {
        return NULL;
    }
    
    char* res = (char*)malloc(strlen(string) + 1);
    strcpy(res, string);
    return res;
}

typedef void(*VungleBannerAd_OnAdClicked)();
typedef void(*VungleBannerAd_OnAdEnd)();
typedef void(*VungleBannerAd_OnAdFailedToLoad)(int code, const char* message);
typedef void(*VungleBannerAd_OnAdFailedToPlay)(int code, const char* message);
typedef void(*VungleBannerAd_OnAdImpression)();
typedef void(*VungleBannerAd_OnAdLeftApplication)();
typedef void(*VungleBannerAd_OnAdLoaded)(void* bannerAdBridge);
typedef void(*VungleBannerAd_OnAdStart)();
typedef void(*VungleBannerAd_OnAdRewarded)();



@interface VungleBannerAdBridge : NSObject
@end

@interface VungleBannerAdBridge () <VungleBannerViewDelegate>
@property (nonatomic, strong) VungleBannerView *bannerAd;

@property (nonatomic, assign) VungleBannerAd_OnAdClicked onAdClicked;
@property (nonatomic, assign) VungleBannerAd_OnAdEnd onAdEnd;
@property (nonatomic, assign) VungleBannerAd_OnAdFailedToLoad onAdFailedToLoad;
@property (nonatomic, assign) VungleBannerAd_OnAdImpression onAdImpression;
@property (nonatomic, assign) VungleBannerAd_OnAdLeftApplication onAdLeftApplication;
@property (nonatomic, assign) VungleBannerAd_OnAdLoaded onAdLoaded;
@property (nonatomic, assign) VungleBannerAd_OnAdStart onAdStart;
@property (nonatomic, assign) VungleBannerAd_OnAdRewarded onAdRewarded;

//@property (nonatomic, assign) BOOL triggerShow;

@end

@implementation VungleBannerAdBridge
#pragma mark - VungleBannerViewDelegate
- (void)bannerAdDidLoad:(VungleBannerView *)bannerView {
	NSLog(@"bannerAdDidLoad");
    if (self.onAdLoaded) {
        self.onAdLoaded((__bridge void*)self);
    }
}

- (void)bannerAdDidFail:(VungleBannerView *)bannerView
                    withError:(NSError *)withError {
	NSLog(@"bannerAdDidFailToLoad");
    if (self.onAdFailedToLoad) {
        self.onAdFailedToLoad((int)withError.code, VungleBannerAd_AutonomousStringCopy([[withError localizedDescription] UTF8String]));
    }
}

- (void)bannerAdWillPresent:(VungleBannerView *)bannerView {
	NSLog(@"bannerAdWillPresent");
}

- (void)bannerAdDidPresent:(VungleBannerView *)bannerView {
	NSLog(@"bannerAdDidPresent");
    if (self.onAdStart) {
        self.onAdStart();
    }
}

- (void)bannerAdDidTrackImpression:(VungleBannerView *)bannerView {
	NSLog(@"bannerAdDidTrackImpression");
    if (self.onAdImpression) {
        self.onAdImpression();
    }
}

- (void)bannerAdDidClick:(VungleBannerView *)bannerView {
	NSLog(@"bannerAdDidClick");
    if (self.onAdClicked) {
        self.onAdClicked();
    }
}

- (void)bannerAdWillLeaveApplication:(VungleBannerView *)bannerView {
	NSLog(@"bannerAdWillLeaveApplication");
    if (self.onAdLeftApplication) {
        self.onAdLeftApplication();
    }
}

- (void)bannerAdWillClose:(VungleBannerView *)bannerView {
	NSLog(@"bannerAdWillClose");
}

- (void)bannerAdDidClose:(VungleBannerView *)bannerView {
	NSLog(@"bannerAdDidClose");
    if (self.onAdEnd) {
        self.onAdEnd();
    }
}


@end

#if defined (__cplusplus)
extern "C" {
#endif

void VungleBannerAd_Load(const char * slotID,
					VungleBannerAd_OnAdLoaded onAdLoaded,
					VungleBannerAd_OnAdFailedToLoad onAdFailedToLoad) {    
    VungleBannerAdBridge* instance = [[VungleBannerAdBridge alloc] init];
	instance.onAdLoaded = onAdLoaded;
	instance.onAdFailedToLoad = onAdFailedToLoad;
    (__bridge_retained void*)instance;
	
	instance.bannerAd = [[VungleBannerView alloc] initWithPlacementId:[NSString stringWithUTF8String:slotID] vungleAdSize:VungleAdSize.VungleAdSizeBannerRegular];
	instance.bannerAd.delegate = instance;

	UIView* view = GetAppController().rootViewController.view;
	CGFloat bottom = 0.0;
	CGFloat bannerWidth = 320;
	CGFloat bannerHeight = 50;
	CGFloat width = view.frame.size.width;
	CGFloat height = view.frame.size.height;
	instance.bannerAd.frame = CGRectMake((width - bannerWidth) / 2.0, height - bannerHeight - bottom, bannerWidth, bannerHeight);

	[instance.bannerAd load:nil];//[instance.bannerAd load:@"bidpayload"];
}

void VungleBannerAd_SetInteractionListener(void* bannerAdPtr,
									VungleBannerAd_OnAdClicked onAdClicked,
									VungleBannerAd_OnAdEnd onAdEnd,
									VungleBannerAd_OnAdImpression onAdImpression,
									VungleBannerAd_OnAdLeftApplication onAdLeftApplication,
									VungleBannerAd_OnAdStart onAdStart,
									VungleBannerAd_OnAdRewarded onAdRewarded) {
    VungleBannerAdBridge* bannerAdBridge = (__bridge VungleBannerAdBridge*)bannerAdPtr;
    bannerAdBridge.onAdClicked = onAdClicked;
    bannerAdBridge.onAdEnd = onAdEnd;
    bannerAdBridge.onAdImpression = onAdImpression;
	bannerAdBridge.onAdLeftApplication = onAdLeftApplication;
	bannerAdBridge.onAdStart = onAdStart;
	bannerAdBridge.onAdRewarded = onAdRewarded;
}

void VungleBannerAd_Show(void* bannerAdPtr) {
    VungleBannerAdBridge* bannerAdBridge = (__bridge VungleBannerAdBridge*)bannerAdPtr;
	if (bannerAdBridge && bannerAdBridge.bannerAd)
	{
		[GetAppController().rootViewController.view addSubview:bannerAdBridge.bannerAd];
	}
}

void VungleBannerAd_Dispose(void* bannerAdPtr) {
	VungleBannerAdBridge* bannerAdBridge = (__bridge VungleBannerAdBridge*)bannerAdPtr;
	if (bannerAdBridge && bannerAdBridge.bannerAd)
	{
		[bannerAdBridge.bannerAd removeFromSuperview]; 
		bannerAdBridge.bannerAd.delegate = nil; 
		bannerAdBridge.bannerAd = nil;
	}

    (__bridge_transfer VungleBannerAdBridge*)bannerAdPtr;
}

#if defined (__cplusplus)
}
#endif
