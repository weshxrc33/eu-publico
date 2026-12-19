// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class FogPostEffect : CustomEffectBase // TypeDefIndex: 32515
{

	// Fields
	private Shader m_fogShader; // 0x20
	private Material m_fogMaterial; // 0x28
	private bool m_isInit; // 0x30
	private DepthTextureMode camModeO; // 0x34

	// Methods

	// RVA: 0x56307C0 Offset: 0x56307C0 VA: 0x56307C0 Slot: 8
	public override void OnEnable() { }

	// RVA: 0x5630A58 Offset: 0x5630A58 VA: 0x5630A58 Slot: 9
	public override void OnDisable() { }

	// RVA: 0x5630954 Offset: 0x5630954 VA: 0x5630954
	public void Init() { }

	// RVA: 0x5630B04 Offset: 0x5630B04 VA: 0x5630B04
	public void Release() { }

	// RVA: 0x5630F54 Offset: 0x5630F54 VA: 0x5630F54 Slot: 7
	protected override void Render(RenderTexture source, RenderTexture destination) { }

	// RVA: 0x563135C Offset: 0x563135C VA: 0x563135C
	private void SetupShader() { }

	// RVA: -1 Offset: -1
	private void SafeRelease<T>(ref T obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794E2F4 Offset: 0x794E2F4 VA: 0x794E2F4
	|-FogPostEffect.SafeRelease<object>
	*/

	// RVA: 0x5630E60 Offset: 0x5630E60 VA: 0x5630E60
	private void ReleaseMaterials() { }

	// RVA: 0x5630C90 Offset: 0x5630C90 VA: 0x5630C90
	private bool CreateMaterials() { }

	// RVA: 0x5630EF0 Offset: 0x5630EF0 VA: 0x5630EF0
	private void ReleaseTextures() { }

	// RVA: 0x5631720 Offset: 0x5631720 VA: 0x5631720
	private void CreateHelperTextures() { }

	// RVA: 0x56317AC Offset: 0x56317AC VA: 0x56317AC
	private void ReportMissingShaders() { }

	// RVA: 0x5631978 Offset: 0x5631978 VA: 0x5631978
	private void ReportNotSupported() { }

	// RVA: 0x5631A98 Offset: 0x5631A98 VA: 0x5631A98
	private bool CheckShader(Shader s) { }

	// RVA: 0x56313F8 Offset: 0x56313F8 VA: 0x56313F8
	private bool CheckShaders() { }

	// RVA: 0x563145C Offset: 0x563145C VA: 0x563145C
	private bool CheckMaterialAndShader(Material material, string name) { }

	// RVA: 0x5631BB8 Offset: 0x5631BB8 VA: 0x5631BB8
	public void .ctor() { }

	// RVA: 0x5631BC8 Offset: 0x5631BC8 VA: 0x5631BC8
	public void <>iFixBaseProxy_OnEnable() { }

	// RVA: 0x5631C24 Offset: 0x5631C24 VA: 0x5631C24
	public void <>iFixBaseProxy_OnDisable() { }

	// RVA: 0x5631C80 Offset: 0x5631C80 VA: 0x5631C80
	public void <>iFixBaseProxy_Render(RenderTexture P0, RenderTexture P1) { }
}
