// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Tween/Tween Scale")]
public class TweenScale : UITweener // TypeDefIndex: 41690
{

	// Fields
	public Vector3 from; // 0x88
	public Vector3 to; // 0x94
	public bool updateTable; // 0xA0
	private Transform mTrans; // 0xA8
	private UITable mTable; // 0xB0

	// Properties
	public Transform cachedTransform { get; }
	public Vector3 value { get; set; }
	[Obsolete("Use 'value' instead")]
	public Vector3 scale { get; set; }

	// Methods

	// RVA: 0x14E9D38 Offset: 0x14E9D38 VA: 0x14E9D38
	public Transform get_cachedTransform() { }

	// RVA: 0x14E9E0C Offset: 0x14E9E0C VA: 0x14E9E0C
	public Vector3 get_value() { }

	// RVA: 0x14E9EE0 Offset: 0x14E9EE0 VA: 0x14E9EE0
	public void set_value(Vector3 value) { }

	// RVA: 0x14E9FDC Offset: 0x14E9FDC VA: 0x14E9FDC
	public Vector3 get_scale() { }

	// RVA: 0x14E9FE0 Offset: 0x14E9FE0 VA: 0x14E9FE0
	public void set_scale(Vector3 value) { }

	// RVA: 0x14E9FE4 Offset: 0x14E9FE4 VA: 0x14E9FE4 Slot: 5
	protected override void OnUpdate(float factor, bool isFinished) { }

	// RVA: 0x14EA19C Offset: 0x14EA19C VA: 0x14EA19C
	public static TweenScale Begin(GameObject go, float duration, Vector3 scale) { }

	[ContextMenu("Set 'From' to current value")]
	// RVA: 0x14EA264 Offset: 0x14EA264 VA: 0x14EA264 Slot: 6
	public override void SetStartToCurrentValue() { }

	[ContextMenu("Set 'To' to current value")]
	// RVA: 0x14EA28C Offset: 0x14EA28C VA: 0x14EA28C Slot: 7
	public override void SetEndToCurrentValue() { }

	[ContextMenu("Assume value of 'From'")]
	// RVA: 0x14EA2B4 Offset: 0x14EA2B4 VA: 0x14EA2B4
	private void SetCurrentValueToStart() { }

	[ContextMenu("Assume value of 'To'")]
	// RVA: 0x14EA2C0 Offset: 0x14EA2C0 VA: 0x14EA2C0
	private void SetCurrentValueToEnd() { }

	// RVA: 0x14EA2CC Offset: 0x14EA2CC VA: 0x14EA2CC
	public void .ctor() { }
}
