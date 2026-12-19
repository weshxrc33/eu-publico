// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHGExchangeMallController : UIPreviewNavigationController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 17003
{

	// Fields
	private UIHGExchangeMallView m_View; // 0x150
	private UIModelMall m_ModelMall; // 0x158
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0x160
	private UIModelInventory m_ModelInventory; // 0x168
	private List<ExchangeStoreItemDesc> m_CurrentSeasonItemList; // 0x170
	private List<ExchangeStoreItemDesc> m_PreviousSeasonItemList; // 0x178
	private ExchangeStoreItemDesc m_CurrentSelectItemDesc; // 0x180
	private bool m_HasProcessData; // 0x188
	private const uint PVE_RANK_STORE_ID = 113;
	private UIHGExchangeMallController.EMallDisplayType m_CurrentDisplayMode; // 0x18C
	private UIHGExchangeMallController.EExchangeItemState m_CurrentSelectItemState; // 0x190

	// Methods

	// RVA: 0x2045730 Offset: 0x2045730 VA: 0x2045730
	public static ResourceID GetResourceID() { }

	// RVA: 0x20457DC Offset: 0x20457DC VA: 0x20457DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2045DA0 Offset: 0x2045DA0 VA: 0x2045DA0 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x2045EF8 Offset: 0x2045EF8 VA: 0x2045EF8 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x2045F84 Offset: 0x2045F84 VA: 0x2045F84 Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x2045FEC Offset: 0x2045FEC VA: 0x2045FEC Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x204604C Offset: 0x204604C VA: 0x204604C
	private void RefreshStoreItemEasyList(UIHGExchangeMallController.EMallDisplayType displayType) { }

	// RVA: 0x2046308 Offset: 0x2046308 VA: 0x2046308
	private int CompareStoreItems(ExchangeStoreItemDesc x, ExchangeStoreItemDesc y) { }

	// RVA: 0x2046424 Offset: 0x2046424 VA: 0x2046424
	private void RefreshCurrencyCount() { }

	// RVA: 0x2045E78 Offset: 0x2045E78 VA: 0x2045E78
	public void SetViewData() { }

	// RVA: 0x2046604 Offset: 0x2046604 VA: 0x2046604
	private void RefreshToggleView() { }

	// RVA: 0x204695C Offset: 0x204695C VA: 0x204695C
	private void OnSelectNormalToggle() { }

	// RVA: 0x2046A20 Offset: 0x2046A20 VA: 0x2046A20
	private void OnSelectPreviousSeasonToggle() { }

	// RVA: 0x2046AE8 Offset: 0x2046AE8 VA: 0x2046AE8
	private void OnExchangeItemClickEventReceive(UiLadderMatchExchangemallItemClickContext ctx) { }

	// RVA: 0x20467F4 Offset: 0x20467F4 VA: 0x20467F4
	private void RefreshCurrentItemView(ExchangeStoreItemDesc desc) { }

	// RVA: 0x20472D4 Offset: 0x20472D4 VA: 0x20472D4
	private bool IsUniqueItem(uint itemID) { }

	// RVA: 0x20473A8 Offset: 0x20473A8 VA: 0x20473A8
	private bool IsItemOwn(uint itemID) { }

	// RVA: 0x2046B68 Offset: 0x2046B68 VA: 0x2046B68
	private void UpdateCurrentSelectItemState(ExchangeStoreItemDesc desc) { }

	// RVA: 0x20474A8 Offset: 0x20474A8 VA: 0x20474A8
	private void ShowNormalPurchaseBG(bool value) { }

	// RVA: 0x2046CE0 Offset: 0x2046CE0 VA: 0x2046CE0
	private void UpdateLimitedCountLabel(ExchangeStoreItemDesc exchangeItemDesc) { }

	// RVA: 0x20470DC Offset: 0x20470DC VA: 0x20470DC
	private void UpdateExchangeBtnView(UIHGExchangeMallController.EExchangeItemState state) { }

	// RVA: 0x20475D4 Offset: 0x20475D4 VA: 0x20475D4
	private void OnExchangeBtnClick() { }

	// RVA: 0x2047B14 Offset: 0x2047B14 VA: 0x2047B14
	private void OnRuleBtnClick() { }

	// RVA: 0x204798C Offset: 0x204798C VA: 0x204798C
	private void ShowExchangePurchasePopupWnd(ExchangeStoreItemDesc itemDesc) { }

	// RVA: 0x2047DD0 Offset: 0x2047DD0 VA: 0x2047DD0 Slot: 120
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2047E5C Offset: 0x2047E5C VA: 0x2047E5C Slot: 119
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x20482B8 Offset: 0x20482B8 VA: 0x20482B8 Slot: 122
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2048328 Offset: 0x2048328 VA: 0x2048328 Slot: 121
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2048424 Offset: 0x2048424 VA: 0x2048424
	public void .ctor() { }

	// RVA: 0x204851C Offset: 0x204851C VA: 0x204851C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2048524 Offset: 0x2048524 VA: 0x2048524
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x204852C Offset: 0x204852C VA: 0x204852C
	public void <>iFixBaseProxy_OnNavigationClosed() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EMallDisplayType // TypeDefIndex: 17000
{

	// Fields
	public int value__; // 0x0
	public const UIHGExchangeMallController.EMallDisplayType CURRENTSEASON = 0;
	public const UIHGExchangeMallController.EMallDisplayType PREVIOUSSEASON = 1;
	public const UIHGExchangeMallController.EMallDisplayType HIDESEASONTOGGLE = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EExchangeItemState // TypeDefIndex: 17001
{

	// Fields
	public int value__; // 0x0
	public const UIHGExchangeMallController.EExchangeItemState OWNITEM_CAN_PURCHASE = 0;
	public const UIHGExchangeMallController.EExchangeItemState OWNITEM_NO_PURCHASE = 1;
	public const UIHGExchangeMallController.EExchangeItemState NO_OWNITEM_NO_PURCHASE = 2;
	public const UIHGExchangeMallController.EExchangeItemState NO_OWNITEM_CAN_PURCHASE = 3;
	public const UIHGExchangeMallController.EExchangeItemState NO_ITEM_SELECT = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass38_0 // TypeDefIndex: 17002
{

	// Fields
	public uint selectItemID; // 0x10

	// Methods

	// RVA: 0x2048534 Offset: 0x2048534 VA: 0x2048534
	public void .ctor() { }

	// RVA: 0x204853C Offset: 0x204853C VA: 0x204853C
	internal bool <OnDataChanged>b__0(ExchangeStoreItemDesc t) { }

	// RVA: 0x2048560 Offset: 0x2048560 VA: 0x2048560
	internal bool <OnDataChanged>b__1(ExchangeStoreItemDesc t) { }

	// RVA: 0x2048584 Offset: 0x2048584 VA: 0x2048584
	internal bool <OnDataChanged>b__2(ExchangeStoreItemDesc t) { }

	// RVA: 0x20485A8 Offset: 0x20485A8 VA: 0x20485A8
	internal bool <OnDataChanged>b__3(ExchangeStoreItemDesc t) { }
}
