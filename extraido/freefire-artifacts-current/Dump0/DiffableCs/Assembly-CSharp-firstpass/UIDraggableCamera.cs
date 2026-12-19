// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Interaction/Draggable Camera")]
[RequireComponent]
public class UIDraggableCamera : MonoBehaviour // TypeDefIndex: 41539
{

	// Fields
	public Transform rootForBounds; // 0x20
	public Vector2 scale; // 0x28
	public float scrollWheelFactor; // 0x30
	public UIDragObject.DragEffect dragEffect; // 0x34
	public bool smoothDragStart; // 0x38
	public float momentumAmount; // 0x3C
	private Camera mCam; // 0x40
	private Transform mTrans; // 0x48
	private bool mPressed; // 0x50
	private Vector2 mMomentum; // 0x54
	private Bounds mBounds; // 0x5C
	private float mScroll; // 0x74
	private UIRoot mRoot; // 0x78
	private bool mDragStarted; // 0x80

	// Properties
	public Vector2 currentMomentum { get; set; }

	// Methods

	// RVA: 0x13E2F84 Offset: 0x13E2F84 VA: 0x13E2F84
	public Vector2 get_currentMomentum() { }

	// RVA: 0x13E2F8C Offset: 0x13E2F8C VA: 0x13E2F8C
	public void set_currentMomentum(Vector2 value) { }

	// RVA: 0x13E2F94 Offset: 0x13E2F94 VA: 0x13E2F94
	private void Start() { }

	// RVA: 0x13E3188 Offset: 0x13E3188 VA: 0x13E3188
	private Vector3 CalculateConstrainOffset() { }

	// RVA: 0x13E33AC Offset: 0x13E33AC VA: 0x13E33AC
	public bool ConstrainToBounds(bool immediate) { }

	// RVA: 0x13DFE6C Offset: 0x13DFE6C VA: 0x13DFE6C
	public void Press(bool isPressed) { }

	// RVA: 0x13E0140 Offset: 0x13E0140 VA: 0x13E0140
	public void Drag(Vector2 delta) { }

	// RVA: 0x13E04D4 Offset: 0x13E04D4 VA: 0x13E04D4
	public void Scroll(float delta) { }

	// RVA: 0x13E3580 Offset: 0x13E3580 VA: 0x13E3580
	private void Update() { }

	// RVA: 0x13E3830 Offset: 0x13E3830 VA: 0x13E3830
	public void .ctor() { }
}
