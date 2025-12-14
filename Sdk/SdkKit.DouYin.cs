using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FrameWork.Tools;
using System;
using UnityEngine.Events;

namespace FrameWork.Kits.Sdk
{
    public partial class SdkKit : Singleton<SdkKit>
    {
#if DOUYIN
        private void InitSdkDouYin()
        {
            TTSDK.TT.InitSDK((code, env) =>
            {
                InitSdkDouYin?.Invoke(Sdk_Douyin, true);
            });
        }

        private void VibrateLongDouYin()
        {
            long[] pattern = { 3000 };
            TTSDK.TT.Vibrate(pattern);
        }

        private void VibrateShortDouYin(VibrateType type)
        {
            long[] pattern = { 100 };
            switch (type)
            {
                case VibrateType.Light:
                    pattern[0] = 10;
                    break;
                case VibrateType.Medium:
                    pattern[0] = 100;
                    break;
                case VibrateType.Heavy:
                    pattern[0] = 1000;
                    break;
            }
            TTSDK.TT.Vibrate(pattern);
        }

        private Rect GetSafeAreaDouYin()
        {
            var info = TTSDK.TT.GetSystemInfo();
            if (info != null)
            {
                float left = info.safeArea.left;
                float right = info.safeArea.right;
                float bottom = info.safeArea.bottom;
                float top = info.safeArea.top;
                if (bottom > top)
                {
                    top = info.safeArea.bottom;
                    bottom = info.safeArea.top;
                }
                return new Rect(left, bottom, right - left, top - bottom);
            }
            else
            {
                return Screen.safeArea;
            }
        }

        private float GetScreenWidthDouYin()
        {
            var info = TTSDK.TT.GetSystemInfo();
            if (info != null)
            {
                return info.screenWidth;
            }
            else
            {
                return Screen.width;
            }
        }

        private float GetScreenHeightDouYin()
        {
            var info = TTSDK.TT.GetSystemInfo();
            if (info != null)
            {
                return info.screenHeight;
            }
            else
            {
                return Screen.height;
            }
        }

        private void GoToSideBarDouYin(UnityAction<bool> callback)
        {
            var data = new TTSDK.UNBridgeLib.LitJson.JsonData
            {
                ["scene"] = "sidebar",
                //["activityId"] = "11111111",
            };
            TTSDK.TT.NavigateToScene(data, () =>
            {
                Debug.Log("navigate to scene success");
                callback?.Invoke(true);
            }, () =>
            {
                Debug.Log("navigate to scene complete");
            }, (errCode, errMsg) =>
            {
                callback?.Invoke(false);
                Debug.Log($"navigate to scene error, errCode:{errCode}, errMsg:{errMsg}");
            });
        }
#endif
    }
}
