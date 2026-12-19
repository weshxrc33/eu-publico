// Dll : Assembly-CSharp.dll
// Namespace: 
[ExecuteInEditMode]
[RequireComponent]
public class UICustomMeshCollider : MonoBehaviour // TypeDefIndex: 870
{

	// Fields
	public string MeshName; // 0x20
	public Mesh MeshRef; // 0x28
	public bool SectorShape; // 0x30
	public float Radius; // 0x34
	public float InnerRadius; // 0x38
	public float AngleDegree; // 0x3C
	public uint Segments; // 0x40
	public float AngleStart; // 0x44
	public float OffsetX; // 0x48
	public float OffsetY; // 0x4C
	public uint Size; // 0x50
	[SerializeField]
	public Pos[] Vertices; // 0x58
	private MeshCollider m_Collider; // 0x60
	private Mesh m_Mesh; // 0x68

	// Properties
	public Mesh MMesh { get; set; }

	// Methods

	// RVA: 0x157BDC0 Offset: 0x157BDC0 VA: 0x157BDC0
	public Mesh get_MMesh() { }

	// RVA: 0x157BDC8 Offset: 0x157BDC8 VA: 0x157BDC8
	public void set_MMesh(Mesh value) { }

	// RVA: 0x157BDD0 Offset: 0x157BDD0 VA: 0x157BDD0
	private void Start() { }

	// RVA: 0x157BEA8 Offset: 0x157BEA8 VA: 0x157BEA8
	public void .ctor() { }
}
