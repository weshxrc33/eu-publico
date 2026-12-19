// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTimelineScrollView : UIScrollView // TypeDefIndex: 18619
{

	// Fields
	private UGCTimelineScrollView.Direction lockedDire; // 0x170
	public Action BindDragFinished; // 0x178

	// Properties
	public UGCTimelineScrollView.Direction CurrentDire { get; }
	protected bool shouldVerticalMove { get; }
	public virtual Bounds bounds { get; }

	// Methods

	// RVA: 0x28310C8 Offset: 0x28310C8 VA: 0x28310C8
	public UGCTimelineScrollView.Direction get_CurrentDire() { }

	// RVA: 0x2831128 Offset: 0x2831128 VA: 0x2831128 Slot: 8
	public override void Init() { }

	// RVA: 0x2831240 Offset: 0x2831240 VA: 0x2831240
	protected bool get_shouldVerticalMove() { }

	// RVA: 0x2831438 Offset: 0x2831438 VA: 0x2831438
	public void MoveHorizontal(float x) { }

	// RVA: 0x283152C Offset: 0x283152C VA: 0x283152C Slot: 14
	public override void MoveRelative(Vector3 relative) { }

	// RVA: 0x28319D8 Offset: 0x28319D8 VA: 0x28319D8
	public void OnDragStarted() { }

	// RVA: 0x2831A38 Offset: 0x2831A38 VA: 0x2831A38
	public void OnDragFinished() { }

	// RVA: 0x2831AB0 Offset: 0x2831AB0 VA: 0x2831AB0 Slot: 15
	public virtual Bounds get_bounds() { }

	[IDTag(0)]
	// RVA: 0x2831EA0 Offset: 0x2831EA0 VA: 0x2831EA0
	public bool RestrictWithinBounds() { }

	[IDTag(1)]
	// RVA: 0x2831F14 Offset: 0x2831F14 VA: 0x2831F14 Slot: 9
	public override bool RestrictWithinBounds(bool instant, bool horizontal, bool vertical, bool tryFakeBounds = false) { }

	// RVA: 0x28318AC Offset: 0x28318AC VA: 0x28318AC
	public Vector3 CalculateConstrainOffset(Vector2 min, Vector2 max, bool snapToTopOfGrid = false, UIWidget.Pivot contentPivot = 0) { }

	[IDTag(1)]
	// RVA: 0x2831B98 Offset: 0x2831B98 VA: 0x2831B98
	private Bounds CalculateRelativeWidgetBounds(Transform relativeTo, Transform content, bool considerInactive, bool considerChildren = true) { }

	[IDTag(0)]
	// RVA: 0x2832254 Offset: 0x2832254 VA: 0x2832254
	private void CalculateRelativeWidgetBounds(Transform content, bool considerInactive, bool isRoot, ref Matrix4x4 toLocal, ref Vector3 vMin, ref Vector3 vMax, ref bool isSet, bool considerChildren) { }

	// RVA: 0x2832CB0 Offset: 0x2832CB0 VA: 0x2832CB0
	public void .ctor() { }

	// RVA: 0x2832D38 Offset: 0x2832D38 VA: 0x2832D38
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x2832D40 Offset: 0x2832D40 VA: 0x2832D40
	public void <>iFixBaseProxy_MoveRelative(Vector3 P0) { }

	// RVA: 0x2832D48 Offset: 0x2832D48 VA: 0x2832D48
	public bool <>iFixBaseProxy_RestrictWithinBounds(bool P0, bool P1, bool P2, bool P3) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Direction // TypeDefIndex: 18618
{

	// Fields
	public int value__; // 0x0
	public const UGCTimelineScrollView.Direction None = 0;
	public const UGCTimelineScrollView.Direction Horizontal = 1;
	public const UGCTimelineScrollView.Direction Vertical = 2;
}
