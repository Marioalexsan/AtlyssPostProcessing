using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MethodAttributes = Mono.Cecil.MethodAttributes;

namespace Marioalexsan.AtlyssPostProcessing.Preloader;

public static class AtlyssPostProcessingPreloader
{
    private static ManualLogSource Logger = BepInEx.Logging.Logger.CreateLogSource("AtlyssPostProcessingPreloader");
    
    public const string UnityPostprocessingRuntimeAssembly = "Unity.Postprocessing.Runtime";
    public const string UnityPostprocessingRuntimeDLL = $"{UnityPostprocessingRuntimeAssembly}.dll";

    static AtlyssPostProcessingPreloader()
    {
        var postProcessPath = FindPostProcessPath();
        if (postProcessPath != null)
            Paths.DllSearchPaths = [.. Paths.DllSearchPaths.Append(postProcessPath)];
    }

    public static IEnumerable<string> TargetDLLs => []; // Required, even if empty
    
    public static void Patch(AssemblyDefinition assembly) { }  // Required, even if empty

    public static void Finish()
    {
        if (AppDomain.CurrentDomain.GetAssemblies()
            .Any(x => x.GetName().Name == UnityPostprocessingRuntimeAssembly))
        {
            Logger.LogWarning($"Coudln't patch post process assembly since it's already loaded!");
            return;
        }
        
        var postProcessPath = FindPostProcessPath();

        if (postProcessPath == null)
        {
            Logger.LogWarning($"Couldn't find post process assembly for patching!");
        }
        else
        {
            using var memoryStream = new MemoryStream();
            
            using var assembly = AssemblyDefinition.ReadAssembly(postProcessPath);
            PatchUnityPostprocessing(assembly);
            assembly.Write(memoryStream);

            Assembly.Load(memoryStream.ToArray());
            Logger.LogInfo($"Loaded patched Post Processing assembly.");
        }
    }
    
    private static string? FindPostProcessPath()
    {
        foreach (var directory in Directory.GetDirectories(Paths.PluginPath))
        {
            var assPath = Path.Join(directory, UnityPostprocessingRuntimeDLL);
            if (File.Exists(assPath))
            {
                return assPath;
            }
        }
        return null;
    }

    private static void PatchUnityPostprocessing(AssemblyDefinition assembly)
    {
        TryAddAwake(assembly, "UnityEngine.Rendering.PostProcessing.PostProcessVolume");
        TryAddOnDestroy(assembly, "UnityEngine.Rendering.PostProcessing.PostProcessVolume");
    }

    private static void TryAddAwake(AssemblyDefinition assembly, string type)
        => TryAddEventMethod(assembly, type, "Awake");

    private static void TryAddOnDestroy(AssemblyDefinition assembly, string type)
        => TryAddEventMethod(assembly, type, "OnDestroy");

    private static void TryAddEventMethod(AssemblyDefinition assembly, string type, string eventName)
    {
        var theType = assembly.MainModule.GetType(type);
        if (theType.Methods.FirstOrDefault(x => x.Name == eventName) == null)
        {
            var eventMethod = new MethodDefinition(
                eventName,
                MethodAttributes.Private,
                assembly.MainModule.TypeSystem.Void);
            eventMethod.Body.Instructions.Add(Instruction.Create(OpCodes.Ret));
            theType.Methods.Add(eventMethod);
        }
    }
}