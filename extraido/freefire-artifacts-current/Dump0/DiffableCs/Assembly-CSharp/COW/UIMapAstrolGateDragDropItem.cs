// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMapAstrolGateDragDropItem : UIDragDropItem // TypeDefIndex: 17417
{

	// Fields
	private bool m_DragDropMove; // 0x138
	private UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0x140

	// Methods

	// RVA: 0x2244A94 Offset: 0x2244A94 VA: 0x2244A94 Slot: 18
	protected override void OnDragDropStart() { }

	// RVA: 0x2244B6C Offset: 0x2244B6C VA: 0x2244B6C Slot: 20
	protected override void OnDragDropRelease(GameObject surface) { }

	// RVA: 0x2244DA8 Offset: 0x2244DA8 VA: 0x2244DA8 Slot: 21
	protected override void OnDragDropEnd() { }

	// RVA: 0x2244E7C Offset: 0x2244E7C VA: 0x2244E7C Slot: 19
	protected override void OnDragDropMove(Vector2 delta) { }

	// RVA: 0x22453A4 Offset: 0x22453A4 VA: 0x22453A4
	public void InitByMapOffsetContext(UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x2245150 Offset: 0x2245150 VA: 0x2245150
	private Vector3 ClampToAstrolGateTeleportRadius(Vector3 worldPos) { }

	// RVA: 0x224540C Offset: 0x224540C VA: 0x224540C Slot: 8
	protected override void OnPress(bool isPressed) { }

	// RVA: 0x224555C Offset: 0x224555C VA: 0x224555C
	public void .ctor() { }

	// RVA: 0x22455E4 Offset: 0x22455E4 VA: 0x22455E4
	public void <>iFixBaseProxy_OnDragDropStart() { }

	// RVA: 0x22455EC Offset: 0x22455EC VA: 0x22455EC
	public void <>iFixBaseProxy_OnDragDropRelease(GameObject P0) { }

	// RVA: 0x22455F4 Offset: 0x22455F4 VA: 0x22455F4
	public void <>iFixBaseProxy_OnDragDropEnd() { }

	// RVA: 0x22455FC Offset: 0x22455FC VA: 0x22455FC
	public void <>iFixBaseProxy_OnDragDropMove(Vector2 P0) { }

	// RVA: 0x2245604 Offset: 0x2245604 VA: 0x2245604
	public void <>iFixBaseProxy_OnPress(bool P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EMapAstrolGateDragDropType // TypeDefIndex: 17416
{

	// Fields
	public int value__; // 0x0
	public const UIMapAstrolGateDragDropItem.EMapAstrolGateDragDropType EMapAstrolGateDragDropType_Start = 0;
	public const UIMapAstrolGateDragDropItem.EMapAstrolGateDragDropType EMapAstrolGateDragDropType_Failure = 1;
	public const UIMapAstrolGateDragDropItem.EMapAstrolGateDragDropType EMapAstrolGateDragDropType_Move = 2;
	public const UIMapAstrolGateDragDropItem.EMapAstrolGateDragDropType EMapAstrolGateDragDropType_End = 3;
}
