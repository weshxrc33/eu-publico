// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Tween/Tween Position")]
public class TweenScrollView : UITweener // TypeDefIndex: 41692
{

	// Fields
	public Vector3 from; // 0x88
	public Vector3 to; // 0x94
	[HideInInspector]
	public bool worldSpace; // 0xA0
	private Transform mTrans; // 0xA8
	private UIRect mRect; // 0xB0
	private UIScrollView mScrollView; // 0xB8

	// Properties
	public Transform cachedTransform { get; }
	[Obsolete("Use 'value' instead")]
	public Vector3 position { get; set; }
	public Vector3 value { get; set; }

	// Methods

	// RVA: 0x14EA4AC Offset: 0x14EA4AC VA: 0x14EA4AC
	public Transform get_cachedTransform() { }

	// RVA: 0x14EA580 Offset: 0x14EA580 VA: 0x14EA580
	public Vector3 get_position() { }

	// RVA: 0x14EA708 Offset: 0x14EA708 VA: 0x14EA708
	public void set_position(Vector3 value) { }

	// RVA: 0x14EA584 Offset: 0x14EA584 VA: 0x14EA584
	public Vector3 get_value() { }

	// RVA: 0x14EA70C Offset: 0x14EA70C VA: 0x14EA70C
	public void set_value(Vector3 value) { }

	// RVA: 0x14EAB0C Offset: 0x14EAB0C VA: 0x14EAB0C
	private void Awake() { }

	// RVA: 0x14EABA0 Offset: 0x14EABA0 VA: 0x14EABA0 Slot: 5
	protected override void OnUpdate(float factor, bool isFinished) { }

	// RVA: 0x14EABD8 Offset: 0x14EABD8 VA: 0x14EABD8
	public static TweenScrollView Begin(GameObject go, float duration, Vector3 from, Vector3 pos) { }

	[ContextMenu("Set 'From' to current value")]
	// RVA: 0x14EACB4 Offset: 0x14EACB4 VA: 0x14EACB4 Slot: 6
	public override void SetStartToCurrentValue() { }

	[ContextMenu("Set 'To' to current value")]
	// RVA: 0x14EACDC Offset: 0x14EACDC VA: 0x14EACDC Slot: 7
	public override void SetEndToCurrentValue() { }

	[ContextMenu("Assume value of 'From'")]
	// RVA: 0x14EAD04 Offset: 0x14EAD04 VA: 0x14EAD04
	private void SetCurrentValueToStart() { }

	[ContextMenu("Assume value of 'To'")]
	// RVA: 0x14EAD10 Offset: 0x14EAD10 VA: 0x14EAD10
	private void SetCurrentValueToEnd() { }

	// RVA: 0x14EAD1C Offset: 0x14EAD1C VA: 0x14EAD1C
	public void .ctor() { }
}
