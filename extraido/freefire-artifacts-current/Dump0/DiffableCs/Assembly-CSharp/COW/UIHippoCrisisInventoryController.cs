// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisInventoryController : UINavigationController, IEasyList, IUIModelDataChangeObserver, IUIHippoCrisisDragResponseController // TypeDefIndex: 24050
{

	// Fields
	private UIHippoCrisisInventoryView m_View; // 0x128
	private List<HippoCrisisInventoryTabData> m_TabDataList; // 0x130
	private List<HippoCrisisInventorySubTabData> m_SubTabDataList; // 0x138
	private HippoCrisisInventoryTab m_CurrentTab; // 0x140
	private HippoCrisisInventorySubTab m_CurrentSubTab; // 0x144
	private UIPopMenuSmallControler m_InventoryPopMenuCtrl; // 0x148
	private UIHippoCrisisItemBriefBoxController m_ItemBriefBoxCtrl; // 0x150
	private HippoCrisisPopMenuSort m_CurrentPopMenuSort; // 0x158
	private Transform m_EquipmentBriefBoxTransform; // 0x160
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0x168
	private List<HippoCrisisOutGameItemUIData> m_CurrentInventoryShowItems; // 0x170
	private UIHippoCrisisDragResponseContainer m_DragResponseContainer; // 0x178
	private IHippoCrisisBackPackItemUIData m_CurrentDragingItem; // 0x180
	private UIHippoCrisisCommonTopCurrencyController m_CurrencyCtrl; // 0x188
	public static Color NORMAL_COLOR; // 0x0
	public static Color HILIGHT_COLOR; // 0x10
	public static Color HILIGHT_COLOR_RED; // 0x20
	public static Color PROGRESS_COLOR_RED; // 0x30
	public static Color PROGRESS_COLOR_YELOW; // 0x40
	public static Color PROGRESS_INVENTORY_WHITE; // 0x50
	private bool m_IsSelling; // 0x190
	private bool m_IsDecending; // 0x191
	private uint m_SelectedSellingValue; // 0x194
	private bool m_IsSelectAll; // 0x198
	private uint m_CurrentDragItemWeight; // 0x19C
	private uint m_CurrentDragItemValue; // 0x1A0
	private UIHudHippoCrisisEquipmentContainerController m_EquipmentContainerCtrl; // 0x1A8
	private Dictionary<uint, string> m_PopMenuToKey; // 0x1B0
	private int m_NextGuideStep; // 0x1B8
	private uint m_GuideDelayCall; // 0x1BC

	// Methods

	// RVA: 0x4250600 Offset: 0x4250600 VA: 0x4250600
	public static ResourceID GetResourceID() { }

	// RVA: 0x42506AC Offset: 0x42506AC VA: 0x42506AC Slot: 72
	public override EFrontendBGMType GetBGMType() { }

	// RVA: 0x425070C Offset: 0x425070C VA: 0x425070C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x42529E4 Offset: 0x42529E4 VA: 0x42529E4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4252B00 Offset: 0x4252B00 VA: 0x4252B00 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x4252BAC Offset: 0x4252BAC VA: 0x4252BAC Slot: 77
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x4252D64 Offset: 0x4252D64 VA: 0x4252D64 Slot: 78
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x4251468 Offset: 0x4251468 VA: 0x4251468
	private void CheckGuideState() { }

	// RVA: 0x4252DD4 Offset: 0x4252DD4 VA: 0x4252DD4
	private void StartGuideByEvent() { }

	// RVA: 0x42524D0 Offset: 0x42524D0 VA: 0x42524D0
	private void StartGuide(bool init = false) { }

	// RVA: 0x4252E38 Offset: 0x4252E38 VA: 0x4252E38
	private void ScrowAndGuideItem(NewbieGuideId guideId, bool init) { }

	// RVA: 0x42515C4 Offset: 0x42515C4 VA: 0x42515C4
	private void InitRightTabAndInventoryItems() { }

	// RVA: 0x42535A8 Offset: 0x42535A8 VA: 0x42535A8
	private void OnTabClick(HippoCrisisInventoryTab tab) { }

	// RVA: 0x4253630 Offset: 0x4253630 VA: 0x4253630
	private void SetSubTabView(HippoCrisisInventoryTab tab) { }

	// RVA: 0x4253848 Offset: 0x4253848 VA: 0x4253848
	private void ShowSubTab(HippoCrisisInventoryTab parentTab) { }

	// RVA: 0x4253D10 Offset: 0x4253D10 VA: 0x4253D10
	private void OnSubTabClick(HippoCrisisInventorySubTab tab) { }

	// RVA: 0x4252004 Offset: 0x4252004 VA: 0x4252004
	private void InitTopRightBar() { }

	// RVA: 0x4253D94 Offset: 0x4253D94 VA: 0x4253D94
	private void OnCloseBtnClick() { }

	// RVA: 0x4253E54 Offset: 0x4253E54 VA: 0x4253E54
	private void OnHelpBtnClick() { }

	// RVA: 0x4253C90 Offset: 0x4253C90 VA: 0x4253C90
	private void UpdateInventoryShow() { }

	// RVA: 0x4253F5C Offset: 0x4253F5C VA: 0x4253F5C
	private void ShowInventoryItemsFilterByCurrentSubTab() { }

	// RVA: 0x4254420 Offset: 0x4254420 VA: 0x4254420
	private void ShowInventoryItemsFilterByCurrentTab() { }

	// RVA: 0x4254980 Offset: 0x4254980 VA: 0x4254980
	private void UpdateInventoryItems(bool autoResetScroll = true) { }

	// RVA: 0x4252158 Offset: 0x4252158 VA: 0x4252158
	private void InitSortPopMenu() { }

	// RVA: 0x4251C34 Offset: 0x4251C34 VA: 0x4251C34
	private void RefreshCapacity() { }

	// RVA: 0x4254FA4 Offset: 0x4254FA4 VA: 0x4254FA4
	private void GeneratePopMenuData() { }

	// RVA: 0x4255580 Offset: 0x4255580 VA: 0x4255580
	private void OnPopMenuSelect(object data) { }

	// RVA: 0x4254E34 Offset: 0x4254E34 VA: 0x4254E34
	private void SortByPopMenu() { }

	// RVA: 0x425566C Offset: 0x425566C VA: 0x425566C
	private void OnSortFilterBtnClick() { }

	// RVA: 0x425580C Offset: 0x425580C VA: 0x425580C
	private void OnAddCapacityBtnClick() { }

	// RVA: 0x42559F4 Offset: 0x42559F4 VA: 0x42559F4
	private void OnClickEquipment(int slot, bool isEmpty) { }

	// RVA: 0x4255D64 Offset: 0x4255D64 VA: 0x4255D64
	private void OnClickCostItem(bool isEmpty) { }

	// RVA: 0x425609C Offset: 0x425609C VA: 0x425609C
	private void OnClickAttach(UiHippoCrisisClickAttachContext ctx) { }

	// RVA: 0x4251F6C Offset: 0x4251F6C VA: 0x4251F6C
	private void InitDragContainerInfo() { }

	// RVA: 0x4256420 Offset: 0x4256420 VA: 0x4256420 Slot: 81
	public HippoCrisisDragOperationResult HippoCrisisDragResponseCB(HippoCrisisDragSourceInfo hippoCrisisDragSourceInfo, EDragReleaseResponseAreaType areaType) { }

	// RVA: 0x4256A8C Offset: 0x4256A8C VA: 0x4256A8C
	private void UpdateCurrentShowItems(HippoCrisisOutGameItemUIData data, bool isAdd) { }

	// RVA: 0x4256CA0 Offset: 0x4256CA0 VA: 0x4256CA0
	private void OnDragStart(UiHippoCrisisDragStartContext ctx) { }

	// RVA: 0x4257208 Offset: 0x4257208 VA: 0x4257208
	private void OnDragEnd() { }

	// RVA: 0x42572B8 Offset: 0x42572B8 VA: 0x42572B8
	private void OnDragOver(int value) { }

	// RVA: 0x4257778 Offset: 0x4257778 VA: 0x4257778
	private void OnDragOut(int value) { }

	// RVA: 0x4257950 Offset: 0x4257950 VA: 0x4257950
	private void OnDragToOtherAreaSuccess(UiHippoCrisisInventoryDragToOtherareaSuccessContext ctx) { }

	// RVA: 0x4256908 Offset: 0x4256908 VA: 0x4256908
	private void OnDragToInventorySuccess(HippoCrisisOutGameItemUIData ctx) { }

	// RVA: 0x4257F78 Offset: 0x4257F78 VA: 0x4257F78
	private void OnSplitItemInInventory(UiHippoCrisisInventoryItemSplitContext ctx) { }

	// RVA: 0x425830C Offset: 0x425830C VA: 0x425830C Slot: 75
	public override bool IgnoreEsc() { }

	// RVA: 0x42583C0 Offset: 0x42583C0 VA: 0x42583C0 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x4258828 Offset: 0x4258828 VA: 0x4258828
	private void OnSellBtnClick() { }

	// RVA: 0x4253238 Offset: 0x4253238 VA: 0x4253238
	private void EnterSelling() { }

	// RVA: 0x42585A0 Offset: 0x42585A0 VA: 0x42585A0
	private void ExitSelling() { }

	// RVA: 0x4254B90 Offset: 0x4254B90 VA: 0x4254B90
	private void RefreshSelectAll() { }

	// RVA: 0x4258B90 Offset: 0x4258B90 VA: 0x4258B90
	private void OnSellAllBtnClick() { }

	// RVA: 0x4258F24 Offset: 0x4258F24 VA: 0x4258F24
	private void OnBatchSellBtnClick() { }

	// RVA: 0x4259288 Offset: 0x4259288 VA: 0x4259288
	private void OnSellMaterialBtnClick() { }

	// RVA: 0x42594D8 Offset: 0x42594D8 VA: 0x42594D8
	private void RefreshDataOnly() { }

	// RVA: 0x4258A94 Offset: 0x4258A94 VA: 0x4258A94
	private void RefreshCloseButtonSprite() { }

	// RVA: 0x4259708 Offset: 0x4259708 VA: 0x4259708
	private void OnItemSelectedSell(UiHippoCrisisInventorySellSelectContext ctx) { }

	// RVA: 0x4259904 Offset: 0x4259904 VA: 0x4259904
	private void OnSellMaskClick() { }

	// RVA: 0x4259A68 Offset: 0x4259A68 VA: 0x4259A68
	private void ShowItemBriefBox(UiHippoCrisisShowItemBriefboxContext ctx) { }

	// RVA: 0x4259F38 Offset: 0x4259F38 VA: 0x4259F38
	private void OnMarketBtnClick() { }

	// RVA: 0x425A128 Offset: 0x425A128 VA: 0x425A128
	private void OnPurchaseSuccess(int purchaseMethod, bool flag1) { }

	// RVA: 0x425A1F0 Offset: 0x425A1F0 VA: 0x425A1F0 Slot: 79
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x425A638 Offset: 0x425A638 VA: 0x425A638 Slot: 80
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x425A6C8 Offset: 0x425A6C8 VA: 0x425A6C8
	public void HPInventoryHandDragBackpackGuide(Transform item, int width, int height) { }

	// RVA: 0x425AA3C Offset: 0x425AA3C VA: 0x425AA3C
	private void OnDragSuccess() { }

	// RVA: 0x425AB10 Offset: 0x425AB10 VA: 0x425AB10
	public void .ctor() { }

	// RVA: 0x425ACB8 Offset: 0x425ACB8 VA: 0x425ACB8
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x425ADB4 Offset: 0x425ADB4 VA: 0x425ADB4
	private void <StartGuide>b__39_0() { }

	[CompilerGenerated]
	// RVA: 0x425AEA4 Offset: 0x425AEA4 VA: 0x425AEA4
	private void <StartGuide>b__39_1() { }

	[CompilerGenerated]
	// RVA: 0x425AF08 Offset: 0x425AF08 VA: 0x425AF08
	private void <StartGuide>b__39_2() { }

	[CompilerGenerated]
	// RVA: 0x425AFD8 Offset: 0x425AFD8 VA: 0x425AFD8
	private void <StartGuide>b__39_3() { }

	// RVA: 0x425B0A8 Offset: 0x425B0A8 VA: 0x425B0A8
	public EFrontendBGMType <>iFixBaseProxy_GetBGMType() { }

	// RVA: 0x425B0B0 Offset: 0x425B0B0 VA: 0x425B0B0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x425B0B8 Offset: 0x425B0B8 VA: 0x425B0B8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x425B0C0 Offset: 0x425B0C0 VA: 0x425B0C0
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x425B0C8 Offset: 0x425B0C8 VA: 0x425B0C8
	public bool <>iFixBaseProxy_IgnoreEsc() { }

	// RVA: 0x425B0D0 Offset: 0x425B0D0 VA: 0x425B0D0
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_0 // TypeDefIndex: 24047
{

	// Fields
	public UIHippoCrisisInventoryController <>4__this; // 0x10
	public ulong guideItemUniqueId; // 0x18
	public bool init; // 0x20
	public int itemId; // 0x24
	public int index; // 0x28

	// Methods

	// RVA: 0x4253598 Offset: 0x4253598 VA: 0x4253598
	public void .ctor() { }

	// RVA: 0x425B0D8 Offset: 0x425B0D8 VA: 0x425B0D8
	internal bool <ScrowAndGuideItem>b__0(HippoCrisisOutGameItemUIData x) { }

	// RVA: 0x425B118 Offset: 0x425B118 VA: 0x425B118
	internal void <ScrowAndGuideItem>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass70_0 // TypeDefIndex: 24048
{

	// Fields
	public HippoCrisisOutGameItemUIData removeData; // 0x10

	// Methods

	// RVA: 0x4257F70 Offset: 0x4257F70 VA: 0x4257F70
	public void .ctor() { }

	// RVA: 0x425B280 Offset: 0x425B280 VA: 0x425B280
	internal bool <OnDragToOtherAreaSuccess>b__0(HippoCrisisOutGameItemUIData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass72_0 // TypeDefIndex: 24049
{

	// Fields
	public HippoCrisisOutGameItemUIData item; // 0x10

	// Methods

	// RVA: 0x4258304 Offset: 0x4258304 VA: 0x4258304
	public void .ctor() { }

	// RVA: 0x425B2CC Offset: 0x425B2CC VA: 0x425B2CC
	internal bool <OnSplitItemInInventory>b__0(HippoCrisisOutGameItemUIData a) { }

	// RVA: 0x425B318 Offset: 0x425B318 VA: 0x425B318
	internal bool <OnSplitItemInInventory>b__1(HippoCrisisOutGameItemUIData a) { }
}
