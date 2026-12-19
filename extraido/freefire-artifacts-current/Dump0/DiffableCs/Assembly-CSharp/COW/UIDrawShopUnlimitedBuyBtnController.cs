// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopUnlimitedBuyBtnController : UIDrawShopBuyBtnBaseController // TypeDefIndex: 16556
{

	// Fields
	private GameObject m_LeftButtonVFX; // 0x128
	private ResourceID m_LeftButtonVFXResId; // 0x130
	private GameObject m_RightButtonVFX; // 0x138
	private ResourceID m_RightButtonVFXResId; // 0x140
	private readonly Dictionary<UIWidget, Color> m_OriginalButtonTextColors; // 0x148
	private uint m_SelectedPoolAwardIndex; // 0x150
	private static readonly Color UNSELECTED_GRAY_COLOR; // 0x0
	private static readonly Color SELECTED_NORMAL_COLOR; // 0x10
	private GameObject m_LeftDiscountVFX; // 0x158
	private ResourceID m_LeftDiscountVFXResId; // 0x160
	private GameObject m_RightDiscountVFX; // 0x168
	private ResourceID m_RightDiscountVFXResId; // 0x170
	private Color m_OriginalSingleLimitPercentColor; // 0x174
	private bool m_SingleLimitPercentColorCached; // 0x184
	private Color m_OriginalMultiLimitPercentColor; // 0x188
	private bool m_MultiLimitPercentColorCached; // 0x198

	// Methods

	// RVA: 0x1E1D650 Offset: 0x1E1D650 VA: 0x1E1D650
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E1D6FC Offset: 0x1E1D6FC VA: 0x1E1D6FC Slot: 58
	protected override void InitViewSetting() { }

	// RVA: 0x1E1D790 Offset: 0x1E1D790 VA: 0x1E1D790 Slot: 60
	public override void OnSingleBuy(bool isRepurchase) { }

	// RVA: 0x1E1DA04 Offset: 0x1E1DA04 VA: 0x1E1DA04
	private void DoSingleBuy(bool isRepurchase) { }

	// RVA: 0x1E1E0F0 Offset: 0x1E1E0F0 VA: 0x1E1E0F0 Slot: 61
	public override void OnMultiBuy(bool isRepurchase) { }

	// RVA: 0x1E1E260 Offset: 0x1E1E260 VA: 0x1E1E260
	private void DoMultiBuy(bool isRepurchase) { }

	// RVA: 0x1E1DD90 Offset: 0x1E1DD90 VA: 0x1E1DD90
	private void ShowPurchaseConfirmWindow(UIModelDrawShop.EDrawShopDrawType drawType, UIModelDrawShop.EDrawShopBuyBtnState state, bool isRepurchase) { }

	// RVA: 0x1E1DC18 Offset: 0x1E1DC18 VA: 0x1E1DC18
	private void ExecuteSinglePurchase(bool isRepurchase) { }

	// RVA: 0x1E1E474 Offset: 0x1E1E474 VA: 0x1E1E474
	private void ExecuteMultiPurchase(bool isRepurchase) { }

	// RVA: 0x1E1DC98 Offset: 0x1E1DC98 VA: 0x1E1DC98
	private bool WillConsumePrimeGems(UIModelDrawShop.EDrawShopDrawType drawType, UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1E1E554 Offset: 0x1E1E554 VA: 0x1E1E554 Slot: 62
	protected override UIModelDrawShop.EDrawShopBuyBtnState CalcBuyBtnState(UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x1E1E5C4 Offset: 0x1E1E5C4 VA: 0x1E1E5C4 Slot: 90
	protected override void OnRefreshBuyBtn() { }

	// RVA: 0x1E1E9B8 Offset: 0x1E1E9B8 VA: 0x1E1E9B8
	public UIModelDrawShop.UnlimitedDiscountResult GetDiscountResult(UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x1E1EA40 Offset: 0x1E1EA40 VA: 0x1E1EA40 Slot: 67
	protected override UIDrawShopBuyBtnBaseController.DiscountDisplayInfo GetDiscountDisplayInfo(UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x1E1EB48 Offset: 0x1E1EB48 VA: 0x1E1EB48
	public UIModelDrawShop.EDrawShopDiscountType GetActiveDiscountType(UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x1E1EC18 Offset: 0x1E1EC18 VA: 0x1E1EC18
	public uint GetCurrentDiscountPrice(UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x1E1ECE8 Offset: 0x1E1ECE8 VA: 0x1E1ECE8
	public UIModelDrawShop.UnlimitedMixedPurchaseResult GetMixedPurchaseResult(int exchangeIndex) { }

	// RVA: 0x1E1ED70 Offset: 0x1E1ED70 VA: 0x1E1ED70 Slot: 65
	protected override bool CalcMixedPurchaseInfo(UIModelDrawShop.EDrawShopDrawType drawType, int exchangeIndex, out uint couponDrawCount, out uint couponCost, out uint currencyCost) { }

	// RVA: 0x1E1EEBC Offset: 0x1E1EEBC VA: 0x1E1EEBC Slot: 81
	protected override void PurchaseSingle(bool isRepurchase) { }

	// RVA: 0x1E1F0B0 Offset: 0x1E1F0B0 VA: 0x1E1F0B0 Slot: 82
	protected override void PurchaseMulti(bool isRepurchase) { }

	// RVA: 0x1E1EF70 Offset: 0x1E1EF70 VA: 0x1E1EF70
	private void ExecuteDrawRequest(UIModelDrawShop.EDrawShopDrawType drawType, uint selectedItemIndex, bool isRepurchase) { }

	// RVA: 0x1E1F124 Offset: 0x1E1F124 VA: 0x1E1F124 Slot: 63
	protected override bool CheckCurrencyEnough(UIModelDrawShop.EDrawShopDrawType drawType, UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1E1F1A8 Offset: 0x1E1F1A8 VA: 0x1E1F1A8 Slot: 86
	protected override uint GetRequiredCurrency(UIModelDrawShop.EDrawShopDrawType drawType, UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1E1F2D4 Offset: 0x1E1F2D4 VA: 0x1E1F2D4 Slot: 64
	protected override bool CheckCouponEnough(UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x1E1F344 Offset: 0x1E1F344 VA: 0x1E1F344
	public void SetSelectedPoolAwardIndex(uint index) { }

	// RVA: 0x1E1F3A8 Offset: 0x1E1F3A8 VA: 0x1E1F3A8
	public void ClearSelectedPoolAwardIndex() { }

	// RVA: 0x1E1D9A4 Offset: 0x1E1D9A4 VA: 0x1E1D9A4
	public bool IsItemSelected() { }

	// RVA: 0x1E1E4FC Offset: 0x1E1E4FC VA: 0x1E1E4FC
	protected uint GetSelectedPoolAwardIndex() { }

	// RVA: 0x1E1E628 Offset: 0x1E1E628 VA: 0x1E1E628
	private void UpdateSingleBuyBtnSelectionState() { }

	// RVA: 0x1E1F408 Offset: 0x1E1F408 VA: 0x1E1F408 Slot: 75
	protected override void ApplySingleBtnSkin() { }

	// RVA: 0x1E20788 Offset: 0x1E20788 VA: 0x1E20788 Slot: 76
	protected override void ApplyMultiBtnSkin() { }

	// RVA: 0x1E218E8 Offset: 0x1E218E8 VA: 0x1E218E8 Slot: 77
	protected override void ApplySingleBtnSkinByState(UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1E21944 Offset: 0x1E21944 VA: 0x1E21944 Slot: 78
	protected override void ApplyMultiBtnSkinByState(UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1E219A0 Offset: 0x1E219A0 VA: 0x1E219A0 Slot: 79
	protected override void ResetSingleBtnSkin() { }

	// RVA: 0x1E21E00 Offset: 0x1E21E00 VA: 0x1E21E00 Slot: 80
	protected override void ResetMultiBtnSkin() { }

	// RVA: 0x1E1F5D4 Offset: 0x1E1F5D4 VA: 0x1E1F5D4
	private void ApplyLeftButtonCDN(string cdnUrl) { }

	// RVA: 0x1E20954 Offset: 0x1E20954 VA: 0x1E20954
	private void ApplyRightButtonCDN(string cdnUrl) { }

	// RVA: 0x1E1F7D0 Offset: 0x1E1F7D0 VA: 0x1E1F7D0
	private void ApplyLeftDiscountCDN(string cdnUrl) { }

	// RVA: 0x1E20B50 Offset: 0x1E20B50 VA: 0x1E20B50
	private void ApplyRightDiscountCDN(string cdnUrl) { }

	// RVA: 0x1E1F9CC Offset: 0x1E1F9CC VA: 0x1E1F9CC
	private void ApplyLeftButtonVFX(string vfxName) { }

	// RVA: 0x1E21CEC Offset: 0x1E21CEC VA: 0x1E21CEC
	private void DestroyLeftButtonVFX() { }

	// RVA: 0x1E20D4C Offset: 0x1E20D4C VA: 0x1E20D4C
	private void ApplyRightButtonVFX(string vfxName) { }

	// RVA: 0x1E2214C Offset: 0x1E2214C VA: 0x1E2214C
	private void DestroyRightButtonVFX() { }

	// RVA: 0x1E1FEA8 Offset: 0x1E1FEA8 VA: 0x1E1FEA8
	private void ApplyLeftDiscountVFX(string vfxName) { }

	// RVA: 0x1E22260 Offset: 0x1E22260 VA: 0x1E22260
	private void DestroyLeftDiscountVFX() { }

	// RVA: 0x1E21228 Offset: 0x1E21228 VA: 0x1E21228
	private void ApplyRightDiscountVFX(string vfxName) { }

	// RVA: 0x1E22374 Offset: 0x1E22374 VA: 0x1E22374
	private void DestroyRightDiscountVFX() { }

	// RVA: 0x1E20260 Offset: 0x1E20260 VA: 0x1E20260
	private void ApplyDiscountPos(GameObject discountTag, string posStr) { }

	// RVA: 0x1E22488 Offset: 0x1E22488 VA: 0x1E22488
	private static bool TryParseVector3(string str, out Vector3 result) { }

	// RVA: 0x1E203C0 Offset: 0x1E203C0 VA: 0x1E203C0
	private void ApplyDiscountTextColor(UILabel label, string hexColor, ref Color originalColor, ref bool cached) { }

	// RVA: 0x1E22638 Offset: 0x1E22638 VA: 0x1E22638
	private static bool TryParseHexColor(string hex, out Color color) { }

	// RVA: 0x1E20560 Offset: 0x1E20560 VA: 0x1E20560
	private void ApplySingleButtonTextColors(string hexColor) { }

	// RVA: 0x1E215E0 Offset: 0x1E215E0 VA: 0x1E215E0
	private void ApplyMultiButtonTextColors(string hexColor) { }

	// RVA: 0x1E227EC Offset: 0x1E227EC VA: 0x1E227EC
	private void ApplyButtonTextColor(UIWidget widget, bool hasConfiguredColor, Color targetColor) { }

	// RVA: 0x1E229A0 Offset: 0x1E229A0 VA: 0x1E229A0
	public void .ctor() { }

	// RVA: 0x1E22A80 Offset: 0x1E22A80 VA: 0x1E22A80
	private static void .cctor() { }

	// RVA: 0x1E22AD8 Offset: 0x1E22AD8 VA: 0x1E22AD8
	public void <>iFixBaseProxy_OnSingleBuy(bool P0) { }

	// RVA: 0x1E22AE0 Offset: 0x1E22AE0 VA: 0x1E22AE0
	public void <>iFixBaseProxy_OnMultiBuy(bool P0) { }

	// RVA: 0x1E22AE8 Offset: 0x1E22AE8 VA: 0x1E22AE8
	public UIModelDrawShop.EDrawShopBuyBtnState <>iFixBaseProxy_CalcBuyBtnState(UIModelDrawShop.EDrawShopDrawType P0) { }

	// RVA: 0x1E22AF0 Offset: 0x1E22AF0 VA: 0x1E22AF0
	public void <>iFixBaseProxy_OnRefreshBuyBtn() { }

	// RVA: 0x1E22AF8 Offset: 0x1E22AF8 VA: 0x1E22AF8
	public UIDrawShopBuyBtnBaseController.DiscountDisplayInfo <>iFixBaseProxy_GetDiscountDisplayInfo(UIModelDrawShop.EDrawShopDrawType P0) { }

	// RVA: 0x1E22B00 Offset: 0x1E22B00 VA: 0x1E22B00
	public bool <>iFixBaseProxy_CalcMixedPurchaseInfo(UIModelDrawShop.EDrawShopDrawType P0, int P1, out uint P2, out uint P3, out uint P4) { }

	// RVA: 0x1E22B08 Offset: 0x1E22B08 VA: 0x1E22B08
	public void <>iFixBaseProxy_PurchaseSingle(bool P0) { }

	// RVA: 0x1E22B10 Offset: 0x1E22B10 VA: 0x1E22B10
	public void <>iFixBaseProxy_PurchaseMulti(bool P0) { }

	// RVA: 0x1E22B18 Offset: 0x1E22B18 VA: 0x1E22B18
	public bool <>iFixBaseProxy_CheckCurrencyEnough(UIModelDrawShop.EDrawShopDrawType P0, UIModelDrawShop.EDrawShopBuyBtnState P1) { }

	// RVA: 0x1E22B20 Offset: 0x1E22B20 VA: 0x1E22B20
	public uint <>iFixBaseProxy_GetRequiredCurrency(UIModelDrawShop.EDrawShopDrawType P0, UIModelDrawShop.EDrawShopBuyBtnState P1) { }

	// RVA: 0x1E22B28 Offset: 0x1E22B28 VA: 0x1E22B28
	public bool <>iFixBaseProxy_CheckCouponEnough(UIModelDrawShop.EDrawShopDrawType P0) { }

	// RVA: 0x1E22B30 Offset: 0x1E22B30 VA: 0x1E22B30
	public void <>iFixBaseProxy_ApplySingleBtnSkin() { }

	// RVA: 0x1E22B38 Offset: 0x1E22B38 VA: 0x1E22B38
	public void <>iFixBaseProxy_ApplyMultiBtnSkin() { }

	// RVA: 0x1E22B40 Offset: 0x1E22B40 VA: 0x1E22B40
	public void <>iFixBaseProxy_ApplySingleBtnSkinByState(UIModelDrawShop.EDrawShopBuyBtnState P0) { }

	// RVA: 0x1E22B48 Offset: 0x1E22B48 VA: 0x1E22B48
	public void <>iFixBaseProxy_ApplyMultiBtnSkinByState(UIModelDrawShop.EDrawShopBuyBtnState P0) { }

	// RVA: 0x1E22B50 Offset: 0x1E22B50 VA: 0x1E22B50
	public void <>iFixBaseProxy_ResetSingleBtnSkin() { }

	// RVA: 0x1E22B58 Offset: 0x1E22B58 VA: 0x1E22B58
	public void <>iFixBaseProxy_ResetMultiBtnSkin() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 16552
{

	// Fields
	public UIDrawShopUnlimitedBuyBtnController <>4__this; // 0x10
	public bool isRepurchase; // 0x18

	// Methods

	// RVA: 0x1E1E4F4 Offset: 0x1E1E4F4 VA: 0x1E1E4F4
	public void .ctor() { }

	// RVA: 0x1E22B60 Offset: 0x1E22B60 VA: 0x1E22B60
	internal void <ShowPurchaseConfirmWindow>b__0(bool success) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_0 // TypeDefIndex: 16553
{

	// Fields
	public UIDrawShopUnlimitedBuyBtnController <>4__this; // 0x10
	public bool isRepurchase; // 0x18

	// Methods

	// RVA: 0x1E1F11C Offset: 0x1E1F11C VA: 0x1E1F11C
	public void .ctor() { }

	// RVA: 0x1E22BD0 Offset: 0x1E22BD0 VA: 0x1E22BD0
	internal void <ExecuteDrawRequest>b__0(bool success) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 16554
{

	// Fields
	public UIDrawShopUnlimitedBuyBtnController <>4__this; // 0x10
	public bool isRepurchase; // 0x18

	// Methods

	// RVA: 0x1E1D99C Offset: 0x1E1D99C VA: 0x1E1D99C
	public void .ctor() { }

	// RVA: 0x1E22C40 Offset: 0x1E22C40 VA: 0x1E22C40
	internal void <OnSingleBuy>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 16555
{

	// Fields
	public UIDrawShopUnlimitedBuyBtnController <>4__this; // 0x10
	public bool isRepurchase; // 0x18

	// Methods

	// RVA: 0x1E1E258 Offset: 0x1E1E258 VA: 0x1E1E258
	public void .ctor() { }

	// RVA: 0x1E22C60 Offset: 0x1E22C60 VA: 0x1E22C60
	internal void <OnMultiBuy>b__0() { }
}
