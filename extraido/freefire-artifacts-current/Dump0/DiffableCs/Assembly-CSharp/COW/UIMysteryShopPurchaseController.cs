// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMysteryShopPurchaseController : UIMallPurchaseBaseController // TypeDefIndex: 18094
{

	// Fields
	private const string LOC_KEY_LIMITED_PURCHASE = "TXT_OB11_GXQ_MALL_LIMITEDPURCHASE_HINT";
	private const string LOC_KEY_NOT_ENOUGH_GEMS = "BR_SHARED_GACHA_NOT_ENOUGH_MONEY";
	private MysteryPoolStoreItemNew m_StoreItem; // 0x150
	private int m_StoreMaxCount; // 0x158

	// Properties
	protected override int ItemCount { get; set; }

	// Methods

	// RVA: 0x262D1CC Offset: 0x262D1CC VA: 0x262D1CC
	public static ResourceID GetResourceID() { }

	// RVA: 0x262D278 Offset: 0x262D278 VA: 0x262D278 Slot: 81
	protected override int get_ItemCount() { }

	// RVA: 0x262D2D8 Offset: 0x262D2D8 VA: 0x262D2D8 Slot: 82
	protected override void set_ItemCount(int value) { }

	// RVA: 0x262D3CC Offset: 0x262D3CC VA: 0x262D3CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x262D584 Offset: 0x262D584 VA: 0x262D584
	private void OnMysteryShopPlusBtnClick() { }

	// RVA: 0x262D774 Offset: 0x262D774 VA: 0x262D774
	private void PurchaseItem() { }

	// RVA: 0x262AA10 Offset: 0x262AA10 VA: 0x262AA10
	public void RefreshData(MysteryPoolStoreItemNew item) { }

	// RVA: 0x262D870 Offset: 0x262D870 VA: 0x262D870
	private void SetPriceData() { }

	// RVA: 0x262D924 Offset: 0x262D924 VA: 0x262D924
	public void .ctor() { }

	// RVA: 0x262D92C Offset: 0x262D92C VA: 0x262D92C
	public int <>iFixBaseProxy_get_ItemCount() { }

	// RVA: 0x262D934 Offset: 0x262D934 VA: 0x262D934
	public void <>iFixBaseProxy_set_ItemCount(int P0) { }

	// RVA: 0x262D93C Offset: 0x262D93C VA: 0x262D93C
	public void <>iFixBaseProxy_OnUIInit() { }
}
