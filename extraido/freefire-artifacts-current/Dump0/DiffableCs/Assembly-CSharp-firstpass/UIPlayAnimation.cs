// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Play Animation")]
public class UIPlayAnimation : MonoBehaviour // TypeDefIndex: 41557
{

	// Fields
	public static UIPlayAnimation current; // 0x0
	public Animation target; // 0x20
	public Animator animator; // 0x28
	public string clipName; // 0x30
	public Trigger trigger; // 0x38
	public Direction playDirection; // 0x3C
	public bool resetOnPlay; // 0x40
	public bool clearSelection; // 0x41
	public EnableCondition ifDisabledOnPlay; // 0x44
	public DisableCondition disableWhenFinished; // 0x48
	public List<EventDelegate> onFinished; // 0x50
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver; // 0x58
	[HideInInspector]
	[SerializeField]
	private string callWhenFinished; // 0x60
	private bool mStarted; // 0x68
	private bool mActivated; // 0x69
	private bool dragHighlight; // 0x6A

	// Properties
	private bool dualState { get; }

	// Methods

	// RVA: 0x1479F60 Offset: 0x1479F60 VA: 0x1479F60
	private bool get_dualState() { }

	// RVA: 0x1479F74 Offset: 0x1479F74 VA: 0x1479F74
	private void Awake() { }

	// RVA: 0x147A0F8 Offset: 0x147A0F8 VA: 0x147A0F8
	private void Start() { }

	// RVA: 0x147A360 Offset: 0x147A360 VA: 0x147A360
	private void OnEnable() { }

	// RVA: 0x147A6B4 Offset: 0x147A6B4 VA: 0x147A6B4
	private void OnDisable() { }

	// RVA: 0x147A648 Offset: 0x147A648 VA: 0x147A648
	private void OnHover(bool isOver) { }

	// RVA: 0x147AB1C Offset: 0x147AB1C VA: 0x147AB1C
	private void OnPress(bool isPressed) { }

	// RVA: 0x147AC28 Offset: 0x147AC28 VA: 0x147AC28
	private void OnClick() { }

	// RVA: 0x147AD18 Offset: 0x147AD18 VA: 0x147AD18
	private void OnDoubleClick() { }

	// RVA: 0x147AE0C Offset: 0x147AE0C VA: 0x147AE0C
	private void OnSelect(bool isSelected) { }

	// RVA: 0x147AE74 Offset: 0x147AE74 VA: 0x147AE74
	private void OnToggle() { }

	// RVA: 0x147B01C Offset: 0x147B01C VA: 0x147B01C
	private void OnDragOver() { }

	// RVA: 0x147B144 Offset: 0x147B144 VA: 0x147B144
	private void OnDragOut() { }

	// RVA: 0x147B244 Offset: 0x147B244 VA: 0x147B244
	private void OnDrop(GameObject go) { }

	// RVA: 0x147B34C Offset: 0x147B34C VA: 0x147B34C
	public void Play(bool forward) { }

	// RVA: 0x147A7EC Offset: 0x147A7EC VA: 0x147A7EC
	public void Play(bool forward, bool onlyIfDifferent) { }

	// RVA: 0x147B354 Offset: 0x147B354 VA: 0x147B354
	public void PlayForward() { }

	// RVA: 0x147B360 Offset: 0x147B360 VA: 0x147B360
	public void PlayReverse() { }

	// RVA: 0x147B36C Offset: 0x147B36C VA: 0x147B36C
	private void OnFinished() { }

	// RVA: 0x147B51C Offset: 0x147B51C VA: 0x147B51C
	public void .ctor() { }
}
