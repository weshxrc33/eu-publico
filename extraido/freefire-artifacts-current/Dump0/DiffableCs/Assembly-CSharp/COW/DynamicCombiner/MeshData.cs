// Dll : Assembly-CSharp.dll
// Namespace: COW.DynamicCombiner
internal class MeshData // TypeDefIndex: 33729
{

	// Fields
	internal KeyValuePair<int, int> TrangleStartEnd; // 0x10
	internal KeyValuePair<int, int> VertexStartEnd; // 0x18
	internal List<int> Trangles; // 0x20
	internal List<Vector3> Verticles; // 0x28
	internal List<Vector3> Normals; // 0x30
	internal List<Vector4> Tangents; // 0x38
	internal List<Color> Colors; // 0x40
	internal Dictionary<int, List<Vector4>> UVs; // 0x48
	internal Dictionary<int, Vector4> MaterialPropertys; // 0x50
	internal Matrix4x4 LocalToWorldMatrix; // 0x58
	private uint m_VertexAttributeFlag; // 0x98
	private uint m_MeshDataDirtyFlag; // 0x9C
	private uint m_VertexAttributeDirtyFlag; // 0xA0

	// Methods

	// RVA: 0x5A3C818 Offset: 0x5A3C818 VA: 0x5A3C818
	internal void Initialize(uint flag, int trianglesCount, int vertexCount, Matrix4x4 localToWorldMatrix) { }

	// RVA: 0x5A3E95C Offset: 0x5A3E95C VA: 0x5A3E95C
	internal void ExtractRawMeshData(Mesh mesh) { }

	// RVA: 0x5A4CA00 Offset: 0x5A4CA00 VA: 0x5A4CA00
	internal void Clear() { }

	// RVA: 0x5A42870 Offset: 0x5A42870 VA: 0x5A42870
	internal bool CalcuIsNonUniformScale() { }

	// RVA: 0x5A4264C Offset: 0x5A4264C VA: 0x5A4264C
	internal List<Vector4> GetUV(VertexAttribute type) { }

	// RVA: 0x5A43444 Offset: 0x5A43444 VA: 0x5A43444
	internal int GetUVIndex(VertexAttribute type) { }

	// RVA: 0x5A41018 Offset: 0x5A41018 VA: 0x5A41018
	internal bool HasVertexAttribute(VertexAttribute type) { }

	// RVA: 0x5A425C0 Offset: 0x5A425C0 VA: 0x5A425C0
	internal bool IsMeshDataDirty(MeshDataDitry type) { }

	// RVA: 0x5A40890 Offset: 0x5A40890 VA: 0x5A40890
	internal void MarkMeshDataDirty(MeshDataDitry type) { }

	// RVA: 0x5A43514 Offset: 0x5A43514 VA: 0x5A43514
	internal bool IsVertexAttributeDirty(VertexAttribute type) { }

	// RVA: 0x5A40924 Offset: 0x5A40924 VA: 0x5A40924
	internal void MarkVertexAttributeDirty(VertexAttribute type) { }

	// RVA: 0x5A4CCB0 Offset: 0x5A4CCB0 VA: 0x5A4CCB0
	public void .ctor() { }
}
