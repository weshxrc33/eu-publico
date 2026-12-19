// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCSkyboxEnvRepItem // TypeDefIndex: 14117
{

	// Fields
	public const int PROP_ID_BASESKYENVRES = -122000;
	public const int PROP_ID_LIGHTCOLOR = -122001;
	public const int PROP_ID_LIGHTINTENSITY = -122002;
	public const int PROP_ID_DARKNESS = -122003;
	public const int PROP_ID_SHADOWSTRENGTH = -122004;
	public const int PROP_ID_TERRAINWETNESS = -122005;
	public const int PROP_ID_LENSFLARE = -122006;
	public const int PROP_ID_FOGCOLOR = -122007;
	public const int PROP_ID_AMBIENTCOLOR = -122008;
	public const int PROP_ID_NIGHTMODE = -122009;
	public const int PROP_ID_OWNERSUBLEVELGUID = -122010;
	public const int PROP_ID_FOG = -122011;
	public const int PROP_ID_FOGMODE = -122012;
	public const int PROP_ID_FOGDENSITY = -122013;
	public const int PROP_ID_FOGSTARTDISTANCE = -122014;
	public const int PROP_ID_FOGENDDISTANCE = -122015;
	public const int PROP_ID_ENABLEUGCFOGFEATURE = -122016;
	public const int PROP_ID_LIGHTROTATE = -122017;
	public const int PROP_ID_ENABLEUGCLIGHTROTATEFEATURE = -122018;
	public const int PROP_ID_CUSTOMMATERIAL = -122019;
	public const int PROP_ID_ENABLESKYBOXFOGBLEND = -122020;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnBaseSkyEnvResChangeEvent; // 0x18
	public Action<int> OnLightColorChangeEvent; // 0x20
	public Action<float> OnLightIntensityChangeEvent; // 0x28
	public Action<float> OnDarknessChangeEvent; // 0x30
	public Action<float> OnShadowStrengthChangeEvent; // 0x38
	public Action<float> OnTerrainWetnessChangeEvent; // 0x40
	public Action<float> OnLensFlareChangeEvent; // 0x48
	public Action<int> OnFogColorChangeEvent; // 0x50
	public Action<int> OnAmbientColorChangeEvent; // 0x58
	public Action<bool> OnNightModeChangeEvent; // 0x60
	public Action<string> OnOwnerSubLevelGUIDChangeEvent; // 0x68
	public Action<bool> OnFogChangeEvent; // 0x70
	public Action<int> OnFogModeChangeEvent; // 0x78
	public Action<float> OnFogDensityChangeEvent; // 0x80
	public Action<float> OnFogStartDistanceChangeEvent; // 0x88
	public Action<float> OnFogEndDistanceChangeEvent; // 0x90
	public Action<bool> OnEnableUGCFogFeatureChangeEvent; // 0x98
	public Action<Quaternion> OnLightRotateChangeEvent; // 0xA0
	public Action<bool> OnEnableUGCLightRotateFeatureChangeEvent; // 0xA8
	public Action<string> OnCustomMaterialChangeEvent; // 0xB0
	public Action<bool> OnEnableSkyboxFogBlendChangeEvent; // 0xB8
	[CompilerGenerated]
	private string <BaseSkyEnvRes>k__BackingField; // 0xC0
	[CompilerGenerated]
	private int <LightColor>k__BackingField; // 0xC8
	[CompilerGenerated]
	private float <LightIntensity>k__BackingField; // 0xCC
	[CompilerGenerated]
	private float <Darkness>k__BackingField; // 0xD0
	[CompilerGenerated]
	private float <ShadowStrength>k__BackingField; // 0xD4
	[CompilerGenerated]
	private float <TerrainWetness>k__BackingField; // 0xD8
	[CompilerGenerated]
	private float <LensFlare>k__BackingField; // 0xDC
	[CompilerGenerated]
	private int <FogColor>k__BackingField; // 0xE0
	[CompilerGenerated]
	private int <AmbientColor>k__BackingField; // 0xE4
	[CompilerGenerated]
	private bool <NightMode>k__BackingField; // 0xE8
	[CompilerGenerated]
	private string <OwnerSubLevelGUID>k__BackingField; // 0xF0
	[CompilerGenerated]
	private bool <Fog>k__BackingField; // 0xF8
	[CompilerGenerated]
	private int <FogMode>k__BackingField; // 0xFC
	[CompilerGenerated]
	private float <FogDensity>k__BackingField; // 0x100
	[CompilerGenerated]
	private float <FogStartDistance>k__BackingField; // 0x104
	[CompilerGenerated]
	private float <FogEndDistance>k__BackingField; // 0x108
	[CompilerGenerated]
	private bool <EnableUGCFogFeature>k__BackingField; // 0x10C
	[CompilerGenerated]
	private Quaternion <LightRotate>k__BackingField; // 0x110
	[CompilerGenerated]
	private bool <EnableUGCLightRotateFeature>k__BackingField; // 0x120
	[CompilerGenerated]
	private string <CustomMaterial>k__BackingField; // 0x128
	[CompilerGenerated]
	private bool <EnableSkyboxFogBlend>k__BackingField; // 0x130
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x138

	// Properties
	public string BaseSkyEnvRes { get; set; }
	public int LightColor { get; set; }
	public float LightIntensity { get; set; }
	public float Darkness { get; set; }
	public float ShadowStrength { get; set; }
	public float TerrainWetness { get; set; }
	public float LensFlare { get; set; }
	public int FogColor { get; set; }
	public int AmbientColor { get; set; }
	public bool NightMode { get; set; }
	public string OwnerSubLevelGUID { get; set; }
	public bool Fog { get; set; }
	public int FogMode { get; set; }
	public float FogDensity { get; set; }
	public float FogStartDistance { get; set; }
	public float FogEndDistance { get; set; }
	public bool EnableUGCFogFeature { get; set; }
	public Quaternion LightRotate { get; set; }
	public bool EnableUGCLightRotateFeature { get; set; }
	public string CustomMaterial { get; set; }
	public bool EnableSkyboxFogBlend { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x779F554 Offset: 0x779F554 VA: 0x779F554
	public string get_BaseSkyEnvRes() { }

	[CompilerGenerated]
	// RVA: 0x779F55C Offset: 0x779F55C VA: 0x779F55C
	private void set_BaseSkyEnvRes(string value) { }

	[CompilerGenerated]
	// RVA: 0x779F564 Offset: 0x779F564 VA: 0x779F564
	public int get_LightColor() { }

	[CompilerGenerated]
	// RVA: 0x779F56C Offset: 0x779F56C VA: 0x779F56C
	private void set_LightColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x779F574 Offset: 0x779F574 VA: 0x779F574
	public float get_LightIntensity() { }

	[CompilerGenerated]
	// RVA: 0x779F57C Offset: 0x779F57C VA: 0x779F57C
	private void set_LightIntensity(float value) { }

	[CompilerGenerated]
	// RVA: 0x779F584 Offset: 0x779F584 VA: 0x779F584
	public float get_Darkness() { }

	[CompilerGenerated]
	// RVA: 0x779F58C Offset: 0x779F58C VA: 0x779F58C
	private void set_Darkness(float value) { }

	[CompilerGenerated]
	// RVA: 0x779F594 Offset: 0x779F594 VA: 0x779F594
	public float get_ShadowStrength() { }

	[CompilerGenerated]
	// RVA: 0x779F59C Offset: 0x779F59C VA: 0x779F59C
	private void set_ShadowStrength(float value) { }

	[CompilerGenerated]
	// RVA: 0x779F5A4 Offset: 0x779F5A4 VA: 0x779F5A4
	public float get_TerrainWetness() { }

	[CompilerGenerated]
	// RVA: 0x779F5AC Offset: 0x779F5AC VA: 0x779F5AC
	private void set_TerrainWetness(float value) { }

	[CompilerGenerated]
	// RVA: 0x779F5B4 Offset: 0x779F5B4 VA: 0x779F5B4
	public float get_LensFlare() { }

	[CompilerGenerated]
	// RVA: 0x779F5BC Offset: 0x779F5BC VA: 0x779F5BC
	private void set_LensFlare(float value) { }

	[CompilerGenerated]
	// RVA: 0x779F5C4 Offset: 0x779F5C4 VA: 0x779F5C4
	public int get_FogColor() { }

	[CompilerGenerated]
	// RVA: 0x779F5CC Offset: 0x779F5CC VA: 0x779F5CC
	private void set_FogColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x779F5D4 Offset: 0x779F5D4 VA: 0x779F5D4
	public int get_AmbientColor() { }

	[CompilerGenerated]
	// RVA: 0x779F5DC Offset: 0x779F5DC VA: 0x779F5DC
	private void set_AmbientColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x779F5E4 Offset: 0x779F5E4 VA: 0x779F5E4
	public bool get_NightMode() { }

	[CompilerGenerated]
	// RVA: 0x779F5EC Offset: 0x779F5EC VA: 0x779F5EC
	private void set_NightMode(bool value) { }

	[CompilerGenerated]
	// RVA: 0x779F5F4 Offset: 0x779F5F4 VA: 0x779F5F4
	public string get_OwnerSubLevelGUID() { }

	[CompilerGenerated]
	// RVA: 0x779F5FC Offset: 0x779F5FC VA: 0x779F5FC
	private void set_OwnerSubLevelGUID(string value) { }

	[CompilerGenerated]
	// RVA: 0x779F604 Offset: 0x779F604 VA: 0x779F604
	public bool get_Fog() { }

	[CompilerGenerated]
	// RVA: 0x779F60C Offset: 0x779F60C VA: 0x779F60C
	private void set_Fog(bool value) { }

	[CompilerGenerated]
	// RVA: 0x779F614 Offset: 0x779F614 VA: 0x779F614
	public int get_FogMode() { }

	[CompilerGenerated]
	// RVA: 0x779F61C Offset: 0x779F61C VA: 0x779F61C
	private void set_FogMode(int value) { }

	[CompilerGenerated]
	// RVA: 0x779F624 Offset: 0x779F624 VA: 0x779F624
	public float get_FogDensity() { }

	[CompilerGenerated]
	// RVA: 0x779F62C Offset: 0x779F62C VA: 0x779F62C
	private void set_FogDensity(float value) { }

	[CompilerGenerated]
	// RVA: 0x779F634 Offset: 0x779F634 VA: 0x779F634
	public float get_FogStartDistance() { }

	[CompilerGenerated]
	// RVA: 0x779F63C Offset: 0x779F63C VA: 0x779F63C
	private void set_FogStartDistance(float value) { }

	[CompilerGenerated]
	// RVA: 0x779F644 Offset: 0x779F644 VA: 0x779F644
	public float get_FogEndDistance() { }

	[CompilerGenerated]
	// RVA: 0x779F64C Offset: 0x779F64C VA: 0x779F64C
	private void set_FogEndDistance(float value) { }

	[CompilerGenerated]
	// RVA: 0x779F654 Offset: 0x779F654 VA: 0x779F654
	public bool get_EnableUGCFogFeature() { }

	[CompilerGenerated]
	// RVA: 0x779F65C Offset: 0x779F65C VA: 0x779F65C
	private void set_EnableUGCFogFeature(bool value) { }

	[CompilerGenerated]
	// RVA: 0x779F664 Offset: 0x779F664 VA: 0x779F664
	public Quaternion get_LightRotate() { }

	[CompilerGenerated]
	// RVA: 0x779F678 Offset: 0x779F678 VA: 0x779F678
	private void set_LightRotate(Quaternion value) { }

	[CompilerGenerated]
	// RVA: 0x779F68C Offset: 0x779F68C VA: 0x779F68C
	public bool get_EnableUGCLightRotateFeature() { }

	[CompilerGenerated]
	// RVA: 0x779F694 Offset: 0x779F694 VA: 0x779F694
	private void set_EnableUGCLightRotateFeature(bool value) { }

	[CompilerGenerated]
	// RVA: 0x779F69C Offset: 0x779F69C VA: 0x779F69C
	public string get_CustomMaterial() { }

	[CompilerGenerated]
	// RVA: 0x779F6A4 Offset: 0x779F6A4 VA: 0x779F6A4
	private void set_CustomMaterial(string value) { }

	[CompilerGenerated]
	// RVA: 0x779F6B0 Offset: 0x779F6B0 VA: 0x779F6B0
	public bool get_EnableSkyboxFogBlend() { }

	[CompilerGenerated]
	// RVA: 0x779F6B8 Offset: 0x779F6B8 VA: 0x779F6B8
	private void set_EnableSkyboxFogBlend(bool value) { }

	[CompilerGenerated]
	// RVA: 0x779F6C0 Offset: 0x779F6C0 VA: 0x779F6C0
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x779F6C8 Offset: 0x779F6C8 VA: 0x779F6C8
	private void set_UGCEntityID(string value) { }

	// RVA: 0x779F6D4 Offset: 0x779F6D4 VA: 0x779F6D4
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x779FB44 Offset: 0x779FB44 VA: 0x779FB44
	public void OnDestroy() { }

	// RVA: 0x779FD7C Offset: 0x779FD7C VA: 0x779FD7C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
