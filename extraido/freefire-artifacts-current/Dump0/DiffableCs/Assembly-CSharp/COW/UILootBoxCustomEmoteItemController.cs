// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILootBoxCustomEmoteItemController : UIEasyListItemController, UITable2.IUITable2Item // TypeDefIndex: 17609
{

	// Fields
	public UILootBoxCustomEmoteItemView m_View; // 0xC8
	private static readonly Color SelectedItemColor; // 0x0
	private UILootBoxCustomItemData m_ItemData; // 0xD0
	private string m_ItemText; // 0xD8
	private readonly List<GameObject> m_IndexNumNodes; // 0xE0

	// Methods

	// RVA: 0x2382F68 Offset: 0x2382F68 VA: 0x2382F68
	public static ResourceID GetResourceID() { }

	// RVA: 0x238301C Offset: 0x238301C VA: 0x238301C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23832E4 Offset: 0x23832E4 VA: 0x23832E4
	public void BindDragScrollView(UIScrollView scrollView) { }

	// RVA: 0x2383410 Offset: 0x2383410 VA: 0x2383410 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2383520 Offset: 0x2383520 VA: 0x2383520
	private void OnItemButtonClick() { }

	// RVA: 0x23835B0 Offset: 0x23835B0 VA: 0x23835B0 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2383838 Offset: 0x2383838 VA: 0x2383838
	public void RefreshDisplay(UILootBoxCustomItemData itemData) { }

	// RVA: 0x2383BA8 Offset: 0x2383BA8 VA: 0x2383BA8
	private void RefreshIndexNumNodes(List<int> indexes) { }

	// RVA: 0x2384248 Offset: 0x2384248 VA: 0x2384248
	private void RefreshItemState() { }

	// RVA: 0x238325C Offset: 0x238325C VA: 0x238325C
	private void SetSelectedBackgroundVisible(bool visible) { }

	// RVA: 0x2384554 Offset: 0x2384554 VA: 0x2384554 Slot: 58
	public override void OnItemBtnClick2() { }

	// RVA: 0x23847EC Offset: 0x23847EC VA: 0x23847EC Slot: 64
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x2384894 Offset: 0x2384894 VA: 0x2384894 Slot: 65
	public void SetPosition(Vector2 position) { }

	// RVA: 0x2384948 Offset: 0x2384948 VA: 0x2384948 Slot: 66
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x23849C4 Offset: 0x23849C4 VA: 0x23849C4
	public void .ctor() { }

	// RVA: 0x2384A50 Offset: 0x2384A50 VA: 0x2384A50
	private static void .cctor() { }

	// RVA: 0x2384AA4 Offset: 0x2384AA4 VA: 0x2384AA4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2384AAC Offset: 0x2384AAC VA: 0x2384AAC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2384AB4 Offset: 0x2384AB4 VA: 0x2384AB4
	public void <>iFixBaseProxy_OnItemBtnClick2() { }
}
