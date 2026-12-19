// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine.Utility
public static class SplineHelpers // TypeDefIndex: 1518
{

	// Methods

	// RVA: 0x21004D0 Offset: 0x21004D0 VA: 0x21004D0
	public static Vector3 Lerp3(float t, Vector3 p0, Vector3 p1) { }

	// RVA: 0x2100514 Offset: 0x2100514 VA: 0x2100514
	public static Vector3 Bezier3(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3) { }

	// RVA: 0x21005BC Offset: 0x21005BC VA: 0x21005BC
	public static Vector3 BezierTangent3(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3) { }

	// RVA: 0x21006B8 Offset: 0x21006B8 VA: 0x21006B8
	public static float Bezier1(float t, float p0, float p1, float p2, float p3) { }

	// RVA: 0x210071C Offset: 0x210071C VA: 0x210071C
	public static void ComputeSmoothControlPoints(ref Vector4[] knot, ref Vector4[] ctrl1, ref Vector4[] ctrl2) { }

	// RVA: 0x2101048 Offset: 0x2101048 VA: 0x2101048
	public static void ComputeSmoothControlPointsLooped(ref Vector4[] knot, ref Vector4[] ctrl1, ref Vector4[] ctrl2) { }
}
