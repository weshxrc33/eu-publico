// Dll : Assembly-CSharp.dll
// Namespace: RuntimeGizmos
public static class Geometry // TypeDefIndex: 1254
{

	// Methods

	// RVA: 0x1DC6310 Offset: 0x1DC6310 VA: 0x1DC6310
	public static float LinePlaneDistance(Vector3 linePoint, Vector3 lineVec, Vector3 planePoint, Vector3 planeNormal) { }

	// RVA: 0x1DC6364 Offset: 0x1DC6364 VA: 0x1DC6364
	public static Vector3 LinePlaneIntersect(Vector3 linePoint, Vector3 lineVec, Vector3 planePoint, Vector3 planeNormal) { }

	// RVA: 0x1DC6430 Offset: 0x1DC6430 VA: 0x1DC6430
	public static IntersectPoints ClosestPointsOnTwoLines(Vector3 point1, Vector3 point1Direction, Vector3 point2, Vector3 point2Direction) { }

	// RVA: 0x1DC6670 Offset: 0x1DC6670 VA: 0x1DC6670
	public static IntersectPoints ClosestPointsOnSegmentToLine(Vector3 segment0, Vector3 segment1, Vector3 linePoint, Vector3 lineDirection) { }

	// RVA: 0x1DC67A0 Offset: 0x1DC67A0 VA: 0x1DC67A0
	public static Vector3 ClampToSegment(Vector3 point, Vector3 linePoint1, Vector3 linePoint2) { }
}
