// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_GlobalProgress_ExchangeStorePurchaseController : UIMallPurchaseBaseController, IBigEventTemplateIdentifier // TypeDefIndex: 14796
{

	// Fields
	private CustomEventStoreCommodityDesc m_Data; // 0x150
	private UIModelBigEventTemplate m_ModelBigEventTemplate; // 0x158
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x160

	// Properties
	protected UICommonRewardWndController.WndStyleEnum WndStyle { get; }
	protected override int ItemCount { get; set; }
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x1738264 Offset: 0x1738264 VA: 0x1738264
	public static ResourceID GetResourceID() { }

	// RVA: 0x1738308 Offset: 0x1738308 VA: 0x1738308
	protected UICommonRewardWndController.WndStyleEnum get_WndStyle() { }

	// RVA: 0x1738360 Offset: 0x1738360 VA: 0x1738360 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x17384B4 Offset: 0x17384B4 VA: 0x17384B4 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x17385B8 Offset: 0x17385B8 VA: 0x17385B8 Slot: 81
	protected override int get_ItemCount() { }

	// RVA: 0x1738610 Offset: 0x1738610 VA: 0x1738610 Slot: 82
	protected override void set_ItemCount(int value) { }

	// RVA: 0x17386FC Offset: 0x17386FC VA: 0x17386FC
	private void OnExchangeBtnClick() { }

	// RVA: 0x17387EC Offset: 0x17387EC VA: 0x17387EC Slot: 86
	public virtual void RefreshData(CustomEventStoreCommodityDesc data) { }

	// RVA: 0x1738B64 Offset: 0x1738B64 VA: 0x1738B64
	private void SetExchangeIcon(UISprite sprite) { }

	// RVA: 0x1738C98 Offset: 0x1738C98 VA: 0x1738C98 Slot: 87
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x1738CF0 Offset: 0x1738CF0 VA: 0x1738CF0 Slot: 83
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x1738CF8 Offset: 0x1738CF8 VA: 0x1738CF8
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x1738D00 Offset: 0x1738D00 VA: 0x1738D00 Slot: 85
	public void OnTemplateUIInit() { }

	// RVA: 0x1738D7C Offset: 0x1738D7C VA: 0x1738D7C
	public void .ctor() { }

	// RVA: 0x1738D84 Offset: 0x1738D84 VA: 0x1738D84
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1738D8C Offset: 0x1738D8C VA: 0x1738D8C
	public void <>iFixBaseProxy_OnSetNavigationController() { }

	// RVA: 0x1738D94 Offset: 0x1738D94 VA: 0x1738D94
	public int <>iFixBaseProxy_get_ItemCount() { }

	// RVA: 0x1738D9C Offset: 0x1738D9C VA: 0x1738D9C
	public void <>iFixBaseProxy_set_ItemCount(int P0) { }
}
