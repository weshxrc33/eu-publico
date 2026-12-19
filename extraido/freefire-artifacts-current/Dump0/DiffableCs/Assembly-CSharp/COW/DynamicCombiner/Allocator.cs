// Dll : Assembly-CSharp.dll
// Namespace: COW.DynamicCombiner
internal class Allocator // TypeDefIndex: 33742
{

	// Fields
	private List<List<int>> m_IntLists; // 0x10
	private List<List<Vector3>> m_Vector3Lists; // 0x18
	private List<List<Vector4>> m_Vector4Lists; // 0x20
	private List<List<Color>> m_ColorLists; // 0x28
	private List<Dictionary<int, List<Vector4>>> m_Vector4Dics; // 0x30
	private List<MeshData> m_MeshDatas; // 0x38
	private List<Dictionary<int, MeshData>> m_MeshDataDics; // 0x40
	private List<Dictionary<int, Texture>> m_TextureDics; // 0x48
	private Dictionary<string, List<Material>> m_Materials; // 0x50
	private List<Dictionary<int, Vector4>> m_MaterialProperties; // 0x58

	// Methods

	// RVA: 0x5A4F69C Offset: 0x5A4F69C VA: 0x5A4F69C
	public void Clear() { }

	// RVA: 0x5A4F930 Offset: 0x5A4F930 VA: 0x5A4F930
	public List<int> CreateIntList(int capacity) { }

	// RVA: 0x5A4FBB8 Offset: 0x5A4FBB8 VA: 0x5A4FBB8
	public void DestroyIntList(List<int> temp) { }

	// RVA: 0x5A4FCDC Offset: 0x5A4FCDC VA: 0x5A4FCDC
	public List<Vector3> CreateVector3List(int capacity) { }

	// RVA: 0x5A4FF64 Offset: 0x5A4FF64 VA: 0x5A4FF64
	public void DestroyVector3List(List<Vector3> temp) { }

	// RVA: 0x5A50088 Offset: 0x5A50088 VA: 0x5A50088
	public List<Vector4> CreateVector4List(int capacity) { }

	// RVA: 0x5A50310 Offset: 0x5A50310 VA: 0x5A50310
	public void DestroyVector4List(List<Vector4> temp) { }

	// RVA: 0x5A50434 Offset: 0x5A50434 VA: 0x5A50434
	public List<Color> CreateColorList(int capacity) { }

	// RVA: 0x5A506BC Offset: 0x5A506BC VA: 0x5A506BC
	public void DestroyColorList(List<Color> temp) { }

	// RVA: 0x5A507E0 Offset: 0x5A507E0 VA: 0x5A507E0
	public Dictionary<int, List<Vector4>> CreateVector4Dic(int capacity) { }

	// RVA: 0x5A50924 Offset: 0x5A50924 VA: 0x5A50924
	public void DestroyVector4Dic(Dictionary<int, List<Vector4>> temp) { }

	// RVA: 0x5A50BA8 Offset: 0x5A50BA8 VA: 0x5A50BA8
	public MeshData CreateMeshData() { }

	// RVA: 0x5A50CBC Offset: 0x5A50CBC VA: 0x5A50CBC
	public void DestroyMeshData(MeshData temp) { }

	// RVA: 0x5A50DD4 Offset: 0x5A50DD4 VA: 0x5A50DD4
	public Dictionary<int, MeshData> CreateMeshDataDicList(int capacity) { }

	// RVA: 0x5A50F18 Offset: 0x5A50F18 VA: 0x5A50F18
	public void DestroyMeshDataDicList(Dictionary<int, MeshData> temp) { }

	// RVA: 0x5A5115C Offset: 0x5A5115C VA: 0x5A5115C
	public Material CreateMaterial(Shader shader) { }

	// RVA: 0x5A513B0 Offset: 0x5A513B0 VA: 0x5A513B0
	public void DestroyMaterial(Material temp) { }

	// RVA: 0x5A516DC Offset: 0x5A516DC VA: 0x5A516DC
	public Dictionary<int, Vector4> CreateMaterialProperyDic(int capacity) { }

	// RVA: 0x5A51820 Offset: 0x5A51820 VA: 0x5A51820
	public void DestroyMaterialProperyDic(Dictionary<int, Vector4> temp) { }

	// RVA: 0x5A5194C Offset: 0x5A5194C VA: 0x5A5194C
	public void .ctor() { }
}
