// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CustomCard_TokenPopWndController : UIPopupWindowController, IEasyList, IBigEventTemplateIdentifier // TypeDefIndex: 14878
{

	// Fields
	private UIBigEvent_CustomCard_TokenPopWndView m_View; // 0xF0
	private UIModelBigEvent_CustomCard m_UIModelCustomCard; // 0xF8
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0x100
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x108

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x177C4AC Offset: 0x177C4AC VA: 0x177C4AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x177C558 Offset: 0x177C558 VA: 0x177C558 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x177C840 Offset: 0x177C840 VA: 0x177C840 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x177CAD0 Offset: 0x177CAD0 VA: 0x177CAD0
	public void SetToken(uint tokenId) { }

	// RVA: 0x177CBE4 Offset: 0x177CBE4 VA: 0x177CBE4
	private void OnCloseBtnClick() { }

	// RVA: 0x177CC40 Offset: 0x177CC40 VA: 0x177CC40
	private void RefreshCloseBtnShowState() { }

	// RVA: 0x177CE18 Offset: 0x177CE18 VA: 0x177CE18
	private void OnClickTokenLinkCallback() { }

	// RVA: 0x177CE74 Offset: 0x177CE74 VA: 0x177CE74 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x177CEDC Offset: 0x177CEDC VA: 0x177CEDC Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x177CFB4 Offset: 0x177CFB4 VA: 0x177CFB4 Slot: 83
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x177D00C Offset: 0x177D00C VA: 0x177D00C Slot: 80
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x177D014 Offset: 0x177D014 VA: 0x177D014
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x177C958 Offset: 0x177C958 VA: 0x177C958 Slot: 82
	public void OnTemplateUIInit() { }

	// RVA: 0x177D01C Offset: 0x177D01C VA: 0x177D01C
	public void .ctor() { }

	// RVA: 0x177D024 Offset: 0x177D024 VA: 0x177D024
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x177D02C Offset: 0x177D02C VA: 0x177D02C
	public void <>iFixBaseProxy_OnSetNavigationController() { }
}
