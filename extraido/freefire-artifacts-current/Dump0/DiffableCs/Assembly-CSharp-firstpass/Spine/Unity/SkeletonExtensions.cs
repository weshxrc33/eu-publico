// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
[Extension]
public static class SkeletonExtensions // TypeDefIndex: 42017
{

	// Fields
	private const float ByteToFloat = 0.003921569;

	// Methods

	[Extension]
	// RVA: 0x145ADF8 Offset: 0x145ADF8 VA: 0x145ADF8
	public static Color GetColor(Skeleton s) { }

	[Extension]
	// RVA: 0x145AE14 Offset: 0x145AE14 VA: 0x145AE14
	public static Color GetColor(RegionAttachment a) { }

	[Extension]
	// RVA: 0x145AE30 Offset: 0x145AE30 VA: 0x145AE30
	public static Color GetColor(MeshAttachment a) { }

	[Extension]
	// RVA: 0x145AE4C Offset: 0x145AE4C VA: 0x145AE4C
	public static Color GetColor(Slot s) { }

	[Extension]
	// RVA: 0x145AE68 Offset: 0x145AE68 VA: 0x145AE68
	public static Color GetColorTintBlack(Slot s) { }

	[Extension]
	// RVA: 0x145AE88 Offset: 0x145AE88 VA: 0x145AE88
	public static void SetColor(Skeleton skeleton, Color color) { }

	[Extension]
	// RVA: 0x145AEEC Offset: 0x145AEEC VA: 0x145AEEC
	public static void SetColor(Skeleton skeleton, Color32 color) { }

	[Extension]
	// RVA: 0x145AF9C Offset: 0x145AF9C VA: 0x145AF9C
	public static void SetColor(Slot slot, Color color) { }

	[Extension]
	// RVA: 0x145AFB8 Offset: 0x145AFB8 VA: 0x145AFB8
	public static void SetColor(Slot slot, Color32 color) { }

	[Extension]
	// RVA: 0x145B018 Offset: 0x145B018 VA: 0x145B018
	public static void SetColor(RegionAttachment attachment, Color color) { }

	[Extension]
	// RVA: 0x145B034 Offset: 0x145B034 VA: 0x145B034
	public static void SetColor(RegionAttachment attachment, Color32 color) { }

	[Extension]
	// RVA: 0x145B094 Offset: 0x145B094 VA: 0x145B094
	public static void SetColor(MeshAttachment attachment, Color color) { }

	[Extension]
	// RVA: 0x145B0B0 Offset: 0x145B0B0 VA: 0x145B0B0
	public static void SetColor(MeshAttachment attachment, Color32 color) { }

	[Extension]
	// RVA: 0x145B110 Offset: 0x145B110 VA: 0x145B110
	public static void SetLocalScale(Skeleton skeleton, Vector2 scale) { }

	[Extension]
	// RVA: 0x145B128 Offset: 0x145B128 VA: 0x145B128
	public static Matrix4x4 GetMatrix4x4(Bone bone) { }

	[Extension]
	// RVA: 0x145B16C Offset: 0x145B16C VA: 0x145B16C
	public static void SetLocalPosition(Bone bone, Vector2 position) { }

	[Extension]
	// RVA: 0x145B184 Offset: 0x145B184 VA: 0x145B184
	public static void SetLocalPosition(Bone bone, Vector3 position) { }

	[Extension]
	// RVA: 0x145B19C Offset: 0x145B19C VA: 0x145B19C
	public static Vector2 GetLocalPosition(Bone bone) { }

	[Extension]
	// RVA: 0x145B1B4 Offset: 0x145B1B4 VA: 0x145B1B4
	public static Vector2 GetSkeletonSpacePosition(Bone bone) { }

	[Extension]
	// RVA: 0x145B1D0 Offset: 0x145B1D0 VA: 0x145B1D0
	public static Vector2 GetSkeletonSpacePosition(Bone bone, Vector2 boneLocal) { }

	[Extension]
	// RVA: 0x145B20C Offset: 0x145B20C VA: 0x145B20C
	public static Vector3 GetWorldPosition(Bone bone, Transform spineGameObjectTransform) { }

	[Extension]
	// RVA: 0x145B23C Offset: 0x145B23C VA: 0x145B23C
	public static Vector3 GetWorldPosition(Bone bone, Transform spineGameObjectTransform, float positionScale) { }

	[Extension]
	// RVA: 0x145B274 Offset: 0x145B274 VA: 0x145B274
	public static Quaternion GetQuaternion(Bone bone) { }

	[Extension]
	// RVA: 0x145B2B4 Offset: 0x145B2B4 VA: 0x145B2B4
	public static Quaternion GetLocalQuaternion(Bone bone) { }

	[Extension]
	// RVA: 0x145B2FC Offset: 0x145B2FC VA: 0x145B2FC
	public static Vector2 GetLocalScale(Skeleton skeleton) { }

	[Extension]
	// RVA: 0x145B330 Offset: 0x145B330 VA: 0x145B330
	public static void GetWorldToLocalMatrix(Bone bone, out float ia, out float ib, out float ic, out float id) { }

	[Extension]
	// RVA: 0x145B380 Offset: 0x145B380 VA: 0x145B380
	public static Vector2 WorldToLocal(Bone bone, Vector2 worldPosition) { }

	[Extension]
	// RVA: 0x145B3BC Offset: 0x145B3BC VA: 0x145B3BC
	public static Vector2 SetPositionSkeletonSpace(Bone bone, Vector2 skeletonSpacePosition) { }

	[Extension]
	// RVA: 0x145B410 Offset: 0x145B410 VA: 0x145B410
	public static Material GetMaterial(Attachment a) { }

	[Extension]
	// RVA: 0x145B584 Offset: 0x145B584 VA: 0x145B584
	public static Vector2[] GetLocalVertices(VertexAttachment va, Slot slot, Vector2[] buffer) { }

	[Extension]
	// RVA: 0x145B898 Offset: 0x145B898 VA: 0x145B898
	public static Vector2[] GetWorldVertices(VertexAttachment a, Slot slot, Vector2[] buffer) { }

	[Extension]
	// RVA: 0x145BA64 Offset: 0x145BA64 VA: 0x145BA64
	public static Vector3 GetWorldPosition(PointAttachment attachment, Slot slot, Transform spineGameObjectTransform) { }

	[Extension]
	// RVA: 0x145BACC Offset: 0x145BACC VA: 0x145BACC
	public static Vector3 GetWorldPosition(PointAttachment attachment, Bone bone, Transform spineGameObjectTransform) { }
}
