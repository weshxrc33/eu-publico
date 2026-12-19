// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class Distort : CustomEffectBase // TypeDefIndex: 32601
{

	// Fields
	private Shader m_distortShader; // 0x20
	private Material m_distortMaterial; // 0x28
	private int m_DistortTexRGID; // 0x30
	private int m_DistortValID; // 0x34
	private bool m_isInit; // 0x38
	public const int Effect_PASS_INDEX = 5;

	// Methods

	// RVA: 0x567436C Offset: 0x567436C VA: 0x567436C
	public void Init() { }

	// RVA: 0x5674570 Offset: 0x5674570 VA: 0x5674570 Slot: 8
	public override void OnEnable() { }

	// RVA: 0x56745F8 Offset: 0x56745F8 VA: 0x56745F8 Slot: 9
	public override void OnDisable() { }

	// RVA: -1 Offset: -1
	private void SafeRelease<T>(ref T obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78FCA14 Offset: 0x78FCA14 VA: 0x78FCA14
	|-Distort.SafeRelease<object>
	*/

	// RVA: 0x5674664 Offset: 0x5674664 VA: 0x5674664
	public void Release() { }

	// RVA: 0x5674764 Offset: 0x5674764 VA: 0x5674764 Slot: 5
	protected override void Update() { }

	// RVA: 0x56747C0 Offset: 0x56747C0 VA: 0x56747C0 Slot: 7
	protected override void Render(RenderTexture src, RenderTexture dest) { }

	// RVA: 0x5674960 Offset: 0x5674960 VA: 0x5674960
	public void .ctor() { }

	// RVA: 0x56749E8 Offset: 0x56749E8 VA: 0x56749E8
	public void <>iFixBaseProxy_OnEnable() { }

	// RVA: 0x56749F0 Offset: 0x56749F0 VA: 0x56749F0
	public void <>iFixBaseProxy_OnDisable() { }

	// RVA: 0x56749F8 Offset: 0x56749F8 VA: 0x56749F8
	public void <>iFixBaseProxy_Update() { }

	// RVA: 0x5674A00 Offset: 0x5674A00 VA: 0x5674A00
	public void <>iFixBaseProxy_Render(RenderTexture P0, RenderTexture P1) { }
}
