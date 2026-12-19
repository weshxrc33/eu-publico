// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudMetropolisInGameShopController : UIHudCSShopController // TypeDefIndex: 17958
{

	// Fields
	private bool m_ShopItemInited; // 0x2A8
	private HPNFKCFLLDJ m_ChoosedItemInfo; // 0x2B0
	private int m_CurBagCapacity; // 0x2B8
	private int m_MaxBagCapacity; // 0x2BC
	private GOEAJDOBDBC m_CurrentShopID; // 0x2C0
	private bool m_HasSetUIData; // 0x2C4

	// Methods

	// RVA: 0x2528910 Offset: 0x2528910 VA: 0x2528910
	public static ResourceID GetResourceID() { }

	// RVA: 0x25289BC Offset: 0x25289BC VA: 0x25289BC
	public void ShowByShopID(GOEAJDOBDBC shopID) { }

	// RVA: 0x2528A68 Offset: 0x2528A68 VA: 0x2528A68 Slot: 69
	protected override void SetUIData() { }

	// RVA: 0x25291C4 Offset: 0x25291C4 VA: 0x25291C4 Slot: 70
	protected override void ResetShopItems() { }

	// RVA: 0x252923C Offset: 0x252923C VA: 0x252923C Slot: 71
	protected override void RefreshUIData(bool isPurchaseRefresh = false) { }

	// RVA: 0x25296A4 Offset: 0x25296A4 VA: 0x25296A4 Slot: 73
	protected override bool OnCheckItemCanPurchase(Player player, CSShopItemData item, CHJDJHMPOJG itemData) { }

	// RVA: 0x252976C Offset: 0x252976C VA: 0x252976C Slot: 72
	protected override UIHudCSEquipCategoryController CreateCategory(Transform container) { }

	// RVA: 0x2528C6C Offset: 0x2528C6C VA: 0x2528C6C
	private void RebuildUIElement(Dictionary<uint, List<CSShopItemData>> itemMap) { }

	// RVA: 0x25298CC Offset: 0x25298CC VA: 0x25298CC
	public void .ctor() { }

	// RVA: 0x25298DC Offset: 0x25298DC VA: 0x25298DC
	public void <>iFixBaseProxy_SetUIData() { }

	// RVA: 0x25298E4 Offset: 0x25298E4 VA: 0x25298E4
	public void <>iFixBaseProxy_ResetShopItems() { }

	// RVA: 0x25298EC Offset: 0x25298EC VA: 0x25298EC
	public void <>iFixBaseProxy_RefreshUIData(bool P0) { }

	// RVA: 0x25298F4 Offset: 0x25298F4 VA: 0x25298F4
	public bool <>iFixBaseProxy_OnCheckItemCanPurchase(Player P0, CSShopItemData P1, CHJDJHMPOJG P2) { }

	// RVA: 0x25298FC Offset: 0x25298FC VA: 0x25298FC
	public UIHudCSEquipCategoryController <>iFixBaseProxy_CreateCategory(Transform P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17957
{

	// Fields
	public static readonly UIHudMetropolisInGameShopController.<>c <>9; // 0x0
	public static Comparison<uint> <>9__13_0; // 0x8

	// Methods

	// RVA: 0x2529904 Offset: 0x2529904 VA: 0x2529904
	private static void .cctor() { }

	// RVA: 0x2529968 Offset: 0x2529968 VA: 0x2529968
	public void .ctor() { }

	// RVA: 0x2529970 Offset: 0x2529970 VA: 0x2529970
	internal int <RebuildUIElement>b__13_0(uint x, uint y) { }
}
