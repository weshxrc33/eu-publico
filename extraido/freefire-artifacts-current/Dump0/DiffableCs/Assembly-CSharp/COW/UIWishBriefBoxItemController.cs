// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIWishBriefBoxItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 24072
{

	// Fields
	private UIWishBriefBoxItemView m_View; // 0xB0
	private UIModelWishList m_ModelWishList; // 0xB8
	private UIModelInventory m_ModelInventory; // 0xC0
	private UIStandardItemMAXBController m_StandardItemCtrl; // 0xC8
	private BaseItemInfo m_CurrentItem; // 0xD0
	private uint m_ItemId; // 0xD8
	private ItemStateInWishList m_WishState; // 0xDC
	private GameObject WishListContainer; // 0xE0
	private bool IsWishNumOpenShow; // 0xE8
	private float WishIconDefaultPosX; // 0xEC

	// Methods

	// RVA: 0x426BCE4 Offset: 0x426BCE4 VA: 0x426BCE4
	public static ResourceID GetResourceID() { }

	// RVA: 0x426BD90 Offset: 0x426BD90 VA: 0x426BD90 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x426B4FC Offset: 0x426B4FC VA: 0x426B4FC
	public void SetViewData(int index, uint ItemId) { }

	// RVA: 0x426C08C Offset: 0x426C08C VA: 0x426C08C
	private void HideAll() { }

	// RVA: 0x426C1D8 Offset: 0x426C1D8 VA: 0x426C1D8
	private void RefreshWishView() { }

	// RVA: 0x426C558 Offset: 0x426C558 VA: 0x426C558
	private void RefreshWishNum() { }

	// RVA: 0x426C768 Offset: 0x426C768 VA: 0x426C768
	private void OnBtnWishButtonClick() { }

	// RVA: 0x426CF10 Offset: 0x426CF10 VA: 0x426CF10 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x426D1F4 Offset: 0x426D1F4 VA: 0x426D1F4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x426D280 Offset: 0x426D280 VA: 0x426D280
	public void .ctor() { }

	// RVA: 0x426D308 Offset: 0x426D308 VA: 0x426D308
	public void <>iFixBaseProxy_OnUIInit() { }
}
