// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIAdminAbuseEntryDragDropItem : UIDragDropItem // TypeDefIndex: 15695
{

	// Fields
	private Transform m_MoveTarget; // 0x138
	private Transform m_ParentTrans; // 0x140
	private Transform m_UIRootTrans; // 0x148
	private UIRoot m_UIRoot; // 0x150
	private Bounds m_ContentBounds; // 0x158
	private float m_ClampMinX; // 0x170
	private float m_ClampMaxX; // 0x174
	private float m_ClampMinY; // 0x178
	private float m_ClampMaxY; // 0x17C
	private bool m_BoundReady; // 0x180
	public Action OnDragEnded; // 0x188

	// Properties
	public static bool IsDragging { get; }

	// Methods

	// RVA: 0x1A5EA18 Offset: 0x1A5EA18 VA: 0x1A5EA18
	public static bool get_IsDragging() { }

	// RVA: 0x1A5E0CC Offset: 0x1A5E0CC VA: 0x1A5E0CC
	public void Init(Transform moveTarget, UIWidget boundWidget) { }

	// RVA: 0x1A5DD88 Offset: 0x1A5DD88 VA: 0x1A5DD88
	public void RefreshScreenBound() { }

	// RVA: 0x1A5E354 Offset: 0x1A5E354 VA: 0x1A5E354
	public Vector3 ClampPosition(Vector3 position) { }

	// RVA: 0x1A5ED24 Offset: 0x1A5ED24 VA: 0x1A5ED24 Slot: 18
	protected override void OnDragDropStart() { }

	// RVA: 0x1A5ED94 Offset: 0x1A5ED94 VA: 0x1A5ED94 Slot: 19
	protected override void OnDragDropMove(Vector2 delta) { }

	// RVA: 0x1A5EF54 Offset: 0x1A5EF54 VA: 0x1A5EF54 Slot: 21
	protected override void OnDragDropEnd() { }

	// RVA: 0x1A5EFD4 Offset: 0x1A5EFD4 VA: 0x1A5EFD4 Slot: 16
	protected override void ForceStopDragging(GameObject go) { }

	// RVA: 0x1A5EB6C Offset: 0x1A5EB6C VA: 0x1A5EB6C
	private void CacheHierarchy() { }

	// RVA: 0x1A5F03C Offset: 0x1A5F03C VA: 0x1A5F03C
	public void .ctor() { }

	// RVA: 0x1A5F0C4 Offset: 0x1A5F0C4 VA: 0x1A5F0C4
	public void <>iFixBaseProxy_OnDragDropStart() { }

	// RVA: 0x1A5F0CC Offset: 0x1A5F0CC VA: 0x1A5F0CC
	public void <>iFixBaseProxy_OnDragDropMove(Vector2 P0) { }

	// RVA: 0x1A5F0D4 Offset: 0x1A5F0D4 VA: 0x1A5F0D4
	public void <>iFixBaseProxy_OnDragDropEnd() { }

	// RVA: 0x1A5F0DC Offset: 0x1A5F0DC VA: 0x1A5F0DC
	public void <>iFixBaseProxy_ForceStopDragging(GameObject P0) { }
}
