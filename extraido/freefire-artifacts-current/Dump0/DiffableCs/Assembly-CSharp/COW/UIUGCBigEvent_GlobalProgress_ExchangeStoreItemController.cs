// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIUGCBigEvent_GlobalProgress_ExchangeStoreItemController : UIEasyListItemController, IBigEventTemplateIdentifier // TypeDefIndex: 14826
{

	// Fields
	private UIUGCBigEvent_GlobalProgress_ExchangeStoreItemView m_View; // 0xC8
	private UIModelBigEventTemplate m_ModelBigEventTemplate; // 0xD0
	private UIModelInventory m_ModelInventory; // 0xD8
	private UIStandardItemMiniController m_ItemCtrl; // 0xE0
	private bool m_IsUniquedAndOwned; // 0xE8
	private bool m_SellOut; // 0xE9
	private bool m_LockState; // 0xEA
	private CustomEventStoreCommodityDesc m_Data; // 0xF0
	private UIUGCBigEvent_GlobalProgress_ExchangeStoreItemController.EStoreItemState m_StoreItemState; // 0xF8
	private EStoreTab m_StoreItemType; // 0xFC
	private Color m_NotPurchaseGray; // 0x100
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x110

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x17592F4 Offset: 0x17592F4 VA: 0x17592F4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1759398 Offset: 0x1759398 VA: 0x1759398 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x17596A8 Offset: 0x17596A8 VA: 0x17596A8 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x17597B8 Offset: 0x17597B8 VA: 0x17597B8 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1759914 Offset: 0x1759914 VA: 0x1759914
	private void RefreshView() { }

	// RVA: 0x1759BDC Offset: 0x1759BDC VA: 0x1759BDC
	private void SetCDNView() { }

	// RVA: 0x175A000 Offset: 0x175A000 VA: 0x175A000
	private void SetStoreItemState() { }

	// RVA: 0x1759DAC Offset: 0x1759DAC VA: 0x1759DAC
	private void SetStandardItemView() { }

	// RVA: 0x175A1CC Offset: 0x175A1CC VA: 0x175A1CC
	private void SetLimitedPurchaseView() { }

	// RVA: 0x175A52C Offset: 0x175A52C VA: 0x175A52C
	private void SetPurchaseBtnState() { }

	// RVA: 0x175A0BC Offset: 0x175A0BC VA: 0x175A0BC
	private void SetCurrencyIcon() { }

	// RVA: 0x175A8FC Offset: 0x175A8FC VA: 0x175A8FC
	private void OnPurchaseBtnClick() { }

	// RVA: 0x175ACE0 Offset: 0x175ACE0 VA: 0x175ACE0
	private void OnBtnLockClick() { }

	// RVA: 0x175AE60 Offset: 0x175AE60 VA: 0x175AE60 Slot: 67
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x175AEB8 Offset: 0x175AEB8 VA: 0x175AEB8 Slot: 64
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x175AEC0 Offset: 0x175AEC0 VA: 0x175AEC0
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x175AEC8 Offset: 0x175AEC8 VA: 0x175AEC8 Slot: 66
	public void OnTemplateUIInit() { }

	// RVA: 0x175AF44 Offset: 0x175AF44 VA: 0x175AF44
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x175AF88 Offset: 0x175AF88 VA: 0x175AF88
	private void <SetCDNView>b__17_0() { }

	// RVA: 0x175B028 Offset: 0x175B028 VA: 0x175B028
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x175B030 Offset: 0x175B030 VA: 0x175B030
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EStoreItemState // TypeDefIndex: 14825
{

	// Fields
	public int value__; // 0x0
	public const UIUGCBigEvent_GlobalProgress_ExchangeStoreItemController.EStoreItemState NONE = 0;
	public const UIUGCBigEvent_GlobalProgress_ExchangeStoreItemController.EStoreItemState NotEnoughToken = 1;
	public const UIUGCBigEvent_GlobalProgress_ExchangeStoreItemController.EStoreItemState CanPurchase = 2;
	public const UIUGCBigEvent_GlobalProgress_ExchangeStoreItemController.EStoreItemState NotInTime = 3;
}
