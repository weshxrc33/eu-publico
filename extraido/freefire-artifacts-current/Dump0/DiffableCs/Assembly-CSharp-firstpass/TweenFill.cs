// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Tween/Tween Fill")]
[RequireComponent]
public class TweenFill : UITweener // TypeDefIndex: 41679
{

	// Fields
	[Range(0, 1)]
	public float from; // 0x88
	[Range(0, 1)]
	public float to; // 0x8C
	private bool mCached; // 0x90
	private UIBasicSprite mSprite; // 0x98

	// Properties
	public float value { get; set; }

	// Methods

	// RVA: 0x14E5618 Offset: 0x14E5618 VA: 0x14E5618
	private void Cache() { }

	// RVA: 0x14E5684 Offset: 0x14E5684 VA: 0x14E5684
	public float get_value() { }

	// RVA: 0x14E57A8 Offset: 0x14E57A8 VA: 0x14E57A8
	public void set_value(float value) { }

	// RVA: 0x14E58D8 Offset: 0x14E58D8 VA: 0x14E58D8 Slot: 5
	protected override void OnUpdate(float factor, bool isFinished) { }

	// RVA: 0x14E5904 Offset: 0x14E5904 VA: 0x14E5904
	public static TweenFill Begin(GameObject go, float duration, float fill) { }

	// RVA: 0x14E59B4 Offset: 0x14E59B4 VA: 0x14E59B4 Slot: 6
	public override void SetStartToCurrentValue() { }

	// RVA: 0x14E59D8 Offset: 0x14E59D8 VA: 0x14E59D8 Slot: 7
	public override void SetEndToCurrentValue() { }

	// RVA: 0x14E59FC Offset: 0x14E59FC VA: 0x14E59FC
	public void .ctor() { }
}
