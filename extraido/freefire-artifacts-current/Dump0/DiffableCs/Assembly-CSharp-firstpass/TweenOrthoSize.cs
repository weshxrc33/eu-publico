// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Tween/Tween Orthographic Size")]
[RequireComponent]
public class TweenOrthoSize : UITweener // TypeDefIndex: 41683
{

	// Fields
	public float from; // 0x88
	public float to; // 0x8C
	private Camera mCam; // 0x90

	// Properties
	public Camera cachedCamera { get; }
	[Obsolete("Use 'value' instead")]
	public float orthoSize { get; set; }
	public float value { get; set; }

	// Methods

	// RVA: 0x14E67AC Offset: 0x14E67AC VA: 0x14E67AC
	public Camera get_cachedCamera() { }

	// RVA: 0x14E6894 Offset: 0x14E6894 VA: 0x14E6894
	public float get_orthoSize() { }

	// RVA: 0x14E68D4 Offset: 0x14E68D4 VA: 0x14E68D4
	public void set_orthoSize(float value) { }

	// RVA: 0x14E68B4 Offset: 0x14E68B4 VA: 0x14E68B4
	public float get_value() { }

	// RVA: 0x14E6904 Offset: 0x14E6904 VA: 0x14E6904
	public void set_value(float value) { }

	// RVA: 0x14E6934 Offset: 0x14E6934 VA: 0x14E6934 Slot: 5
	protected override void OnUpdate(float factor, bool isFinished) { }

	// RVA: 0x14E6980 Offset: 0x14E6980 VA: 0x14E6980
	public static TweenOrthoSize Begin(GameObject go, float duration, float to) { }

	// RVA: 0x14E6A3C Offset: 0x14E6A3C VA: 0x14E6A3C Slot: 6
	public override void SetStartToCurrentValue() { }

	// RVA: 0x14E6A70 Offset: 0x14E6A70 VA: 0x14E6A70 Slot: 7
	public override void SetEndToCurrentValue() { }

	// RVA: 0x14E6AA4 Offset: 0x14E6AA4 VA: 0x14E6AA4
	public void .ctor() { }
}
