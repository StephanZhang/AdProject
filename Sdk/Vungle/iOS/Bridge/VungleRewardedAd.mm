//------------------------------------------------------------------------------
// Copyright (c) 2018-2019 Beijing Bytedance Technology Co., Ltd.
// All Right Reserved.
// Unauthorized copying of this file, via any medium is strictly prohibited.
// Proprietary and confidential.
//------------------------------------------------------------------------------

#import <VungleAdsSDK/VungleAdsSDK-Swift.h>
#import "UnityAppController.h"

static const char* VungleRewardedAd_AutonomousStringCopy(const char* string);

static const char* VungleRewardedAd_AutonomousStringCopy(const char* string)
{
    if (string == NULL) {
        return NULL;
    }
    
    char* res = (char*)malloc(strlen(string) + 1);
    strcpy(res, string);
    return res;
}

typedef void(*VungleRewardedAd_OnAdClicked)();
typedef void(*VungleRewardedAd_OnAdEnd)();
typedef void(*VungleRewardedAd_OnAdFailedToLoad)(int code, const char* message);
typedef void(*VungleRewardedAd_OnAdFailedToPlay)(int code, const char* message);
typedef void(*VungleRewardedAd_OnAdImpression)();
typedef void(*VungleRewardedAd_OnAdLeftApplication)();
typedef void(*VungleRewardedAd_OnAdLoaded)(void* rewardedAdBridge);
typedef void(*VungleRewardedAd_OnAdStart)();
typedef void(*VungleRewardedAd_OnAdRewarded)();



@interface VungleRewardedAdBridge : NSObject
@end

@interface VungleRewardedAdBridge () <VungleRewardedDelegate>
@property (nonatomic, strong) VungleRewarded *rewardedAd;

@property (nonatomic, assign) VungleRewardedAd_OnAdClicked onAdClicked;
@property (nonatomic, assign) VungleRewardedAd_OnAdEnd onAdEnd;
@property (nonatomic, assign) VungleRewardedAd_OnAdFailedToLoad onAdFailedToLoad;
@property (nonatomic, assign) VungleRewardedAd_OnAdFailedToPlay onAdFailedToPlay;
@property (nonatomic, assign) VungleRewardedAd_OnAdImpression onAdImpression;
@property (nonatomic, assign) VungleRewardedAd_OnAdLeftApplication onAdLeftApplication;
@property (nonatomic, assign) VungleRewardedAd_OnAdLoaded onAdLoaded;
@property (nonatomic, assign) VungleRewardedAd_OnAdStart onAdStart;
@property (nonatomic, assign) VungleRewardedAd_OnAdRewarded onAdRewarded;

//@property (nonatomic, assign) BOOL triggerShow;

@end

@implementation VungleRewardedAdBridge
#pragma mark - VungleRewardedDelegate
- (void)rewardedAdDidLoad:(VungleRewarded *)rewarded {
	NSLog(@"rewardedAdDidLoad");
    if (self.onAdLoaded) {
        self.onAdLoaded((__bridge void*)self);
    }
}

- (void)rewardedAdDidFailToLoad:(VungleRewarded *)rewarded
                      withError:(NSError *)withError {
	NSLog(@"rewardedAdDidFailToLoad");
    if (self.onAdFailedToLoad) {
        self.onAdFailedToLoad((int)withError.code, VungleRewardedAd_AutonomousStringCopy([[withError localizedDescription] UTF8String]));
    }
}

// Ad Lifecycle Events
- (void)rewardedAdWillPresent:(VungleRewarded *)rewarded {
	NSLog(@"rewardedAdWillPresent");
}

- (void)rewardedAdDidPresent:(VungleRewarded *)rewarded {
	NSLog(@"rewardedAdDidPresent");
    if (self.onAdStart) {
        self.onAdStart();
    }
}

- (void)rewardedAdDidFailToPresent:(VungleRewarded *)rewarded
                         withError:(NSError *)withError {
	NSLog(@"rewardedAdDidFailToPresent");
    if (self.onAdFailedToPlay) {
        self.onAdFailedToPlay((int)withError.code, VungleRewardedAd_AutonomousStringCopy([[withError localizedDescription] UTF8String]));
    }
}

