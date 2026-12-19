// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIProfileLevelUpRewardPreviewPopupWindowController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 23122
{

	// Fields
	private UIProfileLevelUpRewardPreviewPopupWindowView m_View; // 0xF0
	private UIModelProfile m_Model; // 0xF8

	// Methods

	// RVA: 0x3E21FC0 Offset: 0x3E21FC0 VA: 0x3E21FC0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E224B4 Offset: 0x3E224B4 VA: 0x3E224B4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3E2252C Offset: 0x3E2252C VA: 0x3E2252C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E225D8 Offset: 0x3E225D8 VA: 0x3E225D8 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3E226D4 Offset: 0x3E226D4 VA: 0x3E226D4 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3E227C0 Offset: 0x3E227C0 VA: 0x3E227C0 Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3E22920 Offset: 0x3E22920 VA: 0x3E22920 Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3E21470 Offset: 0x3E21470 VA: 0x3E21470
	public void ScrollToItemBeforeLevel(uint level) { }

	// RVA: 0x3E22208 Offset: 0x3E22208 VA: 0x3E22208
	private void InitView() { }

	// RVA: 0x3E229AC Offset: 0x3E229AC VA: 0x3E229AC
	public void .ctor() { }

	// RVA: 0x3E229B4 Offset: 0x3E229B4 VA: 0x3E229B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E229BC Offset: 0x3E229BC VA: 0x3E229BC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
