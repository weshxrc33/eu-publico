// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Tween/Tween Rotation")]
public class TweenRotation : UITweener // TypeDefIndex: 41689
{

	// Fields
	public Vector3 from; // 0x88
	public Vector3 to; // 0x94
	public bool quaternionLerp; // 0xA0
	private Transform mTrans; // 0xA8

	// Properties
	public Transform cachedTransform { get; }
	[Obsolete("Use 'value' instead")]
	public Quaternion rotation { get; set; }
	public Quaternion value { get; set; }

	// Methods

	// RVA: 0x14E96DC Offset: 0x14E96DC VA: 0x14E96DC
	public Transform get_cachedTransform() { }

	// RVA: 0x14E97B0 Offset: 0x14E97B0 VA: 0x14E97B0
	public Quaternion get_rotation() { }

	// RVA: 0x14E9888 Offset: 0x14E9888 VA: 0x14E9888
	public void set_rotation(Quaternion value) { }

	// RVA: 0x14E97B4 Offset: 0x14E97B4 VA: 0x14E97B4
	public Quaternion get_value() { }

	// RVA: 0x14E988C Offset: 0x14E988C VA: 0x14E988C
	public void set_value(Quaternion value) { }

	// RVA: 0x14E9990 Offset: 0x14E9990 VA: 0x14E9990 Slot: 5
	protected override void OnUpdate(float factor, bool isFinished) { }

	// RVA: 0x14E9AD0 Offset: 0x14E9AD0 VA: 0x14E9AD0
	public static TweenRotation Begin(GameObject go, float duration, Quaternion rot) { }

	[ContextMenu("Set 'From' to current value")]
	// RVA: 0x14E9BFC Offset: 0x14E9BFC VA: 0x14E9BFC Slot: 6
	public override void SetStartToCurrentValue() { }

	[ContextMenu("Set 'To' to current value")]
	// RVA: 0x14E9C4C Offset: 0x14E9C4C VA: 0x14E9C4C Slot: 7
	public override void SetEndToCurrentValue() { }

	[ContextMenu("Assume value of 'From'")]
	// RVA: 0x14E9C9C Offset: 0x14E9C9C VA: 0x14E9C9C
	private void SetCurrentValueToStart() { }

	[ContextMenu("Assume value of 'To'")]
	// RVA: 0x14E9CE8 Offset: 0x14E9CE8 VA: 0x14E9CE8
	private void SetCurrentValueToEnd() { }

	// RVA: 0x14E9D34 Offset: 0x14E9D34 VA: 0x14E9D34
	public void .ctor() { }
}
