// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMilestone_TokenPopupWndController : UIPopupWindowController, IEasyList, IBigEventTemplateIdentifier // TypeDefIndex: 15006
{

	// Fields
	private UIMilestone_TokenPopupWndView m_View; // 0xF0
	private UIModelBigEvent_Milestone m_UIModelMilestone; // 0xF8
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0x100
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x108

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x180E1D0 Offset: 0x180E1D0 VA: 0x180E1D0
	public static ResourceID GetResourceID() { }

	// RVA: 0x180E27C Offset: 0x180E27C VA: 0x180E27C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x180E564 Offset: 0x180E564 VA: 0x180E564 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x180E79C Offset: 0x180E79C VA: 0x180E79C
	public void SetToken(uint tokenId) { }

	// RVA: 0x180E8B0 Offset: 0x180E8B0 VA: 0x180E8B0
	private void OnCloseBtnClick() { }

	// RVA: 0x180E90C Offset: 0x180E90C VA: 0x180E90C
	private void RefreshCloseBtnShowState() { }

	// RVA: 0x180EAE4 Offset: 0x180EAE4 VA: 0x180EAE4
	private void OnClickTokenLinkCallback() { }

	// RVA: 0x180EB40 Offset: 0x180EB40 VA: 0x180EB40 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x180EBA8 Offset: 0x180EBA8 VA: 0x180EBA8 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x180EC80 Offset: 0x180EC80 VA: 0x180EC80 Slot: 83
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x180ECD8 Offset: 0x180ECD8 VA: 0x180ECD8 Slot: 80
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x180ECE0 Offset: 0x180ECE0 VA: 0x180ECE0
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x180E67C Offset: 0x180E67C VA: 0x180E67C Slot: 82
	public void OnTemplateUIInit() { }

	// RVA: 0x180ECE8 Offset: 0x180ECE8 VA: 0x180ECE8
	public void .ctor() { }

	// RVA: 0x180ECF0 Offset: 0x180ECF0 VA: 0x180ECF0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x180ECF8 Offset: 0x180ECF8 VA: 0x180ECF8
	public void <>iFixBaseProxy_OnSetNavigationController() { }
}
