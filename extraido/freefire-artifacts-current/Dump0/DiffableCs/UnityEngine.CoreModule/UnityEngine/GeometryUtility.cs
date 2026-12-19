// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[StaticAccessor("GeometryUtilityScripting")]
[NativeHeader(<HasExplicitThis>k__BackingField = , swigCPtr = , nullReferenceDelegate = , SpawnPointList = , )]
public sealed class GeometryUtility // TypeDefIndex: 42247
{

	// Methods

	// RVA: 0x8D4BFE0 Offset: 0x8D4BFE0 VA: 0x8D4BFE0
	public static Plane[] CalculateFrustumPlanes(Camera camera) { }

	// RVA: 0x8D4C04C Offset: 0x8D4C04C VA: 0x8D4C04C
	public static void CalculateFrustumPlanes(Camera camera, Plane[] planes) { }

	// RVA: 0x8D4C154 Offset: 0x8D4C154 VA: 0x8D4C154
	public static void CalculateFrustumPlanes(Matrix4x4 worldToProjectionMatrix, Plane[] planes) { }

	// RVA: 0x8D4C2CC Offset: 0x8D4C2CC VA: 0x8D4C2CC
	public static bool TestPlanesAABB(Plane[] planes, Bounds bounds) { }

	[NativeName("ExtractPlanes")]
	// RVA: 0x8D4C268 Offset: 0x8D4C268 VA: 0x8D4C268
	private static void Internal_ExtractPlanes([Out] Plane[] planes, Matrix4x4 worldToProjectionMatrix) { }

	// RVA: 0x8D4C330 Offset: 0x8D4C330 VA: 0x8D4C330
	private static bool TestPlanesAABB_Injected(Plane[] planes, ref Bounds bounds) { }

	// RVA: 0x8D4C394 Offset: 0x8D4C394 VA: 0x8D4C394
	private static void Internal_ExtractPlanes_Injected([Out] Plane[] planes, ref Matrix4x4 worldToProjectionMatrix) { }
}
