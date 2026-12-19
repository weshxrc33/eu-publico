// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCCubicBezierV2 : IUGCTweenCurve // TypeDefIndex: 38222
{

	// Fields
	public const int SAMPLE_RESOLUTION = 100;
	public const float WEIGHTED_INV_RATIO = 3;
	public const float WEIGHTED_RATIO = 0.33333334;
	private List<float> m_floats; // 0x10
	private List<Vector2> m_clips; // 0x18

	// Methods

	// RVA: 0x6EDD750 Offset: 0x6EDD750 VA: 0x6EDD750 Slot: 4
	public float Sample(float x) { }

	// RVA: 0x6EDDA68 Offset: 0x6EDDA68 VA: 0x6EDDA68
	private float CalculateSample(float x) { }

	// RVA: 0x6EDD814 Offset: 0x6EDD814 VA: 0x6EDD814
	private float SampleFromCache(float x) { }

	// RVA: 0x6EDE2E4 Offset: 0x6EDE2E4 VA: 0x6EDE2E4
	public void Clear() { }

	// RVA: 0x6EDE394 Offset: 0x6EDE394 VA: 0x6EDE394
	public void AddPoint(float value) { }

	// RVA: 0x6EDDD80 Offset: 0x6EDDD80 VA: 0x6EDDD80
	private List<BezierSegment> BuildSegments(ref float distance) { }

	// RVA: 0x6EDE874 Offset: 0x6EDE874 VA: 0x6EDE874
	public void PreSample() { }

	// RVA: 0x6EDE4A8 Offset: 0x6EDE4A8 VA: 0x6EDE4A8
	private List<BezierSegment> GetAnchorAndControlPoints(List<UGCCubicBezierV2.CurveKeyFrame> keyFrames, ref float distance) { }

	// RVA: 0x6EDECE4 Offset: 0x6EDECE4 VA: 0x6EDECE4
	public Vector2 GetTangLength(Vector2 p1, Vector2 p2) { }

	// RVA: 0x6EDE9B0 Offset: 0x6EDE9B0 VA: 0x6EDE9B0
	public void GetControlPoints(Vector2 p1, Vector2 p2, float tangOut, float tangIn, out Vector2 c1, out Vector2 c2, float tangWeightOut = 0.33333334, float tangWeightIn = 0.33333334) { }

	// RVA: 0x6EDEDB4 Offset: 0x6EDEDB4 VA: 0x6EDEDB4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class CurveKeyFrame // TypeDefIndex: 38221
{

	// Fields
	public const int FILED_COUNT = 7;
	public float time; // 0x10
	public float value; // 0x14
	public float inTangent; // 0x18
	public float outTangent; // 0x1C
	public int weightedMode; // 0x20
	public float inWeight; // 0x24
	public float outWeight; // 0x28

	// Methods

	// RVA: 0x6EDE4A0 Offset: 0x6EDE4A0 VA: 0x6EDE4A0
	public void .ctor() { }
}
