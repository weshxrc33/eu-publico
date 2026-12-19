// Dll : Assembly-CSharp.dll
// Namespace: UMA
[Serializable]
public class UMAMeshData // TypeDefIndex: 1158
{

	// Fields
	public Matrix4x4[] bindPoses; // 0x10
	public UMABoneWeight[] boneWeights; // 0x18
	public BoneWeight[] unityBoneWeights; // 0x20
	public BoneWeight2[] unity3PBoneWeights; // 0x28
	public Vector3[] vertices; // 0x30
	public Vector4[] tangents; // 0x38
	public Vector3[] normals; // 0x40
	public Color32[] colors32; // 0x48
	public Vector2[] uv; // 0x50
	public Vector2[] uv2; // 0x58
	public Vector2[] uv3; // 0x60
	public Vector2[] uv4; // 0x68
	public UMABlendShape[] blendShapes; // 0x70
	public SubMeshTriangles[] submeshes; // 0x78
	public Transform[] bones; // 0x80
	public Transform rootBone; // 0x88
	public UMATransform[] umaBones; // 0x90
	public int umaBoneCount; // 0x98
	public int rootBoneHash; // 0x9C
	public int[] boneNameHashes; // 0xA0
	public int subMeshCount; // 0xA8
	public int vertexCount; // 0xAC
	public int combineListRef; // 0xB0
	public string RootBoneName; // 0xB8
	public bool optimized; // 0xC0
	public uint[] optimizeduv; // 0xC8
	public OptimizedBoneWeight[] optimizedBoneWeights; // 0xD0
	public OptimizedBoneWeightV2[] optimizedBoneWeightsV2; // 0xD8
	public uint[] optimizedTangents; // 0xE0
	public uint[] optimizedNormals; // 0xE8
	public uint[] optimizeduv2; // 0xF0
	public byte[] optimizedVertArray; // 0xF8
	public byte[] optimizedNormalArray; // 0x100
	public byte[] optimizedUVArray; // 0x108
	public byte[] optimizedBoneWeightArray; // 0x110
	public SubMeshTrianglesNew[] optimizedSubMeshArray; // 0x118
	public byte[] optimizedCompressNormalArray; // 0x120
	public byte[] optimizedCompressTangentArray; // 0x128
	public byte[] optimizedCompressTangentArrayW; // 0x130
	public byte[] optimized3PBoneWeightArray; // 0x138
	public const int EXTRA_BONE_INDEX = 46;
	private Dictionary<int, int> BoneNameHashDict; // 0x140
	private Dictionary<int, Matrix4x4> BindPoseDict; // 0x148
	private Dictionary<int, UMATransform> BonesDict; // 0x150
	public Matrix4x4[] extraBindPoses; // 0x158
	public int[] extraBoneNameHashes; // 0x160
	public UMATransform[] extraBones; // 0x168
	public bool isMale; // 0x170

	// Methods

	// RVA: 0x1AC61CC Offset: 0x1AC61CC VA: 0x1AC61CC
	public bool UseShareBones() { }

	// RVA: 0x1AC61EC Offset: 0x1AC61EC VA: 0x1AC61EC
	public int[] GetBoneHashs() { }

	// RVA: 0x1AC6224 Offset: 0x1AC6224 VA: 0x1AC6224
	public Matrix4x4[] GetBonePoses() { }

	// RVA: 0x1AC625C Offset: 0x1AC625C VA: 0x1AC625C
	public UMATransform[] GetUMABones() { }

	// RVA: 0x1AC627C Offset: 0x1AC627C VA: 0x1AC627C
	public void PrepareVertexBuffers(int size) { }

	// RVA: 0x1AC64C0 Offset: 0x1AC64C0 VA: 0x1AC64C0
	private BoneWeight2[] GetBoneWeights2() { }

	// RVA: 0x1AC652C Offset: 0x1AC652C VA: 0x1AC652C
	private BoneWeight[] GetBoneWeights() { }

	// RVA: 0x1AC6598 Offset: 0x1AC6598 VA: 0x1AC6598
	public Vector3[] GetNormals() { }

	// RVA: 0x1AC65FC Offset: 0x1AC65FC VA: 0x1AC65FC
	public Vector3[] GetVertices() { }

	// RVA: 0x1AC6604 Offset: 0x1AC6604 VA: 0x1AC6604
	public void GetVerticesNew(ref Vector3[] dest, int destIndex) { }

	// RVA: 0x1AC6750 Offset: 0x1AC6750 VA: 0x1AC6750
	public void GetVerticesNew(List<Vector3> dest, int destIndex) { }

	// RVA: 0x1AC6ACC Offset: 0x1AC6ACC VA: 0x1AC6ACC
	public Vector3[] GetNormalNew() { }

	// RVA: 0x1AC6ED4 Offset: 0x1AC6ED4 VA: 0x1AC6ED4
	public void GetNormalNew(List<Vector3> dest) { }

