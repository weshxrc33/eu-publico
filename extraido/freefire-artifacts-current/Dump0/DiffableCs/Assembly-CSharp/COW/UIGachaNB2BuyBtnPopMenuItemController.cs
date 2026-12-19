// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaNB2BuyBtnPopMenuItemController : UIBaseController // TypeDefIndex: 20730
{

	// Fields
	private UIGachaNB2BuyBtnPopMenuItemView m_View; // 0xB0
	private UIModelGacha m_ModelGacha; // 0xB8
	private UIModelPrime m_ModelPrime; // 0xC0
	private UIModelInventory m_ModelInventory; // 0xC8
	private const string DIAMOND_CURRENCY_ICON = "UI_Icon_bigdiamond";
	private uint m_ChestId; // 0xD0
	private int m_Level; // 0xD4
	private Action<int> m_OnClick; // 0xD8
	private bool m_ClickRegistered; // 0xE0
	private static readonly Color SELECTED_PRICE_LABEL_COLOR; // 0x0
	private static readonly Color UNSELECTED_PRICE_LABEL_COLOR; // 0x10
	private static readonly Color DISCOUNT_ORIGINAL_LABEL_COLOR; // 0x20

	// Methods

	// RVA: 0x31FED10 Offset: 0x31FED10 VA: 0x31FED10
	public static ResourceID GetResourceID() { }

	// RVA: 0x31FEDC4 Offset: 0x31FEDC4 VA: 0x31FEDC4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x31FF010 Offset: 0x31FF010 VA: 0x31FF010 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x31FF278 Offset: 0x31FF278 VA: 0x31FF278
	public void BindLevel(uint chestId, int level, UIGachaBuyBtnController.BuyBtnState state, Action<int> onClick) { }

	// RVA: 0x3200590 Offset: 0x3200590 VA: 0x3200590
	public void SetHighlight(bool isHighlight) { }

	// RVA: 0x32009F8 Offset: 0x32009F8 VA: 0x32009F8
	public int GetLevel() { }

	// RVA: 0x3200804 Offset: 0x3200804 VA: 0x3200804
	private void ApplyLabelColors(UIGachaBuyBtnBaseView v, bool isHighlight) { }

	// RVA: 0x3200A58 Offset: 0x3200A58 VA: 0x3200A58
	private static void SetLabelColor(UILabel label, Color color) { }

	// RVA: 0x31FF4C0 Offset: 0x31FF4C0 VA: 0x31FF4C0
	private UIGachaBuyBtnBaseView GetInnerView() { }

	// RVA: 0x320041C Offset: 0x320041C VA: 0x320041C
	private void RegisterClick(UIGachaBuyBtnBaseView v) { }

	// RVA: 0x31FF07C Offset: 0x31FF07C VA: 0x31FF07C
	private void UnregisterClick() { }

	// RVA: 0x3200B74 Offset: 0x3200B74 VA: 0x3200B74
	private void OnTenBuyBtnClick() { }

	// RVA: 0x31FF530 Offset: 0x31FF530 VA: 0x31FF530
	private void ResetVisuals(UIGachaBuyBtnBaseView v) { }

	// RVA: 0x31FF9C8 Offset: 0x31FF9C8 VA: 0x31FF9C8
	private void RefreshTenBuyLabel(UIGachaBuyBtnBaseView v, uint drawCount, uint extraDrawCount) { }

	// RVA: 0x3200338 Offset: 0x3200338 VA: 0x3200338
	private void ShowCurrencyUI(UIGachaBuyBtnBaseView v) { }

	// RVA: 0x3201264 Offset: 0x3201264 VA: 0x3201264
	private void ShowNormalCurrencyUI(UIGachaBuyBtnBaseView v, uint price) { }

	// RVA: 0x3200BEC Offset: 0x3200BEC VA: 0x3200BEC
	private void ShowDiscountCurrencyUI(UIGachaBuyBtnBaseView v, uint origin, uint current) { }

	// RVA: 0x3200104 Offset: 0x3200104 VA: 0x3200104
	private void ShowFreeUI(UIGachaBuyBtnBaseView v) { }

	// RVA: 0x31FFDD0 Offset: 0x31FFDD0 VA: 0x31FFDD0
	private void ShowCouponUI(UIGachaBuyBtnBaseView v) { }

	// RVA: 0x320003C Offset: 0x320003C VA: 0x320003C
	private void ShowMixedUI(UIGachaBuyBtnBaseView v) { }

	// RVA: 0x3201D68 Offset: 0x3201D68 VA: 0x3201D68
	private void ShowNormalMixedUI(UIGachaBuyBtnBaseView v, uint exchangeType) { }

	// RVA: 0x3201548 Offset: 0x3201548 VA: 0x3201548
	private void ShowDiscountMixedUI(UIGachaBuyBtnBaseView v, uint exchangeType) { }

	// RVA: 0x3201480 Offset: 0x3201480 VA: 0x3201480
	private string ResolveCurrencySpriteName(uint gemPrice) { }

	// RVA: 0x3202188 Offset: 0x3202188 VA: 0x3202188
	private string ResolveGemsSpriteName(uint gemPrice) { }

	// RVA: 0x3202290 Offset: 0x3202290 VA: 0x3202290
	public void .ctor() { }

	// RVA: 0x3202318 Offset: 0x3202318 VA: 0x3202318
	private static void .cctor() { }

	// RVA: 0x32023B4 Offset: 0x32023B4 VA: 0x32023B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32023BC Offset: 0x32023BC VA: 0x32023BC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
