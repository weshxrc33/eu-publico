// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[RequireComponent]
[AddComponentMenu("NGUI/Tween/Tween Field of View")]
public class TweenFOV : UITweener // TypeDefIndex: 41680
{

	// Fields
	public float from; // 0x88
	public float to; // 0x8C
	private Camera mCam; // 0x90

	// Properties
	public Camera cachedCamera { get; }
	[Obsolete("Use 'value' instead")]
	public float fov { get; set; }
	public float value { get; set; }

	// Methods

	// RVA: 0x14E5A08 Offset: 0x14E5A08 VA: 0x14E5A08
	public Camera get_cachedCamera() { }

	// RVA: 0x14E5AF0 Offset: 0x14E5AF0 VA: 0x14E5AF0
	public float get_fov() { }

	// RVA: 0x14E5B30 Offset: 0x14E5B30 VA: 0x14E5B30
	public void set_fov(float value) { }

	// RVA: 0x14E5B10 Offset: 0x14E5B10 VA: 0x14E5B10
	public float get_value() { }

	// RVA: 0x14E5B60 Offset: 0x14E5B60 VA: 0x14E5B60
	public void set_value(float value) { }

	// RVA: 0x14E5B90 Offset: 0x14E5B90 VA: 0x14E5B90 Slot: 5
	protected override void OnUpdate(float factor, bool isFinished) { }

	// RVA: 0x14E5BDC Offset: 0x14E5BDC VA: 0x14E5BDC
	public static TweenFOV Begin(GameObject go, float duration, float to) { }

	[ContextMenu("Set 'From' to current value")]
	// RVA: 0x14E5C98 Offset: 0x14E5C98 VA: 0x14E5C98 Slot: 6
	public override void SetStartToCurrentValue() { }

	[ContextMenu("Set 'To' to current value")]
	// RVA: 0x14E5CCC Offset: 0x14E5CCC VA: 0x14E5CCC Slot: 7
	public override void SetEndToCurrentValue() { }

	[ContextMenu("Assume value of 'From'")]
	// RVA: 0x14E5D00 Offset: 0x14E5D00 VA: 0x14E5D00
	private void SetCurrentValueToStart() { }

	[ContextMenu("Assume value of 'To'")]
	// RVA: 0x14E5D30 Offset: 0x14E5D30 VA: 0x14E5D30
	private void SetCurrentValueToEnd() { }

	// RVA: 0x14E5D60 Offset: 0x14E5D60 VA: 0x14E5D60
	public void .ctor() { }
}
