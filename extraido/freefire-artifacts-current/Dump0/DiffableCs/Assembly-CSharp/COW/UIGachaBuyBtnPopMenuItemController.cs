// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaBuyBtnPopMenuItemController : UIBaseController // TypeDefIndex: 20549
{

	// Fields
	private UIGachaBuyBtnPopMenuItemBaseView m_View; // 0xB0
	private UIModelGacha m_ModelGacha; // 0xB8
	private UIModelPrime m_ModelPrime; // 0xC0
	private UIModelInventory m_ModelInventory; // 0xC8
	private const string DIAMOND_CURRENCY_ICON = "UI_Icon_bigdiamond";
	private uint m_ChestId; // 0xD0
	private int m_Level; // 0xD4
	private Action<int> m_OnClick; // 0xD8
	private bool m_ClickRegistered; // 0xE0
	private UIWidget m_SelectedBackground; // 0xE8
	private UIWidget m_GachaSelectedBackground; // 0xF0
	private bool m_UseGachaHighlight; // 0xF8
	private UISprite m_UnselectedBackground; // 0x100
	private UINetworkTexture m_SelectedBackgroundCDN; // 0x108
	private UINetworkTexture m_UnselectedBackgroundCDN; // 0x110
	private AdvertDesc m_BackgroundSkin; // 0x118
	private bool m_IsHighlighted; // 0x120
	private int m_BackgroundRequestVersion; // 0x124
	private static readonly Color SELECTED_PRICE_LABEL_COLOR; // 0x0
	private static readonly Color UNSELECTED_PRICE_LABEL_COLOR; // 0x10
	private static readonly Color DISCOUNT_ORIGINAL_LABEL_COLOR; // 0x20

	// Methods

	// RVA: 0x313BD88 Offset: 0x313BD88 VA: 0x313BD88
	public static ResourceID GetResourceID() { }

	// RVA: 0x313BE3C Offset: 0x313BE3C VA: 0x313BE3C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x313C2CC Offset: 0x313C2CC VA: 0x313C2CC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x313C57C Offset: 0x313C57C VA: 0x313C57C
	public void BindLevel(uint chestId, int level, UIGachaBuyBtnController.BuyBtnState state, Action<int> onClick, bool supportChangeSkin = true) { }

	// RVA: 0x313DA14 Offset: 0x313DA14 VA: 0x313DA14
	public void SetHighlight(bool isHighlight) { }

	// RVA: 0x313E044 Offset: 0x313E044 VA: 0x313E044
	private void OnEnable() { }

	// RVA: 0x313E0A4 Offset: 0x313E0A4 VA: 0x313E0A4
	private void OnDisable() { }

	// RVA: 0x313DCC4 Offset: 0x313DCC4 VA: 0x313DCC4
	private void RefreshBackground() { }

	// RVA: 0x313C500 Offset: 0x313C500 VA: 0x313C500
	private void ResetBackgrounds() { }

	// RVA: 0x313E10C Offset: 0x313E10C VA: 0x313E10C
	public int GetLevel() { }

	// RVA: 0x313DE50 Offset: 0x313DE50 VA: 0x313DE50
	private void ApplyLabelColors(UIGachaBuyBtnBaseView v, bool isHighlight) { }

	// RVA: 0x313E16C Offset: 0x313E16C VA: 0x313E16C
	private static void SetLabelColor(UILabel label, Color color) { }

	// RVA: 0x313C8FC Offset: 0x313C8FC VA: 0x313C8FC
	private UIGachaBuyBtnBaseView GetInnerView() { }

	// RVA: 0x313D8A0 Offset: 0x313D8A0 VA: 0x313D8A0
	private void RegisterClick(UIGachaBuyBtnBaseView v) { }

	// RVA: 0x313C350 Offset: 0x313C350 VA: 0x313C350
	private void UnregisterClick() { }

	// RVA: 0x313E288 Offset: 0x313E288 VA: 0x313E288
	private void OnTenBuyBtnClick() { }

	// RVA: 0x313C9B4 Offset: 0x313C9B4 VA: 0x313C9B4
	private void ResetVisuals(UIGachaBuyBtnBaseView v) { }

	// RVA: 0x313CE4C Offset: 0x313CE4C VA: 0x313CE4C
	private void RefreshTenBuyLabel(UIGachaBuyBtnBaseView v, uint drawCount, uint extraDrawCount) { }

	// RVA: 0x313D7BC Offset: 0x313D7BC VA: 0x313D7BC
	private void ShowCurrencyUI(UIGachaBuyBtnBaseView v) { }

	// RVA: 0x313E978 Offset: 0x313E978 VA: 0x313E978
	private void ShowNormalCurrencyUI(UIGachaBuyBtnBaseView v, uint price) { }

	// RVA: 0x313E300 Offset: 0x313E300 VA: 0x313E300
	private void ShowDiscountCurrencyUI(UIGachaBuyBtnBaseView v, uint origin, uint current) { }

	// RVA: 0x313D588 Offset: 0x313D588 VA: 0x313D588
	private void ShowFreeUI(UIGachaBuyBtnBaseView v) { }

	// RVA: 0x313D254 Offset: 0x313D254 VA: 0x313D254
	private void ShowCouponUI(UIGachaBuyBtnBaseView v) { }

	// RVA: 0x313D4C0 Offset: 0x313D4C0 VA: 0x313D4C0
	private void ShowMixedUI(UIGachaBuyBtnBaseView v) { }

	// RVA: 0x313F47C Offset: 0x313F47C VA: 0x313F47C
	private void ShowNormalMixedUI(UIGachaBuyBtnBaseView v, uint exchangeType) { }

	// RVA: 0x313EC5C Offset: 0x313EC5C VA: 0x313EC5C
	private void ShowDiscountMixedUI(UIGachaBuyBtnBaseView v, uint exchangeType) { }

	// RVA: 0x313EB94 Offset: 0x313EB94 VA: 0x313EB94
	private string ResolveCurrencySpriteName(uint gemPrice) { }

	// RVA: 0x313F89C Offset: 0x313F89C VA: 0x313F89C
	private string ResolveGemsSpriteName(uint gemPrice) { }

	// RVA: 0x313F9A4 Offset: 0x313F9A4 VA: 0x313F9A4
	public void .ctor() { }

	// RVA: 0x313FA2C Offset: 0x313FA2C VA: 0x313FA2C
	private static void .cctor() { }

	// RVA: 0x313FAC8 Offset: 0x313FAC8 VA: 0x313FAC8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x313FAD0 Offset: 0x313FAD0 VA: 0x313FAD0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 20548
{

	// Fields
	public UIGachaBuyBtnPopMenuItemController <>4__this; // 0x10
	public int requestVersion; // 0x18

	// Methods

	// RVA: 0x313E104 Offset: 0x313E104 VA: 0x313E104
	public void .ctor() { }

	// RVA: 0x313FAD8 Offset: 0x313FAD8 VA: 0x313FAD8
	internal bool <RefreshBackground>b__0() { }
}
