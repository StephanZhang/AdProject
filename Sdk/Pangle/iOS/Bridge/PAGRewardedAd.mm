//------------------------------------------------------------------------------
// Copyright (c) 2018-2019 Beijing Bytedance Technology Co., Ltd.
// All Right Reserved.
// Unauthorized copying of this file, via any medium is strictly prohibited.
// Proprietary and confidential.
//------------------------------------------------------------------------------

#import <PAGAdSDK/PAGRewardedAd.h>
#import <PAGAdSDK/PAGRewardedAdDelegate.h>
#import <PAGAdSDK/PAGRewardModel.h>
#import "UnityAppController.h"

static const char* PAGRewardedAd_AutonomousStringCopy(const char* string);

static const char* PAGRewardedAd_AutonomousStringCopy(const char* string)
{
    if (string == NULL) {
        return NULL;
    }
    
    char* res = (char*)malloc(strlen(string) + 1);
    strcpy(res, string);
    return res;
}

typedef void(*PAGRewardedAd_OnLoad)(void* rewardedAdBridge);
typedef void(*PAGRewardedAd_OnLoadFailed)(int code, const char* message);

typedef void(*PAGRewardedAd_OnAdShowed)();
typedef void(*PAGRewardedAd_OnAdClicked)();
typedef void(*PAGRewardedAd_OnAdDismissed)();
typedef void(*PAGRewardedAd_OnUserEarnedReward)(int rewardAmount, const char* rewardName);
typedef void(*PAGRewardedAd_OnUserEarnedRewardFail)(int code, const char* message);

@interface PAGRewardedAdBridge : NSObject
@end

@interface PAGRewardedAdBridge () <PAGRewardedAdDelegate>
@property (nonatomic, strong) PAGRewardedAd *rewardedAd;

@property (nonatomic, assign) PAGRewardedAd_OnAdShowed onAdShowed;
@property (nonatomic, assign) PAGRewardedAd_OnAdClicked onAdClicked;
@property (nonatomic, assign) PAGRewardedAd_OnAdDismissed onAdDismissed;
@property (nonatomic, assign) PAGRewardedAd_OnUserEarnedReward onUserEarnedReward;
@property (nonatomic, assign) PAGRewardedAd_OnUserEarnedRewardFail onUserEarnedRewardFail;

//@property (nonatomic, assign) BOOL triggerShow;

@end

@implementation PAGRewardedAdBridge
#pragma mark - PAGRewardedAdDelegate
- (void)adDidShow:(PAGRewardedAd *)ad {
    //[self _logWithSEL:_cmd msg:nil];
    if (self.onAdShowed) {
        self.onAdShowed();
    }
}

- (void)adDidClick:(PAGRewardedAd *)ad {
    //[self _logWithSEL:_cmd msg:nil];
    if (self.onAdClicked) {
        self.onAdClicked();
    }
}

- (void)adDidDismiss:(PAGRewardedAd *)ad {
    //[self _logWithSEL:_cmd msg:nil];
    if (self.onAdDismissed) {
        self.onAdDismissed();
    }
}

- (void)rewardedAd:(PAGRewardedAd *)rewardedAd userDidEarnReward:(PAGRewardModel *)rewardModel {
    //[self _logWithSEL:_cmd msg:[NSString stringWithFormat:@"rewardName:%@ rewardMount:%ld",rewardModel.rewardName,(long)rewardModel.rewardAmount]];
    if (self.onUserEarnedReward) {
        self.onUserEarnedReward((int)rewardModel.rewardAmount, PAGRewardedAd_AutonomousStringCopy([rewardModel.rewardName UTF8String]));
    }
}

- (void)rewardedAd:(PAGRewardedAd *)rewardedAd userEarnRewardFailWithError:(NSError *)error {
    //[self _logWithSEL:_cmd msg:[NSString stringWithFormat:@"error:%@",error]];
    if (self.onUserEarnedRewardFail) {
        self.onUserEarnedRewardFail((int)error.code, PAGRewardedAd_AutonomousStringCopy([[error localizedDescription] UTF8String]));
    }
}

@end

#if defined (__cplusplus)
extern "C" {
#endif

void PAGRewardedAd_Load(const char * slotID,
						PAGRewardedAd_OnLoad onLoad,
						PAGRewardedAd_OnLoadFailed onLoadFailed) {    
    PAGRewardedAdBridge* instance = [[PAGRewardedAdBridge alloc] init];

    (__bridge_retained void*)instance;

	PAGRewardedRequest *request = [PAGRewardedRequest request];
	[PAGRewardedAd loadAdWithSlotID:[NSString stringWithUTF8String:slotID] request:request completionHandler:^(PAGRewardedAd * _Nullable rewardedAd, NSError * _Nullable error) {
		if (error) {
			NSLog(@"reward ad load fail : %@",error);
			onLoadFailed((int)error.code, [[error localizedDescription] UTF8String]);
			return;
		}

		rewardedAd.delegate = instance;
		instance.rewardedAd = rewardedAd;

		onLoad((__bridge void*)instance);
	}];
}

void PAGRewardedAd_SetInteractionListener(void* rewardedAdPtr,
										PAGRewardedAd_OnAdShowed onAdShowed,
										PAGRewardedAd_OnAdClicked onAdClicked,
										PAGRewardedAd_OnAdDismissed onAdDismissed,
										PAGRewardedAd_OnUserEarnedReward onUserEarnedReward,
										PAGRewardedAd_OnUserEarnedRewardFail onUserEarnedRewardFail) {
    PAGRewardedAdBridge* rewardedAdBridge = (__bridge PAGRewardedAdBridge*)rewardedAdPtr;
    rewardedAdBridge.onAdShowed = onAdShowed;
    rewardedAdBridge.onAdClicked = onAdClicked;
    rewardedAdBridge.onAdDismissed = onAdDismissed;
    rewardedAdBridge.onUserEarnedReward = onUserEarnedReward;
    rewardedAdBridge.onUserEarnedRewardFail = onUserEarnedRewardFail;
}

void PAGRewardedAd_Show(void* rewardedAdPtr) {
    PAGRewardedAdBridge* rewardedAdBridge = (__bridge PAGRewardedAdBridge*)rewardedAdPtr;
	if (rewardedAdBridge && rewardedAdBridge.rewardedAd)
	{
		[rewardedAdBridge.rewardedAd presentFromRootViewController:GetAppController().rootViewController];
	}
}

void PAGRewardedAd_Dispose(void* rewardedAdPtr) {
    (__bridge_transfer PAGRewardedAdBridge*)rewardedAdPtr;
}

#if defined (__cplusplus)
}
#endif
