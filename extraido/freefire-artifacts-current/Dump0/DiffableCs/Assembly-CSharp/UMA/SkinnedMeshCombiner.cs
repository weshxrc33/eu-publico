// Dll : Assembly-CSharp.dll
// Namespace: UMA
public static class SkinnedMeshCombiner // TypeDefIndex: 1106
{

	// Fields
	public static bool m_enableNewUMABuild; // 0x0
	public static Color32 m_defaultColor; // 0x4
	public static bool m_fillMissingVertexColorWhite; // 0x8
	private static Color32 m_whiteColor; // 0xC
	private static Dictionary<int, SkinnedMeshCombiner.BoneIndexEntry> bonesCollection; // 0x10
	private static List<Matrix4x4> bindPoses; // 0x18
	private static List<int> bonesList; // 0x20
	private static List<int> s_SubMeshTrisCnt; // 0x28
	public static bool OptGc; // 0x30
	private static List<SkinnedMeshCombiner.BoneIndexEntry> s_BoneIndexEntryPool; // 0x38
	private static int s_BoneIndexEntryPoolUsedCnt; // 0x40
	private static int[] s_nonSharedBoneMapping; // 0x48
	private static int[] s_sharedBoneMapping; // 0x50

	// Methods

	// RVA: 0x18BBD04 Offset: 0x18BBD04 VA: 0x18BBD04
	public static Color32 GetMissingVertexColor() { }

	// RVA: 0x18BBDC8 Offset: 0x18BBDC8 VA: 0x18BBDC8
	public static void BuildBones(UMAMeshDataForBuild target, List<SkinnedMeshCombiner.CombineInstance> sources, bool ignoreBlendShapes = false) { }

	// RVA: 0x18BD498 Offset: 0x18BD498 VA: 0x18BD498
	private static void ResetBoneIndexEntryPool() { }

	// RVA: 0x18BDA04 Offset: 0x18BDA04 VA: 0x18BDA04
	private static SkinnedMeshCombiner.BoneIndexEntry AllocBoneIndexEntry() { }

	// RVA: 0x18BDCD4 Offset: 0x18BDCD4 VA: 0x18BDCD4
	private static bool UseBoneWeight2(bool isBone2) { }

	// RVA: 0x18BDD50 Offset: 0x18BDD50 VA: 0x18BDD50
	public static void CombineMeshes(UMAMeshDataForBuild target, List<SkinnedMeshCombiner.CombineInstance> sources, ref List<Vector3> verticesList, ref List<Vector4> tangentsList, ref List<Vector3> normalsList, ref List<Vector2> uvList, ref List<Vector2> uv2List, ref List<List<int>> trianglesList, ref List<Color32> vertColorList, ref BoneWeight[] boneWeightsCache, ref BoneWeight2[] boneWeights2Cache, int maxTriNum, bool ignoreBlendShapes = false, bool needTangent = true, bool isBone2 = false) { }

	// RVA: 0x18BD1A8 Offset: 0x18BD1A8 VA: 0x18BD1A8
	private static void MergeSortedTransforms(UMATransform[] mergedTransforms, ref int len1, UMATransform[] umaTransforms) { }

	// RVA: 0x18BCA30 Offset: 0x18BCA30 VA: 0x18BCA30
	private static void AnalyzeSources(List<SkinnedMeshCombiner.CombineInstance> sources, List<int> subMeshTriangleLength, int subMeshCnt, ref int vertexCount, ref int bindPoseCount, ref int transformHierarchyCount, ref SkinnedMeshCombiner.MeshComponents meshComponents, ref int blendShapeCount) { }

	// RVA: 0x18BC7BC Offset: 0x18BC7BC VA: 0x18BC7BC
	private static int FindTargetSubMeshCount(List<SkinnedMeshCombiner.CombineInstance> sources) { }

	// RVA: 0x18C22E0 Offset: 0x18C22E0 VA: 0x18C22E0
	private static void BuildBoneWeights(UMAMeshData meshData, int sourceIndex, BoneWeight[] dest, BoneWeight2[] dest2, int destIndex, int count, Dictionary<int, SkinnedMeshCombiner.BoneIndexEntry> bonesCollection, List<Matrix4x4> bindPosesList, List<int> bonesList, int[] sharedBoneMapping, int[] nonSharedBoneMapping) { }

	// RVA: 0x18C3874 Offset: 0x18C3874 VA: 0x18C3874
	public static bool CompareSkinningMatrices(ref Matrix4x4 m1, ref Matrix4x4 m2) { }

	// RVA: 0x18BD5F8 Offset: 0x18BD5F8 VA: 0x18BD5F8
	private static int TranslateBoneIndex(int index, int[] bonesHashes, Matrix4x4[] bindPoses, Dictionary<int, SkinnedMeshCombiner.BoneIndexEntry> bonesCollection, List<Matrix4x4> bindPosesList, List<int> bonesList) { }

	// RVA: 0x18C3A04 Offset: 0x18C3A04 VA: 0x18C3A04
	private static void CopyColorsToColors32(Color[] source, int sourceIndex, Color32[] dest, int destIndex, int count) { }

