Avatar Protection System for VRChat

Instructions:

To use this asset, install the included DexProtectRC2.2.unitypackage file into your project. Any avatar you upload will have the protection applied, while the original avatar is preserved. Use the DexProtectOSC app to unlock the avatar in VRChat. You may need to hit the Reset Config button under Options -> OSC once after uploading to get the avatar to appear.

Access the UI by navigating to Tools -> Dextro -> Protection System.

Summary:

This is a Unity editor asset and VRChat OSC program intended to apply a mesh-based protection and asset/animator obfuscation to VRChat avatars with a fairly serious focus on security. Mesh assets will be heavily scrambled and made unrecognizable in a manner that can only be reversed with the OSC program and a key-file generated at upload. This unlocking process takes a few seconds every time the avatar is loaded into VRChat, during which the avatar will be invisible (to avoid blinding nearby users with an exploded mesh).

UI Breakdown:

Protect Uploads: If this box is checked, any uploaded avatar from the installed Unity project will have protection applied with the corresponding key-file placed in Documents/DexProtect/<avatar_id>.key. This is done to a copy on upload, and does not affect the original avatar in any way. Once uploaded, if you run the OSC program, the avatar is fully protected and ready to use.

Blendshape Intensity: This slider impacts how much your meshes will be additionally scrambled with Blend Shapes on top of the existing scrambling method. At 0, no additional scrambling is applied. At high values, mesh file size may become siginficantly larger.

Keyfile Folder Path: The file path to your keyfile storage directory. Defaults to Documents/DexProtect.

Parameter Space Used: Shows the total Parameter Space usage of the currently selected avatar plus 19 bits, to estimate and show if an avatar has enough space for the Protection System.

Write Defaults: The Write Defaults state of the avatar's FX animator layer. This determines what the Write Defaults state of added animation layers will be, and usually should match the Write Defaults state of all other states in the current FX layer. Mismatching this can cause issues with unlocking and may break animations on the protected avatar.

MMD Compatibility Mode: This will place two dummy layers in slots 1 and 2 to prevent MMD worlds from making the avatar invisible, and should automatically exclude/fix MMD Blendshape animations targeting face meshes named "Body".

Generate Quest Data: Checking this box will make your PC uploads generate a Quest Data file in the key folder that will be automatically read on a Quest upload to make that avatar unlock for standalone Quest users. The PC and Quest avatars must share the same Expression Parameters and Blueprint ID.

Use Fallback Avatar: Can be selected to specify a Fallback avatar that displays when Custom Animations aren't shown in the Safety settings. This is not related to the VRChat Fallback system, and the Fallback avatar will not have any Gestures or Visemes. Additionally, the Fallback is not protected by the System, so do not use any avatar that you wouldn't upload unprotected.

Add Parameter Exclusions: Allows you to specify a .txt file with comma-separated Parameter names, to exclude them from the Protection System renaming for use with OSC or other utilities that target parameters by name.

Add GameObject Exclusions:  Allows you to specify a .txt file with comma-separated GameObject names, to exclude them from the Protection System renaming for use with utilities that target parameters by name.

Prefix Renaming: This feature adds a text prefix to all renamed assets, which will appear everywhere if the bundle is extracted by any tools.