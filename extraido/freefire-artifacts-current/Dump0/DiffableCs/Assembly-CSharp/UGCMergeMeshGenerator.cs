// Dll : Assembly-CSharp.dll
// Namespace: 
public class UGCMergeMeshGenerator // TypeDefIndex: 406
{

	// Fields
	private UGCMergeMeshGenerator.GridLayerInfo m_layer0; // 0x10
	private UGCMergeMeshGenerator.GridLayerInfo m_layer1; // 0x18
	private UGCMergeMeshGenerator.GridLayerInfo m_layer2; // 0x20
	private int m_cantMergeScore; // 0x28

	// Methods

	// RVA: 0x2AC0034 Offset: 0x2AC0034 VA: 0x2AC0034
	public void Generate(List<UGCMergeMeshGenerator.MergeObjectData> objList, List<UGCMergeMeshGenerator.MergedObjectResult> resultList) { }

	// RVA: 0x2AC0A30 Offset: 0x2AC0A30 VA: 0x2AC0A30
	private void getLayerResult(UGCMergeMeshGenerator.GridLayerInfo layer, List<UGCMergeMeshGenerator.MergedObjectResult> resultList) { }

	// RVA: 0x2AC05C0 Offset: 0x2AC05C0 VA: 0x2AC05C0
	private void processGridLayer(UGCMergeMeshGenerator.GridInfo[] gridList) { }

	// RVA: 0x2AC0108 Offset: 0x2AC0108 VA: 0x2AC0108
	private void splitObjectsByGrid(List<UGCMergeMeshGenerator.MergeObjectData> objList) { }

	// RVA: 0x2AC0D98 Offset: 0x2AC0D98 VA: 0x2AC0D98
	private void mergeGrid(UGCMergeMeshGenerator.GridInfo grid) { }

	// RVA: 0x2AC16E0 Offset: 0x2AC16E0 VA: 0x2AC16E0
	private void mergeObjectList(List<UGCMergeMeshGenerator.MergeObjectData> objList, UGCMergeMeshGenerator.MergeResult result) { }

	// RVA: 0x2AC1370 Offset: 0x2AC1370 VA: 0x2AC1370
	private int calcMergeScoreGrid(UGCMergeMeshGenerator.MergeObjectData obj, UGCMergeMeshGenerator.GridInfo grid) { }

