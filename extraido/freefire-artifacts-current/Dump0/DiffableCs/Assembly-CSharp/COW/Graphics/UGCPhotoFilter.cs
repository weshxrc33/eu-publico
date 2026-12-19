// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class UGCPhotoFilter : CustomEffectBase // TypeDefIndex: 32642
{

	// Fields
	private const string SHADER_NAME = "Hidden/BRMobile/PostEffects/VFX_PostEffect_UGC";
	private const string SHADER_RESOURCE_NAME = "UGCSHADER_VFX_POSTEFFECT";
	private static readonly int ID_Brightness; // 0x0
	private static readonly int ID_Saturation; // 0x4
	private static readonly int ID_Contrast; // 0x8
	private static readonly int ID_Threshold; // 0xC
	private static readonly int ID_Range; // 0x10
	private static readonly int ID_FlashSpeed; // 0x14
	private static readonly int ID_LineIntensity; // 0x18
	private static readonly int ID_LineSize; // 0x1C
	private static readonly int ID_PencilSize; // 0x20
	private static readonly int ID_PencilCorrection; // 0x24
	private static readonly int ID_PencilColor; // 0x28
	private static readonly int ID_PaperTex; // 0x2C
	private static readonly int ID_PaperColor; // 0x30
	private static readonly int ID_CornerLose; // 0x34
	private static readonly int ID_Pixelisation; // 0x38
	private static readonly int ID_ColorOffset; // 0x3C
	private static readonly int ID_RGBSplitOffset; // 0x40
	private static readonly int ID_GoldenIntensity; // 0x44
	private static readonly int ID_GoldenWarmth; // 0x48
	private static readonly int ID_EdgeIntensity; // 0x4C
	private static readonly int ID_EdgeSize; // 0x50
	private static readonly int ID_EdgeSensitivity; // 0x54
	private static readonly int ID_GlitchInterval; // 0x58
	private static readonly int ID_GlitchDuration; // 0x5C
	private static readonly int ID_EdgeColor1; // 0x60
	private static readonly int ID_EdgeColor2; // 0x64
	private static readonly int ID_EdgeNoiseTex; // 0x68
	private Shader m_shader; // 0x20
	private Material m_material; // 0x28
	private Texture2D m_paperTexFallback; // 0x30
	private Texture2D m_noiseTexFallback; // 0x38
	private bool m_isInit; // 0x40
	private GameObject m_lensFlareGO; // 0x48
	private FlareLayer m_flareLayer; // 0x50
	private bool m_savedFlareLayerEnabled; // 0x58
	private bool m_lensFlareActive; // 0x59

	// Methods

	// RVA: 0x56B1C74 Offset: 0x56B1C74 VA: 0x56B1C74
	public void Init() { }

	// RVA: 0x56B2110 Offset: 0x56B2110 VA: 0x56B2110 Slot: 8
	public override void OnEnable() { }

	// RVA: 0x56B2198 Offset: 0x56B2198 VA: 0x56B2198 Slot: 9
	public override void OnDisable() { }

	// RVA: 0x56B2204 Offset: 0x56B2204 VA: 0x56B2204
	private void Release() { }

	// RVA: 0x56B25D4 Offset: 0x56B25D4 VA: 0x56B25D4 Slot: 10
	public override void RefreshData() { }

	// RVA: 0x56B2824 Offset: 0x56B2824 VA: 0x56B2824 Slot: 7
	protected override void Render(RenderTexture src, RenderTexture dest) { }

	// RVA: 0x56B2BEC Offset: 0x56B2BEC VA: 0x56B2BEC
	private void SetCommonProperties(PostEffectProfile p) { }

	// RVA: 0x56B2D00 Offset: 0x56B2D00 VA: 0x56B2D00
	private void SetShaderProperties(PostEffectProfile p) { }

	// RVA: 0x56B3348 Offset: 0x56B3348 VA: 0x56B3348
	private Texture2D ResolvePaperTex(Texture2D fromProfile) { }

	// RVA: 0x56B3558 Offset: 0x56B3558 VA: 0x56B3558
	private Texture2D ResolveNoiseTex(Texture2D fromProfile) { }

	// RVA: 0x56B2794 Offset: 0x56B2794 VA: 0x56B2794
	private void UpdateGoldenAgeLensFlare(bool wantActive) { }

	// RVA: 0x56B3768 Offset: 0x56B3768 VA: 0x56B3768
	private void ActivateGoldenAgeLensFlare() { }

	// RVA: 0x56B2338 Offset: 0x56B2338 VA: 0x56B2338
	private void DeactivateGoldenAgeLensFlare() { }

	// RVA: 0x56B3B90 Offset: 0x56B3B90 VA: 0x56B3B90
	public void .ctor() { }

	// RVA: 0x56B3B98 Offset: 0x56B3B98 VA: 0x56B3B98
	private static void .cctor() { }

	// RVA: 0x56B409C Offset: 0x56B409C VA: 0x56B409C
	public void <>iFixBaseProxy_OnEnable() { }

	// RVA: 0x56B40A4 Offset: 0x56B40A4 VA: 0x56B40A4
	public void <>iFixBaseProxy_OnDisable() { }

	// RVA: 0x56B40AC Offset: 0x56B40AC VA: 0x56B40AC
	public void <>iFixBaseProxy_RefreshData() { }

	// RVA: 0x56B40B4 Offset: 0x56B40B4 VA: 0x56B40B4
	public void <>iFixBaseProxy_Render(RenderTexture P0, RenderTexture P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum FilterType // TypeDefIndex: 32641
{

	// Fields
	public int value__; // 0x0
	public const UGCPhotoFilter.FilterType NormalFilter = 0;
	public const UGCPhotoFilter.FilterType Comic = 1;
	public const UGCPhotoFilter.FilterType Drawing = 2;
	public const UGCPhotoFilter.FilterType Pixel = 3;
	public const UGCPhotoFilter.FilterType RGB_Split = 4;
	public const UGCPhotoFilter.FilterType GoldenAge = 5;
	public const UGCPhotoFilter.FilterType Cyberpunk = 6;
}
