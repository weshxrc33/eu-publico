// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay
public class UGCPathRenderer : MonoBehaviour // TypeDefIndex: 32732
{

	// Fields
	private UGCPathMeshBuilder.MeshType meshType; // 0x20
	public float pathWidth; // 0x24
	public float trackWidthScale; // 0x28
	public Material pathMaterial; // 0x30
	private Material m_Material; // 0x38
	private UGCPathMeshBuilder builder; // 0x40
	private List<Mesh> meshes; // 0x48
	private List<MeshFilter> meshFilters; // 0x50

	// Properties
	public UGCPathMeshBuilder.MeshType MeshType { get; set; }

	// Methods

	// RVA: 0x56EFFD8 Offset: 0x56EFFD8 VA: 0x56EFFD8
	public UGCPathMeshBuilder.MeshType get_MeshType() { }

	// RVA: 0x56F0038 Offset: 0x56F0038 VA: 0x56F0038
	public void set_MeshType(UGCPathMeshBuilder.MeshType value) { }

	// RVA: 0x56F01C4 Offset: 0x56F01C4 VA: 0x56F01C4
	private void Awake() { }

	// RVA: 0x56F02B0 Offset: 0x56F02B0 VA: 0x56F02B0
	private void OnDestroy() { }

	// RVA: 0x56F0314 Offset: 0x56F0314 VA: 0x56F0314
	public void SetPath(List<UGCPath> active) { }

	// RVA: 0x56F00BC Offset: 0x56F00BC VA: 0x56F00BC
	public void RebuildCombineMesh() { }

	// RVA: 0x56F03EC Offset: 0x56F03EC VA: 0x56F03EC
	private void UpdateMeshFilter() { }

	// RVA: 0x56F0590 Offset: 0x56F0590 VA: 0x56F0590
	private void CreateMeshFilter(bool shrink) { }

	// RVA: 0x56F08F8 Offset: 0x56F08F8 VA: 0x56F08F8
	public void .ctor() { }
}
