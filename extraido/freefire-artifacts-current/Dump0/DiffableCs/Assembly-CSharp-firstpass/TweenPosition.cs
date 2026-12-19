// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Tween/Tween Position")]
public class TweenPosition : UITweener // TypeDefIndex: 41685
{

	// Fields
	public Vector3 from; // 0x88
	public Vector3 to; // 0x94
	[HideInInspector]
	public bool worldSpace; // 0xA0
	public bool ignoreAnchors; // 0xA1
	private Transform mTrans; // 0xA8
	private UIRect mRect; // 0xB0

	// Properties
	public Transform cachedTransform { get; }
	[Obsolete("Use 'value' instead")]
	public Vector3 position { get; set; }
	public Vector3 value { get; set; }

	// Methods

	// RVA: 0x14E6D6C Offset: 0x14E6D6C VA: 0x14E6D6C
	public Transform get_cachedTransform() { }

	// RVA: 0x14E6E40 Offset: 0x14E6E40 VA: 0x14E6E40
	public Vector3 get_position() { }

	// RVA: 0x14E6FC8 Offset: 0x14E6FC8 VA: 0x14E6FC8
	public void set_position(Vector3 value) { }

	// RVA: 0x14E6E44 Offset: 0x14E6E44 VA: 0x14E6E44
	public Vector3 get_value() { }

	// RVA: 0x14E6FCC Offset: 0x14E6FCC VA: 0x14E6FCC
	public void set_value(Vector3 value) { }

	// RVA: 0x14E72F0 Offset: 0x14E72F0 VA: 0x14E72F0
	private void Awake() { }

	// RVA: 0x14E7354 Offset: 0x14E7354 VA: 0x14E7354 Slot: 5
	protected override void OnUpdate(float factor, bool isFinished) { }

	// RVA: 0x14E738C Offset: 0x14E738C VA: 0x14E738C
	public static TweenPosition Begin(GameObject go, float duration, Vector3 pos) { }

	// RVA: 0x14E7454 Offset: 0x14E7454 VA: 0x14E7454
	public static TweenPosition Begin(GameObject go, float duration, Vector3 from, Vector3 pos) { }

	// RVA: 0x14E7530 Offset: 0x14E7530 VA: 0x14E7530
	public static TweenPosition Begin(GameObject go, float duration, Vector3 pos, bool worldSpace) { }

	[ContextMenu("Set 'From' to current value")]
	// RVA: 0x14E7600 Offset: 0x14E7600 VA: 0x14E7600 Slot: 6
	public override void SetStartToCurrentValue() { }

	[ContextMenu("Set 'To' to current value")]
	// RVA: 0x14E7628 Offset: 0x14E7628 VA: 0x14E7628 Slot: 7
	public override void SetEndToCurrentValue() { }

	[ContextMenu("Assume value of 'From'")]
	// RVA: 0x14E7650 Offset: 0x14E7650 VA: 0x14E7650
	public void SetCurrentValueToStart() { }

	[ContextMenu("Assume value of 'To'")]
	// RVA: 0x14E765C Offset: 0x14E765C VA: 0x14E765C
	public void SetCurrentValueToEnd() { }

	// RVA: 0x14E7668 Offset: 0x14E7668 VA: 0x14E7668
	public void .ctor() { }
}
