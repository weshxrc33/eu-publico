// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSceneEditShopItemController : UIBaseController // TypeDefIndex: 18815
{

	// Fields
	private UIHudSceneEditShopItemView m_View; // 0xB0
	private UIHudSceneEditShopItemController.EShopItemOp m_Op; // 0xB8
	private BGNDAHADKLB m_ShopEditor; // 0xC0
	private string m_BindShelfID; // 0xC8
	private string m_BindItemID; // 0xD0
	private string m_HasItemSelected; // 0xD8

	// Methods

	// RVA: 0x28FD420 Offset: 0x28FD420 VA: 0x28FD420
	public static ResourceID GetResourceID() { }

	// RVA: 0x28FD4CC Offset: 0x28FD4CC VA: 0x28FD4CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28FD80C Offset: 0x28FD80C VA: 0x28FD80C
	public void SetItemData(BGNDAHADKLB editor, string itemID, string shelfID, UIHudSceneEditShopItemController.EShopItemOp op) { }

	// RVA: 0x28FDC90 Offset: 0x28FDC90 VA: 0x28FDC90
	private void OnItemSelected(int op) { }

	// RVA: 0x28FDE40 Offset: 0x28FDE40 VA: 0x28FDE40
	private void OnItemClick() { }

	// RVA: 0x28FDF84 Offset: 0x28FDF84 VA: 0x28FDF84
	private void OnSwitchBtnClick() { }

	// RVA: 0x28FE0BC Offset: 0x28FE0BC VA: 0x28FE0BC
	private void OnDelBtnClick() { }

	// RVA: 0x28FE1F0 Offset: 0x28FE1F0 VA: 0x28FE1F0
	private void OnTSFinishedCallBack() { }

	// RVA: 0x28FE270 Offset: 0x28FE270 VA: 0x28FE270
	public void .ctor() { }

	// RVA: 0x28FE2F8 Offset: 0x28FE2F8 VA: 0x28FE2F8
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EShopItemOp // TypeDefIndex: 18814
{

	// Fields
	public int value__; // 0x0
	public const UIHudSceneEditShopItemController.EShopItemOp EOpItemAdd = 0;
	public const UIHudSceneEditShopItemController.EShopItemOp EOpItemExisted = 1;
}
