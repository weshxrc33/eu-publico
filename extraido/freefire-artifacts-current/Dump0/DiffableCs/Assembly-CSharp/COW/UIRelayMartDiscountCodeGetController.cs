// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRelayMartDiscountCodeGetController : UIBaseController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 18401
{

	// Fields
	private UIRelayMartDiscountCodeGetView m_View; // 0xB0
	private UIModelRelayMart m_ModelRelayMart; // 0xB8
	private UIModelFriends m_ModelFriends; // 0xC0
	private ulong m_LastBtnRefreshTime; // 0xC8
	private ulong m_LastOpenRefreshTime; // 0xD0
	private List<UIRelayMartDiscountCodeGetItemData> m_DataList; // 0xD8

	// Methods

	// RVA: 0x2755300 Offset: 0x2755300 VA: 0x2755300
	public static ResourceID GetResourceID() { }

	// RVA: 0x27553B4 Offset: 0x27553B4 VA: 0x27553B4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x275576C Offset: 0x275576C VA: 0x275576C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x27558B0 Offset: 0x27558B0 VA: 0x27558B0
	private void OnEnable() { }

	// RVA: 0x2755A90 Offset: 0x2755A90 VA: 0x2755A90 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2755B4C Offset: 0x2755B4C VA: 0x2755B4C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2756C38 Offset: 0x2756C38 VA: 0x2756C38 Slot: 58
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2756D18 Offset: 0x2756D18 VA: 0x2756D18 Slot: 59
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x27557D8 Offset: 0x27557D8 VA: 0x27557D8
	private void SetKellyCDNData() { }

	// RVA: 0x2756070 Offset: 0x2756070 VA: 0x2756070
	private void SetDiscountCodeListUIData() { }

	// RVA: 0x2755910 Offset: 0x2755910 VA: 0x2755910
	public void OpenGetList() { }

	// RVA: 0x2756DC8 Offset: 0x2756DC8 VA: 0x2756DC8
	private void OnRefreshBtnClick() { }

	// RVA: 0x27571C8 Offset: 0x27571C8 VA: 0x27571C8
	private void OnMaskClick() { }

	// RVA: 0x2757118 Offset: 0x2757118 VA: 0x2757118
	private void UpdateRefreshState(bool inCD = false) { }

	// RVA: 0x2756A24 Offset: 0x2756A24 VA: 0x2756A24
	private void RemoveUnfriendShareItems() { }

	// RVA: 0x2755E74 Offset: 0x2755E74 VA: 0x2755E74
	private void RemoveInvalidDiscountCode(string invalidDiscountCode) { }

	// RVA: 0x2757250 Offset: 0x2757250 VA: 0x2757250
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2757308 Offset: 0x2757308 VA: 0x2757308
	private void <OnRefreshBtnClick>b__17_0() { }

	// RVA: 0x2757310 Offset: 0x2757310 VA: 0x2757310
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2757318 Offset: 0x2757318 VA: 0x2757318
	public void <>iFixBaseProxy_OnUIOpen() { }
}
