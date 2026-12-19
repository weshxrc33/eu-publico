// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
[ExecuteInEditMode]
public class GrassSystem : MonoBehaviour // TypeDefIndex: 32583
{

	// Fields
	public string m_mapName; // 0x20
	public GameObject m_grassPrefab0; // 0x28
	public GameObject m_grassPrefab1; // 0x30
	public GameObject m_grassPrefab2; // 0x38
	public List<GameObject> m_grassPrefabList; // 0x40
	public List<string> m_grassPrefabResNameList; // 0x48
	public GameObject m_grassBillboardPrefab; // 0x50
	public string m_grassPrefab0_ResName; // 0x58
	public string m_grassPrefab1_ResName; // 0x60
	public string m_grassPrefab2_ResName; // 0x68
	private List<GrassInst> m_grassInstList; // 0x70
	public float m_grassMaskStartX; // 0x78
	public float m_grassMaskStartZ; // 0x7C
	public float m_grassMaskStartY; // 0x80
	public float m_grassMaskSizeX; // 0x84
	public float m_grassMaskSizeZ; // 0x88
	public float m_grassMaskSizeY; // 0x8C
	public const float m_grassMaskCellSize = 60;
	public const float m_grassMaskSubCellSize = 20;
	public const float m_grassViewDist = 100;
	public bool m_UseHoudiniData; // 0x90
	public bool m_EnableUVOffset; // 0x91
	public bool m_UseHoudiniPrefabRemapUV; // 0x92
	public int m_grassCellNumW; // 0x94
	public int m_grassCellNumH; // 0x98
	public const int m_grassSubCellNumW = 3;
	public const int m_grassSubCellNumH = 3;
	private int MAX_INST_NUM; // 0x9C
	private int MAX_BILLBOARD_INST_NUM; // 0xA0
	private int[] PREFAB_VERT_NUM; // 0xA8
	private Vector2[] m_PrefabSizes; // 0xB0
	private int[] PREFAB_INDEX_NUM; // 0xB8
	private static int PREFAB_BILLBOARD_VERT_NUM; // 0x0
	private static int PREFAB_BILLBOARD_INDEX_NUM; // 0x4
	private static float FAR_POS_Y; // 0x8
	private static int[] INST_QUALITY_STEP; // 0x10
	private static object[] LOD_DIST_QUALITY; // 0x18
	private float m_fadeSpeed; // 0xC0
	private float m_billboardDistSqr; // 0xC4
	private float m_meshDistSqr; // 0xC8
	private float m_fadeDistSqr; // 0xCC
	private int m_typeSpriteIDBias; // 0xD0
	private int m_grassLayerMask; // 0xD4
	private Dictionary<int, List<Vector3>> m_grassPrefabVertDict; // 0xD8
	private Dictionary<int, List<Vector3>> m_grassPrefabNormalDict; // 0xE0
	private Dictionary<int, List<Vector2>> m_grassPrefabUVDict; // 0xE8
	private Dictionary<int, List<Color32>> m_grassPrefabColorDict; // 0xF0
	private Dictionary<int, List<int>> m_grassPrefabIndicesDict; // 0xF8
	private List<Vector3> m_grassBillboardPrefabVertList; // 0x100
	private List<Vector2> m_grassBillboardPrefabUVList; // 0x108
	private List<int> m_grassBillboardPrefabIndicesList; // 0x110
	private Material m_grassSimMat; // 0x118
	private Material m_grassSimBillboardMat; // 0x120
	private List<Vector3> m_grassSimMeshVertList; // 0x128
	private List<Color32> m_grassSimMeshColorList; // 0x130
	private List<Vector3> m_grassSimBillboardVertList; // 0x138
	private List<Vector3> m_grassSimBillboardNormalList; // 0x140
	private List<Color32> m_grassSimBillboardColorList; // 0x148
	private bool m_meshBufferDirty; // 0x150
	private bool m_billboardBufferDirty; // 0x151
	private Mesh m_grassSimMesh; // 0x158
	private Mesh m_grassSimBillboardMesh; // 0x160
	private Camera m_camera; // 0x168
	private HashSet<Texture> m_grassMatTextures; // 0x170
	private GrassCell[] m_grassCell; // 0x178
	private Dictionary<GrassSubCell, GrassSystem.GrassInstSimInfo> m_fadeInstFadeDict; // 0x180
	private Dictionary<GrassSubCell, GrassSystem.GrassInstSimInfo> m_visibleGrassSimMeshDict; // 0x188
	private Dictionary<GrassSubCell, GrassSystem.GrassInstSimInfo> m_visibleGrassSimBillboardDict; // 0x190
	private List<GrassSubCell> m_grassVisibleSubCellList; // 0x198
	private List<GrassSubCell> m_tmpFadeList; // 0x1A0
	private List<GrassSubCell> m_tmpRemoveMeshList; // 0x1A8
	private List<GrassSubCell> m_tmpRemoveBillboardList; // 0x1B0
	private List<GrassSubCell> m_tmpRemoveFadeList; // 0x1B8
	private List<GrassSystem.GrassBufferInfo> m_freeGrassBillboardBufferList; // 0x1C0
	private List<GrassSystem.GrassBufferInfo> m_freeGrassMeshBufferList; // 0x1C8
	private GrassSystem.GrassBufferInfoCompare m_freeGrassBufferCompare; // 0x1D0
	private bool m_NeedMergeFreeBufferList; // 0x1D8
	private bool m_NeedMergeFreeBillboardBufferList; // 0x1D9
	private bool m_MergeFreeBufferListFuncOpen; // 0x1DA
	private bool m_enableGrassCamHFOV; // 0x1DB
	private int m_currentUpdateCount; // 0x1DC
	private bool m_isDataReady; // 0x1E0
	public float[] m_spriteScale; // 0x1E8
	public TreeSystem m_treeSystem; // 0x1F0
	private SceneGraphics m_sceneGraphcisInst; // 0x1F8
	[CompilerGenerated]
	private uint <FrameCount>k__BackingField; // 0x200
	[CompilerGenerated]
	private bool <UseFrameSplit>k__BackingField; // 0x204
	[CompilerGenerated]
	private float <CamRotDelta>k__BackingField; // 0x208
	[CompilerGenerated]
	private float <CamPosDelta>k__BackingField; // 0x20C
	private int m_DelayUseFrameSplitCount; // 0x210
	private Quaternion m_LastCamRotation; // 0x214
	private Vector3 m_LastCamPosition; // 0x224
	private bool m_IsNeoParadise; // 0x230
	private bool m_IsNeoParadiseMax; // 0x231
	private bool m_IsWorkShop; // 0x232
	private bool m_IsSonoran; // 0x233
	private bool m_IsShangrila; // 0x234
	private bool m_EnablePreZPass; // 0x235
	private bool m_EnableMeshColor; // 0x236
	private bool m_EnableNormal; // 0x237
	private bool m_EnableSplitUpdate; // 0x238
	private float m_GrassHeightScale; // 0x23C
	private Dictionary<GrassSubCell, GrassSystem.GrassInstSimInfo> m_tmpSimDict; // 0x240
	private List<Color32> m_tmpColorList; // 0x248
	private Vector2[] points; // 0x250
	public bool m_UseFEData; // 0x258
	private Dictionary<string, GrassSystemAppendingData> m_FEGrassData; // 0x260

