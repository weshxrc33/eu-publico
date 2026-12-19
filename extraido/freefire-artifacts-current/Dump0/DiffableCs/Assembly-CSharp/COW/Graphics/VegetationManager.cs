// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class VegetationManager : MonoBehaviour // TypeDefIndex: 32669
{

	// Fields
	public static bool m_debugSwitchGrass; // 0x0
	public static bool m_debugSwitchTree; // 0x1
	public static bool m_debugSwitchVeg; // 0x2
	public static bool EnableHide; // 0x3
	public static bool EnablePreZPass; // 0x4
	public bool EnableGrass; // 0x20
	private static bool s_forceDisabled; // 0x5
	[SerializeField]
	public List<GameObject> m_vegetationTypeList; // 0x28
	[SerializeField]
	public List<VegetationManager.DistributionData> m_distributionDataList; // 0x30
	[SerializeField]
	public VegetationManager.SimulationSetting m_simulationSetting; // 0x38
	[SerializeField]
	public List<VegetationManager.DicReplaceSceneData> m_ReplaceDataList; // 0x40
	[SerializeField]
	private int m_posInsertReplaceData; // 0x48
	private List<VegetationManager.SimulationData> m_simulationDataList; // 0x50
	private List<VegetationManager.VegetationData> m_vegetationDataList; // 0x58
	private Transform m_attachGrassMeshParent; // 0x60
	private Transform m_attachTreeMeshParent; // 0x68
	private List<int> m_potentVisGrassList; // 0x70
	private List<int> m_potentVisTreeList; // 0x78
	private List<int> m_potentVisShadowTreeList; // 0x80
	private List<int> m_visibleGrassInstList; // 0x88
	private Dictionary<int, List<int>> m_visibleGrassLowInstDict; // 0x90
	private Dictionary<int, List<VegetationManager.GrassGroupData>> m_visibleGrassGroupDict; // 0x98
	private List<VegetationManager.TreeGroupData> m_visibleTreeGroupList; // 0xA0
	private List<VegetationManager.TreeGroupData> m_visibleShadowTreeGroupList; // 0xA8
	private float m_vegetationHeight; // 0xB0
	private VegetationManager.GraphicsQualityVeg m_graphicsQualityVeg; // 0xB8
	private int m_qualityVegID; // 0xC0
	private int m_graphQualityVegID; // 0xC4
	private int m_grassGroupID; // 0xC8
	private float m_mapWidth; // 0xCC
	private float m_mapHeight; // 0xD0
	private float m_mapStartPosX; // 0xD4
	private float m_mapStartPosZ; // 0xD8
	private const float m_distToCamera = 2;
	private Dictionary<string, VegetationManager.VegetationTypeData> m_vegTypeDict; // 0xE0
	private Vector4 m_replaceShadowMapBias; // 0xE8
	private List<Color> m_globalGrassColorList; // 0xF8
	private List<Color> m_globalTreeColorList; // 0x100
	private const int m_treeGroupIndNum = 8;
	private int m_curTreeGroupNum; // 0x108
	private int m_curShadowTreeGroupNum; // 0x10C
	private const int m_treeGroupMax = 2000;
	private int m_treeGroupLowPSTotal; // 0x110
	private const int m_treeGroupLowTotal = 400;
	private const float m_treeGroupFarClipPos = -100000;
	private Dictionary<int, List<Vector3>> m_treeGroupLowVertsDict; // 0x118
	private Dictionary<int, List<Vector2>> m_treeGroupLowUVsDict; // 0x120
	private int[] m_treeGroupLowIndices; // 0x128
	private int[] m_treeGroupLowPSIndices; // 0x130
	private List<Vector3> m_treeGroupLowVertsTmp; // 0x138
	private List<Vector3> m_treeGroupLowPSVertsTmp; // 0x140
	private List<Vector2> m_treeGroupLowUVsTmp; // 0x148
	private List<Vector2> m_treeGroupLowPSUVsTmp; // 0x150
	private List<Color> m_treeGroupLowColorsTmp; // 0x158
	private List<Color> m_treeGroupLowPSColorsTmp; // 0x160
	private Dictionary<int, int> m_treeGroupLowBillboradNumDict; // 0x168
	private int m_hidVegBias; // 0x170
	private bool m_hasHideVeg; // 0x174
	private Mesh m_treeGroupLowMesh; // 0x178
	private Mesh m_treeGroupLowPSMesh; // 0x180
	private float m_PsMeshDelayClearCount; // 0x188
	private Vector3 m_treeGroupLowPos; // 0x18C
	private Material m_treeFarMat; // 0x198
	private int m_treeFarMatTypeIndex; // 0x1A0
	private Texture m_treeMainTex; // 0x1A8
	private int m_treeLayerMask; // 0x1B0
	public Vector4 m_treeScaleVec; // 0x1B4
	public Vector4 m_treeScaleVecSec; // 0x1C4
	public bool m_keepTreeInHideBox; // 0x1D4
	private float[] m_treeScaleArray; // 0x1D8
	private List<int> m_visTreeGroupLOD0List; // 0x1E0
	private List<int> m_visTreeGroupLOD1List; // 0x1E8
	private List<int> m_visTreeGroupFarList; // 0x1F0
	private List<int> m_visTreeGroupShadowList; // 0x1F8
	private HashSet<int> m_chekedVisTreeIDList; // 0x200
	private Dictionary<int, List<int>> m_treeGroupLOD0Dict; // 0x208
	private Dictionary<int, List<int>> m_treeGroupLOD1Dict; // 0x210
	private Dictionary<int, List<int>> m_treeGroupShadowDict; // 0x218
	private const int m_grassGroupTypeNum = 4;
	private const int m_grassGroupIndNum = 10;
	private int[] m_curGrassGroupNum; // 0x220
	[SerializeField]
	public GameObject m_pineTreeBillboard; // 0x228
	public GameObject m_greenTreeBillboard; // 0x230
	public GameObject m_cocoTreeBillboard; // 0x238
	public GameObject m_grassGroupGOType0; // 0x240
	public GameObject m_grassGroupGOType1; // 0x248
	public GameObject m_grassGroupGOType2; // 0x250
	public GameObject m_grassGroupGOType3; // 0x258
	private object[] m_grassGroupMesh; // 0x260
	private object[] m_grassGroupMaterial; // 0x268
	private object[] m_grassGroupMatPropBlock; // 0x270
	private Dictionary<int, int> m_grassGroupTypeDict; // 0x278
	private const float m_grassGridSize = 30;
	private const float m_treeGridSize = 60;
	private int m_mapGrassGridWidth; // 0x280
	private int m_mapTreeGridWidth; // 0x284
	private Dictionary<int, List<int>> m_disGridGrassIDDict; // 0x288
	private Dictionary<int, VegetationManager.VegetationGridData> m_disGridTreeIDDict; // 0x290
	private Camera m_camera; // 0x298
	private byte m_fadeSpeedCount; // 0x2A0
	private int m_treeScaleBias; // 0x2A4
	private bool m_isSpeedGameMode; // 0x2A8
	private short[] m_allTreeArray; // 0x2B0
	private List<short> m_newTreeList; // 0x2B8
	private object[] m_visTreePosID; // 0x2C0
	private Material m_shadowMat; // 0x2C8
	private Material m_shadowRTMat; // 0x2D0
	private SceneGraphics m_sceneGraphcisInst; // 0x2D8
	private Vector2 m_lightDir; // 0x2E0
	private Vector2 m_penLightDir; // 0x2E8
	private List<int> m_foundPotentialGridList; // 0x2F0
	private bool m_isRecalculateBound; // 0x2F8
	[CompilerGenerated]
	private float <CamRotDelta>k__BackingField; // 0x2FC
	[CompilerGenerated]
	private float <CamPosDelta>k__BackingField; // 0x300
	private Quaternion m_LastCamRotation; // 0x304
	private Vector3 m_LastCamPosition; // 0x314
	private bool m_isInit; // 0x320
	public GameObject m_vegRootGO; // 0x328
	public static string originRootName; // 0x8
	public static string replaceRootName; // 0x10
	public static readonly string DefaultEditorLabel; // 0x18
	private bool m_treeGroupLowMeshDirty; // 0x330
	private static readonly int s_MatPropIDBias; // 0x20
	private static readonly int s_MatPropIDWindVec; // 0x24
	private static readonly int s_MatPropIDVegColor; // 0x28
	private static readonly int s_MatPropIDPosMatrix0; // 0x2C
	private static readonly int s_MatPropIDPosMatrix1; // 0x30
	private static readonly int s_MatPropIDScaleVec; // 0x34
	private static readonly int s_MatPropIDTransformVec; // 0x38
	private static readonly int s_MatPropIDPosBias; // 0x3C
	private int m_firstTreeID; // 0x334
	private bool bFindPotention; // 0x338
	private List<int> m_gridVisibleList; // 0x340
	private List<int> m_tmpVisibleList; // 0x348
	public bool m_StandAloneBackCamPos; // 0x350
	private Vector2[] points; // 0x358
	private bool bBuildGrass; // 0x360
	private bool bBuildTree; // 0x361
	private bool bDrawGrass; // 0x362
	private bool bDrawTree; // 0x363
	private int m_tmpVisCount; // 0x364
	private int lowMeshBias; // 0x368
	private int buffPosIDOld; // 0x36C
	private int buffPosIDNew; // 0x370
	private short maxBuffPos; // 0x374
	private int m_tmpVisTreeID; // 0x378

	// Properties
	public static bool ForceDisabled { get; }
	public float CamRotDelta { get; set; }
	public float CamPosDelta { get; set; }

	// Methods

	// RVA: 0x56BF1E0 Offset: 0x56BF1E0 VA: 0x56BF1E0
	public static bool get_ForceDisabled() { }

	// RVA: 0x56BF28C Offset: 0x56BF28C VA: 0x56BF28C
	public static void SetForceDisabled(bool disabled) { }

	[CompilerGenerated]
	// RVA: 0x56BF378 Offset: 0x56BF378 VA: 0x56BF378
	public float get_CamRotDelta() { }

	[CompilerGenerated]
	// RVA: 0x56BF380 Offset: 0x56BF380 VA: 0x56BF380
	private void set_CamRotDelta(float value) { }

	[CompilerGenerated]
	// RVA: 0x56BF388 Offset: 0x56BF388 VA: 0x56BF388
	public float get_CamPosDelta() { }

	[CompilerGenerated]
	// RVA: 0x56BF390 Offset: 0x56BF390 VA: 0x56BF390
	private void set_CamPosDelta(float value) { }

	// RVA: 0x56BF398 Offset: 0x56BF398 VA: 0x56BF398
	public static bool ShouldShowReplaceSkinForLayer(string editorLabel, string layerName) { }

	// RVA: 0x56BF440 Offset: 0x56BF440 VA: 0x56BF440
	private void Awake() { }

	// RVA: 0x56BF768 Offset: 0x56BF768 VA: 0x56BF768
	private void OnEnable() { }

	// RVA: 0x56BF7CC Offset: 0x56BF7CC VA: 0x56BF7CC
	private void OnDisable() { }

	// RVA: 0x56BF82C Offset: 0x56BF82C VA: 0x56BF82C
	private void Start() { }

	// RVA: 0x56BFA50 Offset: 0x56BFA50 VA: 0x56BFA50
	private void OnDestroy() { }

	// RVA: 0x56BF95C Offset: 0x56BF95C VA: 0x56BF95C
	private void InitData() { }

	// RVA: 0x56C19C4 Offset: 0x56C19C4 VA: 0x56C19C4
	private void OnLoadingOver() { }

	// RVA: 0x56C16A0 Offset: 0x56C16A0 VA: 0x56C16A0
	public void InitShadowMat() { }

	// RVA: 0x56BFF64 Offset: 0x56BFF64 VA: 0x56BFF64
	public void Init(bool reduceMemForJobs = false) { }

	// RVA: 0x56BFC50 Offset: 0x56BFC50 VA: 0x56BFC50
	private void InitReplacedData() { }

	// RVA: 0x56C1A64 Offset: 0x56C1A64 VA: 0x56C1A64
	public void CheckTreeGrid(int mesh_id) { }

	// RVA: 0x56C22E8 Offset: 0x56C22E8 VA: 0x56C22E8
	private int CaculateDimID(float x, float z) { }

	// RVA: 0x56C23F0 Offset: 0x56C23F0 VA: 0x56C23F0
	private void LateUpdate() { }

	// RVA: 0x56C265C Offset: 0x56C265C VA: 0x56C265C
	private void RefreshCameTransDelta() { }

	// RVA: 0x56C28AC Offset: 0x56C28AC VA: 0x56C28AC
	public void SimuateVegetation() { }

	// RVA: 0x56C465C Offset: 0x56C465C VA: 0x56C465C
	public void UpdateSimulationSetting() { }

	// RVA: 0x56C15A4 Offset: 0x56C15A4 VA: 0x56C15A4
	public void InitVegetationMeshes() { }

	// RVA: 0x56C83C4 Offset: 0x56C83C4 VA: 0x56C83C4
	private void DisableOriginalTreeAndGrassRepalceLayer(Transform layer) { }

	// RVA: 0x56C87A4 Offset: 0x56C87A4 VA: 0x56C87A4
	private void DisableOriginalTreeAndGrass() { }

	// RVA: 0x56C7F64 Offset: 0x56C7F64 VA: 0x56C7F64
	private void DisableVegetationInstances() { }

	// RVA: 0x56C4744 Offset: 0x56C4744 VA: 0x56C4744
	private void InitVegetationTypes() { }

	// RVA: 0x56C65EC Offset: 0x56C65EC VA: 0x56C65EC
	private void InitFarTreeMeshes() { }

	// RVA: 0x56C7744 Offset: 0x56C7744 VA: 0x56C7744
	private void InitFarGrassMeshes() { }

	// RVA: 0x56C8B80 Offset: 0x56C8B80 VA: 0x56C8B80
	private void SimuateMovement() { }

	// RVA: 0x56C8EDC Offset: 0x56C8EDC VA: 0x56C8EDC
	private void SimulatePopup(int id, ref Vector2 camPosition, float startFadeDist, float startFadeDistSqr, float farClipDistSqr) { }

	// RVA: 0x56C33B4 Offset: 0x56C33B4 VA: 0x56C33B4
	private void DrawVegetation() { }

	// RVA: 0x56C906C Offset: 0x56C906C VA: 0x56C906C
	private void RefreshSimulateData() { }

	// RVA: 0x56C2C20 Offset: 0x56C2C20 VA: 0x56C2C20
	private void FindPotentVisibleVegetation() { }

	// RVA: 0x56C9958 Offset: 0x56C9958 VA: 0x56C9958
	private void FindPotentialGrass(Vector2 camFruLeft, Vector2 camFruRight, ref Vector2 camPosition, ref Vector2 camForward, float camCosHalfFov) { }

	[IDTag(1)]
	// RVA: 0x56CB160 Offset: 0x56CB160 VA: 0x56CB160
	private Vector2 CalcBorderIntersection(Vector2 pos, Vector2 forward) { }

	[IDTag(0)]
	// RVA: 0x56CB26C Offset: 0x56CB26C VA: 0x56CB26C
	private static Vector2 CalcBorderIntersection(Vector2 pos, Vector2 forward, float m_mapStartPosX, float m_mapStartPosZ, float m_mapWidth, float m_mapHeight) { }

	// RVA: 0x56CA2CC Offset: 0x56CA2CC VA: 0x56CA2CC
	private void FindPotentialTree(Vector2 camFruLeft, Vector2 camFruRight, ref Vector2 camPosition, ref Vector2 camForward, float camCosHalfFov) { }

	// RVA: 0x56CB414 Offset: 0x56CB414 VA: 0x56CB414
	private void OnDrawGizmos() { }

	// RVA: 0x56CA890 Offset: 0x56CA890 VA: 0x56CA890
	private void FindPotentialShadowTree(Vector2 camFruLeft, Vector2 camFruRight, ref Vector2 camPosition, ref Vector2 camForward, float camCosHalfFov) { }

	// RVA: 0x56CAE9C Offset: 0x56CAE9C VA: 0x56CAE9C
	private bool IsGOVisible(ref Vector2 camPosition, ref Vector2 camForward, float camCosHalfFov, ref Vector2 minVec, ref Vector2 maxVec) { }

	// RVA: 0x56C30AC Offset: 0x56C30AC VA: 0x56C30AC
	private void BuildVisibleVegetation(bool buildAll = true) { }

	// RVA: 0x56CB470 Offset: 0x56CB470 VA: 0x56CB470
	private void BuildVisibleGrass(ref Vector2 camPosition, ref Vector2 camForward, float camCosHalfFov) { }

	// RVA: 0x56CC234 Offset: 0x56CC234 VA: 0x56CC234
	private void BuildVisibleTreeLod(ref Vector2 camPosition, ref Vector2 camForward, float camCosHalfFov) { }

	// RVA: 0x56CD1D0 Offset: 0x56CD1D0 VA: 0x56CD1D0
	private void BuildVisibleTree(ref Vector2 camPosition, ref Vector2 camForward, float camCosHalfFov, bool buildAll = true) { }

	// RVA: 0x56CD9EC Offset: 0x56CD9EC VA: 0x56CD9EC
	private void BuildShadowTree() { }

	// RVA: 0x56CE350 Offset: 0x56CE350 VA: 0x56CE350
	private void FindVisibleTreeBufferPos(ref int lowMeshBias, ref short maxBuffPos, ref int buffPosIDOld, ref int buffPosIDNew) { }

	// RVA: 0x56CEB58 Offset: 0x56CEB58 VA: 0x56CEB58
	private void EnableRuntimeVegShader(bool isEnable) { }

	// RVA: 0x56CE0BC Offset: 0x56CE0BC VA: 0x56CE0BC
	private void FadeTreeLOD(ref VegetationManager.SimulationData simData, int id, byte newLOD, byte lastLOD, byte changingLOD) { }

	// RVA: 0x56CE254 Offset: 0x56CE254 VA: 0x56CE254
	private int GetFadeCoeff(ref VegetationManager.SimulationData simData, int lod0, int lod1, int lod2) { }

	// RVA: 0x56CE02C Offset: 0x56CE02C VA: 0x56CE02C
	private void UpdateFadeCoeff(ref VegetationManager.SimulationData simData) { }

	// RVA: 0x56C2A68 Offset: 0x56C2A68 VA: 0x56C2A68
	public void RefreshHideVegForPS() { }

	// RVA: 0x56CEC0C Offset: 0x56CEC0C VA: 0x56CEC0C
	public Material GetVegetationMaterial(int typeIndex, int lodIndex) { }

	// RVA: 0x56CED34 Offset: 0x56CED34 VA: 0x56CED34
	public void SwapVegetationMaterial(int typeIndex, int lodIndex, Material newMat) { }

	// RVA: 0x56CEE74 Offset: 0x56CEE74 VA: 0x56CEE74
	public Material GetTreeFarMaterial() { }

	// RVA: 0x56CEED4 Offset: 0x56CEED4 VA: 0x56CEED4
	public int GetTreeFarMaterialTypeIndex() { }

	// RVA: 0x56CEF34 Offset: 0x56CEF34 VA: 0x56CEF34
	public void SwapTreeFarMaterial(Material newMat) { }

	// RVA: 0x56CEFA4 Offset: 0x56CEFA4 VA: 0x56CEFA4
	public Material GetGrassGroupMaterial(int groupType, int lodIndex) { }

	// RVA: 0x56CF06C Offset: 0x56CF06C VA: 0x56CF06C
	public void SwapGrassGroupMaterial(int groupType, int lodIndex, Material newMat) { }

	// RVA: 0x56CF14C Offset: 0x56CF14C VA: 0x56CF14C
	public Material ProcessMaterialForPreZ(Material rawMat) { }

	// RVA: 0x56CF2B4 Offset: 0x56CF2B4 VA: 0x56CF2B4
	public void .ctor() { }

	// RVA: 0x56D06A8 Offset: 0x56D06A8 VA: 0x56D06A8
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum VegetationType // TypeDefIndex: 32658
{

	// Fields
	public int value__; // 0x0
	public const VegetationManager.VegetationType Veg_Grass = 0;
	public const VegetationManager.VegetationType Veg_Tree = 1;
	public const VegetationManager.VegetationType Veg_Total = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class DistributionData // TypeDefIndex: 32659
{

	// Fields
	public int m_meshID; // 0x10
	public VegetationManager.VegetationType m_type; // 0x14
	public Vector3 m_position; // 0x18
	public Vector3 m_direction; // 0x24
	public Quaternion m_rotation; // 0x30
	public Vector2 m_boundMin; // 0x40
	public Vector2 m_boundMax; // 0x48
	public short m_colorID; // 0x50
	public short m_scaleID; // 0x52
	public bool m_needhide; // 0x54

	// Methods

	// RVA: 0x56D0B4C Offset: 0x56D0B4C VA: 0x56D0B4C
	public void .ctor(int meshID, VegetationManager.VegetationType type, Vector3 pos, Vector3 direction, Quaternion roation, Bounds bounds) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class DicReplaceSceneData // TypeDefIndex: 32660
{

	// Fields
	public string m_label; // 0x10
	public List<VegetationManager.DistributionData> m_distributionDataOriginal; // 0x18
	public List<VegetationManager.DistributionData> m_distributionDataReplaced; // 0x20
	public int m_originalTreeCount; // 0x28
	public int m_replacedTreeCount; // 0x2C
	public bool m_isEnable; // 0x30

	// Methods

	// RVA: 0x56D0C14 Offset: 0x56D0C14 VA: 0x56D0C14
	public void .ctor(string label, List<VegetationManager.DistributionData> originalData, List<VegetationManager.DistributionData> replacedData) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SimulationData // TypeDefIndex: 32661
{

	// Fields
	public float m_startAngle; // 0x10
	public byte m_lodID; // 0x14
	public byte m_lastLodID; // 0x15
	public byte m_newLodID; // 0x16
	public byte m_fadeCount; // 0x17
	public int m_visCount; // 0x18
	public float m_grassFadeRatio; // 0x1C
	public Vector3[] m_auxVecArray; // 0x20

	// Methods

	// RVA: 0x56D0D68 Offset: 0x56D0D68 VA: 0x56D0D68
	public void .ctor(GameObject go, float startAngle, int id) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class SimulationSetting // TypeDefIndex: 32662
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

	// RVA: 0x56D0DB0 Offset: 0x56D0DB0 VA: 0x56D0DB0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class VegetationData // TypeDefIndex: 32663
{

	// Fields
	public GameObject m_go; // 0x10
	public List<Mesh> m_meshList; // 0x18
	public List<Material> m_materialList; // 0x20
	public List<MaterialPropertyBlock> m_materialPropBlockList; // 0x28
	public VegColorComponent m_vegColorComp; // 0x30
	public Vector4[] m_vegColorArray; // 0x38
	public int m_vegColorBias; // 0x40

	// Methods

	// RVA: 0x56D0E78 Offset: 0x56D0E78 VA: 0x56D0E78
	public void .ctor(GameObject go, List<Material> materialList, List<Mesh> meshList, List<MaterialPropertyBlock> matPropBlockList, VegColorComponent vegColorComp, int bias) { }

	// RVA: 0x56D114C Offset: 0x56D114C VA: 0x56D114C
	private void CalculateVegColorArray() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GrassGroupData // TypeDefIndex: 32664
{

	// Fields
	public int m_id; // 0x10
	public int m_groupID; // 0x14
	public int m_meshID; // 0x18
	public Vector3 m_position; // 0x1C
	public Vector4[] m_transformVecArray; // 0x28

	// Methods

	// RVA: 0x56D1558 Offset: 0x56D1558 VA: 0x56D1558
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TreeGroupData // TypeDefIndex: 32665
{

	// Fields
	public int m_id; // 0x10
	public int m_lod; // 0x14
	public int m_meshID; // 0x18
	public Vector3 m_position; // 0x1C
	public Matrix4x4 m_posMatrix0; // 0x28
	public Matrix4x4 m_posMatrix1; // 0x68

	// Methods

	// RVA: 0x56D1608 Offset: 0x56D1608 VA: 0x56D1608
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GraphicsQualityVeg // TypeDefIndex: 32666
{

	// Fields
	public object[] m_lodDist; // 0x10
	public object[] m_viewDist; // 0x18
	public object[] m_viewGridSize; // 0x20
	public object[] m_graphicsQuality; // 0x28

	// Methods

	// RVA: 0x56D1678 Offset: 0x56D1678 VA: 0x56D1678
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class VegetationTypeData // TypeDefIndex: 32667
{

	// Fields
	public VegetationManager.VegetationType m_type; // 0x10
	public int m_billboardNum; // 0x14

	// Methods

	// RVA: 0x56D189C Offset: 0x56D189C VA: 0x56D189C
	public void .ctor(VegetationManager.VegetationType type, int billboardNum) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class VegetationGridData // TypeDefIndex: 32668
{

	// Fields
	public List<int> m_ids; // 0x10
	public Vector2 m_min; // 0x18
	public Vector2 m_max; // 0x20

	// Methods

	// RVA: 0x56D18D4 Offset: 0x56D18D4 VA: 0x56D18D4
	public void .ctor() { }
}
