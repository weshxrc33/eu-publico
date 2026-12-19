// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIQuickMessageDragDropItem : UIDragDropItem // TypeDefIndex: 23188
{

	// Fields
	public bool UseCustomRestriction; // 0x138
	private Nullable<bool> m_HasMovedAfterPressed; // 0x139
	private UIQuickMessageSettingController m_Parent; // 0x140
	private IQuickMsgItemData m_MsgItemData; // 0x148
	private bool m_IsOnDisable; // 0x150

	// Methods

	// RVA: 0x3E7D114 Offset: 0x3E7D114 VA: 0x3E7D114
	public void Init(UIQuickMessageSettingController parent, IQuickMsgItemData msgItemData, GameObject clonedTemplate) { }

	// RVA: 0x3E7D1D0 Offset: 0x3E7D1D0 VA: 0x3E7D1D0 Slot: 10
	protected override void OnDragStart() { }

	// RVA: 0x3E7D698 Offset: 0x3E7D698 VA: 0x3E7D698 Slot: 9
	protected override void Update() { }

	// RVA: 0x3E7D30C Offset: 0x3E7D30C VA: 0x3E7D30C
	private void MyStartDraging() { }

	// RVA: 0x3E7D960 Offset: 0x3E7D960 VA: 0x3E7D960
	private bool CheckIsCanDrag() { }

	// RVA: 0x3E7E028 Offset: 0x3E7E028 VA: 0x3E7E028 Slot: 19
	protected override void OnDragDropMove(Vector2 delta) { }

	// RVA: 0x3E7E164 Offset: 0x3E7E164 VA: 0x3E7E164 Slot: 20
	protected override void OnDragDropRelease(GameObject surface) { }

	// RVA: 0x3E7E68C Offset: 0x3E7E68C VA: 0x3E7E68C Slot: 6
	protected override void OnDisable() { }

	// RVA: 0x3E7E700 Offset: 0x3E7E700 VA: 0x3E7E700
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3E7E788 Offset: 0x3E7E788 VA: 0x3E7E788
	private void <Update>b__6_0() { }

	// RVA: 0x3E7E7FC Offset: 0x3E7E7FC VA: 0x3E7E7FC
	public void <>iFixBaseProxy_OnDragStart() { }

	// RVA: 0x3E7E804 Offset: 0x3E7E804 VA: 0x3E7E804
	public void <>iFixBaseProxy_Update() { }

	// RVA: 0x3E7E80C Offset: 0x3E7E80C VA: 0x3E7E80C
	public void <>iFixBaseProxy_OnDragDropMove(Vector2 P0) { }

	// RVA: 0x3E7E814 Offset: 0x3E7E814 VA: 0x3E7E814
	public void <>iFixBaseProxy_OnDragDropRelease(GameObject P0) { }

	// RVA: 0x3E7E81C Offset: 0x3E7E81C VA: 0x3E7E81C
	public void <>iFixBaseProxy_OnDisable() { }
}
