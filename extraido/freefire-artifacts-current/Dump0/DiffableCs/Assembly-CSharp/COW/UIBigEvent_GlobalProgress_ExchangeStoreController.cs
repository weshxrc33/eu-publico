// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIBigEvent_GlobalProgress_ExchangeStoreController : UINaviPopController, IUIModelDataChangeObserver, IEasyList, IBigEventTemplateIdentifier // TypeDefIndex: 14793
{

	// Fields
	private UIBigEvent_GlobalProgress_ExchangeStoreView m_View; // 0x130
	private UIModelBigEventTemplate m_ModelBigEventTemplate; // 0x138
	private UIModelInventory m_ModelInventory; // 0x140
	private UIModelActivity m_ModelActivity; // 0x148
	private EStoreTab m_StoreTab; // 0x150
	private Color m_StoreTabNotChoose; // 0x154
	private Color m_StoreTabChosen; // 0x164
	private bool m_ClassicStoreLock; // 0x174
	private bool m_SpecialStoreLock; // 0x175
	private int m_TokenNums; // 0x178
	private UIBigEvent_GlobalProgress_TokenItemController m_TokenCtrl; // 0x180
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x188

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x1732A2C Offset: 0x1732A2C VA: 0x1732A2C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1732AD0 Offset: 0x1732AD0 VA: 0x1732AD0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1733060 Offset: 0x1733060 VA: 0x1733060 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x173322C Offset: 0x173322C VA: 0x173322C Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x1733288 Offset: 0x1733288 VA: 0x1733288
	private void OnClickRule() { }

	// RVA: 0x17333EC Offset: 0x17333EC VA: 0x17333EC
	private void OnClickToggleClassic() { }

	// RVA: 0x1734064 Offset: 0x1734064 VA: 0x1734064
	private void OnClickToggleSpecial() { }

	// RVA: 0x1734174 Offset: 0x1734174 VA: 0x1734174
	private void OnRedTipsOnOffClick() { }

	// RVA: 0x1732FD8 Offset: 0x1732FD8 VA: 0x1732FD8
	private void SetDefaultView() { }

	// RVA: 0x17343B0 Offset: 0x17343B0 VA: 0x17343B0
	private void InitView() { }

	// RVA: 0x1735958 Offset: 0x1735958 VA: 0x1735958
	private void SetUGCStyle() { }

	// RVA: 0x17344C8 Offset: 0x17344C8 VA: 0x17344C8
	private void SetOpenTimeView() { }

	// RVA: 0x17347FC Offset: 0x17347FC VA: 0x17347FC
	private void SetTokenIconView() { }

	// RVA: 0x17349EC Offset: 0x17349EC VA: 0x17349EC
	private void SetCDNView() { }

	// RVA: 0x1733634 Offset: 0x1733634 VA: 0x1733634
	private void SetStoreItemListView(EStoreTab storeTab) { }

	// RVA: 0x1735068 Offset: 0x1735068 VA: 0x1735068
	private void SetTabView() { }

	// RVA: 0x1733EB8 Offset: 0x1733EB8 VA: 0x1733EB8
	private void SetExchangeHintView(EStoreTab storeTab) { }

	// RVA: 0x1734000 Offset: 0x1734000 VA: 0x1734000
	private void SetTabRedTipsView() { }

	// RVA: 0x1735A28 Offset: 0x1735A28 VA: 0x1735A28 Slot: 85
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x1735A80 Offset: 0x1735A80 VA: 0x1735A80 Slot: 82
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x1735A88 Offset: 0x1735A88 VA: 0x1735A88
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x1735A90 Offset: 0x1735A90 VA: 0x1735A90 Slot: 84
	public void OnTemplateUIInit() { }

	// RVA: 0x1735B0C Offset: 0x1735B0C VA: 0x1735B0C Slot: 80
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1735BE4 Offset: 0x1735BE4 VA: 0x1735BE4 Slot: 81
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1735C4C Offset: 0x1735C4C VA: 0x1735C4C Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1735DA4 Offset: 0x1735DA4 VA: 0x1735DA4 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1735E28 Offset: 0x1735E28 VA: 0x1735E28
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1735E88 Offset: 0x1735E88 VA: 0x1735E88
	private void <SetCDNView>b__24_0() { }

	[CompilerGenerated]
	// RVA: 0x1735F18 Offset: 0x1735F18 VA: 0x1735F18
	private void <SetCDNView>b__24_1() { }

	[CompilerGenerated]
	// RVA: 0x1735FA8 Offset: 0x1735FA8 VA: 0x1735FA8
	private void <SetCDNView>b__24_2() { }

	// RVA: 0x173601C Offset: 0x173601C VA: 0x173601C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1736024 Offset: 0x1736024 VA: 0x1736024
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x173602C Offset: 0x173602C VA: 0x173602C
	public void <>iFixBaseProxy_OnNavigationClosed() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14792
{

	// Fields
	public static readonly UIBigEvent_GlobalProgress_ExchangeStoreController.<>c <>9; // 0x0
	public static Comparison<CustomEventStoreCommodityDesc> <>9__25_0; // 0x8
	public static Comparison<CustomEventStoreCommodityDesc> <>9__25_1; // 0x10

	// Methods

	// RVA: 0x1736034 Offset: 0x1736034 VA: 0x1736034
	private static void .cctor() { }

	// RVA: 0x1736098 Offset: 0x1736098 VA: 0x1736098
	public void .ctor() { }

	// RVA: 0x17360A0 Offset: 0x17360A0 VA: 0x17360A0
	internal int <SetStoreItemListView>b__25_0(CustomEventStoreCommodityDesc a, CustomEventStoreCommodityDesc b) { }

	// RVA: 0x17360CC Offset: 0x17360CC VA: 0x17360CC
	internal int <SetStoreItemListView>b__25_1(CustomEventStoreCommodityDesc a, CustomEventStoreCommodityDesc b) { }
}