	// RVA: 0x18C2CAC Offset: 0x18C2CAC VA: 0x18C2CAC
	private static void FillArray(Vector4[] array, int index, int count, Vector4 value) { }

	// RVA: 0x18C2B54 Offset: 0x18C2B54 VA: 0x18C2B54
	private static void FillArray(Vector3[] array, int index, int count, Vector3 value) { }

	// RVA: 0x18C342C Offset: 0x18C342C VA: 0x18C342C
	private static void FillArray(Vector2[] array, int index, int count, Vector2 value) { }

	// RVA: 0x18C3DD0 Offset: 0x18C3DD0 VA: 0x18C3DD0
	private static void FillArray(Color[] array, int index, int count, Color value) { }

	// RVA: 0x18C2DB4 Offset: 0x18C2DB4 VA: 0x18C2DB4
	private static void FillArray(Color32[] array, int index, int count, Color32 value) { }

	// RVA: 0x18C3800 Offset: 0x18C3800 VA: 0x18C3800
	private static void CopyIntArrayAdd(int[] source, int sourceIndex, int[] dest, int destIndex, int count, int add) { }

	// RVA: 0x18C36DC Offset: 0x18C36DC VA: 0x18C36DC
	private static void CopyIntArrayAdd(int[] source, int sourceIndex, List<int> dest, int destIndex, int count, int add) { }

	// RVA: 0x18C364C Offset: 0x18C364C VA: 0x18C364C
	private static void CopyByteArrayAdd(byte[] source, int sourceIndex, int[] dest, int destIndex, int count, int add) { }

	// RVA: 0x18C3510 Offset: 0x18C3510 VA: 0x18C3510
	private static void CopyByteArrayAdd(byte[] source, int sourceIndex, List<int> dest, int destIndex, int count, int add) { }

	// RVA: -1 Offset: -1
	private static T[] EnsureArrayLength<T>(T[] oldArray, int newLength) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79AB478 Offset: 0x79AB478 VA: 0x79AB478
	|-SkinnedMeshCombiner.EnsureArrayLength<BoneWeight>
	|
	|-RVA: 0x79AB53C Offset: 0x79AB53C VA: 0x79AB53C
	|-SkinnedMeshCombiner.EnsureArrayLength<BoneWeight2>
	|
	|-RVA: 0x79AB600 Offset: 0x79AB600 VA: 0x79AB600
	|-SkinnedMeshCombiner.EnsureArrayLength<Color32>
	|
	|-RVA: 0x79AB6C4 Offset: 0x79AB6C4 VA: 0x79AB6C4
	|-SkinnedMeshCombiner.EnsureArrayLength<int>
	|
	|-RVA: 0x79AB788 Offset: 0x79AB788 VA: 0x79AB788
	|-SkinnedMeshCombiner.EnsureArrayLength<object>
	|
	|-RVA: 0x79AB84C Offset: 0x79AB84C VA: 0x79AB84C
	|-SkinnedMeshCombiner.EnsureArrayLength<Vector2>
	|
	|-RVA: 0x79AB910 Offset: 0x79AB910 VA: 0x79AB910
	|-SkinnedMeshCombiner.EnsureArrayLength<Vector3>
	|
	|-RVA: 0x79AB9D4 Offset: 0x79AB9D4 VA: 0x79AB9D4
	|-SkinnedMeshCombiner.EnsureArrayLength<Vector4>
	|
	|-RVA: 0x79ABA98 Offset: 0x79ABA98 VA: 0x79ABA98
	|-SkinnedMeshCombiner.EnsureArrayLength<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x18C2F24 Offset: 0x18C2F24 VA: 0x18C2F24
	private static void AddSourceUVToDes(int uvIndex, UMAMeshData sourceMeshData, int vertexCount, int vertexIndex, ref List<Vector2> uvList, Vector2[] uv) { }

	// RVA: 0x18C2E00 Offset: 0x18C2E00 VA: 0x18C2E00
	private static void AddSourceUVToDes(int uvIndex, UMAMeshData sourceMeshData, ref List<Vector2> uvList) { }

	// RVA: 0x18C3ED8 Offset: 0x18C3ED8 VA: 0x18C3ED8
	public static void CombineMeshesNativeInterleaved(UMAMeshDataForBuild target, List<SkinnedMeshCombiner.CombineInstance> sources, NativeArray<SkinnedMeshCombiner.HotVertex> hotData, NativeArray<SkinnedMeshCombiner.HotVertexNoTangent> hotDataNoTan, NativeArray<byte> coldData, int coldStride, bool hasNormals, bool hasTangents, bool hasUV0, bool hasUV1, bool hasColors, int totalVertexCount, bool ignoreBlendShapes, bool isBone2, NativeArray<BoneWeight> nativeBoneWeights, NativeArray<BoneWeight2> nativeBoneWeights2) { }

	// RVA: 0x18C56D4 Offset: 0x18C56D4 VA: 0x18C56D4
	private static void WriteHotStream(UMAMeshData meshData, NativeArray<SkinnedMeshCombiner.HotVertex> hotData, NativeArray<SkinnedMeshCombiner.HotVertexNoTangent> hotDataNoTan, int destOffset, bool hasNormals, bool hasTangents) { }

