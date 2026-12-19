// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisPreStartController : UINavigationController, IEasyList, IUIHippoCrisisDragResponseController, IUIModelDataChangeObserver // TypeDefIndex: 16968
{

	// Fields
	private UIHippoCrisisPreStartView m_View; // 0x128
	private UIHippoCrisisItemBriefBoxController m_ItemBriefBoxController; // 0x130
	private List<HippoCrisisInventoryTabData> m_TabDataList; // 0x138
	private List<HippoCrisisInventorySubTabData> m_SubTabDataList; // 0x140
	private HippoCrisisInventoryTab m_CurrentTab; // 0x148
	private HippoCrisisInventorySubTab m_CurrentSubTab; // 0x14C
	private UIPopMenuSmallControler m_InventoryPopMenuCtrl; // 0x150
	private HippoCrisisPopMenuSort m_CurrentPopMenuSort; // 0x158
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0x160
	private List<HippoCrisisOutGameItemUIData> m_CurrentInventoryShowItems; // 0x168
	private List<HippoCrisisStoreItemData> m_CurrentStoreShowItems; // 0x170
	private bool m_CurrentStoreHasItems; // 0x178
	private UIHippoCrisisDragResponseContainer m_DragResponseContainer; // 0x180
	private ulong m_CurrentSelectID; // 0x188
	private bool m_CurrentSelectIsInventoryItem; // 0x190
	private UIHippoCrisisInventoryItemBigController m_SelectedItem; // 0x198
	private bool m_EnableEscape; // 0x1A0
	private HippoCrisisDragSourceInfo m_CurDragSourceInfo; // 0x1A8
	private IHippoCrisisBackPackItemUIData m_CurrentDragingItem; // 0x1D8
	private EDragReleaseResponseAreaType m_CurrentDragingItemFromArea; // 0x1E0
	private Transform m_EquipmentBriefBoxTransform; // 0x1E8
	private UIHippoCrisisCommonTopCurrencyController m_CurrencyCtrl; // 0x1F0
	public static Color NORMAL_COLOR; // 0x0
	public static Color HILIGHT_COLOR; // 0x10
	public static Color HILIGHT_COLOR_RED; // 0x20
	public static Color PROGRESS_COLOR_RED; // 0x30
	public static Color PROGRESS_COLOR_YELOW; // 0x40
	private bool m_NeedEnterRecommendPreset; // 0x1F8
	private UIHudHippoCrisisEquipmentContainerController m_EquipmentCtrl; // 0x200
	private uint m_CurrentDragItemWeight; // 0x208
	private uint m_CurrentDragItemValue; // 0x20C
	private uint m_CurrentQualityFilter; // 0x210
	private Vector2 SourceItemSize; // 0x214
	private Vector2 ItemSize; // 0x21C
	private Vector4 SourceItemMargin; // 0x224
	private Vector4 ItemMargin; // 0x234
	private Vector4 FilterItemSize; // 0x244
	private Vector4 FilterItemMargin; // 0x254

	// Properties
	public ulong CurrentSelectID { get; }
	public bool CurrentSelectIsInventoryItem { get; }

	// Methods

	// RVA: 0x2023198 Offset: 0x2023198 VA: 0x2023198
	public ulong get_CurrentSelectID() { }

	// RVA: 0x20231F8 Offset: 0x20231F8 VA: 0x20231F8
	public bool get_CurrentSelectIsInventoryItem() { }

	// RVA: 0x2023258 Offset: 0x2023258 VA: 0x2023258
	public static ResourceID GetResourceID() { }

	// RVA: 0x2023304 Offset: 0x2023304 VA: 0x2023304 Slot: 72
	public override EFrontendBGMType GetBGMType() { }

	// RVA: 0x2023364 Offset: 0x2023364 VA: 0x2023364 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20249E0 Offset: 0x20249E0 VA: 0x20249E0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2024A90 Offset: 0x2024A90 VA: 0x2024A90 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x2024C74 Offset: 0x2024C74 VA: 0x2024C74
	private void StartGuide() { }

	// RVA: 0x2024ED4 Offset: 0x2024ED4 VA: 0x2024ED4 Slot: 77
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2025044 Offset: 0x2025044 VA: 0x2025044 Slot: 78
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x20241C0 Offset: 0x20241C0 VA: 0x20241C0
	private void InitRightTabAndInventoryItems() { }

	// RVA: 0x20250B4 Offset: 0x20250B4 VA: 0x20250B4
	private void OnTabClick(HippoCrisisInventoryTab tab) { }

	// RVA: 0x2025140 Offset: 0x2025140 VA: 0x2025140
	private void SetSubTabView(HippoCrisisInventoryTab tab, bool needShowSubTab = true) { }

	// RVA: 0x202533C Offset: 0x202533C VA: 0x202533C
	private void ShowSubTab(HippoCrisisInventoryTab parentTab) { }

	// RVA: 0x2025804 Offset: 0x2025804 VA: 0x2025804
	private void OnSubTabClick(HippoCrisisInventorySubTab tab) { }

	// RVA: 0x2023F44 Offset: 0x2023F44 VA: 0x2023F44
	private void InitTable2Template() { }

	// RVA: 0x2025888 Offset: 0x2025888 VA: 0x2025888
	private void InitMarginData() { }

	// RVA: 0x2025784 Offset: 0x2025784 VA: 0x2025784
	private void UpdateInventoryShow() { }

	// RVA: 0x2025D54 Offset: 0x2025D54 VA: 0x2025D54
	private void ShowInventoryItemsFilterByCurrentSubTab() { }

	// RVA: 0x2026514 Offset: 0x2026514 VA: 0x2026514
	private void ShowInventoryItemsFilterByCurrentTab() { }

	// RVA: 0x2026BFC Offset: 0x2026BFC VA: 0x2026BFC
	private void UpdateInventoryItems(bool resetPos = true) { }

	// RVA: 0x2027524 Offset: 0x2027524 VA: 0x2027524
	public int MarketItemDefaultSort(HippoCrisisStoreItemData a, HippoCrisisStoreItemData b) { }

	// RVA: 0x20275B8 Offset: 0x20275B8 VA: 0x20275B8
	private bool CheckIsConsumable(MLCCIBBAOAN type) { }

	// RVA: 0x2027684 Offset: 0x2027684 VA: 0x2027684
	public void RefreshItemSelectState(bool isInventoryItem, ulong instIdOrStoreId, uint itemId) { }

	// RVA: 0x2027964 Offset: 0x2027964 VA: 0x2027964
	public void RefreshAllItemUnSelectState() { }

	// RVA: 0x2027BAC Offset: 0x2027BAC VA: 0x2027BAC
	private void BtnReponse(HippoCrisisDragOperationResult dragOperationResult, HippoCrisisDragSourceInfo info) { }

	// RVA: 0x2027CEC Offset: 0x2027CEC VA: 0x2027CEC
	private void CheckAndCloseBriefBox(HippoCrisisDragOperationResult dragOperationResult) { }

	// RVA: 0x2027D80 Offset: 0x2027D80 VA: 0x2027D80
	private void HideBriefBox() { }

	// RVA: 0x2027E64 Offset: 0x2027E64 VA: 0x2027E64
	public void EquipAfterPurchase() { }

	// RVA: 0x2028118 Offset: 0x2028118 VA: 0x2028118
	public void PutInBagAfterPurchase() { }

	// RVA: 0x20283DC Offset: 0x20283DC VA: 0x20283DC
	private void OnEquipBtnClick() { }

	// RVA: 0x20285B4 Offset: 0x20285B4 VA: 0x20285B4
	private void OnPutInBagBtnClick() { }

	// RVA: 0x2028794 Offset: 0x2028794 VA: 0x2028794
	private void OnBuyBtnClick() { }

	// RVA: 0x2028898 Offset: 0x2028898 VA: 0x2028898
	private void OnPurchaseSuccess(int purchaseMethod, bool flag1) { }

	// RVA: 0x2028CCC Offset: 0x2028CCC VA: 0x2028CCC
	private void OnClosePurchaseSuccessWnd() { }

	// RVA: 0x2029088 Offset: 0x2029088 VA: 0x2029088
	private void OnClosePurchaseSuccessWndFastEquip() { }

	// RVA: 0x20290E4 Offset: 0x20290E4 VA: 0x20290E4
	private void TrySelectInventoryItem(UiHippoCrisisSelectPrestartpageInventoryItemContext ctx) { }

	// RVA: 0x2029764 Offset: 0x2029764 VA: 0x2029764
	private void OnClickEquipment(int slot, bool isEmpty) { }

	// RVA: 0x2029E18 Offset: 0x2029E18 VA: 0x2029E18
	private void OnClickCostItem(bool isEmpty) { }

	// RVA: 0x202A494 Offset: 0x202A494 VA: 0x202A494
	private void OnClickAttach(UiHippoCrisisClickAttachContext ctx) { }

	// RVA: 0x202AB54 Offset: 0x202AB54 VA: 0x202AB54
	private void OnNaviToSpecifiedTab(HippoCrisisInventoryTab naviTab, HippoCrisisInventorySubTab naviSubTab) { }

	// RVA: 0x202AF0C Offset: 0x202AF0C VA: 0x202AF0C
	private void OnBlackMarketFilterSelect(uint currentFilterSelect) { }

	// RVA: 0x202488C Offset: 0x202488C VA: 0x202488C
	private void InitTopRightBar() { }

	// RVA: 0x202B358 Offset: 0x202B358 VA: 0x202B358
	private void OnCloseBtnClick() { }

	// RVA: 0x202B490 Offset: 0x202B490 VA: 0x202B490
	private void OnHelpBtnClick() { }

	// RVA: 0x202B598 Offset: 0x202B598 VA: 0x202B598
	private void ShowItemBriefBox(UiHippoCrisisShowItemBriefboxContext ctx) { }

	// RVA: 0x2024128 Offset: 0x2024128 VA: 0x2024128
	private void InitDragContainerInfo() { }

	// RVA: 0x202BB4C Offset: 0x202BB4C VA: 0x202BB4C Slot: 79
	public HippoCrisisDragOperationResult HippoCrisisDragResponseCB(HippoCrisisDragSourceInfo hippoCrisisDragSourceInfo, EDragReleaseResponseAreaType areaType) { }

	// RVA: 0x202C1B8 Offset: 0x202C1B8 VA: 0x202C1B8
	private void UpdateCurrentShowItems(HippoCrisisOutGameItemUIData data, bool isAdd) { }

	// RVA: 0x202C3CC Offset: 0x202C3CC VA: 0x202C3CC
	private void OnDragStart(UiHippoCrisisDragStartContext ctx) { }

	// RVA: 0x202C938 Offset: 0x202C938 VA: 0x202C938
	private void ShowInventoryWhenStartDrag() { }

	// RVA: 0x202CD78 Offset: 0x202CD78 VA: 0x202CD78
	private void OnDragEnd() { }

	// RVA: 0x202CE28 Offset: 0x202CE28 VA: 0x202CE28
	private void OnDragOver(int value) { }

	// RVA: 0x202D314 Offset: 0x202D314 VA: 0x202D314
	private void OnDragOut(int value) { }

	// RVA: 0x202D500 Offset: 0x202D500 VA: 0x202D500
	private void OnDragToOtherAreaSuccess(UiHippoCrisisInventoryDragToOtherareaSuccessContext ctx) { }

	// RVA: 0x202C034 Offset: 0x202C034 VA: 0x202C034
	private void OnDragToInventorySuccess(HippoCrisisOutGameItemUIData ctx) { }

	// RVA: 0x202DD34 Offset: 0x202DD34 VA: 0x202DD34
	private void OnSplitItemInInventory(UiHippoCrisisInventoryItemSplitContext ctx) { }

	// RVA: 0x202E0C8 Offset: 0x202E0C8 VA: 0x202E0C8
	private void OnConfirmPreStartClick() { }

	// RVA: 0x202E880 Offset: 0x202E880 VA: 0x202E880
	private void OnRecommendLoadoutBtnClick() { }

	// RVA: 0x2024B4C Offset: 0x2024B4C VA: 0x2024B4C
	private void RefreshFreeBuyTips() { }

	// RVA: 0x202EA6C Offset: 0x202EA6C VA: 0x202EA6C Slot: 75
	public override bool IgnoreEsc() { }

	// RVA: 0x202EB20 Offset: 0x202EB20 VA: 0x202EB20 Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x202F024 Offset: 0x202F024 VA: 0x202F024 Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x202F0B4 Offset: 0x202F0B4 VA: 0x202F0B4
	public void .ctor() { }

	// RVA: 0x202F13C Offset: 0x202F13C VA: 0x202F13C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x202F218 Offset: 0x202F218 VA: 0x202F218
	private UITable2.IUITable2Item <InitTable2Template>b__50_0() { }

	[CompilerGenerated]
	// RVA: 0x202F2CC Offset: 0x202F2CC VA: 0x202F2CC
	private UITable2.IUITable2Item <InitTable2Template>b__50_1() { }

	[CompilerGenerated]
	// RVA: 0x202F380 Offset: 0x202F380 VA: 0x202F380
	private UITable2.IUITable2Item <InitTable2Template>b__50_2() { }

	[CompilerGenerated]
	// RVA: 0x202F434 Offset: 0x202F434 VA: 0x202F434
	private UITable2.IUITable2Item <InitTable2Template>b__50_3() { }

	[CompilerGenerated]
	// RVA: 0x202F4E8 Offset: 0x202F4E8 VA: 0x202F4E8
	private void <OnPurchaseSuccess>b__74_0() { }

	[CompilerGenerated]
	// RVA: 0x202F4EC Offset: 0x202F4EC VA: 0x202F4EC
	private void <OnPurchaseSuccess>b__74_1() { }

	// RVA: 0x202F548 Offset: 0x202F548 VA: 0x202F548
	public EFrontendBGMType <>iFixBaseProxy_GetBGMType() { }

	// RVA: 0x202F550 Offset: 0x202F550 VA: 0x202F550
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x202F558 Offset: 0x202F558 VA: 0x202F558
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x202F560 Offset: 0x202F560 VA: 0x202F560
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x202F568 Offset: 0x202F568 VA: 0x202F568
	public bool <>iFixBaseProxy_IgnoreEsc() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum HippoCrisisPreStartTemplate // TypeDefIndex: 16965
{

	// Fields
	public int value__; // 0x0
	public const UIHippoCrisisPreStartController.HippoCrisisPreStartTemplate Source = 0;
	public const UIHippoCrisisPreStartController.HippoCrisisPreStartTemplate InventoryItem = 1;
	public const UIHippoCrisisPreStartController.HippoCrisisPreStartTemplate BlackMarketItem = 2;
	public const UIHippoCrisisPreStartController.HippoCrisisPreStartTemplate BlackMarketFilterItem = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass95_0 // TypeDefIndex: 16966
{

	// Fields
	public HippoCrisisOutGameItemUIData removeData; // 0x10

	// Methods

	// RVA: 0x202DD2C Offset: 0x202DD2C VA: 0x202DD2C
	public void .ctor() { }

	// RVA: 0x202F570 Offset: 0x202F570 VA: 0x202F570
	internal bool <OnDragToOtherAreaSuccess>b__0(HippoCrisisOutGameItemUIData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass97_0 // TypeDefIndex: 16967
{

	// Fields
	public HippoCrisisOutGameItemUIData item; // 0x10

	// Methods

	// RVA: 0x202E0C0 Offset: 0x202E0C0 VA: 0x202E0C0
	public void .ctor() { }

	// RVA: 0x202F5BC Offset: 0x202F5BC VA: 0x202F5BC
	internal bool <OnSplitItemInInventory>b__0(HippoCrisisOutGameItemUIData a) { }

	// RVA: 0x202F608 Offset: 0x202F608 VA: 0x202F608
	internal bool <OnSplitItemInInventory>b__1(HippoCrisisOutGameItemUIData a) { }
}
