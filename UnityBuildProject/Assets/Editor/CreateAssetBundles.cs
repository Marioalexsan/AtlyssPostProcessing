using UnityEditor;
using System.IO;

public class CreateAssetBundles
{
    [MenuItem("Assets/Build Bundles/PostProcessing")]
    static void BuildAllAssetBundles()
    {
        string assetBundleDirectory = "Assets/AssetBundles";
        if (!Directory.Exists(assetBundleDirectory))
            Directory.CreateDirectory(assetBundleDirectory);

        var assetNames = new string[] {
            "Packages/com.unity.postprocessing/PostProcessing/PostProcessResources.asset"
        };

        var build = new AssetBundleBuild[]
        {
            new() {
                assetBundleName = "postprocessing.bundle",
                assetNames = assetNames
            }
        };

        BuildPipeline.BuildAssetBundles(assetBundleDirectory,
                                        build,
                                        BuildAssetBundleOptions.None,
                                        BuildTarget.StandaloneWindows);
    }
}
