// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaELS_TT53BuyBtnController : UIGachaBuyBtnController // TypeDefIndex: 20602
{

	// Fields
	private UIGachaELS_TT53BuyBtnView m_ELS_TT53BuyBtnView; // 0x140
	private GameObject m_OnceOneBtnUIFX; // 0x148
	private GameObject m_OnceTenBtnUIFX; // 0x150
	private GameObject m_OnceSwitchBtnVFX; // 0x158

	// Methods

	// RVA: 0x315F5FC Offset: 0x315F5FC VA: 0x315F5FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x315F6B0 Offset: 0x315F6B0 VA: 0x315F6B0 Slot: 88
	protected virtual void InitView() { }

	// RVA: 0x315F838 Offset: 0x315F838 VA: 0x315F838 Slot: 58
	protected override void InitBuyBtnBaseView() { }

	// RVA: 0x315F8A8 Offset: 0x315F8A8 VA: 0x315F8A8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x315F968 Offset: 0x315F968 VA: 0x315F968 Slot: 86
	public override void PurchaseSingle(uint chestID, UIModelGacha.GachaDrawType type, bool isRepurchase = false) { }

	// RVA: 0x315FBF0 Offset: 0x315FBF0 VA: 0x315FBF0 Slot: 87
	public override void PurchaseMulti(uint chestID, UIModelGacha.GachaDrawType type, bool isRepurchase = false) { }

	// RVA: 0x315FEFC Offset: 0x315FEFC VA: 0x315FEFC Slot: 80
	protected override void SetOneLimitPercentLabel(uint chestID) { }

	// RVA: 0x315FF60 Offset: 0x315FF60 VA: 0x315FF60 Slot: 74
	protected override void ShowNormalPurchaseUI(GachaDesc desc, UIModelGacha.GachaDrawType type) { }

	// RVA: 0x3160128 Offset: 0x3160128 VA: 0x3160128 Slot: 78
	protected override void ShowNormalMixedUI(GachaDesc desc) { }

	// RVA: 0x3160250 Offset: 0x3160250 VA: 0x3160250 Slot: 77
	protected override void ShowDiscountPurchaseUI(GachaDesc desc, UIModelGacha.GachaDrawType type) { }

	// RVA: 0x3160418 Offset: 0x3160418 VA: 0x3160418 Slot: 79
	protected override void ShowDiscountMixedUI(GachaDesc desc) { }

	// RVA: 0x3160540 Offset: 0x3160540 VA: 0x3160540 Slot: 76
	protected override void ShowLimitPurchaseUI(GachaDesc desc, UIModelGacha.GachaDrawType type, uint chestID) { }

	// RVA: 0x3160720 Offset: 0x3160720 VA: 0x3160720
	public void ShowOnceUIFX() { }

	// RVA: 0x3160AE4 Offset: 0x3160AE4 VA: 0x3160AE4
	public void .ctor() { }

	// RVA: 0x3160AEC Offset: 0x3160AEC VA: 0x3160AEC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3160AF4 Offset: 0x3160AF4 VA: 0x3160AF4
	public void <>iFixBaseProxy_PurchaseSingle(uint P0, UIModelGacha.GachaDrawType P1, bool P2) { }

	// RVA: 0x3160AFC Offset: 0x3160AFC VA: 0x3160AFC
	public void <>iFixBaseProxy_PurchaseMulti(uint P0, UIModelGacha.GachaDrawType P1, bool P2) { }

	// RVA: 0x3160B04 Offset: 0x3160B04 VA: 0x3160B04
	public void <>iFixBaseProxy_SetOneLimitPercentLabel(uint P0) { }

	// RVA: 0x3160B0C Offset: 0x3160B0C VA: 0x3160B0C
	public void <>iFixBaseProxy_ShowNormalPurchaseUI(GachaDesc P0, UIModelGacha.GachaDrawType P1) { }

	// RVA: 0x3160B14 Offset: 0x3160B14 VA: 0x3160B14
	public void <>iFixBaseProxy_ShowNormalMixedUI(GachaDesc P0) { }

	// RVA: 0x3160B1C Offset: 0x3160B1C VA: 0x3160B1C
	public void <>iFixBaseProxy_ShowDiscountPurchaseUI(GachaDesc P0, UIModelGacha.GachaDrawType P1) { }

	// RVA: 0x3160B24 Offset: 0x3160B24 VA: 0x3160B24
	public void <>iFixBaseProxy_ShowDiscountMixedUI(GachaDesc P0) { }

	// RVA: 0x3160B2C Offset: 0x3160B2C VA: 0x3160B2C
	public void <>iFixBaseProxy_ShowLimitPurchaseUI(GachaDesc P0, UIModelGacha.GachaDrawType P1, uint P2) { }
}
