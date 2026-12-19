// Dll : Assembly-CSharp.dll
// Namespace: COW.DynamicCombiner
internal class Batch // TypeDefIndex: 33723
{

	// Fields
	[CompilerGenerated]
	private bool <IsDirty>k__BackingField; // 0x10
	[CompilerGenerated]
	private int <TrangleCount>k__BackingField; // 0x14
	[CompilerGenerated]
	private int <VertexCount>k__BackingField; // 0x18
	[CompilerGenerated]
	private bool <IsStatic>k__BackingField; // 0x1C
	[CompilerGenerated]
	private int <BatchID>k__BackingField; // 0x20
	private Material m_CombinedMaterial; // 0x28
	private MeshData m_CombinedMeshData; // 0x30
	private IShaderConverter m_ShaderConverter; // 0x38
	internal Dictionary<int, MeshData> m_InstanceID2MeshData; // 0x40
	private Mesh m_Mesh; // 0x48
	private int m_EmptySize; // 0x50

	// Properties
	internal bool IsDirty { get; set; }
	internal int TrangleCount { get; set; }
	internal int VertexCount { get; set; }
	internal bool IsStatic { get; set; }
	internal int BatchID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x5A3BFB0 Offset: 0x5A3BFB0 VA: 0x5A3BFB0
	internal bool get_IsDirty() { }

	[CompilerGenerated]
	// RVA: 0x5A3BFB8 Offset: 0x5A3BFB8 VA: 0x5A3BFB8
	private void set_IsDirty(bool value) { }

	[CompilerGenerated]
	// RVA: 0x5A3BFC0 Offset: 0x5A3BFC0 VA: 0x5A3BFC0
	internal int get_TrangleCount() { }

	[CompilerGenerated]
	// RVA: 0x5A3BFC8 Offset: 0x5A3BFC8 VA: 0x5A3BFC8
	private void set_TrangleCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x5A3BFD0 Offset: 0x5A3BFD0 VA: 0x5A3BFD0
	internal int get_VertexCount() { }

	[CompilerGenerated]
	// RVA: 0x5A3BFD8 Offset: 0x5A3BFD8 VA: 0x5A3BFD8
	private void set_VertexCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x5A3BFE0 Offset: 0x5A3BFE0 VA: 0x5A3BFE0
	internal bool get_IsStatic() { }

	[CompilerGenerated]
	// RVA: 0x5A3BFE8 Offset: 0x5A3BFE8 VA: 0x5A3BFE8
	private void set_IsStatic(bool value) { }

	[CompilerGenerated]
	// RVA: 0x5A3BFF0 Offset: 0x5A3BFF0 VA: 0x5A3BFF0
	internal int get_BatchID() { }

	[CompilerGenerated]
	// RVA: 0x5A3BFF8 Offset: 0x5A3BFF8 VA: 0x5A3BFF8
	private void set_BatchID(int value) { }

	// RVA: 0x5A3C000 Offset: 0x5A3C000 VA: 0x5A3C000
	internal bool Initialize(IShaderConverter shaderConverter, Dictionary<int, Texture> textures, Material material, bool isStatic, int batchID) { }

	// RVA: 0x5A3E068 Offset: 0x5A3E068 VA: 0x5A3E068
	internal void Clear() { }

	// RVA: 0x5A3DC94 Offset: 0x5A3DC94 VA: 0x5A3DC94
	private void CreateMesh(uint flag) { }

	// RVA: 0x5A3E268 Offset: 0x5A3E268 VA: 0x5A3E268
	internal int GetCount() { }

	// RVA: 0x5A3E2F0 Offset: 0x5A3E2F0 VA: 0x5A3E2F0
	internal bool IsInBatch(int instanceID) { }

	// RVA: 0x5A3E3A0 Offset: 0x5A3E3A0 VA: 0x5A3E3A0
	internal IEnumerable<int> GetInstanceIDs() { }

	// RVA: 0x5A3E430 Offset: 0x5A3E430 VA: 0x5A3E430
	internal Mesh GetMesh() { }

