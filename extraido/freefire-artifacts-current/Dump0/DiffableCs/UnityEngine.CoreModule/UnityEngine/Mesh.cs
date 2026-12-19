// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[ExcludeFromPreset]
[RequiredByNativeCode]
[NativeHeader("Runtime/Graphics/Mesh/MeshScriptBindings.h")]
public sealed class Mesh : Object // TypeDefIndex: 42336
{

	// Properties
	public IndexFormat indexFormat { get; set; }
	public int vertexBufferCount { get; }
	public GraphicsBuffer.Target vertexBufferTarget { get; set; }
	public GraphicsBuffer.Target indexBufferTarget { get; set; }
	public int blendShapeCount { get; }
	public int bindposeCount { get; }
	[NativeName("BindPosesFromScript")]
	public Matrix4x4[] bindposes { get; set; }
	public bool isReadable { get; }
	internal bool canAccess { get; }
	public int vertexCount { get; }
	public int subMeshCount { get; set; }
	public Bounds bounds { get; set; }
	[NativeConditional("UNITY_EDITOR")]
	public bool isBoxCollider { set; }
	public Vector3[] vertices { get; set; }
	public Vector3[] normals { get; set; }
	public Vector4[] tangents { get; set; }
	public Vector2[] uv { get; set; }
	public Vector2[] uv2 { get; set; }
	public Vector2[] uv3 { get; set; }
	public Vector2[] uv4 { get; set; }
	public Vector2[] uv5 { get; set; }
	public Vector2[] uv6 { get; set; }
	public Vector2[] uv7 { get; set; }
	public Vector2[] uv8 { get; set; }
	public Color[] colors { get; set; }
	public Color32[] colors32 { get; set; }
	public int vertexAttributeCount { get; }
	public int[] triangles { get; set; }
	public BoneWeight[] boneWeights { get; set; }
	public SkinWeights skinWeightBufferLayout { get; }

	// Methods

	[FreeFunction("MeshScripting::CreateMesh")]
	// RVA: 0x8D6A574 Offset: 0x8D6A574 VA: 0x8D6A574
	private static void Internal_Create(Mesh mono) { }

	[RequiredByNativeCode]
	// RVA: 0x8D6A5C4 Offset: 0x8D6A5C4 VA: 0x8D6A5C4
	public void .ctor() { }

	[FreeFunction("MeshScripting::MeshFromInstanceId")]
	// RVA: 0x8D6A688 Offset: 0x8D6A688 VA: 0x8D6A688
	internal static Mesh FromInstanceID(int id) { }

	// RVA: 0x8D6A6D8 Offset: 0x8D6A6D8 VA: 0x8D6A6D8
	public IndexFormat get_indexFormat() { }

	// RVA: 0x8D6A728 Offset: 0x8D6A728 VA: 0x8D6A728
	public void set_indexFormat(IndexFormat value) { }

	// RVA: 0x8D6A78C Offset: 0x8D6A78C VA: 0x8D6A78C
	internal uint GetTotalIndexCount() { }

