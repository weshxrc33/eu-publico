// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILadderMatchExchangeMallWndController : UIPreviewNavigationController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 17288
{

	// Fields
	private UILadderMatchExchangeMallView m_View; // 0x150
	private UIModelMall m_ModelMall; // 0x158
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0x160
	private UIModelLadderMatch m_ModelLadderMatchBR; // 0x168
	private UIModelCSLadderMatch m_ModelLadderMatchCS; // 0x170
	private UIModelInventory m_ModelInventory; // 0x178
	private int m_DisplayListColumnCnt; // 0x180
	private uint m_CurrentItemCSRankLimit; // 0x184
	private uint m_CurrentItemBRRankLimit; // 0x188
	private List<ExchangeStoreItemDesc> m_CurrentSeasonItemList; // 0x190
	private List<ExchangeStoreItemDesc> m_PreviousSeasonItemList; // 0x198
	private ExchangeStoreItemDesc m_CurrentSelectItemDesc; // 0x1A0
	private ExchangeStoreItemDesc m_NullStoreItem; // 0x1A8
	private RankExchangeDisplayDesc m_ExchangeStoreDisplayItem; // 0x1B0
	private const string RANK_PREFIX = "Rank_";
	private UILadderMatchExchangeMallWndController.EMallDisplayType m_CurrentDisplayMode; // 0x1B8
	private UILadderMatchExchangeMallWndController.EExchangeItemState m_CurrentSelectItemState; // 0x1BC
	private bool m_HasSelectItemBefore; // 0x1C0

	// Methods

	// RVA: 0x21A2AA0 Offset: 0x21A2AA0 VA: 0x21A2AA0
	public static ResourceID GetResourceID() { }

	// RVA: 0x21A2B4C Offset: 0x21A2B4C VA: 0x21A2B4C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x21A3120 Offset: 0x21A3120 VA: 0x21A3120 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x21A3610 Offset: 0x21A3610 VA: 0x21A3610 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x21A369C Offset: 0x21A369C VA: 0x21A369C Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x21A3704 Offset: 0x21A3704 VA: 0x21A3704 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x21A3764 Offset: 0x21A3764 VA: 0x21A3764
	private void RefreshStoreItemEasyList(List<ExchangeStoreItemDesc> dataList, UILadderMatchExchangeMallWndController.EMallDisplayType displayType) { }

	// RVA: 0x21A40B0 Offset: 0x21A40B0 VA: 0x21A40B0
	private void RefreshCurrencyCount() { }

	// RVA: 0x21A3454 Offset: 0x21A3454 VA: 0x21A3454
	public void InitDataAndUI() { }

	// RVA: 0x21A4820 Offset: 0x21A4820 VA: 0x21A4820
	public void InitSeasonBGCDN() { }

	// RVA: 0x21A416C Offset: 0x21A416C VA: 0x21A416C
	public void UpdateLatestExchangeItemData() { }

	// RVA: 0x21A4684 Offset: 0x21A4684 VA: 0x21A4684
	public void InitNullStoreItem() { }

	// RVA: 0x21A3F38 Offset: 0x21A3F38 VA: 0x21A3F38
	public void AddNullDataToRankExchangeStoreList(int num, List<ExchangeStoreItemDesc> list) { }

	// RVA: 0x21A4750 Offset: 0x21A4750 VA: 0x21A4750
	private void InitStoreDisplayMode() { }

	// RVA: 0x21A4BDC Offset: 0x21A4BDC VA: 0x21A4BDC
	private void RefreshToggleView() { }

	// RVA: 0x21A4B10 Offset: 0x21A4B10 VA: 0x21A4B10
	private void OnSelectNormalToggle() { }

	// RVA: 0x21A3544 Offset: 0x21A3544 VA: 0x21A3544
	private void OnSelectPreviousSeasonToggle() { }

	// RVA: 0x21A4DCC Offset: 0x21A4DCC VA: 0x21A4DCC
	private void OnExchangeItemClickEventReceive(UiLadderMatchExchangemallItemClickContext ctx) { }

	// RVA: 0x21A4900 Offset: 0x21A4900 VA: 0x21A4900
	private void RefreshCurrentItemView(ExchangeStoreItemDesc desc) { }

	// RVA: 0x21A59B4 Offset: 0x21A59B4 VA: 0x21A59B4
	private bool IsUniqueItem(uint itemID) { }

	// RVA: 0x21A5A88 Offset: 0x21A5A88 VA: 0x21A5A88
	private bool IsItemOwn(uint itemID) { }

	// RVA: 0x21A4E4C Offset: 0x21A4E4C VA: 0x21A4E4C
	private void UpdateCurrentSelectItemState(ExchangeStoreItemDesc desc) { }

	// RVA: 0x21A5B88 Offset: 0x21A5B88 VA: 0x21A5B88
	private void ShowNormalPurchaseBG(bool value) { }

	// RVA: 0x21A50E4 Offset: 0x21A50E4 VA: 0x21A50E4
	private void UpdateLimitedCountLabel(ExchangeStoreItemDesc exchangeItemDesc) { }

	// RVA: 0x21A54E0 Offset: 0x21A54E0 VA: 0x21A54E0
	private void UpdateExchangeBtnView(UILadderMatchExchangeMallWndController.EExchangeItemState state) { }

	// RVA: 0x21A5CB4 Offset: 0x21A5CB4 VA: 0x21A5CB4
	private void OnExchangeBtnClick() { }

	// RVA: 0x21A6594 Offset: 0x21A6594 VA: 0x21A6594
	private void OnRuleBtnClick() { }

	// RVA: 0x21A640C Offset: 0x21A640C VA: 0x21A640C
	private void ShowExchangePurchasePopupWnd(ExchangeStoreItemDesc itemDesc) { }

	// RVA: 0x21A6798 Offset: 0x21A6798 VA: 0x21A6798 Slot: 120
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x21A6824 Offset: 0x21A6824 VA: 0x21A6824 Slot: 119
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x21A6C84 Offset: 0x21A6C84 VA: 0x21A6C84 Slot: 122
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x21A6CF4 Offset: 0x21A6CF4 VA: 0x21A6CF4 Slot: 121
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x21A6DF0 Offset: 0x21A6DF0 VA: 0x21A6DF0
	public void .ctor() { }

	// RVA: 0x21A6F0C Offset: 0x21A6F0C VA: 0x21A6F0C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x21A6F14 Offset: 0x21A6F14 VA: 0x21A6F14
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x21A6F1C Offset: 0x21A6F1C VA: 0x21A6F1C
	public void <>iFixBaseProxy_OnNavigationClosed() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EMallDisplayType // TypeDefIndex: 17284
{

	// Fields
	public int value__; // 0x0
	public const UILadderMatchExchangeMallWndController.EMallDisplayType HIDESEASONTOGGLE = 0;
	public const UILadderMatchExchangeMallWndController.EMallDisplayType CURRENTSEASON = 1;
	public const UILadderMatchExchangeMallWndController.EMallDisplayType PERVIOUSSEASON = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EExchangeItemState // TypeDefIndex: 17285
{

	// Fields
	public int value__; // 0x0
	public const UILadderMatchExchangeMallWndController.EExchangeItemState OWNITEM_CAN_PURCHASE = 0;
	public const UILadderMatchExchangeMallWndController.EExchangeItemState OWNITEM_NO_PURCHASE = 1;
	public const UILadderMatchExchangeMallWndController.EExchangeItemState NO_OWNITEM_NO_PURCHASE = 2;
	public const UILadderMatchExchangeMallWndController.EExchangeItemState NO_REACH_CS_RANKLIMIT = 3;
	public const UILadderMatchExchangeMallWndController.EExchangeItemState NO_REACH_BR_RANKLIMIT = 4;
	public const UILadderMatchExchangeMallWndController.EExchangeItemState NO_REACH_BR_CS_RANKLIMIT = 5;
	public const UILadderMatchExchangeMallWndController.EExchangeItemState NO_OWNITEM_CAN_PURCHASE = 6;
	public const UILadderMatchExchangeMallWndController.EExchangeItemState NO_ITEM_SELECT = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 17286
{

	// Fields
	public uint itemID; // 0x10

	// Methods

	// RVA: 0x21A353C Offset: 0x21A353C VA: 0x21A353C
	public void .ctor() { }

	// RVA: 0x21A6F24 Offset: 0x21A6F24 VA: 0x21A6F24
	internal bool <OnNavigationShowed>b__0(ExchangeStoreItemDesc item) { }

	// RVA: 0x21A6F48 Offset: 0x21A6F48 VA: 0x21A6F48
	internal bool <OnNavigationShowed>b__1(ExchangeStoreItemDesc item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass49_0 // TypeDefIndex: 17287
{

	// Fields
	public uint selectItemID; // 0x10

	// Methods

	// RVA: 0x21A6C7C Offset: 0x21A6C7C VA: 0x21A6C7C
	public void .ctor() { }

	// RVA: 0x21A6F6C Offset: 0x21A6F6C VA: 0x21A6F6C
	internal bool <OnDataChanged>b__0(ExchangeStoreItemDesc t) { }

	// RVA: 0x21A6F90 Offset: 0x21A6F90 VA: 0x21A6F90
	internal bool <OnDataChanged>b__1(ExchangeStoreItemDesc t) { }

	// RVA: 0x21A6FB4 Offset: 0x21A6FB4 VA: 0x21A6FB4
	internal bool <OnDataChanged>b__2(ExchangeStoreItemDesc t) { }

	// RVA: 0x21A6FD8 Offset: 0x21A6FD8 VA: 0x21A6FD8
	internal bool <OnDataChanged>b__3(ExchangeStoreItemDesc t) { }
}
