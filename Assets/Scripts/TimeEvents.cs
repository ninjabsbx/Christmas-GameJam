using System;
using UnityEngine;

public static class TimeEvents
{
    public static event Action<int> OnAdvanceTime;

    public static void AdvanceTime(int minutes) => OnAdvanceTime?.Invoke(minutes);
}