	// RVA: 0x18C5F1C Offset: 0x18C5F1C VA: 0x18C5F1C
	private static Vector3 DecodeVertex(UMAMeshData meshData, int i) { }

	// RVA: 0x18C6094 Offset: 0x18C6094 VA: 0x18C6094
	private static Vector3 DecodeNormal(UMAMeshData meshData, int i) { }

	// RVA: 0x18C59F4 Offset: 0x18C59F4 VA: 0x18C59F4
	private static void WriteColdStream(UMAMeshData meshData, byte* coldPtr, int coldStride, int destOffset, int uv1Offset, int colorOffset, bool hasUV0, bool hasUV1, bool hasColors) { }

	// RVA: 0x18C627C Offset: 0x18C627C VA: 0x18C627C
	public static void WriteIndicesGrouped16(List<SkinnedMeshCombiner.CombineInstance> sources, NativeArray<ushort> indices, int[] destWritePos) { }

	// RVA: 0x18C686C Offset: 0x18C686C VA: 0x18C686C
	public static void WriteIndicesGrouped32(List<SkinnedMeshCombiner.CombineInstance> sources, NativeArray<int> indices, int[] destWritePos) { }

	// RVA: 0x18C4E6C Offset: 0x18C4E6C VA: 0x18C4E6C
	private static void BuildBoneWeightsNative(UMAMeshData meshData, int sourceIndex, NativeArray<BoneWeight> dest, NativeArray<BoneWeight2> dest2, int destIndex, int count, Dictionary<int, SkinnedMeshCombiner.BoneIndexEntry> bonesCollection, List<Matrix4x4> bindPosesList, List<int> bonesList, int[] sharedBoneMapping, int[] nonSharedBoneMapping) { }

	// RVA: 0x18C6E0C Offset: 0x18C6E0C VA: 0x18C6E0C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CombineInstance // TypeDefIndex: 1097
{

	// Fields
	public UMAMeshData meshData; // 0x10
	public List<int> targetSubmeshIndices; // 0x18

	// Methods

	// RVA: 0x19A199C Offset: 0x19A199C VA: 0x19A199C
	public void Clear() { }

	// RVA: 0x19A1A00 Offset: 0x19A1A00 VA: 0x19A1A00
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum MeshComponents // TypeDefIndex: 1098
{

	// Fields
	public int value__; // 0x0
	public const SkinnedMeshCombiner.MeshComponents none = 0;
	public const SkinnedMeshCombiner.MeshComponents has_normals = 1;
	public const SkinnedMeshCombiner.MeshComponents has_tangents = 2;
	public const SkinnedMeshCombiner.MeshComponents has_colors32 = 4;
	public const SkinnedMeshCombiner.MeshComponents has_uv = 8;
	public const SkinnedMeshCombiner.MeshComponents has_uv2 = 16;
	public const SkinnedMeshCombiner.MeshComponents has_uv3 = 32;
	public const SkinnedMeshCombiner.MeshComponents has_uv4 = 64;
	public const SkinnedMeshCombiner.MeshComponents has_blendShapes = 128;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[DefaultMember("Item")]
private class BoneIndexEntry // TypeDefIndex: 1099
{

	// Fields
	public int index; // 0x10
	public List<int> indices; // 0x18

	// Properties
	public int Count { get; }
	public int Item { get; }

	// Methods

	// RVA: 0x19A1A08 Offset: 0x19A1A08 VA: 0x19A1A08
	public int get_Count() { }

	// RVA: 0x19A1A6C Offset: 0x19A1A6C VA: 0x19A1A6C
	public int get_Item(int idx) { }

	// RVA: 0x19A1B20 Offset: 0x19A1B20 VA: 0x19A1B20
	internal void AddIndex(int idx) { }

	// RVA: 0x19A1CD0 Offset: 0x19A1CD0 VA: 0x19A1CD0
	public void Clear() { }

	// RVA: 0x19A1D28 Offset: 0x19A1D28 VA: 0x19A1D28
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct HotVertex // TypeDefIndex: 1100
{

	// Fields
	public Vector3 position; // 0x0
	public Vector3 normal; // 0xC
	public Vector4 tangent; // 0x18
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct HotVertexNoTangent // TypeDefIndex: 1101
{

	// Fields
	public Vector3 position; // 0x0
	public Vector3 normal; // 0xC
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct ColdVertexUV0 // TypeDefIndex: 1102
{

	// Fields
	public Vector2 uv0; // 0x0
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct ColdVertexUV0UV1 // TypeDefIndex: 1103
{

	// Fields
	public Vector2 uv0; // 0x0
	public Vector2 uv1; // 0x8
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct ColdVertexUV0Color // TypeDefIndex: 1104
{

	// Fields
	public Vector2 uv0; // 0x0
	public Color32 color; // 0x8
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct ColdVertexUV0UV1Color // TypeDefIndex: 1105
{

	// Fields
	public Vector2 uv0; // 0x0
	public Vector2 uv1; // 0x8
	public Color32 color; // 0x10
}
