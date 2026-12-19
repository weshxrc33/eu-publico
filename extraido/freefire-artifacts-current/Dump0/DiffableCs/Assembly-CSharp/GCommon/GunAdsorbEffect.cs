// Dll : Assembly-CSharp.dll
// Namespace: GCommon
internal class GunAdsorbEffect : ReusableObject // TypeDefIndex: 38612
{

	// Fields
	private Renderer m_Renderer; // 0x48
	private MaterialPropertyBlock m_LinkProp; // 0x50
	private bool m_IsDisappearing; // 0x58
	private float m_DeltaTime; // 0x5C
	[HideInInspector]
	public Action OnClear; // 0x60

	// Properties
	public bool IsDisappearing { get; }

	// Methods

	// RVA: 0x70E8478 Offset: 0x70E8478 VA: 0x70E8478
	private void Awake() { }

	// RVA: 0x70E84FC Offset: 0x70E84FC VA: 0x70E84FC Slot: 4
	public override void Prepare() { }

	// RVA: 0x70E8504 Offset: 0x70E8504 VA: 0x70E8504
	public void SetData(bool isDisappearing, float deltaTime, Action action) { }

	// RVA: 0x70E86C8 Offset: 0x70E86C8 VA: 0x70E86C8
	public bool get_IsDisappearing() { }

	// RVA: 0x70E86D0 Offset: 0x70E86D0 VA: 0x70E86D0
	private void Update() { }

	// RVA: 0x70E854C Offset: 0x70E854C VA: 0x70E854C
	private void DeleteLinkTraceSmooth() { }

	// RVA: 0x70E8724 Offset: 0x70E8724 VA: 0x70E8724
	public void .ctor() { }
}
