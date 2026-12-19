// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay
public class UGCPathMeshBuilder // TypeDefIndex: 32731
{

	// Fields
	[CompilerGenerated]
	private float <PathWidth>k__BackingField; // 0x10
	[CompilerGenerated]
	private float <TrackWidthScale>k__BackingField; // 0x14
	[CompilerGenerated]
	private List<UGCPath> <PathList>k__BackingField; // 0x18
	private List<Mesh> meshList; // 0x20
	private List<Vector3> vb; // 0x28
	private List<int> ib; // 0x30

	// Properties
	public float PathWidth { get; set; }
	public float TrackWidthScale { get; set; }
	public List<UGCPath> PathList { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x56EDD44 Offset: 0x56EDD44 VA: 0x56EDD44
	public float get_PathWidth() { }

	[CompilerGenerated]
	// RVA: 0x56EDD4C Offset: 0x56EDD4C VA: 0x56EDD4C
	public void set_PathWidth(float value) { }

	[CompilerGenerated]
	// RVA: 0x56EDD54 Offset: 0x56EDD54 VA: 0x56EDD54
	public float get_TrackWidthScale() { }

	[CompilerGenerated]
	// RVA: 0x56EDD5C Offset: 0x56EDD5C VA: 0x56EDD5C
	public void set_TrackWidthScale(float value) { }

	[CompilerGenerated]
	// RVA: 0x56EDD64 Offset: 0x56EDD64 VA: 0x56EDD64
	public List<UGCPath> get_PathList() { }

	[CompilerGenerated]
	// RVA: 0x56EDD6C Offset: 0x56EDD6C VA: 0x56EDD6C
	public void set_PathList(List<UGCPath> value) { }

	// RVA: 0x56EDD74 Offset: 0x56EDD74 VA: 0x56EDD74
	public void .ctor() { }

	// RVA: 0x56EDF0C Offset: 0x56EDF0C VA: 0x56EDF0C
	public void Dispose() { }

	// RVA: 0x56EE05C Offset: 0x56EE05C VA: 0x56EE05C
	public void SetPath(List<UGCPath> p) { }

	// RVA: 0x56EE0CC Offset: 0x56EE0CC VA: 0x56EE0CC
	private int AppendPathIndexBufferCount(UGCPath path, UGCPathMeshBuilder.MeshType meshType) { }

	// RVA: 0x56EE204 Offset: 0x56EE204 VA: 0x56EE204
	public void AppendMeshBuffer(UGCPath path, List<Vector3> vb, List<int> ib, UGCPathMeshBuilder.MeshType meshType) { }

	// RVA: 0x56EE318 Offset: 0x56EE318 VA: 0x56EE318
	public void AppendLineMeshBuffer(UGCPath path, List<Vector3> vb, List<int> ib) { }

	// RVA: 0x56EE708 Offset: 0x56EE708 VA: 0x56EE708
	public void AppendTrackMeshBuffer(UGCPath path, List<Vector3> vb, List<int> ib) { }

	// RVA: 0x56EF044 Offset: 0x56EF044 VA: 0x56EF044
	public void AppendTriangleMeshBuffer(UGCPath path, List<Vector3> vb, List<int> ib) { }

	// RVA: 0x56EF908 Offset: 0x56EF908 VA: 0x56EF908
	public List<Mesh> GenCombineMeshList(UGCPathMeshBuilder.MeshType meshType, uint indexCountLimit = 65534) { }

	// RVA: 0x56EFE84 Offset: 0x56EFE84 VA: 0x56EFE84
	private void DeleteUnuseMesh(int start) { }

	// RVA: 0x56EFBE4 Offset: 0x56EFBE4 VA: 0x56EFBE4
	private int AddMesh(uint vtxLimit, int curMesh, UGCPathMeshBuilder.MeshType meshType) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MeshType // TypeDefIndex: 32730
{

	// Fields
	public int value__; // 0x0
	public const UGCPathMeshBuilder.MeshType Line = 0;
	public const UGCPathMeshBuilder.MeshType Track = 1;
	public const UGCPathMeshBuilder.MeshType Triangle = 2;
}
