// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/NGUI Slider")]
public class UISlider : UIProgressBar // TypeDefIndex: 41579
{

	// Fields
	[SerializeField]
	[HideInInspector]
	private Transform foreground; // 0x88
	[SerializeField]
	[HideInInspector]
	private float rawValue; // 0x90
	[SerializeField]
	[HideInInspector]
	private UISlider.Direction direction; // 0x94
	[SerializeField]
	[HideInInspector]
	protected bool mInverted; // 0x98
	public UISlider.OnStartChange OnStartChangeManually; // 0xA0
	public UISlider.OnStartChange OnEndChangeManually; // 0xA8

	// Properties
	public bool isColliderEnabled { get; }
	[Obsolete("Use 'value' instead")]
	public float sliderValue { get; set; }
	[Obsolete("Use 'fillDirection' instead")]
	public bool inverted { get; set; }

	// Methods

	// RVA: 0x1487F78 Offset: 0x1487F78 VA: 0x1487F78
	public bool get_isColliderEnabled() { }

	// RVA: 0x14880B8 Offset: 0x14880B8 VA: 0x14880B8
	public float get_sliderValue() { }

	// RVA: 0x1488174 Offset: 0x1488174 VA: 0x1488174
	public void set_sliderValue(float value) { }

	// RVA: 0x148817C Offset: 0x148817C VA: 0x148817C
	public bool get_inverted() { }

	// RVA: 0x1488190 Offset: 0x1488190 VA: 0x1488190
	public void set_inverted(bool value) { }

	// RVA: 0x1488194 Offset: 0x1488194 VA: 0x1488194 Slot: 4
	protected override void Upgrade() { }

	// RVA: 0x1480968 Offset: 0x1480968 VA: 0x1480968 Slot: 5
	protected override void OnStart() { }

	// RVA: 0x1488288 Offset: 0x1488288 VA: 0x1488288 Slot: 9
	protected virtual void OnPressBackground(GameObject go, bool isPressed) { }

	// RVA: 0x1488448 Offset: 0x1488448 VA: 0x1488448
	protected void OnDragBackground(GameObject go, Vector2 delta) { }

	// RVA: 0x14885A4 Offset: 0x14885A4 VA: 0x14885A4 Slot: 10
	protected virtual void OnPressForeground(GameObject go, bool isPressed) { }

	// RVA: 0x1488818 Offset: 0x1488818 VA: 0x1488818
	protected void OnDragForeground(GameObject go, Vector2 delta) { }

	// RVA: 0x1488970 Offset: 0x1488970 VA: 0x1488970 Slot: 8
	public override void OnPan(Vector2 delta) { }

	// RVA: 0x1481590 Offset: 0x1481590 VA: 0x1481590
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
private enum Direction // TypeDefIndex: 41576
{

	// Fields
	public int value__; // 0x0
	public const UISlider.Direction Horizontal = 0;
	public const UISlider.Direction Vertical = 1;
	public const UISlider.Direction Upgraded = 2;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnStartChange : MulticastDelegate // TypeDefIndex: 41577
{

	// Methods

	// RVA: 0x1488B34 Offset: 0x1488B34 VA: 0x1488B34
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1488BD4 Offset: 0x1488BD4 VA: 0x1488BD4 Slot: 13
	public virtual void Invoke();

	// RVA: 0x1488BE8 Offset: 0x1488BE8 VA: 0x1488BE8 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x1488C40 Offset: 0x1488C40 VA: 0x1488C40 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnEndChange : MulticastDelegate // TypeDefIndex: 41578
{

	// Methods

	// RVA: 0x1488CA4 Offset: 0x1488CA4 VA: 0x1488CA4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1488D44 Offset: 0x1488D44 VA: 0x1488D44 Slot: 13
	public virtual void Invoke();

	// RVA: 0x1488D58 Offset: 0x1488D58 VA: 0x1488D58 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x1488DB0 Offset: 0x1488DB0 VA: 0x1488DB0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
