using System.Collections.Generic;

namespace Liftoff.Vungle
{
#if UNITY_EDITOR
    using UnityEngine;
    using UnityEngine.Events;

    public class VungleSdk
    {
        public static UnityAction<bool, int, string> OnInitFinish;

        public static void Init(string appId)
        {
			OnInitFinish?.Invoke(true, 0, null);
        }
    }
#endif
}
