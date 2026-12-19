// Dll : Assembly-CSharp.dll
// Namespace: DecalAtlas
public class QuadDecalGroup : DecalGroup // TypeDefIndex: 971
{

	// Fields
	private static readonly Vector4[] VERTICES; // 0x0
	private static readonly Vector4 Normal; // 0x8
	private static readonly Vector2[] UVS; // 0x18
	private static readonly int[] TRIANGLES; // 0x20
	public List<int> RectIndexes; // 0x88
	private List<Vector3> _RuntimeMeshVertices; // 0x90
	private List<Vector3> _RuntimeMeshNormals; // 0x98
	private List<int> _RuntimeMeshTriangles; // 0xA0
	private List<Vector2> _RuntimeMainTexUVs; // 0xA8
	[SerializeField]
	private List<Vector2> _UVArray; // 0xB0
	[SerializeField]
	private List<Vector3> _NormalArray; // 0xB8
	[SerializeField]
	private List<Vector3> _VerticesArray; // 0xC0
	private int decalNumLimit; // 0xC8
	private readonly Vector3 farPos; // 0xCC

	// Methods

	// RVA: 0x16C4D10 Offset: 0x16C4D10 VA: 0x16C4D10 Slot: 4
	protected override void Start() { }

	// RVA: 0x16C4F30 Offset: 0x16C4F30 VA: 0x16C4F30
	private void InitRuntimeContainer() { }

	// RVA: 0x16C558C Offset: 0x16C558C VA: 0x16C558C Slot: 5
	protected override void UpdateDecalMesh(int swapDataIndex) { }

	// RVA: 0x16C5E64 Offset: 0x16C5E64 VA: 0x16C5E64 Slot: 6
	public override void DrawDecalMesh() { }

	// RVA: 0x16C5604 Offset: 0x16C5604 VA: 0x16C5604
	private void UpdateMesh(int swapDataIndex) { }

	// RVA: 0x16C6014 Offset: 0x16C6014 VA: 0x16C6014
	public void .ctor() { }

	// RVA: 0x16C6034 Offset: 0x16C6034 VA: 0x16C6034
	private static void .cctor() { }
}
