using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FrameWork.Tools;

namespace FrameWork.Kits.Sdk
{
    public partial class SdkKit : Singleton<SdkKit>
    {
#if WEIXIN
        private void VibrateLongWeiXin()
        {
            var option = new WeChatWASM.VibrateLongOption();
            WeChatWASM.WX.VibrateLong(option);
        }

        private void VibrateShortWeiXin(VibrateType type)
        {
            var option = new WeChatWASM.VibrateShortOption();
            switch (type)
            {
                case VibrateType.Light:
                    option.type = "light";
                    break;
                case VibrateType.Medium:
                    option.type = "medium";
                    break;
                case VibrateType.Heavy:
                    option.type = "heavy";
                    break;
            }

            WeChatWASM.WX.VibrateShort(option);
        }

        private Rect GetSafeAreaWeiXin()
        {
            var info = WeChatWASM.WX.GetWindowInfo();
            if (info != null)
            {
                float left = (float)info.safeArea.left;
                float right = (float)info.safeArea.right;
                float bottom = (float)info.safeArea.bottom;
                float top = (float)info.safeArea.top;
                if (bottom > top)
                {
                    top = (float)info.safeArea.bottom;
                    bottom = (float)info.safeArea.top;
                }
                return new Rect(left, bottom, right - left, top - bottom);
            }
            else
            {
                return Screen.safeArea;
            }
        }

        private float GetScreenWidthWeiXin()
        {
            var info = WeChatWASM.WX.GetWindowInfo();
            if (info != null)
            {
                return (float)info.windowWidth;
            }
            else
            {
                return Screen.width;
            }
        }

        private float GetScreenHeightWeiXin()
        {
            var info = WeChatWASM.WX.GetWindowInfo();
            if (info != null)
            {
                return (float)info.windowHeight;
            }
            else
            {
                return Screen.height;
            }
        }
#endif
    }
}