	// Properties
	public List<GrassInst> GrassInstances { get; set; }
	public List<GrassSubCell> GrassVisibleSubCells { get; set; }
	public uint FrameCount { get; set; }
	public bool UseFrameSplit { get; set; }
	public float CamRotDelta { get; set; }
	public float CamPosDelta { get; set; }

	// Methods

	// RVA: 0x5648C20 Offset: 0x5648C20 VA: 0x5648C20
	public List<GrassInst> get_GrassInstances() { }

	// RVA: 0x5648C80 Offset: 0x5648C80 VA: 0x5648C80
	private void set_GrassInstances(List<GrassInst> value) { }

	// RVA: 0x5648CF0 Offset: 0x5648CF0 VA: 0x5648CF0
	public List<GrassSubCell> get_GrassVisibleSubCells() { }

	// RVA: 0x5648D50 Offset: 0x5648D50 VA: 0x5648D50
	private void set_GrassVisibleSubCells(List<GrassSubCell> value) { }

	[CompilerGenerated]
	// RVA: 0x5648DC0 Offset: 0x5648DC0 VA: 0x5648DC0
	public uint get_FrameCount() { }

	[CompilerGenerated]
	// RVA: 0x5648DC8 Offset: 0x5648DC8 VA: 0x5648DC8
	private void set_FrameCount(uint value) { }

