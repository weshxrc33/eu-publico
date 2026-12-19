// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Rendering
public class SupportedRenderingFeatures // TypeDefIndex: 42782
{

	// Fields
	private static SupportedRenderingFeatures s_Active; // 0x0
	[DebuggerBrowsable]
	[CompilerGenerated]
	private SupportedRenderingFeatures.ReflectionProbeModes <reflectionProbeModes>k__BackingField; // 0x10
	[CompilerGenerated]
	[DebuggerBrowsable]
	private SupportedRenderingFeatures.LightmapMixedBakeModes <defaultMixedLightingModes>k__BackingField; // 0x14
	[DebuggerBrowsable]
	[CompilerGenerated]
	private SupportedRenderingFeatures.LightmapMixedBakeModes <mixedLightingModes>k__BackingField; // 0x18
	[DebuggerBrowsable]
	[CompilerGenerated]
	private LightmapBakeType <lightmapBakeTypes>k__BackingField; // 0x1C
	[DebuggerBrowsable]
	[CompilerGenerated]
	private LightmapsMode <lightmapsModes>k__BackingField; // 0x20
	[DebuggerBrowsable]
	[CompilerGenerated]
	private bool <enlightenLightmapper>k__BackingField; // 0x24
	[CompilerGenerated]
	[DebuggerBrowsable]
	private bool <enlighten>k__BackingField; // 0x25
	[DebuggerBrowsable]
	[CompilerGenerated]
	private bool <lightProbeProxyVolumes>k__BackingField; // 0x26
	[CompilerGenerated]
	[DebuggerBrowsable]
	private bool <motionVectors>k__BackingField; // 0x27
	[CompilerGenerated]
	[DebuggerBrowsable]
	private bool <receiveShadows>k__BackingField; // 0x28
	[DebuggerBrowsable]
	[CompilerGenerated]
	private bool <reflectionProbes>k__BackingField; // 0x29
	[DebuggerBrowsable]
	[CompilerGenerated]
	private bool <reflectionProbesBlendDistance>k__BackingField; // 0x2A
	[DebuggerBrowsable]
	[CompilerGenerated]
	private bool <rendererPriority>k__BackingField; // 0x2B
	[CompilerGenerated]
	[DebuggerBrowsable]
	private bool <rendersUIOverlay>k__BackingField; // 0x2C
	[DebuggerBrowsable]
	[CompilerGenerated]
	private bool <overridesEnvironmentLighting>k__BackingField; // 0x2D
	[DebuggerBrowsable]
	[CompilerGenerated]
	private bool <overridesFog>k__BackingField; // 0x2E
	[CompilerGenerated]
	[DebuggerBrowsable]
	private bool <overridesRealtimeReflectionProbes>k__BackingField; // 0x2F
	[DebuggerBrowsable]
	[CompilerGenerated]
	private bool <overridesOtherLightingSettings>k__BackingField; // 0x30
	[DebuggerBrowsable]
	[CompilerGenerated]
	private bool <editableMaterialRenderQueue>k__BackingField; // 0x31
	[CompilerGenerated]
	[DebuggerBrowsable]
	private bool <overridesLODBias>k__BackingField; // 0x32
	[CompilerGenerated]
	[DebuggerBrowsable]
	private bool <overridesMaximumLODLevel>k__BackingField; // 0x33
	[DebuggerBrowsable]
	[CompilerGenerated]
	private bool <overridesEnableLODCrossFade>k__BackingField; // 0x34
	[CompilerGenerated]
	[DebuggerBrowsable]
	private bool <rendererProbes>k__BackingField; // 0x35
	[DebuggerBrowsable]
	[CompilerGenerated]
	private bool <particleSystemInstancing>k__BackingField; // 0x36
	[CompilerGenerated]
	[DebuggerBrowsable]
	private bool <autoAmbientProbeBaking>k__BackingField; // 0x37
	[CompilerGenerated]
	[DebuggerBrowsable]
	private bool <autoDefaultReflectionProbeBaking>k__BackingField; // 0x38
	[CompilerGenerated]
	[DebuggerBrowsable]
	private bool <overridesShadowmask>k__BackingField; // 0x39
	[CompilerGenerated]
	[DebuggerBrowsable]
	private bool <overridesLightProbeSystem>k__BackingField; // 0x3A
	[CompilerGenerated]
	[DebuggerBrowsable]
	private bool <supportsHDR>k__BackingField; // 0x3B
	[DebuggerBrowsable]
	[CompilerGenerated]
	private string <overridesLightProbeSystemWarningMessage>k__BackingField; // 0x40

