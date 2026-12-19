// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCBigEvent_GlobalProgressController : UINavigationController, IUIModelDataChangeObserver, IBigEventTemplateIdentifier // TypeDefIndex: 14820
{

	// Fields
	private UIUGCBigEvent_GlobalProgressView m_View; // 0x128
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0x130
	private UIUGCModelBigEvent_GlobalProgress m_UIModelBigEvent_GlobalProgress; // 0x138
	private List<UIUGCBigEvent_GlobalProgress_BtnItemController> m_LeftBtnControllers; // 0x140
	private List<UIUGCBigEvent_GlobalProgress_BarItemController> m_BarRewardItemControllers; // 0x148
	private UIStandardAdsController m_AdsCtrl; // 0x150
	private UIUGCBigEvent_GlobalProgress_TokenItemController m_TokenCtrl; // 0x158
	private const int AdsDotWidth = 33;
	private const int AdsDotHeight = 5;
	private const int AdsGridCellWidth = 38;
	private const int AdsTextureWidth = 540;
	private const int AdsTextureHeight = 272;
	private bool m_HasInitTemplateUI; // 0x160
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x164

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x17511C4 Offset: 0x17511C4 VA: 0x17511C4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1751268 Offset: 0x1751268 VA: 0x1751268 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x175172C Offset: 0x175172C VA: 0x175172C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x17518C8 Offset: 0x17518C8 VA: 0x17518C8 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1753700 Offset: 0x1753700 VA: 0x1753700 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x17537F8 Offset: 0x17537F8 VA: 0x17537F8 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x1753860 Offset: 0x1753860 VA: 0x1753860 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1753B28 Offset: 0x1753B28 VA: 0x1753B28 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x17539FC Offset: 0x17539FC VA: 0x17539FC
	private void RefreshView() { }

	// RVA: 0x175264C Offset: 0x175264C VA: 0x175264C
	private void RefreshProgressBar() { }

	// RVA: 0x1752EB0 Offset: 0x1752EB0 VA: 0x1752EB0
	private void RefreshGridLeftBtns() { }

	// RVA: 0x1753BDC Offset: 0x1753BDC VA: 0x1753BDC
	private void RefreshAdPanel() { }

	// RVA: 0x1753C30 Offset: 0x1753C30 VA: 0x1753C30
	private void RefreshTokenView() { }

	// RVA: 0x17540EC Offset: 0x17540EC VA: 0x17540EC
	private void OnClickBtnRule() { }

	// RVA: 0x1754250 Offset: 0x1754250 VA: 0x1754250
	private void OnClickBtnClose() { }

	// RVA: 0x1754358 Offset: 0x1754358 VA: 0x1754358
	private void OnClickStandardAds(UiStandardAdsClickContext ctx) { }

	// RVA: 0x175462C Offset: 0x175462C VA: 0x175462C
	private void OnClickBtnShare() { }

	// RVA: 0x1753768 Offset: 0x1753768 VA: 0x1753768
	private void SetShareBgView(bool show) { }

	// RVA: 0x175350C Offset: 0x175350C VA: 0x175350C
	private void OnGotoNavigation(uint entranceType) { }

	// RVA: 0x1754860 Offset: 0x1754860 VA: 0x1754860 Slot: 82
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x17548B8 Offset: 0x17548B8 VA: 0x17548B8 Slot: 79
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x17548C0 Offset: 0x17548C0 VA: 0x17548C0
	public void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x1751A4C Offset: 0x1751A4C VA: 0x1751A4C Slot: 81
	public void OnTemplateUIInit() { }

	// RVA: 0x1753DBC Offset: 0x1753DBC VA: 0x1753DBC
	private void RefreshUGCStyle() { }

	// RVA: 0x17548C8 Offset: 0x17548C8 VA: 0x17548C8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1754950 Offset: 0x1754950 VA: 0x1754950
	private void <OnTemplateUIInit>b__37_0() { }

	// RVA: 0x17549F0 Offset: 0x17549F0 VA: 0x17549F0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x17549F8 Offset: 0x17549F8 VA: 0x17549F8
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1754A00 Offset: 0x1754A00 VA: 0x1754A00
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x1754A08 Offset: 0x1754A08 VA: 0x1754A08
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x1754A10 Offset: 0x1754A10 VA: 0x1754A10
	public void <>iFixBaseProxy_AfterScreenshot() { }
}
