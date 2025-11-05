using System;
using UnityEngine;

public static class PowerUpEvents
{
    public static Action<PowerUpDefinition> OnPicked;
    public static void Raise(PowerUpDefinition def) { OnPicked?.Invoke(def); }   
}
