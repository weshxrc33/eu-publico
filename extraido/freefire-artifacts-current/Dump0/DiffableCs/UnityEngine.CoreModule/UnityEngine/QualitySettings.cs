// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[StaticAccessor("GetQualitySettings()")]
[NativeHeader(HasExplicitThis = )]
[NativeHeader(SpawnPointList = , CannotTakeDamageGO = , SafeZoneCenter = , <Token>k__BackingField = , , overflowDelegate = , Range = , ItemMaterialNode1_NoAlpha = , AnimType_LigthThenToFade = , , <HasExplicitThis>k__BackingField = , swigCPtr = , nullReferenceDelegate = , SpawnPointList = , <>4__this = , , circles = , TriggerRadius = , mDeIceWallInside = , systemDelegate = , HitFlySpeedY = , systemDelegate = , nullReferenceDelegate = , AnimType_LigthThenToFade = , )]
public sealed class QualitySettings : Object // TypeDefIndex: 42275
{

	// Fields
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static Action<int, int> activeQualityLevelChanged; // 0x0

	// Properties
	public static int pixelLightCount { get; set; }
	public static ShadowProjection shadowProjection { set; }
	public static int shadowCascades { set; }
	public static float shadowDistance { get; set; }
	[NativeProperty("ShadowResolution")]
	public static ShadowResolution shadowResolution { get; set; }
	[NativeProperty("ShadowmaskMode")]
	public static ShadowmaskMode shadowmaskMode { set; }
	[NativeProperty("LODBias")]
	public static float lodBias { get; set; }
	public static int antiAliasing { get; set; }
	public static int asyncUploadBufferSize { set; }
	[NativeProperty("QualitySettingsNames")]
	public static string[] names { get; }
	public static ColorSpace desiredColorSpace { get; }
	public static ColorSpace activeColorSpace { get; }

	// Methods

	[RequiredByNativeCode]
	// RVA: 0x8D560C8 Offset: 0x8D560C8 VA: 0x8D560C8
	internal static void OnActiveQualityLevelChanged(int previousQualityLevel, int currentQualityLevel) { }

	// RVA: 0x8D5614C Offset: 0x8D5614C VA: 0x8D5614C
	public static int get_pixelLightCount() { }

	// RVA: 0x8D5618C Offset: 0x8D5618C VA: 0x8D5618C
	public static void set_pixelLightCount(int value) { }

	// RVA: 0x8D561DC Offset: 0x8D561DC VA: 0x8D561DC
	public static void set_shadowProjection(ShadowProjection value) { }

	// RVA: 0x8D5622C Offset: 0x8D5622C VA: 0x8D5622C
	public static void set_shadowCascades(int value) { }

	// RVA: 0x8D5627C Offset: 0x8D5627C VA: 0x8D5627C
	public static float get_shadowDistance() { }

	// RVA: 0x8D562BC Offset: 0x8D562BC VA: 0x8D562BC
	public static void set_shadowDistance(float value) { }

	// RVA: 0x8D56310 Offset: 0x8D56310 VA: 0x8D56310
	public static ShadowResolution get_shadowResolution() { }

	// RVA: 0x8D56350 Offset: 0x8D56350 VA: 0x8D56350
	public static void set_shadowResolution(ShadowResolution value) { }

	// RVA: 0x8D563A0 Offset: 0x8D563A0 VA: 0x8D563A0
	public static void set_shadowmaskMode(ShadowmaskMode value) { }

	// RVA: 0x8D563F0 Offset: 0x8D563F0 VA: 0x8D563F0
	public static float get_lodBias() { }

	// RVA: 0x8D56430 Offset: 0x8D56430 VA: 0x8D56430
	public static void set_lodBias(float value) { }

	// RVA: 0x8D56484 Offset: 0x8D56484 VA: 0x8D56484
	public static int get_antiAliasing() { }

	// RVA: 0x8D564C4 Offset: 0x8D564C4 VA: 0x8D564C4
	public static void set_antiAliasing(int value) { }

	// RVA: 0x8D56514 Offset: 0x8D56514 VA: 0x8D56514
	public static void set_asyncUploadBufferSize(int value) { }

	[NativeName("GetCurrentIndex")]
	// RVA: 0x8D56564 Offset: 0x8D56564 VA: 0x8D56564
	public static int GetQualityLevel() { }

	[NativeName("SetCurrentIndex")]
	// RVA: 0x8D565A4 Offset: 0x8D565A4 VA: 0x8D565A4
	public static void SetQualityLevel(int index, bool applyExpensiveChanges) { }

	// RVA: 0x8D56608 Offset: 0x8D56608 VA: 0x8D56608
	public static string[] get_names() { }

	[StaticAccessor("GetPlayerSettings()")]
	[NativeName(TargetType = )]
	// RVA: 0x8D54E24 Offset: 0x8D54E24 VA: 0x8D54E24
	public static ColorSpace get_desiredColorSpace() { }

	[StaticAccessor("GetPlayerSettings()")]
	[NativeName(TargetType = )]
	// RVA: 0x8D56648 Offset: 0x8D56648 VA: 0x8D56648
	public static ColorSpace get_activeColorSpace() { }
}
