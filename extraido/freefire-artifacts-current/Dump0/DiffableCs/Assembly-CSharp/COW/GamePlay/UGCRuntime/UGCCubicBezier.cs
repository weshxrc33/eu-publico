// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCCubicBezier : IUGCTweenCurve // TypeDefIndex: 38230
{

	// Fields
	public const int SAMPLE_RESOLUTION = 50;
	public float x1; // 0x10
	public float y1; // 0x14
	public float x2; // 0x18
	public float y2; // 0x1C
	public bool presampled; // 0x20
	public List<Vector2> clips; // 0x28

	// Methods

	// RVA: 0x6EE6640 Offset: 0x6EE6640 VA: 0x6EE6640 Slot: 4
	public float Sample(float x) { }

	// RVA: 0x6EE69A8 Offset: 0x6EE69A8 VA: 0x6EE69A8
	public void Clear() { }

	// RVA: 0x6EE67D4 Offset: 0x6EE67D4 VA: 0x6EE67D4
	private void presample() { }

	// RVA: 0x6EE6A08 Offset: 0x6EE6A08 VA: 0x6EE6A08
	private Vector2 internalSample(float t) { }

	// RVA: 0x6EE6B48 Offset: 0x6EE6B48 VA: 0x6EE6B48
	public void .ctor() { }
}
