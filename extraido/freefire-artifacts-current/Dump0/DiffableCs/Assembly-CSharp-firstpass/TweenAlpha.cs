// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Tween/Tween Alpha")]
public class TweenAlpha : UITweener // TypeDefIndex: 41677
{

	// Fields
	[Range(0, 1)]
	public float from; // 0x88
	[Range(0, 1)]
	public float to; // 0x8C
	private bool mCached; // 0x90
	private UIRect mRect; // 0x98
	private Material mMat; // 0xA0
	private SpriteRenderer mSr; // 0xA8

	// Properties
	[Obsolete("Use 'value' instead")]
	public float alpha { get; set; }
	public float value { get; set; }

	// Methods

	// RVA: 0x14E410C Offset: 0x14E410C VA: 0x14E410C
	public float get_alpha() { }

	// RVA: 0x14E42C0 Offset: 0x14E42C0 VA: 0x14E42C0
	public void set_alpha(float value) { }

	// RVA: 0x14E44A0 Offset: 0x14E44A0 VA: 0x14E44A0
	private void Cache() { }

	// RVA: 0x14E4110 Offset: 0x14E4110 VA: 0x14E4110
	public float get_value() { }

	// RVA: 0x14E42C4 Offset: 0x14E42C4 VA: 0x14E42C4
	public void set_value(float value) { }

	// RVA: 0x14E46F0 Offset: 0x14E46F0 VA: 0x14E46F0 Slot: 5
	protected override void OnUpdate(float factor, bool isFinished) { }

	// RVA: 0x14E471C Offset: 0x14E471C VA: 0x14E471C
	public static TweenAlpha Begin(GameObject go, float duration, float alpha) { }

	// RVA: 0x14E4B68 Offset: 0x14E4B68 VA: 0x14E4B68 Slot: 6
	public override void SetStartToCurrentValue() { }

	// RVA: 0x14E4B8C Offset: 0x14E4B8C VA: 0x14E4B8C Slot: 7
	public override void SetEndToCurrentValue() { }

	// RVA: 0x14E4BB0 Offset: 0x14E4BB0 VA: 0x14E4BB0
	public void .ctor() { }
}
