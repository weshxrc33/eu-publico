// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDAIChatDragItem : UIDragDropItem // TypeDefIndex: 15836
{

	// Fields
	private Vector2 minBound; // 0x138
	private Vector2 maxBound; // 0x140
	private Vector2 bound; // 0x148
	private float ratio; // 0x150
	private UIHUDAIChatParentController m_ParentCtrl; // 0x158
	private IAIChatDraggableItem m_CurrentShowingCtrl; // 0x160
	private float m_LeftWidth; // 0x168
	private float m_RightWidth; // 0x16C
	private float m_TopHeight; // 0x170
	private float m_BottomHeight; // 0x174
	private bool m_IsEntrance; // 0x178

	// Methods

	// RVA: 0x1B01124 Offset: 0x1B01124 VA: 0x1B01124 Slot: 18
	protected override void OnDragDropStart() { }

	// RVA: 0x1B0166C Offset: 0x1B0166C VA: 0x1B0166C Slot: 19
	protected override void OnDragDropMove(Vector2 delta) { }

	// RVA: 0x1B01BD0 Offset: 0x1B01BD0 VA: 0x1B01BD0 Slot: 21
	protected override void OnDragDropEnd() { }

	// RVA: 0x1B00A04 Offset: 0x1B00A04 VA: 0x1B00A04
	public bool IsDragging() { }

	// RVA: 0x1B006F0 Offset: 0x1B006F0 VA: 0x1B006F0
	public void InitConfig(Vector2 dragBound, UIHUDAIChatParentController parentCtrl, bool isEntrance = false) { }

	// RVA: 0x1B020E0 Offset: 0x1B020E0 VA: 0x1B020E0
	public void ChangeBound(Vector2 dragBound) { }

	// RVA: 0x1B01F54 Offset: 0x1B01F54 VA: 0x1B01F54
	private void InitScreenBound() { }

	// RVA: 0x1B017CC Offset: 0x1B017CC VA: 0x1B017CC
	private void RestrictWithinScreen(Vector2 delta) { }

	// RVA: 0x1B01418 Offset: 0x1B01418 VA: 0x1B01418
	private void ComputeBoundingBoxSize() { }

	// RVA: 0x1B025C0 Offset: 0x1B025C0 VA: 0x1B025C0
	private void AdjustOtherObject(Vector2 delta) { }

	// RVA: 0x1B02158 Offset: 0x1B02158 VA: 0x1B02158
	private bool CheckCurrentShowingItemValid() { }

	// RVA: 0x1B027B4 Offset: 0x1B027B4 VA: 0x1B027B4
	public void .ctor() { }

	// RVA: 0x1B0284C Offset: 0x1B0284C VA: 0x1B0284C
	public void <>iFixBaseProxy_OnDragDropStart() { }

	// RVA: 0x1B02854 Offset: 0x1B02854 VA: 0x1B02854
	public void <>iFixBaseProxy_OnDragDropMove(Vector2 P0) { }

	// RVA: 0x1B0285C Offset: 0x1B0285C VA: 0x1B0285C
	public void <>iFixBaseProxy_OnDragDropEnd() { }
}
