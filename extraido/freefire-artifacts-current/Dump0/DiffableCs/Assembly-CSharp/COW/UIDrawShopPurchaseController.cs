// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopPurchaseController : UIMallPurchaseBaseController // TypeDefIndex: 16542
{

	// Fields
	private DrawShopWheelExchangeDesc m_ExchangeDesc; // 0x150
	private UIModelDrawShop m_ModelDrawShop; // 0x158
	private UIModelInventory m_ModelInventory; // 0x160
	private UIModelPrime m_ModelPrime; // 0x168
	private UIPrimePiggyBankNoticeController m_PiggyBankNotice; // 0x170
	private uint m_DrawShopId; // 0x178
	private uint m_PurchaseTimes; // 0x17C
	private bool m_HaveEnoughMaterial; // 0x180
	private bool m_CanExchangeByDiamond; // 0x181

	// Properties
	protected override int ItemCount { get; set; }

	// Methods

	// RVA: 0x1E1275C Offset: 0x1E1275C VA: 0x1E1275C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E12800 Offset: 0x1E12800 VA: 0x1E12800 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E12A50 Offset: 0x1E12A50 VA: 0x1E12A50 Slot: 81
	protected override int get_ItemCount() { }

	// RVA: 0x1E12AA8 Offset: 0x1E12AA8 VA: 0x1E12AA8 Slot: 82
	protected override void set_ItemCount(int value) { }

	// RVA: 0x1E12E70 Offset: 0x1E12E70 VA: 0x1E12E70
	public void RefreshData(DrawShopWheelExchangeDesc desc, uint purchaseTimes, bool haveEnoughMaterial, bool canExchangeByDiamond, bool showModifyCountContainer = false) { }

	// RVA: 0x1E1330C Offset: 0x1E1330C VA: 0x1E1330C
	private void RefreshPiggyBankNotice(bool paysWithGems) { }

	// RVA: 0x1E13270 Offset: 0x1E13270 VA: 0x1E13270
	private void UpdateExchangeButtonState() { }

	// RVA: 0x1E134E4 Offset: 0x1E134E4 VA: 0x1E134E4
	private void HideGemsPayingButtons() { }

	// RVA: 0x1E135AC Offset: 0x1E135AC VA: 0x1E135AC
	private uint GetPrimeGemsForCost(uint cost) { }

	// RVA: 0x1E12B38 Offset: 0x1E12B38 VA: 0x1E12B38
	private void SetExchangePrice() { }

	// RVA: 0x1E13648 Offset: 0x1E13648 VA: 0x1E13648
	protected void SetExchangeIcon(UISprite sprite, uint itemID) { }

	// RVA: 0x1E138D4 Offset: 0x1E138D4 VA: 0x1E138D4
	private void OnExchangeBtnClick() { }

	// RVA: 0x1E1377C Offset: 0x1E1377C VA: 0x1E1377C
	private void SetMainCurrencyIcon(UISprite sprite) { }

	// RVA: 0x1E13C74 Offset: 0x1E13C74 VA: 0x1E13C74
	public void .ctor() { }

	// RVA: 0x1E13C7C Offset: 0x1E13C7C VA: 0x1E13C7C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E13C84 Offset: 0x1E13C84 VA: 0x1E13C84
	public int <>iFixBaseProxy_get_ItemCount() { }

	// RVA: 0x1E13C8C Offset: 0x1E13C8C VA: 0x1E13C8C
	public void <>iFixBaseProxy_set_ItemCount(int P0) { }
}
