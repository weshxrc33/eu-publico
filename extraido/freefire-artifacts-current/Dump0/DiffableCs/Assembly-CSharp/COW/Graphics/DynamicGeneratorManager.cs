// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class DynamicGeneratorManager // TypeDefIndex: 32561
{

	// Fields
	private List<DynamicGeneratorGroup> m_dynamicGenGroupList; // 0x10
	private List<DynamicGeneratorManager.DynamicPrefabInfo> m_dynamicPrefabList; // 0x18
	private List<DynamicGeneratorManager.DynamicPrefabInfo> m_dynamicGroupPrefabList; // 0x20
	private DynamicGeneratorManager.DynamicInstanceSet[] m_dynamicInstSet; // 0x28
	private List<DynamicGeneratorManager.DynamicPrefabMesh> m_dynamicPrefabMeshList; // 0x30
	private List<DynamicGeneratorManager.DynamicPrefabMesh> m_dynamicGroupPrefabMeshList; // 0x38
	private Camera m_camera; // 0x40
	private DynamicGeneratorManager.GraphicsQualityConfig m_graphQualityConf; // 0x48
	private int m_systemQualityID; // 0x50
	private int m_graphQualityID; // 0x54
	private int m_groupQualityID; // 0x58
	private Vector2 m_camForward; // 0x5C
	private Vector2 m_realCamPosition; // 0x64
	private Vector2 m_camPosition; // 0x6C
	private float m_camCosHalfFov; // 0x74
	private bool m_camLookingDown; // 0x78
	private const int m_dynInstanceGroupNum = 10;
	private const float m_distToCamera = 2;
	private int m_usedGroupMeshPoolNum; // 0x7C
	private List<DynamicGeneratorManager.DynamicInstanceGroupMesh> m_instGroupMeshPoolList; // 0x80
	private object[] m_mapGridCount; // 0x88
	private Matrix4x4 m_shaderRotateMatrix; // 0x90
	private int m_layerMask; // 0xD0
	private List<List<int>> m_cachedGroupList; // 0xD8
	private List<List<DynamicGeneratorManager.DynamicInstanceGroupMesh>> m_cachedGroupMeshList; // 0xE0
	private int m_cachedGroupNum; // 0xE8
	private int m_cachedGroupMeshNum; // 0xEC
	private Material m_shadowMat; // 0xF0
	private Material m_shadowRTMat; // 0xF8
	private int m_translateMatrix; // 0x100
	private int m_rotateMatrix; // 0x104
	private int m_transRotateMatrix; // 0x108
	private int m_fadeFactor; // 0x10C
	private int m_transformVec; // 0x110
	private int m_posMatrix0ID; // 0x114
	private int m_posMatrix1ID; // 0x118
	[CompilerGenerated]
	private float <CamRotDelta>k__BackingField; // 0x11C
	[CompilerGenerated]
	private float <CamPosDelta>k__BackingField; // 0x120
	private Quaternion m_LastCamRotation; // 0x124
	private Vector3 m_LastCamPosition; // 0x134
	public bool buildDynamics; // 0x140
	private bool m_EnablePreZPass; // 0x141
	private int[] m_lastCamGridIDs; // 0x148
	private object[] m_visGrids; // 0x150
	private List<int> m_visGridList; // 0x158
	private List<int> m_invisGridList; // 0x160
	private List<int> m_potentVisibleList; // 0x168
	private List<int> m_gridVisibleList; // 0x170
	private Vector2[] points; // 0x178
	public Matrix4x4 m_posMatrix0; // 0x180
	public Matrix4x4 m_posMatrix1; // 0x1C0

	// Properties
	public float CamRotDelta { get; set; }
	public float CamPosDelta { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x5638920 Offset: 0x5638920 VA: 0x5638920
	public float get_CamRotDelta() { }

	[CompilerGenerated]
	// RVA: 0x5638928 Offset: 0x5638928 VA: 0x5638928
	private void set_CamRotDelta(float value) { }

	[CompilerGenerated]
	// RVA: 0x5638930 Offset: 0x5638930 VA: 0x5638930
	public float get_CamPosDelta() { }

	[CompilerGenerated]
	// RVA: 0x5638938 Offset: 0x5638938 VA: 0x5638938
	private void set_CamPosDelta(float value) { }

	// RVA: 0x5638940 Offset: 0x5638940 VA: 0x5638940
	public void Init(Camera camera, List<DynamicGeneratorGroup> dynamicGenGroupList) { }

	// RVA: 0x5638F34 Offset: 0x5638F34 VA: 0x5638F34
	private void InitShaderPropertyVals() { }

	// RVA: 0x56390BC Offset: 0x56390BC VA: 0x56390BC
	private void InitDynGenGroupList(List<DynamicGeneratorGroup> dynamicGenGroupList) { }

	// RVA: 0x5639F98 Offset: 0x5639F98 VA: 0x5639F98
	private void InitDynamicGroup(List<DynamicGeneratorGroup> dynamicGroupList) { }

	// RVA: 0x563C5A8 Offset: 0x563C5A8 VA: 0x563C5A8
	public void AddDynamicGroupList(List<DynamicGeneratorGroup> dynamicGroupList) { }

	// RVA: 0x5639A3C Offset: 0x5639A3C VA: 0x5639A3C
	private void InitCSVData() { }

	// RVA: 0x56395B4 Offset: 0x56395B4 VA: 0x56395B4
	private void InitQualityID() { }

	// RVA: 0x563A798 Offset: 0x563A798 VA: 0x563A798
	private void InitPrefabMesh(List<DynamicGeneratorManager.DynamicPrefabInfo> prefabList, List<DynamicGeneratorManager.DynamicPrefabMesh> prefabMeshList) { }

	// RVA: 0x563BDD8 Offset: 0x563BDD8 VA: 0x563BDD8
	private void InitDistributionData(DynamicGeneratorManager.DynamicInstanceSet[] dstSet, Dictionary<int, DynamicGeneratorManager.DynamicInstanceSet> srcSet) { }

	// RVA: 0x563CD24 Offset: 0x563CD24 VA: 0x563CD24
	private void RefreshCameTransDelta() { }

	// RVA: 0x563CF74 Offset: 0x563CF74 VA: 0x563CF74
	public void Tick() { }

	// RVA: 0x563D21C Offset: 0x563D21C VA: 0x563D21C
	public bool NeedBuildDynamics() { }

	// RVA: 0x563D3A8 Offset: 0x563D3A8 VA: 0x563D3A8
	private void BuildVisibleColliders() { }

	// RVA: 0x563E460 Offset: 0x563E460 VA: 0x563E460
	private void UpdateCamPos() { }

	// RVA: 0x563DD9C Offset: 0x563DD9C VA: 0x563DD9C
	private void BuildVisSets() { }

	// RVA: 0x563E64C Offset: 0x563E64C VA: 0x563E64C
	private void BuildVisibleSet(int type, ref DynamicGeneratorManager.DynamicInstanceSet dynInstSet) { }

	// RVA: 0x563F37C Offset: 0x563F37C VA: 0x563F37C
	private bool IsGOVisible(ref Vector2 minVec, ref Vector2 maxVec) { }

	// RVA: 0x563F618 Offset: 0x563F618 VA: 0x563F618
	private void BuildVisibleInstances(DynamicGeneratorManager.DynamicInstanceSet dynInstSet, ref List<int> potentVisibleList, bool bTurnOffViewFrustumCull = false) { }

	// RVA: 0x563E2E0 Offset: 0x563E2E0 VA: 0x563E2E0
	private void BuildVisInstanceMovement() { }

	// RVA: 0x563E33C Offset: 0x563E33C VA: 0x563E33C
	private void BuildVisInstanceMeshes() { }

	// RVA: 0x563FDFC Offset: 0x563FDFC VA: 0x563FDFC
	private void BuildVisInstanceMesh(DynamicGeneratorManager.DynamicInstanceSet dynInstSet) { }

	// RVA: 0x5640978 Offset: 0x5640978 VA: 0x5640978
	private void FillGroupMesh(DynamicGeneratorManager.DynamicInstanceGroupMesh groupMesh, int instGroupCount, int indNum) { }

	// RVA: 0x56407D0 Offset: 0x56407D0 VA: 0x56407D0
	private void BuildVisInstanceGenericMesh(int instGroupCount, DynamicGeneratorManager.DynamicInstanceGroupMesh groupMesh, ref Matrix4x4 transform, ref Vector3 scale, int id) { }

	// RVA: 0x5640704 Offset: 0x5640704 VA: 0x5640704
	private void BuildVisInstanceTreeMesh(int instGroupCount, DynamicGeneratorManager.DynamicInstanceGroupMesh groupMesh, DynamicGeneratorManager.DistributionData distData) { }

	// RVA: 0x563E3D0 Offset: 0x563E3D0 VA: 0x563E3D0
	private void DrawVisInstances() { }

	// RVA: 0x5640B14 Offset: 0x5640B14 VA: 0x5640B14
	private void DrawVisInstance(DynamicGeneratorManager.DynamicInstanceSet dynInstSet) { }

	[IDTag(1)]
	// RVA: 0x5640EC0 Offset: 0x5640EC0 VA: 0x5640EC0
	private void DrawGeneric(DynamicGeneratorManager.DistributionData distData, DynamicGeneratorManager.SimulationData simData) { }

	[IDTag(0)]
	// RVA: 0x5641E24 Offset: 0x5641E24 VA: 0x5641E24
	private void DrawGeneric(DynamicGeneratorManager.DistributionData distData, Vector3 pos, int lod) { }

	// RVA: 0x5641724 Offset: 0x5641724 VA: 0x5641724
	private void DrawGenericGroup(DynamicGeneratorManager.DynamicInstanceGroupMesh groupMesh, DynamicGenerator.GeneratorType type, bool isReceiveShadow) { }

	// RVA: 0x5640E48 Offset: 0x5640E48 VA: 0x5640E48
	private void DrawGrass(DynamicGeneratorManager.DistributionData distData, DynamicGeneratorManager.SimulationData simData) { }

	// RVA: 0x5640F50 Offset: 0x5640F50 VA: 0x5640F50
	private void DrawGrassGroup(DynamicGeneratorManager.DynamicInstanceGroupMesh groupMesh) { }

	// RVA: 0x56411F0 Offset: 0x56411F0 VA: 0x56411F0
	private void DrawTreeGroup(DynamicGeneratorManager.DynamicInstanceGroupMesh groupMesh) { }

	// RVA: 0x564228C Offset: 0x564228C VA: 0x564228C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class DistributionData // TypeDefIndex: 32551
{

	// Fields
	public int m_meshID; // 0x10
	public DynamicGenerator.GeneratorType m_type; // 0x14
	public CGNABIPCLIJ m_activityHideType; // 0x18
	public Vector3 m_position; // 0x1C
	public Vector3 m_scale; // 0x28
	public Quaternion m_rotation; // 0x34
	public Vector2 m_boundMin; // 0x44
	public Vector2 m_boundMax; // 0x4C
	public int m_dirRndID; // 0x54

	// Methods

	// RVA: 0x56429C8 Offset: 0x56429C8 VA: 0x56429C8
	public void .ctor(int meshID, int dirRndID, DynamicGenerator.GeneratorType type, Vector3 pos, Vector3 scale, Quaternion roation, Bounds bounds) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SimulationData // TypeDefIndex: 32552
{

	// Fields
	public DynamicGeneratorManager.SimulationCachedData m_cachedData; // 0x10
	public GameObject m_go; // 0x18
	public int m_lodID; // 0x20
	public int m_lastLodID; // 0x24
	public int m_newLodID; // 0x28
	public int m_fadeCount; // 0x2C
	public bool m_isVisible; // 0x30
	public Vector3 m_direction; // 0x34
	public Vector3 m_position; // 0x40

	// Methods

	// RVA: 0x563CC40 Offset: 0x563CC40 VA: 0x563CC40
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SimulationCachedData // TypeDefIndex: 32553
{

	// Fields
	public Vector4 m_boundPoint; // 0x10
	public Matrix4x4 m_transform; // 0x20
	public Vector3 m_worldPos; // 0x60
	public Vector3[] m_treeBillboardVerts; // 0x70

	// Methods

	// RVA: 0x563CC80 Offset: 0x563CC80 VA: 0x563CC80
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class DynamicPrefabInfo // TypeDefIndex: 32554
{

	// Fields
	public GameObject m_prefab; // 0x10
	public GameObject m_collider; // 0x18
	public DynamicGenerator.GeneratorType m_type; // 0x20
	public int m_individualNum; // 0x24
	public bool m_receiveShadow; // 0x28

	// Methods

	// RVA: 0x5642A98 Offset: 0x5642A98 VA: 0x5642A98
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DynamicPrefabMesh // TypeDefIndex: 32555
{

	// Fields
	public bool SelfVisible; // 0x10
	public DynamicMeshVisibleHelper MeshVisibleHelper; // 0x18
	public List<DynamicGeneratorManager.DynamicPrefabSubMesh> m_subMeshList; // 0x20

	// Methods

	// RVA: 0x563C654 Offset: 0x563C654 VA: 0x563C654
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DynamicPrefabSubMesh // TypeDefIndex: 32556
{

	// Fields
	public GameObject m_go; // 0x10
	public List<Mesh> m_meshList; // 0x18
	public List<Renderer> m_rendererList; // 0x20
	public List<Material> m_materialList; // 0x28
	public List<MaterialPropertyBlock> m_materialPropBlockList; // 0x30
	public List<List<Material>> m_subMeshShareMatList; // 0x38
	public Vector3 m_position; // 0x40

	// Methods

	// RVA: 0x563C6E0 Offset: 0x563C6E0 VA: 0x563C6E0
	public void .ctor(GameObject go, List<Renderer> rendererList, List<Mesh> meshList, List<MaterialPropertyBlock> matPropBlockList, List<Material> matList, Vector3 pos) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DynamicInstanceGroupMesh // TypeDefIndex: 32557
{

	// Fields
	public int m_id; // 0x10
	public int m_meshID; // 0x14
	public int m_lodID; // 0x18
	public int m_instNum; // 0x1C
	public float[] m_fadeFactor; // 0x20
	public Vector3 m_position; // 0x28
	public Vector4[] m_transformVecArray; // 0x38
	public Matrix4x4 m_rotateMatrix; // 0x40
	public Matrix4x4 m_translateMatrix; // 0x80
	public Matrix4x4 m_transRotateMatrix; // 0xC0

	// Methods

	// RVA: 0x56396E4 Offset: 0x56396E4 VA: 0x56396E4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GridInfo // TypeDefIndex: 32558
{

	// Fields
	public List<int> m_ids; // 0x10
	public Vector2 m_min; // 0x18
	public Vector2 m_max; // 0x20

	// Methods

	// RVA: 0x563CC88 Offset: 0x563CC88 VA: 0x563CC88
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DynamicInstanceSet // TypeDefIndex: 32559
{

	// Fields
	public int m_type; // 0x10
	public List<DynamicGeneratorManager.DistributionData> m_distributionDataList; // 0x18
	public List<DynamicGeneratorManager.SimulationData> m_simulationDataList; // 0x20
	public Dictionary<int, DynamicGeneratorManager.GridInfo> m_disGridIDDict; // 0x28
	public List<int> m_visInstanceList; // 0x30
	public Dictionary<int, List<int>> m_visInstanceGroupDict; // 0x38
	public Dictionary<int, List<DynamicGeneratorManager.DynamicInstanceGroupMesh>> m_visInstanceGroupMeshDict; // 0x40
	public Dictionary<int, List<GameObject>> m_visColliderDict; // 0x48
	public bool m_hasDynColliders; // 0x50

	// Methods

	// RVA: 0x56397C4 Offset: 0x56397C4 VA: 0x56397C4
	public void .ctor(int type) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GraphicsQualityConfig // TypeDefIndex: 32560
{

	// Fields
	public object[] m_lodDist; // 0x10
	public object[] m_viewDist; // 0x18
	public float[] m_gridSize; // 0x20
	public object[] m_viewGridCount; // 0x28
	public object[] m_graphicsQuality; // 0x30

	// Methods

	// RVA: 0x5642750 Offset: 0x5642750 VA: 0x5642750
	public void .ctor() { }
}