	[CompilerGenerated]
	// RVA: 0x5648DD0 Offset: 0x5648DD0 VA: 0x5648DD0
	public bool get_UseFrameSplit() { }

	[CompilerGenerated]
	// RVA: 0x5648DD8 Offset: 0x5648DD8 VA: 0x5648DD8
	private void set_UseFrameSplit(bool value) { }

	[CompilerGenerated]
	// RVA: 0x5648DE0 Offset: 0x5648DE0 VA: 0x5648DE0
	public float get_CamRotDelta() { }

	[CompilerGenerated]
	// RVA: 0x5648DE8 Offset: 0x5648DE8 VA: 0x5648DE8
	private void set_CamRotDelta(float value) { }

	[CompilerGenerated]
	// RVA: 0x5648DF0 Offset: 0x5648DF0 VA: 0x5648DF0
	public float get_CamPosDelta() { }

	[CompilerGenerated]
	// RVA: 0x5648DF8 Offset: 0x5648DF8 VA: 0x5648DF8
	private void set_CamPosDelta(float value) { }

	// RVA: 0x5648E00 Offset: 0x5648E00 VA: 0x5648E00
	private bool IsNeoParadise() { }

	// RVA: 0x5648EC8 Offset: 0x5648EC8 VA: 0x5648EC8
	private bool IsNeoParadiseMax() { }

	// RVA: 0x5648F90 Offset: 0x5648F90 VA: 0x5648F90
	private bool IsWorkShop() { }

	// RVA: 0x564905C Offset: 0x564905C VA: 0x564905C
	private bool IsSonoran() { }

	// RVA: 0x5649100 Offset: 0x5649100 VA: 0x5649100
	private bool IsShangrila() { }

	// RVA: 0x56491C8 Offset: 0x56491C8 VA: 0x56491C8
	private bool IsPony() { }

	// RVA: 0x5649290 Offset: 0x5649290 VA: 0x5649290
	private void Start() { }

	// RVA: 0x564B9D0 Offset: 0x564B9D0 VA: 0x564B9D0
	private void OnDestroy() { }

	// RVA: 0x564BDB4 Offset: 0x564BDB4 VA: 0x564BDB4
	public void UpdateRemapUV() { }

	// RVA: 0x56497FC Offset: 0x56497FC VA: 0x56497FC
	private void RefreshGrassHeightScale() { }

	// RVA: 0x564BE54 Offset: 0x564BE54 VA: 0x564BE54
	private void LateUpdate() { }

	// RVA: 0x564C174 Offset: 0x564C174 VA: 0x564C174
	private void RefreshCameTransDelta() { }

	// RVA: 0x5653958 Offset: 0x5653958 VA: 0x5653958
	public void OnCameraTypeChanged(int old_type, int new_type) { }

	[IDTag(0)]
	// RVA: 0x56539EC Offset: 0x56539EC VA: 0x56539EC
	private void ClearFadeInst() { }

	[IDTag(1)]
	// RVA: 0x5653C6C Offset: 0x5653C6C VA: 0x5653C6C
	private void ClearFadeInst(ObserverSwitchContext ctx) { }

	// RVA: 0x5653CCC Offset: 0x5653CCC VA: 0x5653CCC
	public void OnSceneLoaded() { }

	// RVA: 0x5653F78 Offset: 0x5653F78 VA: 0x5653F78
	public string CombinePrefabResName(string original) { }