	// RVA: 0x2AC1B58 Offset: 0x2AC1B58 VA: 0x2AC1B58
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class RenderInfo // TypeDefIndex: 399
{

	// Fields
	public string TexturesKey; // 0x10
	public string ShaderKey; // 0x18

	// Methods

	// RVA: 0x2AC1B68 Offset: 0x2AC1B68 VA: 0x2AC1B68
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MergeObjectData // TypeDefIndex: 400
{

	// Fields
	public UGCMergeMeshGenerator.RenderInfo[] renderList; // 0x10
	public Vector3 position; // 0x18
	public int meshPolyCount; // 0x24
	public string entityID; // 0x28
	public int scoreInSelfGrid; // 0x30
	public int mergedLayerIndex; // 0x34
	public int mergedGridIndex; // 0x38
	public NPKFENPENND.OMGLNGIMMBP mergeUnitInfo; // 0x40
	public bool disableCollider; // 0x48

	// Methods

	// RVA: 0x2AC1B70 Offset: 0x2AC1B70 VA: 0x2AC1B70
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MergedObjectResult // TypeDefIndex: 401
{

	// Fields
	public List<UGCMergeMeshGenerator.MergeObjectData> mergedObjList; // 0x10
	public SceneEditObjectBase parent; // 0x18
	public Vector3 localPosition; // 0x20
	public List<NPKFENPENND.FEDELMLOPJN> generateObjectList; // 0x30

	// Methods

	// RVA: 0x2AC0D90 Offset: 0x2AC0D90 VA: 0x2AC0D90
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class MergeBatch // TypeDefIndex: 402
{

	// Fields
	public string TexturesKey; // 0x10
	public string ShaderKey; // 0x18
	public List<UGCMergeMeshGenerator.MergeObjectData> objList; // 0x20
	public int objCountOnPreBatch; // 0x28

	// Methods

	// RVA: 0x2AC1A2C Offset: 0x2AC1A2C VA: 0x2AC1A2C
	public void AddObject(UGCMergeMeshGenerator.MergeObjectData obj) { }

	// RVA: 0x2AC1B80 Offset: 0x2AC1B80 VA: 0x2AC1B80
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class MergeResult // TypeDefIndex: 403
{

	// Fields
	public List<UGCMergeMeshGenerator.MergeBatch> batchList; // 0x10

	// Methods

	// RVA: 0x2AC1824 Offset: 0x2AC1824 VA: 0x2AC1824
	public UGCMergeMeshGenerator.MergeBatch GetMergeBatch(string texturesKey, string shaderKey) { }

	// RVA: 0x2AC1B88 Offset: 0x2AC1B88 VA: 0x2AC1B88
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class GridInfo // TypeDefIndex: 404
{

	// Fields
	public List<UGCMergeMeshGenerator.MergeObjectData> gridObjectList; // 0x10
	public UGCMergeMeshGenerator.MergeResult result; // 0x18
	public List<UGCMergeMeshGenerator.MergeObjectData> cantMergeObjectList; // 0x20
	public UGCMergeMeshGenerator.GridLayerInfo ownerLayer; // 0x28
	public int gridIndex; // 0x30
	public int parentLayerGridIndex; // 0x34
	public Vector3 position; // 0x38

	// Methods

	// RVA: 0x2AC1B90 Offset: 0x2AC1B90 VA: 0x2AC1B90
	public void Create(UGCMergeMeshGenerator.GridLayerInfo layer, int index) { }

	// RVA: 0x2AC1420 Offset: 0x2AC1420 VA: 0x2AC1420
	public UGCMergeMeshGenerator.GridInfo GetParentGrid() { }

	// RVA: 0x2AC1058 Offset: 0x2AC1058 VA: 0x2AC1058
	public void GetNearGridList(List<UGCMergeMeshGenerator.GridInfo> nearGridList) { }

	// RVA: 0x2AC1C98 Offset: 0x2AC1C98 VA: 0x2AC1C98
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class GridLayerInfo // TypeDefIndex: 405
{

	// Fields
	public UGCMergeMeshGenerator.GridInfo[] m_gridList; // 0x10
	public int m_layerIndex; // 0x18
	public float m_gridSize; // 0x1C
	public float m_gridStartX; // 0x20
	public float m_gridStartZ; // 0x24
	public int m_gridCountX; // 0x28
	public int m_gridCountZ; // 0x2C
	public UGCMergeMeshGenerator.GridLayerInfo parentLayer; // 0x30

	// Methods

	// RVA: 0x2AC1468 Offset: 0x2AC1468 VA: 0x2AC1468
	public bool Pos2GridIndex(Vector3 pos, out int outGridIndex) { }

	// RVA: 0x2AC1CA0 Offset: 0x2AC1CA0 VA: 0x2AC1CA0
	public bool GridIndex2Center(int gridIndex, out Vector3 outCenterPos) { }

	// RVA: 0x2AC1C74 Offset: 0x2AC1C74 VA: 0x2AC1C74
	public bool GridIndex2GridXZ(int gridIndex, out int gridX, out int gridZ) { }

	// RVA: 0x2AC14E0 Offset: 0x2AC14E0 VA: 0x2AC14E0
	public UGCMergeMeshGenerator.GridInfo GetOrCreateGridInfo(int gridIndex) { }

	// RVA: 0x2AC1450 Offset: 0x2AC1450 VA: 0x2AC1450
	public void .ctor() { }
}
