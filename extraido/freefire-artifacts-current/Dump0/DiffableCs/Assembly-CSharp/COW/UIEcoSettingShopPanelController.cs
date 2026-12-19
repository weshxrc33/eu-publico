// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIEcoSettingShopPanelController : UIBaseController // TypeDefIndex: 20410
{

	// Fields
	private UIEcoSettingShopPanelView m_View; // 0xB0
	private List<UIEcoSettingShopItemController> m_CachedShopItemCtrls; // 0xB8
	private Action m_RefreshCB; // 0xC0
	private int m_OriHeight; // 0xC8
	private int m_CellWidth; // 0xCC
	private BGNDAHADKLB m_ShopEditor; // 0xD0

	// Methods

	// RVA: 0x30794D0 Offset: 0x30794D0 VA: 0x30794D0
	public static ResourceID GetResourceID() { }

	// RVA: 0x307957C Offset: 0x307957C VA: 0x307957C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x307984C Offset: 0x307984C VA: 0x307984C
	public void SetViewData(CShopData data, Action refreshCB, float width) { }

	// RVA: 0x30799D8 Offset: 0x30799D8 VA: 0x30799D8
	private void RefreshShop() { }

	// RVA: 0x3079DD8 Offset: 0x3079DD8 VA: 0x3079DD8
	public UIEcoSettingShopItemController GetShopItemByID(string shopID) { }

	// RVA: 0x3079FD8 Offset: 0x3079FD8 VA: 0x3079FD8
	public void .ctor() { }

	// RVA: 0x307A090 Offset: 0x307A090 VA: 0x307A090
	public void <>iFixBaseProxy_OnUIInit() { }
}
