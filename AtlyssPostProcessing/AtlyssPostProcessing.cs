using System.Collections;
using System.Runtime.CompilerServices;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using HarmonyLib;
using Mirror;
using Nessie.ATLYSS.EasySettings;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace Marioalexsan.AtlyssPostProcessing;

[HarmonyPatch]
static class PostProcessVolumeTracker
{
    public static HashSet<PostProcessVolume> Volumes { get; } = [];
    
    // This method is added by the preloader patcher
    [HarmonyPatch(typeof(PostProcessVolume), "Awake")]
    [HarmonyPrefix]
    private static void Register(PostProcessVolume __instance)
    {
        Volumes.Add(__instance);
    }
    
    // This method is added by the preloader patcher
    [HarmonyPatch(typeof(PostProcessVolume), "OnDestroy")]
    [HarmonyPrefix]
    private static void Unregister(PostProcessVolume __instance)
    {
        Volumes.Remove(__instance);
    }
}

public class AtlyssPostProcessing : MonoBehaviour
{
    public const string GUID = "Marioalexsan.AtlyssPostProcessing";
    public const string NAME = "AtlyssPostProcessing";
    public const string VERSION = "1.0.0";

    private readonly Harmony _harmony = new(GUID);
    private PostProcessResources? _resources;
    private AssetBundle? _resourcesBundle;
    private PostProcessLayer? _postProcess;
    
    public ConfigEntry<bool> PostProcessingEnabled { get; }

    public AtlyssPostProcessing()
    {
        PostProcessingEnabled = BepInExPlugin.Config.Bind(
            "General",
            "PostProcessingEnabled",
            true,
            "Whenever post processing effects are enabled or not.");
        PostProcessingEnabled.SettingChanged += UpdatePostProcessEnabled;
    }

    public void Awake()
    {
        _harmony.PatchAll();
        LoadPostProcessingResources();
        StartCoroutine(ApplyPostProcessLayer());
        
        if (Chainloader.PluginInfos.ContainsKey("EasySettings"))
            ConfigureEasySettings();
    }

    public void Update()
    {
        if (NetworkServer.active && Player._mainPlayer)
        {
            // Make sure any PostProcessVolumes that are local and aren't in the current scene are disabled
            // Only applies to the host, clients are always in the "same" local scene (probably(tm))
            var currentScene = Player._mainPlayer.gameObject.scene;

            foreach (var volume in PostProcessVolumeTracker.Volumes)
            {
                if (volume.isGlobal)
                    continue;
                
                var volumeScene = volume.gameObject.scene;
                bool newEnabled = currentScene == volumeScene;

                if (volume.enabled != newEnabled)
                {
                    BepInExPlugin.Logger.LogDebug($"{(newEnabled ? "Enabling" : "Disabling")} local volume in scene {volumeScene.name}.");
                    volume.enabled = newEnabled;
                }
            }
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    private void ConfigureEasySettings()
    {
        Settings.OnInitialized.AddListener(() =>
        {
            Settings.ModTab.AddHeader("Post Processing");
            Settings.ModTab.AddToggle("Enabled", PostProcessingEnabled);
        });
        Settings.OnApplySettings.AddListener(() =>
        {
            BepInExPlugin.Config.Save();
        });
    }

    private void LoadPostProcessingResources()
    {
        // Normally these would be bundled through the Editor in the game.
        // We don't have that though, so we need to load it here and initialize PostProcessingLayer using it.
        var bundlePath = Path.Join(Path.GetDirectoryName(BepInExPlugin.AssemblyPath), "postprocessing.bundle");
        using var stream = File.OpenRead(bundlePath);
        _resourcesBundle = AssetBundle.LoadFromStream(stream);
        _resources = _resourcesBundle.LoadAllAssets<PostProcessResources>().First();
        BepInExPlugin.Logger.LogInfo("Loaded bundle!");
    }

    private IEnumerator ApplyPostProcessLayer()
    {
        while (true)
        {
            if (!_postProcess && CameraFunction._current && CameraFunction._current._mainCamera != null)
            {
                BepInExPlugin.Logger.LogInfo("Adding post processing layer to camera...");
                _postProcess = CameraFunction._current._mainCamera.gameObject.AddComponent<PostProcessLayer>();
                _postProcess.volumeLayer = new LayerMask() { value = 1 << 31 };
                _postProcess.volumeTrigger = CameraFunction._current._mainCamera.transform;
                _postProcess.Init(_resources);
                UpdatePostProcessEnabled(this, EventArgs.Empty);
                BepInExPlugin.Logger.LogInfo("PostProcessLayer added!");
            }
            
            yield return new WaitForSeconds(1f);
        }
    }

    private void UpdatePostProcessEnabled(object obj, EventArgs e)
    {
        if (_postProcess != null)
        {
            _postProcess.enabled = PostProcessingEnabled.Value;
        }
    }
}