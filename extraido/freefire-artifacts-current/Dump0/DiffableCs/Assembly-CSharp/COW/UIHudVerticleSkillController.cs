// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudVerticleSkillController : UIHudButtonBaseController // TypeDefIndex: 23948
{

	// Fields
	private UIHudVerticleSkillView m_View; // 0xB8
	private float m_DragRectSize; // 0xC0
	private float m_DragRadis; // 0xC4
	private float m_IconScale; // 0xC8
	private float m_CdTime; // 0xCC
	private float m_LeftTime; // 0xD0
	private float m_BtnScale; // 0xD4
	private Camera m_Camera; // 0xD8
	private Transform m_CacheTrans; // 0xE0
	private Transform m_SpriteTrans; // 0xE8
	private Vector3 m_DefaultPos; // 0xF0
	public Vector3 Direction; // 0xFC
	public bool IsUsing; // 0x108
	private VerticleViewPlayer m_Player; // 0x110
	public float dist; // 0x118

	// Methods

	// RVA: 0x41FB55C Offset: 0x41FB55C VA: 0x41FB55C
	public static ResourceID GetResourceID() { }

	// RVA: 0x41FB610 Offset: 0x41FB610 VA: 0x41FB610 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41FBA00 Offset: 0x41FBA00 VA: 0x41FBA00 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x41FBC5C Offset: 0x41FBC5C VA: 0x41FBC5C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x41FBE10 Offset: 0x41FBE10 VA: 0x41FBE10
	private void UpdateAxisTouchingThroughArea() { }

	// RVA: 0x41FC0A4 Offset: 0x41FC0A4 VA: 0x41FC0A4
	public void OnUpdate() { }

	// RVA: 0x41FC58C Offset: 0x41FC58C VA: 0x41FC58C
	public float GetDragRatio() { }

	// RVA: 0x41FC6BC Offset: 0x41FC6BC VA: 0x41FC6BC Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x41FC744 Offset: 0x41FC744 VA: 0x41FC744
	private void OnAddLocalPlayer() { }

	// RVA: 0x41FC934 Offset: 0x41FC934 VA: 0x41FC934
	private void OnFireClick() { }

	// RVA: 0x41FC9A0 Offset: 0x41FC9A0 VA: 0x41FC9A0
	private void OnEPChanged(GEvent data) { }

	// RVA: 0x41FCC88 Offset: 0x41FCC88 VA: 0x41FCC88
	public void .ctor() { }

	// RVA: 0x41FCCA0 Offset: 0x41FCCA0 VA: 0x41FCCA0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x41FCCA8 Offset: 0x41FCCA8 VA: 0x41FCCA8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x41FCCB0 Offset: 0x41FCCB0 VA: 0x41FCCB0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
