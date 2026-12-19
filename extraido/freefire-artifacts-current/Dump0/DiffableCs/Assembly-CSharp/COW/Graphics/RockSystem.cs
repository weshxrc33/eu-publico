// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class RockSystem : MonoBehaviour // TypeDefIndex: 32610
{

	// Fields
	public static bool m_debugSwitchRock; // 0x0
	[SerializeField]
	public List<GameObject> m_rockTypeList; // 0x20
	[SerializeField]
	public List<RockSystem.DistributionData> m_distributionDataList; // 0x28
	private List<RockSystem.SimulationData> m_simulationDataList; // 0x30
	private List<RockSystem.RockData> m_rockDataList; // 0x38
	private Transform m_attachRockMeshParent; // 0x40
	private List<int> m_potentVisRockList; // 0x48
	private List<int> m_potentVisShadowRockList; // 0x50
	private List<RockSystem.RockGroupData> m_visibleRockGroupList; // 0x58
	private List<RockSystem.RockGroupData> m_visibleShadowRockGroupList; // 0x60
	private RockSystem.GraphicsQualityRock m_graphicsQualityRock; // 0x68
	private int m_qualityRockID; // 0x70
	private int m_graphQualityRockID; // 0x74
	private float m_mapWidth; // 0x78
	private float m_mapStartPosX; // 0x7C
	private float m_mapStartPosZ; // 0x80
	private const float m_distToCamera = 2;
	private const int m_rockGroupIndNum = 6;
	private int m_curRockGroupNum; // 0x84
	private int m_curShadowRockGroupNum; // 0x88
	private const float m_rockGroupFarClipPos = -100000;
	private int m_rockLayerMask; // 0x8C
	private List<int> m_visRockGroupLOD0List; // 0x90
	private List<int> m_visRockGroupLOD1List; // 0x98
	private List<int> m_visLastRockGroupLOD1List; // 0xA0
	private List<int> m_visRockGroupShadowList; // 0xA8
	private Dictionary<int, List<int>> m_rockGroupLOD0Dict; // 0xB0
	private Dictionary<int, List<int>> m_rockGroupLOD1Dict; // 0xB8
	private Dictionary<int, List<int>> m_rockGroupShadowDict; // 0xC0
	private const float m_rockGridSize = 60;
	private int m_mapRockGridWidth; // 0xC8
	private Dictionary<int, RockSystem.RockGridData> m_disGridRock0IDDict; // 0xD0
	private Dictionary<int, RockSystem.RockGridData> m_disGridRock1IDDict; // 0xD8
	private Dictionary<int, RockSystem.RockGridData> m_disGridRock2IDDict; // 0xE0
	private Camera m_camera; // 0xE8
	private byte m_fadeSpeedCount; // 0xF0
	private Material m_shadowMat; // 0xF8
	private Material m_shadowRTMat; // 0x100
	private SceneGraphics m_sceneGraphcisInst; // 0x108
	private Vector2 m_lightDir; // 0x110
	private Vector2 m_penLightDir; // 0x118
	private List<int> m_foundPotentialGridList; // 0x120
	public GameObject m_bigRockPreivewGO; // 0x128
	public GameObject m_medRockPreivewGO; // 0x130
	private bool m_isPreviewDone; // 0x138
	public GameObject m_bigRocks; // 0x140
	public GameObject m_medRocks; // 0x148
	private Renderer[] m_bigRocksRenderer; // 0x150
	private Renderer[] m_medRocksRenderer; // 0x158
	private Vector2[] points; // 0x160
	private int m_tmpVisCount; // 0x168

	// Methods

	// RVA: 0x5674C48 Offset: 0x5674C48 VA: 0x5674C48
	private void Start() { }

	// RVA: 0x5674CC8 Offset: 0x5674CC8 VA: 0x5674CC8
	public void Init() { }

	// RVA: 0x5675888 Offset: 0x5675888 VA: 0x5675888
	private void LateUpdate() { }

	// RVA: 0x5675944 Offset: 0x5675944 VA: 0x5675944
	public void SimuateRock() { }

	// RVA: 0x56759BC Offset: 0x56759BC VA: 0x56759BC
	private void RockFade() { }

	// RVA: 0x567579C Offset: 0x567579C VA: 0x567579C
	public void InitRockMeshes() { }

	// RVA: 0x56766C8 Offset: 0x56766C8 VA: 0x56766C8
	private void DisableRockInstances() { }

	// RVA: 0x5676A28 Offset: 0x5676A28 VA: 0x5676A28
	private void InitRockTypes() { }

	// RVA: 0x5676374 Offset: 0x5676374 VA: 0x5676374
	private void DrawRock() { }

	// RVA: 0x5675CFC Offset: 0x5675CFC VA: 0x5675CFC
	private void FindPotentVisibleRock() { }

	// RVA: 0x5677510 Offset: 0x5677510 VA: 0x5677510
	private void FindPotentialRock(Vector2 camFruLeft, Vector2 camFruRight, ref Vector2 camPosition, ref Vector2 camForward, float camCosHalfFov, int rockType, Dictionary<int, RockSystem.RockGridData> disGridRockIDDict, int bias) { }

	// RVA: 0x5677E20 Offset: 0x5677E20 VA: 0x5677E20
	private bool IsGOVisible(ref Vector2 camPosition, ref Vector2 camForward, float camCosHalfFov, ref Vector2 minVec, ref Vector2 maxVec) { }

	[IDTag(1)]
	// RVA: 0x56760C4 Offset: 0x56760C4 VA: 0x56760C4
	private void BuildVisibleRock() { }

	[IDTag(0)]
	// RVA: 0x56780E4 Offset: 0x56780E4 VA: 0x56780E4
	private void BuildVisibleRock(ref Vector2 camPosition, ref Vector2 camForward, float camCosHalfFov) { }

	// RVA: 0x5679588 Offset: 0x5679588 VA: 0x5679588
	private void BuildShadowRock() { }

	// RVA: 0x5679CAC Offset: 0x5679CAC VA: 0x5679CAC
	private void EnableRuntimeRockShader(bool isEnable) { }

	// RVA: 0x5679270 Offset: 0x5679270 VA: 0x5679270
	private void FadeRockLOD(ref RockSystem.SimulationData simData, int id, byte newLOD, byte lastLOD, byte changingLOD) { }

	// RVA: 0x56794AC Offset: 0x56794AC VA: 0x56794AC
	private int GetFadeCoeff(ref RockSystem.SimulationData simData, int lod0, int lod1) { }

	// RVA: 0x567941C Offset: 0x567941C VA: 0x567941C
	private void UpdateFadeCoeff(ref RockSystem.SimulationData simData) { }

	// RVA: 0x5679374 Offset: 0x5679374 VA: 0x5679374
	private void SetFadeInfo(ref RockSystem.SimulationData simData, byte newLod, byte lastLod, byte count) { }

	// RVA: 0x5679D60 Offset: 0x5679D60 VA: 0x5679D60
	public void .ctor() { }

	// RVA: 0x567A228 Offset: 0x567A228 VA: 0x567A228
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class DistributionData // TypeDefIndex: 32603
{

	// Fields
	public int m_meshID; // 0x10
	public int m_smallRockTypeID; // 0x14
	public Vector2 m_boundMin; // 0x18
	public Vector2 m_boundMax; // 0x20
	public Matrix4x4 m_transform; // 0x28
	public Vector3 m_scale; // 0x68

	// Methods

	// RVA: 0x56ABEBC Offset: 0x56ABEBC VA: 0x56ABEBC
	public void .ctor(int meshID, int smallRockTypeID, Matrix4x4 transform, Bounds bounds, Quaternion rotation, Vector3 scale) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SimulationData // TypeDefIndex: 32604
{

	// Fields
	public byte m_lodID; // 0x10
	public byte m_lastLodID; // 0x11
	public byte m_newLodID; // 0x12
	public byte m_fadeCount; // 0x13
	public int m_visCount; // 0x14

	// Methods

	// RVA: 0x56ABF74 Offset: 0x56ABF74 VA: 0x56ABF74
	public void .ctor(GameObject go, int id) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RockData // TypeDefIndex: 32605
{

	// Fields
	public GameObject m_go; // 0x10
	public List<Mesh> m_meshList; // 0x18
	public List<Material> m_materialList; // 0x20
	public List<MaterialPropertyBlock> m_materialPropBlockList; // 0x28

	// Methods

	// RVA: 0x56ABFA4 Offset: 0x56ABFA4 VA: 0x56ABFA4
	public void .ctor(GameObject go, List<Material> materialList, List<Mesh> meshList, List<MaterialPropertyBlock> matPropBlockList) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class RockGroupData // TypeDefIndex: 32606
{

	// Fields
	public int m_id; // 0x10
	public int m_lod; // 0x14
	public int m_meshID; // 0x18
	public Vector3 m_position; // 0x1C
	public Matrix4x4 m_rotateMatrix; // 0x28
	public Matrix4x4 m_translateMatrix; // 0x68
	public Matrix4x4 m_transRotateMatrix; // 0xA8

	// Methods

	// RVA: 0x56AC024 Offset: 0x56AC024 VA: 0x56AC024
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GraphicsQualityRock // TypeDefIndex: 32607
{

	// Fields
	public object[] m_lodDist; // 0x10
	public float[] m_viewDist; // 0x18
	public int[] m_viewGridSize; // 0x20
	public object[] m_graphicsQuality; // 0x28

	// Methods

	// RVA: 0x56AC094 Offset: 0x56AC094 VA: 0x56AC094
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class RockTypeData // TypeDefIndex: 32608
{

	// Fields
	public int m_billboardNum; // 0x10

	// Methods

	// RVA: 0x56AC29C Offset: 0x56AC29C VA: 0x56AC29C
	public void .ctor(int billboardNum) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class RockGridData // TypeDefIndex: 32609
{

	// Fields
	public List<int> m_ids; // 0x10
	public Vector2 m_min; // 0x18
	public Vector2 m_max; // 0x20

	// Methods

	// RVA: 0x56AC2C8 Offset: 0x56AC2C8 VA: 0x56AC2C8
	public void .ctor() { }
}
