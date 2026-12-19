// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_GlobalProgress_BoardMissionPopupWndController : UIBaseController, IUIModelDataChangeObserver, IBigEventTemplateIdentifier // TypeDefIndex: 14789
{

	// Fields
	private UIBigEvent_GlobalProgress_BoardMissionPopupWndView m_View; // 0xB0
	protected UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0xB8
	protected UIModelActivity m_UIModelModelActivity; // 0xC0
	private List<UIBaseController> m_ListControllers; // 0xC8
	private List<UIBigEvent_GlobalProgress_Mission2Data> m_MissionDescList; // 0xD0
	private ResourceID m_GPBoardExchangeStoreVFXResID; // 0xD8
	private GameObject m_GPBoardExchangeStoreVFXGO; // 0xE0
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0xE8

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }
	protected UICommonRewardWndController.WndStyleEnum WndStyle { get; }

	// Methods

	// RVA: 0x172EFE0 Offset: 0x172EFE0 VA: 0x172EFE0
	public static ResourceID GetResourceID() { }

	[CompilerGenerated]
	// RVA: 0x172F084 Offset: 0x172F084 VA: 0x172F084 Slot: 58
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x172F08C Offset: 0x172F08C VA: 0x172F08C
	public void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x172F094 Offset: 0x172F094 VA: 0x172F094
	protected UICommonRewardWndController.WndStyleEnum get_WndStyle() { }

	// RVA: 0x172F0EC Offset: 0x172F0EC VA: 0x172F0EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x172F544 Offset: 0x172F544 VA: 0x172F544
	private void OnClickBtnExchange() { }

	// RVA: 0x172F754 Offset: 0x172F754 VA: 0x172F754 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x172F878 Offset: 0x172F878 VA: 0x172F878 Slot: 60
	public void OnTemplateUIInit() { }

	// RVA: 0x172FDF8 Offset: 0x172FDF8 VA: 0x172FDF8
	private bool LoadGPBoardExchangeStoreVFX() { }

	// RVA: 0x1730D50 Offset: 0x1730D50 VA: 0x1730D50 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1730EE4 Offset: 0x1730EE4 VA: 0x1730EE4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1730FF8 Offset: 0x1730FF8 VA: 0x1730FF8 Slot: 59
	public EBigEventTemplateType GetTemplateType() { }

	// RVA: 0x1731050 Offset: 0x1731050 VA: 0x1731050 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1730C7C Offset: 0x1730C7C VA: 0x1730C7C
	private void RefreshExchangeStoreRedPoint() { }

	// RVA: 0x1730188 Offset: 0x1730188 VA: 0x1730188
	protected void ReloadMissionList() { }

	// RVA: 0x1731634 Offset: 0x1731634 VA: 0x1731634
	private int MissionCompareTo(UIBigEvent_GlobalProgress_Mission2Data x, UIBigEvent_GlobalProgress_Mission2Data y) { }

	// RVA: 0x1731790 Offset: 0x1731790 VA: 0x1731790
	protected void OnClickAllClaimedBtn() { }

	// RVA: 0x1732024 Offset: 0x1732024 VA: 0x1732024 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x17321F8 Offset: 0x17321F8 VA: 0x17321F8
	public void .ctor() { }

	// RVA: 0x1732300 Offset: 0x1732300 VA: 0x1732300
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1732308 Offset: 0x1732308 VA: 0x1732308
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x1732310 Offset: 0x1732310 VA: 0x1732310
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x1732318 Offset: 0x1732318 VA: 0x1732318
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
