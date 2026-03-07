using System;
using UnityEngine;
public static class CraneEvents
{
    public static event Action OnGrueChanged;

    public static void RaiseGrueChanged()
    {
        OnGrueChanged?.Invoke();
    }
}