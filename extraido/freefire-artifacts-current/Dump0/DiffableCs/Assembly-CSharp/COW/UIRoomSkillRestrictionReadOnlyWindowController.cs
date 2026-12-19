// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRoomSkillRestrictionReadOnlyWindowController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 23378
{

	// Fields
	private readonly List<RoomSkillRestrictionItemData> m_ItemData; // 0xF0
	private UIRoomSkillRestrictionReadOnlyWindowView m_View; // 0xF8
	private Vector2 m_SkillListPanelSize; // 0x100
	private ulong m_RoomId; // 0x108
	private RoomSkillRestriction m_Restriction; // 0x110

	// Methods

	// RVA: 0x3F49D6C Offset: 0x3F49D6C VA: 0x3F49D6C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F49E20 Offset: 0x3F49E20 VA: 0x3F49E20 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F4A0E8 Offset: 0x3F4A0E8 VA: 0x3F4A0E8
	public void Init(RoomSkillRestriction restriction) { }

	// RVA: 0x3F4A8FC Offset: 0x3F4A8FC VA: 0x3F4A8FC Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3F4A988 Offset: 0x3F4A988 VA: 0x3F4A988 Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3F4AB48 Offset: 0x3F4AB48 VA: 0x3F4AB48
	private void LateUpdate() { }

	// RVA: 0x3F4A524 Offset: 0x3F4A524 VA: 0x3F4A524
	private void RefreshSkillList(bool resetScroll) { }

	// RVA: 0x3F4AC10 Offset: 0x3F4AC10 VA: 0x3F4AC10 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3F4ACF0 Offset: 0x3F4ACF0 VA: 0x3F4ACF0 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3F4AD60 Offset: 0x3F4AD60 VA: 0x3F4AD60 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x3F4ADCC Offset: 0x3F4ADCC VA: 0x3F4ADCC
	private void OnSkillInfo(uint skillId) { }

	// RVA: 0x3F4AF1C Offset: 0x3F4AF1C VA: 0x3F4AF1C
	private void OnCloseClick() { }

	// RVA: 0x3F4AF80 Offset: 0x3F4AF80 VA: 0x3F4AF80
	public void .ctor() { }

	// RVA: 0x3F4B00C Offset: 0x3F4B00C VA: 0x3F4B00C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F4B014 Offset: 0x3F4B014 VA: 0x3F4B014
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}
