// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CustomTC_TokenPopWndController : UIPopupWindowController, IEasyList, IBigEventTemplateIdentifier // TypeDefIndex: 14912
{

	// Fields
	private UIBigEvent_CustomTC_TokenPopWndView m_View; // 0xF0
	private UIModelBigEvent_CustomTC m_UIModelCustomTC; // 0xF8
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0x100
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x108

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x17A0AC0 Offset: 0x17A0AC0 VA: 0x17A0AC0
	public static ResourceID GetResourceID() { }

	// RVA: 0x17A0B64 Offset: 0x17A0B64 VA: 0x17A0B64 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x17A0E4C Offset: 0x17A0E4C VA: 0x17A0E4C Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x17A1084 Offset: 0x17A1084 VA: 0x17A1084
	public void SetToken(uint tokenId) { }

	// RVA: 0x17A1198 Offset: 0x17A1198 VA: 0x17A1198
	private void OnCloseBtnClick() { }

	// RVA: 0x17A11F4 Offset: 0x17A11F4 VA: 0x17A11F4
	private void RefreshCloseBtnShowState() { }

	// RVA: 0x17A13CC Offset: 0x17A13CC VA: 0x17A13CC
	private void OnClickTokenLinkCallback() { }

	// RVA: 0x17A1428 Offset: 0x17A1428 VA: 0x17A1428 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x17A1490 Offset: 0x17A1490 VA: 0x17A1490 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x17A1568 Offset: 0x17A1568 VA: 0x17A1568 Slot: 83
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x17A15C0 Offset: 0x17A15C0 VA: 0x17A15C0 Slot: 80
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x17A15C8 Offset: 0x17A15C8 VA: 0x17A15C8
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x17A0F64 Offset: 0x17A0F64 VA: 0x17A0F64 Slot: 82
	public void OnTemplateUIInit() { }

	// RVA: 0x17A15D0 Offset: 0x17A15D0 VA: 0x17A15D0
	public void .ctor() { }

	// RVA: 0x17A15D8 Offset: 0x17A15D8 VA: 0x17A15D8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x17A15E0 Offset: 0x17A15E0 VA: 0x17A15E0
	public void <>iFixBaseProxy_OnSetNavigationController() { }
}
