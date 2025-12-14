//------------------------------------------------------------------------------
// Copyright (c) 2018-2019 Beijing Bytedance Technology Co., Ltd.
// All Right Reserved.
// Unauthorized copying of this file, via any medium is strictly prohibited.
// Proprietary and confidential.
//------------------------------------------------------------------------------

#import <VungleAdsSDK/VungleAdsSDK-Swift.h>
#import "UnityAppController.h"

static const char* VungleInterstitialAd_AutonomousStringCopy(const char* string);

static const char* VungleInterstitialAd_AutonomousStringCopy(const char* string)
{
    if (string == NULL) {
        return NULL;
    }
    
    char* res = (char*)malloc(strlen(string) + 1);
    strcpy(res, string);
    return res;
}

typedef void(*VungleInterstitialAd_OnAdClicked)();
typedef void(*VungleInterstitialAd_OnAdEnd)();
typedef void(*VungleInterstitialAd_OnAdFailedToLoad)(int code, const char* message);
typedef void(*VungleInterstitialAd_OnAdFailedToPlay)(int code, const char* message);
typedef void(*VungleInterstitialAd_OnAdImpression)();
typedef void(*VungleInterstitialAd_OnAdLeftApplication)();
typedef void(*VungleInterstitialAd_OnAdLoaded)(void* interstitialAdBridge);
typedef void(*VungleInterstitialAd_OnAdStart)();
typedef void(*VungleInterstitialAd_OnAdRewarded)();



@interface VungleInterstitialAdBridge : NSObject
@end

@interface VungleInterstitialAdBridge () <VungleInterstitialDelegate>
@property (nonatomic, strong) VungleInterstitial *interstitialAd;

@property (nonatomic, assign) VungleInterstitialAd_OnAdClicked onAdClicked;
@property (nonatomic, assign) VungleInterstitialAd_OnAdEnd onAdEnd;
@property (nonatomic, assign) VungleInterstitialAd_OnAdFailedToLoad onAdFailedToLoad;
@property (nonatomic, assign) VungleInterstitialAd_OnAdFailedToPlay onAdFailedToPlay;
@property (nonatomic, assign) VungleInterstitialAd_OnAdImpression onAdImpression;
@property (nonatomic, assign) VungleInterstitialAd_OnAdLeftApplication onAdLeftApplication;
@property (nonatomic, assign) VungleInterstitialAd_OnAdLoaded onAdLoaded;
@property (nonatomic, assign) VungleInterstitialAd_OnAdStart onAdStart;
@property (nonatomic, assign) VungleInterstitialAd_OnAdRewarded onAdRewarded;

//@property (nonatomic, assign) BOOL triggerShow;

@end

