// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Tween/Tween Label Effect Color")]
public class TweenLabelEffectColor : UITweener // TypeDefIndex: 41682
{

	// Fields
	public Color from; // 0x88
	public Color to; // 0x98
	private bool mCached; // 0xA8
	private UILabel mLabel; // 0xB0

	// Properties
	public Color value { get; set; }

	// Methods

	// RVA: 0x14E6318 Offset: 0x14E6318 VA: 0x14E6318
	private void Cache() { }

	// RVA: 0x14E6418 Offset: 0x14E6418 VA: 0x14E6418
	public Color get_value() { }

	// RVA: 0x14E650C Offset: 0x14E650C VA: 0x14E650C
	public void set_value(Color value) { }

	// RVA: 0x14E661C Offset: 0x14E661C VA: 0x14E661C Slot: 5
	protected override void OnUpdate(float factor, bool isFinished) { }

	// RVA: 0x14E6658 Offset: 0x14E6658 VA: 0x14E6658
	public static TweenLabelEffectColor Begin(GameObject go, float duration, Color color) { }

	[ContextMenu("Set 'From' to current value")]
	// RVA: 0x14E6730 Offset: 0x14E6730 VA: 0x14E6730 Slot: 6
	public override void SetStartToCurrentValue() { }

	[ContextMenu("Set 'To' to current value")]
	// RVA: 0x14E6758 Offset: 0x14E6758 VA: 0x14E6758 Slot: 7
	public override void SetEndToCurrentValue() { }

	[ContextMenu("Assume value of 'From'")]
	// RVA: 0x14E6780 Offset: 0x14E6780 VA: 0x14E6780
	private void SetCurrentValueToStart() { }

	[ContextMenu("Assume value of 'To'")]
	// RVA: 0x14E678C Offset: 0x14E678C VA: 0x14E678C
	private void SetCurrentValueToEnd() { }

	// RVA: 0x14E6798 Offset: 0x14E6798 VA: 0x14E6798
	public void .ctor() { }
}
