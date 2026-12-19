// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDLLMChatDragItem : UIDragDropItem // TypeDefIndex: 17376
{

	// Fields
	private Vector2 minBound; // 0x138
	private Vector2 maxBound; // 0x140
	private Vector2 bound; // 0x148
	private UIHudUGC_LLMChatController m_ParentCtrl; // 0x150
	private IAIChatDraggableItem m_CurrentShowingCtrl; // 0x158
	private float m_LeftWidth; // 0x160
	private float m_RightWidth; // 0x164
	private float m_TopHeight; // 0x168
	private float m_BottomHeight; // 0x16C

	// Methods

	// RVA: 0x2224908 Offset: 0x2224908 VA: 0x2224908 Slot: 18
	protected override void OnDragDropStart() { }

	// RVA: 0x2224C74 Offset: 0x2224C74 VA: 0x2224C74 Slot: 19
	protected override void OnDragDropMove(Vector2 delta) { }

	// RVA: 0x2224E48 Offset: 0x2224E48 VA: 0x2224E48 Slot: 21
	protected override void OnDragDropEnd() { }

	// RVA: 0x2224EAC Offset: 0x2224EAC VA: 0x2224EAC
	public bool IsDragging() { }

	// RVA: 0x2224F0C Offset: 0x2224F0C VA: 0x2224F0C
	public void InitConfig(Vector2 dragBound, UIHudUGC_LLMChatController parentCtrl) { }

	// RVA: 0x222523C Offset: 0x222523C VA: 0x222523C
	public void ChangeBound(Vector2 dragBound) { }

	// RVA: 0x2225010 Offset: 0x2225010 VA: 0x2225010
	private void InitScreenBound() { }

	// RVA: 0x2224CF8 Offset: 0x2224CF8 VA: 0x2224CF8
	public void RestrictWithinScreen(Vector2 delta) { }

	// RVA: 0x2224A18 Offset: 0x2224A18 VA: 0x2224A18
	private void ComputeBoundingBoxSize() { }

	// RVA: 0x22252BC Offset: 0x22252BC VA: 0x22252BC
	private void AdjustOtherObject(Vector2 delta) { }

	// RVA: 0x22254B8 Offset: 0x22254B8 VA: 0x22254B8
	private bool CheckCurrentShowingItemValid() { }

	// RVA: 0x222567C Offset: 0x222567C VA: 0x222567C
	public void .ctor() { }

	// RVA: 0x2225704 Offset: 0x2225704 VA: 0x2225704
	public void <>iFixBaseProxy_OnDragDropStart() { }

	// RVA: 0x222570C Offset: 0x222570C VA: 0x222570C
	public void <>iFixBaseProxy_OnDragDropMove(Vector2 P0) { }

	// RVA: 0x2225714 Offset: 0x2225714 VA: 0x2225714
	public void <>iFixBaseProxy_OnDragDropEnd() { }
}
