// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class TreeSystem : MonoBehaviour // TypeDefIndex: 32639
{

	// Fields
	private static Matrix4x4[] m_instancingMatrix; // 0x0
	public static bool m_debugSwitchTree; // 0x8
	public static bool m_debugSwitchVeg; // 0x9
	[SerializeField]
	public List<GameObject> m_vegetationTypeList; // 0x20
	[SerializeField]
	public List<TreeSystem.DistributionData> m_distributionDataList; // 0x28
	[SerializeField]
	public List<GameObject> m_BillboardList; // 0x30
	public List<string> m_vegetationTypeResIDList; // 0x38
	public List<string> m_vegetationBillboardResIDList; // 0x40
	public List<string> m_vegetationPSBillboardResIDLIst; // 0x48
	public GameObject m_cactusBillboard; // 0x50
	public GameObject m_palmBillboard; // 0x58
	public GameObject m_whiteBirchBillboard; // 0x60
	public GameObject m_shrub1Billboard; // 0x68
	public GameObject m_shrub2Billboard; // 0x70
	public GameObject m_shrub3Billboard; // 0x78
	public GameObject m_shrub4Billboard; // 0x80
	public GameObject m_cactusPSBillboard; // 0x88
	public GameObject m_palmPSBillboard; // 0x90
	public GameObject m_whiteBirchPSBillboard; // 0x98
	public GameObject m_shrub1PSBillboard; // 0xA0
	public GameObject m_shrub2PSBillboard; // 0xA8
	public GameObject m_shrub3PSBillboard; // 0xB0
	public GameObject m_shrub4PSBillboard; // 0xB8
	private List<TreeSystem.SimulationData> m_simulationDataList; // 0xC0
	private List<TreeSystem.VegetationData> m_vegetationDataList; // 0xC8
	[SerializeField]
	public List<Vector3> m_ScaleTypeList; // 0xD0
	[SerializeField]
	public List<Vector3> m_RotationTypeList; // 0xD8
	[SerializeField]
	public List<int> m_TreeTypeRandMaskList; // 0xE0
	private List<List<int>> m_TreeTypeRandList; // 0xE8
	private int m_maxScaleIDType; // 0xF0
	private Transform m_attachTreeMeshParent; // 0xF8
	private List<int> m_potentVisTreeList; // 0x100
	private List<int> m_potentVisShadowTreeList; // 0x108
	private List<TreeSystem.TreeGroupData> m_visibleTreeGroupList; // 0x110
	private List<TreeSystem.TreeGroupData> m_visibleShadowTreeGroupList; // 0x118
	private List<TreeSystem.TreeInstanceData> m_visibleTreeInstanceList; // 0x120
	private List<TreeSystem.TreeInstanceData> m_visibleShadowTreeInstanceList; // 0x128
	private TreeSystem.GraphicsQualityVeg m_graphicsQualityVeg; // 0x130
	private int m_qualityVegID; // 0x138
	private int m_graphQualityVegID; // 0x13C
	[SerializeField]
	public float m_mapWidth; // 0x140
	[SerializeField]
	public float m_mapHeight; // 0x144
	[SerializeField]
	public float m_mapStartPosX; // 0x148
	[SerializeField]
	public float m_mapStartPosZ; // 0x14C
	private const float m_distToCamera = 2;
	private List<Color> m_globalTreeColorList; // 0x150
	private const int m_treeBillboardNum = 3;
	private const int m_treeBillboardVertsNum = 12;
	private int m_newTreeBillboardNum; // 0x158
	private int m_newTreeBillboardVertsNum; // 0x15C
	public const int m_treeGroupIndNum = 8;
	private int m_curTreeGroupNum; // 0x160
	private int m_curShadowTreeGroupNum; // 0x164
	private const int m_treeInstanceIndNum = 20;
	private int m_curTreeInstancingNum; // 0x168
	private int m_curShadowTreeInstancingNum; // 0x16C
	private int m_curBillboardTreeInstancingNum; // 0x170
	private int m_curPSBillboardTreeInstancingNum; // 0x174
	private const int m_treeGroupMax = 7000;
	private int m_treeGroupLowPSTotal; // 0x178
	private int m_treeGroupLowTotal; // 0x17C
	public const float m_treeGroupFarClipPos = -100000;
	private static float[] m_treeGroupRandomScale; // 0x10
	private Dictionary<int, TreeSystem.TreeGroupLowInfo> m_treeGroupLowInfoDict; // 0x180
	private Dictionary<int, TreeSystem.TreeGroupLowInfo> m_PStreeGroupLowInfoDict; // 0x188
	private int[] m_treeGroupLowIndices; // 0x190
	private int[] m_treeGroupLowPSIndices; // 0x198
	private List<Vector3> m_treeGroupLowVertsTmp; // 0x1A0
	private List<Vector3> m_treeGroupLowPSVertsTmp; // 0x1A8
	private List<Vector2> m_treeGroupLowUVsTmp; // 0x1B0
	private List<Vector2> m_treeGroupLowPSUVsTmp; // 0x1B8
	private Mesh m_treeGroupLowMesh; // 0x1C0
	private Mesh m_treeGroupLowPSMesh; // 0x1C8
	private Mesh m_treeInstanceLowMesh; // 0x1D0
	private Vector3 m_treeGroupLowPos; // 0x1D8
	private Material m_treeFarMat; // 0x1E8
	private Material m_treeFarDepthMat; // 0x1F0
	private int m_treeLayerMask; // 0x1F8
	private int m_treeFarLayerMask; // 0x1FC
	private HashSet<byte> m_hiddenRegionIDs; // 0x200
	private List<int> m_visTreeGroupLOD0List; // 0x208
	private List<int> m_visTreeGroupLOD1List; // 0x210
	private List<int> m_visTreeGroupFarList; // 0x218
	private List<int> m_visTreeGroupShadowList; // 0x220
	private List<TreeSystem.BushGroupInfo> m_visBushGroupLOD0List; // 0x228
	private List<TreeSystem.BushGroupInfo> m_visBushGroupLOD1List; // 0x230
	private Dictionary<int, List<int>> m_treeGroupLOD0Dict; // 0x238
	private Dictionary<int, List<int>> m_treeGroupLOD1Dict; // 0x240
	private Dictionary<int, List<int>> m_treeGroupShadowDict; // 0x248
	private const float m_treeGridSize = 60;
	private int m_mapTreeGridWidth; // 0x250
	private Dictionary<int, TreeSystem.VegetationGridData> m_disGridTreeIDDict; // 0x258
	private Camera m_camera; // 0x260
	private byte m_fadeSpeedCount; // 0x268
	private byte m_maxfadeSpeedCount; // 0x269
	private Vector3 m_lastCamPos; // 0x26C
	private const float BASE_START_LERP_SPEED = 6;
	private const float BASE_MAX_LERP_SPEED = 12;
	private static float START_LERP_SPEED; // 0x18
	private static float MAX_LERP_SPEED; // 0x1C
	private int m_treeScaleBias; // 0x278
	public int m_treeTypeBias; // 0x27C
	public bool m_IsVariableTreeTypeBias; // 0x280
	private short[] m_allTreeArray; // 0x288
	private List<short> m_newTreeList; // 0x290
	private object[] m_visTreePosID; // 0x298
	private Material m_shadowMat; // 0x2A0
	private Material m_shadowRTMat; // 0x2A8
	private SceneGraphics m_sceneGraphcisInst; // 0x2B0
	private Vector2 m_lightDir; // 0x2B8
	private Vector2 m_penLightDir; // 0x2C0
	private bool m_treeGroupLowMeshDirty; // 0x2C8
	private List<int> m_foundPotentialGridList; // 0x2D0
	private bool m_isRecalculateBound; // 0x2D8
	private List<TreeSystem.BushGroupInfo> m_freeGroupInoList; // 0x2E0
	private List<TreeSystem.BushGroupInfo> m_usedGroupInoList; // 0x2E8
	[SerializeField]
	public GameObject m_treeRootGO; // 0x2F0
	public GrassSystem m_grassSystem; // 0x2F8
	private static bool m_EnablePreZPass; // 0x20
	private static bool m_EnablePreZV2Pass; // 0x21
	public bool m_UseHoudiniData; // 0x300
	public float m_FadeInOutRatio; // 0x304
	public float FadeInSpeed; // 0x308
	public float FadeOutSpeed; // 0x30C
	private float m_FadeInSpeed; // 0x310
	private float m_FadeOutSpeed; // 0x314
	private const int STARDFRAMRATE = 30;
	private int m_frameRatio; // 0x318
	private int m_SpeedInterval; // 0x31C
	private HashSet<Texture> m_treeMatTextures; // 0x320
	private static readonly int s_MatPropIDPosMatrix0; // 0x24
	private static readonly int s_MatPropIDPosMatrix1; // 0x28
	private static readonly int s_MatPropIDPosBias; // 0x2C
	private bool m_ponyMapChangeTreeMaxNum; // 0x328
	private bool m_ponyTreeGridSort; // 0x329
	private float m_ponyMapViewFarRatio; // 0x32C
	private List<TreeSystem.GridInfo> m_GirdList; // 0x330
	private Stack<TreeSystem.GridInfo> m_GridInfoPool; // 0x338
	private int m_firstTreeID; // 0x340
	private bool m_IsNeoParadise; // 0x344
	private bool m_IsNeoParadiseMax; // 0x345
	private bool m_IsWorkShop; // 0x346
	private bool m_IsSonoran; // 0x347
	private bool m_IsShangrila; // 0x348
	private bool m_IsHippo; // 0x349
	private bool m_IsPony; // 0x34A
	private bool m_EnableRegionCollapse; // 0x34B
	private bool m_UseSecondRotMatrix; // 0x34C
	private bool m_SupportedInstancing; // 0x34D
	private bool m_EnableSplitUpdate; // 0x34E
	private bool bFindPotention; // 0x34F
	private Vector2[] points; // 0x350
	private bool bBuildTree; // 0x358
	private bool bDrawTree; // 0x359
	private int m_tmpVisCount; // 0x35C
	private int m_tmpVisTreeID; // 0x360
	public bool m_UseFEData; // 0x364
	private Dictionary<string, TreeSystemAppendingData> m_FETreeData; // 0x368

	// Properties
	public List<TreeSystem.TreeGroupData> VisibleTreeGroups { get; set; }

	// Methods

	// RVA: 0x5691460 Offset: 0x5691460 VA: 0x5691460
	public List<TreeSystem.TreeGroupData> get_VisibleTreeGroups() { }

	// RVA: 0x56914C0 Offset: 0x56914C0 VA: 0x56914C0
	private void set_VisibleTreeGroups(List<TreeSystem.TreeGroupData> value) { }

	// RVA: 0x5691530 Offset: 0x5691530 VA: 0x5691530
	public void UGCSetLightDir(Vector3 dir) { }

	// RVA: 0x56915CC Offset: 0x56915CC VA: 0x56915CC
	private void Start() { }

	// RVA: 0x5692D50 Offset: 0x5692D50 VA: 0x5692D50
	private void OnDestroy() { }

	// RVA: 0x5692EDC Offset: 0x5692EDC VA: 0x5692EDC
	private TreeSystem.GridInfo GetGridInfoFromPool() { }

	// RVA: 0x5693018 Offset: 0x5693018 VA: 0x5693018
	private void ReturnGridInfoToPool(TreeSystem.GridInfo gridInfo) { }

	// RVA: 0x56930F4 Offset: 0x56930F4 VA: 0x56930F4
	public void ClearGridList() { }

	// RVA: 0x56916FC Offset: 0x56916FC VA: 0x56916FC
	public void Init() { }

	// RVA: 0x5693A88 Offset: 0x5693A88 VA: 0x5693A88
	private void LateUpdate() { }

	// RVA: 0x5693AF4 Offset: 0x5693AF4 VA: 0x5693AF4
	public void SimuateVegetation(bool is_need_now = false) { }

	// RVA: 0x56960EC Offset: 0x56960EC VA: 0x56960EC
	public void SetRegionVisible(byte regionID, bool visible) { }

	// RVA: 0x56961E4 Offset: 0x56961E4 VA: 0x56961E4
	public void SetRegionsVisible(bool visible, byte[] regionIDs) { }

	// RVA: 0x56962A0 Offset: 0x56962A0 VA: 0x56962A0
	public bool IsRegionHidden(byte regionID) { }

	// RVA: 0x5696348 Offset: 0x5696348 VA: 0x5696348
	public void ClearHiddenRegions() { }

	// RVA: 0x5692B78 Offset: 0x5692B78 VA: 0x5692B78
	public void InitVegetationMeshes() { }

	// RVA: 0x569A1FC Offset: 0x569A1FC VA: 0x569A1FC
	private void DisableVegetationInstances() { }

	// RVA: 0x56932DC Offset: 0x56932DC VA: 0x56932DC
	private bool IsNeoParadise() { }

	// RVA: 0x5693408 Offset: 0x5693408 VA: 0x5693408
	private bool IsNeoParadiseMax() { }

	// RVA: 0x5693534 Offset: 0x5693534 VA: 0x5693534
	private bool IsWorkShop() { }

	// RVA: 0x5693660 Offset: 0x5693660 VA: 0x5693660
	private bool IsSonoran() { }

	// RVA: 0x5693704 Offset: 0x5693704 VA: 0x5693704
	private bool IsShangrila() { }

	// RVA: 0x5693830 Offset: 0x5693830 VA: 0x5693830
	private bool IsHippo() { }

	// RVA: 0x569395C Offset: 0x569395C VA: 0x569395C
	private bool IsPony() { }

	// RVA: 0x56963D8 Offset: 0x56963D8 VA: 0x56963D8
	private void InitVegetationTypes(bool forceUpdate = false) { }

	// RVA: 0x569A560 Offset: 0x569A560 VA: 0x569A560
	private void IncreaseABTextureRefIfNeed(Texture cut_tex, ref int ref_count) { }

	// RVA: 0x569A624 Offset: 0x569A624 VA: 0x569A624
	private void InitFarTreeMeshWithInstance() { }

	// RVA: 0x56995BC Offset: 0x56995BC VA: 0x56995BC
	private void InitFarTreeMeshes() { }

	// RVA: 0x569ACB0 Offset: 0x569ACB0 VA: 0x569ACB0
	public Material GetTreeMaterial(TreeSystem.TreeGroupData treeGroup) { }

	// RVA: 0x569AD88 Offset: 0x569AD88 VA: 0x569AD88
	public MaterialPropertyBlock GetTreeMaterialPropBlock(TreeSystem.TreeGroupData treeGroup) { }

	// RVA: 0x569AE60 Offset: 0x569AE60 VA: 0x569AE60
	public void OnScreenShotRendering() { }

	// RVA: 0x5694E40 Offset: 0x5694E40 VA: 0x5694E40
	private void DrawVegetation() { }

	// RVA: 0x569AEB8 Offset: 0x569AEB8 VA: 0x569AEB8
	private void DrawVegetationNow() { }

	// RVA: 0x569B27C Offset: 0x569B27C VA: 0x569B27C
	private void FixedFadeCountWithSpeed() { }

	// RVA: 0x5693DF4 Offset: 0x5693DF4 VA: 0x5693DF4
	private void FindPotentVisibleVegetation() { }

	// RVA: 0x569CF74 Offset: 0x569CF74 VA: 0x569CF74
	private Vector2 CalcBorderIntersection(Vector2 pos, Vector2 forward) { }

	// RVA: 0x569B50C Offset: 0x569B50C VA: 0x569B50C
	private void FindPotentialTree(Vector2 camFruLeft, Vector2 camFruRight, ref Vector2 camPosition, ref Vector2 camForward, float camCosHalfFov) { }

	// RVA: 0x569C328 Offset: 0x569C328 VA: 0x569C328
	private void FindPotentialShadowTree(Vector2 camFruLeft, Vector2 camFruRight, ref Vector2 camPosition, ref Vector2 camForward, float camCosHalfFov) { }

	// RVA: 0x569D110 Offset: 0x569D110 VA: 0x569D110
	private bool IsGOVisible(ref Vector2 camPosition, ref Vector2 camForward, float camCosHalfFov, ref Vector2 minVec, ref Vector2 maxVec) { }

	// RVA: 0x569D3D4 Offset: 0x569D3D4 VA: 0x569D3D4
	public void OnCameraChanged(Camera target_cam) { }

	// RVA: 0x5694240 Offset: 0x5694240 VA: 0x5694240
	private void BuildVisibleVegetation() { }

	// RVA: 0x569D4C0 Offset: 0x569D4C0 VA: 0x569D4C0
	private void BuildVisibleTree(ref Vector2 camPosition, ref Vector2 camForward, float camCosHalfFov) { }

	// RVA: 0x569F2E0 Offset: 0x569F2E0 VA: 0x569F2E0
	private void BuildShadowTree() { }

	// RVA: 0x56A0294 Offset: 0x56A0294 VA: 0x56A0294
	private void FindVisibleTreeBufferPos(ref int lowMeshBias, ref short maxBuffPos, ref int buffPosIDOld, ref int buffPosIDNew) { }

	// RVA: 0x56A0840 Offset: 0x56A0840 VA: 0x56A0840
	private void EnableRuntimeVegShader(bool isEnable) { }

	// RVA: 0x569450C Offset: 0x569450C VA: 0x569450C
	private void SimpleUpdateFadeTreeLOD() { }

	// RVA: 0x569FE38 Offset: 0x569FE38 VA: 0x569FE38
	private void FadeTreeLOD(ref TreeSystem.SimulationData simData, int id, byte newLOD, byte lastLOD, byte changingLOD) { }

	// RVA: 0x56A0050 Offset: 0x56A0050 VA: 0x56A0050
	private float GetFadeCoeff(ref TreeSystem.SimulationData simData, int lod0, int lod1, int lod2) { }

	// RVA: 0x569FDA8 Offset: 0x569FDA8 VA: 0x569FDA8
	private void UpdateFadeCoeff(ref TreeSystem.SimulationData simData) { }

	// RVA: 0x56A08F4 Offset: 0x56A08F4 VA: 0x56A08F4
	public void ClearVisibleBushGroup() { }

	// RVA: 0x56A09D0 Offset: 0x56A09D0 VA: 0x56A09D0
	public void RecycleBushGroupList() { }

	// RVA: 0x56A0AA8 Offset: 0x56A0AA8 VA: 0x56A0AA8
	public void AddBushGroup(int lod, List<int> bushList, int newLod, int lastLod, float fade = 0) { }

	// RVA: 0x56A0DDC Offset: 0x56A0DDC VA: 0x56A0DDC
	public Material GetTreeMaterialByIndex(int typeIndex, int lodIndex) { }

	// RVA: 0x56A0F04 Offset: 0x56A0F04 VA: 0x56A0F04
	public Material GetTreeDepthMaterialByIndex(int typeIndex, int lodIndex) { }

	// RVA: 0x56A102C Offset: 0x56A102C VA: 0x56A102C
	public void SwapTreeMaterial(int typeIndex, int lodIndex, Material newMat, Material depthMat) { }

	// RVA: 0x56A11A0 Offset: 0x56A11A0 VA: 0x56A11A0
	public Material ProcessMaterialForPreZ(Material rawMat, out Material depthMat) { }

	// RVA: 0x56A1380 Offset: 0x56A1380 VA: 0x56A1380
	public Material CreateDepthMaterialFromColor(Material colorMat) { }

	// RVA: 0x56A1600 Offset: 0x56A1600 VA: 0x56A1600
	public void initFEData(TreeSystemAppendingData data) { }

	// RVA: 0x56A2228 Offset: 0x56A2228 VA: 0x56A2228
	private void initFarFEMesh(TreeSystemAppendingData data) { }

	// RVA: 0x56A2D98 Offset: 0x56A2D98 VA: 0x56A2D98
	private bool LoadFETreeData_i(string sceneid, byte[] data) { }

	// RVA: 0x56A32A0 Offset: 0x56A32A0 VA: 0x56A32A0
	public bool LoadFETreeData(string sceneid, byte[] data) { }

	// RVA: 0x56A331C Offset: 0x56A331C VA: 0x56A331C
	public void ReleaseFEData(string sceneid) { }

	// RVA: 0x56A342C Offset: 0x56A342C VA: 0x56A342C
	private bool LoadFEShrubData_i(string sceneid, byte[] data) { }

	// RVA: 0x56A39FC Offset: 0x56A39FC VA: 0x56A39FC
	public bool LoadFEShrubData(string sceneid, byte[] data) { }

	// RVA: 0x5693D40 Offset: 0x5693D40 VA: 0x5693D40
	private void LateUpdateFE() { }

	// RVA: 0x56A4060 Offset: 0x56A4060 VA: 0x56A4060
	private void DrawSpeedPreviewFE() { }

	// RVA: 0x56A3A78 Offset: 0x56A3A78 VA: 0x56A3A78
	public void SimuateVegetationFE() { }

	// RVA: 0x56A40BC Offset: 0x56A40BC VA: 0x56A40BC
	private void FindPotentVisibleVegetationFE(TreeSystemAppendingData data) { }

	// RVA: 0x56A65A4 Offset: 0x56A65A4 VA: 0x56A65A4
	private void FindPotentialTreeFE(Vector2 camFruLeft, Vector2 camFruRight, ref Vector2 camPosition, ref Vector2 camForward, float camCosHalfFov, TreeSystemAppendingData data) { }

	// RVA: 0x56A6D28 Offset: 0x56A6D28 VA: 0x56A6D28
	private void FindPotentialShadowTreeFE(Vector2 camFruLeft, Vector2 camFruRight, ref Vector2 camPosition, ref Vector2 camForward, float camCosHalfFov, TreeSystemAppendingData data) { }

	// RVA: 0x56A4550 Offset: 0x56A4550 VA: 0x56A4550
	private void BuildVisibleVegetationFE(TreeSystemAppendingData data) { }

	// RVA: 0x56A9D58 Offset: 0x56A9D58 VA: 0x56A9D58
	private void UpdateFadeCoeffFE(ref TreeSystem.SimulationData simData, TreeSystemAppendingData data) { }

	// RVA: 0x56A9E00 Offset: 0x56A9E00 VA: 0x56A9E00
	private void FadeTreeLODFE(ref TreeSystem.SimulationData simData, int id, byte newLOD, byte lastLOD, byte changingLOD, TreeSystemAppendingData data) { }

	// RVA: 0x56A9FAC Offset: 0x56A9FAC VA: 0x56A9FAC
	private void FindVisibleTreeBufferPosFE(ref int lowMeshBias, ref short maxBuffPos, ref int buffPosIDOld, ref int buffPosIDNew, TreeSystemAppendingData data) { }

	// RVA: 0x56A73F4 Offset: 0x56A73F4 VA: 0x56A73F4
	private void BuildVisibleTreeFE(ref Vector2 camPosition, ref Vector2 camForward, float camCosHalfFov, TreeSystemAppendingData data) { }

	// RVA: 0x56A927C Offset: 0x56A927C VA: 0x56A927C
	private void BuildShadowTreeFE(TreeSystemAppendingData data) { }

	// RVA: 0x56A482C Offset: 0x56A482C VA: 0x56A482C
	private void SimpleUpdateFadeTreeLODFE(TreeSystemAppendingData data) { }

	// RVA: 0x56A5328 Offset: 0x56A5328 VA: 0x56A5328
	private void DrawVegetationFE(TreeSystemAppendingData data) { }

	// RVA: 0x56AA680 Offset: 0x56AA680 VA: 0x56AA680
	public void ClearVisibleBushGroupFE(TreeSystemAppendingData data) { }

	// RVA: 0x56AA778 Offset: 0x56AA778 VA: 0x56AA778
	public void RecycleBushGroupListFE(TreeSystemAppendingData data) { }

	// RVA: 0x56AA86C Offset: 0x56AA86C VA: 0x56AA86C
	public void AddBushGroupFE(TreeSystemAppendingData data, int lod, List<int> bushList, int newLod, int lastLod, float fade = 0) { }

	// RVA: 0x56AABB8 Offset: 0x56AABB8 VA: 0x56AABB8
	public TreeSystemAppendingData GetTreeAppendingDataByName(string name) { }

	// RVA: 0x56AACA0 Offset: 0x56AACA0 VA: 0x56AACA0
	public void .ctor() { }

	// RVA: 0x56ABB74 Offset: 0x56ABB74 VA: 0x56ABB74
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class DistributionData : BaseCustomSerializedObject // TypeDefIndex: 32626
{

	// Fields
	public int m_meshID; // 0x10
	public Vector3 m_position; // 0x14
	public Vector2 m_boundMin; // 0x20
	public Vector2 m_boundMax; // 0x28
	public short m_scaleID; // 0x30
	public short m_hueAmount; // 0x32
	public byte m_textID; // 0x34
	public byte m_regionID; // 0x35

	// Methods

	// RVA: 0x56AF220 Offset: 0x56AF220 VA: 0x56AF220
	public void .ctor() { }

	// RVA: 0x56AF228 Offset: 0x56AF228 VA: 0x56AF228
	public void .ctor(int meshID, Vector3 pos, Bounds bounds) { }

	// RVA: 0x56AF35C Offset: 0x56AF35C VA: 0x56AF35C Slot: 6
	protected override void OnJsonRead(JsonData json_data) { }

	// RVA: 0x56AF5F4 Offset: 0x56AF5F4 VA: 0x56AF5F4 Slot: 7
	protected override void OnJsonWrite(ref JsonWriter writer) { }

	// RVA: 0x56AF81C Offset: 0x56AF81C VA: 0x56AF81C Slot: 4
	protected override void OnBinaryRead(ref BinaryReader reader) { }

	// RVA: 0x56AFA04 Offset: 0x56AFA04 VA: 0x56AFA04 Slot: 5
	protected override void OnBinaryWrite(ref BinaryWriter writer) { }

	// RVA: 0x56AFC08 Offset: 0x56AFC08 VA: 0x56AFC08
	public void <>iFixBaseProxy_OnBinaryRead(ref BinaryReader P0) { }

	// RVA: 0x56AFC10 Offset: 0x56AFC10 VA: 0x56AFC10
	public void <>iFixBaseProxy_OnBinaryWrite(ref BinaryWriter P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SimulationData // TypeDefIndex: 32627
{

	// Fields
	public byte m_lastLodID; // 0x10
	public byte m_newLodID; // 0x11
	public byte m_fadeCount; // 0x12
	public int m_visCount; // 0x14
	public Vector3[] m_auxVecArray; // 0x18

	// Methods

	// RVA: 0x56AFC18 Offset: 0x56AFC18 VA: 0x56AFC18
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class SimulationSetting // TypeDefIndex: 32628
{

	// Fields
	public float m_windDiff; // 0x10
	public float m_windSpeed; // 0x14
	public float m_windAmplitude; // 0x18
	public Vector3 m_windDir; // 0x1C
	public float m_farClipDist; // 0x28
	public float m_fadeDist; // 0x2C
	public List<int> m_texCountList; // 0x30
	public float m_lod0Dist; // 0x38
	public float m_lod1Dist; // 0x3C
	public float m_lod2Dist; // 0x40
	public float m_shadowBias; // 0x44
	public float m_shadowPower; // 0x48
	public float m_shadowClampMin; // 0x4C
	public float m_shadowClampMax; // 0x50

	// Methods

	// RVA: 0x56AFC28 Offset: 0x56AFC28 VA: 0x56AFC28
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class VegetationData // TypeDefIndex: 32629
{

	// Fields
	public GameObject m_go; // 0x10
	public List<Mesh> m_meshList; // 0x18
	public List<Material> m_materialList; // 0x20
	public List<MaterialPropertyBlock> m_materialPropBlockList; // 0x28
	public VegColorComponent m_vegColorComp; // 0x30
	public Vector4[] m_vegColorArray; // 0x38
	public int m_vegColorBias; // 0x40
	public List<Material> m_depthMaterialList; // 0x48

	// Methods

	// RVA: 0x56AFCF0 Offset: 0x56AFCF0 VA: 0x56AFCF0
	public void .ctor(GameObject go, List<Material> materialList, List<Mesh> meshList, List<MaterialPropertyBlock> matPropBlockList, VegColorComponent vegColorComp, int bias) { }

	// RVA: 0x56B031C Offset: 0x56B031C VA: 0x56B031C
	private void CalculateVegColorArray() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TreeGroupData // TypeDefIndex: 32630
{

	// Fields
	public int m_id; // 0x10
	public int m_lod; // 0x14
	public int m_meshID; // 0x18
	public Vector3 m_position; // 0x1C
	public Matrix4x4 m_posMatrix0; // 0x28
	public Matrix4x4 m_posMatrix1; // 0x68

	// Methods

	// RVA: 0x56B0728 Offset: 0x56B0728 VA: 0x56B0728
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TreeInstanceData // TypeDefIndex: 32631
{

	// Fields
	public int m_id; // 0x10
	public int m_lod; // 0x14
	public int m_meshID; // 0x18
	public Vector3 m_position; // 0x1C
	public int m_InstanceCount; // 0x28
	public Matrix4x4[] m_posMatrixList; // 0x30

	// Methods

	// RVA: 0x56B0798 Offset: 0x56B0798 VA: 0x56B0798
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GraphicsQualityVeg // TypeDefIndex: 32632
{

	// Fields
	public object[] m_lodDist; // 0x10
	public object[] m_viewDist; // 0x18
	public int[] m_viewGridSize; // 0x20
	public object[] m_graphicsQuality; // 0x28

	// Methods

	// RVA: 0x56B0848 Offset: 0x56B0848 VA: 0x56B0848
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class VegetationTypeData // TypeDefIndex: 32633
{

	// Fields
	public int m_billboardNum; // 0x10

	// Methods

	// RVA: 0x56B0A4C Offset: 0x56B0A4C VA: 0x56B0A4C
	public void .ctor(int billboardNum) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class VegetationGridData // TypeDefIndex: 32634
{

	// Fields
	public List<int> m_treeIDs; // 0x10
	public Vector2 m_min; // 0x18
	public Vector2 m_max; // 0x20

	// Methods

	// RVA: 0x56B0A78 Offset: 0x56B0A78 VA: 0x56B0A78
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TreeGroupLowInfo // TypeDefIndex: 32635
{

	// Fields
	public List<Vector3> m_vertsList; // 0x10
	public List<Vector2> m_uvsList; // 0x18
	public float m_billboardWidth; // 0x20
	public float m_billboardHeight; // 0x24
	public bool have_variate; // 0x28

	// Methods

	// RVA: 0x56B0B14 Offset: 0x56B0B14 VA: 0x56B0B14
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BushGroupInfo // TypeDefIndex: 32636
{

	// Fields
	public List<int> m_bushGroupList; // 0x10
	public int m_newLod; // 0x18
	public int m_lastLod; // 0x1C
	public float m_fade; // 0x20

	// Methods

	// RVA: 0x56B0BF4 Offset: 0x56B0BF4 VA: 0x56B0BF4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class GridInfo // TypeDefIndex: 32637
{

	// Fields
	public int GridWithIndex; // 0x10
	public int GridHeightIndex; // 0x14
	public int CamGridDistance; // 0x18

	// Methods

	// RVA: 0x56B0C38 Offset: 0x56B0C38 VA: 0x56B0C38
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 32638
{

	// Fields
	public static readonly TreeSystem.<>c <>9; // 0x0
	public static Comparison<TreeSystem.GridInfo> <>9__200_0; // 0x8
	public static Comparison<TreeSystem.GridInfo> <>9__201_0; // 0x10

	// Methods

	// RVA: 0x56B0C40 Offset: 0x56B0C40 VA: 0x56B0C40
	private static void .cctor() { }

	// RVA: 0x56B0CA4 Offset: 0x56B0CA4 VA: 0x56B0CA4
	public void .ctor() { }

	// RVA: 0x56B0CAC Offset: 0x56B0CAC VA: 0x56B0CAC
	internal int <FindPotentialTree>b__200_0(TreeSystem.GridInfo x, TreeSystem.GridInfo y) { }

	// RVA: 0x56B0CD8 Offset: 0x56B0CD8 VA: 0x56B0CD8
	internal int <FindPotentialShadowTree>b__201_0(TreeSystem.GridInfo x, TreeSystem.GridInfo y) { }
}
