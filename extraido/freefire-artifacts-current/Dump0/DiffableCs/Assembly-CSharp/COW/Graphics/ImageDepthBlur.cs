// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class ImageDepthBlur : CustomEffectBase // TypeDefIndex: 32586
{

	// Fields
	private Color m_rimColor; // 0x1C
	private Shader m_blurShader; // 0x30
	private Shader m_depthBlurShader; // 0x38
	private Material m_blurMaterial; // 0x40
	private Material m_depthBlurMaterial; // 0x48
	private bool m_isInit; // 0x50
	private int width; // 0x54
	private int height; // 0x58

	// Methods

	// RVA: 0x566D608 Offset: 0x566D608 VA: 0x566D608 Slot: 4
	public override void Start(PostEffectManagerBase manager) { }

	// RVA: 0x566D6DC Offset: 0x566D6DC VA: 0x566D6DC
	public void Init() { }

	// RVA: 0x566D96C Offset: 0x566D96C VA: 0x566D96C
	public void Release() { }

	// RVA: 0x566D9F8 Offset: 0x566D9F8 VA: 0x566D9F8 Slot: 5
	protected override void Update() { }

	// RVA: 0x566DA9C Offset: 0x566DA9C VA: 0x566DA9C Slot: 7
	protected override void Render(RenderTexture source, RenderTexture destination) { }

	// RVA: 0x566DE9C Offset: 0x566DE9C VA: 0x566DE9C Slot: 8
	public override void OnEnable() { }

	// RVA: 0x566DF58 Offset: 0x566DF58 VA: 0x566DF58 Slot: 9
	public override void OnDisable() { }

	// RVA: 0x566E06C Offset: 0x566E06C VA: 0x566E06C Slot: 11
	public override bool NeedCallRender() { }

	// RVA: 0x566E100 Offset: 0x566E100 VA: 0x566E100
	public void .ctor() { }

	// RVA: 0x566E110 Offset: 0x566E110 VA: 0x566E110
	public void <>iFixBaseProxy_Start(PostEffectManagerBase P0) { }

	// RVA: 0x566E118 Offset: 0x566E118 VA: 0x566E118
	public void <>iFixBaseProxy_Update() { }

	// RVA: 0x566E120 Offset: 0x566E120 VA: 0x566E120
	public void <>iFixBaseProxy_Render(RenderTexture P0, RenderTexture P1) { }

	// RVA: 0x566E128 Offset: 0x566E128 VA: 0x566E128
	public void <>iFixBaseProxy_OnEnable() { }

	// RVA: 0x566E130 Offset: 0x566E130 VA: 0x566E130
	public void <>iFixBaseProxy_OnDisable() { }

	// RVA: 0x566E138 Offset: 0x566E138 VA: 0x566E138
	public bool <>iFixBaseProxy_NeedCallRender() { }
}
