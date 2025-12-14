using System;
using System.Collections.Generic;
using UnityEngine;
using FrameWork.Tools;
using UnityEngine.Networking;
using System.Collections;
using Newtonsoft.Json;
using FrameWork.Kits.Save;



namespace Game.Managers
{
    public class AdConfigManager : MonoSingleton<AdConfigManager>
    {
        public class AdConfigJson
        {
            public bool AddEnergyReward = true;
            public bool ModifyNameReward = true;
            public bool Time30sReward = true;
            public bool ViewPuzzleReward = true;
            public bool HuarongStepReward = true;
            public bool AddCoinReward = true;
            public bool DoubleReward = true;
            public bool GameOpen = true;
            public bool StartBanner = true;
            public bool GameFailRewardInterstitial = true;
            public bool PuzzleWinInterstitial = true;
            public bool PuzzleTipsReward = true;
            public bool HuarongTimeReward = true;
            public bool NextLevelReward = true;
            public bool HuarongNextLevelReward = true;
            public bool PuzzleNextLevelReward = true;
            public bool PuzzleTime60sReward = true;
        }

        string url = "https://supernetai.oss-cn-shanghai.aliyuncs.com/Animal/config/ad_config.txt";

        public AdConfigJson config;

        // 广告配置缓存
        public const string AdConfigCache = "AdConfigCache";

        public override void _Start()
        {
            try
            {
                StartCoroutine(DownloadConfig());

                var data = SaveKit.Instance.Read(AdConfigCache, string.Empty);
                if (string.IsNullOrEmpty(data))
                {
                    config = new AdConfigJson();
                }
                else
                {
                    ParseData(data);
                }
            }
            catch (Exception e)
            {
                Debug.Log(e.StackTrace);
            }
        }
        
        IEnumerator DownloadConfig()
        {
            // 创建一个UnityWebRequest对象来下载数据
            UnityWebRequest request = UnityWebRequest.Get(url);

            // 发送请求并等待响应
            yield return request.SendWebRequest();

            // 检查是否有错误发生
            if (request.error != null)
            {
                Debug.LogError("There was an error downloading the text: " + request.error);
            }
            else
            {
                // 获取下载的文本数据
                string text = request.downloadHandler.text;
                ParseData(text);
                SaveKit.Instance.Save(AdConfigCache, text);
            }
        }

        public override void _Update()
        {
            
        }

        void ParseData(string str)
        {
            config = null;
            config = JsonConvert.DeserializeObject<AdConfigJson>(str);
        }
    }
}