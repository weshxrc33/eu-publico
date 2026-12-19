// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMapThrowerSelectWndDragDropItem : UIDragDropItem // TypeDefIndex: 17419
{

	// Fields
	private bool m_DragDropMove; // 0x138
	private UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0x140
	private UIWidget m_DragBoundsWidget; // 0x148
	private float m_DragBoundsOffset; // 0x150

	// Methods

	// RVA: 0x224560C Offset: 0x224560C VA: 0x224560C
	public void SetMapOffsetContext(UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x2245674 Offset: 0x2245674 VA: 0x2245674
	public void SetDragBounds(UIWidget widget, float offset) { }

	// RVA: 0x22456F4 Offset: 0x22456F4 VA: 0x22456F4
	private void UpdateDragBounds() { }

	// RVA: 0x22458FC Offset: 0x22458FC VA: 0x22458FC Slot: 18
	protected override void OnDragDropStart() { }

	// RVA: 0x22459D4 Offset: 0x22459D4 VA: 0x22459D4 Slot: 20
	protected override void OnDragDropRelease(GameObject surface) { }

	// RVA: 0x2245BEC Offset: 0x2245BEC VA: 0x2245BEC Slot: 21
	protected override void OnDragDropEnd() { }

	// RVA: 0x2245CC0 Offset: 0x2245CC0 VA: 0x2245CC0 Slot: 19
	protected override void OnDragDropMove(Vector2 delta) { }

	// RVA: 0x2245E10 Offset: 0x2245E10 VA: 0x2245E10 Slot: 8
	protected override void OnPress(bool isPressed) { }

	// RVA: 0x2245F60 Offset: 0x2245F60 VA: 0x2245F60
	public void .ctor() { }

	// RVA: 0x2245FE8 Offset: 0x2245FE8 VA: 0x2245FE8
	public void <>iFixBaseProxy_OnDragDropStart() { }

	// RVA: 0x2245FF0 Offset: 0x2245FF0 VA: 0x2245FF0
	public void <>iFixBaseProxy_OnDragDropRelease(GameObject P0) { }

	// RVA: 0x2245FF8 Offset: 0x2245FF8 VA: 0x2245FF8
	public void <>iFixBaseProxy_OnDragDropEnd() { }

	// RVA: 0x2246000 Offset: 0x2246000 VA: 0x2246000
	public void <>iFixBaseProxy_OnDragDropMove(Vector2 P0) { }

	// RVA: 0x2246008 Offset: 0x2246008 VA: 0x2246008
	public void <>iFixBaseProxy_OnPress(bool P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EMapThrowerDragDropType // TypeDefIndex: 17418
{

	// Fields
	public int value__; // 0x0
	public const UIMapThrowerSelectWndDragDropItem.EMapThrowerDragDropType EMapThrowerDragDropType_Start = 0;
	public const UIMapThrowerSelectWndDragDropItem.EMapThrowerDragDropType EMapThrowerDragDropType_Failure = 1;
	public const UIMapThrowerSelectWndDragDropItem.EMapThrowerDragDropType EMapThrowerDragDropType_Move = 2;
	public const UIMapThrowerSelectWndDragDropItem.EMapThrowerDragDropType EMapThrowerDragDropType_End = 3;
}
