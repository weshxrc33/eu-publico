// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIUGCBigEvent_GlobalProgress_ExchangeStoreController : UINaviPopController, IUIModelDataChangeObserver, IEasyList, IBigEventTemplateIdentifier // TypeDefIndex: 14824
{

	// Fields
	private UIUGCBigEvent_GlobalProgress_ExchangeStoreView m_View; // 0x130
	private UIModelBigEventTemplate m_ModelBigEventTemplate; // 0x138
	private UIModelInventory m_ModelInventory; // 0x140
	private EStoreTab m_StoreTab; // 0x148
	private Color m_StoreTabNotChoose; // 0x14C
	private Color m_StoreTabChosen; // 0x15C
	private bool m_ClassicStoreLock; // 0x16C
	private bool m_SpecialStoreLock; // 0x16D
	private int m_TokenNums; // 0x170
	private UIUGCBigEvent_GlobalProgress_TokenItemController m_TokenCtrl; // 0x178
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x180

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x17567D8 Offset: 0x17567D8 VA: 0x17567D8
	public static ResourceID GetResourceID() { }

	// RVA: 0x175687C Offset: 0x175687C VA: 0x175687C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1756DAC Offset: 0x1756DAC VA: 0x1756DAC Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1756EF4 Offset: 0x1756EF4 VA: 0x1756EF4 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x1756F50 Offset: 0x1756F50 VA: 0x1756F50
	private void OnClickRule() { }

	// RVA: 0x17570B4 Offset: 0x17570B4 VA: 0x17570B4
	private void OnClickToggleClassic() { }

	// RVA: 0x1757D2C Offset: 0x1757D2C VA: 0x1757D2C
	private void OnClickToggleSpecial() { }

	// RVA: 0x1757E3C Offset: 0x1757E3C VA: 0x1757E3C
	private void OnRedTipsOnOffClick() { }

	// RVA: 0x1756D24 Offset: 0x1756D24 VA: 0x1756D24
	private void SetDefaultView() { }

	// RVA: 0x1758078 Offset: 0x1758078 VA: 0x1758078
	private void InitView() { }

	// RVA: 0x1758D28 Offset: 0x1758D28 VA: 0x1758D28
	private void SetUGCStyle() { }

	// RVA: 0x1758190 Offset: 0x1758190 VA: 0x1758190
	private void SetOpenTimeView() { }

	// RVA: 0x17583A0 Offset: 0x17583A0 VA: 0x17583A0
	private void SetTokenIconView() { }

	// RVA: 0x1758590 Offset: 0x1758590 VA: 0x1758590
	private void SetCDNView() { }

	// RVA: 0x17572FC Offset: 0x17572FC VA: 0x17572FC
	private void SetStoreItemListView(EStoreTab storeTab) { }

	// RVA: 0x1758944 Offset: 0x1758944 VA: 0x1758944
	private void SetTabView() { }

	// RVA: 0x1757B80 Offset: 0x1757B80 VA: 0x1757B80
	private void SetExchangeHintView(EStoreTab storeTab) { }

	// RVA: 0x1757CC8 Offset: 0x1757CC8 VA: 0x1757CC8
	private void SetTabRedTipsView() { }

	// RVA: 0x1758DB8 Offset: 0x1758DB8 VA: 0x1758DB8 Slot: 85
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x1758E10 Offset: 0x1758E10 VA: 0x1758E10 Slot: 82
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x1758E18 Offset: 0x1758E18 VA: 0x1758E18
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x1758E20 Offset: 0x1758E20 VA: 0x1758E20 Slot: 84
	public void OnTemplateUIInit() { }

	// RVA: 0x1758E9C Offset: 0x1758E9C VA: 0x1758E9C Slot: 80
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1758F74 Offset: 0x1758F74 VA: 0x1758F74 Slot: 81
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1758FDC Offset: 0x1758FDC VA: 0x1758FDC Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1759134 Offset: 0x1759134 VA: 0x1759134 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x17591B8 Offset: 0x17591B8 VA: 0x17591B8
	public void .ctor() { }

	// RVA: 0x1759218 Offset: 0x1759218 VA: 0x1759218
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1759220 Offset: 0x1759220 VA: 0x1759220
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x1759228 Offset: 0x1759228 VA: 0x1759228
	public void <>iFixBaseProxy_OnNavigationClosed() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14823
{

	// Fields
	public static readonly UIUGCBigEvent_GlobalProgress_ExchangeStoreController.<>c <>9; // 0x0
	public static Comparison<CustomEventStoreCommodityDesc> <>9__24_0; // 0x8
	public static Comparison<CustomEventStoreCommodityDesc> <>9__24_1; // 0x10

	// Methods

	// RVA: 0x1759230 Offset: 0x1759230 VA: 0x1759230
	private static void .cctor() { }

	// RVA: 0x1759294 Offset: 0x1759294 VA: 0x1759294
	public void .ctor() { }

	// RVA: 0x175929C Offset: 0x175929C VA: 0x175929C
	internal int <SetStoreItemListView>b__24_0(CustomEventStoreCommodityDesc a, CustomEventStoreCommodityDesc b) { }

	// RVA: 0x17592C8 Offset: 0x17592C8 VA: 0x17592C8
	internal int <SetStoreItemListView>b__24_1(CustomEventStoreCommodityDesc a, CustomEventStoreCommodityDesc b) { }
}
