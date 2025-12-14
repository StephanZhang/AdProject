//------------------------------------------------------------------------------
// Copyright (c) 2018-2019 Beijing Bytedance Technology Co., Ltd.
// All Right Reserved.
// Unauthorized copying of this file, via any medium is strictly prohibited.
// Proprietary and confidential.
//------------------------------------------------------------------------------

namespace Liftoff.Vungle
{
#if UNITY_EDITOR
    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.Events;

    /// <summary>
    /// The advertisement native object for android.
    /// </summary>
    public class VungleRewardedAd
    {
        public UnityAction OnAdClicked;
        public UnityAction OnAdEnd;
        public UnityAction<int, string> OnAdFailedToLoad;
        public UnityAction<int, string> OnAdFailedToPlay;
        public UnityAction OnAdImpression;
        public UnityAction OnAdLeftApplication;
        public UnityAction OnAdLoaded;
        public UnityAction OnAdStart;
        public UnityAction OnAdRewarded;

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
