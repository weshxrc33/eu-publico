// Dll : Assembly-CSharp.dll
// Namespace: 
[ExecuteInEditMode]
public class SceneExtensionInfo : MonoBehaviour // TypeDefIndex: 833
{

	// Fields
	private static SceneExtensionInfo _instance; // 0x0
	public bool version2018; // 0x20
	public int lightmapNum; // 0x24
	public List<LightmapAreaInfo> areaLightmaps; // 0x28
	[CompilerGenerated]
	private LightmapData[] <LightmapDataArr>k__BackingField; // 0x30
	private int[] LightmapRefCount; // 0x38
	private const int LightmapBlockSize = 3;
	private int extraPrefabLightmapNum; // 0x40
	private List<LightmapData> LightmapDataArrWithExtra; // 0x48
	private Dictionary<string, RuntimePrefabStat> extraPrefabLightmaps; // 0x50
	public const int P_blockSize = 100;
	public const int L_blockSize = 50;
	public const int S_blockSize = 30;
	public static int ReplaceSceneOffsetConst; // 0x8
	public RepalceSceneLightMapConfig ReplaceSceneLightMapConf; // 0x58
	private const float shadowOnlyScale = 0.01;
	public bool hasShadowmask; // 0x60
	public bool skipLightmapFile; // 0x61
	public static bool bakingMode; // 0xC
	public static bool enableAlert; // 0xD
	public const string c_NegScaleMeshName = "__NegScaleMesh__";
	private bool isBaseScene; // 0x62
	private bool hack_isUGCWorkshopMainScene; // 0x63
	public static int baseSceneLmLength; // 0x10
	public SimulationStreamer simulateStreamer; // 0x68
	public List<SceneExtensionInfoExtData> extensionDatas; // 0x70
	private Dictionary<int, LightmapData> pendingLightmaps; // 0x78

	// Properties
	public static SceneExtensionInfo instance { get; set; }
	public LightmapData[] LightmapDataArr { get; set; }

	// Methods

	// RVA: 0x6FC0AFC Offset: 0x6FC0AFC VA: 0x6FC0AFC
	public static SceneExtensionInfo get_instance() { }

	// RVA: 0x6FC0B78 Offset: 0x6FC0B78 VA: 0x6FC0B78
	private static void set_instance(SceneExtensionInfo value) { }

	[CompilerGenerated]
	// RVA: 0x6FC0BE4 Offset: 0x6FC0BE4 VA: 0x6FC0BE4
	public LightmapData[] get_LightmapDataArr() { }

	[CompilerGenerated]
	// RVA: 0x6FC0BEC Offset: 0x6FC0BEC VA: 0x6FC0BEC
	private void set_LightmapDataArr(LightmapData[] value) { }

	// RVA: 0x6FC0BF4 Offset: 0x6FC0BF4 VA: 0x6FC0BF4
	private void Awake() { }

	// RVA: 0x6FC1420 Offset: 0x6FC1420 VA: 0x6FC1420
	private void Start() { }

	// RVA: 0x6FC1EA4 Offset: 0x6FC1EA4 VA: 0x6FC1EA4
	private void OnDestroy() { }

	// RVA: 0x6FC2044 Offset: 0x6FC2044 VA: 0x6FC2044
	public void InitLightmaps() { }

	// RVA: 0x6FC0F78 Offset: 0x6FC0F78 VA: 0x6FC0F78
	public void InitLightmapInfo() { }

	// RVA: 0x6FC14B8 Offset: 0x6FC14B8 VA: 0x6FC14B8
	public void InitLightmapTextures() { }

	// RVA: 0x6FC2188 Offset: 0x6FC2188 VA: 0x6FC2188
	public void LoadPendingLightmaps() { }

	// RVA: 0x6FC2408 Offset: 0x6FC2408 VA: 0x6FC2408
	public void RefreshLightmapNum() { }

	// RVA: 0x6FC2574 Offset: 0x6FC2574 VA: 0x6FC2574
	public void ResizeLightmapNum(int newLightmapNum) { }

	// RVA: 0x6FB7000 Offset: 0x6FB7000 VA: 0x6FB7000
	public void LoadLightmap(LightmapTextureInfo info) { }

	// RVA: 0x6FB73E0 Offset: 0x6FB73E0 VA: 0x6FB73E0
	public void UnloadLightmap(LightmapTextureInfo info) { }

	// RVA: 0x6FB5428 Offset: 0x6FB5428 VA: 0x6FB5428
	public void LoadLightmap(LightmapTextureInfo2 info) { }

	// RVA: 0x6FB580C Offset: 0x6FB580C VA: 0x6FB580C
	public void UnloadLightmap(LightmapTextureInfo2 info) { }

	// RVA: 0x6FC27EC Offset: 0x6FC27EC VA: 0x6FC27EC
	public void LoadLightmap(int[] lightmapIndexes, Texture2D[] lightmaps, Texture2D[] shadowmasks) { }

	// RVA: 0x6FC2A3C Offset: 0x6FC2A3C VA: 0x6FC2A3C
	public void UnloadLightmap(int[] lightmapIndexes, Texture2D[] lightmaps, Texture2D[] shadowmasks) { }

	// RVA: 0x6FC2D14 Offset: 0x6FC2D14 VA: 0x6FC2D14
	public bool IsUGCWorkshopMainScene() { }

	// RVA: 0x6FB61C4 Offset: 0x6FB61C4 VA: 0x6FB61C4
	public int LoadLightmapEx(RuntimePrefabLightmap info) { }

	// RVA: 0x6FB6064 Offset: 0x6FB6064 VA: 0x6FB6064
	public void UnloadLightmapEx(RuntimePrefabLightmap info) { }

	// RVA: 0x6FC2D1C Offset: 0x6FC2D1C VA: 0x6FC2D1C
	public void ClearLightmapEx() { }

	// RVA: 0x6FC2DB4 Offset: 0x6FC2DB4 VA: 0x6FC2DB4
	public void AddToPendingLightmaps(int lmID, LightmapData lmData) { }

	// RVA: 0x6FC2E74 Offset: 0x6FC2E74 VA: 0x6FC2E74
	public static bool UseBoundsForStreamBlocks(string sceneName) { }

	// RVA: 0x6FC2FEC Offset: 0x6FC2FEC VA: 0x6FC2FEC
	public void .ctor() { }

	// RVA: 0x6FC30B4 Offset: 0x6FC30B4 VA: 0x6FC30B4
	private static void .cctor() { }
}