	// RVA: 0x5654030 Offset: 0x5654030 VA: 0x5654030
	public static void GetPrefabByResName(string res_name, ref GameObject prefab_original) { }

	// RVA: 0x5654294 Offset: 0x5654294 VA: 0x5654294
	public void InitGrassPrefabVert() { }

	// RVA: 0x5649A20 Offset: 0x5649A20 VA: 0x5649A20
	public void InitGrassPrefab() { }

	// RVA: 0x564AA40 Offset: 0x564AA40 VA: 0x564AA40
	private void InitGrassInstAndCell() { }

	// RVA: 0x5656BF0 Offset: 0x5656BF0 VA: 0x5656BF0
	private void IncreaseABTextureRefIfNeed(Texture cut_tex, ref int ref_count) { }

	// RVA: 0x5655D38 Offset: 0x5655D38 VA: 0x5655D38
	private void ReadDataFromHoudini(TextAsset inst_data, TextAsset cell_data) { }

	// RVA: 0x5656614 Offset: 0x5656614 VA: 0x5656614
	private void LoadGrassRegionData() { }

	// RVA: 0x5656CB4 Offset: 0x5656CB4 VA: 0x5656CB4
	public void OnCameraChanged(Camera target_cam) { }

	// RVA: 0x564C3A0 Offset: 0x564C3A0 VA: 0x564C3A0
	private void UpdateVisibleCell() { }

	// RVA: 0x564CDD4 Offset: 0x564CDD4 VA: 0x564CDD4
	private void UpdateGrassInst() { }

	// RVA: 0x5657724 Offset: 0x5657724 VA: 0x5657724
	public void ChangeGrassShowByRect(bool is_show, Rect[] rects) { }

	// RVA: 0x5657DC0 Offset: 0x5657DC0 VA: 0x5657DC0
	public void ChangeGrassShowByRegion(bool is_show, byte regionID) { }

	// RVA: 0x5658148 Offset: 0x5658148 VA: 0x5658148
	public void ChangeGrassShowByRegions(bool is_show, byte[] regionIDs) { }

	// RVA: 0x5650A68 Offset: 0x5650A68 VA: 0x5650A68
	private void DrawGrassInst() { }

	// RVA: 0x56504A4 Offset: 0x56504A4 VA: 0x56504A4
	private void UpdateBushData() { }

	// RVA: 0x564DC9C Offset: 0x564DC9C VA: 0x564DC9C
	private void PrepareGrassInstDrawData() { }

	// RVA: 0x5658B60 Offset: 0x5658B60 VA: 0x5658B60
	public void OnScreenShotRendering() { }

	// RVA: 0x56508D8 Offset: 0x56508D8 VA: 0x56508D8
	private void SimpleDrawGrassInst() { }

	// RVA: 0x5658CE8 Offset: 0x5658CE8 VA: 0x5658CE8
	private void OnDrawGizmos() { }

	// RVA: 0x5658458 Offset: 0x5658458 VA: 0x5658458
	private Vector3 AddFadeCoeffToYPos(Vector3 pos, float coeff, int spriteID) { }

	// RVA: 0x5655104 Offset: 0x5655104 VA: 0x5655104
	public void FetchGrassPrefabVerts() { }

	// RVA: 0x565498C Offset: 0x565498C VA: 0x565498C
	public void FetchGrassPrefabVertsForHoudini() { }

	// RVA: 0x5658D44 Offset: 0x5658D44 VA: 0x5658D44
	private static Material ResolveGrassPrefabMaterial(Renderer render) { }

	// RVA: 0x5658EB0 Offset: 0x5658EB0 VA: 0x5658EB0
	public Material GetGrassSimMaterial() { }

	// RVA: 0x5658F10 Offset: 0x5658F10 VA: 0x5658F10
	public Material GetGrassBillboardMaterial() { }

	// RVA: 0x5658F70 Offset: 0x5658F70 VA: 0x5658F70
	public Material ProcessMaterialForPreZ(Material rawMat) { }

	// RVA: 0x56590AC Offset: 0x56590AC VA: 0x56590AC
	public void SwapGrassSimMaterial(Material newMat) { }

