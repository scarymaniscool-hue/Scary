The new "Scramble Textures/UVs" option is new to DexProtect, and for some avatar setups may require some extra configuration in order to get everything right. The system makes its best effort to automatically decide which of your textures can be protected and which UV channels they use by looking at shader properties, but it sometimes doesn't get all of these right and that's when you might have to use the "Configure UV Channels..." option. Drag the avatar you want to protect into the "Avatar to Configure" slot and it will make a list of all your materials and each of their textures. Each texture has a dropdown option for UV channels:

#### UV Options:

None - This texture does not sample from a UV map, so it won't be protected. This is applied automatically to any texture whose name contains one of the following: Matcap, Cubemap, Gradient, Ramp, ColorAdjust, LUT, DFG, Noise, Sphere. It's also set to None if it is otherwise not a Texture 2D (Flipbooks, etc.), or uses any UV scale or offset. You can set this option manually yourself, to prevent scrambling any texture that should not use a UV map but is not included in the above cases.

UV0 - The most common UV map, used by most avatar textures. These textures will be protected normally using a scrambled UV generated based on the input mesh's UV0. You can set this option for any texture that was excluded based on the above cases to include it in protection.

UV1/UV2/UV3 - Alternate UV maps, often assigned by a property in some shaders. These are automatically detected for lilToon and Poiyomi, but other shaders might need manual assignment to get the correct UV map selected. These textures will also be protected according to a scrambled UV based on the input UV.

RGBA Split - This is a special case with Poiyomi (and maybe some other shaders) where a texture that packs multiple maps together in the red, green, blue, and alpha channels might reference a different UV map in each of those channels. When it is enabled, it will give you the option to select None or UV0/1/2/3 for each color channel independently. The output texture should be protected accordingly for each channel.

#### Excluding a Material

In some cases, a material might not have a valid combination of UV options that make it both protected and look correct. This can happen with specific cases like flipbook textures, some decal setups, directionally-patterned detail normal maps, or Poiyomi's "Distorted UV" option. In this case, you can click the "Exclude Material" option to force all of that material's textures to use None, which prevents scrambling UVs and will pass the unmodified textures through to the uploaded avatar.