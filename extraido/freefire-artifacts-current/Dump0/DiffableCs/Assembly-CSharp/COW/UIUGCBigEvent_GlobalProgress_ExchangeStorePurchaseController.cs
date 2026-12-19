// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCBigEvent_GlobalProgress_ExchangeStorePurchaseController : UIMallPurchaseBaseController, IBigEventTemplateIdentifier // TypeDefIndex: 14827
{

	// Fields
	private CustomEventStoreCommodityDesc m_Data; // 0x150
	private UIModelBigEventTemplate m_ModelBigEventTemplate; // 0x158
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x160

	// Properties
	protected override int ItemCount { get; set; }
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x175B038 Offset: 0x175B038 VA: 0x175B038
	public static ResourceID GetResourceID() { }

	// RVA: 0x175B0DC Offset: 0x175B0DC VA: 0x175B0DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x175B230 Offset: 0x175B230 VA: 0x175B230 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x175B334 Offset: 0x175B334 VA: 0x175B334 Slot: 81
	protected override int get_ItemCount() { }

	// RVA: 0x175B38C Offset: 0x175B38C VA: 0x175B38C Slot: 82
	protected override void set_ItemCount(int value) { }

	// RVA: 0x175B478 Offset: 0x175B478 VA: 0x175B478
	private void OnExchangeBtnClick() { }

	// RVA: 0x175B520 Offset: 0x175B520 VA: 0x175B520 Slot: 86
	public virtual void RefreshData(CustomEventStoreCommodityDesc data) { }

	// RVA: 0x175B898 Offset: 0x175B898 VA: 0x175B898
	private void SetExchangeIcon(UISprite sprite) { }

	// RVA: 0x175B9CC Offset: 0x175B9CC VA: 0x175B9CC Slot: 87
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x175BA24 Offset: 0x175BA24 VA: 0x175BA24 Slot: 83
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x175BA2C Offset: 0x175BA2C VA: 0x175BA2C
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x175BA34 Offset: 0x175BA34 VA: 0x175BA34 Slot: 85
	public void OnTemplateUIInit() { }

	// RVA: 0x175BAB0 Offset: 0x175BAB0 VA: 0x175BAB0
	public void .ctor() { }

	// RVA: 0x175BAB8 Offset: 0x175BAB8 VA: 0x175BAB8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x175BAC0 Offset: 0x175BAC0 VA: 0x175BAC0
	public void <>iFixBaseProxy_OnSetNavigationController() { }

	// RVA: 0x175BAC8 Offset: 0x175BAC8 VA: 0x175BAC8
	public int <>iFixBaseProxy_get_ItemCount() { }

	// RVA: 0x175BAD0 Offset: 0x175BAD0 VA: 0x175BAD0
	public void <>iFixBaseProxy_set_ItemCount(int P0) { }
}
