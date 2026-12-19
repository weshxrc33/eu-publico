// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Interaction/Button")]
public class UIButton : UIButtonColor // TypeDefIndex: 41518
{

	// Fields
	public static UIButton current; // 0x0
	public bool dragHighlight; // 0x8D
	public string hoverSprite; // 0x90
	public string pressedSprite; // 0x98
	public string disabledSprite; // 0xA0
	public Sprite hoverSprite2D; // 0xA8
	public Sprite pressedSprite2D; // 0xB0
	public Sprite disabledSprite2D; // 0xB8
	public GameObject normalGO; // 0xC0
	public GameObject disableGO; // 0xC8
	public bool pixelSnap; // 0xD0
	public string soundID; // 0xD8
	public string delaySoundID; // 0xE0
	public bool customDelaySound; // 0xE8
	public EUIAudioSubBusType customDelaySoundUIBusType; // 0xEC
	public float delayTime; // 0xF0
	public string keyAction; // 0xF8
	public List<EventDelegate> onClick; // 0x100
	private UISprite mSprite; // 0x108
	private UI2DSprite mSprite2D; // 0x110
	private string mNormalSprite; // 0x118
	private Sprite mNormalSprite2D; // 0x120

	// Properties
	public override bool isEnabled { get; set; }
	public string normalSprite { get; set; }
	public Sprite normalSprite2D { get; set; }

	// Methods

	// RVA: 0x13D8DC8 Offset: 0x13D8DC8 VA: 0x13D8DC8 Slot: 4
	public override bool get_isEnabled() { }

	// RVA: 0x13D8F9C Offset: 0x13D8F9C VA: 0x13D8F9C Slot: 5
	public override void set_isEnabled(bool value) { }

	// RVA: 0x13D92BC Offset: 0x13D92BC VA: 0x13D92BC
	public string get_normalSprite() { }

	// RVA: 0x13D92FC Offset: 0x13D92FC VA: 0x13D92FC
	public void set_normalSprite(string value) { }

	// RVA: 0x13D95C0 Offset: 0x13D95C0 VA: 0x13D95C0
	public Sprite get_normalSprite2D() { }

	// RVA: 0x13D9600 Offset: 0x13D9600 VA: 0x13D9600
	public void set_normalSprite2D(Sprite value) { }

	// RVA: 0x13D992C Offset: 0x13D992C VA: 0x13D992C Slot: 8
	protected override void OnInit() { }

	// RVA: 0x13DA050 Offset: 0x13DA050 VA: 0x13DA050 Slot: 9
	protected override void OnEnable() { }

	// RVA: 0x13DA180 Offset: 0x13DA180 VA: 0x13DA180 Slot: 13
	protected override void OnDragOver() { }

	// RVA: 0x13DA3AC Offset: 0x13DA3AC VA: 0x13DA3AC Slot: 14
	protected override void OnDragOut() { }

	// RVA: 0x13DA5D8 Offset: 0x13DA5D8 VA: 0x13DA5D8 Slot: 16
	protected virtual void OnClick() { }

	// RVA: 0x13DA7F4 Offset: 0x13DA7F4 VA: 0x13DA7F4 Slot: 15
	public override void SetState(UIButtonColor.State state, bool immediate) { }

	// RVA: 0x13D94A0 Offset: 0x13D94A0 VA: 0x13D94A0
	protected void SetSprite(string sp) { }

	// RVA: 0x13D97B8 Offset: 0x13D97B8 VA: 0x13D97B8
	protected void SetSprite(Sprite sp) { }

	// RVA: 0x13DAB70 Offset: 0x13DAB70 VA: 0x13DAB70
	public void .ctor() { }
}
