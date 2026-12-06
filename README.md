# Atlyss Post Processing

Provides [Post Processing](https://github.com/Unity-Technologies/PostProcessing) with some extra stuff on top.

See the [Thunderstore readme](AtlyssPostProcessing.Thunderstore/README.md) for more details.

# Building

You will need to have `Unity 2022.3.62f3` and [Thunderstore CLI](https://www.nuget.org/packages/tcli) installed beforehand.

To build the entire project:
- Open and build the Unity project under `UnityBuildProject` using Unity 2022.3.62f3 into `UnityBuildProject/Builds/`.
  There should be a `UnityBuildProject/Builds/build_Data/Managed/Unity.Postprocessing.Runtime.dll` assembly if it works.
- In the same project, go to `Assets => Build Bundles => PostProcessing` to create the asset bundle for the plugin.
  There should be a `UnityBuildProject/Assets/AssetBundles/postprocessing.bundle` bundle if it works.
- Build the .NET solution. You should have the resulting Thunderstore package in `_ThunderstorePublish/AtlyssPostProcessing`
  if it works as expected.

# License

LGPL3 for the wrapper plugins, see <https://github.com/Unity-Technologies/PostProcessing/blob/v2/LICENSE.md> for Post Processing.