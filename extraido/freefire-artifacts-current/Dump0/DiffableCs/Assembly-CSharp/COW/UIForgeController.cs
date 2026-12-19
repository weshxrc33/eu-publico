// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIForgeController : UIPreviewNavigationController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 20474
{

	// Fields
	private UIForgeView m_View; // 0x150
	private UINavigationData m_LastNavigationData; // 0x158
	private uint m_NavToggleType; // 0x160
	private uint m_NavItemId; // 0x164
	private Dictionary<uint, UIToggleButton> m_ToggleDict; // 0x168
	private List<ChestSpecialExchangeDesc> m_CurrentDataList; // 0x170
	private uint m_CurrentTab; // 0x178
	private bool m_ForgeDataInitialized; // 0x17C
	private bool m_NavigationDataInitialized; // 0x17D
	private bool m_IsSelectedFirstToggleOnInit; // 0x17E
	private List<UISprite> m_NotEnoughMaterial; // 0x180
	private uint m_SelectedId; // 0x188
	private uint m_SelectedItemId; // 0x18C
	private bool m_HaveEnoughMaterial; // 0x190
	private const uint MATERIAL_LABEL_RED = 285158701;
	private const uint EXCHANGE_LABEL_GREY = 285179775;
	private bool m_ItemCanExchange; // 0x191
	private UIRoot m_UIRoot; // 0x198
	private UIModelGacha m_ModelGacha; // 0x1A0
	private UIModelInventory m_ModelInventory; // 0x1A8
	private UIModelMall m_ModelMall; // 0x1B0

	// Methods

	// RVA: 0x30B0B04 Offset: 0x30B0B04 VA: 0x30B0B04
	public static ResourceID GetResourceID() { }

	// RVA: 0x30B0BB0 Offset: 0x30B0BB0 VA: 0x30B0BB0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30B1248 Offset: 0x30B1248 VA: 0x30B1248
	private void InitMaterialDict() { }

	// RVA: 0x30B1414 Offset: 0x30B1414 VA: 0x30B1414
	private void OnExchangeBtnClick() { }

	// RVA: 0x30B170C Offset: 0x30B170C VA: 0x30B170C
	private void OnMaterial1BtnClick(UiTopBarToken1ClickContext data) { }

	// RVA: 0x30B19A4 Offset: 0x30B19A4 VA: 0x30B19A4
	private void OnMaterial2BtnClick(UiTopBarToken2ClickContext ctx) { }

	// RVA: 0x30B1784 Offset: 0x30B1784 VA: 0x30B1784
	private void ShowMaterialDesc(Vector3 pos, int index) { }

	// RVA: 0x30B1A1C Offset: 0x30B1A1C VA: 0x30B1A1C
	private void OnItemSelected(uint id, uint id1) { }

	// RVA: 0x30B1B50 Offset: 0x30B1B50 VA: 0x30B1B50
	private void RefreshItemView(uint id) { }

	// RVA: 0x30B260C Offset: 0x30B260C VA: 0x30B260C
	private void OnRefreshForgeItem(uint itemId) { }

	// RVA: 0x30B1DD4 Offset: 0x30B1DD4 VA: 0x30B1DD4
	private void RefreshMaterialView(ChestSpecialExchangeDesc desc) { }

	// RVA: 0x30B270C Offset: 0x30B270C VA: 0x30B270C Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x30B28FC Offset: 0x30B28FC VA: 0x30B28FC
	private void InitNavigationData(UINavigationData navigationData) { }

	// RVA: 0x30B3118 Offset: 0x30B3118 VA: 0x30B3118 Slot: 66
	protected override void OnSendShowTimeEvent(ref string eventLogKey, ref EventLogger.EventPageDetentionTime eventLog) { }

	// RVA: 0x30B3238 Offset: 0x30B3238 VA: 0x30B3238 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x30B359C Offset: 0x30B359C VA: 0x30B359C Slot: 120
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x30B3658 Offset: 0x30B3658 VA: 0x30B3658 Slot: 119
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x30B2F58 Offset: 0x30B2F58 VA: 0x30B2F58
	private void HighlightCurrent() { }

	// RVA: 0x30B3B48 Offset: 0x30B3B48 VA: 0x30B3B48 Slot: 71
	protected override bool NeedWaitDataReady() { }

	// RVA: 0x30B3964 Offset: 0x30B3964 VA: 0x30B3964
	private void RefreshView() { }

	// RVA: 0x30B3BA8 Offset: 0x30B3BA8 VA: 0x30B3BA8
	private void InitToggles() { }

	// RVA: 0x30B45E8 Offset: 0x30B45E8 VA: 0x30B45E8
	private void OnTabToggleSelected() { }

	// RVA: 0x30B39E4 Offset: 0x30B39E4 VA: 0x30B39E4
	private void RefreshViewData(List<ChestSpecialExchangeDesc> dataList, bool needSort = true) { }

	// RVA: 0x30B48E4 Offset: 0x30B48E4 VA: 0x30B48E4 Slot: 121
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x30B49C4 Offset: 0x30B49C4 VA: 0x30B49C4 Slot: 122
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x30B2A78 Offset: 0x30B2A78 VA: 0x30B2A78
	private void NavigationToItem(uint tabType, uint itemId) { }

	// RVA: 0x30B4A3C Offset: 0x30B4A3C VA: 0x30B4A3C
	private int SortItem(ChestSpecialExchangeDesc x, ChestSpecialExchangeDesc y) { }

	// RVA: 0x30B2688 Offset: 0x30B2688 VA: 0x30B2688
	private bool CheckItemCanPurchase(uint limited_purchase_times, uint purchase_times) { }

	// RVA: 0x30B4DE0 Offset: 0x30B4DE0 VA: 0x30B4DE0 Slot: 72
	public override EFrontendBGMType GetBGMType() { }

	// RVA: 0x30B4EB8 Offset: 0x30B4EB8 VA: 0x30B4EB8 Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x30B4F20 Offset: 0x30B4F20 VA: 0x30B4F20 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x30B4F80 Offset: 0x30B4F80 VA: 0x30B4F80
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x30B5068 Offset: 0x30B5068 VA: 0x30B5068
	private bool <HighlightCurrent>b__38_0(ChestSpecialExchangeDesc item) { }

	// RVA: 0x30B508C Offset: 0x30B508C VA: 0x30B508C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30B5094 Offset: 0x30B5094 VA: 0x30B5094
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x30B509C Offset: 0x30B509C VA: 0x30B509C
	public void <>iFixBaseProxy_OnSendShowTimeEvent(ref string P0, ref EventLogger.EventPageDetentionTime P1) { }

	// RVA: 0x30B50A4 Offset: 0x30B50A4 VA: 0x30B50A4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x30B50AC Offset: 0x30B50AC VA: 0x30B50AC
	public bool <>iFixBaseProxy_NeedWaitDataReady() { }

	// RVA: 0x30B50B4 Offset: 0x30B50B4 VA: 0x30B50B4
	public EFrontendBGMType <>iFixBaseProxy_GetBGMType() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20472
{

	// Fields
	public static readonly UIForgeController.<>c <>9; // 0x0
	public static Comparison<uint> <>9__41_0; // 0x8

	// Methods

	// RVA: 0x30B50BC Offset: 0x30B50BC VA: 0x30B50BC
	private static void .cctor() { }

	// RVA: 0x30B5120 Offset: 0x30B5120 VA: 0x30B5120
	public void .ctor() { }

	// RVA: 0x30B5128 Offset: 0x30B5128 VA: 0x30B5128
	internal int <InitToggles>b__41_0(uint a, uint b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass46_0 // TypeDefIndex: 20473
{

	// Fields
	public uint itemId; // 0x10

	// Methods

	// RVA: 0x30B4A34 Offset: 0x30B4A34 VA: 0x30B4A34
	public void .ctor() { }

	// RVA: 0x30B5154 Offset: 0x30B5154 VA: 0x30B5154
	internal bool <NavigationToItem>b__0(ChestSpecialExchangeDesc item) { }
}