	// RVA: 0x56592DC Offset: 0x56592DC VA: 0x56592DC
	public void SwapGrassBillboardMaterial(Material newMat) { }

	// RVA: 0x56591A4 Offset: 0x56591A4 VA: 0x56591A4
	private void SyncGrassSimMaterialKeywords(Material mat) { }

	// RVA: 0x56593D4 Offset: 0x56593D4 VA: 0x56593D4
	private void SyncGrassBillboardMaterialKeywords(Material mat) { }

	// RVA: 0x5658704 Offset: 0x5658704 VA: 0x5658704
	private float GetScale(int spriteID) { }

	// RVA: 0x5657D30 Offset: 0x5657D30 VA: 0x5657D30
	public int GetTypeID(int spriteID) { }

	// RVA: 0x56587A0 Offset: 0x56587A0 VA: 0x56587A0
	private int GetConvertedSpriteID(int spriteID) { }

	// RVA: 0x56583D4 Offset: 0x56583D4 VA: 0x56583D4
	private int GetBillBoardSpriteID(int spriteID) { }

	// RVA: 0x564B3F8 Offset: 0x564B3F8 VA: 0x564B3F8
	private void InitGrassCell() { }

	// RVA: 0x5656DA0 Offset: 0x5656DA0 VA: 0x5656DA0
	private bool IsGOVisible(ref Vector2 camPosition, ref Vector2 camForward, float camCosHalfFov, ref Vector2 minVec, ref Vector2 maxVec) { }

	// RVA: 0x56588C8 Offset: 0x56588C8 VA: 0x56588C8
	private void RotateVector(Vector3 v, Quaternion q, ref Vector3 newV, float scale, int sprite_id) { }

	// RVA: 0x5658A78 Offset: 0x5658A78 VA: 0x5658A78
	private void ConvertVectorToColor(Vector3 v, ref Color32 color) { }

	// RVA: 0x565733C Offset: 0x565733C VA: 0x565733C
	private void RecycleBillboardBuffer(GrassSystem.GrassInstSimInfo simInfo) { }

	// RVA: 0x5657064 Offset: 0x5657064 VA: 0x5657064
	private void RecycleMeshBuffer(GrassSystem.GrassInstSimInfo simInfo) { }

	// RVA: 0x5657540 Offset: 0x5657540 VA: 0x5657540
	private void MergeFreeBufferList(ref List<GrassSystem.GrassBufferInfo> buffer_list) { }

	// RVA: 0x5658204 Offset: 0x5658204 VA: 0x5658204
	private void GetBillboardBufferPos(ref int bufferStartPos, int len) { }

	// RVA: 0x5658534 Offset: 0x5658534 VA: 0x5658534
	private void GetMeshBufferPos(ref int bufferStartPos, int len) { }

	// RVA: 0x5659524 Offset: 0x5659524 VA: 0x5659524
	private int LoadFEGrassData_i(string sceneid, byte[] data) { }

	// RVA: 0x565A1B8 Offset: 0x565A1B8 VA: 0x565A1B8
	public int LoadFEGrassData(string sceneid, byte[] data) { }

	// RVA: 0x565A234 Offset: 0x565A234 VA: 0x565A234
	public void ReleaseFEGrassData(string sceneid) { }

	// RVA: 0x565A064 Offset: 0x565A064 VA: 0x565A064
	private void AddFEInst(GrassInst inst, GrassSystemAppendingData data) { }

	// RVA: 0x565A344 Offset: 0x565A344 VA: 0x565A344
	private void AddFEGrassToCell(int id, GrassInst inst, ref int cellID, ref int subCellID, GrassSystemAppendingData data) { }

	// RVA: 0x5659A2C Offset: 0x5659A2C VA: 0x5659A2C
	private void initFEDataSubCell(GrassSystemAppendingData data) { }

	// RVA: 0x565A638 Offset: 0x565A638 VA: 0x565A638
	public void AddFEBushToCell(int id, TreeSystem.DistributionData inst, ref int cellID, ref int subCellID, GrassSystemAppendingData data) { }

