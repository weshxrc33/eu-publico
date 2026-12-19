// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Camera/RenderSettings.h")]
[StaticAccessor("GetRenderSettings()")]
[NativeHeader(HasExplicitThis = )]
public sealed class RenderSettings : Object // TypeDefIndex: 42283
{

	// Properties
	[Obsolete("Use RenderSettings.ambientIntensity instead (UnityUpgradable) -> ambientIntensity", false)]
	public static float ambientSkyboxAmount { get; set; }
	[NativeProperty("UseFog")]
	public static bool fog { get; set; }
	[NativeProperty("LinearFogStart")]
	public static float fogStartDistance { get; set; }
	[NativeProperty("LinearFogEnd")]
	public static float fogEndDistance { get; set; }
	public static FogMode fogMode { get; set; }
	public static Color fogColor { get; set; }
	public static float fogDensity { get; set; }
	public static AmbientMode ambientMode { get; set; }
	public static Color ambientSkyColor { get; set; }
	public static Color ambientEquatorColor { get; set; }
	public static Color ambientGroundColor { get; set; }
	public static float ambientIntensity { get; set; }
	[NativeProperty("AmbientSkyColor")]
	public static Color ambientLight { get; set; }
	public static Color subtractiveShadowColor { get; set; }
	[NativeProperty("SkyboxMaterial")]
	public static Material skybox { get; set; }
	public static Light sun { get; set; }
	public static SphericalHarmonicsL2 ambientProbe { get; set; }
	[Obsolete("RenderSettings.customReflection has been deprecated in favor of RenderSettings.customReflectionTexture.", false)]
	public static Cubemap customReflection { get; set; }
	[NativeProperty("CustomReflection")]
	public static Texture customReflectionTexture { get; set; }
	public static float reflectionIntensity { get; set; }
	public static int reflectionBounces { get; set; }
	[NativeProperty("GeneratedSkyboxReflection")]
	internal static Cubemap defaultReflection { get; }
	public static DefaultReflectionMode defaultReflectionMode { get; set; }
	public static int defaultReflectionResolution { get; set; }
	public static float haloStrength { get; set; }
	public static float flareStrength { get; set; }
	public static float flareFadeSpeed { get; set; }

	// Methods

	// RVA: 0x8D5D280 Offset: 0x8D5D280 VA: 0x8D5D280
	public static float get_ambientSkyboxAmount() { }

	// RVA: 0x8D5D300 Offset: 0x8D5D300 VA: 0x8D5D300
	public static void set_ambientSkyboxAmount(float value) { }

	// RVA: 0x8D5D3A8 Offset: 0x8D5D3A8 VA: 0x8D5D3A8
	private void .ctor() { }

	// RVA: 0x8D5D430 Offset: 0x8D5D430 VA: 0x8D5D430
	public static bool get_fog() { }

	// RVA: 0x8D5D470 Offset: 0x8D5D470 VA: 0x8D5D470
	public static void set_fog(bool value) { }

	// RVA: 0x8D5D4C0 Offset: 0x8D5D4C0 VA: 0x8D5D4C0
	public static float get_fogStartDistance() { }

	// RVA: 0x8D5D500 Offset: 0x8D5D500 VA: 0x8D5D500
	public static void set_fogStartDistance(float value) { }

	// RVA: 0x8D5D554 Offset: 0x8D5D554 VA: 0x8D5D554
	public static float get_fogEndDistance() { }

	// RVA: 0x8D5D594 Offset: 0x8D5D594 VA: 0x8D5D594
	public static void set_fogEndDistance(float value) { }

	// RVA: 0x8D5D5E8 Offset: 0x8D5D5E8 VA: 0x8D5D5E8
	public static FogMode get_fogMode() { }

	// RVA: 0x8D5D628 Offset: 0x8D5D628 VA: 0x8D5D628
	public static void set_fogMode(FogMode value) { }

	// RVA: 0x8D5D678 Offset: 0x8D5D678 VA: 0x8D5D678
	public static Color get_fogColor() { }

	// RVA: 0x8D5D71C Offset: 0x8D5D71C VA: 0x8D5D71C
	public static void set_fogColor(Color value) { }

	// RVA: 0x8D5D7D4 Offset: 0x8D5D7D4 VA: 0x8D5D7D4
	public static float get_fogDensity() { }

	// RVA: 0x8D5D814 Offset: 0x8D5D814 VA: 0x8D5D814
	public static void set_fogDensity(float value) { }

	// RVA: 0x8D5D868 Offset: 0x8D5D868 VA: 0x8D5D868
	public static AmbientMode get_ambientMode() { }

