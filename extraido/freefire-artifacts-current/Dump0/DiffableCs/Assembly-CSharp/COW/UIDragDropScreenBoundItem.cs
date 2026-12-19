// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIDragDropScreenBoundItem : UIDragDropItem // TypeDefIndex: 20366
{

	// Fields
	private Vector2 minBound; // 0x138
	private Vector2 maxBound; // 0x140
	private Vector2 bound; // 0x148
	private float m_centerOffsetX; // 0x150
	private float m_centerOffsetY; // 0x154
	private float ratio; // 0x158

	// Methods

	// RVA: 0x304C4E8 Offset: 0x304C4E8 VA: 0x304C4E8
	public void InitBound(Vector2 dragBound, float centerOffsetX = 0, float centerOffsetY = 0) { }

	// RVA: 0x304C5B4 Offset: 0x304C5B4 VA: 0x304C5B4
	public void ChangeBound(Vector2 dragBound, float centerOffsetX = 0, float centerOffsetY = 0) { }

	// RVA: 0x304C658 Offset: 0x304C658 VA: 0x304C658 Slot: 18
	protected override void OnDragDropStart() { }

	// RVA: 0x304C970 Offset: 0x304C970 VA: 0x304C970 Slot: 19
	protected override void OnDragDropMove(Vector2 delta) { }

	// RVA: 0x304CA40 Offset: 0x304CA40 VA: 0x304CA40
	public bool IsDragging() { }

	// RVA: 0x304C6C4 Offset: 0x304C6C4 VA: 0x304C6C4
	private void InitScreenBound() { }

	// RVA: 0x304CAA0 Offset: 0x304CAA0 VA: 0x304CAA0
	public void .ctor() { }

	// RVA: 0x304CB38 Offset: 0x304CB38 VA: 0x304CB38
	public void <>iFixBaseProxy_OnDragDropStart() { }

	// RVA: 0x304CB40 Offset: 0x304CB40 VA: 0x304CB40
	public void <>iFixBaseProxy_OnDragDropMove(Vector2 P0) { }
}
