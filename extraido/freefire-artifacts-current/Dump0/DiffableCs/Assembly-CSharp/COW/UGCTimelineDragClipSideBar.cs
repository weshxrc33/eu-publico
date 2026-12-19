// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTimelineDragClipSideBar : MonoBehaviour // TypeDefIndex: 18617
{

	// Fields
	public UGCTimelineDragClipSideBar.SiderBarDire siderBarDire; // 0x20
	public UIWidget otherSiderBar; // 0x28
	public Action draggingAction; // 0x30
	public Action<bool> pressAction; // 0x38
	public Vector3 scrollMomentum; // 0x40
	public bool restrictWithinBounds; // 0x4C
	public float momentumAmount; // 0x50
	public float minDragRange; // 0x54
	[SerializeField]
	protected Vector3 scale; // 0x58
	public UIRect contentRect; // 0x68
	protected Vector3 mTargetPos; // 0x70
	protected Vector3 mMomentum; // 0x7C
	protected Vector3 mScroll; // 0x88
	protected bool mPressed; // 0x94
	protected Bounds mBounds; // 0x98
	protected float spriteWidth; // 0xB0

	// Properties
	public Vector3 dragMovement { get; set; }
	public float sidePosX { get; }

	// Methods

	// RVA: 0x282F680 Offset: 0x282F680 VA: 0x282F680
	public Vector3 get_dragMovement() { }

	// RVA: 0x282F6E8 Offset: 0x282F6E8 VA: 0x282F6E8
	public void set_dragMovement(Vector3 value) { }

	// RVA: 0x282F77C Offset: 0x282F77C VA: 0x282F77C
	public float get_sidePosX() { }

	// RVA: 0x282F7EC Offset: 0x282F7EC VA: 0x282F7EC
	private void OnEnable() { }

	// RVA: 0x282F9BC Offset: 0x282F9BC VA: 0x282F9BC
	private void UpdateBounds() { }

	// RVA: 0x282FD88 Offset: 0x282FD88 VA: 0x282FD88
	private void OnDrag(Vector2 delta) { }

	// RVA: 0x2830134 Offset: 0x2830134 VA: 0x2830134
	public void Move(Vector3 localDelta) { }

	// RVA: 0x28304F4 Offset: 0x28304F4 VA: 0x28304F4
	private void LateUpdate() { }

	// RVA: 0x28307BC Offset: 0x28307BC VA: 0x28307BC
	public void CancelMovement() { }

	// RVA: 0x2830CB0 Offset: 0x2830CB0 VA: 0x2830CB0
	private void OnScroll(float delta) { }

	// RVA: 0x2830DC4 Offset: 0x2830DC4 VA: 0x2830DC4
	private void OnPress(bool isPressed) { }

	// RVA: 0x28302A8 Offset: 0x28302A8 VA: 0x28302A8
	protected Vector3 ConstrainToBounds(Vector3 pos) { }

	// RVA: 0x2831010 Offset: 0x2831010 VA: 0x2831010
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SiderBarDire // TypeDefIndex: 18616
{

	// Fields
	public int value__; // 0x0
	public const UGCTimelineDragClipSideBar.SiderBarDire Left = 0;
	public const UGCTimelineDragClipSideBar.SiderBarDire Right = 1;
}
