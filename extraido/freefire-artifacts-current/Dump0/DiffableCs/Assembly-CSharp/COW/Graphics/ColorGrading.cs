// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class ColorGrading : CustomEffectBase // TypeDefIndex: 32511
{

	// Fields
	public const int LutSize = 32;
	public const int LutWidth = 1024;
	public const int LutHeight = 32;
	private bool m_isInit; // 0x19
	private Shader shaderBase; // 0x20
	private Shader shaderProcessOnly; // 0x28
	private RenderTexture blendCacheLut; // 0x30
	private Texture2D defaultLut; // 0x38
	private Texture2D depthCurveLut; // 0x40
	private ColorSpace colorSpace; // 0x48
	private Quality qualityLevel; // 0x4C
	private Material materialBase; // 0x50
	private Material materialBlend; // 0x58
	private Material materialBlendCache; // 0x60
	private Material materialProcessOnly; // 0x68
	private Shader stylizedFilterShader; // 0x70
	private Material stylizedFilterMaterial; // 0x78
	private Texture2D paperTexture; // 0x80
	private Texture2D pixelTexture; // 0x88
	private Texture2D cyberpunkTexture; // 0x90
	private bool blending; // 0x98
	private RenderTexture midBlendLUT; // 0xA0

	// Methods

	// RVA: 0x562CA60 Offset: 0x562CA60 VA: 0x562CA60
	public void Init() { }

	// RVA: 0x562CED0 Offset: 0x562CED0 VA: 0x562CED0
	public void Release() { }

	// RVA: 0x562D0E8 Offset: 0x562D0E8 VA: 0x562D0E8 Slot: 5
	protected override void Update() { }

	// RVA: 0x562D144 Offset: 0x562D144 VA: 0x562D144 Slot: 7
	protected override void Render(RenderTexture src, RenderTexture dest) { }

	// RVA: 0x562DAB4 Offset: 0x562DAB4 VA: 0x562DAB4 Slot: 8
	public override void OnEnable() { }

	// RVA: 0x562DB3C Offset: 0x562DB3C VA: 0x562DB3C Slot: 9
	public override void OnDisable() { }

	// RVA: 0x562DC08 Offset: 0x562DC08 VA: 0x562DC08
	private void SetupShader() { }

	// RVA: -1 Offset: -1
	private void SafeRelease<T>(ref T obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EB4AC Offset: 0x78EB4AC VA: 0x78EB4AC
	|-ColorGrading.SafeRelease<object>
	*/

	// RVA: 0x562CF4C Offset: 0x562CF4C VA: 0x562CF4C
	private void ReleaseMaterials() { }

	// RVA: 0x562CC9C Offset: 0x562CC9C VA: 0x562CC9C
	private bool CreateMaterials() { }

	// RVA: 0x562DFD0 Offset: 0x562DFD0 VA: 0x562DFD0
	private void ReportMissingShaders() { }

	// RVA: 0x562E090 Offset: 0x562E090 VA: 0x562E090
	private void ReportNotSupported() { }

	// RVA: 0x562E150 Offset: 0x562E150 VA: 0x562E150
	private bool CheckShader(Shader s) { }

	// RVA: 0x562DD28 Offset: 0x562DD28 VA: 0x562DD28
	private bool CheckShaders() { }

	// RVA: 0x562DDA8 Offset: 0x562DDA8 VA: 0x562DDA8
	private bool CheckMaterialAndShader(Material material, string name) { }

	// RVA: 0x562CFFC Offset: 0x562CFFC VA: 0x562CFFC
	private void ReleaseTextures() { }

	// RVA: 0x562D820 Offset: 0x562D820 VA: 0x562D820
	public static bool ValidateLutDimensions(Texture lut) { }

	// RVA: 0x562DA04 Offset: 0x562DA04 VA: 0x562DA04
	private int ComputeShaderPass() { }

	// RVA: 0x562E270 Offset: 0x562E270 VA: 0x562E270 Slot: 10
	public override void RefreshData() { }

	// RVA: 0x562E5C0 Offset: 0x562E5C0 VA: 0x562E5C0
	public void .ctor() { }

	// RVA: 0x562E5D4 Offset: 0x562E5D4 VA: 0x562E5D4
	public void <>iFixBaseProxy_Update() { }

	// RVA: 0x562E5DC Offset: 0x562E5DC VA: 0x562E5DC
	public void <>iFixBaseProxy_Render(RenderTexture P0, RenderTexture P1) { }

	// RVA: 0x562E5E4 Offset: 0x562E5E4 VA: 0x562E5E4
	public void <>iFixBaseProxy_OnEnable() { }

	// RVA: 0x562E5EC Offset: 0x562E5EC VA: 0x562E5EC
	public void <>iFixBaseProxy_OnDisable() { }

	// RVA: 0x562E5F4 Offset: 0x562E5F4 VA: 0x562E5F4
	public void <>iFixBaseProxy_RefreshData() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum FilterType // TypeDefIndex: 32510
{

	// Fields
	public int value__; // 0x0
	public const ColorGrading.FilterType ColorGrading = 0;
	public const ColorGrading.FilterType Comic = 1;
	public const ColorGrading.FilterType Drawing = 2;
	public const ColorGrading.FilterType Pixel = 3;
	public const ColorGrading.FilterType RGB_Split = 4;
	public const ColorGrading.FilterType GoldenAge = 5;
	public const ColorGrading.FilterType Cyberpunk = 6;
}
