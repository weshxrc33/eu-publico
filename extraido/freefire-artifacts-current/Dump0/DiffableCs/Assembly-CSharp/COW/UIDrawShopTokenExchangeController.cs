// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopTokenExchangeController : UIPreviewNavigationController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 16549
{

	// Fields
	private UIDrawShopTokenExchangeView m_View; // 0x150
	private UINavigationData m_LastNavigationData; // 0x158
	private uint m_DrawShopId; // 0x160
	private uint m_DrawShopSubId; // 0x164
	private uint m_NavItemId; // 0x168
	private CSSharedItemData m_ItemData; // 0x170
	private List<DrawShopWheelExchangeDesc> m_CurrentDataList; // 0x178
	private bool m_ExchangeDataInitialized; // 0x180
	private List<UISprite> m_NotEnoughMaterial; // 0x188
	private uint m_SelectedId; // 0x190
	private uint m_SelectedItemId; // 0x194
	private bool m_HaveEnoughMaterial; // 0x198
	private bool m_CanExchangeByDiamond; // 0x199
	private const uint EXCHANGE_LABEL_GREY = 285179775;
	private bool m_ItemCanExchange; // 0x19A
	private bool m_HasEnoughDiamond; // 0x19B
	private uint m_RequiredDiamonds; // 0x19C
	private uint m_TokenId; // 0x1A0
	private Color RED_COLOR; // 0x1A4
	private Color Normal_COLOR; // 0x1B4
	private UIModelDrawShop.DrawShopContentDataBase m_ContentData; // 0x1C8
	private UIModelDrawShop m_ModelDrawShop; // 0x1D0
	private UIModelInventory m_ModelInventory; // 0x1D8
	private UIModelMall m_ModelMall; // 0x1E0

	// Methods

	// RVA: 0x1E1656C Offset: 0x1E1656C VA: 0x1E1656C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E16618 Offset: 0x1E16618 VA: 0x1E16618
	public uint GetDrawShopId() { }

	// RVA: 0x1E16670 Offset: 0x1E16670 VA: 0x1E16670 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E16D14 Offset: 0x1E16D14 VA: 0x1E16D14
	private void InitMaterialDict() { }

	// RVA: 0x1E16ED8 Offset: 0x1E16ED8 VA: 0x1E16ED8
	private void OnExchangeBtnClick() { }

	// RVA: 0x1E17520 Offset: 0x1E17520 VA: 0x1E17520
	private DrawShopWheelExchangeDesc FindExchangeShowData(uint id) { }

	// RVA: 0x1E177E4 Offset: 0x1E177E4 VA: 0x1E177E4
	private void OnMaterial1BtnClick(UiTopBarToken1ClickContext data) { }

	// RVA: 0x1E17A44 Offset: 0x1E17A44 VA: 0x1E17A44
	private void OnMaterial2BtnClick(UiTopBarToken2ClickContext ctx) { }

	// RVA: 0x1E17854 Offset: 0x1E17854 VA: 0x1E17854
	private void ShowMaterialDesc(Vector3 pos, int index) { }

	// RVA: 0x1E17AB4 Offset: 0x1E17AB4 VA: 0x1E17AB4
	private void OnItemSelected(uint id, uint id1) { }

	// RVA: 0x1E17B9C Offset: 0x1E17B9C VA: 0x1E17B9C
	private void RefreshItemView(uint id) { }

	// RVA: 0x1E188F4 Offset: 0x1E188F4 VA: 0x1E188F4
	private void OnRefreshExchangeItem(uint itemId) { }

	// RVA: 0x1E18958 Offset: 0x1E18958 VA: 0x1E18958
	private DrawShopWheelExchangeDesc FindExchangeShowDataByItemId(uint itemId) { }

	// RVA: 0x1E18A58 Offset: 0x1E18A58 VA: 0x1E18A58
	private void RefreshTopBtn() { }

	// RVA: 0x1E18D18 Offset: 0x1E18D18 VA: 0x1E18D18
	private void OnMainCurrencyClick() { }

	// RVA: 0x1E18DB8 Offset: 0x1E18DB8 VA: 0x1E18DB8
	private bool HasUsablePrimeGems() { }

	// RVA: 0x1E18E50 Offset: 0x1E18E50 VA: 0x1E18E50
	private uint GetPrimeGemsForCost(uint cost) { }

	// RVA: 0x1E17E14 Offset: 0x1E17E14 VA: 0x1E17E14
	private void RefreshMaterialView(DrawShopWheelExchangeDesc desc) { }

	// RVA: 0x1E19084 Offset: 0x1E19084 VA: 0x1E19084
	private void RefreshNotEnoughMaterialWithDiamondState(uint each_token_diamonds) { }

	// RVA: 0x1E196E0 Offset: 0x1E196E0 VA: 0x1E196E0
	private string GetNotEnoughMaterialWithCurrencyLocKey() { }

	// RVA: 0x1E18F2C Offset: 0x1E18F2C VA: 0x1E18F2C
	private void SetMainCurrencyIcon(UISprite sprite) { }

	// RVA: 0x1E197A0 Offset: 0x1E197A0 VA: 0x1E197A0 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1E19B1C Offset: 0x1E19B1C VA: 0x1E19B1C
	private void InitNavigationData(UINavigationData navigationData) { }

	// RVA: 0x1E1A35C Offset: 0x1E1A35C VA: 0x1E1A35C
	private void RefreshCDNBG() { }

	// RVA: 0x1E1A4B4 Offset: 0x1E1A4B4 VA: 0x1E1A4B4 Slot: 66
	protected override void OnSendShowTimeEvent(ref string eventLogKey, ref EventLogger.EventPageDetentionTime eventLog) { }

	// RVA: 0x1E1A5CC Offset: 0x1E1A5CC VA: 0x1E1A5CC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1E1A998 Offset: 0x1E1A998 VA: 0x1E1A998 Slot: 120
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1E1AA9C Offset: 0x1E1AA9C VA: 0x1E1AA9C Slot: 119
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1E1A1A4 Offset: 0x1E1A1A4 VA: 0x1E1A1A4
	private void HighlightCurrent() { }

	// RVA: 0x1E1B058 Offset: 0x1E1B058 VA: 0x1E1B058 Slot: 71
	protected override bool NeedWaitDataReady() { }

	// RVA: 0x1E19C90 Offset: 0x1E19C90 VA: 0x1E19C90
	private void RefreshView() { }

	// RVA: 0x1E1B0B0 Offset: 0x1E1B0B0 VA: 0x1E1B0B0
	private void InitSymbol() { }

	// RVA: 0x1E1AEFC Offset: 0x1E1AEFC VA: 0x1E1AEFC
	private void RefreshViewData(List<DrawShopWheelExchangeDesc> dataList, bool needSort = true) { }

	// RVA: 0x1E1B140 Offset: 0x1E1B140 VA: 0x1E1B140 Slot: 121
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1E1B218 Offset: 0x1E1B218 VA: 0x1E1B218 Slot: 122
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1E19EA8 Offset: 0x1E19EA8 VA: 0x1E19EA8
	private void NavigationToItem(uint itemId) { }

	// RVA: 0x1E1B280 Offset: 0x1E1B280 VA: 0x1E1B280
	private int SortItem(DrawShopWheelExchangeDesc x, DrawShopWheelExchangeDesc y) { }

	// RVA: 0x1E1B634 Offset: 0x1E1B634 VA: 0x1E1B634
	private bool CheckItemCanPurchase(uint limited_purchase_times, uint purchase_times) { }

	// RVA: 0x1E17620 Offset: 0x1E17620 VA: 0x1E17620
	private uint GetExchangePurchasedTimes(uint exchangeId) { }

	// RVA: 0x1E19600 Offset: 0x1E19600 VA: 0x1E19600
	private bool CheckCanExchange(DrawShopWheelExchangeDesc desc) { }

	// RVA: 0x1E1B6F0 Offset: 0x1E1B6F0 VA: 0x1E1B6F0 Slot: 72
	public override EFrontendBGMType GetBGMType() { }

	// RVA: 0x1E1B74C Offset: 0x1E1B74C VA: 0x1E1B74C Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x1E1B7AC Offset: 0x1E1B7AC VA: 0x1E1B7AC Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x1E1B804 Offset: 0x1E1B804 VA: 0x1E1B804
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1E1B830 Offset: 0x1E1B830 VA: 0x1E1B830
	private bool <HighlightCurrent>b__52_0(DrawShopWheelExchangeDesc item) { }

	// RVA: 0x1E1B854 Offset: 0x1E1B854 VA: 0x1E1B854
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E1B85C Offset: 0x1E1B85C VA: 0x1E1B85C
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x1E1B864 Offset: 0x1E1B864 VA: 0x1E1B864
	public void <>iFixBaseProxy_OnSendShowTimeEvent(ref string P0, ref EventLogger.EventPageDetentionTime P1) { }

	// RVA: 0x1E1B86C Offset: 0x1E1B86C VA: 0x1E1B86C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1E1B874 Offset: 0x1E1B874 VA: 0x1E1B874
	public bool <>iFixBaseProxy_NeedWaitDataReady() { }

	// RVA: 0x1E1B87C Offset: 0x1E1B87C VA: 0x1E1B87C
	public EFrontendBGMType <>iFixBaseProxy_GetBGMType() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_0 // TypeDefIndex: 16546
{

	// Fields
	public UISprite target; // 0x10
	public int savedLeftAbs; // 0x18
	public int savedRightAbs; // 0x1C

	// Methods

	// RVA: 0x1E1B884 Offset: 0x1E1B884 VA: 0x1E1B884
	public void .ctor() { }

	// RVA: 0x1E1B88C Offset: 0x1E1B88C VA: 0x1E1B88C
	internal void <RefreshMaterialView>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass42_0 // TypeDefIndex: 16547
{

	// Fields
	public UIDrawShopTokenExchangeController <>4__this; // 0x10
	public string redeemLocKey; // 0x18

	// Methods

	// RVA: 0x1E1B9A8 Offset: 0x1E1B9A8 VA: 0x1E1B9A8
	public void .ctor() { }

	// RVA: 0x1E1B9B0 Offset: 0x1E1B9B0 VA: 0x1E1B9B0
	internal void <RefreshNotEnoughMaterialWithDiamondState>b__0(bool downloadSuccess, string spriteName, bool hasPending) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass59_0 // TypeDefIndex: 16548
{

	// Fields
	public uint itemId; // 0x10

	// Methods

	// RVA: 0x1E1BB54 Offset: 0x1E1BB54 VA: 0x1E1BB54
	public void .ctor() { }

	// RVA: 0x1E1BB5C Offset: 0x1E1BB5C VA: 0x1E1BB5C
	internal bool <NavigationToItem>b__0(DrawShopWheelExchangeDesc item) { }
}
