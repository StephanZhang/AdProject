using System;
using System.Collections.Generic;
using UnityEngine;
using FrameWork.Tools;
using FrameWork.Kits.Save;
using Game.Constants;
using Game.Grid;
using Game.JsonConfigs;
using UnityEngine.Events;


public partial class PlayerManager : MonoSingleton<PlayerManager>
{

    // 每日广告领取体力次数
    private int dailyReqRewardedEnergyCount;

    // 每日广告领取华容道步数次数
    private int dailyReqRewardedHuaRongStepCount;

    // 每日广告领取华容道时间次数
    private int dailyReqRewardedHuaRongTimeCount;

    // 修改名称次数
    private int modifyNameCount;

    // 进入游戏次数
    private int enterGameCount;

    private void ReadAd()
    {
        dailyReqRewardedEnergyCount = SaveKit.Instance.Read(Constant.DailyReqRewardedEnergyCount, 0);
        dailyReqRewardedHuaRongStepCount = SaveKit.Instance.Read(Constant.DailyReqRewardedHuaRongStepCount, 0);
        dailyReqRewardedHuaRongTimeCount = SaveKit.Instance.Read(Constant.DailyReqRewardedHuaRongTimeCount, 0);
        modifyNameCount = SaveKit.Instance.Read(Constant.ModifyNameCount, 0);
        enterGameCount = SaveKit.Instance.Read(Constant.EnterGameCount, 0);

        IncrEnterGameCount(1);
    }

    private void ResetAd()
    {
        dailyReqRewardedEnergyCount = 0;
        dailyReqRewardedHuaRongStepCount = 0;
        dailyReqRewardedHuaRongTimeCount = 0;

        SaveKit.Instance.Save(Constant.DailyReqRewardedEnergyCount, 0);
        SaveKit.Instance.Save(Constant.DailyReqRewardedHuaRongStepCount, 0);
        SaveKit.Instance.Save(Constant.DailyReqRewardedHuaRongTimeCount, 0);
    }

    public void IncrDailyReqRewardedEnergyCount(int count)
    {
        dailyReqRewardedEnergyCount += count;
        SaveKit.Instance.Save(Constant.DailyReqRewardedEnergyCount, dailyReqRewardedEnergyCount);
    }

    public int GetDailyReqRewardedEnergyCount()
    {
        return dailyReqRewardedEnergyCount;
    }

    public void IncrDailyReqRewardedHuaRongStepCount(int count)
    {
        dailyReqRewardedHuaRongStepCount += count;
        SaveKit.Instance.Save(Constant.DailyReqRewardedHuaRongStepCount, dailyReqRewardedHuaRongStepCount);
    }

    public int GetDailyReqRewardedHuaRongStepCount()
    {
        return dailyReqRewardedHuaRongStepCount;
    }

    public void IncrDailyReqRewardedHuaRongTimeCount(int count)
    {
        dailyReqRewardedHuaRongTimeCount += count;
        SaveKit.Instance.Save(Constant.DailyReqRewardedHuaRongTimeCount, dailyReqRewardedHuaRongTimeCount);
    }

    public int GetDailyReqRewardedHuaRongTimeCount()
    {
        return dailyReqRewardedHuaRongTimeCount;
    }

    public void IncrModifyNameCount(int count)
    {
        modifyNameCount += count;
        SaveKit.Instance.Save(Constant.ModifyNameCount, modifyNameCount);
    }

    public int GetModifyNameCount()
    {
        return modifyNameCount;
    }

    public void IncrEnterGameCount(int count)
    {
        enterGameCount += count;
        SaveKit.Instance.Save(Constant.EnterGameCount, enterGameCount);
    }

    public int GetEnterGameCount()
    {
        return enterGameCount;
    }
}