- (void)rewardedAdDidTrackImpression:(VungleRewarded *)rewarded {
	NSLog(@"rewardedAdDidTrackImpression");
    if (self.onAdImpression) {
        self.onAdImpression();
    }
}

- (void)rewardedAdDidClick:(VungleRewarded *)rewarded {
	NSLog(@"rewardedAdDidClick");
    if (self.onAdClicked) {
        self.onAdClicked();
    }
}

- (void)rewardedAdWillLeaveApplication:(VungleRewarded *)rewarded {
	NSLog(@"rewardedAdWillLeaveApplication");
    if (self.onAdLeftApplication) {
        self.onAdLeftApplication();
    }
}

- (void)rewardedAdDidRewardUser:(VungleRewarded *)rewarded {
	NSLog(@"rewardedAdDidRewardUser");
    if (self.onAdRewarded) {
        self.onAdRewarded();
    }
}

- (void)rewardedAdWillClose:(VungleRewarded *)rewarded {
	NSLog(@"rewardedAdWillClose");
}

- (void)rewardedAdDidClose:(VungleRewarded *)rewarded {
	NSLog(@"rewardedAdDidClose");
    if (self.onAdEnd) {
        self.onAdEnd();
    }
}

@end

#if defined (__cplusplus)
extern "C" {
#endif

void VungleRewardedAd_Load(const char * slotID,
						VungleRewardedAd_OnAdLoaded onAdLoaded,
						VungleRewardedAd_OnAdFailedToLoad onAdFailedToLoad) {    
    VungleRewardedAdBridge* instance = [[VungleRewardedAdBridge alloc] init];
	instance.onAdLoaded = onAdLoaded;
	instance.onAdFailedToLoad = onAdFailedToLoad;
    (__bridge_retained void*)instance;

	instance.rewardedAd = [[VungleRewarded alloc] initWithPlacementId:[NSString stringWithUTF8String:slotID]];
	instance.rewardedAd.delegate = instance;
	[instance.rewardedAd load:nil];
}

void VungleRewardedAd_SetInteractionListener(void* rewardedAdPtr,
										VungleRewardedAd_OnAdClicked onAdClicked,
										VungleRewardedAd_OnAdEnd onAdEnd,
										VungleRewardedAd_OnAdFailedToPlay onAdFailedToPlay,
										VungleRewardedAd_OnAdImpression onAdImpression,
										VungleRewardedAd_OnAdLeftApplication onAdLeftApplication,
										VungleRewardedAd_OnAdStart onAdStart,
										VungleRewardedAd_OnAdRewarded onAdRewarded) {
    VungleRewardedAdBridge* rewardedAdBridge = (__bridge VungleRewardedAdBridge*)rewardedAdPtr;
    rewardedAdBridge.onAdClicked = onAdClicked;
    rewardedAdBridge.onAdEnd = onAdEnd;
    rewardedAdBridge.onAdFailedToPlay = onAdFailedToPlay;
    rewardedAdBridge.onAdImpression = onAdImpression;
    rewardedAdBridge.onAdLeftApplication = onAdLeftApplication;
    rewardedAdBridge.onAdStart = onAdStart;
    rewardedAdBridge.onAdRewarded = onAdRewarded;
}

void VungleRewardedAd_Show(void* rewardedAdPtr) {
    VungleRewardedAdBridge* rewardedAdBridge = (__bridge VungleRewardedAdBridge*)rewardedAdPtr;
	if (rewardedAdBridge && rewardedAdBridge.rewardedAd)
	{
		[rewardedAdBridge.rewardedAd presentWith:GetAppController().rootViewController];
	}
}

void VungleRewardedAd_Dispose(void* rewardedAdPtr) {
    (__bridge_transfer VungleRewardedAdBridge*)rewardedAdPtr;
}

#if defined (__cplusplus)
}
#endif