	// RVA: 0x8D5D8A8 Offset: 0x8D5D8A8 VA: 0x8D5D8A8
	public static void set_ambientMode(AmbientMode value) { }

	// RVA: 0x8D5D8F8 Offset: 0x8D5D8F8 VA: 0x8D5D8F8
	public static Color get_ambientSkyColor() { }

	// RVA: 0x8D5D99C Offset: 0x8D5D99C VA: 0x8D5D99C
	public static void set_ambientSkyColor(Color value) { }

	// RVA: 0x8D5DA54 Offset: 0x8D5DA54 VA: 0x8D5DA54
	public static Color get_ambientEquatorColor() { }

	// RVA: 0x8D5DAF8 Offset: 0x8D5DAF8 VA: 0x8D5DAF8
	public static void set_ambientEquatorColor(Color value) { }

	// RVA: 0x8D5DBB0 Offset: 0x8D5DBB0 VA: 0x8D5DBB0
	public static Color get_ambientGroundColor() { }

	// RVA: 0x8D5DC54 Offset: 0x8D5DC54 VA: 0x8D5DC54
	public static void set_ambientGroundColor(Color value) { }

	// RVA: 0x8D5D2C0 Offset: 0x8D5D2C0 VA: 0x8D5D2C0
	public static float get_ambientIntensity() { }

	// RVA: 0x8D5D354 Offset: 0x8D5D354 VA: 0x8D5D354
	public static void set_ambientIntensity(float value) { }

	// RVA: 0x8D5DD0C Offset: 0x8D5DD0C VA: 0x8D5DD0C
	public static Color get_ambientLight() { }

	// RVA: 0x8D5DDB0 Offset: 0x8D5DDB0 VA: 0x8D5DDB0
	public static void set_ambientLight(Color value) { }

	// RVA: 0x8D5DE68 Offset: 0x8D5DE68 VA: 0x8D5DE68
	public static Color get_subtractiveShadowColor() { }

	// RVA: 0x8D5DF0C Offset: 0x8D5DF0C VA: 0x8D5DF0C
	public static void set_subtractiveShadowColor(Color value) { }

	// RVA: 0x8D5DFC4 Offset: 0x8D5DFC4 VA: 0x8D5DFC4
	public static Material get_skybox() { }

	// RVA: 0x8D5E004 Offset: 0x8D5E004 VA: 0x8D5E004
	public static void set_skybox(Material value) { }

	// RVA: 0x8D5E054 Offset: 0x8D5E054 VA: 0x8D5E054
	public static Light get_sun() { }

	// RVA: 0x8D5E094 Offset: 0x8D5E094 VA: 0x8D5E094
	public static void set_sun(Light value) { }

	[NativeMethod("GetFinalAmbientProbe")]
	// RVA: 0x8D5E0E4 Offset: 0x8D5E0E4 VA: 0x8D5E0E4
	public static SphericalHarmonicsL2 get_ambientProbe() { }

	// RVA: 0x8D5E1B4 Offset: 0x8D5E1B4 VA: 0x8D5E1B4
	public static void set_ambientProbe(SphericalHarmonicsL2 value) { }

	// RVA: 0x8D5E254 Offset: 0x8D5E254 VA: 0x8D5E254
	public static Cubemap get_customReflection() { }

	[NativeThrows]
	// RVA: 0x8D5E368 Offset: 0x8D5E368 VA: 0x8D5E368
	public static void set_customReflection(Cubemap value) { }

	// RVA: 0x8D5E328 Offset: 0x8D5E328 VA: 0x8D5E328
	public static Texture get_customReflectionTexture() { }

	[NativeThrows]
	// RVA: 0x8D5E3B8 Offset: 0x8D5E3B8 VA: 0x8D5E3B8
	public static void set_customReflectionTexture(Texture value) { }

	// RVA: 0x8D5E408 Offset: 0x8D5E408 VA: 0x8D5E408
	public static float get_reflectionIntensity() { }

	// RVA: 0x8D5E448 Offset: 0x8D5E448 VA: 0x8D5E448
	public static void set_reflectionIntensity(float value) { }

	// RVA: 0x8D5E49C Offset: 0x8D5E49C VA: 0x8D5E49C
	public static int get_reflectionBounces() { }

	// RVA: 0x8D5E4DC Offset: 0x8D5E4DC VA: 0x8D5E4DC
	public static void set_reflectionBounces(int value) { }

	// RVA: 0x8D5E52C Offset: 0x8D5E52C VA: 0x8D5E52C
	internal static Cubemap get_defaultReflection() { }

