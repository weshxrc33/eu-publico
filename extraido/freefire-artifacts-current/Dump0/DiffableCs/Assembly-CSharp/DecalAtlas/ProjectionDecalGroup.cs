// Dll : Assembly-CSharp.dll
// Namespace: DecalAtlas
public class ProjectionDecalGroup : DecalGroup // TypeDefIndex: 970
{

	// Fields
	private static readonly Vector4[] VERTICES; // 0x0
	private static readonly int[] TRIANGLES; // 0x8
	private List<Vector3> _RuntimeMeshVertices; // 0x88
	private List<int> _RuntimeMeshTriangles; // 0x90
	private List<Vector4> _RuntimeMainTexRects; // 0x98
	private List<Vector4> _RuntimeWorldToLocalRow0; // 0xA0
	private List<Vector4> _RuntimeWorldToLocalRow1; // 0xA8
	private List<Vector4> _RuntimeWorldToLocalRow2; // 0xB0
	[SerializeField]
	public ProjectionDecalGroup.DecalData PersistDecals; // 0xB8

	// Methods

	// RVA: 0x16C3D78 Offset: 0x16C3D78 VA: 0x16C3D78 Slot: 4
	protected override void Start() { }

	// RVA: 0x16C4280 Offset: 0x16C4280 VA: 0x16C4280 Slot: 6
	public override void DrawDecalMesh() { }

	// RVA: 0x16C4284 Offset: 0x16C4284 VA: 0x16C4284 Slot: 5
	protected override void UpdateDecalMesh(int swapDataIndex) { }

	// RVA: 0x16C4B7C Offset: 0x16C4B7C VA: 0x16C4B7C
	public void .ctor() { }

	// RVA: 0x16C4B8C Offset: 0x16C4B8C VA: 0x16C4B8C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class DecalData // TypeDefIndex: 969
{

	// Fields
	[SerializeField]
	public Vector4[] MainTexRects; // 0x10
	[SerializeField]
	public Matrix4x4[] TransformLocalToWorlds; // 0x18
	[SerializeField]
	public Vector4[] RendererWorldToLocalRows; // 0x20

	// Methods

	// RVA: 0x16C4D08 Offset: 0x16C4D08 VA: 0x16C4D08
	public void .ctor() { }
}
