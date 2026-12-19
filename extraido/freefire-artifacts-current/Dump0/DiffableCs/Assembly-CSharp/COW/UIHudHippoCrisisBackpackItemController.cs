// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudHippoCrisisBackpackItemController : UIHippoCrisisCanDragItem, UITable2.IUITable2Item // TypeDefIndex: 21470
{

	// Fields
	private UIHudHippoCrisisBackpackItemView m_View; // 0x118

	// Methods

	// RVA: 0x35B7A18 Offset: 0x35B7A18 VA: 0x35B7A18
	public static ResourceID GetResourceID() { }

	// RVA: 0x35B7AC4 Offset: 0x35B7AC4 VA: 0x35B7AC4 Slot: 26
	protected override void OnUIInit() { }

	[IDTag(3)]
	// RVA: 0x35B7F7C Offset: 0x35B7F7C VA: 0x35B7F7C
	private void HideSelected() { }

	[IDTag(0)]
	// RVA: 0x35B802C Offset: 0x35B802C VA: 0x35B802C
	private void HideSelected(int slot, bool isEmpty) { }

	[IDTag(1)]
	// RVA: 0x35B80F8 Offset: 0x35B80F8 VA: 0x35B80F8
	private void HideSelected(UiHippoCrisisClickAttachContext ctx) { }

	[IDTag(2)]
	// RVA: 0x35B81BC Offset: 0x35B81BC VA: 0x35B81BC
	private void HideSelected(UiHippoCrisisClickBagsafeitemContext ctx) { }

	// RVA: 0x35B8280 Offset: 0x35B8280 VA: 0x35B8280 Slot: 59
	public override void OnDragDropMove(Vector2 delta) { }

	// RVA: 0x35B6F1C Offset: 0x35B6F1C VA: 0x35B6F1C
	public void InitData(EHippoInventory.EquipType equipType, UIHippoCrisisDragResponseContainer container) { }

	// RVA: 0x35B04C0 Offset: 0x35B04C0 VA: 0x35B04C0
	public UIButton GetClickButton() { }

	// RVA: 0x35B8B48 Offset: 0x35B8B48 VA: 0x35B8B48 Slot: 62
	private void UITable2.IUITable2Item.SetPosition(Vector2 position) { }

	// RVA: 0x35B8BE0 Offset: 0x35B8BE0 VA: 0x35B8BE0 Slot: 60
	public override void OnItemClick() { }

	// RVA: 0x35B8D5C Offset: 0x35B8D5C VA: 0x35B8D5C Slot: 61
	private object UITable2.IUITable2Item.SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x35B97D4 Offset: 0x35B97D4 VA: 0x35B97D4 Slot: 63
	private void UITable2.IUITable2Item.SetTable2Visible(bool visible) { }

	// RVA: 0x35B8E48 Offset: 0x35B8E48 VA: 0x35B8E48
	private void RefreshUI() { }

	// RVA: 0x35B3A68 Offset: 0x35B3A68 VA: 0x35B3A68
	public Vector2 GetWidgetV2() { }

	// RVA: 0x35B9844 Offset: 0x35B9844 VA: 0x35B9844 Slot: 57
	public override bool OnDragStart() { }

	// RVA: 0x35B9900 Offset: 0x35B9900 VA: 0x35B9900
	public void .ctor() { }

	// RVA: 0x35B9908 Offset: 0x35B9908 VA: 0x35B9908
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x35B9910 Offset: 0x35B9910 VA: 0x35B9910
	public void <>iFixBaseProxy_OnDragDropMove(Vector2 P0) { }

	// RVA: 0x35B9918 Offset: 0x35B9918 VA: 0x35B9918
	public void <>iFixBaseProxy_OnItemClick() { }

	// RVA: 0x35B9920 Offset: 0x35B9920 VA: 0x35B9920
	public bool <>iFixBaseProxy_OnDragStart() { }
}
