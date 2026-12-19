// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaTokenExchangeController : UIPreviewNavigationController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 20935
{

	// Fields
	private UIGachaTokenExchangeView m_View; // 0x150
	private UINavigationData m_LastNavigationData; // 0x158
	private uint m_GachaId; // 0x160
	private uint m_ForgeId; // 0x164
	private uint m_NavItemId; // 0x168
	private List<ChestSpecialExchangeDesc> m_CurrentDataList; // 0x170
	private bool m_ForgeDataInitialized; // 0x178
	private uint m_InitializedForgeId; // 0x17C
	private List<UISprite> m_NotEnoughMaterial; // 0x180
	private uint m_SelectedId; // 0x188
	private uint m_SelectedItemId; // 0x18C
	private bool m_HaveEnoughMaterial; // 0x190
	private const uint EXCHANGE_LABEL_GREY = 285179775;
	private bool m_ItemCanExchange; // 0x191
	private UIModelGacha m_ModelGacha; // 0x198
	private UIModelInventory m_ModelInventory; // 0x1A0
	private UIModelMall m_ModelMall; // 0x1A8

	// Methods

	// RVA: 0x32F3A64 Offset: 0x32F3A64 VA: 0x32F3A64
	public static ResourceID GetResourceID() { }

	// RVA: 0x32F3B10 Offset: 0x32F3B10 VA: 0x32F3B10 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32F41A0 Offset: 0x32F41A0 VA: 0x32F41A0
	private void InitMaterialDict() { }

	// RVA: 0x32F436C Offset: 0x32F436C VA: 0x32F436C
	private void OnExchangeBtnClick() { }

	// RVA: 0x32F4964 Offset: 0x32F4964 VA: 0x32F4964
	private void OnMaterial1BtnClick(UiTopBarToken1ClickContext data) { }

	// RVA: 0x32F4BF8 Offset: 0x32F4BF8 VA: 0x32F4BF8
	private void OnMaterial2BtnClick(UiTopBarToken2ClickContext ctx) { }

	// RVA: 0x32F49DC Offset: 0x32F49DC VA: 0x32F49DC
	private void ShowMaterialDesc(Vector3 pos, int index) { }

	// RVA: 0x32F4C70 Offset: 0x32F4C70 VA: 0x32F4C70
	private void OnItemSelected(uint id, uint id1) { }

	// RVA: 0x32F4D60 Offset: 0x32F4D60 VA: 0x32F4D60
	private void RefreshItemView(uint id) { }

	// RVA: 0x32F56F8 Offset: 0x32F56F8 VA: 0x32F56F8
	private void OnRefreshForgeItem(uint itemId) { }

	// RVA: 0x32F5774 Offset: 0x32F5774 VA: 0x32F5774
	private void RefreshTopBtn() { }

	// RVA: 0x32F4FE4 Offset: 0x32F4FE4 VA: 0x32F4FE4
	private void RefreshMaterialView(ChestSpecialExchangeDesc desc) { }

	// RVA: 0x32F59B4 Offset: 0x32F59B4 VA: 0x32F59B4 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x32F5AAC Offset: 0x32F5AAC VA: 0x32F5AAC
	private void InitNavigationData(UINavigationData navigationData) { }

	// RVA: 0x32F6424 Offset: 0x32F6424 VA: 0x32F6424 Slot: 66
	protected override void OnSendShowTimeEvent(ref string eventLogKey, ref EventLogger.EventPageDetentionTime eventLog) { }

	// RVA: 0x32F6544 Offset: 0x32F6544 VA: 0x32F6544 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x32F68E0 Offset: 0x32F68E0 VA: 0x32F68E0 Slot: 120
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x32F69CC Offset: 0x32F69CC VA: 0x32F69CC Slot: 119
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x32F6264 Offset: 0x32F6264 VA: 0x32F6264
	private void HighlightCurrent() { }

	// RVA: 0x32F6ECC Offset: 0x32F6ECC VA: 0x32F6ECC Slot: 71
	protected override bool NeedWaitDataReady() { }

	// RVA: 0x32F5D70 Offset: 0x32F5D70 VA: 0x32F5D70
	private void RefreshForgeData() { }

	// RVA: 0x32F6F2C Offset: 0x32F6F2C VA: 0x32F6F2C
	private void RefreshView() { }

	// RVA: 0x32F6C9C Offset: 0x32F6C9C VA: 0x32F6C9C
	private void RefreshViewData(List<ChestSpecialExchangeDesc> dataList, bool needSort = true) { }

	// RVA: 0x32F7104 Offset: 0x32F7104 VA: 0x32F7104 Slot: 121
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x32F71E4 Offset: 0x32F71E4 VA: 0x32F71E4 Slot: 122
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x32F5F60 Offset: 0x32F5F60 VA: 0x32F5F60
	private void NavigationToItem(uint itemId) { }

	// RVA: 0x32F725C Offset: 0x32F725C VA: 0x32F725C
	private int SortItem(ChestSpecialExchangeDesc x, ChestSpecialExchangeDesc y) { }

	// RVA: 0x32F5930 Offset: 0x32F5930 VA: 0x32F5930
	private bool CheckItemCanPurchase(uint limited_purchase_times, uint purchase_times) { }

	// RVA: 0x32F7600 Offset: 0x32F7600 VA: 0x32F7600 Slot: 72
	public override EFrontendBGMType GetBGMType() { }

	// RVA: 0x32F76D8 Offset: 0x32F76D8 VA: 0x32F76D8 Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x32F7740 Offset: 0x32F7740 VA: 0x32F7740 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x32F77A0 Offset: 0x32F77A0 VA: 0x32F77A0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x32F77B0 Offset: 0x32F77B0 VA: 0x32F77B0
	private bool <HighlightCurrent>b__35_0(ChestSpecialExchangeDesc item) { }

	// RVA: 0x32F77D4 Offset: 0x32F77D4 VA: 0x32F77D4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32F77DC Offset: 0x32F77DC VA: 0x32F77DC
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x32F77E4 Offset: 0x32F77E4 VA: 0x32F77E4
	public void <>iFixBaseProxy_OnSendShowTimeEvent(ref string P0, ref EventLogger.EventPageDetentionTime P1) { }

	// RVA: 0x32F77EC Offset: 0x32F77EC VA: 0x32F77EC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x32F77F4 Offset: 0x32F77F4 VA: 0x32F77F4
	public bool <>iFixBaseProxy_NeedWaitDataReady() { }

	// RVA: 0x32F77FC Offset: 0x32F77FC VA: 0x32F77FC
	public EFrontendBGMType <>iFixBaseProxy_GetBGMType() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass42_0 // TypeDefIndex: 20934
{

	// Fields
	public uint itemId; // 0x10

	// Methods

	// RVA: 0x32F7254 Offset: 0x32F7254 VA: 0x32F7254
	public void .ctor() { }

	// RVA: 0x32F7804 Offset: 0x32F7804 VA: 0x32F7804
	internal bool <NavigationToItem>b__0(ChestSpecialExchangeDesc item) { }
}
