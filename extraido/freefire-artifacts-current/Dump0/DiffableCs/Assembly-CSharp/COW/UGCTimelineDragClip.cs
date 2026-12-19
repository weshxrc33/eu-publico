// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTimelineDragClip : MonoBehaviour // TypeDefIndex: 18615
{

	// Fields
	public Transform target; // 0x20
	public Vector3 scrollMomentum; // 0x28
	public bool restrictWithinBounds; // 0x34
	public float momentumAmount; // 0x38
	[SerializeField]
	protected Vector3 scale; // 0x3C
	public UIRect contentRect; // 0x48
	protected Vector3 mTargetPos; // 0x50
	protected Vector3 mMomentum; // 0x5C
	protected Vector3 mScroll; // 0x68
	protected bool mPressed; // 0x74
	protected Bounds mBounds; // 0x78
	public UIWidget widget; // 0x90
	public Action draggingAction; // 0x98
	public bool isKeyFrame; // 0xA0

	// Properties
	public Vector3 dragMovement { get; set; }

	// Methods

	// RVA: 0x282DCBC Offset: 0x282DCBC VA: 0x282DCBC
	public Vector3 get_dragMovement() { }

	// RVA: 0x282DD24 Offset: 0x282DD24 VA: 0x282DD24
	public void set_dragMovement(Vector3 value) { }

	// RVA: 0x282DDB8 Offset: 0x282DDB8 VA: 0x282DDB8
	private void OnEnable() { }

	// RVA: 0x282E08C Offset: 0x282E08C VA: 0x282E08C
	private void UpdateBounds() { }

	// RVA: 0x282E458 Offset: 0x282E458 VA: 0x282E458
	public void SetLongPress(bool pressed) { }

	// RVA: 0x282EAF0 Offset: 0x282EAF0 VA: 0x282EAF0
	private void OnDrag(Vector2 delta) { }

	// RVA: 0x282EE74 Offset: 0x282EE74 VA: 0x282EE74
	public void Move(Vector3 localDelta) { }

	// RVA: 0x282EFE8 Offset: 0x282EFE8 VA: 0x282EFE8
	private void LateUpdate() { }

	// RVA: 0x282E650 Offset: 0x282E650 VA: 0x282E650
	public void CancelMovement() { }

	// RVA: 0x282F2A4 Offset: 0x282F2A4 VA: 0x282F2A4
	private void OnScroll(float delta) { }

	// RVA: 0x282F3B8 Offset: 0x282F3B8 VA: 0x282F3B8 Slot: 4
	protected virtual Vector3 ConstrainToBounds(Vector3 pos) { }

	// RVA: 0x282F5CC Offset: 0x282F5CC VA: 0x282F5CC
	public void .ctor() { }
}