@implementation VungleInterstitialAdBridge
#pragma mark - VungleInterstitialDelegate
- (void)interstitialAdDidLoad:(VungleInterstitial *)interstitial {
	NSLog(@"interstitialAdDidLoad");
    if (self.onAdLoaded) {
        self.onAdLoaded((__bridge void*)self);
    }
}
- (void)interstitialAdDidFailToLoad:(VungleInterstitial *)interstitial
                          withError:(NSError *)withError {
	NSLog(@"interstitialAdDidFailToLoad");
    if (self.onAdFailedToLoad) {
        self.onAdFailedToLoad((int)withError.code, VungleInterstitialAd_AutonomousStringCopy([[withError localizedDescription] UTF8String]));
    }
}
// Ad Lifecycle Events
- (void)interstitialAdWillPresent:(VungleInterstitial *)interstitial {
	NSLog(@"interstitialAdWillPresent");
}
- (void)interstitialAdDidPresent:(VungleInterstitial *)interstitial {
	NSLog(@"interstitialAdDidPresent");
    if (self.onAdStart) {
        self.onAdStart();
    }
}
- (void)interstitialAdDidFailToPresent:(VungleInterstitial *)interstitial
                             withError:(NSError *)withError {
	NSLog(@"interstitialAdDidFailToPresent");
    if (self.onAdFailedToPlay) {
        self.onAdFailedToPlay((int)withError.code, VungleInterstitialAd_AutonomousStringCopy([[withError localizedDescription] UTF8String]));
    }
}
- (void)interstitialAdDidTrackImpression:(VungleInterstitial *)interstitial {
	NSLog(@"interstitialAdDidTrackImpression");
    if (self.onAdImpression) {
        self.onAdImpression();
    }
}
- (void)interstitialAdDidClick:(VungleInterstitial *)interstitial {
	NSLog(@"interstitialAdDidClick");
    if (self.onAdClicked) {
        self.onAdClicked();
    }
}
- (void)interstitialAdWillLeaveApplication:(VungleInterstitial *)interstitial {
	NSLog(@"interstitialAdWillLeaveApplication");
    if (self.onAdLeftApplication) {
        self.onAdLeftApplication();
    }
}
- (void)interstitialAdWillClose:(VungleInterstitial *)interstitial {
	NSLog(@"interstitialAdWillClose");
}
- (void)interstitialAdDidClose:(VungleInterstitial *)interstitial {
	NSLog(@"interstitialAdDidClose");
    if (self.onAdEnd) {
        self.onAdEnd();
    }
}


@end

#if defined (__cplusplus)
extern "C" {
#endif

void VungleInterstitialAd_Load(const char * slotID,
							VungleInterstitialAd_OnAdLoaded onAdLoaded,
							VungleInterstitialAd_OnAdFailedToLoad onAdFailedToLoad) {    
    VungleInterstitialAdBridge* instance = [[VungleInterstitialAdBridge alloc] init];
	instance.onAdLoaded = onAdLoaded;
	instance.onAdFailedToLoad = onAdFailedToLoad;
    (__bridge_retained void*)instance;

	instance.interstitialAd = [[VungleInterstitial alloc] initWithPlacementId:[NSString stringWithUTF8String:slotID]];
	instance.interstitialAd.delegate = instance;
	[instance.interstitialAd load:nil];
}

void VungleInterstitialAd_SetInteractionListener(void* interstitialAdPtr,
											VungleInterstitialAd_OnAdClicked onAdClicked,
											VungleInterstitialAd_OnAdEnd onAdEnd,
											VungleInterstitialAd_OnAdFailedToPlay onAdFailedToPlay,
											VungleInterstitialAd_OnAdImpression onAdImpression,
											VungleInterstitialAd_OnAdLeftApplication onAdLeftApplication,
											VungleInterstitialAd_OnAdStart onAdStart,
											VungleInterstitialAd_OnAdRewarded onAdRewarded) {
    VungleInterstitialAdBridge* interstitialAdBridge = (__bridge VungleInterstitialAdBridge*)interstitialAdPtr;
    interstitialAdBridge.onAdClicked = onAdClicked;
    interstitialAdBridge.onAdEnd = onAdEnd;
    interstitialAdBridge.onAdFailedToPlay = onAdFailedToPlay;
    interstitialAdBridge.onAdImpression = onAdImpression;
    interstitialAdBridge.onAdLeftApplication = onAdLeftApplication;
    interstitialAdBridge.onAdStart = onAdStart;
    interstitialAdBridge.onAdRewarded = onAdRewarded;
}

void VungleInterstitialAd_Show(void* interstitialAdPtr) {
    VungleInterstitialAdBridge* interstitialAdBridge = (__bridge VungleInterstitialAdBridge*)interstitialAdPtr;
	if (interstitialAdBridge && interstitialAdBridge.interstitialAd)
	{
		[interstitialAdBridge.interstitialAd presentWith:GetAppController().rootViewController];
	}
}

void VungleInterstitialAd_Dispose(void* interstitialAdPtr) {
    (__bridge_transfer VungleInterstitialAdBridge*)interstitialAdPtr;
}

#if defined (__cplusplus)
}
#endif
