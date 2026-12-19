// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_GlobalProgress_TokenPopWndController : UIPopupWindowController, IEasyList, IBigEventTemplateIdentifier // TypeDefIndex: 14806
{

	// Fields
	private UIBigEvent_GlobalProgress_TokenPopWndView m_View; // 0xF0
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0xF8
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x100

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x1745618 Offset: 0x1745618 VA: 0x1745618
	public static ResourceID GetResourceID() { }

	// RVA: 0x17456BC Offset: 0x17456BC VA: 0x17456BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x174596C Offset: 0x174596C VA: 0x174596C Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x1745C88 Offset: 0x1745C88 VA: 0x1745C88
	public void SetToken(uint tokenId) { }

	// RVA: 0x1745D9C Offset: 0x1745D9C VA: 0x1745D9C
	private void OnCloseBtnClick() { }

	// RVA: 0x1745DF8 Offset: 0x1745DF8 VA: 0x1745DF8
	private void RefreshCloseBtnShowState() { }

	// RVA: 0x1745F98 Offset: 0x1745F98 VA: 0x1745F98
	private void OnClickTokenLinkCallback() { }

	// RVA: 0x1745FF4 Offset: 0x1745FF4 VA: 0x1745FF4 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x174605C Offset: 0x174605C VA: 0x174605C Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1746134 Offset: 0x1746134 VA: 0x1746134 Slot: 83
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x174618C Offset: 0x174618C VA: 0x174618C Slot: 80
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x1746194 Offset: 0x1746194 VA: 0x1746194
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x1745A84 Offset: 0x1745A84 VA: 0x1745A84 Slot: 82
	public void OnTemplateUIInit() { }

	// RVA: 0x174619C Offset: 0x174619C VA: 0x174619C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x17461A4 Offset: 0x17461A4 VA: 0x17461A4
	private void <RefreshCloseBtnShowState>b__7_0() { }

	// RVA: 0x1746234 Offset: 0x1746234 VA: 0x1746234
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x174623C Offset: 0x174623C VA: 0x174623C
	public void <>iFixBaseProxy_OnSetNavigationController() { }
}
