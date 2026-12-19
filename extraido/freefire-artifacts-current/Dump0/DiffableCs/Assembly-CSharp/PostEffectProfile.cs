// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class PostEffectProfile : ScriptableObject // TypeDefIndex: 553
{

	// Fields
	public int lowestMask; // 0x18
	public int lowMask; // 0x1C
	public int ultraMask; // 0x20
	public bool depthBlurEnable; // 0x24
	public bool useImageDepthBlur; // 0x25
	public float depthBlurStrength; // 0x28
	public bool bloomEnable; // 0x2C
	public float ultraIntensity; // 0x30
	public float ultraThreshold; // 0x34
	public float ultraSoftKnee; // 0x38
	public float ultraDiffusion; // 0x3C
	public Color BloomColor; // 0x40
	public bool colorGradingEnable; // 0x50
	public ColorGrading.FilterType filterType; // 0x54
	public Quality QualityLevel; // 0x58
	public Texture LutTexture; // 0x60
	public bool UseAvatarLut; // 0x68
	public Texture LutAvatarTexture; // 0x70
	public bool ACESEnable; // 0x78
	public ACES.Type ACESType; // 0x7C
	public Texture AcesLutTexture; // 0x80
	public Texture LegacyLutTexture; // 0x88
	public bool BRRimEnable; // 0x90
	public Color RimColor; // 0x94
	public bool FogEnable; // 0xA4
	public Color FogColorStart; // 0xA8
	public Color FogColorEnd; // 0xB8
	public Vector4 FogParam0; // 0xC8
	public Vector4 FogParam1; // 0xD8
	public Vector4 FogParam2; // 0xE8
	public Vector4 FogParam3; // 0xF8
	public Color DirectionFogColor; // 0x108
	public Vector4 DirectionFogDir; // 0x118
	public bool LinearToGammaEnable; // 0x128
	public bool FastAOEnable; // 0x129
	public float intensity; // 0x12C
	public float blurAmount; // 0x130
	public float radius; // 0x134
	public float area; // 0x138
	public bool fastMode; // 0x13C
	public float diffThreshold; // 0x140
	[HideInInspector]
	public Vector4 sampleData1; // 0x144
	[HideInInspector]
	public Vector4 sampleData2; // 0x154
	[HideInInspector]
	public Vector3 rayRotDegrees; // 0x164
	public bool HDREnable; // 0x170
	public float HDRTonemapExp; // 0x174
	public bool FXAAEnable; // 0x178
	public float FXAASharpness; // 0x17C
	public bool OutlineEnable; // 0x180
	public float farClipPlane; // 0x184
	public float width; // 0x188
	public float brightness; // 0x18C
	public float brightnessWidth; // 0x190
	public int blurIterations; // 0x194
	public bool BlackWhiteEnable; // 0x198
	public bool tint; // 0x199
	public float maxInput; // 0x19C
	public float minInput; // 0x1A0
	public bool DistortEnable; // 0x1A4
	public Texture DistortTexture; // 0x1A8
	public Vector4 DistortCtrl; // 0x1B0
	public bool ugcFilterEnable; // 0x1C0
	public UGCPhotoFilter.FilterType ugcFilterType; // 0x1C4
	public UGCCommonSettings ugcCommon; // 0x1C8
	public UGCComicSettings ugcComic; // 0x1D0
	public UGCDrawingSettings ugcDrawing; // 0x1D8
	public UGCPixelSettings ugcPixel; // 0x1E0
	public UGCRGBSplitSettings ugcRgbSplit; // 0x1E8
	public UGCGoldenAgeSettings ugcGoldenAge; // 0x1F0
	public UGCCyberpunkSettings ugcCyberpunk; // 0x1F8

	// Methods

	// RVA: 0x4B19E30 Offset: 0x4B19E30 VA: 0x4B19E30
	public void .ctor() { }
}
