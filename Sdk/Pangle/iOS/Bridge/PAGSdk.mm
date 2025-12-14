#import <PAGAdSDK/PAGAdSDK.h>

static const char* PAGSdk_AutonomousStringCopy(const char* string);

static const char* PAGSdk_AutonomousStringCopy(const char* string)
{
    if (string == NULL) {
        return NULL;
    }
    
    char* res = (char*)malloc(strlen(string) + 1);
    strcpy(res, string);
    return res;
}

typedef void(*PAGSdk_OnInitFinish)(bool success, int code, const char* message); 

#if defined (__cplusplus)
extern "C" {
#endif

void PAGSdk_Init(const char * appID, PAGSdk_OnInitFinish onInitFinish)
{
    PAGConfig *config = [PAGConfig shareConfig];
    config.appID = [NSString stringWithUTF8String:appID];
    //If you need to display open ads, you should set the app logo image
//    config.appLogoImage = [UIImage imageNamed:@"AppIcon"];
    config.debugLog = NO;
    [PAGSdk startWithConfig:config completionHandler:^(BOOL success, NSError * _Nonnull error) {
        if (success) {
            //load ad data
			onInitFinish((bool)success, 0, NULL);
        }
		else
		{
			onInitFinish((bool)success, (int)error.code, [[error localizedDescription] UTF8String]);
		}
    }];
}

#if defined (__cplusplus)
}
#endif