	// RVA: 0x5A3E488 Offset: 0x5A3E488 VA: 0x5A3E488
	internal Material GetPreZMaterial() { }

	// RVA: 0x5A3E4E8 Offset: 0x5A3E4E8 VA: 0x5A3E4E8
	internal Material GetMaterial() { }

	// RVA: 0x5A3E540 Offset: 0x5A3E540 VA: 0x5A3E540
	internal bool TryAdd(int instanceID, Mesh mesh, MaterialPropertyBlock materialPropertyBlock, Material material, Transform transform) { }

	// RVA: 0x5A409B8 Offset: 0x5A409B8 VA: 0x5A409B8
	internal bool Remove(int instanceID) { }

	// RVA: 0x5A40B98 Offset: 0x5A40B98 VA: 0x5A40B98
	private void ClearMeshData(MeshData meshData) { }

	// RVA: 0x5A41080 Offset: 0x5A41080 VA: 0x5A41080
	internal void ChangeTransform(int instanceID, Matrix4x4 localToWorldMatrix) { }

	// RVA: 0x5A411C8 Offset: 0x5A411C8 VA: 0x5A411C8
	internal void ChangeMaterial(int instanceID, MaterialPropertyBlock materialPropertyBlock, Material material, Transform transform) { }

	// RVA: 0x5A41364 Offset: 0x5A41364 VA: 0x5A41364
	internal void ChangeMesh(int instanceID, Mesh mesh) { }

	// RVA: 0x5A41524 Offset: 0x5A41524 VA: 0x5A41524
	private void RearrangeEmpty() { }

	// RVA: -1 Offset: -1
	private void CopyListToList<T>(List<T> src, List<T> dst, int start, int end) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D5144 Offset: 0x78D5144 VA: 0x78D5144
	|-Batch.CopyListToList<Color>
	|
	|-RVA: 0x78D5270 Offset: 0x78D5270 VA: 0x78D5270
	|-Batch.CopyListToList<Vector3>
	|
	|-RVA: 0x78D5394 Offset: 0x78D5394 VA: 0x78D5394
	|-Batch.CopyListToList<Vector4>
	|
	|-RVA: 0x78D54C0 Offset: 0x78D54C0 VA: 0x78D54C0
	|-Batch.CopyListToList<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	private void CopyValueToList<T>(List<T> src, T value, int start, int end) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D5728 Offset: 0x78D5728 VA: 0x78D5728
	|-Batch.CopyValueToList<Color>
	|
	|-RVA: 0x78D57F4 Offset: 0x78D57F4 VA: 0x78D57F4
	|-Batch.CopyValueToList<int>
	|
	|-RVA: 0x78D5898 Offset: 0x78D5898 VA: 0x78D5898
	|-Batch.CopyValueToList<Vector3>
	|
	|-RVA: 0x78D595C Offset: 0x78D595C VA: 0x78D595C
	|-Batch.CopyValueToList<Vector4>
	|
	|-RVA: 0x78D5A28 Offset: 0x78D5A28 VA: 0x78D5A28
	|-Batch.CopyValueToList<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x5A400F0 Offset: 0x5A400F0 VA: 0x5A400F0
	private void CopyInitializeVertexData(MeshData meshData) { }

	// RVA: 0x5A418D4 Offset: 0x5A418D4 VA: 0x5A418D4
	internal void RefreshCombinedMeshData() { }

	// RVA: 0x5A42918 Offset: 0x5A42918 VA: 0x5A42918
	internal void MarkNoLongerReadable() { }

	// RVA: 0x5A42994 Offset: 0x5A42994 VA: 0x5A42994
	internal void CheckRearrangeEmpty() { }

	// RVA: 0x5A42B30 Offset: 0x5A42B30 VA: 0x5A42B30
	internal void Update() { }

	// RVA: 0x5A43610 Offset: 0x5A43610 VA: 0x5A43610
	public void .ctor() { }
}
