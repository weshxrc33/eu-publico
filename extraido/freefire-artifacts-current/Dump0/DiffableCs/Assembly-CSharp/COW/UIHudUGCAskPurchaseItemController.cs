// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudUGCAskPurchaseItemController : UIEasyListItemController // TypeDefIndex: 22191
{

	// Fields
	private UIHudAskPurchaseItemView m_View; // 0xC8
	private UGCAskPurchaseInfo m_Info; // 0xD0
	private UGCShopItemRepItem m_BindShopItemRepItem; // 0xD8
	private UGCWalletRepItem m_BindWalletRepItem; // 0xE0
	private static Color ENABLE_COLOR; // 0x0
	private static Color DISABLE_COLOR; // 0x10

	// Methods

	// RVA: 0x39A3048 Offset: 0x39A3048 VA: 0x39A3048
	public static ResourceID GetResourceID() { }

	// RVA: 0x39A30F4 Offset: 0x39A30F4 VA: 0x39A30F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39A3328 Offset: 0x39A3328 VA: 0x39A3328 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x39A33DC Offset: 0x39A33DC VA: 0x39A33DC Slot: 56
	public override void SetViewData(object data, int index) { }

	// RVA: 0x39A39B8 Offset: 0x39A39B8 VA: 0x39A39B8
	private void RefreshUI() { }

	// RVA: 0x39A4100 Offset: 0x39A4100 VA: 0x39A4100
	private void RefreshPayBtnStatus() { }

	// RVA: 0x39A4394 Offset: 0x39A4394 VA: 0x39A4394
	private ExactNumber GetBalanceOfCoinType(int coinType) { }

	// RVA: 0x39A46F4 Offset: 0x39A46F4 VA: 0x39A46F4
	private void OnClickPurchaseBtn() { }

	// RVA: 0x39A49C8 Offset: 0x39A49C8 VA: 0x39A49C8
	private void OnWalletContentChang(List<object> walletContent) { }

	// RVA: 0x39A4A30 Offset: 0x39A4A30 VA: 0x39A4A30
	private void OnCanPurchaseChange(bool canBuys) { }

	// RVA: 0x39A4A98 Offset: 0x39A4A98 VA: 0x39A4A98
	private void OnCurTotalPurchaseLimitChange(int limit) { }

	// RVA: 0x39A4B00 Offset: 0x39A4B00 VA: 0x39A4B00
	private void OnIconTypeChange(string icon) { }

	// RVA: 0x39A4B68 Offset: 0x39A4B68 VA: 0x39A4B68
	private void OnMoneyTypeChange(int type) { }

	// RVA: 0x39A4BD0 Offset: 0x39A4BD0 VA: 0x39A4BD0
	private void OnPriceChange(int price) { }

	// RVA: 0x39A4C38 Offset: 0x39A4C38 VA: 0x39A4C38
	public void .ctor() { }

	// RVA: 0x39A4C40 Offset: 0x39A4C40 VA: 0x39A4C40
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x39A4CC0 Offset: 0x39A4CC0 VA: 0x39A4CC0
	private void <RefreshUI>b__10_0(UIAtlas atlas, string spriteName) { }

	[CompilerGenerated]
	// RVA: 0x39A4E34 Offset: 0x39A4E34 VA: 0x39A4E34
	private void <RefreshUI>b__10_1(UIAtlas atlasData, string spriteData) { }

	// RVA: 0x39A4E88 Offset: 0x39A4E88 VA: 0x39A4E88
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39A4E90 Offset: 0x39A4E90 VA: 0x39A4E90
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
