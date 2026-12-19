// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class GrassSystemAppendingData // TypeDefIndex: 32584
{

	// Fields
	private static int _GrassDataId; // 0x0
	public int m_grassDataId; // 0x10
	public string Name; // 0x18
	public GrassCell[] m_grassCell; // 0x20
	public List<GrassInst> m_grassInstList; // 0x28
	public Mesh m_grassSimMesh; // 0x30
	public Mesh m_grassSimBillboardMesh; // 0x38
	public List<Vector3> m_grassSimMeshVertList; // 0x40
	public List<Color32> m_grassSimMeshColorList; // 0x48
	public List<Vector3> m_grassSimBillboardVertList; // 0x50
	public List<Vector3> m_grassSimBillboardNormalList; // 0x58
	public List<Color32> m_grassSimBillboardColorList; // 0x60
	public List<GrassSubCell> m_grassVisibleSubCellList; // 0x68
	public Dictionary<GrassSubCell, GrassSystem.GrassInstSimInfo> m_fadeInstFadeDict; // 0x70
	public Dictionary<GrassSubCell, GrassSystem.GrassInstSimInfo> m_visibleGrassSimMeshDict; // 0x78
	public Dictionary<GrassSubCell, GrassSystem.GrassInstSimInfo> m_visibleGrassSimBillboardDict; // 0x80
	public List<GrassSystem.GrassBufferInfo> m_freeGrassBillboardBufferList; // 0x88
	public List<GrassSystem.GrassBufferInfo> m_freeGrassMeshBufferList; // 0x90
	public bool m_NeedMergeFreeBufferList; // 0x98
	public bool m_NeedMergeFreeBillboardBufferList; // 0x99
	public int m_currentUpdateCount; // 0x9C

	// Methods

	// RVA: 0x566B71C Offset: 0x566B71C VA: 0x566B71C
	public void .ctor(string name) { }

	// RVA: 0x566BA84 Offset: 0x566BA84 VA: 0x566BA84
	public void InitGrassCell(int cellW, int cellH) { }

	// RVA: 0x566BB54 Offset: 0x566BB54 VA: 0x566BB54
	public void InitMeshVertLists(Mesh simMesh, Mesh simBillboard) { }

	// RVA: 0x566C3AC Offset: 0x566C3AC VA: 0x566C3AC
	public void ReleaseData() { }
}
