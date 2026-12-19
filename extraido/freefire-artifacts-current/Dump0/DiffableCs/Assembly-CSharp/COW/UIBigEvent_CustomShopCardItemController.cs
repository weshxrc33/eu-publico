// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CustomShopCardItemController : UIEasyListItemController, IBigEventTemplateIdentifier // TypeDefIndex: 14881
{

	// Fields
	private UIBigEvent_CustomShopCardItemView m_View; // 0xC8
	private UIModelBigEvent_CustomCard m_UIModelCustomCard; // 0xD0
	private UIBigEvent_CustomCard_CommonCardInfoController ctrl; // 0xD8
	private CustomCard_CardData m_Data; // 0xE0
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0xE8

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x177F148 Offset: 0x177F148 VA: 0x177F148
	public static ResourceID GetResourceID() { }

	// RVA: 0x177F1F4 Offset: 0x177F1F4 VA: 0x177F1F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x177F3E4 Offset: 0x177F3E4 VA: 0x177F3E4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x177F440 Offset: 0x177F440 VA: 0x177F440 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x177F844 Offset: 0x177F844 VA: 0x177F844 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x177FECC Offset: 0x177FECC VA: 0x177FECC
	private void OnClickPurchaseBtn() { }

	// RVA: 0x178013C Offset: 0x178013C VA: 0x178013C Slot: 67
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x1780194 Offset: 0x1780194 VA: 0x1780194 Slot: 64
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x178019C Offset: 0x178019C VA: 0x178019C
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x177F564 Offset: 0x177F564 VA: 0x177F564 Slot: 66
	public void OnTemplateUIInit() { }

	// RVA: 0x17801A4 Offset: 0x17801A4 VA: 0x17801A4
	public void .ctor() { }

	// RVA: 0x17801AC Offset: 0x17801AC VA: 0x17801AC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x17801B4 Offset: 0x17801B4 VA: 0x17801B4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x17801BC Offset: 0x17801BC VA: 0x17801BC
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}
