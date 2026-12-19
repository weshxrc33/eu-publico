// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[StaticAccessor("GetLightmapSettings()")]
[NativeHeader("Runtime/Graphics/LightmapSettings.h")]
public sealed class LightmapSettings : Object // TypeDefIndex: 42270
{

	// Properties
	public static LightmapData[] lightmaps { get; set; }
	public static LightmapsMode lightmapsMode { get; set; }
	public static LightProbes lightProbes { get; set; }
	public static LightmapFallbackColor customFallbackColor { get; set; }
	[Obsolete("Use lightmapsMode instead.", false)]
	public static LightmapsModeLegacy lightmapsModeLegacy { get; set; }
	[Obsolete("Use QualitySettings.desiredColorSpace instead.", false)]
	public static ColorSpace bakedColorSpace { get; set; }

	// Methods

	// RVA: 0x8D54AD0 Offset: 0x8D54AD0 VA: 0x8D54AD0
	private void .ctor() { }

	[FreeFunction]
	// RVA: 0x8D54B58 Offset: 0x8D54B58 VA: 0x8D54B58
	public static LightmapData[] get_lightmaps() { }

	[FreeFunction(ThrowsException = true)]
	// RVA: 0x8D54B98 Offset: 0x8D54B98 VA: 0x8D54B98
	public static void set_lightmaps(LightmapData[] value) { }

	// RVA: 0x8D54BE8 Offset: 0x8D54BE8 VA: 0x8D54BE8
	public static LightmapsMode get_lightmapsMode() { }

	[FreeFunction(ThrowsException = true)]
	// RVA: 0x8D54C28 Offset: 0x8D54C28 VA: 0x8D54C28
	public static void set_lightmapsMode(LightmapsMode value) { }

	// RVA: 0x8D54C78 Offset: 0x8D54C78 VA: 0x8D54C78
	public static LightProbes get_lightProbes() { }

	[FreeFunction]
	[NativeName("SetLightProbes")]
	// RVA: 0x8D54CB8 Offset: 0x8D54CB8 VA: 0x8D54CB8
	public static void set_lightProbes(LightProbes value) { }

	// RVA: 0x8D54D08 Offset: 0x8D54D08 VA: 0x8D54D08
	public static LightmapFallbackColor get_customFallbackColor() { }

	// RVA: 0x8D54D48 Offset: 0x8D54D48 VA: 0x8D54D48
	public static void set_customFallbackColor(LightmapFallbackColor value) { }

	[NativeName("ResetAndAwakeFromLoad")]
	// RVA: 0x8D54D98 Offset: 0x8D54D98 VA: 0x8D54D98
	internal static void Reset() { }

	// RVA: 0x8D54DD8 Offset: 0x8D54DD8 VA: 0x8D54DD8
	public static LightmapsModeLegacy get_lightmapsModeLegacy() { }

	// RVA: 0x8D54DE0 Offset: 0x8D54DE0 VA: 0x8D54DE0
	public static void set_lightmapsModeLegacy(LightmapsModeLegacy value) { }

	// RVA: 0x8D54DE4 Offset: 0x8D54DE4 VA: 0x8D54DE4
	public static ColorSpace get_bakedColorSpace() { }

	// RVA: 0x8D54E64 Offset: 0x8D54E64 VA: 0x8D54E64
	public static void set_bakedColorSpace(ColorSpace value) { }
}