	// Properties
	public static SupportedRenderingFeatures active { get; set; }
	public SupportedRenderingFeatures.LightmapMixedBakeModes defaultMixedLightingModes { get; }
	public SupportedRenderingFeatures.LightmapMixedBakeModes mixedLightingModes { get; }
	public LightmapBakeType lightmapBakeTypes { get; }
	public LightmapsMode lightmapsModes { get; }
	[Obsolete("Bake with the Progressive Lightmapper. The backend that uses Enlighten to bake is deprecated.", false)]
	public bool enlightenLightmapper { get; }
	public bool enlighten { get; }
	public bool rendersUIOverlay { get; }
	public bool autoAmbientProbeBaking { get; }
	public bool autoDefaultReflectionProbeBaking { get; }
	public bool overridesLightProbeSystem { get; }

	// Methods

	// RVA: 0x8DC0FB0 Offset: 0x8DC0FB0 VA: 0x8DC0FB0
	public static SupportedRenderingFeatures get_active() { }

	// RVA: 0x8DC00A4 Offset: 0x8DC00A4 VA: 0x8DC00A4
	public static void set_active(SupportedRenderingFeatures value) { }

	[CompilerGenerated]
	// RVA: 0x8DC1114 Offset: 0x8DC1114 VA: 0x8DC1114
	public SupportedRenderingFeatures.LightmapMixedBakeModes get_defaultMixedLightingModes() { }

	[CompilerGenerated]
	// RVA: 0x8DC111C Offset: 0x8DC111C VA: 0x8DC111C
	public SupportedRenderingFeatures.LightmapMixedBakeModes get_mixedLightingModes() { }

	[CompilerGenerated]
	// RVA: 0x8DC1124 Offset: 0x8DC1124 VA: 0x8DC1124
	public LightmapBakeType get_lightmapBakeTypes() { }

	[CompilerGenerated]
	// RVA: 0x8DC112C Offset: 0x8DC112C VA: 0x8DC112C
	public LightmapsMode get_lightmapsModes() { }

	[CompilerGenerated]
	// RVA: 0x8DC1134 Offset: 0x8DC1134 VA: 0x8DC1134
	public bool get_enlightenLightmapper() { }

	[CompilerGenerated]
	// RVA: 0x8DC113C Offset: 0x8DC113C VA: 0x8DC113C
	public bool get_enlighten() { }

	[CompilerGenerated]
	// RVA: 0x8DC1144 Offset: 0x8DC1144 VA: 0x8DC1144
	public bool get_rendersUIOverlay() { }

	[CompilerGenerated]
	// RVA: 0x8DC114C Offset: 0x8DC114C VA: 0x8DC114C
	public bool get_autoAmbientProbeBaking() { }

	[CompilerGenerated]
	// RVA: 0x8DC1154 Offset: 0x8DC1154 VA: 0x8DC1154
	public bool get_autoDefaultReflectionProbeBaking() { }

	[CompilerGenerated]
	// RVA: 0x8DC115C Offset: 0x8DC115C VA: 0x8DC115C
	public bool get_overridesLightProbeSystem() { }

