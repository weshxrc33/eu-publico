// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILootBoxCustomItemController : UIEasyListItemController, UITable2.IUITable2Item // TypeDefIndex: 17611
{

	// Fields
	public UILootBoxCustomItemView m_View; // 0xC8
	private static readonly Color SelectedItemColor; // 0x0
	private UILootBoxCustomItemData m_ItemData; // 0xD0
	private string m_ItemText; // 0xD8
	private readonly List<GameObject> m_IndexNumNodes; // 0xE0

	// Methods

	// RVA: 0x2384ABC Offset: 0x2384ABC VA: 0x2384ABC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2384B70 Offset: 0x2384B70 VA: 0x2384B70 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2384E38 Offset: 0x2384E38 VA: 0x2384E38
	public void BindDragScrollView(UIScrollView scrollView) { }

	// RVA: 0x2384F64 Offset: 0x2384F64 VA: 0x2384F64 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2385074 Offset: 0x2385074 VA: 0x2385074
	private void OnItemButtonClick() { }

	// RVA: 0x2385104 Offset: 0x2385104 VA: 0x2385104 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x238538C Offset: 0x238538C VA: 0x238538C
	public void RefreshDisplay(UILootBoxCustomItemData itemData) { }

	// RVA: 0x238554C Offset: 0x238554C VA: 0x238554C
	private void RefreshIndexNumNodes(List<int> indexes) { }

	// RVA: 0x2385BEC Offset: 0x2385BEC VA: 0x2385BEC
	private void RefreshItemState() { }

	// RVA: 0x2384DB0 Offset: 0x2384DB0 VA: 0x2384DB0
	private void SetSelectedBackgroundVisible(bool visible) { }

	// RVA: 0x2385E28 Offset: 0x2385E28 VA: 0x2385E28 Slot: 58
	public override void OnItemBtnClick2() { }

	// RVA: 0x2385FDC Offset: 0x2385FDC VA: 0x2385FDC Slot: 64
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x2386084 Offset: 0x2386084 VA: 0x2386084 Slot: 65
	public void SetPosition(Vector2 position) { }

	// RVA: 0x2386138 Offset: 0x2386138 VA: 0x2386138 Slot: 66
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x23861B4 Offset: 0x23861B4 VA: 0x23861B4
	public void .ctor() { }

	// RVA: 0x2386240 Offset: 0x2386240 VA: 0x2386240
	private static void .cctor() { }

	// RVA: 0x2386294 Offset: 0x2386294 VA: 0x2386294
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x238629C Offset: 0x238629C VA: 0x238629C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x23862A4 Offset: 0x23862A4 VA: 0x23862A4
	public void <>iFixBaseProxy_OnItemBtnClick2() { }
}
