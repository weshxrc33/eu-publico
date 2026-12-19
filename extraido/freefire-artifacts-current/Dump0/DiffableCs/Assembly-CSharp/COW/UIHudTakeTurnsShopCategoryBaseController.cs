// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTakeTurnsShopCategoryBaseController : UIBaseController // TypeDefIndex: 16682
{

	// Fields
	private UIHudTakeTurnsShopCategoryBaseView m_View; // 0xB0
	private UIHudTakeTurnsShopItemBaseController m_FirstItem; // 0xB8
	private uint m_Filter; // 0xC0
	private List<CSShopItemData> m_MysteryBoxItemDataList; // 0xC8
	private List<UIHudTakeTurnsShopItemBaseController> m_ChildMysteryBoxController; // 0xD0
	private List<UIToggleButton> m_ToggleList; // 0xD8
	private bool m_UIDirty; // 0xE0
	private uint m_TopQuality; // 0xE4
	private Dictionary<uint, UIHudTakeTurnsShopItemBaseController> m_itemMap; // 0xE8
	private Color m_CategoryIconColorDefault; // 0xF0
	private int m_CategoryIconWidthDefault; // 0x100
	private string m_CategoryIconDefault; // 0x108

	// Properties
	public UIHudTakeTurnsShopItemBaseController FirstItem { get; }

	// Methods

	// RVA: 0x1EDEEF4 Offset: 0x1EDEEF4 VA: 0x1EDEEF4
	public uint Filter() { }

	// RVA: 0x1EDEF54 Offset: 0x1EDEF54 VA: 0x1EDEF54
	public UIHudTakeTurnsShopItemBaseController get_FirstItem() { }

	// RVA: 0x1EDEFB4 Offset: 0x1EDEFB4 VA: 0x1EDEFB4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1EDF060 Offset: 0x1EDF060 VA: 0x1EDF060 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1EDF28C Offset: 0x1EDF28C VA: 0x1EDF28C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1EDF1F0 Offset: 0x1EDF1F0 VA: 0x1EDF1F0
	private void RecordDefaultSkin() { }

	// RVA: 0x1EDF60C Offset: 0x1EDF60C VA: 0x1EDF60C
	public bool IsQuickBuyItem(CSShopItemData item) { }

	// RVA: 0x1EDF724 Offset: 0x1EDF724 VA: 0x1EDF724
	public void SetUIData(uint filter, List<CSShopItemData> itemList) { }

	// RVA: 0x1EE0DC8 Offset: 0x1EE0DC8 VA: 0x1EE0DC8
	public void RefreshUIData(uint filter, List<CSShopItemData> itemList, bool isPurchaseRefresh = false) { }

	// RVA: 0x1EE1138 Offset: 0x1EE1138 VA: 0x1EE1138 Slot: 56
	protected virtual UIHudTakeTurnsShopItemBaseController CreateItem(Transform container) { }

	// RVA: 0x1EDFC3C Offset: 0x1EDFC3C VA: 0x1EDFC3C
	private void SetFilterLabel(uint filter) { }

	// RVA: 0x1EDF2FC Offset: 0x1EDF2FC VA: 0x1EDF2FC
	private void SetSkin(bool resetToDefault = false) { }

	// RVA: 0x1EE1218 Offset: 0x1EE1218 VA: 0x1EE1218
	public void SetBombUIData(uint filter, List<TDMLikeShopConfigData> dataList) { }

	// RVA: 0x1EE064C Offset: 0x1EE064C VA: 0x1EE064C
	private bool SetMysteryBoxUI() { }

	// RVA: 0x1EE166C Offset: 0x1EE166C VA: 0x1EE166C
	public bool UpdateMysteryBoxUI() { }

	// RVA: 0x1EE18C4 Offset: 0x1EE18C4 VA: 0x1EE18C4
	public Dictionary<uint, UIHudTakeTurnsShopItemBaseController> GetItemCtrlMap() { }

	// RVA: 0x1EE1924 Offset: 0x1EE1924 VA: 0x1EE1924
	public void .ctor() { }

	// RVA: 0x1EE1AD0 Offset: 0x1EE1AD0 VA: 0x1EE1AD0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1EE1AD8 Offset: 0x1EE1AD8 VA: 0x1EE1AD8
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16680
{

	// Fields
	public static readonly UIHudTakeTurnsShopCategoryBaseController.<>c <>9; // 0x0
	public static Comparison<uint> <>9__26_0; // 0x8

	// Methods

	// RVA: 0x1EE1AE0 Offset: 0x1EE1AE0 VA: 0x1EE1AE0
	private static void .cctor() { }

	// RVA: 0x1EE1B44 Offset: 0x1EE1B44 VA: 0x1EE1B44
	public void .ctor() { }

	// RVA: 0x1EE1B4C Offset: 0x1EE1B4C VA: 0x1EE1B4C
	internal int <SetMysteryBoxUI>b__26_0(uint a, uint b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 16681
{

	// Fields
	public List<uint> qualityList; // 0x10
	public int i; // 0x18
	public Predicate<CSShopItemData> <>9__1; // 0x20

	// Methods

	// RVA: 0x1EE15FC Offset: 0x1EE15FC VA: 0x1EE15FC
	public void .ctor() { }

	// RVA: 0x1EE1B7C Offset: 0x1EE1B7C VA: 0x1EE1B7C
	internal bool <SetMysteryBoxUI>b__1(CSShopItemData item) { }
}
