// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudVerticleViewFireController : UIHudButtonBaseController // TypeDefIndex: 23951
{

	// Fields
	private UIHudVerticleFireView m_View; // 0xB8
	private float m_DragRectSize; // 0xC0
	private float m_DragRadis; // 0xC4
	private float m_IconScale; // 0xC8
	private float m_BtnScale; // 0xCC
	private Camera m_Camera; // 0xD0
	private Transform m_CacheTrans; // 0xD8
	private Transform m_SpriteTrans; // 0xE0
	private Vector3 m_DefaultPos; // 0xE8
	public Vector3 Direction; // 0xF4
	public bool IsUsing; // 0x100
	private VerticleViewPlayer m_Player; // 0x108
	public float dist; // 0x110

	// Methods

	// RVA: 0x41FD2E8 Offset: 0x41FD2E8 VA: 0x41FD2E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x41FD39C Offset: 0x41FD39C VA: 0x41FD39C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41FD658 Offset: 0x41FD658 VA: 0x41FD658 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x41FD8B4 Offset: 0x41FD8B4 VA: 0x41FD8B4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x41FDA68 Offset: 0x41FDA68 VA: 0x41FDA68
	private void UpdateAxisTouchingThroughArea() { }

	// RVA: 0x41FDCFC Offset: 0x41FDCFC VA: 0x41FDCFC
	public void OnUpdate() { }

	// RVA: 0x41FE128 Offset: 0x41FE128 VA: 0x41FE128
	public float GetDragRatio() { }

	// RVA: 0x41FE258 Offset: 0x41FE258 VA: 0x41FE258 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x41FE2E0 Offset: 0x41FE2E0 VA: 0x41FE2E0
	private void OnAddLocalPlayer() { }

	// RVA: 0x41FE4D0 Offset: 0x41FE4D0 VA: 0x41FE4D0
	private void OnFireClick() { }

	// RVA: 0x41FE53C Offset: 0x41FE53C VA: 0x41FE53C
	public void ShowFireTutorial() { }

	// RVA: 0x41FE628 Offset: 0x41FE628 VA: 0x41FE628
	public void .ctor() { }

	// RVA: 0x41FE640 Offset: 0x41FE640 VA: 0x41FE640
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x41FE648 Offset: 0x41FE648 VA: 0x41FE648
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x41FE650 Offset: 0x41FE650 VA: 0x41FE650
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