	[RequiredByNativeCode]
	// RVA: 0x8DC1164 Offset: 0x8DC1164 VA: 0x8DC1164
	internal static void FallbackMixedLightingModeByRef(IntPtr fallbackModePtr) { }

	// RVA: 0x8DC13A0 Offset: 0x8DC13A0 VA: 0x8DC13A0
	internal static bool IsMixedLightingModeSupported(MixedLightingMode mixedMode) { }

	[RequiredByNativeCode]
	// RVA: 0x8DC1418 Offset: 0x8DC1418 VA: 0x8DC1418
	internal static void IsMixedLightingModeSupportedByRef(MixedLightingMode mixedMode, IntPtr isSupportedPtr) { }

	// RVA: 0x8DC15C8 Offset: 0x8DC15C8 VA: 0x8DC15C8
	internal static bool IsLightmapBakeTypeSupported(LightmapBakeType bakeType) { }

	[RequiredByNativeCode]
	// RVA: 0x8DC1640 Offset: 0x8DC1640 VA: 0x8DC1640
	internal static void IsLightmapBakeTypeSupportedByRef(LightmapBakeType bakeType, IntPtr isSupportedPtr) { }

	[RequiredByNativeCode]
	// RVA: 0x8DC17F8 Offset: 0x8DC17F8 VA: 0x8DC17F8
	internal static void IsLightmapsModeSupportedByRef(LightmapsMode mode, IntPtr isSupportedPtr) { }

	[RequiredByNativeCode]
	// RVA: 0x8DC1884 Offset: 0x8DC1884 VA: 0x8DC1884
	internal static void IsLightmapperSupportedByRef(int lightmapper, IntPtr isSupportedPtr) { }

	[RequiredByNativeCode]
	// RVA: 0x8DC1924 Offset: 0x8DC1924 VA: 0x8DC1924
	internal static void IsUIOverlayRenderedBySRP(IntPtr isSupportedPtr) { }

	[RequiredByNativeCode]
	// RVA: 0x8DC19C8 Offset: 0x8DC19C8 VA: 0x8DC19C8
	internal static void IsAutoAmbientProbeBakingSupported(IntPtr isSupportedPtr) { }

	[RequiredByNativeCode]
	// RVA: 0x8DC1A6C Offset: 0x8DC1A6C VA: 0x8DC1A6C
	internal static void IsAutoDefaultReflectionProbeBakingSupported(IntPtr isSupportedPtr) { }

	[RequiredByNativeCode]
	// RVA: 0x8DC1B10 Offset: 0x8DC1B10 VA: 0x8DC1B10
	internal static void OverridesLightProbeSystem(IntPtr overridesPtr) { }

	[RequiredByNativeCode]
	// RVA: 0x8DC1BB4 Offset: 0x8DC1BB4 VA: 0x8DC1BB4
	internal static void FallbackLightmapperByRef(IntPtr lightmapperPtr) { }

	// RVA: 0x8DC0008 Offset: 0x8DC0008 VA: 0x8DC0008
	public void .ctor() { }

	// RVA: 0x8DC1BD4 Offset: 0x8DC1BD4 VA: 0x8DC1BD4
	private static void .cctor() { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[Flags]
public enum ReflectionProbeModes // TypeDefIndex: 42780
{

	// Fields
	public int value__; // 0x0
	public const SupportedRenderingFeatures.ReflectionProbeModes None = 0;
	public const SupportedRenderingFeatures.ReflectionProbeModes Rotation = 1;
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[Flags]
public enum LightmapMixedBakeModes // TypeDefIndex: 42781
{

	// Fields
	public int value__; // 0x0
	public const SupportedRenderingFeatures.LightmapMixedBakeModes None = 0;
	public const SupportedRenderingFeatures.LightmapMixedBakeModes IndirectOnly = 1;
	public const SupportedRenderingFeatures.LightmapMixedBakeModes Subtractive = 2;
	public const SupportedRenderingFeatures.LightmapMixedBakeModes Shadowmask = 4;
}