	// RVA: 0x1AC75D4 Offset: 0x1AC75D4 VA: 0x1AC75D4
	public Vector2[] GetUVNew() { }

	// RVA: 0x1AC78E8 Offset: 0x1AC78E8 VA: 0x1AC78E8
	public void GetUVNew(List<Vector2> dest) { }

	// RVA: 0x1AC7DAC Offset: 0x1AC7DAC VA: 0x1AC7DAC
	public Vector2[] GetUV2New() { }

	// RVA: 0x1AC7FBC Offset: 0x1AC7FBC VA: 0x1AC7FBC
	public void GetUV2New(List<Vector2> dest) { }

	// RVA: 0x1AC8334 Offset: 0x1AC8334 VA: 0x1AC8334
	public BoneWeight2[] GetBoneWeight2New() { }

	// RVA: 0x1AC87B0 Offset: 0x1AC87B0 VA: 0x1AC87B0
	public BoneWeight[] Get3PBoneWeightNewOpt() { }

	// RVA: 0x1AC8A5C Offset: 0x1AC8A5C VA: 0x1AC8A5C
	public BoneWeight[] GetBoneWeightNew() { }

	// RVA: 0x1AC9014 Offset: 0x1AC9014 VA: 0x1AC9014
	public SubMeshTriangles[] GetSubMesh() { }

	// RVA: 0x1AC901C Offset: 0x1AC901C VA: 0x1AC901C
	public SubMeshTriangles[] GetSubMeshNew() { }

	// RVA: 0x1AC9204 Offset: 0x1AC9204 VA: 0x1AC9204
	public bool HasUV() { }

	// RVA: 0x1AC92FC Offset: 0x1AC92FC VA: 0x1AC92FC
	public bool HasUV2() { }

	// RVA: 0x1AC93E4 Offset: 0x1AC93E4 VA: 0x1AC93E4
	public bool HasColor32() { }

	// RVA: 0x1AC7884 Offset: 0x1AC7884 VA: 0x1AC7884
	public Vector2[] GetUvs() { }

	// RVA: 0x1AC7F58 Offset: 0x1AC7F58 VA: 0x1AC7F58
	public Vector2[] GetUv2s() { }

	// RVA: 0x1AC9404 Offset: 0x1AC9404 VA: 0x1AC9404
	public bool HasNormals() { }

	// RVA: 0x1AC9520 Offset: 0x1AC9520 VA: 0x1AC9520
	public bool HasTangents() { }

	// RVA: 0x1AC9570 Offset: 0x1AC9570 VA: 0x1AC9570
	public Vector4[] GetTangents() { }

	// RVA: 0x1AC9754 Offset: 0x1AC9754 VA: 0x1AC9754
	public static bool op_Implicit(UMAMeshData obj) { }

	// RVA: 0x1AC9768 Offset: 0x1AC9768 VA: 0x1AC9768
	public bool Equals(UMAMeshData other) { }

	// RVA: 0x1AC9810 Offset: 0x1AC9810 VA: 0x1AC9810 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x1AC97BC Offset: 0x1AC97BC VA: 0x1AC97BC
	public static bool op_Equality(UMAMeshData overlay, UMAMeshData obj) { }

	// RVA: 0x1AC9910 Offset: 0x1AC9910 VA: 0x1AC9910
	public static bool op_Inequality(UMAMeshData overlay, UMAMeshData obj) { }

	// RVA: 0x1AC9958 Offset: 0x1AC9958 VA: 0x1AC9958 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1AC9960 Offset: 0x1AC9960 VA: 0x1AC9960
	public void GetVerticesNative(NativeArray<Vector3> dest, int destOffset) { }

	// RVA: 0x1AC9AFC Offset: 0x1AC9AFC VA: 0x1AC9AFC
	public void GetNormalsNative(NativeArray<Vector3> dest, int destOffset) { }

	// RVA: 0x1AC9FAC Offset: 0x1AC9FAC VA: 0x1AC9FAC
	public void GetTangentsNative(NativeArray<Vector4> dest, int destOffset) { }

	// RVA: 0x1ACA1C0 Offset: 0x1ACA1C0 VA: 0x1ACA1C0
	public void GetUVNative(NativeArray<Vector2> dest, int destOffset) { }

	// RVA: 0x1ACA4C8 Offset: 0x1ACA4C8 VA: 0x1ACA4C8
	public void GetUV2Native(NativeArray<Vector2> dest, int destOffset) { }

	// RVA: 0x1ACA718 Offset: 0x1ACA718 VA: 0x1ACA718
	public void GetColorNative(NativeArray<Color32> dest, int destOffset) { }

	// RVA: 0x1ACA814 Offset: 0x1ACA814 VA: 0x1ACA814
	public void .ctor() { }
}
