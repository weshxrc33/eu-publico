// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMVPInfoBoardShowController : UIBaseController, IEasyList // TypeDefIndex: 22777
{

	// Fields
	private UIMVPInfoBoardShowView m_View; // 0xB0
	private readonly List<BaseItemInfo> m_ItemList; // 0xB8
	private BaseItemInfo m_SelectedItem; // 0xC0
	private BaseItemInfo m_DefaultInfoBoardItem; // 0xC8

	// Methods

	// RVA: 0x3C53D40 Offset: 0x3C53D40 VA: 0x3C53D40
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C53DF4 Offset: 0x3C53DF4 VA: 0x3C53DF4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C545BC Offset: 0x3C545BC VA: 0x3C545BC
	private void OnCollectionUpdate() { }

	// RVA: 0x3C54114 Offset: 0x3C54114 VA: 0x3C54114
	public void RefreshList() { }

	// RVA: 0x3C54AB4 Offset: 0x3C54AB4 VA: 0x3C54AB4
	private BaseItemInfo FindItemToSelect(uint previousSelectedId) { }

	// RVA: 0x3C54C2C Offset: 0x3C54C2C VA: 0x3C54C2C
	private BaseItemInfo FindItemById(uint itemId) { }

	// RVA: 0x3C547EC Offset: 0x3C547EC VA: 0x3C547EC
	private void WireItemButtons() { }

	// RVA: 0x3C54BB0 Offset: 0x3C54BB0 VA: 0x3C54BB0
	private void SelectItem(BaseItemInfo item) { }

	// RVA: 0x3C54E88 Offset: 0x3C54E88 VA: 0x3C54E88
	private void RefreshItemStates() { }

	// RVA: 0x3C553DC Offset: 0x3C553DC VA: 0x3C553DC
	private uint GetEquippedItemId() { }

	// RVA: 0x3C55064 Offset: 0x3C55064 VA: 0x3C55064
	private void RefreshInfoPanel(BaseItemInfo item) { }

	// RVA: 0x3C54D38 Offset: 0x3C54D38 VA: 0x3C54D38
	private uint GetLeftExpireTime(BaseItemInfo item) { }

	// RVA: 0x3C54728 Offset: 0x3C54728 VA: 0x3C54728
	private bool IsDefaultInfoBoard(uint itemId) { }

	// RVA: 0x3C54644 Offset: 0x3C54644 VA: 0x3C54644
	private BaseItemInfo CreateDefaultInfoBoardItem(UIModelCollection collectionModel) { }

	// RVA: 0x3C554D4 Offset: 0x3C554D4 VA: 0x3C554D4
	private void RefreshButtonStates(BaseItemInfo item) { }

	// RVA: 0x3C55654 Offset: 0x3C55654 VA: 0x3C55654
	private void OnDisplayBtnClick() { }

	// RVA: 0x3C55788 Offset: 0x3C55788 VA: 0x3C55788
	private void OnPreviewBtnClick() { }

	// RVA: 0x3C558D8 Offset: 0x3C558D8 VA: 0x3C558D8 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3C559B8 Offset: 0x3C559B8 VA: 0x3C559B8 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3C55A28 Offset: 0x3C55A28 VA: 0x3C55A28
	public void .ctor() { }

	// RVA: 0x3C55AE0 Offset: 0x3C55AE0 VA: 0x3C55AE0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass10_0 // TypeDefIndex: 22776
{

	// Fields
	public BaseItemInfo item; // 0x10
	public UIMVPInfoBoardShowController <>4__this; // 0x18

	// Methods

	// RVA: 0x3C54D30 Offset: 0x3C54D30 VA: 0x3C54D30
	public void .ctor() { }

	// RVA: 0x3C55AE8 Offset: 0x3C55AE8 VA: 0x3C55AE8
	internal void <WireItemButtons>b__0() { }
}
