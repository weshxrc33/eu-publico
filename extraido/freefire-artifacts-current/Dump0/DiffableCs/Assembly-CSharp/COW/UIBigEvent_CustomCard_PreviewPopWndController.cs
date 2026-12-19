// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CustomCard_PreviewPopWndController : UIPopupWindowController, IBigEventTemplateIdentifier // TypeDefIndex: 14873
{

	// Fields
	private UIBigEvent_CustomCard_PreviewPopWndView m_View; // 0xF0
	private List<UIStandardItemMiniController> m_rewardCtrlList; // 0xF8
	private UIModelBigEventTemplate m_ModelBigEventTemplate; // 0x100
	private UIModelBigEvent_CustomCard m_UIModelCustomCard; // 0x108
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x110

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x1779F80 Offset: 0x1779F80 VA: 0x1779F80
	public static ResourceID GetResourceID() { }

	// RVA: 0x177A02C Offset: 0x177A02C VA: 0x177A02C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x177A314 Offset: 0x177A314 VA: 0x177A314 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x177A370 Offset: 0x177A370 VA: 0x177A370 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x177A550 Offset: 0x177A550 VA: 0x177A550
	private void OnCloseBtnClick() { }

	// RVA: 0x177A5AC Offset: 0x177A5AC VA: 0x177A5AC
	private void InitCDN() { }

	// RVA: 0x177A7B4 Offset: 0x177A7B4 VA: 0x177A7B4
	public void SetData(List<BaseItemInfo> show_rewardList, string strTitle, Color titleColor, string strContent, Color contentColor, bool isReceived) { }

	// RVA: 0x177AC50 Offset: 0x177AC50 VA: 0x177AC50 Slot: 81
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x177ACA8 Offset: 0x177ACA8 VA: 0x177ACA8 Slot: 78
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x177ACB0 Offset: 0x177ACB0 VA: 0x177ACB0
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x177A488 Offset: 0x177A488 VA: 0x177A488 Slot: 80
	public void OnTemplateUIInit() { }

	// RVA: 0x177ACB8 Offset: 0x177ACB8 VA: 0x177ACB8
	public void .ctor() { }

	// RVA: 0x177ACC0 Offset: 0x177ACC0 VA: 0x177ACC0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x177ACC8 Offset: 0x177ACC8 VA: 0x177ACC8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x177ACD0 Offset: 0x177ACD0 VA: 0x177ACD0
	public void <>iFixBaseProxy_OnSetNavigationController() { }
}
