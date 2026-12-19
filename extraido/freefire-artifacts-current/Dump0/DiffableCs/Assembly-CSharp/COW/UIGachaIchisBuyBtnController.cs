// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaIchisBuyBtnController : UIGachaBuyBtnController // TypeDefIndex: 17099
{

	// Fields
	private UIModelIchis m_ModelIchis; // 0x140
	private UIGachaIchisNormalBuyBtnView m_IchisBuyBtnView; // 0x148
	private List<UIGachaIchisNormalBuyBtnPopMenuItemController> m_PopItems; // 0x150
	private bool m_PopOpen; // 0x158
	private uint m_IchisChestId; // 0x15C
	private uint m_IchisChestSubId; // 0x160
	private bool m_IchisChestBound; // 0x164

	// Properties
	protected override bool UseSharedPopMenu { get; }

	// Methods

	// RVA: 0x209D930 Offset: 0x209D930 VA: 0x209D930
	public static ResourceID GetResourceID() { }

	// RVA: 0x209D9E4 Offset: 0x209D9E4 VA: 0x209D9E4 Slot: 58
	protected override void InitBuyBtnBaseView() { }

	// RVA: 0x209DA54 Offset: 0x209DA54 VA: 0x209DA54 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x209DD5C Offset: 0x209DD5C VA: 0x209DD5C
	public void SetChestIds(uint chestId, uint chestSubId) { }

	// RVA: 0x209E050 Offset: 0x209E050 VA: 0x209E050
	public void OnSharedPoolSwitched() { }

	// RVA: 0x209E0C8 Offset: 0x209E0C8 VA: 0x209E0C8 Slot: 64
	protected override UIGachaBuyBtnController.BuyBtnState CalOneBuyBtnState(uint chestID) { }

	// RVA: 0x209E1D4 Offset: 0x209E1D4 VA: 0x209E1D4 Slot: 65
	protected override UIGachaBuyBtnController.BuyBtnState CalTenBuyBtnState(uint chestID) { }

	// RVA: 0x209E444 Offset: 0x209E444 VA: 0x209E444
	private static bool HasPartialCoupon(uint couponNeed, uint couponCount, uint drawCount) { }

	// RVA: 0x209E558 Offset: 0x209E558 VA: 0x209E558 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x209E5C4 Offset: 0x209E5C4 VA: 0x209E5C4 Slot: 81
	protected override void OnRefreshBuyBtn() { }

	// RVA: 0x209E8BC Offset: 0x209E8BC VA: 0x209E8BC Slot: 66
	protected override bool get_UseSharedPopMenu() { }

	// RVA: 0x209E918 Offset: 0x209E918 VA: 0x209E918 Slot: 67
	protected override void OnPopMenuBtnClick() { }

	// RVA: 0x209E654 Offset: 0x209E654 VA: 0x209E654
	private void RefreshIchisPopMenuBtn() { }

	// RVA: 0x209E9C4 Offset: 0x209E9C4 VA: 0x209E9C4
	private void OpenPopMenu() { }

	// RVA: 0x209DE14 Offset: 0x209DE14 VA: 0x209DE14
	private void ClosePopMenu() { }

	// RVA: 0x209F404 Offset: 0x209F404 VA: 0x209F404
	private void OnPopListClickMaskClick() { }

	// RVA: 0x209EBB8 Offset: 0x209EBB8 VA: 0x209EBB8
	private void BuildPopItems() { }

	// RVA: 0x209F47C Offset: 0x209F47C VA: 0x209F47C
	private void RefreshPopMenuGridBG(int itemCount) { }

	// RVA: 0x209F724 Offset: 0x209F724 VA: 0x209F724
	private void OnPopItemClick(int level) { }

	// RVA: 0x209F940 Offset: 0x209F940 VA: 0x209F940 Slot: 77
	protected override void ShowDiscountPurchaseUI(GachaDesc desc, UIModelGacha.GachaDrawType type) { }

	// RVA: 0x20A00F8 Offset: 0x20A00F8 VA: 0x20A00F8 Slot: 78
	protected override void ShowNormalMixedUI(GachaDesc desc) { }

	// RVA: 0x20A036C Offset: 0x20A036C VA: 0x20A036C Slot: 79
	protected override void ShowDiscountMixedUI(GachaDesc desc) { }

	// RVA: 0x20A0928 Offset: 0x20A0928 VA: 0x20A0928 Slot: 83
	protected override uint GetGemPrice(UIModelGacha.GachaDrawType drawType) { }

	// RVA: 0x20A0A90 Offset: 0x20A0A90 VA: 0x20A0A90 Slot: 84
	protected override uint GetNormalMixedGemPrice() { }

	// RVA: 0x20A0D3C Offset: 0x20A0D3C VA: 0x20A0D3C Slot: 85
	protected override uint GetDiscountMixedGemPrice() { }

	// RVA: 0x20A0C4C Offset: 0x20A0C4C VA: 0x20A0C4C
	private int GetIchisMultiLevel() { }

	// RVA: 0x20A0CBC Offset: 0x20A0CBC VA: 0x20A0CBC
	private uint GetIchisMultiExchangeType() { }

	// RVA: 0x20A0018 Offset: 0x20A0018 VA: 0x20A0018
	private string ResolveCurrencySprite(uint chestIdForLookup) { }

	// RVA: 0x20A0F00 Offset: 0x20A0F00 VA: 0x20A0F00 Slot: 62
	protected override bool CheckPurchaseCurrencyEnough(uint chestID, UIModelGacha.GachaDrawType type, UIGachaBuyBtnController.BuyBtnState buyBtnState) { }

	// RVA: 0x20A1058 Offset: 0x20A1058 VA: 0x20A1058 Slot: 63
	protected override uint GetPurchaseNeedGemsNumber(uint chestID, UIModelGacha.GachaDrawType type, UIGachaBuyBtnController.BuyBtnState buyBtnState) { }

	// RVA: 0x20A1308 Offset: 0x20A1308 VA: 0x20A1308 Slot: 61
	protected override bool TryShowGuestFreeDrawBind(UIModelGacha.GachaDrawType type) { }

	// RVA: 0x20A1484 Offset: 0x20A1484 VA: 0x20A1484 Slot: 86
	public override void PurchaseSingle(uint chestID, UIModelGacha.GachaDrawType type, bool isRepurchase = false) { }

	// RVA: 0x20A19FC Offset: 0x20A19FC VA: 0x20A19FC Slot: 87
	public override void PurchaseMulti(uint chestID, UIModelGacha.GachaDrawType type, bool isRepurchase = false) { }

	// RVA: 0x20A1244 Offset: 0x20A1244 VA: 0x20A1244
	private ELottery.ExchangeItemGroupType ExchangeGroupFor(UIGachaBuyBtnController.BuyBtnState state, uint chestID, UIModelGacha.GachaDrawType drawType) { }

	// RVA: 0x20A16EC Offset: 0x20A16EC VA: 0x20A16EC
	private bool ShouldShowConfirmWnd(UIGachaBuyBtnController.BuyBtnState state) { }

	// RVA: 0x20A1788 Offset: 0x20A1788 VA: 0x20A1788
	private void ShowIchisConfirmWnd(uint chestId, uint chestSubId, UIModelGacha.GachaDrawType type, UIGachaBuyBtnController.BuyBtnState state, bool isRepurchase) { }

	// RVA: 0x20A1C64 Offset: 0x20A1C64 VA: 0x20A1C64
	public void .ctor() { }

	// RVA: 0x20A1CF0 Offset: 0x20A1CF0 VA: 0x20A1CF0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20A1CF8 Offset: 0x20A1CF8 VA: 0x20A1CF8
	public UIGachaBuyBtnController.BuyBtnState <>iFixBaseProxy_CalOneBuyBtnState(uint P0) { }

	// RVA: 0x20A1D00 Offset: 0x20A1D00 VA: 0x20A1D00
	public UIGachaBuyBtnController.BuyBtnState <>iFixBaseProxy_CalTenBuyBtnState(uint P0) { }

	// RVA: 0x20A1D08 Offset: 0x20A1D08 VA: 0x20A1D08
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x20A1D10 Offset: 0x20A1D10 VA: 0x20A1D10
	public void <>iFixBaseProxy_OnRefreshBuyBtn() { }

	// RVA: 0x20A1D18 Offset: 0x20A1D18 VA: 0x20A1D18
	public bool <>iFixBaseProxy_get_UseSharedPopMenu() { }

	// RVA: 0x20A1D20 Offset: 0x20A1D20 VA: 0x20A1D20
	public void <>iFixBaseProxy_OnPopMenuBtnClick() { }

	// RVA: 0x20A1D28 Offset: 0x20A1D28 VA: 0x20A1D28
	public void <>iFixBaseProxy_ShowDiscountPurchaseUI(GachaDesc P0, UIModelGacha.GachaDrawType P1) { }

	// RVA: 0x20A1D30 Offset: 0x20A1D30 VA: 0x20A1D30
	public void <>iFixBaseProxy_ShowNormalMixedUI(GachaDesc P0) { }

	// RVA: 0x20A1D38 Offset: 0x20A1D38 VA: 0x20A1D38
	public void <>iFixBaseProxy_ShowDiscountMixedUI(GachaDesc P0) { }

	// RVA: 0x20A1D40 Offset: 0x20A1D40 VA: 0x20A1D40
	public uint <>iFixBaseProxy_GetGemPrice(UIModelGacha.GachaDrawType P0) { }

	// RVA: 0x20A1D48 Offset: 0x20A1D48 VA: 0x20A1D48
	public uint <>iFixBaseProxy_GetNormalMixedGemPrice() { }

	// RVA: 0x20A1D50 Offset: 0x20A1D50 VA: 0x20A1D50
	public uint <>iFixBaseProxy_GetDiscountMixedGemPrice() { }

	// RVA: 0x20A1D58 Offset: 0x20A1D58 VA: 0x20A1D58
	public bool <>iFixBaseProxy_CheckPurchaseCurrencyEnough(uint P0, UIModelGacha.GachaDrawType P1, UIGachaBuyBtnController.BuyBtnState P2) { }

	// RVA: 0x20A1D60 Offset: 0x20A1D60 VA: 0x20A1D60
	public uint <>iFixBaseProxy_GetPurchaseNeedGemsNumber(uint P0, UIModelGacha.GachaDrawType P1, UIGachaBuyBtnController.BuyBtnState P2) { }

	// RVA: 0x20A1D68 Offset: 0x20A1D68 VA: 0x20A1D68
	public bool <>iFixBaseProxy_TryShowGuestFreeDrawBind(UIModelGacha.GachaDrawType P0) { }

	// RVA: 0x20A1D70 Offset: 0x20A1D70 VA: 0x20A1D70
	public void <>iFixBaseProxy_PurchaseSingle(uint P0, UIModelGacha.GachaDrawType P1, bool P2) { }

	// RVA: 0x20A1D78 Offset: 0x20A1D78 VA: 0x20A1D78
	public void <>iFixBaseProxy_PurchaseMulti(uint P0, UIModelGacha.GachaDrawType P1, bool P2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17098
{

	// Fields
	public static readonly UIGachaIchisBuyBtnController.<>c <>9; // 0x0
	public static Comparison<KeyValuePair<int, uint>> <>9__24_0; // 0x8

	// Methods

	// RVA: 0x20A1D80 Offset: 0x20A1D80 VA: 0x20A1D80
	private static void .cctor() { }

	// RVA: 0x20A1DE4 Offset: 0x20A1DE4 VA: 0x20A1DE4
	public void .ctor() { }

	// RVA: 0x20A1DEC Offset: 0x20A1DEC VA: 0x20A1DEC
	internal int <BuildPopItems>b__24_0(KeyValuePair<int, uint> a, KeyValuePair<int, uint> b) { }
}
