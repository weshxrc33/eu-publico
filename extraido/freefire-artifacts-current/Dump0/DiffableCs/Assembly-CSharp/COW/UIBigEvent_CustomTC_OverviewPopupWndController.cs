// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CustomTC_OverviewPopupWndController : UIPopupWindowController, IEasyList, IBigEventTemplateIdentifier // TypeDefIndex: 14900
{

	// Fields
	private UIBigEvent_CustomTC_OverviewPopupWndView m_View; // 0xF0
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0xF8
	private UIModelBigEvent_CustomTC m_UIModelCustomTC; // 0x100
	private List<CustomTCPieceInfo> m_PieceList; // 0x108
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x110

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x17988EC Offset: 0x17988EC VA: 0x17988EC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1798990 Offset: 0x1798990 VA: 0x1798990 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1798C78 Offset: 0x1798C78 VA: 0x1798C78 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x1799174 Offset: 0x1799174 VA: 0x1799174
	private void OnClickBtnClose() { }

	// RVA: 0x17991D0 Offset: 0x17991D0 VA: 0x17991D0 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x17992A8 Offset: 0x17992A8 VA: 0x17992A8 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x179938C Offset: 0x179938C VA: 0x179938C Slot: 83
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x17993E4 Offset: 0x17993E4 VA: 0x17993E4 Slot: 80
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x17993EC Offset: 0x17993EC VA: 0x17993EC
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x1798EAC Offset: 0x1798EAC VA: 0x1798EAC Slot: 82
	public void OnTemplateUIInit() { }

	// RVA: 0x17993F4 Offset: 0x17993F4 VA: 0x17993F4
	public void .ctor() { }

	// RVA: 0x17993FC Offset: 0x17993FC VA: 0x17993FC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1799404 Offset: 0x1799404 VA: 0x1799404
	public void <>iFixBaseProxy_OnSetNavigationController() { }
}