	// RVA: 0x5653A94 Offset: 0x5653A94 VA: 0x5653A94
	private void ClearFadeInst_FE() { }

	// RVA: 0x5653330 Offset: 0x5653330 VA: 0x5653330
	private void LateUpdate_FE() { }

	// RVA: 0x565A8B0 Offset: 0x565A8B0 VA: 0x565A8B0
	private void UpdateVisibleCellFE(GrassSystemAppendingData data) { }

	// RVA: 0x565B2C8 Offset: 0x565B2C8 VA: 0x565B2C8
	private void UpdateGrassInstFE(GrassSystemAppendingData data) { }

	// RVA: 0x565C0E0 Offset: 0x565C0E0 VA: 0x565C0E0
	private void PrepareGrassInstDrawDataFE(GrassSystemAppendingData data) { }

	// RVA: 0x565F060 Offset: 0x565F060 VA: 0x565F060
	private void SimpleDrawGrassInstFE(GrassSystemAppendingData data) { }

	// RVA: 0x565F21C Offset: 0x565F21C VA: 0x565F21C
	private void DrawGrassInstFE(GrassSystemAppendingData data) { }

	// RVA: 0x565EBE4 Offset: 0x565EBE4 VA: 0x565EBE4
	public void UpdateBushDataFE(GrassSystemAppendingData data) { }

	// RVA: 0x566295C Offset: 0x566295C VA: 0x566295C
	public GrassSystemAppendingData GetGrassAppendingDataByName(string name) { }

	// RVA: 0x56625A4 Offset: 0x56625A4 VA: 0x56625A4
	private void GetBillboardBufferPosFE(ref int bufferStartPos, int len, GrassSystemAppendingData data) { }

	// RVA: 0x5662780 Offset: 0x5662780 VA: 0x5662780
	private void GetMeshBufferPosFE(ref int bufferStartPos, int len, GrassSystemAppendingData data) { }

	// RVA: 0x5662394 Offset: 0x5662394 VA: 0x5662394
	private void RecycleBillboardBufferFE(GrassSystem.GrassInstSimInfo simInfo, GrassSystemAppendingData data) { }

	// RVA: 0x56620B0 Offset: 0x56620B0 VA: 0x56620B0
	private void RecycleMeshBufferFE(GrassSystem.GrassInstSimInfo simInfo, GrassSystemAppendingData data) { }

	// RVA: 0x5662AB4 Offset: 0x5662AB4 VA: 0x5662AB4
	public void .ctor() { }

	// RVA: 0x5663358 Offset: 0x5663358 VA: 0x5663358
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct GrassInstSimInfo // TypeDefIndex: 32580
{

	// Fields
	public float m_fadeCoeff; // 0x0
	public int m_newLOD; // 0x4
	public int m_lastLOD; // 0x8
	public int m_bufferBillboardStartPos; // 0xC
	public int m_bufferMeshStartPos; // 0x10
	public int m_bufferBillboardLen; // 0x14
	public int m_bufferMeshLen; // 0x18
	public bool m_needRefresh; // 0x1C

	// Methods

	// RVA: 0x566B63C Offset: 0x566B63C VA: 0x566B63C
	public void .ctor(int newLOD, int lastLOD, float fade = 0, int startBillboardPos = -1, int startMeshPos = -1, int billboardLen = 0, int meshLen = 0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct GrassBufferInfo // TypeDefIndex: 32581
{

	// Fields
	public int m_startPos; // 0x0
	public int m_len; // 0x4

	// Methods

	// RVA: 0x566B66C Offset: 0x566B66C VA: 0x566B66C
	public void .ctor(int startPos, int len) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class GrassBufferInfoCompare : IComparer<GrassSystem.GrassBufferInfo> // TypeDefIndex: 32582
{

	// Methods

	// RVA: 0x566B67C Offset: 0x566B67C VA: 0x566B67C Slot: 4
	public int Compare(GrassSystem.GrassBufferInfo x, GrassSystem.GrassBufferInfo y) { }

	// RVA: 0x566B714 Offset: 0x566B714 VA: 0x566B714
	public void .ctor() { }
}
