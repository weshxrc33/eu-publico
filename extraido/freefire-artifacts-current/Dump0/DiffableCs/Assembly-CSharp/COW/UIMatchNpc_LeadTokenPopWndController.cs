// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMatchNpc_LeadTokenPopWndController : UIPopupWindowController, IEasyList, IBigEventTemplateIdentifier // TypeDefIndex: 14932
{

	// Fields
	private UIMatchNpc_LeadTokenPopWndView m_View; // 0xF0
	private UIModelBigEventTemplate m_ModelTemplate; // 0xF8
	private UIModelBigEvent_MatchNPC m_ModelMatchNpc; // 0x100
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x108

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x17D58C8 Offset: 0x17D58C8 VA: 0x17D58C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x17D5974 Offset: 0x17D5974 VA: 0x17D5974 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x17D5C24 Offset: 0x17D5C24 VA: 0x17D5C24 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x17D5EC0 Offset: 0x17D5EC0 VA: 0x17D5EC0
	private void InitAccessWay() { }

	// RVA: 0x17D5FD0 Offset: 0x17D5FD0 VA: 0x17D5FD0
	private void OnCloseBtnClick() { }

	// RVA: 0x17D602C Offset: 0x17D602C VA: 0x17D602C
	private void RefreshCloseBtnShowState() { }

	// RVA: 0x17D6204 Offset: 0x17D6204 VA: 0x17D6204 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x17D626C Offset: 0x17D626C VA: 0x17D626C Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x17D6344 Offset: 0x17D6344 VA: 0x17D6344 Slot: 83
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x17D639C Offset: 0x17D639C VA: 0x17D639C Slot: 80
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x17D63A4 Offset: 0x17D63A4 VA: 0x17D63A4
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x17D5D3C Offset: 0x17D5D3C VA: 0x17D5D3C Slot: 82
	public void OnTemplateUIInit() { }

	// RVA: 0x17D63AC Offset: 0x17D63AC VA: 0x17D63AC
	public void .ctor() { }

	// RVA: 0x17D63B4 Offset: 0x17D63B4 VA: 0x17D63B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x17D63BC Offset: 0x17D63BC VA: 0x17D63BC
	public void <>iFixBaseProxy_OnSetNavigationController() { }
}
