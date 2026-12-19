// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CustomCardTabController : UIBaseController, IBigEventTemplateIdentifier // TypeDefIndex: 14857
{

	// Fields
	private UIBigEvent_CustomCardTabView m_View; // 0xB0
	private ICustomCardTabData m_Data; // 0xB8
	private UIModelBigEvent_CustomCard m_UIModelCustomCard; // 0xC0
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0xC8
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0xD0

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x176FE08 Offset: 0x176FE08 VA: 0x176FE08
	public static ResourceID GetResourceID() { }

	// RVA: 0x176FEB4 Offset: 0x176FEB4 VA: 0x176FEB4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x17700B8 Offset: 0x17700B8 VA: 0x17700B8 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x1770374 Offset: 0x1770374 VA: 0x1770374 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x17704A4 Offset: 0x17704A4 VA: 0x17704A4
	public void BindTab() { }

	// RVA: 0x17705C8 Offset: 0x17705C8 VA: 0x17705C8
	private void OnSelectedTab(UIToggleButton button) { }

	// RVA: 0x177080C Offset: 0x177080C VA: 0x177080C
	private void OnRedStateCallback(bool result) { }

	// RVA: 0x1770880 Offset: 0x1770880 VA: 0x1770880
	public void SetData(ICustomCardTabData data) { }

	// RVA: 0x1770BF0 Offset: 0x1770BF0 VA: 0x1770BF0 Slot: 59
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x1770C48 Offset: 0x1770C48 VA: 0x1770C48 Slot: 56
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x1770C50 Offset: 0x1770C50 VA: 0x1770C50
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x17701DC Offset: 0x17701DC VA: 0x17701DC Slot: 58
	public void OnTemplateUIInit() { }

	// RVA: 0x1770C58 Offset: 0x1770C58 VA: 0x1770C58
	public void .ctor() { }

	// RVA: 0x1770CE0 Offset: 0x1770CE0 VA: 0x1770CE0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1770CE8 Offset: 0x1770CE8 VA: 0x1770CE8
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x1770CF0 Offset: 0x1770CF0 VA: 0x1770CF0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
