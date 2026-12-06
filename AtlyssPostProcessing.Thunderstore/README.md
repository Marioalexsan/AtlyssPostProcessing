# Unity Post Processing

This is a package that adds runtime support for [Unity's Post Processing Stack](https://github.com/Unity-Technologies/PostProcessing) in Atlyss.

You can look into [the official documentation](https://docs.unity3d.com/Packages/com.unity.postprocessing@3.0/manual/Quick-start.html) for how to use Post Processing with Unity.

If you use the Post Processing Stack in your maps or mods, you will also need to install this mod to provide the necessary dependencies and assets at runtime.
You don't need this as part of the build process itself (using Unity's package manager will work just fine there), but your project won't work in-game without this installed.

Post Processing is currently done on layer 31 for volumes, which is unused by the game itself. You will have to also use this layer as part of your projects while building.
You can set layer 31 in your build settings as "PostProcessing", then use that as part of volumes you create.
*Note: keep in mind that this is subject to change, and the processing could be moved to another layer in the future.*

## Local PostProcessVolumes

This mod disables PostProcessVolumes that are set as local if the player character is not in the same scene as the volume's game object.
This is to make sure that hosts and people playing in single player don't get affected by volumes that are in different scenes.

If you need a volume that applies in all scenes for some reason, make sure it's set as global.

## Toggling post processing on/off

If you have [EasySettings](https://thunderstore.io/c/atlyss/p/Nessie/EasySettings/) installed, you can toggle on/off post processing in-game by going to the "Mods" tab and toggling off the "Enabled" options in the "Post Processing" section.

If you don't have EasySettings, you can instead disable the post processing effect in the config file (`BepInEx/config/Marioalexsan.AtlyssPostProcessing.cfg`) by setting this option to false:
```toml
[General]
PostProcessingEnabled = false
```
