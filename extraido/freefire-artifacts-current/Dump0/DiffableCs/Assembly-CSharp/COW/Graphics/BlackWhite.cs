// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class BlackWhite : CustomEffectBase // TypeDefIndex: 32539
{

	// Fields
	private Shader m_blackWhiteShader; // 0x20
	private Material m_blackWhiteMaterial; // 0x28
	private bool m_tint; // 0x30
	private float m_maxInput; // 0x34
	private float m_minInput; // 0x38
	private int m_tintID; // 0x3C
	private int m_maxInputID; // 0x40
	private int m_minInputID; // 0x44
	private bool m_isInit; // 0x48
	private int width; // 0x4C
	private int height; // 0x50
	public const int Effect_PASS_INDEX = 0;

	// Methods

	// RVA: 0x563330C Offset: 0x563330C VA: 0x563330C
	public void Init() { }

	// RVA: 0x5633520 Offset: 0x5633520 VA: 0x5633520 Slot: 8
	public override void OnEnable() { }

	// RVA: 0x56335F8 Offset: 0x56335F8 VA: 0x56335F8 Slot: 9
	public override void OnDisable() { }

	// RVA: 0x56336D4 Offset: 0x56336D4 VA: 0x56336D4
	public void Release() { }

	// RVA: 0x5633750 Offset: 0x5633750 VA: 0x5633750 Slot: 5
	protected override void Update() { }

	// RVA: 0x56337AC Offset: 0x56337AC VA: 0x56337AC Slot: 7
	protected override void Render(RenderTexture src, RenderTexture dest) { }

	// RVA: 0x56339A8 Offset: 0x56339A8 VA: 0x56339A8 Slot: 10
	public override void RefreshData() { }

	// RVA: 0x5633B68 Offset: 0x5633B68 VA: 0x5633B68
	public void .ctor() { }

	// RVA: 0x5633C1C Offset: 0x5633C1C VA: 0x5633C1C
	public void <>iFixBaseProxy_OnEnable() { }

	// RVA: 0x5633C78 Offset: 0x5633C78 VA: 0x5633C78
	public void <>iFixBaseProxy_OnDisable() { }

	// RVA: 0x5633CD4 Offset: 0x5633CD4 VA: 0x5633CD4
	public void <>iFixBaseProxy_Update() { }

	// RVA: 0x5633D8C Offset: 0x5633D8C VA: 0x5633D8C
	public void <>iFixBaseProxy_Render(RenderTexture P0, RenderTexture P1) { }

	// RVA: 0x5633E04 Offset: 0x5633E04 VA: 0x5633E04
	public void <>iFixBaseProxy_RefreshData() { }
}