	[FreeFunction(Name = "MeshScripting::SetIndexBufferParams", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D6A7DC Offset: 0x8D6A7DC VA: 0x8D6A7DC
	public void SetIndexBufferParams(int indexCount, IndexFormat format) { }

	[FreeFunction(Name = "MeshScripting::InternalSetIndexBufferData", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D6A848 Offset: 0x8D6A848 VA: 0x8D6A848
	private void InternalSetIndexBufferData(IntPtr data, int dataStart, int meshBufferStart, int count, int elemSize, MeshUpdateFlags flags) { }

	[FreeFunction(Name = "MeshScripting::InternalSetIndexBufferDataFromArray", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D6A8EC Offset: 0x8D6A8EC VA: 0x8D6A8EC
	private void InternalSetIndexBufferDataFromArray(Array data, int dataStart, int meshBufferStart, int count, int elemSize, MeshUpdateFlags flags) { }

	[FreeFunction(Name = "MeshScripting::SetVertexBufferParamsFromPtr", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D6A990 Offset: 0x8D6A990 VA: 0x8D6A990
	private void SetVertexBufferParamsFromPtr(int vertexCount, IntPtr attributesPtr, int attributesCount) { }

	[FreeFunction(Name = "MeshScripting::SetVertexBufferParamsFromArray", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D6AA10 Offset: 0x8D6AA10 VA: 0x8D6AA10
	private void SetVertexBufferParamsFromArray(int vertexCount, VertexAttributeDescriptor[] attributes) { }

	[FreeFunction(Name = "MeshScripting::InternalSetVertexBufferData", HasExplicitThis = true)]
	// RVA: 0x8D6AA7C Offset: 0x8D6AA7C VA: 0x8D6AA7C
	private void InternalSetVertexBufferData(int stream, IntPtr data, int dataStart, int meshBufferStart, int count, int elemSize, MeshUpdateFlags flags) { }

	[FreeFunction(Name = "MeshScripting::InternalSetVertexBufferDataFromArray", HasExplicitThis = true)]
	// RVA: 0x8D6AB18 Offset: 0x8D6AB18 VA: 0x8D6AB18
	private void InternalSetVertexBufferDataFromArray(int stream, Array data, int dataStart, int meshBufferStart, int count, int elemSize, MeshUpdateFlags flags) { }

	[FreeFunction(Name = "MeshScripting::GetVertexAttributesAlloc", HasExplicitThis = true)]
	// RVA: 0x8D6ABB4 Offset: 0x8D6ABB4 VA: 0x8D6ABB4
	private Array GetVertexAttributesAlloc() { }

	[FreeFunction(Name = "MeshScripting::GetVertexAttributesArray", HasExplicitThis = true)]
	// RVA: 0x8D6AC04 Offset: 0x8D6AC04 VA: 0x8D6AC04
	private int GetVertexAttributesArray(VertexAttributeDescriptor[] attributes) { }

	[FreeFunction(Name = "MeshScripting::GetVertexAttributesList", HasExplicitThis = true)]
	// RVA: 0x8D6AC68 Offset: 0x8D6AC68 VA: 0x8D6AC68
	private int GetVertexAttributesList(List<VertexAttributeDescriptor> attributes) { }

	[FreeFunction(Name = "MeshScripting::GetVertexAttributesCount", HasExplicitThis = true)]
	// RVA: 0x8D6ACCC Offset: 0x8D6ACCC VA: 0x8D6ACCC
	private int GetVertexAttributeCountImpl() { }

	[FreeFunction(Name = "MeshScripting::GetVertexAttributeByIndex", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D6AD1C Offset: 0x8D6AD1C VA: 0x8D6AD1C
	public VertexAttributeDescriptor GetVertexAttribute(int index) { }

	[FreeFunction(Name = "MeshScripting::GetIndexStart", HasExplicitThis = true)]
	// RVA: 0x8D6ADF4 Offset: 0x8D6ADF4 VA: 0x8D6ADF4
	private uint GetIndexStartImpl(int submesh) { }

	[FreeFunction(Name = "MeshScripting::GetIndexCount", HasExplicitThis = true)]
	// RVA: 0x8D6AE58 Offset: 0x8D6AE58 VA: 0x8D6AE58
	private uint GetIndexCountImpl(int submesh) { }

	[FreeFunction(Name = "MeshScripting::GetTrianglesCount", HasExplicitThis = true)]
	// RVA: 0x8D6AEBC Offset: 0x8D6AEBC VA: 0x8D6AEBC
	private uint GetTrianglesCountImpl(int submesh) { }

	[FreeFunction(Name = "MeshScripting::GetBaseVertex", HasExplicitThis = true)]
	// RVA: 0x8D6AF20 Offset: 0x8D6AF20 VA: 0x8D6AF20
	private uint GetBaseVertexImpl(int submesh) { }

	[FreeFunction(Name = "MeshScripting::GetTriangles", HasExplicitThis = true)]
	// RVA: 0x8D6AF84 Offset: 0x8D6AF84 VA: 0x8D6AF84
	private int[] GetTrianglesImpl(int submesh, bool applyBaseVertex) { }

	[FreeFunction(Name = "MeshScripting::GetIndices", HasExplicitThis = true)]
	// RVA: 0x8D6AFF0 Offset: 0x8D6AFF0 VA: 0x8D6AFF0
	private int[] GetIndicesImpl(int submesh, bool applyBaseVertex) { }

	[FreeFunction(Name = "SetMeshIndicesFromScript", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D6B05C Offset: 0x8D6B05C VA: 0x8D6B05C
	private void SetIndicesImpl(int submesh, MeshTopology topology, IndexFormat indicesFormat, Array indices, int arrayStart, int arraySize, bool calculateBounds, int baseVertex) { }

	[FreeFunction(Name = "SetMeshIndicesFromNativeArray", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D6B100 Offset: 0x8D6B100 VA: 0x8D6B100
	private void SetIndicesNativeArrayImpl(int submesh, MeshTopology topology, IndexFormat indicesFormat, IntPtr indices, int arrayStart, int arraySize, bool calculateBounds, int baseVertex) { }

	[FreeFunction(Name = "MeshScripting::ExtractTrianglesToArray", HasExplicitThis = true)]
	// RVA: 0x8D6B1A4 Offset: 0x8D6B1A4 VA: 0x8D6B1A4
	private void GetTrianglesNonAllocImpl([Out] int[] values, int submesh, bool applyBaseVertex) { }

	[FreeFunction(Name = "MeshScripting::ExtractTrianglesToArray16", HasExplicitThis = true)]
	// RVA: 0x8D6B224 Offset: 0x8D6B224 VA: 0x8D6B224
	private void GetTrianglesNonAllocImpl16([Out] ushort[] values, int submesh, bool applyBaseVertex) { }

	[FreeFunction(Name = "MeshScripting::ExtractIndicesToArray", HasExplicitThis = true)]
	// RVA: 0x8D6B2A4 Offset: 0x8D6B2A4 VA: 0x8D6B2A4
	private void GetIndicesNonAllocImpl([Out] int[] values, int submesh, bool applyBaseVertex) { }

	[FreeFunction(Name = "MeshScripting::ExtractIndicesToArray16", HasExplicitThis = true)]
	// RVA: 0x8D6B324 Offset: 0x8D6B324 VA: 0x8D6B324
	private void GetIndicesNonAllocImpl16([Out] ushort[] values, int submesh, bool applyBaseVertex) { }

	[FreeFunction(Name = "MeshScripting::PrintErrorCantAccessChannel", HasExplicitThis = true)]
	// RVA: 0x8D6B3A4 Offset: 0x8D6B3A4 VA: 0x8D6B3A4
	private void PrintErrorCantAccessChannel(VertexAttribute ch) { }

	[FreeFunction(Name = "MeshScripting::HasChannel", HasExplicitThis = true)]
	// RVA: 0x8D6B408 Offset: 0x8D6B408 VA: 0x8D6B408
	public bool HasVertexAttribute(VertexAttribute attr) { }

	[FreeFunction(Name = "MeshScripting::GetChannelDimension", HasExplicitThis = true)]
	// RVA: 0x8D6B46C Offset: 0x8D6B46C VA: 0x8D6B46C
	public int GetVertexAttributeDimension(VertexAttribute attr) { }

	[FreeFunction(Name = "MeshScripting::GetChannelFormat", HasExplicitThis = true)]
	// RVA: 0x8D6B4D0 Offset: 0x8D6B4D0 VA: 0x8D6B4D0
	public VertexAttributeFormat GetVertexAttributeFormat(VertexAttribute attr) { }

	[FreeFunction(Name = "MeshScripting::GetChannelStream", HasExplicitThis = true)]
	// RVA: 0x8D6B534 Offset: 0x8D6B534 VA: 0x8D6B534
	public int GetVertexAttributeStream(VertexAttribute attr) { }

	[FreeFunction(Name = "MeshScripting::GetChannelOffset", HasExplicitThis = true)]
	// RVA: 0x8D6B598 Offset: 0x8D6B598 VA: 0x8D6B598
	public int GetVertexAttributeOffset(VertexAttribute attr) { }

	[FreeFunction(Name = "SetMeshComponentFromArrayFromScript", HasExplicitThis = true)]
	// RVA: 0x8D6B5FC Offset: 0x8D6B5FC VA: 0x8D6B5FC
	private void SetArrayForChannelImpl(VertexAttribute channel, VertexAttributeFormat format, int dim, Array values, int arraySize, int valuesStart, int valuesCount, MeshUpdateFlags flags) { }

	[FreeFunction(Name = "SetMeshComponentFromNativeArrayFromScript", HasExplicitThis = true)]
	// RVA: 0x8D6B6A0 Offset: 0x8D6B6A0 VA: 0x8D6B6A0
	private void SetNativeArrayForChannelImpl(VertexAttribute channel, VertexAttributeFormat format, int dim, IntPtr values, int arraySize, int valuesStart, int valuesCount, MeshUpdateFlags flags) { }

	[FreeFunction(Name = "AllocExtractMeshComponentFromScript", HasExplicitThis = true)]
	// RVA: 0x8D6B744 Offset: 0x8D6B744 VA: 0x8D6B744
	private Array GetAllocArrayFromChannelImpl(VertexAttribute channel, VertexAttributeFormat format, int dim) { }

	[FreeFunction(Name = "ExtractMeshComponentFromScript", HasExplicitThis = true)]
	// RVA: 0x8D6B7C4 Offset: 0x8D6B7C4 VA: 0x8D6B7C4
	private void GetArrayFromChannelImpl(VertexAttribute channel, VertexAttributeFormat format, int dim, Array values) { }

	[FreeFunction(Name = "MeshScripting::GetVertexBufferCount", HasExplicitThis = true)]
	// RVA: 0x8D6B84C Offset: 0x8D6B84C VA: 0x8D6B84C
	public int get_vertexBufferCount() { }

	[FreeFunction(Name = "MeshScripting::GetVertexBufferStride", HasExplicitThis = true)]
	// RVA: 0x8D6B89C Offset: 0x8D6B89C VA: 0x8D6B89C
	public int GetVertexBufferStride(int stream) { }

	[FreeFunction(Name = "MeshScripting::GetNativeVertexBufferPtr", HasExplicitThis = true)]
	[NativeThrows]
	// RVA: 0x8D6B900 Offset: 0x8D6B900 VA: 0x8D6B900
	public IntPtr GetNativeVertexBufferPtr(int index) { }

	[FreeFunction(Name = "MeshScripting::GetNativeIndexBufferPtr", HasExplicitThis = true)]
	// RVA: 0x8D6B964 Offset: 0x8D6B964 VA: 0x8D6B964
	public IntPtr GetNativeIndexBufferPtr() { }

	[FreeFunction(Name = "MeshScripting::GetVertexBufferPtr", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D6B9B4 Offset: 0x8D6B9B4 VA: 0x8D6B9B4
	private GraphicsBuffer GetVertexBufferImpl(int index) { }

	[FreeFunction(Name = "MeshScripting::GetIndexBufferPtr", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D6BA18 Offset: 0x8D6BA18 VA: 0x8D6BA18
	private GraphicsBuffer GetIndexBufferImpl() { }

	[FreeFunction(Name = "MeshScripting::GetBoneWeightBufferPtr", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D6BA68 Offset: 0x8D6BA68 VA: 0x8D6BA68
	private GraphicsBuffer GetBoneWeightBufferImpl(int bonesPerVertex) { }

	[FreeFunction(Name = "MeshScripting::GetBlendShapeBufferPtr", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D6BACC Offset: 0x8D6BACC VA: 0x8D6BACC
	private GraphicsBuffer GetBlendShapeBufferImpl(int layout) { }

	// RVA: 0x8D6BB30 Offset: 0x8D6BB30 VA: 0x8D6BB30
	public GraphicsBuffer.Target get_vertexBufferTarget() { }

	// RVA: 0x8D6BB80 Offset: 0x8D6BB80 VA: 0x8D6BB80
	public void set_vertexBufferTarget(GraphicsBuffer.Target value) { }

	// RVA: 0x8D6BBE4 Offset: 0x8D6BBE4 VA: 0x8D6BBE4
	public GraphicsBuffer.Target get_indexBufferTarget() { }

	// RVA: 0x8D6BC34 Offset: 0x8D6BC34 VA: 0x8D6BC34
	public void set_indexBufferTarget(GraphicsBuffer.Target value) { }

	[NativeMethod(Name = "GetBlendShapeChannelCount")]
	// RVA: 0x8D6BC98 Offset: 0x8D6BC98 VA: 0x8D6BC98
	public int get_blendShapeCount() { }

	[FreeFunction(Name = "MeshScripting::ClearBlendShapes", HasExplicitThis = true)]
	// RVA: 0x8D6BCE8 Offset: 0x8D6BCE8 VA: 0x8D6BCE8
	public void ClearBlendShapes() { }

	[FreeFunction(Name = "MeshScripting::GetBlendShapeName", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D6BD38 Offset: 0x8D6BD38 VA: 0x8D6BD38
	public string GetBlendShapeName(int shapeIndex) { }

	[FreeFunction(Name = "MeshScripting::GetBlendShapeIndex", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D6BD9C Offset: 0x8D6BD9C VA: 0x8D6BD9C
	public int GetBlendShapeIndex(string blendShapeName) { }

	[FreeFunction(Name = "MeshScripting::GetBlendShapeFrameCount", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D6BE00 Offset: 0x8D6BE00 VA: 0x8D6BE00
	public int GetBlendShapeFrameCount(int shapeIndex) { }

	[FreeFunction(Name = "MeshScripting::GetBlendShapeFrameWeight", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D6BE64 Offset: 0x8D6BE64 VA: 0x8D6BE64
	public float GetBlendShapeFrameWeight(int shapeIndex, int frameIndex) { }

	[FreeFunction(Name = "GetBlendShapeFrameVerticesFromScript", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D6BED0 Offset: 0x8D6BED0 VA: 0x8D6BED0
	public void GetBlendShapeFrameVertices(int shapeIndex, int frameIndex, Vector3[] deltaVertices, Vector3[] deltaNormals, Vector3[] deltaTangents) { }

	[FreeFunction(Name = "AddBlendShapeFrameFromScript", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D6BF6C Offset: 0x8D6BF6C VA: 0x8D6BF6C
	public void AddBlendShapeFrame(string shapeName, float frameWeight, Vector3[] deltaVertices, Vector3[] deltaNormals, Vector3[] deltaTangents) { }

	// RVA: 0x8D6C008 Offset: 0x8D6C008 VA: 0x8D6C008
	public bool AddBlendShapeFrameCompressed(NativeArray<byte> data) { }

	[FreeFunction(Name = "AddBlendShapeFrameFromScriptCompressed", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D6C110 Offset: 0x8D6C110 VA: 0x8D6C110
	private bool AddBlendShapeFrameCompressedImpl(IntPtr data, int length) { }

	[NativeMethod("HasCompressedBlendShapes")]
	// RVA: 0x8D6C17C Offset: 0x8D6C17C VA: 0x8D6C17C
	public bool HasCompressedBlendShapes() { }

	[FreeFunction(Name = "MeshScripting::GetBlendShapeOffset", HasExplicitThis = true)]
	// RVA: 0x8D6C1CC Offset: 0x8D6C1CC VA: 0x8D6C1CC
	private BlendShape GetBlendShapeOffsetInternal(int index) { }

	[NativeMethod("HasBoneWeights")]
	// RVA: 0x8D6C2AC Offset: 0x8D6C2AC VA: 0x8D6C2AC
	private bool HasBoneWeights() { }

	[FreeFunction(Name = "MeshScripting::GetBoneWeights", HasExplicitThis = true)]
	// RVA: 0x8D6C2FC Offset: 0x8D6C2FC VA: 0x8D6C2FC
	private BoneWeight[] GetBoneWeightsImpl() { }

	[FreeFunction(Name = "MeshScripting::SetBoneWeights", HasExplicitThis = true)]
	// RVA: 0x8D6C34C Offset: 0x8D6C34C VA: 0x8D6C34C
	private void SetBoneWeightsImpl(BoneWeight[] weights) { }

	// RVA: 0x8D6C3B0 Offset: 0x8D6C3B0 VA: 0x8D6C3B0
	public void SetBoneWeights(NativeArray<byte> bonesPerVertex, NativeArray<BoneWeight1> weights) { }

	[NativeMethod("SetBoneWeights")]
	// RVA: 0x8D6C524 Offset: 0x8D6C524 VA: 0x8D6C524
	public void SetBoneWeights(BoneWeight[] boneWeights, int count) { }

	[NativeMethod("SetBoneWeights2")]
	// RVA: 0x8D6C590 Offset: 0x8D6C590 VA: 0x8D6C590
	public void SetBoneWeights2(BoneWeight2[] boneWeights, int count) { }

	[NativeMethod("SetBindPosesArray")]
	// RVA: 0x8D6C5FC Offset: 0x8D6C5FC VA: 0x8D6C5FC
	public void SetBindPosesArray(Matrix4x4[] bindPoses, int bindPosesSize) { }

	[FreeFunction(Name = "MeshScripting::SetBoneWeights", HasExplicitThis = true)]
	// RVA: 0x8D6C49C Offset: 0x8D6C49C VA: 0x8D6C49C
	private void InternalSetBoneWeights(IntPtr bonesPerVertex, int bonesPerVertexSize, IntPtr weights, int weightsSize) { }

	// RVA: 0x8D6C668 Offset: 0x8D6C668 VA: 0x8D6C668
	public NativeArray<BoneWeight1> GetAllBoneWeights() { }

	// RVA: 0x8D6C7C0 Offset: 0x8D6C7C0 VA: 0x8D6C7C0
	public NativeArray<byte> GetBonesPerVertex() { }

	[FreeFunction(Name = "MeshScripting::GetAllBoneWeightsArraySize", HasExplicitThis = true)]
	// RVA: 0x8D6C770 Offset: 0x8D6C770 VA: 0x8D6C770
	private int GetAllBoneWeightsArraySize() { }

	[NativeMethod("GetBoneWeightBufferDimension")]
	// RVA: 0x8D6C974 Offset: 0x8D6C974 VA: 0x8D6C974
	private int GetBoneWeightBufferLayoutInternal() { }

	[FreeFunction(Name = "MeshScripting::GetAllBoneWeightsArray", HasExplicitThis = true)]
	// RVA: 0x8D6C720 Offset: 0x8D6C720 VA: 0x8D6C720
	private IntPtr GetAllBoneWeightsArray() { }

	[FreeFunction(Name = "MeshScripting::GetBonesPerVertexArray", HasExplicitThis = true)]
	// RVA: 0x8D6C924 Offset: 0x8D6C924 VA: 0x8D6C924
	private IntPtr GetBonesPerVertexArray() { }

	// RVA: 0x8D6C9C4 Offset: 0x8D6C9C4 VA: 0x8D6C9C4
	public int get_bindposeCount() { }

	// RVA: 0x8D6CA14 Offset: 0x8D6CA14 VA: 0x8D6CA14
	public Matrix4x4[] get_bindposes() { }

	// RVA: 0x8D6CA64 Offset: 0x8D6CA64 VA: 0x8D6CA64
	public void set_bindposes(Matrix4x4[] value) { }

	// RVA: 0x8D6CAC8 Offset: 0x8D6CAC8 VA: 0x8D6CAC8
	public NativeArray<Matrix4x4> GetBindposes() { }

	[FreeFunction(Name = "MeshScripting::GetBindposesArray", HasExplicitThis = true)]
	// RVA: 0x8D6CB80 Offset: 0x8D6CB80 VA: 0x8D6CB80
	private IntPtr GetBindposesArray() { }

	[FreeFunction(Name = "MeshScripting::ExtractBoneWeightsIntoArray", HasExplicitThis = true)]
	// RVA: 0x8D6CBD0 Offset: 0x8D6CBD0 VA: 0x8D6CBD0
	private void GetBoneWeightsNonAllocImpl([Out] BoneWeight[] values) { }

	[FreeFunction(Name = "MeshScripting::ExtractBindPosesIntoArray", HasExplicitThis = true)]
	// RVA: 0x8D6CC34 Offset: 0x8D6CC34 VA: 0x8D6CC34
	private void GetBindposesNonAllocImpl([Out] Matrix4x4[] values) { }

	[NativeMethod("GetIsReadable")]
	// RVA: 0x8D6CC98 Offset: 0x8D6CC98 VA: 0x8D6CC98
	public bool get_isReadable() { }

	[NativeMethod("CanAccessFromScript")]
	// RVA: 0x8D6CCE8 Offset: 0x8D6CCE8 VA: 0x8D6CCE8
	internal bool get_canAccess() { }

	[NativeMethod("GetVertexCount")]
	// RVA: 0x8D6C8D4 Offset: 0x8D6C8D4 VA: 0x8D6C8D4
	public int get_vertexCount() { }

	[NativeMethod(Name = "GetSubMeshCount")]
	// RVA: 0x8D53208 Offset: 0x8D53208 VA: 0x8D53208
	public int get_subMeshCount() { }

	[FreeFunction(Name = "MeshScripting::SetSubMeshCount", HasExplicitThis = true)]
	// RVA: 0x8D6CD38 Offset: 0x8D6CD38 VA: 0x8D6CD38
	public void set_subMeshCount(int value) { }

	[FreeFunction("MeshScripting::SetSubMesh", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D6CD9C Offset: 0x8D6CD9C VA: 0x8D6CD9C
	public void SetSubMesh(int index, SubMeshDescriptor desc, MeshUpdateFlags flags = 0) { }

	[FreeFunction("MeshScripting::GetSubMesh", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D6CE9C Offset: 0x8D6CE9C VA: 0x8D6CE9C
	public SubMeshDescriptor GetSubMesh(int index) { }

	[FreeFunction("MeshScripting::SetAllSubMeshesAtOnceFromArray", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D6CF8C Offset: 0x8D6CF8C VA: 0x8D6CF8C
	private void SetAllSubMeshesAtOnceFromArray(SubMeshDescriptor[] desc, int start, int count, MeshUpdateFlags flags = 0) { }

	[FreeFunction("MeshScripting::SetAllSubMeshesAtOnceFromNativeArray", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D6D014 Offset: 0x8D6D014 VA: 0x8D6D014
	private void SetAllSubMeshesAtOnceFromNativeArray(IntPtr desc, int start, int count, MeshUpdateFlags flags = 0) { }

	// RVA: 0x8D6D09C Offset: 0x8D6D09C VA: 0x8D6D09C
	public Bounds get_bounds() { }

	// RVA: 0x8D6D178 Offset: 0x8D6D178 VA: 0x8D6D178
	public void set_bounds(Bounds value) { }

	[NativeMethod("SetIsBoxCollider")]
	// RVA: 0x8D6D240 Offset: 0x8D6D240 VA: 0x8D6D240
	public void set_isBoxCollider(bool value) { }

	[NativeMethod("Clear")]
	// RVA: 0x8D6D2A4 Offset: 0x8D6D2A4 VA: 0x8D6D2A4
	private void ClearImpl(bool keepVertexLayout) { }

	[NativeMethod("RecalculateBounds")]
	// RVA: 0x8D6D308 Offset: 0x8D6D308 VA: 0x8D6D308
	private void RecalculateBoundsImpl(MeshUpdateFlags flags) { }

	[NativeMethod("RecalculateNormals")]
	// RVA: 0x8D6D36C Offset: 0x8D6D36C VA: 0x8D6D36C
	private void RecalculateNormalsImpl(MeshUpdateFlags flags) { }

	[NativeMethod("RecalculateTangents")]
	// RVA: 0x8D6D3D0 Offset: 0x8D6D3D0 VA: 0x8D6D3D0
	private void RecalculateTangentsImpl(MeshUpdateFlags flags) { }

	[NativeMethod("MarkDynamic")]
	// RVA: 0x8D6D434 Offset: 0x8D6D434 VA: 0x8D6D434
	private void MarkDynamicImpl() { }

	[NativeMethod("MarkModified")]
	// RVA: 0x8D6D484 Offset: 0x8D6D484 VA: 0x8D6D484
	public void MarkModified() { }

	[NativeMethod("UploadMeshData")]
	// RVA: 0x8D6D4D4 Offset: 0x8D6D4D4 VA: 0x8D6D4D4
	private void UploadMeshDataImpl(bool markNoLongerReadable) { }

	[FreeFunction(Name = "MeshScripting::GetPrimitiveType", HasExplicitThis = true)]
	// RVA: 0x8D6D538 Offset: 0x8D6D538 VA: 0x8D6D538
	private MeshTopology GetTopologyImpl(int submesh) { }

	[NativeMethod("RecalculateMeshMetric")]
	// RVA: 0x8D6D59C Offset: 0x8D6D59C VA: 0x8D6D59C
	private void RecalculateUVDistributionMetricImpl(int uvSetIndex, float uvAreaThreshold) { }

	[NativeMethod("RecalculateMeshMetrics")]
	// RVA: 0x8D6D614 Offset: 0x8D6D614 VA: 0x8D6D614
	private void RecalculateUVDistributionMetricsImpl(float uvAreaThreshold) { }

	[NativeMethod("GetMeshMetric")]
	// RVA: 0x8D6D678 Offset: 0x8D6D678 VA: 0x8D6D678
	public float GetUVDistributionMetric(int uvSetIndex) { }

	[NativeMethod(Name = "MeshScripting::CombineMeshes", IsFreeFunction = true, ThrowsException = true, HasExplicitThis = true)]
	// RVA: 0x8D6D6DC Offset: 0x8D6D6DC VA: 0x8D6D6DC
	private void CombineMeshesImpl(CombineInstance[] combine, bool mergeSubMeshes, bool useMatrices, bool hasLightmapData) { }

	[NativeMethod("Optimize")]
	// RVA: 0x8D6D764 Offset: 0x8D6D764 VA: 0x8D6D764
	private void OptimizeImpl() { }

	[NativeMethod("OptimizeIndexBuffers")]
	// RVA: 0x8D6D7B4 Offset: 0x8D6D7B4 VA: 0x8D6D7B4
	private void OptimizeIndexBuffersImpl() { }

	[NativeMethod("OptimizeReorderVertexBuffer")]
	// RVA: 0x8D6D804 Offset: 0x8D6D804 VA: 0x8D6D804
	private void OptimizeReorderVertexBufferImpl() { }

	// RVA: 0x8D6D854 Offset: 0x8D6D854 VA: 0x8D6D854
	internal static VertexAttribute GetUVChannel(int uvIndex) { }

	// RVA: 0x8D6D8CC Offset: 0x8D6D8CC VA: 0x8D6D8CC
	internal static int DefaultDimensionForChannel(VertexAttribute channel) { }

	// RVA: -1 Offset: -1
	private T[] GetAllocArrayFromChannel<T>(VertexAttribute channel, VertexAttributeFormat format, int dim) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796A8B0 Offset: 0x796A8B0 VA: 0x796A8B0
	|-Mesh.GetAllocArrayFromChannel<Color>
	|
	|-RVA: 0x796AA40 Offset: 0x796AA40 VA: 0x796AA40
	|-Mesh.GetAllocArrayFromChannel<Color32>
	|
	|-RVA: 0x796ABD0 Offset: 0x796ABD0 VA: 0x796ABD0
	|-Mesh.GetAllocArrayFromChannel<Vector2>
	|
	|-RVA: 0x796AD60 Offset: 0x796AD60 VA: 0x796AD60
	|-Mesh.GetAllocArrayFromChannel<Vector3>
	|
	|-RVA: 0x796AEF0 Offset: 0x796AEF0 VA: 0x796AEF0
	|-Mesh.GetAllocArrayFromChannel<Vector4>
	|
	|-RVA: 0x796B080 Offset: 0x796B080 VA: 0x796B080
	|-Mesh.GetAllocArrayFromChannel<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	private T[] GetAllocArrayFromChannel<T>(VertexAttribute channel) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796A634 Offset: 0x796A634 VA: 0x796A634
	|-Mesh.GetAllocArrayFromChannel<Color>
	|
	|-RVA: 0x796A6A8 Offset: 0x796A6A8 VA: 0x796A6A8
	|-Mesh.GetAllocArrayFromChannel<Vector2>
	|
	|-RVA: 0x796A71C Offset: 0x796A71C VA: 0x796A71C
	|-Mesh.GetAllocArrayFromChannel<Vector3>
	|
	|-RVA: 0x796A790 Offset: 0x796A790 VA: 0x796A790
	|-Mesh.GetAllocArrayFromChannel<Vector4>
	|
	|-RVA: 0x796A804 Offset: 0x796A804 VA: 0x796A804
	|-Mesh.GetAllocArrayFromChannel<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8D6D96C Offset: 0x8D6D96C VA: 0x8D6D96C
	private void SetSizedArrayForChannel(VertexAttribute channel, VertexAttributeFormat format, int dim, Array values, int valuesArrayLength, int valuesStart, int valuesCount, MeshUpdateFlags flags) { }

	// RVA: 0x8D6DC20 Offset: 0x8D6DC20 VA: 0x8D6DC20
	private void SetSizedNativeArrayForChannel(VertexAttribute channel, VertexAttributeFormat format, int dim, IntPtr values, int valuesArrayLength, int valuesStart, int valuesCount, MeshUpdateFlags flags) { }

	// RVA: -1 Offset: -1
	private void SetArrayForChannel<T>(VertexAttribute channel, VertexAttributeFormat format, int dim, T[] values, MeshUpdateFlags flags = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796C4B8 Offset: 0x796C4B8 VA: 0x796C4B8
	|-Mesh.SetArrayForChannel<Color32>
	|
	|-RVA: 0x796C538 Offset: 0x796C538 VA: 0x796C538
	|-Mesh.SetArrayForChannel<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	private void SetArrayForChannel<T>(VertexAttribute channel, T[] values, MeshUpdateFlags flags = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796C210 Offset: 0x796C210 VA: 0x796C210
	|-Mesh.SetArrayForChannel<Color>
	|
	|-RVA: 0x796C298 Offset: 0x796C298 VA: 0x796C298
	|-Mesh.SetArrayForChannel<Vector2>
	|
	|-RVA: 0x796C320 Offset: 0x796C320 VA: 0x796C320
	|-Mesh.SetArrayForChannel<Vector3>
	|
	|-RVA: 0x796C3A8 Offset: 0x796C3A8 VA: 0x796C3A8
	|-Mesh.SetArrayForChannel<Vector4>
	|
	|-RVA: 0x796C430 Offset: 0x796C430 VA: 0x796C430
	|-Mesh.SetArrayForChannel<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	private void SetListForChannel<T>(VertexAttribute channel, VertexAttributeFormat format, int dim, List<T> values, int start, int length, MeshUpdateFlags flags) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796D8C8 Offset: 0x796D8C8 VA: 0x796D8C8
	|-Mesh.SetListForChannel<Color32>
	|
	|-RVA: 0x796D9CC Offset: 0x796D9CC VA: 0x796D9CC
	|-Mesh.SetListForChannel<Vector2>
	|
	|-RVA: 0x796DAD0 Offset: 0x796DAD0 VA: 0x796DAD0
	|-Mesh.SetListForChannel<Vector3>
	|
	|-RVA: 0x796DBD4 Offset: 0x796DBD4 VA: 0x796DBD4
	|-Mesh.SetListForChannel<Vector4>
	|
	|-RVA: 0x796DCD8 Offset: 0x796DCD8 VA: 0x796DCD8
	|-Mesh.SetListForChannel<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	private void SetListForChannel<T>(VertexAttribute channel, List<T> values, int start, int length, MeshUpdateFlags flags) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796D4A4 Offset: 0x796D4A4 VA: 0x796D4A4
	|-Mesh.SetListForChannel<Color>
	|
	|-RVA: 0x796D5B0 Offset: 0x796D5B0 VA: 0x796D5B0
	|-Mesh.SetListForChannel<Vector3>
	|
	|-RVA: 0x796D6BC Offset: 0x796D6BC VA: 0x796D6BC
	|-Mesh.SetListForChannel<Vector4>
	|
	|-RVA: 0x796D7C8 Offset: 0x796D7C8 VA: 0x796D7C8
	|-Mesh.SetListForChannel<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	private void GetListForChannel<T>(List<T> buffer, int capacity, VertexAttribute channel, int dim) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796B210 Offset: 0x796B210 VA: 0x796B210
	|-Mesh.GetListForChannel<Color>
	|
	|-RVA: 0x796B29C Offset: 0x796B29C VA: 0x796B29C
	|-Mesh.GetListForChannel<Vector2>
	|
	|-RVA: 0x796B328 Offset: 0x796B328 VA: 0x796B328
	|-Mesh.GetListForChannel<Vector3>
	|
	|-RVA: 0x796B3B4 Offset: 0x796B3B4 VA: 0x796B3B4
	|-Mesh.GetListForChannel<Vector4>
	|
	|-RVA: 0x796B440 Offset: 0x796B440 VA: 0x796B440
	|-Mesh.GetListForChannel<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	private void GetListForChannel<T>(List<T> buffer, int capacity, VertexAttribute channel, int dim, VertexAttributeFormat channelType) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796B500 Offset: 0x796B500 VA: 0x796B500
	|-Mesh.GetListForChannel<Color>
	|
	|-RVA: 0x796B62C Offset: 0x796B62C VA: 0x796B62C
	|-Mesh.GetListForChannel<Color32>
	|
	|-RVA: 0x796B758 Offset: 0x796B758 VA: 0x796B758
	|-Mesh.GetListForChannel<Vector2>
	|
	|-RVA: 0x796B884 Offset: 0x796B884 VA: 0x796B884
	|-Mesh.GetListForChannel<Vector3>
	|
	|-RVA: 0x796B9B0 Offset: 0x796B9B0 VA: 0x796B9B0
	|-Mesh.GetListForChannel<Vector4>
	|
	|-RVA: 0x796BADC Offset: 0x796BADC VA: 0x796BADC
	|-Mesh.GetListForChannel<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8D6DEC8 Offset: 0x8D6DEC8 VA: 0x8D6DEC8
	public Vector3[] get_vertices() { }

	// RVA: 0x8D6DF24 Offset: 0x8D6DF24 VA: 0x8D6DF24
	public void set_vertices(Vector3[] value) { }

	// RVA: 0x8D6DF8C Offset: 0x8D6DF8C VA: 0x8D6DF8C
	public Vector3[] get_normals() { }

	// RVA: 0x8D6DFE8 Offset: 0x8D6DFE8 VA: 0x8D6DFE8
	public void set_normals(Vector3[] value) { }

	// RVA: 0x8D6E050 Offset: 0x8D6E050 VA: 0x8D6E050
	public Vector4[] get_tangents() { }

	// RVA: 0x8D6E0AC Offset: 0x8D6E0AC VA: 0x8D6E0AC
	public void set_tangents(Vector4[] value) { }

	// RVA: 0x8D6E114 Offset: 0x8D6E114 VA: 0x8D6E114
	public Vector2[] get_uv() { }

	// RVA: 0x8D6E170 Offset: 0x8D6E170 VA: 0x8D6E170
	public void set_uv(Vector2[] value) { }

	// RVA: 0x8D6E1D8 Offset: 0x8D6E1D8 VA: 0x8D6E1D8
	public Vector2[] get_uv2() { }

	// RVA: 0x8D6E234 Offset: 0x8D6E234 VA: 0x8D6E234
	public void set_uv2(Vector2[] value) { }

	// RVA: 0x8D6E29C Offset: 0x8D6E29C VA: 0x8D6E29C
	public Vector2[] get_uv3() { }

	// RVA: 0x8D6E2F8 Offset: 0x8D6E2F8 VA: 0x8D6E2F8
	public void set_uv3(Vector2[] value) { }

	// RVA: 0x8D6E360 Offset: 0x8D6E360 VA: 0x8D6E360
	public Vector2[] get_uv4() { }

	// RVA: 0x8D6E3BC Offset: 0x8D6E3BC VA: 0x8D6E3BC
	public void set_uv4(Vector2[] value) { }

	// RVA: 0x8D6E424 Offset: 0x8D6E424 VA: 0x8D6E424
	public Vector2[] get_uv5() { }

	// RVA: 0x8D6E480 Offset: 0x8D6E480 VA: 0x8D6E480
	public void set_uv5(Vector2[] value) { }

	// RVA: 0x8D6E4E8 Offset: 0x8D6E4E8 VA: 0x8D6E4E8
	public Vector2[] get_uv6() { }

	// RVA: 0x8D6E544 Offset: 0x8D6E544 VA: 0x8D6E544
	public void set_uv6(Vector2[] value) { }

	// RVA: 0x8D6E5AC Offset: 0x8D6E5AC VA: 0x8D6E5AC
	public Vector2[] get_uv7() { }

	// RVA: 0x8D6E608 Offset: 0x8D6E608 VA: 0x8D6E608
	public void set_uv7(Vector2[] value) { }

	// RVA: 0x8D6E670 Offset: 0x8D6E670 VA: 0x8D6E670
	public Vector2[] get_uv8() { }

	// RVA: 0x8D6E6CC Offset: 0x8D6E6CC VA: 0x8D6E6CC
	public void set_uv8(Vector2[] value) { }

	// RVA: 0x8D6E734 Offset: 0x8D6E734 VA: 0x8D6E734
	public Color[] get_colors() { }

	// RVA: 0x8D6E790 Offset: 0x8D6E790 VA: 0x8D6E790
	public void set_colors(Color[] value) { }

	// RVA: 0x8D6E7F8 Offset: 0x8D6E7F8 VA: 0x8D6E7F8
	public Color32[] get_colors32() { }

	// RVA: 0x8D6E85C Offset: 0x8D6E85C VA: 0x8D6E85C
	public void set_colors32(Color32[] value) { }

	// RVA: 0x8D6E8CC Offset: 0x8D6E8CC VA: 0x8D6E8CC
	public void GetVertices(List<Vector3> vertices) { }

	// RVA: 0x8D6E9BC Offset: 0x8D6E9BC VA: 0x8D6E9BC
	public void SetVertices(List<Vector3> inVertices) { }

	[ExcludeFromDocs]
	// RVA: 0x8D6EA68 Offset: 0x8D6EA68 VA: 0x8D6EA68
	public void SetVertices(List<Vector3> inVertices, int start, int length) { }

	// RVA: 0x8D6EAE8 Offset: 0x8D6EAE8 VA: 0x8D6EAE8
	public void SetVertices(List<Vector3> inVertices, int start, int length, MeshUpdateFlags flags) { }

	// RVA: 0x8D6EB74 Offset: 0x8D6EB74 VA: 0x8D6EB74
	public void SetVertices(Vector3[] inVertices) { }

	[ExcludeFromDocs]
	// RVA: 0x8D6EBE8 Offset: 0x8D6EBE8 VA: 0x8D6EBE8
	public void SetVertices(Vector3[] inVertices, int start, int length) { }

	// RVA: 0x8D6EC54 Offset: 0x8D6EC54 VA: 0x8D6EC54
	public void SetVertices(Vector3[] inVertices, int start, int length, MeshUpdateFlags flags) { }

	// RVA: -1 Offset: -1
	public void SetVertices<T>(NativeArray<T> inVertices) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796FAE8 Offset: 0x796FAE8 VA: 0x796FAE8
	|-Mesh.SetVertices<__Il2CppFullySharedGenericStructType>
	*/

	[ExcludeFromDocs]
	// RVA: -1 Offset: -1
	public void SetVertices<T>(NativeArray<T> inVertices, int start, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796FBE8 Offset: 0x796FBE8 VA: 0x796FBE8
	|-Mesh.SetVertices<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: -1 Offset: -1
	public void SetVertices<T>(NativeArray<T> inVertices, int start, int length, MeshUpdateFlags flags) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796FCA8 Offset: 0x796FCA8 VA: 0x796FCA8
	|-Mesh.SetVertices<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: 0x8D6ECCC Offset: 0x8D6ECCC VA: 0x8D6ECCC
	public void GetNormals(List<Vector3> normals) { }

	// RVA: 0x8D6EDBC Offset: 0x8D6EDBC VA: 0x8D6EDBC
	public void SetNormals(List<Vector3> inNormals) { }

	[ExcludeFromDocs]
	// RVA: 0x8D6EE68 Offset: 0x8D6EE68 VA: 0x8D6EE68
	public void SetNormals(List<Vector3> inNormals, int start, int length) { }

	// RVA: 0x8D6EEE8 Offset: 0x8D6EEE8 VA: 0x8D6EEE8
	public void SetNormals(List<Vector3> inNormals, int start, int length, MeshUpdateFlags flags) { }

	// RVA: 0x8D6EF74 Offset: 0x8D6EF74 VA: 0x8D6EF74
	public void SetNormals(Vector3[] inNormals) { }

	[ExcludeFromDocs]
	// RVA: 0x8D6EFE8 Offset: 0x8D6EFE8 VA: 0x8D6EFE8
	public void SetNormals(Vector3[] inNormals, int start, int length) { }

	// RVA: 0x8D6F054 Offset: 0x8D6F054 VA: 0x8D6F054
	public void SetNormals(Vector3[] inNormals, int start, int length, MeshUpdateFlags flags) { }

	// RVA: -1 Offset: -1
	public void SetNormals<T>(NativeArray<T> inNormals) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796DDD0 Offset: 0x796DDD0 VA: 0x796DDD0
	|-Mesh.SetNormals<__Il2CppFullySharedGenericStructType>
	*/

	[ExcludeFromDocs]
	// RVA: -1 Offset: -1
	public void SetNormals<T>(NativeArray<T> inNormals, int start, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796DED0 Offset: 0x796DED0 VA: 0x796DED0
	|-Mesh.SetNormals<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: -1 Offset: -1
	public void SetNormals<T>(NativeArray<T> inNormals, int start, int length, MeshUpdateFlags flags) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796DF90 Offset: 0x796DF90 VA: 0x796DF90
	|-Mesh.SetNormals<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: 0x8D6F0CC Offset: 0x8D6F0CC VA: 0x8D6F0CC
	public void GetTangents(List<Vector4> tangents) { }

	// RVA: 0x8D6F1BC Offset: 0x8D6F1BC VA: 0x8D6F1BC
	public void SetTangents(List<Vector4> inTangents) { }

	[ExcludeFromDocs]
	// RVA: 0x8D6F268 Offset: 0x8D6F268 VA: 0x8D6F268
	public void SetTangents(List<Vector4> inTangents, int start, int length) { }

	// RVA: 0x8D6F2E8 Offset: 0x8D6F2E8 VA: 0x8D6F2E8
	public void SetTangents(List<Vector4> inTangents, int start, int length, MeshUpdateFlags flags) { }

	// RVA: 0x8D6F374 Offset: 0x8D6F374 VA: 0x8D6F374
	public void SetTangents(Vector4[] inTangents) { }

	[ExcludeFromDocs]
	// RVA: 0x8D6F3E8 Offset: 0x8D6F3E8 VA: 0x8D6F3E8
	public void SetTangents(Vector4[] inTangents, int start, int length) { }

	// RVA: 0x8D6F454 Offset: 0x8D6F454 VA: 0x8D6F454
	public void SetTangents(Vector4[] inTangents, int start, int length, MeshUpdateFlags flags) { }

	// RVA: -1 Offset: -1
	public void SetTangents<T>(NativeArray<T> inTangents) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796E550 Offset: 0x796E550 VA: 0x796E550
	|-Mesh.SetTangents<__Il2CppFullySharedGenericStructType>
	*/

	[ExcludeFromDocs]
	// RVA: -1 Offset: -1
	public void SetTangents<T>(NativeArray<T> inTangents, int start, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796E650 Offset: 0x796E650 VA: 0x796E650
	|-Mesh.SetTangents<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: -1 Offset: -1
	public void SetTangents<T>(NativeArray<T> inTangents, int start, int length, MeshUpdateFlags flags) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796E710 Offset: 0x796E710 VA: 0x796E710
	|-Mesh.SetTangents<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: 0x8D6F4CC Offset: 0x8D6F4CC VA: 0x8D6F4CC
	public void GetColors(List<Color> colors) { }

	// RVA: 0x8D6F5BC Offset: 0x8D6F5BC VA: 0x8D6F5BC
	public void SetColors(List<Color> inColors) { }

	[ExcludeFromDocs]
	// RVA: 0x8D6F668 Offset: 0x8D6F668 VA: 0x8D6F668
	public void SetColors(List<Color> inColors, int start, int length) { }

	// RVA: 0x8D6F6E8 Offset: 0x8D6F6E8 VA: 0x8D6F6E8
	public void SetColors(List<Color> inColors, int start, int length, MeshUpdateFlags flags) { }

	// RVA: 0x8D6F774 Offset: 0x8D6F774 VA: 0x8D6F774
	public void SetColors(Color[] inColors) { }

	[ExcludeFromDocs]
	// RVA: 0x8D6F7E8 Offset: 0x8D6F7E8 VA: 0x8D6F7E8
	public void SetColors(Color[] inColors, int start, int length) { }

	// RVA: 0x8D6F854 Offset: 0x8D6F854 VA: 0x8D6F854
	public void SetColors(Color[] inColors, int start, int length, MeshUpdateFlags flags) { }

	// RVA: 0x8D6F8CC Offset: 0x8D6F8CC VA: 0x8D6F8CC
	public void GetColors(List<Color32> colors) { }

	// RVA: 0x8D6F9C0 Offset: 0x8D6F9C0 VA: 0x8D6F9C0
	public void SetColors(List<Color32> inColors) { }

	[ExcludeFromDocs]
	// RVA: 0x8D6FA84 Offset: 0x8D6FA84 VA: 0x8D6FA84
	public void SetColors(List<Color32> inColors, int start, int length) { }

	// RVA: 0x8D6FB1C Offset: 0x8D6FB1C VA: 0x8D6FB1C
	public void SetColors(List<Color32> inColors, int start, int length, MeshUpdateFlags flags) { }

	// RVA: 0x8D6FBC0 Offset: 0x8D6FBC0 VA: 0x8D6FBC0
	public void SetColors(Color32[] inColors) { }

	[ExcludeFromDocs]
	// RVA: 0x8D6FC34 Offset: 0x8D6FC34 VA: 0x8D6FC34
	public void SetColors(Color32[] inColors, int start, int length) { }

	// RVA: 0x8D6FCA0 Offset: 0x8D6FCA0 VA: 0x8D6FCA0
	public void SetColors(Color32[] inColors, int start, int length, MeshUpdateFlags flags) { }

	// RVA: -1 Offset: -1
	public void SetColors<T>(NativeArray<T> inColors) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796C5B8 Offset: 0x796C5B8 VA: 0x796C5B8
	|-Mesh.SetColors<__Il2CppFullySharedGenericStructType>
	*/

	[ExcludeFromDocs]
	// RVA: -1 Offset: -1
	public void SetColors<T>(NativeArray<T> inColors, int start, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796C6B8 Offset: 0x796C6B8 VA: 0x796C6B8
	|-Mesh.SetColors<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: -1 Offset: -1
	public void SetColors<T>(NativeArray<T> inColors, int start, int length, MeshUpdateFlags flags) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796C778 Offset: 0x796C778 VA: 0x796C778
	|-Mesh.SetColors<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: -1 Offset: -1
	private void SetUvsImpl<T>(int uvIndex, int dim, List<T> uvs, int start, int length, MeshUpdateFlags flags) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796ED38 Offset: 0x796ED38 VA: 0x796ED38
	|-Mesh.SetUvsImpl<Vector2>
	|
	|-RVA: 0x796EE64 Offset: 0x796EE64 VA: 0x796EE64
	|-Mesh.SetUvsImpl<Vector3>
	|
	|-RVA: 0x796EF90 Offset: 0x796EF90 VA: 0x796EF90
	|-Mesh.SetUvsImpl<Vector4>
	|
	|-RVA: 0x796F0BC Offset: 0x796F0BC VA: 0x796F0BC
	|-Mesh.SetUvsImpl<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8D6FD18 Offset: 0x8D6FD18 VA: 0x8D6FD18
	public void SetUVs(int channel, List<Vector2> uvs) { }

	// RVA: 0x8D6FE5C Offset: 0x8D6FE5C VA: 0x8D6FE5C
	public void SetUVs(int channel, List<Vector3> uvs) { }

	// RVA: 0x8D6FFA0 Offset: 0x8D6FFA0 VA: 0x8D6FFA0
	public void SetUVs(int channel, List<Vector4> uvs) { }

	[ExcludeFromDocs]
	// RVA: 0x8D6FDCC Offset: 0x8D6FDCC VA: 0x8D6FDCC
	public void SetUVs(int channel, List<Vector2> uvs, int start, int length) { }

	// RVA: 0x8D700E4 Offset: 0x8D700E4 VA: 0x8D700E4
	public void SetUVs(int channel, List<Vector2> uvs, int start, int length, MeshUpdateFlags flags) { }

	[ExcludeFromDocs]
	// RVA: 0x8D6FF10 Offset: 0x8D6FF10 VA: 0x8D6FF10
	public void SetUVs(int channel, List<Vector3> uvs, int start, int length) { }

	// RVA: 0x8D70178 Offset: 0x8D70178 VA: 0x8D70178
	public void SetUVs(int channel, List<Vector3> uvs, int start, int length, MeshUpdateFlags flags) { }

	[ExcludeFromDocs]
	// RVA: 0x8D70054 Offset: 0x8D70054 VA: 0x8D70054
	public void SetUVs(int channel, List<Vector4> uvs, int start, int length) { }

	// RVA: 0x8D7020C Offset: 0x8D7020C VA: 0x8D7020C
	public void SetUVs(int channel, List<Vector4> uvs, int start, int length, MeshUpdateFlags flags) { }

	// RVA: 0x8D702A0 Offset: 0x8D702A0 VA: 0x8D702A0
	private void SetUvsImpl(int uvIndex, int dim, Array uvs, int arrayStart, int arraySize, MeshUpdateFlags flags) { }

	// RVA: 0x8D703AC Offset: 0x8D703AC VA: 0x8D703AC
	public void SetUVs(int channel, Vector2[] uvs) { }

	// RVA: 0x8D70418 Offset: 0x8D70418 VA: 0x8D70418
	public void SetUVs(int channel, Vector3[] uvs) { }

	// RVA: 0x8D70484 Offset: 0x8D70484 VA: 0x8D70484
	public void SetUVs(int channel, Vector4[] uvs) { }

	[ExcludeFromDocs]
	// RVA: 0x8D70400 Offset: 0x8D70400 VA: 0x8D70400
	public void SetUVs(int channel, Vector2[] uvs, int start, int length) { }

	// RVA: 0x8D704F0 Offset: 0x8D704F0 VA: 0x8D704F0
	public void SetUVs(int channel, Vector2[] uvs, int start, int length, MeshUpdateFlags flags) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7046C Offset: 0x8D7046C VA: 0x8D7046C
	public void SetUVs(int channel, Vector3[] uvs, int start, int length) { }

	// RVA: 0x8D70508 Offset: 0x8D70508 VA: 0x8D70508
	public void SetUVs(int channel, Vector3[] uvs, int start, int length, MeshUpdateFlags flags) { }

	[ExcludeFromDocs]
	// RVA: 0x8D704D8 Offset: 0x8D704D8 VA: 0x8D704D8
	public void SetUVs(int channel, Vector4[] uvs, int start, int length) { }

	// RVA: 0x8D70520 Offset: 0x8D70520 VA: 0x8D70520
	public void SetUVs(int channel, Vector4[] uvs, int start, int length, MeshUpdateFlags flags) { }

	// RVA: -1 Offset: -1
	public void SetUVs<T>(int channel, NativeArray<T> uvs) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796E8D8 Offset: 0x796E8D8 VA: 0x796E8D8
	|-Mesh.SetUVs<__Il2CppFullySharedGenericStructType>
	*/

	[ExcludeFromDocs]
	// RVA: -1 Offset: -1
	public void SetUVs<T>(int channel, NativeArray<T> uvs, int start, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796E9E0 Offset: 0x796E9E0 VA: 0x796E9E0
	|-Mesh.SetUVs<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: -1 Offset: -1
	public void SetUVs<T>(int channel, NativeArray<T> uvs, int start, int length, MeshUpdateFlags flags) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796EAB0 Offset: 0x796EAB0 VA: 0x796EAB0
	|-Mesh.SetUVs<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: -1 Offset: -1
	private void GetUVsImpl<T>(int uvIndex, List<T> uvs, int dim) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796BC58 Offset: 0x796BC58 VA: 0x796BC58
	|-Mesh.GetUVsImpl<Vector2>
	|
	|-RVA: 0x796BDC8 Offset: 0x796BDC8 VA: 0x796BDC8
	|-Mesh.GetUVsImpl<Vector3>
	|
	|-RVA: 0x796BF38 Offset: 0x796BF38 VA: 0x796BF38
	|-Mesh.GetUVsImpl<Vector4>
	|
	|-RVA: 0x796C0A8 Offset: 0x796C0A8 VA: 0x796C0A8
	|-Mesh.GetUVsImpl<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8D70538 Offset: 0x8D70538 VA: 0x8D70538
	public void GetUVs(int channel, List<Vector2> uvs) { }

	// RVA: 0x8D705AC Offset: 0x8D705AC VA: 0x8D705AC
	public void GetUVs(int channel, List<Vector3> uvs) { }

	// RVA: 0x8D70620 Offset: 0x8D70620 VA: 0x8D70620
	public void GetUVs(int channel, List<Vector4> uvs) { }

	// RVA: 0x8D70694 Offset: 0x8D70694 VA: 0x8D70694
	public int get_vertexAttributeCount() { }

	// RVA: 0x8D706E4 Offset: 0x8D706E4 VA: 0x8D706E4
	public VertexAttributeDescriptor[] GetVertexAttributes() { }

	// RVA: 0x8D70790 Offset: 0x8D70790 VA: 0x8D70790
	public int GetVertexAttributes(VertexAttributeDescriptor[] attributes) { }

	// RVA: 0x8D707F4 Offset: 0x8D707F4 VA: 0x8D707F4
	public int GetVertexAttributes(List<VertexAttributeDescriptor> attributes) { }

	// RVA: 0x8D70858 Offset: 0x8D70858 VA: 0x8D70858
	public void SetVertexBufferParams(int vertexCount, VertexAttributeDescriptor[] attributes) { }

	// RVA: 0x8D708C4 Offset: 0x8D708C4 VA: 0x8D708C4
	public void SetVertexBufferParams(int vertexCount, NativeArray<VertexAttributeDescriptor> attributes) { }

	// RVA: -1 Offset: -1
	public void SetVertexBufferData<T>(NativeArray<T> data, int dataStart, int meshBufferStart, int count, int stream = 0, MeshUpdateFlags flags = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796F598 Offset: 0x796F598 VA: 0x796F598
	|-Mesh.SetVertexBufferData<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: -1 Offset: -1
	public void SetVertexBufferData<T>(T[] data, int dataStart, int meshBufferStart, int count, int stream = 0, MeshUpdateFlags flags = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796F85C Offset: 0x796F85C VA: 0x796F85C
	|-Mesh.SetVertexBufferData<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: -1 Offset: -1
	public void SetVertexBufferData<T>(List<T> data, int dataStart, int meshBufferStart, int count, int stream = 0, MeshUpdateFlags flags = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796F214 Offset: 0x796F214 VA: 0x796F214
	|-Mesh.SetVertexBufferData<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: 0x8D70970 Offset: 0x8D70970 VA: 0x8D70970
	public static Mesh.MeshDataArray AcquireReadOnlyMeshData(Mesh mesh) { }

	// RVA: 0x8D709C0 Offset: 0x8D709C0 VA: 0x8D709C0
	public static Mesh.MeshDataArray AcquireReadOnlyMeshData(Mesh[] meshes) { }

	// RVA: 0x8D70A7C Offset: 0x8D70A7C VA: 0x8D70A7C
	public static Mesh.MeshDataArray AcquireReadOnlyMeshData(List<Mesh> meshes) { }

	// RVA: 0x8D70B84 Offset: 0x8D70B84 VA: 0x8D70B84
	public static Mesh.MeshDataArray AllocateWritableMeshData(int meshCount) { }

	// RVA: 0x8D70BD0 Offset: 0x8D70BD0 VA: 0x8D70BD0
	public static Mesh.MeshDataArray AcquireWritableMeshData(Mesh mesh) { }

	// RVA: 0x8D70CFC Offset: 0x8D70CFC VA: 0x8D70CFC
	public void NotifyMeshDataModified(MeshUpdateFlags flags = 0) { }

	// RVA: 0x8D70DD8 Offset: 0x8D70DD8 VA: 0x8D70DD8
	public static void ApplyAndDisposeWritableMeshData(Mesh.MeshDataArray data, Mesh mesh, MeshUpdateFlags flags = 0) { }

	// RVA: 0x8D70FD8 Offset: 0x8D70FD8 VA: 0x8D70FD8
	public static void ApplyAndDisposeWritableMeshData(Mesh.MeshDataArray data, Mesh[] meshes, MeshUpdateFlags flags = 0) { }

	// RVA: 0x8D71194 Offset: 0x8D71194 VA: 0x8D71194
	public static void ApplyAndDisposeWritableMeshData(Mesh.MeshDataArray data, List<Mesh> meshes, MeshUpdateFlags flags = 0) { }

	// RVA: 0x8D713A0 Offset: 0x8D713A0 VA: 0x8D713A0
	public GraphicsBuffer GetVertexBuffer(int index) { }

	// RVA: 0x8D714A8 Offset: 0x8D714A8 VA: 0x8D714A8
	public GraphicsBuffer GetIndexBuffer() { }

	// RVA: 0x8D715A4 Offset: 0x8D715A4 VA: 0x8D715A4
	public GraphicsBuffer GetBoneWeightBuffer(SkinWeights layout) { }

	// RVA: 0x8D7188C Offset: 0x8D7188C VA: 0x8D7188C
	public GraphicsBuffer GetBlendShapeBuffer(BlendShapeBufferLayout layout) { }

	// RVA: 0x8D719F4 Offset: 0x8D719F4 VA: 0x8D719F4
	public GraphicsBuffer GetBlendShapeBuffer() { }

	// RVA: 0x8D71B58 Offset: 0x8D71B58 VA: 0x8D71B58
	public BlendShapeBufferRange GetBlendShapeBufferRange(int blendShapeIndex) { }

	// RVA: 0x8D71CDC Offset: 0x8D71CDC VA: 0x8D71CDC
	private void PrintErrorCantAccessIndices() { }

	// RVA: 0x8D71D88 Offset: 0x8D71D88 VA: 0x8D71D88
	private bool CheckCanAccessSubmesh(int submesh, bool errorAboutTriangles) { }

	// RVA: 0x8D71F90 Offset: 0x8D71F90 VA: 0x8D71F90
	private bool CheckCanAccessSubmeshTriangles(int submesh) { }

	// RVA: 0x8D71F98 Offset: 0x8D71F98 VA: 0x8D71F98
	private bool CheckCanAccessSubmeshIndices(int submesh) { }

	// RVA: 0x8D71FA0 Offset: 0x8D71FA0 VA: 0x8D71FA0
	public int[] get_triangles() { }

	// RVA: 0x8D720EC Offset: 0x8D720EC VA: 0x8D720EC
	public void set_triangles(int[] value) { }

	// RVA: 0x8D72314 Offset: 0x8D72314 VA: 0x8D72314
	public int[] GetTriangles(int submesh) { }

	// RVA: 0x8D723BC Offset: 0x8D723BC VA: 0x8D723BC
	public int[] GetTriangles(int submesh, bool applyBaseVertex) { }

	// RVA: 0x8D72468 Offset: 0x8D72468 VA: 0x8D72468
	public void GetTriangles(List<int> triangles, int submesh) { }

	// RVA: 0x8D72470 Offset: 0x8D72470 VA: 0x8D72470
	public void GetTriangles(List<int> triangles, int submesh, bool applyBaseVertex) { }

	// RVA: 0x8D72644 Offset: 0x8D72644 VA: 0x8D72644
	public void GetTriangles(List<ushort> triangles, int submesh, bool applyBaseVertex = true) { }

	[ExcludeFromDocs]
	// RVA: 0x8D72818 Offset: 0x8D72818 VA: 0x8D72818
	public int[] GetIndices(int submesh) { }

	// RVA: 0x8D728C0 Offset: 0x8D728C0 VA: 0x8D728C0
	public int[] GetIndices(int submesh, bool applyBaseVertex) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7296C Offset: 0x8D7296C VA: 0x8D7296C
	public void GetIndices(List<int> indices, int submesh) { }

	// RVA: 0x8D72974 Offset: 0x8D72974 VA: 0x8D72974
	public void GetIndices(List<int> indices, int submesh, bool applyBaseVertex) { }

	// RVA: 0x8D72C04 Offset: 0x8D72C04 VA: 0x8D72C04
	public void GetIndices(List<ushort> indices, int submesh, bool applyBaseVertex = true) { }

	// RVA: -1 Offset: -1
	public void SetIndexBufferData<T>(NativeArray<T> data, int dataStart, int meshBufferStart, int count, MeshUpdateFlags flags = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796CC8C Offset: 0x796CC8C VA: 0x796CC8C
	|-Mesh.SetIndexBufferData<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: -1 Offset: -1
	public void SetIndexBufferData<T>(T[] data, int dataStart, int meshBufferStart, int count, MeshUpdateFlags flags = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796CF08 Offset: 0x796CF08 VA: 0x796CF08
	|-Mesh.SetIndexBufferData<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: -1 Offset: -1
	public void SetIndexBufferData<T>(List<T> data, int dataStart, int meshBufferStart, int count, MeshUpdateFlags flags = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796C960 Offset: 0x796C960 VA: 0x796C960
	|-Mesh.SetIndexBufferData<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: 0x8D72DB0 Offset: 0x8D72DB0 VA: 0x8D72DB0
	public uint GetIndexStart(int submesh) { }

	// RVA: 0x8D72B20 Offset: 0x8D72B20 VA: 0x8D72B20
	public uint GetIndexCount(int submesh) { }

	// RVA: 0x8D72E94 Offset: 0x8D72E94 VA: 0x8D72E94
	public uint GetBaseVertex(int submesh) { }

	// RVA: 0x8D72F78 Offset: 0x8D72F78 VA: 0x8D72F78
	private void CheckIndicesArrayRange(int valuesLength, int start, int length) { }

	// RVA: 0x8D72268 Offset: 0x8D72268 VA: 0x8D72268
	private void SetTrianglesImpl(int submesh, IndexFormat indicesFormat, Array triangles, int trianglesArrayLength, int start, int length, bool calculateBounds, int baseVertex) { }

	[ExcludeFromDocs]
	// RVA: 0x8D73120 Offset: 0x8D73120 VA: 0x8D73120
	public void SetTriangles(int[] triangles, int submesh) { }

	[ExcludeFromDocs]
	// RVA: 0x8D732B8 Offset: 0x8D732B8 VA: 0x8D732B8
	public void SetTriangles(int[] triangles, int submesh, bool calculateBounds) { }

	// RVA: 0x8D731E4 Offset: 0x8D731E4 VA: 0x8D731E4
	public void SetTriangles(int[] triangles, int submesh, bool calculateBounds, int baseVertex) { }

	// RVA: 0x8D73380 Offset: 0x8D73380 VA: 0x8D73380
	public void SetTriangles(int[] triangles, int trianglesStart, int trianglesLength, int submesh, bool calculateBounds = true, int baseVertex = 0) { }

	// RVA: 0x8D73448 Offset: 0x8D73448 VA: 0x8D73448
	public void SetTriangles(ushort[] triangles, int submesh, bool calculateBounds = true, int baseVertex = 0) { }

	// RVA: 0x8D7351C Offset: 0x8D7351C VA: 0x8D7351C
	public void SetTriangles(ushort[] triangles, int trianglesStart, int trianglesLength, int submesh, bool calculateBounds = true, int baseVertex = 0) { }

	[ExcludeFromDocs]
	// RVA: 0x8D735E4 Offset: 0x8D735E4 VA: 0x8D735E4
	public void SetTriangles(List<int> triangles, int submesh) { }

	[ExcludeFromDocs]
	// RVA: 0x8D736FC Offset: 0x8D736FC VA: 0x8D736FC
	public void SetTriangles(List<int> triangles, int submesh, bool calculateBounds) { }

	// RVA: 0x8D73668 Offset: 0x8D73668 VA: 0x8D73668
	public void SetTriangles(List<int> triangles, int submesh, bool calculateBounds, int baseVertex) { }

	// RVA: 0x8D73784 Offset: 0x8D73784 VA: 0x8D73784
	public void SetTriangles(List<int> triangles, int trianglesStart, int trianglesLength, int submesh, bool calculateBounds = true, int baseVertex = 0) { }

	// RVA: 0x8D73890 Offset: 0x8D73890 VA: 0x8D73890
	public void SetTriangles(List<ushort> triangles, int submesh, bool calculateBounds = true, int baseVertex = 0) { }

	// RVA: 0x8D73924 Offset: 0x8D73924 VA: 0x8D73924
	public void SetTriangles(List<ushort> triangles, int trianglesStart, int trianglesLength, int submesh, bool calculateBounds = true, int baseVertex = 0) { }

	// RVA: 0x8D73A30 Offset: 0x8D73A30 VA: 0x8D73A30
	public void SetTriangles(List<int> triangles, int trianglesLen, int submesh, bool calculateBounds, int baseVertex) { }

	[ExcludeFromDocs]
	// RVA: 0x8D73B9C Offset: 0x8D73B9C VA: 0x8D73B9C
	public void SetIndices(int[] indices, MeshTopology topology, int submesh) { }

	[ExcludeFromDocs]
	// RVA: 0x8D73D3C Offset: 0x8D73D3C VA: 0x8D73D3C
	public void SetIndices(int[] indices, MeshTopology topology, int submesh, bool calculateBounds) { }

	// RVA: 0x8D73C64 Offset: 0x8D73C64 VA: 0x8D73C64
	public void SetIndices(int[] indices, MeshTopology topology, int submesh, bool calculateBounds, int baseVertex) { }

	// RVA: 0x8D73E10 Offset: 0x8D73E10 VA: 0x8D73E10
	public void SetIndices(int[] indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0) { }

	// RVA: 0x8D73EF4 Offset: 0x8D73EF4 VA: 0x8D73EF4
	public void SetIndices(ushort[] indices, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0) { }

	// RVA: 0x8D73FCC Offset: 0x8D73FCC VA: 0x8D73FCC
	public void SetIndices(ushort[] indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0) { }

	// RVA: -1 Offset: -1
	public void SetIndices<T>(NativeArray<T> indices, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796D144 Offset: 0x796D144 VA: 0x796D144
	|-Mesh.SetIndices<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: -1 Offset: -1
	public void SetIndices<T>(NativeArray<T> indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796D27C Offset: 0x796D27C VA: 0x796D27C
	|-Mesh.SetIndices<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: 0x8D740B0 Offset: 0x8D740B0 VA: 0x8D740B0
	public void SetIndices(List<int> indices, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0) { }

	// RVA: 0x8D74158 Offset: 0x8D74158 VA: 0x8D74158
	public void SetIndices(List<int> indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0) { }

	// RVA: 0x8D74278 Offset: 0x8D74278 VA: 0x8D74278
	public void SetIndices(List<ushort> indices, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0) { }

	// RVA: 0x8D74320 Offset: 0x8D74320 VA: 0x8D74320
	public void SetIndices(List<ushort> indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0) { }

	// RVA: 0x8D74440 Offset: 0x8D74440 VA: 0x8D74440
	public void SetSubMeshes(SubMeshDescriptor[] desc, int start, int count, MeshUpdateFlags flags = 0) { }

	// RVA: 0x8D74758 Offset: 0x8D74758 VA: 0x8D74758
	public void SetSubMeshes(SubMeshDescriptor[] desc, MeshUpdateFlags flags = 0) { }

	// RVA: 0x8D74784 Offset: 0x8D74784 VA: 0x8D74784
	public void SetSubMeshes(List<SubMeshDescriptor> desc, int start, int count, MeshUpdateFlags flags = 0) { }

	// RVA: 0x8D74810 Offset: 0x8D74810 VA: 0x8D74810
	public void SetSubMeshes(List<SubMeshDescriptor> desc, MeshUpdateFlags flags = 0) { }

	// RVA: -1 Offset: -1
	public void SetSubMeshes<T>(NativeArray<T> desc, int start, int count, MeshUpdateFlags flags = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796E260 Offset: 0x796E260 VA: 0x796E260
	|-Mesh.SetSubMeshes<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: -1 Offset: -1
	public void SetSubMeshes<T>(NativeArray<T> desc, MeshUpdateFlags flags = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796E158 Offset: 0x796E158 VA: 0x796E158
	|-Mesh.SetSubMeshes<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: 0x8D748AC Offset: 0x8D748AC VA: 0x8D748AC
	public void SetBindPoses(List<Matrix4x4> values) { }

	// RVA: 0x8D74964 Offset: 0x8D74964 VA: 0x8D74964
	public void GetBindposes(List<Matrix4x4> bindposes) { }

	// RVA: 0x8D74AA0 Offset: 0x8D74AA0 VA: 0x8D74AA0
	public void GetBoneWeights(List<BoneWeight> boneWeights) { }

	// RVA: 0x8D74C30 Offset: 0x8D74C30 VA: 0x8D74C30
	public BoneWeight[] get_boneWeights() { }

	// RVA: 0x8D74C80 Offset: 0x8D74C80 VA: 0x8D74C80
	public void set_boneWeights(BoneWeight[] value) { }

	// RVA: 0x8D74CE4 Offset: 0x8D74CE4 VA: 0x8D74CE4
	public SkinWeights get_skinWeightBufferLayout() { }

	// RVA: 0x8D74D34 Offset: 0x8D74D34 VA: 0x8D74D34
	public void Clear(bool keepVertexLayout) { }

	[ExcludeFromDocs]
	// RVA: 0x8D74D98 Offset: 0x8D74D98 VA: 0x8D74D98
	public void Clear() { }

	[ExcludeFromDocs]
	// RVA: 0x8D74DF0 Offset: 0x8D74DF0 VA: 0x8D74DF0
	public void RecalculateBounds() { }

	[ExcludeFromDocs]
	// RVA: 0x8D74F38 Offset: 0x8D74F38 VA: 0x8D74F38
	public void RecalculateNormals() { }

	[ExcludeFromDocs]
	// RVA: 0x8D75080 Offset: 0x8D75080 VA: 0x8D75080
	public void RecalculateTangents() { }

	// RVA: 0x8D74DF8 Offset: 0x8D74DF8 VA: 0x8D74DF8
	public void RecalculateBounds(MeshUpdateFlags flags) { }

	// RVA: 0x8D74F40 Offset: 0x8D74F40 VA: 0x8D74F40
	public void RecalculateNormals(MeshUpdateFlags flags) { }

	// RVA: 0x8D75088 Offset: 0x8D75088 VA: 0x8D75088
	public void RecalculateTangents(MeshUpdateFlags flags) { }

	// RVA: 0x8D751C8 Offset: 0x8D751C8 VA: 0x8D751C8
	public void RecalculateUVDistributionMetric(int uvSetIndex, float uvAreaThreshold = 0.000000001) { }

	// RVA: 0x8D75308 Offset: 0x8D75308 VA: 0x8D75308
	public void RecalculateUVDistributionMetrics(float uvAreaThreshold = 0.000000001) { }

	// RVA: 0x8D75440 Offset: 0x8D75440 VA: 0x8D75440
	public void MarkDynamic() { }

	// RVA: 0x8D754D4 Offset: 0x8D754D4 VA: 0x8D754D4
	public void UploadMeshData(bool markNoLongerReadable) { }

	// RVA: 0x8D75584 Offset: 0x8D75584 VA: 0x8D75584
	public void Optimize() { }

	// RVA: 0x8D756B8 Offset: 0x8D756B8 VA: 0x8D756B8
	public void OptimizeIndexBuffers() { }

	// RVA: 0x8D757EC Offset: 0x8D757EC VA: 0x8D757EC
	public void OptimizeReorderVertexBuffer() { }

	// RVA: 0x8D75920 Offset: 0x8D75920 VA: 0x8D75920
	public MeshTopology GetTopology(int submesh) { }

	// RVA: 0x8D75A38 Offset: 0x8D75A38 VA: 0x8D75A38
	public void CombineMeshes(CombineInstance[] combine, bool mergeSubMeshes, bool useMatrices, bool hasLightmapData) { }

	[ExcludeFromDocs]
	// RVA: 0x8D75AC0 Offset: 0x8D75AC0 VA: 0x8D75AC0
	public void CombineMeshes(CombineInstance[] combine, bool mergeSubMeshes, bool useMatrices) { }

	[ExcludeFromDocs]
	// RVA: 0x8D75B48 Offset: 0x8D75B48 VA: 0x8D75B48
	public void CombineMeshes(CombineInstance[] combine, bool mergeSubMeshes) { }

	[ExcludeFromDocs]
	// RVA: 0x8D75BC4 Offset: 0x8D75BC4 VA: 0x8D75BC4
	public void CombineMeshes(CombineInstance[] combine) { }

	// RVA: 0x8D6AD88 Offset: 0x8D6AD88 VA: 0x8D6AD88
	private void GetVertexAttribute_Injected(int index, out VertexAttributeDescriptor ret) { }

	// RVA: 0x8D6C240 Offset: 0x8D6C240 VA: 0x8D6C240
	private void GetBlendShapeOffsetInternal_Injected(int index, out BlendShape ret) { }

	// RVA: 0x8D6CE1C Offset: 0x8D6CE1C VA: 0x8D6CE1C
	private void SetSubMesh_Injected(int index, ref SubMeshDescriptor desc, MeshUpdateFlags flags = 0) { }

	// RVA: 0x8D6CF20 Offset: 0x8D6CF20 VA: 0x8D6CF20
	private void GetSubMesh_Injected(int index, out SubMeshDescriptor ret) { }

	// RVA: 0x8D6D114 Offset: 0x8D6D114 VA: 0x8D6D114
	private void get_bounds_Injected(out Bounds ret) { }

	// RVA: 0x8D6D1DC Offset: 0x8D6D1DC VA: 0x8D6D1DC
	private void set_bounds_Injected(ref Bounds value) { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[NativeHeader("Runtime/Graphics/Mesh/MeshScriptBindings.h")]
[StaticAccessor("MeshDataBindings")]
public struct MeshData // TypeDefIndex: 42333
{

	// Fields
	[NativeDisableUnsafePtrRestriction]
	internal IntPtr m_Ptr; // 0x0
	internal int m_OwnerMeshInstanceID; // 0x8

	// Properties
	public int vertexBufferCount { get; }
	public int subMeshCount { set; }

	// Methods

	[NativeMethod(IsThreadSafe = true)]
	// RVA: 0x8D75C24 Offset: 0x8D75C24 VA: 0x8D75C24
	private static int GetVertexBufferCount(IntPtr self) { }

	[NativeMethod(IsThreadSafe = true)]
	// RVA: 0x8D75C74 Offset: 0x8D75C74 VA: 0x8D75C74
	private static IntPtr GetVertexDataPtr(IntPtr self, int stream) { }

	[NativeMethod(IsThreadSafe = true)]
	// RVA: 0x8D75CD8 Offset: 0x8D75CD8 VA: 0x8D75CD8
	private static ulong GetVertexDataSize(IntPtr self, int stream) { }

	[NativeMethod(IsThreadSafe = true)]
	// RVA: 0x8D75D3C Offset: 0x8D75D3C VA: 0x8D75D3C
	private static IntPtr GetIndexDataPtr(IntPtr self) { }

	[NativeMethod(IsThreadSafe = true)]
	// RVA: 0x8D75D8C Offset: 0x8D75D8C VA: 0x8D75D8C
	private static ulong GetIndexDataSize(IntPtr self) { }

	[NativeMethod(IsThreadSafe = true, ThrowsException = true)]
	// RVA: 0x8D75DDC Offset: 0x8D75DDC VA: 0x8D75DDC
	private static void SetVertexBufferParamsFromArray(IntPtr self, int vertexCount, VertexAttributeDescriptor[] attributes) { }

	[NativeMethod(IsThreadSafe = true, ThrowsException = true)]
	// RVA: 0x8D75E48 Offset: 0x8D75E48 VA: 0x8D75E48
	private static void SetIndexBufferParamsImpl(IntPtr self, int indexCount, IndexFormat indexFormat) { }

	[NativeMethod(IsThreadSafe = true)]
	// RVA: 0x8D75EB4 Offset: 0x8D75EB4 VA: 0x8D75EB4
	private static void SetSubMeshCount(IntPtr self, int count) { }

	[NativeMethod(IsThreadSafe = true, ThrowsException = true)]
	// RVA: 0x8D75F18 Offset: 0x8D75F18 VA: 0x8D75F18
	private static void SetSubMeshImpl(IntPtr self, int index, SubMeshDescriptor desc, MeshUpdateFlags flags) { }

	// RVA: 0x8D76018 Offset: 0x8D76018 VA: 0x8D76018
	public int get_vertexBufferCount() { }

	// RVA: -1 Offset: -1
	public NativeArray<T> GetVertexData<T>(int stream = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7A01254 Offset: 0x7A01254 VA: 0x7A01254
	|-Mesh.MeshData.GetVertexData<BoneWeight>
	|
	|-RVA: 0x7A01474 Offset: 0x7A01474 VA: 0x7A01474
	|-Mesh.MeshData.GetVertexData<BoneWeight2>
	|
	|-RVA: 0x7A01694 Offset: 0x7A01694 VA: 0x7A01694
	|-Mesh.MeshData.GetVertexData<byte>
	|
	|-RVA: 0x7A0180C Offset: 0x7A0180C VA: 0x7A0180C
	|-Mesh.MeshData.GetVertexData<Vector3>
	|
	|-RVA: 0x7A01A48 Offset: 0x7A01A48 VA: 0x7A01A48
	|-Mesh.MeshData.GetVertexData<__Il2CppFullySharedGenericStructType>
	|
	|-RVA: 0x7A01CD8 Offset: 0x7A01CD8 VA: 0x7A01CD8
	|-Mesh.MeshData.GetVertexData<SkinnedMeshCombiner.HotVertex>
	|
	|-RVA: 0x7A01F14 Offset: 0x7A01F14 VA: 0x7A01F14
	|-Mesh.MeshData.GetVertexData<SkinnedMeshCombiner.HotVertexNoTangent>
	*/

	// RVA: 0x8D760B8 Offset: 0x8D760B8 VA: 0x8D760B8
	public void SetVertexBufferParams(int vertexCount, VertexAttributeDescriptor[] attributes) { }

	// RVA: 0x8D76190 Offset: 0x8D76190 VA: 0x8D76190
	public void SetIndexBufferParams(int indexCount, IndexFormat format) { }

	// RVA: -1 Offset: -1
	public NativeArray<T> GetIndexData<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7A00DF4 Offset: 0x7A00DF4 VA: 0x7A00DF4
	|-Mesh.MeshData.GetIndexData<int>
	|
	|-RVA: 0x7A00F48 Offset: 0x7A00F48 VA: 0x7A00F48
	|-Mesh.MeshData.GetIndexData<ushort>
	|
	|-RVA: 0x7A01098 Offset: 0x7A01098 VA: 0x7A01098
	|-Mesh.MeshData.GetIndexData<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: 0x8D76268 Offset: 0x8D76268 VA: 0x8D76268
	public void set_subMeshCount(int value) { }

	// RVA: 0x8D76330 Offset: 0x8D76330 VA: 0x8D76330
	public void SetSubMesh(int index, SubMeshDescriptor desc, MeshUpdateFlags flags = 0) { }

	// RVA: 0x8D75F98 Offset: 0x8D75F98 VA: 0x8D75F98
	private static void SetSubMeshImpl_Injected(IntPtr self, int index, ref SubMeshDescriptor desc, MeshUpdateFlags flags) { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[StaticAccessor("MeshDataArrayBindings")]
[DefaultMember(value__ = , Property = -37, , <MemberName>k__BackingField = , MemberName = )]
public struct MeshDataArray : IDisposable // TypeDefIndex: 42334
{

	// Fields
	[NativeDisableUnsafePtrRestriction]
	internal IntPtr* m_Ptrs; // 0x0
	internal int m_Length; // 0x8
	internal Mesh.MeshDataArraySource m_Source; // 0xC
	internal int m_OwnerMeshInstanceID; // 0x10
	internal bool m_Committed; // 0x14

	// Properties
	internal bool IsAcquiredWritableFromMesh { get; }
	public int Length { get; }
	public Mesh.MeshData Item { get; }

	// Methods

	// RVA: 0x8D7646C Offset: 0x8D7646C VA: 0x8D7646C
	private static void AcquireReadOnlyMeshData(Mesh mesh, IntPtr* datas) { }

	// RVA: 0x8D764D0 Offset: 0x8D764D0 VA: 0x8D764D0
	private static void AcquireReadOnlyMeshDatas(Mesh[] meshes, IntPtr* datas, int count) { }

	// RVA: 0x8D7653C Offset: 0x8D7653C VA: 0x8D7653C
	internal static void AcquireWritableMeshData(Mesh mesh, IntPtr* datas) { }

	// RVA: 0x8D765A0 Offset: 0x8D765A0 VA: 0x8D765A0
	private static void ReleaseMeshDatas(IntPtr* datas, int count) { }

	// RVA: 0x8D76604 Offset: 0x8D76604 VA: 0x8D76604
	private static void CreateNewMeshDatas(IntPtr* datas, int count) { }

	// RVA: 0x8D76668 Offset: 0x8D76668 VA: 0x8D76668
	internal static void NotifyMeshDataModified(Mesh mesh, MeshUpdateFlags flags) { }

	[NativeThrows]
	// RVA: 0x8D766CC Offset: 0x8D766CC VA: 0x8D766CC
	private static void ApplyToMeshesImpl(Mesh[] meshes, IntPtr* datas, int count, MeshUpdateFlags flags) { }

	[NativeThrows]
	// RVA: 0x8D7674C Offset: 0x8D7674C VA: 0x8D7674C
	private static void ApplyToMeshImpl(Mesh mesh, IntPtr data, MeshUpdateFlags flags) { }

	// RVA: 0x8D767B8 Offset: 0x8D767B8 VA: 0x8D767B8
	internal bool get_IsAcquiredWritableFromMesh() { }

	// RVA: 0x8D767D8 Offset: 0x8D767D8 VA: 0x8D767D8
	public int get_Length() { }

	// RVA: 0x8D767E8 Offset: 0x8D767E8 VA: 0x8D767E8
	public Mesh.MeshData get_Item(int index) { }

	// RVA: 0x8D76838 Offset: 0x8D76838 VA: 0x8D76838 Slot: 4
	public void Dispose() { }

	// RVA: 0x8D76A10 Offset: 0x8D76A10 VA: 0x8D76A10
	public void CommitMeshDataModification(MeshUpdateFlags flags = 0) { }

	// RVA: 0x8D76BE4 Offset: 0x8D76BE4 VA: 0x8D76BE4
	internal void ApplyToMeshAndDispose(Mesh mesh, MeshUpdateFlags flags) { }

	// RVA: 0x8D76D50 Offset: 0x8D76D50 VA: 0x8D76D50
	internal void ApplyToMeshesAndDispose(Mesh[] meshes, MeshUpdateFlags flags) { }

	// RVA: 0x8D76FE4 Offset: 0x8D76FE4 VA: 0x8D76FE4
	internal void .ctor(Mesh mesh, bool checkReadWrite = true) { }

	// RVA: 0x8D77228 Offset: 0x8D77228 VA: 0x8D77228
	internal void .ctor(Mesh mesh, Mesh.MeshDataArraySource source) { }

	// RVA: 0x8D774D8 Offset: 0x8D774D8 VA: 0x8D774D8
	internal void .ctor(Mesh[] meshes, int meshesCount, bool checkReadWrite = true) { }

	// RVA: 0x8D7780C Offset: 0x8D7780C VA: 0x8D7780C
	internal void .ctor(int meshesCount) { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
internal enum MeshDataArraySource // TypeDefIndex: 42335
{

	// Fields
	public int value__; // 0x0
	public const Mesh.MeshDataArraySource Allocated = 0;
	public const Mesh.MeshDataArraySource ReadOnlyFromMesh = 1;
	public const Mesh.MeshDataArraySource WritableFromMesh = 2;
}
