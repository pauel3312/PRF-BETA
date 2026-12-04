using System;
using BepInEx.Configuration;
using HarmonyLib;

namespace PRF;

/// <summary>
///     Fix class with config, all ConfigurableFix instances get automatically instantiated if enabled.
/// </summary>
public abstract class ConfigurableFix : HarmonyPatch
{
    private readonly ConfigEntry<bool> _enabled;
    
    /// <summary>
    ///     called when enabled changes
    /// </summary>
    protected Action<bool>? EnabledChanged;
    private Harmony? Harmony { get; }
    private bool IsPatched { get; set; }
    
    /// <summary>
    ///     if true, this is enabled by default
    /// </summary>
    protected virtual bool DefaultEnabled => true;
    
    /// <summary>
    ///     Fix description
    /// </summary>
    protected virtual string Description => $"If true, {GetType().Name} is enabled.";
    
    
    /// <summary>
    ///     Main constructor for ConfigurableFix class
    /// </summary>
    /// <param name="config"></param>
    protected ConfigurableFix(ConfigFile config)
    {
        var type = GetType().Name;
        // ReSharper disable twice VirtualMemberCallInConstructor
        _enabled = config.Bind("FIXES", type, DefaultEnabled, Description);
        Harmony ??= new Harmony($"{PluginInfo.PLUGIN_GUID}.{type}");
        _enabled.SettingChanged += OnEnabledChanged;
        if (_enabled.Value)
            ApplyPatches();
    }
    
    private void OnEnabledChanged(object sender, EventArgs e)
    {
        EnabledChanged?.Invoke(_enabled.Value);
        if (_enabled.Value)
            ApplyPatches();
        else
            RemovePatches();
    }
    
    private void ApplyPatches()
    {
        if (IsPatched)
            return;
        var type = GetType();
        PRF.Logger.LogDebug($"Patching {type.Name}...");
        Harmony!.CreateClassProcessor(type).Patch();
        PRF.Logger.LogDebug($"Patched {type.Name}!");
        
        IsPatched = true;
    }
    
    private void RemovePatches()
    {
        if (!IsPatched)
            return;
        
        Harmony!.UnpatchSelf();
        IsPatched = false;
    }
}