// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudBanknoteShopLevelListController : UIBaseController // TypeDefIndex: 21128
{

	// Fields
	private UIHudBanknoteShopLevelListView m_View; // 0xB0
	private UIOneLevelEquipList m_equipView; // 0xB8
	private List<UIHudBanknoteShopItemController> m_ItemList; // 0xC0
	private int m_SelectedIndex; // 0xC8

	// Properties
	public int SelectedIndex { get; }

	// Methods

	// RVA: 0x3401C7C Offset: 0x3401C7C VA: 0x3401C7C
	public int get_SelectedIndex() { }

	// RVA: 0x3401CDC Offset: 0x3401CDC VA: 0x3401CDC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3401ECC Offset: 0x3401ECC VA: 0x3401ECC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3401F78 Offset: 0x3401F78 VA: 0x3401F78
	public void InitItems(List<uint> items, int level, bool isMaxLevel, int OneLevelSetCount) { }

	// RVA: 0x3402330 Offset: 0x3402330 VA: 0x3402330
	public void InitOneItem(int itemid, int index) { }

	// RVA: 0x3402570 Offset: 0x3402570 VA: 0x3402570
	public void OnItemSelected(int selectedIndex) { }

	// RVA: 0x34025DC Offset: 0x34025DC VA: 0x34025DC
	public void RefreshItemsSelectedState() { }

	// RVA: 0x34027A8 Offset: 0x34027A8 VA: 0x34027A8
	public void UpdateUnlockInfo(bool isUnlocked, int unlockItemIndex) { }

	// RVA: 0x34028A8 Offset: 0x34028A8 VA: 0x34028A8
	public void .ctor() { }

	// RVA: 0x3402930 Offset: 0x3402930 VA: 0x3402930
	public void <>iFixBaseProxy_OnUIInit() { }
}
