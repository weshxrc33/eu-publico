// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Tween/Tween Volume")]
[RequireComponent]
public class TweenVolume : UITweener // TypeDefIndex: 41694
{

	// Fields
	[Range(0, 1)]
	public float from; // 0x88
	[Range(0, 1)]
	public float to; // 0x8C
	private AudioSource mSource; // 0x90

	// Properties
	public AudioSource audioSource { get; }
	[Obsolete("Use 'value' instead")]
	public float volume { get; set; }
	public float value { get; set; }

	// Methods

	// RVA: 0x14EB230 Offset: 0x14EB230 VA: 0x14EB230
	public AudioSource get_audioSource() { }

	// RVA: 0x14EB400 Offset: 0x14EB400 VA: 0x14EB400
	public float get_volume() { }

	// RVA: 0x14EB590 Offset: 0x14EB590 VA: 0x14EB590
	public void set_volume(float value) { }

	// RVA: 0x14EB4C8 Offset: 0x14EB4C8 VA: 0x14EB4C8
	public float get_value() { }

	// RVA: 0x14EB668 Offset: 0x14EB668 VA: 0x14EB668
	public void set_value(float value) { }

	// RVA: 0x14EB740 Offset: 0x14EB740 VA: 0x14EB740 Slot: 5
	protected override void OnUpdate(float factor, bool isFinished) { }

	// RVA: 0x14EB858 Offset: 0x14EB858 VA: 0x14EB858
	public static TweenVolume Begin(GameObject go, float duration, float targetVolume) { }

	// RVA: 0x14EB9C8 Offset: 0x14EB9C8 VA: 0x14EB9C8 Slot: 6
	public override void SetStartToCurrentValue() { }

	// RVA: 0x14EBAA0 Offset: 0x14EBAA0 VA: 0x14EBAA0 Slot: 7
	public override void SetEndToCurrentValue() { }

	// RVA: 0x14EBB78 Offset: 0x14EBB78 VA: 0x14EBB78
	public void .ctor() { }
}
