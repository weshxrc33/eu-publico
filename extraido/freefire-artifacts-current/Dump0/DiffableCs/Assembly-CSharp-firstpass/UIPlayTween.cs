// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Interaction/Play Tween")]
[ExecuteInEditMode]
public class UIPlayTween : MonoBehaviour // TypeDefIndex: 41560
{

	// Fields
	public static UIPlayTween current; // 0x0
	public GameObject tweenTarget; // 0x20
	public int tweenGroup; // 0x28
	public Trigger trigger; // 0x2C
	public Direction playDirection; // 0x30
	public bool resetOnPlay; // 0x34
	public bool resetIfDisabled; // 0x35
	public EnableCondition ifDisabledOnPlay; // 0x38
	public DisableCondition disableWhenFinished; // 0x3C
	public bool includeChildren; // 0x40
	public List<EventDelegate> onFinished; // 0x48
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver; // 0x50
	[SerializeField]
	[HideInInspector]
	private string callWhenFinished; // 0x58
	private UITweener[] mTweens; // 0x60
	private bool mStarted; // 0x68
	private int mActive; // 0x6C
	private bool mActivated; // 0x70

	// Methods

	// RVA: 0x147BBB8 Offset: 0x147BBB8 VA: 0x147BBB8
	private void Awake() { }

	// RVA: 0x147BCD0 Offset: 0x147BCD0 VA: 0x147BCD0
	private void Start() { }

	// RVA: 0x147BD8C Offset: 0x147BD8C VA: 0x147BD8C
	private void OnEnable() { }

	// RVA: 0x147C0E8 Offset: 0x147C0E8 VA: 0x147C0E8
	private void OnDisable() { }

	// RVA: 0x147C220 Offset: 0x147C220 VA: 0x147C220
	private void OnDragOver() { }

	// RVA: 0x147C078 Offset: 0x147C078 VA: 0x147C078
	private void OnHover(bool isOver) { }

	// RVA: 0x147C71C Offset: 0x147C71C VA: 0x147C71C
	private void OnDragOut() { }

	// RVA: 0x147C768 Offset: 0x147C768 VA: 0x147C768
	private void OnPress(bool isPressed) { }

	// RVA: 0x147C7D8 Offset: 0x147C7D8 VA: 0x147C7D8
	private void OnClick() { }

	// RVA: 0x147C81C Offset: 0x147C81C VA: 0x147C81C
	private void OnDoubleClick() { }

	// RVA: 0x147C864 Offset: 0x147C864 VA: 0x147C864
	private void OnSelect(bool isSelected) { }

	// RVA: 0x147C8D4 Offset: 0x147C8D4 VA: 0x147C8D4
	private void OnToggle() { }

	// RVA: 0x147CA6C Offset: 0x147CA6C VA: 0x147CA6C
	private void Update() { }

	// RVA: 0x147C284 Offset: 0x147C284 VA: 0x147C284
	public void Play(bool forward) { }

	// RVA: 0x147CBB0 Offset: 0x147CBB0 VA: 0x147CBB0
	private void OnFinished() { }

	// RVA: 0x147CD58 Offset: 0x147CD58 VA: 0x147CD58
	public void .ctor() { }
}
