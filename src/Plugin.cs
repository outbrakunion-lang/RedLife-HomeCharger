using System;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using UnityEngine;

namespace RedLifeHomeCharger;

[BepInPlugin("local.redlife.homecharger", "Red Life Home Charger", "0.3.0")]
public sealed class Plugin : BasePlugin
{
    internal static ManualLogSource ModLog;
    private FixedCharger fixedCharger;

    public override void Load()
    {
        ModLog = Log;
        fixedCharger = AddComponent<FixedCharger>();
        Log.LogInfo("Home Charger 0.3.0 loaded. Charger position is fixed.");
    }

    public override bool Unload()
    {
        if (fixedCharger)
        {
            fixedCharger.enabled = false;
            fixedCharger.RemoveOwnedObject();
            UnityEngine.Object.Destroy(fixedCharger);
        }
        return true;
    }
}

public sealed class FixedCharger : MonoBehaviour
{
    // Position selected by the player and saved by version 0.2.0 on 2026-12-15.
    private static readonly Vector3 Position = new(1011.34424f, 171.49365f, -360.1697f);
    private static readonly Quaternion Rotation = Quaternion.Euler(0f, 90.44331f, 0f);
    private const string ChargerName = "RedLifeHomeCharger.FixedCharger";
    private BatteryCharger charger;
    private float nextScan;
    private bool warnedNoSource;

    public FixedCharger(IntPtr pointer) : base(pointer) { }

    private static BatteryCharger FindSource()
    {
        var all = UnityEngine.Object.FindObjectsByType<BatteryCharger>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        foreach (var item in all)
            if (item && item.gameObject.name == "BATTERY_CHARGER") return item;
        return null;
    }

    private void TryCreate()
    {
        var source = FindSource();
        if (!source)
        {
            if (!warnedNoSource) Plugin.ModLog.LogWarning("Waiting for the game's original BATTERY_CHARGER.");
            warnedNoSource = true;
            return;
        }
        warnedNoSource = false;

        GameObject copy = null;
        try
        {
            copy = UnityEngine.Object.Instantiate(source.gameObject, Position, Rotation);
            copy.name = ChargerName;
            copy.isStatic = false;
            var native = copy.GetComponent<BatteryCharger>();
            var collider = copy.GetComponent<Collider>();
            if (!native || !collider)
                throw new InvalidOperationException("Cloned charger lacks BatteryCharger or Collider.");

            // The original charger points to a separate stool. Keep the cloned
            // instance independent of that remote object.
            native.stand = collider;
            var body = copy.GetComponent<Rigidbody>();
            if (body) UnityEngine.Object.Destroy(body);
            charger = native;
            copy = null;
            Plugin.ModLog.LogInfo("Fixed native BatteryCharger created at " + Position);
        }
        catch (Exception ex)
        {
            if (copy) UnityEngine.Object.Destroy(copy);
            Plugin.ModLog.LogError("Could not create fixed charger: " + ex);
        }
    }

    private void Update()
    {
        if (charger || Time.unscaledTime < nextScan) return;
        nextScan = Time.unscaledTime + 3f;
        try { TryCreate(); }
        catch (Exception ex) { Plugin.ModLog.LogError("Fixed charger scan failed: " + ex); }
    }

    public void RemoveOwnedObject()
    {
        if (charger) UnityEngine.Object.Destroy(charger.gameObject);
        charger = null;
    }

    private void OnDisable() => RemoveOwnedObject();
    private void OnDestroy() => RemoveOwnedObject();
}
