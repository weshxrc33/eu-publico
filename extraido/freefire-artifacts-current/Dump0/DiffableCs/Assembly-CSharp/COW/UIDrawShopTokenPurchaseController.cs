// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopTokenPurchaseController : UIMallPurchaseBaseController // TypeDefIndex: 16551
{

	// Fields
	private UIModelDrawShop m_ModelDrawShop; // 0x150
	private UIModelInventory m_ModelInventory; // 0x158
	private UIModelPrime m_ModelPrime; // 0x160
	private UIPrimePiggyBankNoticeController m_PiggyBankNotice; // 0x168
	private uint m_DrawShopId; // 0x170
	private uint m_CurrentTokenCnt; // 0x174
	private uint m_TokenInCardPool; // 0x178
	private uint[] m_TokenDiamonds; // 0x180
	private uint m_TokenItemId; // 0x188
	private UIModelDrawShop.EDrawShopCoinType m_CoinType; // 0x18C

	// Properties
	protected override int ItemCount { get; set; }

	// Methods

	// RVA: 0x1E1C7B0 Offset: 0x1E1C7B0 VA: 0x1E1C7B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E1C854 Offset: 0x1E1C854 VA: 0x1E1C854 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E1CAA4 Offset: 0x1E1CAA4 VA: 0x1E1CAA4 Slot: 81
	protected override int get_ItemCount() { }

	// RVA: 0x1E1CAFC Offset: 0x1E1CAFC VA: 0x1E1CAFC Slot: 82
	protected override void set_ItemCount(int value) { }

	// RVA: 0x1E1CE10 Offset: 0x1E1CE10 VA: 0x1E1CE10
	public void RefreshData(uint shopId, uint currentTokenCnt, uint tokenInCardPool, uint[] tokenDiamonds, uint tokenItemId) { }

	// RVA: 0x1E1D218 Offset: 0x1E1D218 VA: 0x1E1D218
	private void RefreshPiggyBankNotice(bool paysWithGems) { }

	// RVA: 0x1E1D3F0 Offset: 0x1E1D3F0 VA: 0x1E1D3F0
	private uint CalculateTotalCost(int count) { }

	// RVA: 0x1E1CB8C Offset: 0x1E1CB8C VA: 0x1E1CB8C
	private void RefreshTotalPrice() { }

	// RVA: 0x1E1D4A0 Offset: 0x1E1D4A0 VA: 0x1E1D4A0
	private void OnConfirmPurchase() { }

	// RVA: 0x1E1D628 Offset: 0x1E1D628 VA: 0x1E1D628
	public void .ctor() { }

	// RVA: 0x1E1D638 Offset: 0x1E1D638 VA: 0x1E1D638
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E1D640 Offset: 0x1E1D640 VA: 0x1E1D640
	public int <>iFixBaseProxy_get_ItemCount() { }

	// RVA: 0x1E1D648 Offset: 0x1E1D648 VA: 0x1E1D648
	public void <>iFixBaseProxy_set_ItemCount(int P0) { }
}
