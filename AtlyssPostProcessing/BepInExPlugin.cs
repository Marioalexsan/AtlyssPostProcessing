using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using UnityEngine;

namespace Marioalexsan.AtlyssPostProcessing;

[BepInPlugin(AtlyssPostProcessing.GUID, AtlyssPostProcessing.NAME, AtlyssPostProcessing.VERSION)]
[BepInDependency("EasySettings", BepInDependency.DependencyFlags.SoftDependency)]
public class BepInExPlugin : BaseUnityPlugin
{
    public new static ManualLogSource Logger { get; private set; } = null!;
    public new static ConfigFile Config { get; private set; } = null!;
    public static string AssemblyPath { get; private set; } = "";
    
    private void Awake()
    {
        Logger = base.Logger;
        Config = base.Config;
        AssemblyPath = this.Info.Location;
        DontDestroyOnLoad(new GameObject(AtlyssPostProcessing.GUID, typeof(AtlyssPostProcessing))
        {
            hideFlags = HideFlags.HideAndDontSave
        });
    }
}