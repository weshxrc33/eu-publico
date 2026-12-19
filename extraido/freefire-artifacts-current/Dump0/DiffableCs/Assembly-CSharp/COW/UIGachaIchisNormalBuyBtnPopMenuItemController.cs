// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaIchisNormalBuyBtnPopMenuItemController : UIBaseController // TypeDefIndex: 17121
{

	// Fields
	private UIGachaBuyBtnPopMenuItemBaseView m_View; // 0xB0
	private UIModelIchis m_ModelIchis; // 0xB8
	private UIModelGacha m_ModelGacha; // 0xC0
	private UIModelPrime m_ModelPrime; // 0xC8
	private UIModelInventory m_ModelInventory; // 0xD0
	private const string DIAMOND_CURRENCY_ICON = "UI_Icon_bigdiamond";
	private uint m_ChestId; // 0xD8
	private uint m_ChestSubId; // 0xDC
	private uint m_GachaId; // 0xE0
	private int m_Level; // 0xE4
	private Action<int> m_OnClick; // 0xE8
	private bool m_ClickRegistered; // 0xF0
	private static readonly Color SELECTED_PRICE_LABEL_COLOR; // 0x0
	private static readonly Color UNSELECTED_PRICE_LABEL_COLOR; // 0x10
	private static readonly Color DISCOUNT_ORIGINAL_LABEL_COLOR; // 0x20

	// Methods

	// RVA: 0x20BD630 Offset: 0x20BD630 VA: 0x20BD630
	public static ResourceID GetResourceID() { }

	// RVA: 0x20BD6E4 Offset: 0x20BD6E4 VA: 0x20BD6E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20BD9B8 Offset: 0x20BD9B8 VA: 0x20BD9B8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x20BDBD4 Offset: 0x20BDBD4 VA: 0x20BDBD4
	public void BindLevel(uint chestId, uint chestSubId, int level, uint gachaId, UIGachaBuyBtnController.BuyBtnState state, Action<int> onClick) { }

	// RVA: 0x20C010C Offset: 0x20C010C VA: 0x20C010C
	public void SetHighlight(bool isHighlight) { }

	// RVA: 0x20C0368 Offset: 0x20C0368 VA: 0x20C0368
	private void ApplyLabelColors(UIGachaBuyBtnBaseView v, bool isHighlight) { }

	// RVA: 0x20C0564 Offset: 0x20C0564 VA: 0x20C0564
	private static void SetLabelColor(UILabel label, Color color) { }

	// RVA: 0x20C0688 Offset: 0x20C0688 VA: 0x20C0688
	public UISprite GetTenBuyBg() { }

	// RVA: 0x20C074C Offset: 0x20C074C VA: 0x20C074C
	public int GetLevel() { }

	// RVA: 0x20BDE44 Offset: 0x20BDE44 VA: 0x20BDE44
	private UIGachaBuyBtnBaseView GetInnerView() { }

	// RVA: 0x20BFF90 Offset: 0x20BFF90 VA: 0x20BFF90
	private void RegisterClick(UIGachaBuyBtnBaseView v) { }

	// RVA: 0x20BDA24 Offset: 0x20BDA24 VA: 0x20BDA24
	private void UnregisterClick() { }

	// RVA: 0x20C07AC Offset: 0x20C07AC VA: 0x20C07AC
	private void OnTenBuyBtnClick() { }

	// RVA: 0x20BDF04 Offset: 0x20BDF04 VA: 0x20BDF04
	private void ResetVisuals(UIGachaBuyBtnBaseView v) { }

	// RVA: 0x20BE3A4 Offset: 0x20BE3A4 VA: 0x20BE3A4
	private void RefreshTenBuyLabel(UIGachaBuyBtnBaseView v, uint drawCount) { }

	// RVA: 0x20BFD58 Offset: 0x20BFD58 VA: 0x20BFD58
	private void ShowCurrencyUI(UIGachaBuyBtnBaseView v, ChestMultiPrice entry) { }

	// RVA: 0x20BF48C Offset: 0x20BF48C VA: 0x20BF48C
	private void ShowFreeUI(UIGachaBuyBtnBaseView v) { }

	// RVA: 0x20BE60C Offset: 0x20BE60C VA: 0x20BE60C
	private void ShowCouponUI(UIGachaBuyBtnBaseView v, ChestMultiPrice entry) { }

	// RVA: 0x20BF060 Offset: 0x20BF060 VA: 0x20BF060
	private void ShowMixedUI(UIGachaBuyBtnBaseView v, ChestMultiPrice entry) { }

	// RVA: 0x20BF6C8 Offset: 0x20BF6C8 VA: 0x20BF6C8
	private void ShowDiscountCurrencyUI(UIGachaBuyBtnBaseView v, ChestMultiPrice entry, uint discountPrice) { }

	// RVA: 0x20BE8A0 Offset: 0x20BE8A0 VA: 0x20BE8A0
	private void ShowDiscountMixedUI(UIGachaBuyBtnBaseView v, ChestMultiPrice entry, uint discountPrice) { }

	// RVA: 0x20C082C Offset: 0x20C082C VA: 0x20C082C
	private string ResolveCurrencySpriteName(uint gemPrice) { }

	// RVA: 0x20C08FC Offset: 0x20C08FC VA: 0x20C08FC
	private string ResolveGemsSpriteName(uint gemPrice) { }

	// RVA: 0x20C0A0C Offset: 0x20C0A0C VA: 0x20C0A0C
	public void .ctor() { }

	// RVA: 0x20C0A94 Offset: 0x20C0A94 VA: 0x20C0A94
	private static void .cctor() { }

	// RVA: 0x20C0B30 Offset: 0x20C0B30 VA: 0x20C0B30
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20C0B38 Offset: 0x20C0B38 VA: 0x20C0B38
	public void <>iFixBaseProxy_OnUIDestory() { }
}
