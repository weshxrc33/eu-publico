// Dll : Assembly-CSharp.dll
// Namespace: UMA
public class UMAMeshDataForBuild : UMAMeshData // TypeDefIndex: 1159
{

	// Fields
	public List<int> boneNameHashesList; // 0x178
	public List<Matrix4x4> bindPosesList; // 0x180
	private static int[] s_EmptyTris; // 0x0
	private static Vector3[] s_EmptyVerts; // 0x8
	private static Vector2[] s_WarmupVect2; // 0x10
	private static Vector3[] s_WarmupVect3; // 0x18
	private static Vector4[] s_WarmupVect4; // 0x20
	private static Color32[] s_WamupColor32; // 0x28
	private static BoneWeight[] s_WarmupBoneWeight; // 0x30
	private static BoneWeight2[] s_WarmupBoneWeight2; // 0x38

	// Methods

	// RVA: 0x1ACA878 Offset: 0x1ACA878 VA: 0x1ACA878
	public void ApplyDataToUnityMesh(SkinnedMeshRenderer renderer, UMASkeleton skeleton, List<Vector3> verticesList, List<Vector4> tangentsList, List<Vector3> normalsList, List<Vector2> uvList, List<Vector2> uv2List, List<Color32> vertColorList, bool isBone2) { }

	// RVA: 0x1ACB2F4 Offset: 0x1ACB2F4 VA: 0x1ACB2F4
	public void ApplySharedMesh(UMAData umaData) { }

	// RVA: 0x1ACB1D0 Offset: 0x1ACB1D0 VA: 0x1ACB1D0
	public void CreateTransforms(UMASkeleton skeleton) { }

	// RVA: 0x1ACB2E8 Offset: 0x1ACB2E8 VA: 0x1ACB2E8
	private bool OwnSharedBuffers() { }

	// RVA: 0x1ACB2F0 Offset: 0x1ACB2F0 VA: 0x1ACB2F0
	private void ApplySharedBuffers(Mesh mesh) { }

	// RVA: 0x1ACB470 Offset: 0x1ACB470 VA: 0x1ACB470
	public bool ClaimSharedBuffers() { }

	// RVA: 0x1ACB478 Offset: 0x1ACB478 VA: 0x1ACB478
	public void ReleaseSharedBuffers() { }

	// RVA: 0x1ACB47C Offset: 0x1ACB47C VA: 0x1ACB47C
	public void ApplyBonesAndBindPosesNative(Mesh mesh, SkinnedMeshRenderer renderer, UMASkeleton skeleton, bool isBone2) { }

	// RVA: 0x1ACB6E4 Offset: 0x1ACB6E4 VA: 0x1ACB6E4
	public void .ctor() { }

	// RVA: 0x1ACB748 Offset: 0x1ACB748 VA: 0x1ACB748
	private static void .cctor() { }
}
