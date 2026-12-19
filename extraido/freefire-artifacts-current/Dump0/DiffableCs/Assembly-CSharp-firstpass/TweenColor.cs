// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Tween/Tween Color")]
public class TweenColor : UITweener // TypeDefIndex: 41678
{

	// Fields
	public Color from; // 0x88
	public Color to; // 0x98
	private bool mCached; // 0xA8
	private UIWidget mWidget; // 0xB0
	private Material mMat; // 0xB8
	private Light mLight; // 0xC0
	private SpriteRenderer mSr; // 0xC8

	// Properties
	[Obsolete("Use 'value' instead")]
	public Color color { get; set; }
	public Color value { get; set; }

	// Methods

	// RVA: 0x14E4D90 Offset: 0x14E4D90 VA: 0x14E4D90
	private void Cache() { }

	// RVA: 0x14E5004 Offset: 0x14E5004 VA: 0x14E5004
	public Color get_color() { }

	// RVA: 0x14E51FC Offset: 0x14E51FC VA: 0x14E51FC
	public void set_color(Color value) { }

	// RVA: 0x14E5008 Offset: 0x14E5008 VA: 0x14E5008
	public Color get_value() { }

	// RVA: 0x14E5200 Offset: 0x14E5200 VA: 0x14E5200
	public void set_value(Color value) { }

	// RVA: 0x14E548C Offset: 0x14E548C VA: 0x14E548C Slot: 5
	protected override void OnUpdate(float factor, bool isFinished) { }

	// RVA: 0x14E54C8 Offset: 0x14E54C8 VA: 0x14E54C8
	public static TweenColor Begin(GameObject go, float duration, Color color) { }

	[ContextMenu("Set 'From' to current value")]
	// RVA: 0x14E55A0 Offset: 0x14E55A0 VA: 0x14E55A0 Slot: 6
	public override void SetStartToCurrentValue() { }

	[ContextMenu("Set 'To' to current value")]
	// RVA: 0x14E55C8 Offset: 0x14E55C8 VA: 0x14E55C8 Slot: 7
	public override void SetEndToCurrentValue() { }

	[ContextMenu("Assume value of 'From'")]
	// RVA: 0x14E55F0 Offset: 0x14E55F0 VA: 0x14E55F0
	private void SetCurrentValueToStart() { }

	[ContextMenu("Assume value of 'To'")]
	// RVA: 0x14E55FC Offset: 0x14E55FC VA: 0x14E55FC
	private void SetCurrentValueToEnd() { }

	// RVA: 0x14E5608 Offset: 0x14E5608 VA: 0x14E5608
	public void .ctor() { }
}
