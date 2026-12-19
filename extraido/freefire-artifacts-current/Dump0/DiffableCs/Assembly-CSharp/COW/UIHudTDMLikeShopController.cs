// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTDMLikeShopController : UIHudInGameShopBaseController // TypeDefIndex: 22113
{

	// Fields
	private List<uint> m_ChoosedItemList; // 0xE8
	private Dictionary<uint, UIHudCSEquipCategoryController> m_CategroyMap; // 0xF0
	private TDMLikeShopConfigDataManager shopManager; // 0xF8
	[CompilerGenerated]
	private bool <Purchased>k__BackingField; // 0x100

	// Properties
	public bool Purchased { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x3932330 Offset: 0x3932330 VA: 0x3932330
	public void set_Purchased(bool value) { }

	[CompilerGenerated]
	// RVA: 0x3932338 Offset: 0x3932338 VA: 0x3932338
	public bool get_Purchased() { }

	// RVA: 0x3932340 Offset: 0x3932340 VA: 0x3932340
	public static ResourceID GetResourceID() { }

	// RVA: 0x39323EC Offset: 0x39323EC VA: 0x39323EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3932B8C Offset: 0x3932B8C VA: 0x3932B8C Slot: 58
	protected override void OnInitSpecialUIElement() { }

	// RVA: 0x3932C60 Offset: 0x3932C60 VA: 0x3932C60 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3932CC4 Offset: 0x3932CC4 VA: 0x3932CC4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x39326AC Offset: 0x39326AC VA: 0x39326AC
	private void SetUIData() { }

	// RVA: 0x39332A8 Offset: 0x39332A8 VA: 0x39332A8 Slot: 62
	protected override void OnPurchaseBtnClick() { }

	// RVA: 0x3933ACC Offset: 0x3933ACC VA: 0x3933ACC Slot: 66
	protected override void OnPurchaseTimeOut() { }

	// RVA: 0x3933BC4 Offset: 0x3933BC4 VA: 0x3933BC4 Slot: 64
	protected override void OnCloseBtnClick() { }

	// RVA: 0x3932DCC Offset: 0x3932DCC VA: 0x3932DCC
	private void ClearUIData() { }

	// RVA: 0x3933F90 Offset: 0x3933F90 VA: 0x3933F90
	protected void OnItemSelected(uint itemId) { }

	// RVA: 0x3932F3C Offset: 0x3932F3C VA: 0x3932F3C
	private void RefreshPrices() { }

	// RVA: 0x39340A8 Offset: 0x39340A8 VA: 0x39340A8 Slot: 63
	protected override void OnBuySameBtnClick() { }

	// RVA: 0x3933984 Offset: 0x3933984 VA: 0x3933984
	public void UpdateBuySameButtonEnable(bool isEnable) { }

	// RVA: 0x3933EE8 Offset: 0x3933EE8 VA: 0x3933EE8
	private bool CanModeCloseShopTemparory() { }

	// RVA: 0x39341B8 Offset: 0x39341B8 VA: 0x39341B8
	private void OnHelpButtonClick() { }

	// RVA: 0x3934284 Offset: 0x3934284 VA: 0x3934284
	private void OnPurchased(int data) { }

	// RVA: 0x39342F0 Offset: 0x39342F0 VA: 0x39342F0
	public void .ctor() { }

	// RVA: 0x39343D0 Offset: 0x39343D0 VA: 0x39343D0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39343D8 Offset: 0x39343D8 VA: 0x39343D8
	public void <>iFixBaseProxy_OnInitSpecialUIElement() { }

	// RVA: 0x39343E0 Offset: 0x39343E0 VA: 0x39343E0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x39343E8 Offset: 0x39343E8 VA: 0x39343E8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x39343F0 Offset: 0x39343F0 VA: 0x39343F0
	public void <>iFixBaseProxy_OnPurchaseBtnClick() { }

	// RVA: 0x39343F8 Offset: 0x39343F8 VA: 0x39343F8
	public void <>iFixBaseProxy_OnPurchaseTimeOut() { }

	// RVA: 0x3934400 Offset: 0x3934400 VA: 0x3934400
	public void <>iFixBaseProxy_OnCloseBtnClick() { }

	// RVA: 0x3934408 Offset: 0x3934408 VA: 0x3934408
	public void <>iFixBaseProxy_OnBuySameBtnClick() { }
}
