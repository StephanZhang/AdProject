using System.Collections.Generic;

namespace ByteDance.Pangle
{
#if UNITY_EDITOR
    using UnityEngine;
    using UnityEngine.Events;

    public class PAGSdk
    {
        public static UnityAction<bool, int, string> OnInitFinish;

        public static void Init(PAGConfig config)
        {
			OnInitFinish?.Invoke(true, 0, null);
        }
    }
#endif
}
