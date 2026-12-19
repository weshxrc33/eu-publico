// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Toggle")]
public class UIToggle : UIWidgetContainer // TypeDefIndex: 41597
{

	// Fields
	public static BetterList<UIToggle> list; // 0x0
	public static UIToggle current; // 0x8
	public int group; // 0x20
	public UIWidget activeSprite; // 0x28
	public bool invertSpriteState; // 0x30
	public Animation activeAnimation; // 0x38
	public Animator animator; // 0x40
	public UITweener tween; // 0x48
	public bool startsActive; // 0x50
	public bool notifyChangeOnStart; // 0x51
	public bool instantTween; // 0x52
	public bool optionCanBeNone; // 0x53
	public List<EventDelegate> onChange; // 0x58
	public UIToggle.Validate validator; // 0x60
	[SerializeField]
	[HideInInspector]
	private UISprite checkSprite; // 0x68
	[SerializeField]
	[HideInInspector]
	private Animation checkAnimation; // 0x70
	[SerializeField]
	[HideInInspector]
	private GameObject eventReceiver; // 0x78
	[HideInInspector]
	[SerializeField]
	private string functionName; // 0x80
	[HideInInspector]
	[SerializeField]
	private bool startsChecked; // 0x88
	public string soundID; // 0x90
	public string delaySoundID; // 0x98
	public bool customDelaySound; // 0xA0
	public EUIAudioSubBusType customDelaySoundUIBusType; // 0xA4
	public float delayTime; // 0xA8
	public uint tabType; // 0xAC
	private bool mIsActive; // 0xB0
	private bool mStarted; // 0xB1
	private bool mInitSet; // 0xB2
	public bool useNoTweenActiveSprite; // 0xB3

	// Properties
	public bool isInitSet { get; }
	public bool value { get; set; }
	public bool isColliderEnabled { get; }
	[Obsolete("Use 'value' instead")]
	public bool isChecked { get; set; }

	// Methods

	// RVA: 0x14AB090 Offset: 0x14AB090 VA: 0x14AB090
	public bool get_isInitSet() { }

	// RVA: 0x14AB098 Offset: 0x14AB098 VA: 0x14AB098
	public bool get_value() { }

	// RVA: 0x14AB0B4 Offset: 0x14AB0B4 VA: 0x14AB0B4
	public void set_value(bool value) { }

	// RVA: 0x14AB9E4 Offset: 0x14AB9E4 VA: 0x14AB9E4
	public bool get_isColliderEnabled() { }

	// RVA: 0x14ABB24 Offset: 0x14ABB24 VA: 0x14ABB24
	public bool get_isChecked() { }

	// RVA: 0x14ABB40 Offset: 0x14ABB40 VA: 0x14ABB40
	public void set_isChecked(bool value) { }

	// RVA: 0x14ABB70 Offset: 0x14ABB70 VA: 0x14ABB70
	public static UIToggle GetActiveToggle(int group) { }

	// RVA: 0x14ABCCC Offset: 0x14ABCCC VA: 0x14ABCCC
	private void OnEnable() { }

	// RVA: 0x14ABD70 Offset: 0x14ABD70 VA: 0x14ABD70
	private void OnDisable() { }

	// RVA: 0x14ABE14 Offset: 0x14ABE14 VA: 0x14ABE14
	public void Start() { }

	// RVA: 0x14AC2A8 Offset: 0x14AC2A8 VA: 0x14AC2A8
	private void OnClick() { }

	// RVA: 0x14AB0E4 Offset: 0x14AB0E4 VA: 0x14AB0E4
	public void Set(bool state, bool notify = true) { }

	// RVA: 0x14AD294 Offset: 0x14AD294 VA: 0x14AD294
	public static int GetUnUsedGroupId() { }

	// RVA: 0x14AD3D8 Offset: 0x14AD3D8 VA: 0x14AD3D8
	public void .ctor() { }

	// RVA: 0x14AD4EC Offset: 0x14AD4EC VA: 0x14AD4EC
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class Validate : MulticastDelegate // TypeDefIndex: 41596
{

	// Methods

	// RVA: 0x14AD620 Offset: 0x14AD620 VA: 0x14AD620
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x14AD6C4 Offset: 0x14AD6C4 VA: 0x14AD6C4 Slot: 13
	public virtual bool Invoke(bool choice);

	// RVA: 0x14AD6D8 Offset: 0x14AD6D8 VA: 0x14AD6D8 Slot: 14
	public virtual IAsyncResult BeginInvoke(bool choice, AsyncCallback callback, object object);

	// RVA: 0x14AD794 Offset: 0x14AD794 VA: 0x14AD794 Slot: 15
	public virtual bool EndInvoke(IAsyncResult result);
}
