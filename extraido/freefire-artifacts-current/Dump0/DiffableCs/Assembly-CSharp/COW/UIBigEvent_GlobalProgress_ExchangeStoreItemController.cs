// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIBigEvent_GlobalProgress_ExchangeStoreItemController : UIEasyListItemController, IBigEventTemplateIdentifier // TypeDefIndex: 14795
{

	// Fields
	private UIBigEvent_GlobalProgress_ExchangeStoreItemView m_View; // 0xC8
	private UIModelBigEventTemplate m_ModelBigEventTemplate; // 0xD0
	private UIModelInventory m_ModelInventory; // 0xD8
	private UIStandardItemMiniController m_ItemCtrl; // 0xE0
	private bool m_IsUniquedAndOwned; // 0xE8
	private bool m_SellOut; // 0xE9
	private CustomEventStoreCommodityDesc m_Data; // 0xF0
	private UIBigEvent_GlobalProgress_ExchangeStoreItemController.EStoreItemState m_StoreItemState; // 0xF8
	private EStoreTab m_StoreItemType; // 0xFC
	private Color m_NotPurchaseGray; // 0x100
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x110

	// Properties
	protected UICommonRewardWndController.WndStyleEnum WndStyle { get; }
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x17360F8 Offset: 0x17360F8 VA: 0x17360F8
	public static ResourceID GetResourceID() { }

	// RVA: 0x173619C Offset: 0x173619C VA: 0x173619C
	protected UICommonRewardWndController.WndStyleEnum get_WndStyle() { }

	// RVA: 0x17361F4 Offset: 0x17361F4 VA: 0x17361F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1736504 Offset: 0x1736504 VA: 0x1736504 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x1736614 Offset: 0x1736614 VA: 0x1736614 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1736770 Offset: 0x1736770 VA: 0x1736770
	private void RefreshView() { }

	// RVA: 0x173697C Offset: 0x173697C VA: 0x173697C
	private void SetCDNView() { }

	// RVA: 0x1737078 Offset: 0x1737078 VA: 0x1737078
	private void SetStoreItemState() { }

	// RVA: 0x1736E24 Offset: 0x1736E24 VA: 0x1736E24
	private void SetStandardItemView() { }

	// RVA: 0x1737244 Offset: 0x1737244 VA: 0x1737244
	private void SetLimitedPurchaseView() { }

	// RVA: 0x17375A4 Offset: 0x17375A4 VA: 0x17375A4
	private void SetPurchaseBtnState() { }

	// RVA: 0x1737134 Offset: 0x1737134 VA: 0x1737134
	private void SetCurrencyIcon() { }

	// RVA: 0x1737A00 Offset: 0x1737A00 VA: 0x1737A00
	private void OnPurchaseBtnClick() { }

	// RVA: 0x1737F0C Offset: 0x1737F0C VA: 0x1737F0C
	private void OnBtnLockClick() { }

	// RVA: 0x173808C Offset: 0x173808C VA: 0x173808C Slot: 67
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x17380E4 Offset: 0x17380E4 VA: 0x17380E4 Slot: 64
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x17380EC Offset: 0x17380EC VA: 0x17380EC
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x17380F4 Offset: 0x17380F4 VA: 0x17380F4 Slot: 66
	public void OnTemplateUIInit() { }

	// RVA: 0x1738170 Offset: 0x1738170 VA: 0x1738170
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x17381B4 Offset: 0x17381B4 VA: 0x17381B4
	private void <SetCDNView>b__18_0() { }

	// RVA: 0x1738254 Offset: 0x1738254 VA: 0x1738254
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x173825C Offset: 0x173825C VA: 0x173825C
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EStoreItemState // TypeDefIndex: 14794
{

	// Fields
	public int value__; // 0x0
	public const UIBigEvent_GlobalProgress_ExchangeStoreItemController.EStoreItemState NONE = 0;
	public const UIBigEvent_GlobalProgress_ExchangeStoreItemController.EStoreItemState NotEnoughToken = 1;
	public const UIBigEvent_GlobalProgress_ExchangeStoreItemController.EStoreItemState CanPurchase = 2;
	public const UIBigEvent_GlobalProgress_ExchangeStoreItemController.EStoreItemState NotInTime = 3;
}
