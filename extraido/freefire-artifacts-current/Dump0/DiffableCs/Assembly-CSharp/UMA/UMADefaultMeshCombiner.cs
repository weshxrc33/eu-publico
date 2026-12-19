// Dll : Assembly-CSharp.dll
// Namespace: UMA
public class UMADefaultMeshCombiner : UMAMeshCombiner // TypeDefIndex: 1128
{

	// Fields
	protected List<SkinnedMeshCombiner.CombineInstance> combinedMeshList; // 0x20
	protected List<SkinnedMeshCombiner.CombineInstance> combinedMeshListPool; // 0x28
	protected Material[] combinedMaterialList; // 0x30
	protected const int MaxCacheMatArrayLength = 10;
	protected Material[][] cachedMatArrays; // 0x38
	private int atlasResolution; // 0x40
	public static int MAX_VERT_NUM; // 0x0
	public static int MAX_VERT_NUM_LOWMEM; // 0x4
	private static List<Vector3> verticesList; // 0x8
	private static List<Vector4> tangentsList; // 0x10
	private static List<Vector3> normalsList; // 0x18
	private static List<Vector2> uvList; // 0x20
	private static List<Vector2> uv2List; // 0x28
	private static List<Color32> vertColorList; // 0x30
	private static List<List<int>> trianglesList; // 0x38
	private static BoneWeight[] boneWeightsCache; // 0x40
	private static BoneWeight[] emptyBoneWeights; // 0x48
	private static BoneWeight2[] boneWeights2Cache; // 0x50
	private static BoneWeight2[] emptyBoneWeights2; // 0x58
	private string useSpecialUVShaderName; // 0x48
	private string noTangentShaderName; // 0x50
	public static bool OptGc; // 0x60
	private static UMAMeshDataForBuild s_SharedUMAMeshData; // 0x68

	// Methods

	// RVA: 0x19B6A70 Offset: 0x19B6A70 VA: 0x19B6A70
	public void Start() { }

	// RVA: 0x19B749C Offset: 0x19B749C VA: 0x19B749C
	private void OnDestroy() { }

	// RVA: 0x19B734C Offset: 0x19B734C VA: 0x19B734C
	public static int GetMaxTriangleNum() { }

	// RVA: 0x19B75E0 Offset: 0x19B75E0 VA: 0x19B75E0
	protected void EnsureUMADataSetup(UMAData umaData) { }

	// RVA: 0x19B7D40 Offset: 0x19B7D40 VA: 0x19B7D40 Slot: 4
	public override void UpdateUMAMesh(bool updatedAtlas, UMAData umaData, int atlasResolution) { }

	// RVA: 0x19B97FC Offset: 0x19B97FC VA: 0x19B97FC
	private void GenerateMeshLegacy(bool updatedAtlas, UMAData umaData, UMAMeshDataForBuild umaMesh) { }

	// RVA: 0x19B99D8 Offset: 0x19B99D8 VA: 0x19B99D8
	private void HandleSkipOrShared(UMAData umaData, UMAMeshDataForBuild umaMesh, bool sharedMeshExist, bool useNativePath) { }

	// RVA: 0x19B8998 Offset: 0x19B8998 VA: 0x19B8998
	protected void BuildCombineInstances(UMAData umaData) { }

	// RVA: 0x19B9D8C Offset: 0x19B9D8C VA: 0x19B9D8C
	protected bool NeedTangent(UMAData umaData) { }

	// RVA: 0x19B9E6C Offset: 0x19B9E6C VA: 0x19B9E6C
	protected void RecalculateUV(UMAMeshData umaMesh, UMAData umaData, ref List<Vector2> uv2List) { }

	// RVA: 0x19B9188 Offset: 0x19B9188 VA: 0x19B9188
	private void GenerateMeshNative(bool updatedAtlas, UMAData umaData, UMAMeshDataForBuild umaMesh) { }

	// RVA: 0x19BB6C4 Offset: 0x19BB6C4 VA: 0x19BB6C4
	private void BuildVertexLayout(Mesh mesh, UMAMeshDataForBuild umaMesh, UMAData umaData, int totalVertexCount, int totalIndexCount, bool useUInt16, bool has_normals, bool needTangent, bool has_uv, bool needUV2Stream, bool has_colors32, bool updatedAtlas, bool useSpecialUV) { }

	// RVA: 0x19BC668 Offset: 0x19BC668 VA: 0x19BC668
	private void WriteIndicesAndSubMeshes(Mesh.MeshData md, bool useUInt16) { }

	// RVA: 0x19BC43C Offset: 0x19BC43C VA: 0x19BC43C
	private void ApplyBonesNative(Mesh mesh, UMAMeshDataForBuild umaMesh, UMAData umaData) { }

	// RVA: 0x19BCDC0 Offset: 0x19BCDC0 VA: 0x19BCDC0
	private void RecalculateUV_Native(NativeArray<byte> coldData, int coldStride, bool hasUV2Stream, bool useSpecialUV, UMAData umaData) { }

	// RVA: 0x19BA838 Offset: 0x19BA838 VA: 0x19BA838
	private void RecalculateUV_OptUMASubMesh(UMAMeshData umaMesh, UMAData umaData, bool useSpecialUV, List<Vector2> uv2List) { }

	// RVA: 0x19BD2CC Offset: 0x19BD2CC VA: 0x19BD2CC
	private void RecalculateUV_Native_OptUMASubMesh(byte* coldPtr, int coldStride, bool hasUV2Stream, bool useSpecialUV, UMAData umaData, int uv1Offset) { }

	// RVA: 0x19BDE08 Offset: 0x19BDE08 VA: 0x19BDE08
	public void .ctor() { }

	// RVA: 0x19BDE90 Offset: 0x19BDE90 VA: 0x19BDE90
	private static void .cctor() { }
}