	// RVA: 0x8D5E56C Offset: 0x8D5E56C VA: 0x8D5E56C
	public static DefaultReflectionMode get_defaultReflectionMode() { }

	// RVA: 0x8D5E5AC Offset: 0x8D5E5AC VA: 0x8D5E5AC
	public static void set_defaultReflectionMode(DefaultReflectionMode value) { }

	// RVA: 0x8D5E5FC Offset: 0x8D5E5FC VA: 0x8D5E5FC
	public static int get_defaultReflectionResolution() { }

	// RVA: 0x8D5E63C Offset: 0x8D5E63C VA: 0x8D5E63C
	public static void set_defaultReflectionResolution(int value) { }

	// RVA: 0x8D5E68C Offset: 0x8D5E68C VA: 0x8D5E68C
	public static float get_haloStrength() { }

	// RVA: 0x8D5E6CC Offset: 0x8D5E6CC VA: 0x8D5E6CC
	public static void set_haloStrength(float value) { }

	// RVA: 0x8D5E720 Offset: 0x8D5E720 VA: 0x8D5E720
	public static float get_flareStrength() { }

	// RVA: 0x8D5E760 Offset: 0x8D5E760 VA: 0x8D5E760
	public static void set_flareStrength(float value) { }

	// RVA: 0x8D5E7B4 Offset: 0x8D5E7B4 VA: 0x8D5E7B4
	public static float get_flareFadeSpeed() { }

	// RVA: 0x8D5E7F4 Offset: 0x8D5E7F4 VA: 0x8D5E7F4
	public static void set_flareFadeSpeed(float value) { }

	[FreeFunction("GetRenderSettings")]
	// RVA: 0x8D5E848 Offset: 0x8D5E848 VA: 0x8D5E848
	internal static Object GetRenderSettings() { }

	[StaticAccessor("RenderSettingsScripting")]
	// RVA: 0x8D5E888 Offset: 0x8D5E888 VA: 0x8D5E888
	internal static void Reset() { }

	// RVA: 0x8D5D6CC Offset: 0x8D5D6CC VA: 0x8D5D6CC
	private static void get_fogColor_Injected(out Color ret) { }

	// RVA: 0x8D5D784 Offset: 0x8D5D784 VA: 0x8D5D784
	private static void set_fogColor_Injected(ref Color value) { }

	// RVA: 0x8D5D94C Offset: 0x8D5D94C VA: 0x8D5D94C
	private static void get_ambientSkyColor_Injected(out Color ret) { }

	// RVA: 0x8D5DA04 Offset: 0x8D5DA04 VA: 0x8D5DA04
	private static void set_ambientSkyColor_Injected(ref Color value) { }

	// RVA: 0x8D5DAA8 Offset: 0x8D5DAA8 VA: 0x8D5DAA8
	private static void get_ambientEquatorColor_Injected(out Color ret) { }

	// RVA: 0x8D5DB60 Offset: 0x8D5DB60 VA: 0x8D5DB60
	private static void set_ambientEquatorColor_Injected(ref Color value) { }

	// RVA: 0x8D5DC04 Offset: 0x8D5DC04 VA: 0x8D5DC04
	private static void get_ambientGroundColor_Injected(out Color ret) { }

	// RVA: 0x8D5DCBC Offset: 0x8D5DCBC VA: 0x8D5DCBC
	private static void set_ambientGroundColor_Injected(ref Color value) { }

	// RVA: 0x8D5DD60 Offset: 0x8D5DD60 VA: 0x8D5DD60
	private static void get_ambientLight_Injected(out Color ret) { }

	// RVA: 0x8D5DE18 Offset: 0x8D5DE18 VA: 0x8D5DE18
	private static void set_ambientLight_Injected(ref Color value) { }

	// RVA: 0x8D5DEBC Offset: 0x8D5DEBC VA: 0x8D5DEBC
	private static void get_subtractiveShadowColor_Injected(out Color ret) { }

	// RVA: 0x8D5DF74 Offset: 0x8D5DF74 VA: 0x8D5DF74
	private static void set_subtractiveShadowColor_Injected(ref Color value) { }

	// RVA: 0x8D5E164 Offset: 0x8D5E164 VA: 0x8D5E164
	private static void get_ambientProbe_Injected(out SphericalHarmonicsL2 ret) { }

	// RVA: 0x8D5E204 Offset: 0x8D5E204 VA: 0x8D5E204
	private static void set_ambientProbe_Injected(ref SphericalHarmonicsL2 value) { }
}
