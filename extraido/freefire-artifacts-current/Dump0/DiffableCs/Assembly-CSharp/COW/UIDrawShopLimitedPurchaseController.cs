// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopLimitedPurchaseController : UIPopupWindowController // TypeDefIndex: 16532
{

	// Fields
	private UIDrawShopLimitedPurchaseView m_View; // 0xF0
	private UIModelDrawShop m_ModelDrawShop; // 0xF8
	private UIModelUser m_ModelUser; // 0x100
	private UIModelPrime m_ModelPrime; // 0x108
	private UIModelInventory m_ModelInventory; // 0x110
	private UIStandardItemMAXBController m_StandItem; // 0x118
	private UIPrimePiggyBankNoticeController m_PiggyBankNotice; // 0x120
	private Action m_OnConfirmCallback; // 0x128
	private uint m_DrawShopId; // 0x130
	private uint m_CurrencyType; // 0x134
	private uint m_Price; // 0x138
	private uint m_OriginalPrice; // 0x13C
	private bool m_HasDiscount; // 0x140
	private BaseItemInfo m_ItemInfo; // 0x148

	// Methods

	// RVA: 0x1E09FC0 Offset: 0x1E09FC0 VA: 0x1E09FC0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E0A06C Offset: 0x1E0A06C VA: 0x1E0A06C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E0A49C Offset: 0x1E0A49C VA: 0x1E0A49C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1E0A654 Offset: 0x1E0A654 VA: 0x1E0A654 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1E0A6C0 Offset: 0x1E0A6C0 VA: 0x1E0A6C0
	public void ShowPurchaseConfirm(uint drawShopId, uint currencyType, uint price, uint originalPrice, bool hasDiscount, Action onConfirm, BaseItemInfo itemInfo) { }

	// RVA: 0x1E0A7B4 Offset: 0x1E0A7B4 VA: 0x1E0A7B4
	private void RefreshUI() { }

	// RVA: 0x1E0B154 Offset: 0x1E0B154 VA: 0x1E0B154
	private void RefreshPiggyBankNotice(bool paysWithGems) { }

	// RVA: 0x1E0B058 Offset: 0x1E0B058 VA: 0x1E0B058
	private void RefreshDiamondIcon() { }

	// RVA: 0x1E0AEF8 Offset: 0x1E0AEF8 VA: 0x1E0AEF8
	private void RefreshMixedDiamondPrice() { }

	// RVA: 0x1E0B32C Offset: 0x1E0B32C VA: 0x1E0B32C
	private void SplitGemCost(uint gemCost, out int primeUsed, out int diamondUsed) { }

	// RVA: 0x1E0AE8C Offset: 0x1E0AE8C VA: 0x1E0AE8C
	private int GetUsablePrimeGems() { }

	// RVA: 0x1E0B3C4 Offset: 0x1E0B3C4 VA: 0x1E0B3C4
	private void OnNoShowToggleChange() { }

	// RVA: 0x1E0B4D8 Offset: 0x1E0B4D8 VA: 0x1E0B4D8
	private void OnGoldPurchaseBtnClick() { }

	// RVA: 0x1E0B5E0 Offset: 0x1E0B5E0 VA: 0x1E0B5E0
	private void OnGemsPurchaseBtnClick() { }

	// RVA: 0x1E0B674 Offset: 0x1E0B674 VA: 0x1E0B674
	private void OnDiamondMixedBtnClick() { }

	// RVA: 0x1E0B56C Offset: 0x1E0B56C VA: 0x1E0B56C
	private void ExecutePurchase() { }

	// RVA: 0x1E0B708 Offset: 0x1E0B708 VA: 0x1E0B708
	private void OnCloseBtnClick() { }

	// RVA: 0x1E0AC78 Offset: 0x1E0AC78 VA: 0x1E0AC78
	private void InitItemInfo(BaseItemInfo baseItemInfo) { }

	// RVA: 0x1E0B830 Offset: 0x1E0B830 VA: 0x1E0B830
	public void .ctor() { }

	// RVA: 0x1E0B838 Offset: 0x1E0B838 VA: 0x1E0B838
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E0B840 Offset: 0x1E0B840 VA: 0x1E0B840
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1E0B848 Offset: 0x1E0B848 VA: 0x1E0B848
	public void <>iFixBaseProxy_OnUIDestory() { }
}
