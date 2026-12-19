// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSceneEditAirDropItemController : UIBaseController // TypeDefIndex: 21971
{

	// Fields
	private UIHudSceneEditAirDropItemView m_View; // 0xB0
	private UIHudSceneEditAirDropItemController.EShopItemOp m_Op; // 0xB8
	private int m_BindItemID; // 0xBC
	private int m_MapIndex; // 0xC0
	private int m_BindItemNum; // 0xC4
	private UIHudSceneEditAirDropItemController.EShopItemOp m_SelectedOp; // 0xC8
	private int m_SelectedItemID; // 0xCC
	private int m_SelectedMapIdx; // 0xD0

	// Methods

	// RVA: 0x38A47BC Offset: 0x38A47BC VA: 0x38A47BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x38A4868 Offset: 0x38A4868 VA: 0x38A4868 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38A4B68 Offset: 0x38A4B68 VA: 0x38A4B68
	public void SetItemData(int itemID, int num, int index, UIHudSceneEditAirDropItemController.EShopItemOp op) { }

	[IDTag(1)]
	// RVA: 0x38A4FF8 Offset: 0x38A4FF8 VA: 0x38A4FF8
	private void OnItemSelected(UiSceneeditAirdropItemSelectContext ctx) { }

	[IDTag(0)]
	// RVA: 0x38A4F6C Offset: 0x38A4F6C VA: 0x38A4F6C
	private void OnItemSelected(UIHudSceneEditAirDropItemController.EShopItemOp op, int itemId, int mapIdx) { }

	// RVA: 0x38A4E3C Offset: 0x38A4E3C VA: 0x38A4E3C
	private void RefreshState() { }

	// RVA: 0x38A50CC Offset: 0x38A50CC VA: 0x38A50CC
	private void OnItemClick() { }

	// RVA: 0x38A5220 Offset: 0x38A5220 VA: 0x38A5220
	private void OnDelBtnClick() { }

	// RVA: 0x38A533C Offset: 0x38A533C VA: 0x38A533C
	private void OnTSFinishedCallBack() { }

	// RVA: 0x38A5414 Offset: 0x38A5414 VA: 0x38A5414
	public void .ctor() { }

	// RVA: 0x38A54AC Offset: 0x38A54AC VA: 0x38A54AC
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EShopItemOp // TypeDefIndex: 21970
{

	// Fields
	public int value__; // 0x0
	public const UIHudSceneEditAirDropItemController.EShopItemOp EOpItemAdd = 0;
	public const UIHudSceneEditAirDropItemController.EShopItemOp EOpItemExisted = 1;
}
