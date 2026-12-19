// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Interaction/Drag Scroll View")]
public class UIDragScrollView : MonoBehaviour // TypeDefIndex: 41543
{

	// Fields
	public UIScrollView scrollView; // 0x20
	[SerializeField]
	[HideInInspector]
	private UIScrollView draggablePanel; // 0x28
	private Transform mTrans; // 0x30
	private UIScrollView mScroll; // 0x38
	private bool mAutoFind; // 0x40
	private bool mStarted; // 0x41
	public Action<bool> OnPressAction; // 0x48
	private bool mPressed; // 0x50

	// Methods

	// RVA: 0x13E6060 Offset: 0x13E6060 VA: 0x13E6060
	private void OnEnable() { }

	// RVA: 0x13E637C Offset: 0x13E637C VA: 0x13E637C
	private void Start() { }

	// RVA: 0x13E61E0 Offset: 0x13E61E0 VA: 0x13E61E0
	private void FindScrollView() { }

	// RVA: 0x13E6388 Offset: 0x13E6388 VA: 0x13E6388
	private void OnDisable() { }

	// RVA: 0x13E64D0 Offset: 0x13E64D0 VA: 0x13E64D0
	private void OnPress(bool pressed) { }

	// RVA: 0x13E6734 Offset: 0x13E6734 VA: 0x13E6734
	private void OnDrag(Vector2 delta) { }

	// RVA: 0x13E682C Offset: 0x13E682C VA: 0x13E682C
	private void OnScroll(float delta) { }

	// RVA: 0x13E6938 Offset: 0x13E6938 VA: 0x13E6938
	public void OnPan(Vector2 delta) { }

	// RVA: 0x13E6A4C Offset: 0x13E6A4C VA: 0x13E6A4C
	public void .ctor() { }
}
