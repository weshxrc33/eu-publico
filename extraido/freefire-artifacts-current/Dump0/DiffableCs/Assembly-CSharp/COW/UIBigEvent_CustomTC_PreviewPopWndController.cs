// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CustomTC_PreviewPopWndController : UIPopupWindowController, IBigEventTemplateIdentifier // TypeDefIndex: 14906
{

	// Fields
	private UIBigEvent_CustomTC_PreviewPopWndView m_View; // 0xF0
	private List<UIStandardItemMiniController> m_rewardCtrlList; // 0xF8
	private UIModelBigEventTemplate m_ModelBigEventTemplate; // 0x100
	private UIModelBigEvent_CustomTC m_UIModelCustomTC; // 0x108
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x110

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x179E6E8 Offset: 0x179E6E8 VA: 0x179E6E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x179E78C Offset: 0x179E78C VA: 0x179E78C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x179EA74 Offset: 0x179EA74 VA: 0x179EA74 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x179EAD0 Offset: 0x179EAD0 VA: 0x179EAD0 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x179EE54 Offset: 0x179EE54 VA: 0x179EE54
	private void OnCloseBtnClick() { }

	// RVA: 0x179C79C Offset: 0x179C79C VA: 0x179C79C
	public void SetData(List<BaseItemInfo> show_rewardList, bool isReceived, uint pieceId) { }

	// RVA: 0x179EEB0 Offset: 0x179EEB0 VA: 0x179EEB0 Slot: 81
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x179EF08 Offset: 0x179EF08 VA: 0x179EF08 Slot: 78
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x179EF10 Offset: 0x179EF10 VA: 0x179EF10
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x179EBE8 Offset: 0x179EBE8 VA: 0x179EBE8 Slot: 80
	public void OnTemplateUIInit() { }

	// RVA: 0x179EF18 Offset: 0x179EF18 VA: 0x179EF18
	public void .ctor() { }

	// RVA: 0x179EF20 Offset: 0x179EF20 VA: 0x179EF20
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x179EF28 Offset: 0x179EF28 VA: 0x179EF28
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x179EF30 Offset: 0x179EF30 VA: 0x179EF30
	public void <>iFixBaseProxy_OnSetNavigationController() { }
}
