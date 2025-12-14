#import <VungleAdsSDK/VungleAdsSDK-Swift.h>

static const char* VungleSdk_AutonomousStringCopy(const char* string);

static const char* VungleSdk_AutonomousStringCopy(const char* string)
{
    if (string == NULL) {
        return NULL;
    }
    
    char* res = (char*)malloc(strlen(string) + 1);
    strcpy(res, string);
    return res;
}

typedef void(*VungleSdk_OnInitFinish)(bool success, int code, const char* message); 

#if defined (__cplusplus)
extern "C" {
#endif

void VungleSdk_Init(const char * appID, VungleSdk_OnInitFinish onInitFinish)
{
	[VungleAds initWithAppId:[NSString stringWithUTF8String:appID] completion:^(NSError * _Nullable error) {
		if (error) {
			//NSLog(@"Error initializing SDK");
			onInitFinish(false, (int)error.code, [[error localizedDescription] UTF8String]);
		} else {
			//NSLog(@"Init is complete");
			onInitFinish(true, 0, NULL);
		}
	}];
}

#if defined (__cplusplus)
}
#endif
