// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDUGC_ShopShelfController : UIBaseController // TypeDefIndex: 22221
{

	// Fields
	private UIHUDUGC_ShopShelfView m_View; // 0xB0
	private UGCShopShelfRepItem m_BindShopShelfComponent; // 0xB8
	private UGCEntityRepItem m_BindShopItemComponent; // 0xC0
	private List<UIHUDUGC_ShopItemController> m_CachedShopItemCtrls; // 0xC8
	private Dictionary<int, string> m_Wallet; // 0xD0

	// Methods

	// RVA: 0x39C2914 Offset: 0x39C2914 VA: 0x39C2914
	public static ResourceID GetResourceID() { }

	// RVA: 0x39C29C0 Offset: 0x39C29C0 VA: 0x39C29C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39C2B5C Offset: 0x39C2B5C VA: 0x39C2B5C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x39BD8A4 Offset: 0x39BD8A4 VA: 0x39BD8A4
	public void DestroyEntity() { }

	// RVA: 0x39BD838 Offset: 0x39BD838 VA: 0x39BD838
	public void BindShelfEntity(string entityID) { }

	// RVA: 0x39C2BC8 Offset: 0x39C2BC8 VA: 0x39C2BC8
	private void RefreshUI(string entityID) { }

	// RVA: 0x39BD7C8 Offset: 0x39BD7C8 VA: 0x39BD7C8
	public void SetWallet(Dictionary<int, string> wallet) { }

	// RVA: 0x39C355C Offset: 0x39C355C VA: 0x39C355C
	private void RefreshName(string name) { }

	// RVA: 0x39C360C Offset: 0x39C360C VA: 0x39C360C
	private void RefreshEntityName(string name) { }

	// RVA: 0x39C2FA0 Offset: 0x39C2FA0 VA: 0x39C2FA0
	private void RefreshShopItems(List<object> shopItems) { }

	// RVA: 0x39C370C Offset: 0x39C370C VA: 0x39C370C
	public void .ctor() { }

	// RVA: 0x39C37C4 Offset: 0x39C37C4 VA: 0x39C37C4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39C37CC Offset: 0x39C37CC VA: 0x39C37CC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
