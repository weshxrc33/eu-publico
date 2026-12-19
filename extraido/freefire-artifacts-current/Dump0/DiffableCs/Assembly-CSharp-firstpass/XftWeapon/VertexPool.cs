// Dll : Assembly-CSharp-firstpass.dll
// Namespace: XftWeapon
public class VertexPool // TypeDefIndex: 41831
{

	// Fields
	public Vector3[] Vertices; // 0x10
	public int[] Indices; // 0x18
	public Vector2[] UVs; // 0x20
	public Color[] Colors; // 0x28
	public bool IndiceChanged; // 0x30
	public bool ColorChanged; // 0x31
	public bool UVChanged; // 0x32
	public bool VertChanged; // 0x33
	public bool UV2Changed; // 0x34
	protected int VertexTotal; // 0x38
	protected int VertexUsed; // 0x3C
	protected int IndexTotal; // 0x40
	protected int IndexUsed; // 0x44
	public bool FirstUpdate; // 0x48
	protected bool VertCountChanged; // 0x49
	public const int BlockSize = 108;
	public float BoundsScheduleTime; // 0x4C
	public float ElapsedTime; // 0x50
	protected XWeaponTrail _owner; // 0x58
	protected MeshFilter _meshFilter; // 0x60
	protected MeshRenderer m_meshRenderer; // 0x68
	protected Mesh _mesh2d; // 0x70
	protected Material _material; // 0x78

	// Properties
	public Mesh MyMesh { get; }

	// Methods

	// RVA: 0x1401A28 Offset: 0x1401A28 VA: 0x1401A28
	public Mesh get_MyMesh() { }

	// RVA: 0x1401B64 Offset: 0x1401B64 VA: 0x1401B64
	public void RecalculateBounds() { }

	// RVA: 0x1401B84 Offset: 0x1401B84 VA: 0x1401B84
	public void SetMeshObjectActive(bool flag) { }

	// RVA: 0x1401C50 Offset: 0x1401C50 VA: 0x1401C50
	private void CreateMeshObj(XWeaponTrail owner, Material material) { }

	// RVA: 0x1401F28 Offset: 0x1401F28 VA: 0x1401F28
	public void Destroy() { }

	// RVA: 0x1402068 Offset: 0x1402068 VA: 0x1402068
	public void .ctor(Material material, XWeaponTrail owner) { }

	// RVA: 0x1402278 Offset: 0x1402278 VA: 0x1402278
	public VertexPool.VertexSegment GetVertices(int vcount, int icount) { }

	// RVA: 0x1402168 Offset: 0x1402168 VA: 0x1402168
	protected void InitArrays() { }

	// RVA: 0x14023A4 Offset: 0x14023A4 VA: 0x14023A4
	public void EnlargeArrays(int count, int icount) { }

	// RVA: 0x14025B0 Offset: 0x14025B0 VA: 0x14025B0
	public void LateUpdate() { }

	// RVA: 0x14029E8 Offset: 0x14029E8 VA: 0x14029E8
	public void SetMaterial(Material mat) { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class VertexSegment // TypeDefIndex: 41830
{

	// Fields
	public int VertStart; // 0x10
	public int IndexStart; // 0x14
	public int VertCount; // 0x18
	public int IndexCount; // 0x1C
	public VertexPool Pool; // 0x20

	// Methods

	// RVA: 0x1402554 Offset: 0x1402554 VA: 0x1402554
	public void .ctor(int start, int count, int istart, int icount, VertexPool pool) { }
}
