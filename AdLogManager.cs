using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;
using System;
using FrameWork.Tools;

[System.Serializable]
public class AdLogData
{
    public string ad_request_id;  // 每次广告唯一 ID
    public string event_type;     // 事件名 (bid_start, load_success...)
    public string ad_type;        // 广告类型 (interstitial / rewarded / banner)
    public string placement_id;   // 位置 ID
    public string user_id;        // 玩家唯一 ID
    public long timestamp;        // 毫秒级时间戳
    public string extra;          // 可放错误信息等
}

[System.Serializable]
public class LogWrapper
{
    public AdLogData log_data;
}


public class AdLogManager : MonoSingleton<AdLogManager>
{
    private const string LOG_URL = "https://cs.dingyougames.com/api/client/log";

    public string CreateRequestId()
    {
        return System.Guid.NewGuid().ToString();
    }

    public void SendAdEvent(
        string requestId,
        string eventType,
        string adType,
        string placementId,
        string extra = ""
    )
    {
        AdLogData data = new AdLogData()
        {
            ad_request_id = requestId,
            event_type = eventType,
            ad_type = adType,
            placement_id = placementId,
            user_id = PlayerId.GetPlayerId(),
            timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            extra = extra
        };

        LogWrapper wrapper = new LogWrapper() { log_data = data };
        string json = JsonUtility.ToJson(wrapper);

        Debug.Log("上传广告日志：" + json);

        StartCoroutine(Post(json));
    }

    private IEnumerator Post(string json)
    {
        UnityWebRequest req = new UnityWebRequest(LOG_URL, "POST");
        req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");

        yield return req.SendWebRequest();

        Debug.Log("<-- 后端返回：" + req.downloadHandler.text);
    }

    public override void _Start()
    {
        throw new NotImplementedException();
    }

    public override void _Update()
    {
        throw new NotImplementedException();
    }
}

