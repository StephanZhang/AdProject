//------------------------------------------------------------------------------
// Copyright (c) 2018-2019 Beijing Bytedance Technology Co., Ltd.
// All Right Reserved.
// Unauthorized copying of this file, via any medium is strictly prohibited.
// Proprietary and confidential.
//------------------------------------------------------------------------------

namespace ByteDance.Pangle
{
#if UNITY_EDITOR
    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.Events;

    /// <summary>
    /// The advertisement native object for android.
    /// </summary>
    public class PAGRewardedAd
    {
        public struct PAGRewardItem
        {
            public int RewardAmount;
            public string RewardName;
        };

        public UnityAction OnLoad;
		public UnityAction<int, string> OnLoadFailed;
		public UnityAction OnAdShowed;
		public UnityAction OnAdClicked;
		public UnityAction OnAdDismissed;
		public UnityAction<PAGRewardItem> OnUserEarnedReward;
		public UnityAction<int, string> OnUserEarnedRewardFail;

        /// <summary>
        /// Load the reward video Ad asynchronously and notice on listener.
        /// </summary>
        public void Load(string adSlot, bool callbackOnMainThread = true)
        {
        }

        public void Show(bool callbackOnMainThread = true)
        {
        }
    }
#endif
}
