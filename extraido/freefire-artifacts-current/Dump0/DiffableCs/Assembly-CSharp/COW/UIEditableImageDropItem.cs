// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIEditableImageDropItem : UIDragDropItem // TypeDefIndex: 18198
{

	// Fields
	private Transform curIconTrans; // 0x138
	private Action curDropEndAction; // 0x140
	private Action curOnDropMoveAction; // 0x148
	private Action curOnDropStartAction; // 0x150
	private float originDistance; // 0x158
	public EditableIconDropType CurType; // 0x15C
	public float MinScale; // 0x160
	public float MaxScale; // 0x164

	// Methods

	// RVA: 0x268224C Offset: 0x268224C VA: 0x268224C
	public void InitDropItem(UIWidget widgetBound, EditableIconDropType dropType, Transform iconTrans, Action dropEndAction, Action onDropMoveAction, bool isVertial = false, Action dropStartAction) { }

	// RVA: 0x2684E18 Offset: 0x2684E18 VA: 0x2684E18 Slot: 18
	protected override void OnDragDropStart() { }

	// RVA: 0x2684F88 Offset: 0x2684F88 VA: 0x2684F88 Slot: 19
	protected override void OnDragDropMove(Vector2 delta) { }

	// RVA: 0x2685370 Offset: 0x2685370 VA: 0x2685370
	private Vector3 GetNewWorldPos(Transform moveObjTrans, Vector2 delta) { }

	// RVA: 0x26854E4 Offset: 0x26854E4 VA: 0x26854E4 Slot: 21
	protected override void OnDragDropEnd() { }

	// RVA: 0x26855D0 Offset: 0x26855D0 VA: 0x26855D0
	public void .ctor() { }

	// RVA: 0x2685670 Offset: 0x2685670 VA: 0x2685670
	public void <>iFixBaseProxy_OnDragDropStart() { }

	// RVA: 0x2685678 Offset: 0x2685678 VA: 0x2685678
	public void <>iFixBaseProxy_OnDragDropMove(Vector2 P0) { }

	// RVA: 0x2685680 Offset: 0x2685680 VA: 0x2685680
	public void <>iFixBaseProxy_OnDragDropEnd() { }
}
