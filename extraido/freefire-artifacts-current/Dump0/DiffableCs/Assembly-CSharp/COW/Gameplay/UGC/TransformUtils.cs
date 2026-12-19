// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
[Extension]
public static class TransformUtils // TypeDefIndex: 33420
{

	// Methods

	// RVA: 0x593EBF8 Offset: 0x593EBF8 VA: 0x593EBF8
	public static Bounds CaculateTargetBounds(List<Transform> targetTransformList) { }

	[Extension]
	// RVA: 0x593F2CC Offset: 0x593F2CC VA: 0x593F2CC
	public static void GetBoundsAll(Transform transform, ref Bounds currentTotalBounds) { }

	// RVA: 0x593EE00 Offset: 0x593EE00 VA: 0x593EE00
	public static float CaculateOrthographicSize(Bounds targetBounds, float aspectRatio, Matrix4x4 worldToCamera, Vector2Int index) { }

	// RVA: 0x593E9F8 Offset: 0x593E9F8 VA: 0x593E9F8
	public static Vector3 CalculateAverageTransformPosition(List<Transform> transforms) { }
}
