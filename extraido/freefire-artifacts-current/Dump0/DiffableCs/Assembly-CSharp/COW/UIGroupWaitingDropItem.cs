// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGroupWaitingDropItem : UIDragDropItem // TypeDefIndex: 21034
{

	// Fields
	private Vector2 minBound; // 0x138
	private Vector2 maxBound; // 0x140
	private Vector2 bound; // 0x148
	private float m_centerOffsetX; // 0x150
	private float m_centerOffsetY; // 0x154
	private float ratio; // 0x158
	public Action DropEndAction; // 0x160

	// Methods

	// RVA: 0x3393BF4 Offset: 0x3393BF4 VA: 0x3393BF4
	public void InitBound(Vector2 dragBound, float centerOffsetX = 0, float centerOffsetY = 0) { }

	// RVA: 0x33960E8 Offset: 0x33960E8 VA: 0x33960E8
	public void ChangeBound(Vector2 dragBound, float centerOffsetX = 0, float centerOffsetY = 0) { }

	// RVA: 0x3396184 Offset: 0x3396184 VA: 0x3396184 Slot: 19
	protected override void OnDragDropMove(Vector2 delta) { }

	// RVA: 0x3396254 Offset: 0x3396254 VA: 0x3396254 Slot: 21
	protected override void OnDragDropEnd() { }

	// RVA: 0x3393FB0 Offset: 0x3393FB0 VA: 0x3393FB0
	public bool IsNearTopBound() { }

	// RVA: 0x339514C Offset: 0x339514C VA: 0x339514C
	public bool IsDragging() { }

	// RVA: 0x3395F5C Offset: 0x3395F5C VA: 0x3395F5C
	private void InitScreenBound() { }

	// RVA: 0x33962DC Offset: 0x33962DC VA: 0x33962DC
	public void .ctor() { }

	// RVA: 0x3396374 Offset: 0x3396374 VA: 0x3396374
	public void <>iFixBaseProxy_OnDragDropMove(Vector2 P0) { }

	// RVA: 0x339637C Offset: 0x339637C VA: 0x339637C
	public void <>iFixBaseProxy_OnDragDropEnd() { }
}
