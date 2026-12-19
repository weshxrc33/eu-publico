// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisBlackMarketMainController : UINavigationController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 16916
{

	// Fields
	private UIHippoCrisisBlackMarketMainView m_View; // 0x128
	private List<HippoCrisisInventoryTabData> m_TabDataList; // 0x130
	private List<HippoCrisisInventorySubTabData> m_SubTabDataList; // 0x138
	private HippoCrisisInventoryTab m_CurrentTab; // 0x140
	private HippoCrisisInventorySubTab m_CurrentSubTab; // 0x144
	private UIPopMenuSmallControler m_MarketPopMenuCtrl; // 0x148
	private UIHippoCrisisCommonTopCurrencyController m_CurrencyCtrl; // 0x150
	private UIHippoCrisisItemBriefBoxController m_ItemBriefBoxCtrl; // 0x158
	private HippoCrisisMarketPopMenuSort m_CurrentPopMenuSort; // 0x160
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0x168
	private List<HippoCrisisStoreItemData> m_CurrentShowItems; // 0x170
	private bool m_IsDecending; // 0x178
	private uint m_CurSelectStoreId; // 0x17C
	private uint m_CurSelectItemId; // 0x180
	private HippoCrisisStoreItemData m_CurStoreItemData; // 0x188
	private Dictionary<uint, string> m_PopMenuToKey; // 0x190

	// Methods

	// RVA: 0x1FB3A5C Offset: 0x1FB3A5C VA: 0x1FB3A5C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1FB3B08 Offset: 0x1FB3B08 VA: 0x1FB3B08 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1FB421C Offset: 0x1FB421C VA: 0x1FB421C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1FB4280 Offset: 0x1FB4280 VA: 0x1FB4280 Slot: 72
	public override EFrontendBGMType GetBGMType() { }

	// RVA: 0x1FB42E0 Offset: 0x1FB42E0 VA: 0x1FB42E0 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1FB4DC4 Offset: 0x1FB4DC4 VA: 0x1FB4DC4
	private void OnVaultBtnClick() { }

	// RVA: 0x1FB4F5C Offset: 0x1FB4F5C VA: 0x1FB4F5C
	private void OnBuyBtnClick() { }

	// RVA: 0x1FB4FC8 Offset: 0x1FB4FC8 VA: 0x1FB4FC8
	private void OnCloseBtnClick() { }

	// RVA: 0x1FB5160 Offset: 0x1FB5160 VA: 0x1FB5160
	private void OnSortFilterBtnClick() { }

	// RVA: 0x1FB5300 Offset: 0x1FB5300 VA: 0x1FB5300
	private void OnSelectStoreItem(HippoCrisisStoreItemData ctx) { }

	// RVA: 0x1FB5718 Offset: 0x1FB5718 VA: 0x1FB5718
	private void OnPurchaseSuccess(int purchaseMethod, bool needRefresh) { }

	// RVA: 0x1FB53A0 Offset: 0x1FB53A0 VA: 0x1FB53A0
	private void ShowItemBriefBox(bool show) { }

	// RVA: 0x1FB3FC0 Offset: 0x1FB3FC0 VA: 0x1FB3FC0
	private void InitCurrencyView() { }

	// RVA: 0x1FB40B4 Offset: 0x1FB40B4 VA: 0x1FB40B4
	private void InitCdnView() { }

	// RVA: 0x1FB439C Offset: 0x1FB439C VA: 0x1FB439C
	private void InitRightTab() { }

	// RVA: 0x1FB5B20 Offset: 0x1FB5B20 VA: 0x1FB5B20
	private void OnTabClick(HippoCrisisInventoryTab tab) { }

	// RVA: 0x1FB5BB8 Offset: 0x1FB5BB8 VA: 0x1FB5BB8
	private void SetSubTabView(HippoCrisisInventoryTab tab) { }

	// RVA: 0x1FB5E74 Offset: 0x1FB5E74 VA: 0x1FB5E74
	private void ShowSubTab(HippoCrisisInventoryTab parentTab) { }

	// RVA: 0x1FB6820 Offset: 0x1FB6820 VA: 0x1FB6820
	private void OnSubTabClick(HippoCrisisInventorySubTab tab) { }

	// RVA: 0x1FB68B4 Offset: 0x1FB68B4 VA: 0x1FB68B4
	private void ShowMarketItemsFilterByCurrentTab() { }

	// RVA: 0x1FB62B0 Offset: 0x1FB62B0 VA: 0x1FB62B0
	private void ShowMarketItemsFilterByCurrentSubTab() { }

	// RVA: 0x1FB58F0 Offset: 0x1FB58F0 VA: 0x1FB58F0
	private void UpdateMarketItems(bool byPurchase = false) { }

	// RVA: 0x1FB6E00 Offset: 0x1FB6E00 VA: 0x1FB6E00
	private void SortByPopMenu() { }

	// RVA: 0x1FB4A4C Offset: 0x1FB4A4C VA: 0x1FB4A4C
	private void InitSortPopMenu() { }

	// RVA: 0x1FB6F70 Offset: 0x1FB6F70 VA: 0x1FB6F70
	private void GeneratePopMenuData() { }

	// RVA: 0x1FB7598 Offset: 0x1FB7598 VA: 0x1FB7598
	private void OnPopMenuSelect(object data) { }

	// RVA: 0x1FB7684 Offset: 0x1FB7684 VA: 0x1FB7684 Slot: 77
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1FB783C Offset: 0x1FB783C VA: 0x1FB783C Slot: 78
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1FB78AC Offset: 0x1FB78AC VA: 0x1FB78AC Slot: 79
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1FB796C Offset: 0x1FB796C VA: 0x1FB796C Slot: 80
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1FB79F4 Offset: 0x1FB79F4 VA: 0x1FB79F4
	public int MarketItemDefaultSort(HippoCrisisStoreItemData a, HippoCrisisStoreItemData b) { }

	// RVA: 0x1FB7A88 Offset: 0x1FB7A88 VA: 0x1FB7A88
	public int MarketItemSortByLevel(HippoCrisisStoreItemData a, HippoCrisisStoreItemData b) { }

	// RVA: 0x1FB7BAC Offset: 0x1FB7BAC VA: 0x1FB7BAC
	public int MarketItemSortByPrice(HippoCrisisStoreItemData a, HippoCrisisStoreItemData b) { }

	// RVA: 0x1FB7CB8 Offset: 0x1FB7CB8 VA: 0x1FB7CB8
	public void .ctor() { }

	// RVA: 0x1FB7E50 Offset: 0x1FB7E50 VA: 0x1FB7E50
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1FB7E58 Offset: 0x1FB7E58 VA: 0x1FB7E58
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1FB7E60 Offset: 0x1FB7E60 VA: 0x1FB7E60
	public EFrontendBGMType <>iFixBaseProxy_GetBGMType() { }

	// RVA: 0x1FB7E68 Offset: 0x1FB7E68 VA: 0x1FB7E68
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }
}
