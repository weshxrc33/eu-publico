// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIEditableIconDropItem : UIDragDropItem // TypeDefIndex: 20415
{

	// Fields
	private Transform curIconTrans; // 0x138
	private Action curDropEndAction; // 0x140
	private Action curOnDropMoveAction; // 0x148
	private Action curOnDropStartAction; // 0x150
	private float originDistance; // 0x158
	private bool IsVertial; // 0x15C
	public EditableIconDropType CurType; // 0x160
	public float MinScale; // 0x164
	public float MaxScale; // 0x168

	// Methods

	// RVA: 0x307D744 Offset: 0x307D744 VA: 0x307D744
	public void InitDropItem(UIWidget widgetBound, EditableIconDropType dropType, Transform iconTrans, Action dropEndAction, Action onDropMoveAction, bool isVertial = false, Action dropStartAction) { }

	// RVA: 0x307F898 Offset: 0x307F898 VA: 0x307F898 Slot: 18
	protected override void OnDragDropStart() { }

	// RVA: 0x307FA08 Offset: 0x307FA08 VA: 0x307FA08 Slot: 19
	protected override void OnDragDropMove(Vector2 delta) { }

	// RVA: 0x307FDDC Offset: 0x307FDDC VA: 0x307FDDC
	private Vector3 GetNewWorldPos(Transform moveObjTrans, Vector2 delta) { }

	// RVA: 0x307FFA0 Offset: 0x307FFA0 VA: 0x307FFA0 Slot: 21
	protected override void OnDragDropEnd() { }

	// RVA: 0x308008C Offset: 0x308008C VA: 0x308008C
	public void .ctor() { }

	// RVA: 0x3080118 Offset: 0x3080118 VA: 0x3080118
	public void <>iFixBaseProxy_OnDragDropStart() { }

	// RVA: 0x3080120 Offset: 0x3080120 VA: 0x3080120
	public void <>iFixBaseProxy_OnDragDropMove(Vector2 P0) { }

	// RVA: 0x3080128 Offset: 0x3080128 VA: 0x3080128
	public void <>iFixBaseProxy_OnDragDropEnd() { }
}
