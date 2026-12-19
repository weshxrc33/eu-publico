// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Drag Object")]
public class UIDragObject : MonoBehaviour // TypeDefIndex: 41541
{

	// Fields
	public Transform target; // 0x20
	public UIPanel panelRegion; // 0x28
	public Vector3 scrollMomentum; // 0x30
	public bool restrictWithinPanel; // 0x3C
	public UIRect contentRect; // 0x40
	public UIDragObject.DragEffect dragEffect; // 0x48
	public float momentumAmount; // 0x4C
	[SerializeField]
	protected Vector3 scale; // 0x50
	[SerializeField]
	[HideInInspector]
	private float scrollWheelFactor; // 0x5C
	private Plane mPlane; // 0x60
	private Vector3 mTargetPos; // 0x70
	private Vector3 mLastPos; // 0x7C
	private Vector3 mMomentum; // 0x88
	private Vector3 mScroll; // 0x94
	private Bounds mBounds; // 0xA0
	private int mTouchID; // 0xB8
	private bool mStarted; // 0xBC
	private bool mPressed; // 0xBD

	// Properties
	public Vector3 dragMovement { get; set; }

	// Methods

	// RVA: 0x13E38D4 Offset: 0x13E38D4 VA: 0x13E38D4
	public Vector3 get_dragMovement() { }

	// RVA: 0x13E38E0 Offset: 0x13E38E0 VA: 0x13E38E0
	public void set_dragMovement(Vector3 value) { }

	// RVA: 0x13E38EC Offset: 0x13E38EC VA: 0x13E38EC
	private void OnEnable() { }

	// RVA: 0x13E3B50 Offset: 0x13E3B50 VA: 0x13E3B50
	private void OnDisable() { }

	// RVA: 0x13E3B58 Offset: 0x13E3B58 VA: 0x13E3B58
	private void FindPanel() { }

	// RVA: 0x13E3CB8 Offset: 0x13E3CB8 VA: 0x13E3CB8
	private void UpdateBounds() { }

	// RVA: 0x13E4078 Offset: 0x13E4078 VA: 0x13E4078
	private void OnPress(bool pressed) { }

	// RVA: 0x13E4AFC Offset: 0x13E4AFC VA: 0x13E4AFC
	private void OnDrag(Vector2 delta) { }

	// RVA: 0x13E4FD8 Offset: 0x13E4FD8 VA: 0x13E4FD8
	private void Move(Vector3 worldDelta) { }

	// RVA: 0x13E5488 Offset: 0x13E5488 VA: 0x13E5488
	private void LateUpdate() { }

	// RVA: 0x13E4464 Offset: 0x13E4464 VA: 0x13E4464
	public void CancelMovement() { }

	// RVA: 0x13E48C8 Offset: 0x13E48C8 VA: 0x13E48C8
	public void CancelSpring() { }

	// RVA: 0x13E57DC Offset: 0x13E57DC VA: 0x13E57DC
	private void OnScroll(float delta) { }

	// RVA: 0x13E58B8 Offset: 0x13E58B8 VA: 0x13E58B8
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum DragEffect // TypeDefIndex: 41540
{

	// Fields
	public int value__; // 0x0
	public const UIDragObject.DragEffect None = 0;
	public const UIDragObject.DragEffect Momentum = 1;
	public const UIDragObject.DragEffect MomentumAndSpring = 2;
}
