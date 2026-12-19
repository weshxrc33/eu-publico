// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIWishBriefBoxController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 24071
{

	// Fields
	private UIWishBriefBoxView m_View; // 0xF0
	private UIModelWishList m_ModelWishList; // 0xF8
	private ulong m_AccountId; // 0x100
	private UIClickMask m_ClickMask; // 0x108
	private uint m_ParentBriefBoxId; // 0x110
	private bool m_IsPengdingDestroy; // 0x114

	// Methods

	// RVA: 0x426AD58 Offset: 0x426AD58 VA: 0x426AD58
	public static ResourceID GetResourceID() { }

	// RVA: 0x426AE04 Offset: 0x426AE04 VA: 0x426AE04 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x426B0A4 Offset: 0x426B0A4 VA: 0x426B0A4
	public void UpdateTransformAndBriefData(Vector3 containerPos, uint briefBoxIndex = 0) { }

	// RVA: 0x426B218 Offset: 0x426B218 VA: 0x426B218
	public void GetAccountOutfitData(ulong accountId) { }

	// RVA: 0x426B28C Offset: 0x426B28C VA: 0x426B28C
	public void SetViewData(ulong account_id) { }

	// RVA: 0x426B408 Offset: 0x426B408 VA: 0x426B408
	private UIWishBriefBoxItemController GetItemController() { }

	// RVA: 0x426B898 Offset: 0x426B898 VA: 0x426B898
	private void OnReturnButtonClick() { }

	// RVA: 0x426B9DC Offset: 0x426B9DC VA: 0x426B9DC Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x426BA68 Offset: 0x426BA68 VA: 0x426BA68 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x426BBB8 Offset: 0x426BBB8 VA: 0x426BBB8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x426BCCC Offset: 0x426BCCC VA: 0x426BCCC
	public void .ctor() { }

	// RVA: 0x426BCD4 Offset: 0x426BCD4 VA: 0x426BCD4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x426BCDC Offset: 0x426BCDC VA: 0x426BCDC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
