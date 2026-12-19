// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UICommonSettingDragDropItem : UIDragDropItem // TypeDefIndex: 19068
{

	// Fields
	public bool UseCustomRestriction; // 0x138
	private Nullable<bool> m_HasMovedAfterPressed; // 0x139
	private ICommonSettingDragParent m_CmnSetDragParent; // 0x140
	private ICommonSettingDragItem m_CmnSetDragItem; // 0x148
	private bool m_IsOnDisable; // 0x150

	// Methods

	// RVA: 0x2A07C04 Offset: 0x2A07C04 VA: 0x2A07C04
	public void Init(ICommonSettingDragParent cmnSetDrag, ICommonSettingDragItem cmnSetDragItem) { }

	// RVA: 0x2A0B838 Offset: 0x2A0B838 VA: 0x2A0B838 Slot: 10
	protected override void OnDragStart() { }

	// RVA: 0x2A0BE14 Offset: 0x2A0BE14 VA: 0x2A0BE14 Slot: 9
	protected override void Update() { }

	// RVA: 0x2A0B974 Offset: 0x2A0B974 VA: 0x2A0B974
	private void MyStartDraging() { }

	// RVA: 0x2A0C2A0 Offset: 0x2A0C2A0 VA: 0x2A0C2A0
	private bool CheckIsCanDrag() { }

	// RVA: 0x2A0C324 Offset: 0x2A0C324 VA: 0x2A0C324 Slot: 19
	protected override void OnDragDropMove(Vector2 delta) { }

	// RVA: 0x2A0C4B0 Offset: 0x2A0C4B0 VA: 0x2A0C4B0 Slot: 20
	protected override void OnDragDropRelease(GameObject surface) { }

	// RVA: 0x2A0C694 Offset: 0x2A0C694 VA: 0x2A0C694 Slot: 6
	protected override void OnDisable() { }

	// RVA: 0x2A0C708 Offset: 0x2A0C708 VA: 0x2A0C708
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2A0C790 Offset: 0x2A0C790 VA: 0x2A0C790
	private void <Update>b__6_0() { }

	// RVA: 0x2A0C804 Offset: 0x2A0C804 VA: 0x2A0C804
	public void <>iFixBaseProxy_OnDragStart() { }

	// RVA: 0x2A0C80C Offset: 0x2A0C80C VA: 0x2A0C80C
	public void <>iFixBaseProxy_Update() { }

	// RVA: 0x2A0C814 Offset: 0x2A0C814 VA: 0x2A0C814
	public void <>iFixBaseProxy_OnDragDropMove(Vector2 P0) { }

	// RVA: 0x2A0C81C Offset: 0x2A0C81C VA: 0x2A0C81C
	public void <>iFixBaseProxy_OnDragDropRelease(GameObject P0) { }

	// RVA: 0x2A0C824 Offset: 0x2A0C824 VA: 0x2A0C824
	public void <>iFixBaseProxy_OnDisable() { }
}
