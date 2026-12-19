// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GameStartup : MonoBehaviour // TypeDefIndex: 32074
{

	// Fields
	public static GameStartup instance; // 0x0
	private bool m_IsEnterGame; // 0x20
	[CompilerGenerated]
	private static long <StartUpTime>k__BackingField; // 0x8
	public bool UseAssetBundle; // 0x21
	public bool MuteSound; // 0x22
	public string DevId; // 0x28
	public bool ShowDebugInfo; // 0x30
	[Header("choose LOCAL_SERVER to use your own server")]
	public GameStartup.EGameServerAddress m_gameServer; // 0x34
	public string CDNAddr; // 0x38
	public string ABHotUpdateCDNAddr; // 0x40
	public string IconCDNAddr; // 0x48
	public string VerAddr; // 0x50
	public string GatewayAddr; // 0x58
	public bool SkipVersionCheck; // 0x60
	public bool ShowTutorial; // 0x61
	public bool EnableBackgroundThread; // 0x62
	private CSVAsyncDataMap<uint, StartUpShaderWarmupConfig> ShaderWarmupConfigs; // 0x68
	private bool m_IsFirstStartup; // 0x70
	private COWGameEntry m_MainEntry; // 0x78
	private UILauncherController m_LaucherController; // 0x80
	[HideInInspector]
	public static readonly string ENABLE_LOAD_RESCONF_AND_LOC_EARLY; // 0x10
	[HideInInspector]
	public static readonly string LOAD_RESCONF_EARLY_FAILED; // 0x18
	[HideInInspector]
	public static readonly string LOAD_RESCONF_EARLY_FIRST_STARTUP; // 0x20
	[HideInInspector]
	public static readonly string ENABLE_BUG_REPORT_EARLY; // 0x28
	[CompilerGenerated]
	private bool <EarlyLoadedLocFiles>k__BackingField; // 0x88
	private static string ResetEarlyLocOB; // 0x30
	public const string LastBuildArchiveFolder = "Last_Build_Archive_Folder";
	public const string ENABLE_SKIP_EARLY_LOC_FOR_OVERLAY = "ENABLESKIPEARLYLOCOVERLAY";
	private const string DelayLoadIndexerKey = "DELAY_LOAD_INDEXER";
	private const string AssetIndexerUrl = "Avatar/AssetIndexer";
	private static readonly string[] DONT_DESTROY_RESOURCES; // 0x38
	private static int s_IsDelayLoadIndexer; // 0x40

	// Properties
	public static long StartUpTime { get; set; }
	public bool EarlyLoadedLocFiles { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x54E0750 Offset: 0x54E0750 VA: 0x54E0750
	public static long get_StartUpTime() { }

	[CompilerGenerated]
	// RVA: 0x54E07CC Offset: 0x54E07CC VA: 0x54E07CC
	private static void set_StartUpTime(long value) { }

	// RVA: 0x54E0858 Offset: 0x54E0858 VA: 0x54E0858
	private void Awake() { }

	// RVA: 0x54E1754 Offset: 0x54E1754 VA: 0x54E1754
	private void Start() { }

	// RVA: 0x54E1968 Offset: 0x54E1968 VA: 0x54E1968
	private void Update() { }

	// RVA: 0x54E1AA4 Offset: 0x54E1AA4 VA: 0x54E1AA4
	public void Quit(string str) { }

	// RVA: 0x54E1B64 Offset: 0x54E1B64 VA: 0x54E1B64
	public static bool CheckEnableLoadResconfAndLocEarly() { }

	// RVA: 0x54E1660 Offset: 0x54E1660 VA: 0x54E1660
	public static bool CheckEnableBugReportEarly() { }

	// RVA: 0x54E1C8C Offset: 0x54E1C8C VA: 0x54E1C8C
	private void OnApplicationQuit() { }

	// RVA: 0x54E1D68 Offset: 0x54E1D68 VA: 0x54E1D68
	public string GetOBBPath() { }

	// RVA: 0x54E1E54 Offset: 0x54E1E54 VA: 0x54E1E54
	public long GetOBBSize() { }

	[CompilerGenerated]
	// RVA: 0x54E1EF4 Offset: 0x54E1EF4 VA: 0x54E1EF4
	public bool get_EarlyLoadedLocFiles() { }

	[CompilerGenerated]
	// RVA: 0x54E1EFC Offset: 0x54E1EFC VA: 0x54E1EFC
	public void set_EarlyLoadedLocFiles(bool value) { }

	// RVA: 0x54E1F04 Offset: 0x54E1F04 VA: 0x54E1F04
	private static bool EarlyCheckLocFilesReady() { }

	// RVA: 0x54E1F50 Offset: 0x54E1F50 VA: 0x54E1F50
	public static void ResetEarlyLocPrefsIfObReleaseChanged() { }

	// RVA: 0x54E2150 Offset: 0x54E2150 VA: 0x54E2150
	public static bool EarlyLoadLocRes() { }

	// RVA: 0x54E2794 Offset: 0x54E2794 VA: 0x54E2794
	public void StartGame() { }

	// RVA: 0x54E2FC4 Offset: 0x54E2FC4 VA: 0x54E2FC4
	public void Restart() { }

	// RVA: 0x54E324C Offset: 0x54E324C VA: 0x54E324C
	public void DownloadMultiRegionBeforeEnterFrontEnd(Action onFinished) { }

	// RVA: 0x54E3358 Offset: 0x54E3358 VA: 0x54E3358
	public void CloseLauncher(Action onClosed) { }

	// RVA: 0x54E2D60 Offset: 0x54E2D60 VA: 0x54E2D60
	public void StartLauncher(bool isRestart) { }

	// RVA: 0x54E3468 Offset: 0x54E3468 VA: 0x54E3468
	public static string[] GetDontDestroyResourcesForInit() { }

	// RVA: 0x54E3660 Offset: 0x54E3660 VA: 0x54E3660
	public static void SetDelayLoadIndexer(bool s) { }

	// RVA: 0x54E353C Offset: 0x54E353C VA: 0x54E353C
	public static bool IsDelayLoadIndexer() { }

	// RVA: 0x54E370C Offset: 0x54E370C VA: 0x54E370C
	public static void DelayLoadIndexerInNeed() { }

	// RVA: 0x54E3804 Offset: 0x54E3804 VA: 0x54E3804
	private void LaunchGame(bool isSoftRestart) { }

	// RVA: 0x54E40A4 Offset: 0x54E40A4 VA: 0x54E40A4
	private void ResetTutorialManager() { }

	// RVA: 0x54E3D5C Offset: 0x54E3D5C VA: 0x54E3D5C
	private void CreateNGUICultureInfo() { }

	// RVA: 0x54E40F8 Offset: 0x54E40F8 VA: 0x54E40F8
	private void AfterGameEntryInit(COWGameEntry gameEntry) { }

	// RVA: -1 Offset: -1
	private T CreateUI<T>(Transform root, string path) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79529F0 Offset: 0x79529F0 VA: 0x79529F0
	|-GameStartup.CreateUI<object>
	*/

	// RVA: 0x54E4240 Offset: 0x54E4240 VA: 0x54E4240
	private UIBaseController CreateUI(Transform root, string path, Type classType) { }

	// RVA: 0x54E4474 Offset: 0x54E4474 VA: 0x54E4474
	public bool IsFirstStartup() { }

	// RVA: 0x54E44CC Offset: 0x54E44CC VA: 0x54E44CC
	public ResourceID GetStartupShaderCollectionResID() { }

	// RVA: 0x54E4624 Offset: 0x54E4624 VA: 0x54E4624
	private ResourceID GetShaderCollectionByConfig(int currentLOD) { }

	// RVA: 0x54E4994 Offset: 0x54E4994 VA: 0x54E4994
	private void LoadStartupShaderWarmupConfig() { }

	// RVA: 0x54E4BB4 Offset: 0x54E4BB4 VA: 0x54E4BB4
	public void .ctor() { }

	// RVA: 0x54E4CDC Offset: 0x54E4CDC VA: 0x54E4CDC
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x54E4E90 Offset: 0x54E4E90 VA: 0x54E4E90
	private void <Start>b__29_0(Dictionary<int, bool> result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EGameServerAddress // TypeDefIndex: 32071
{

	// Fields
	public int value__; // 0x0
	public const GameStartup.EGameServerAddress LOCAL_SERVER = 0;
	public const GameStartup.EGameServerAddress SBT_SERVER = 1;
	public const GameStartup.EGameServerAddress LIVE_SERVER = 2;
	public const GameStartup.EGameServerAddress IOS_SERVER = 3;
	public const GameStartup.EGameServerAddress RCT_SERVER = 4;
	public const GameStartup.EGameServerAddress PREVIEW_SERVER = 5;
	public const GameStartup.EGameServerAddress BETA_SERVER = 6;
	public const GameStartup.EGameServerAddress EXP_SERVER = 7;
	public const GameStartup.EGameServerAddress ART_SERVER = 8;
	public const GameStartup.EGameServerAddress DESIGN_SERVER = 9;
	public const GameStartup.EGameServerAddress ACTION_SERVER = 10;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 32072
{

	// Fields
	public static readonly GameStartup.<>c <>9; // 0x0
	public static NGUITools.OnLogCallback <>9__28_0; // 0x8
	public static Func<StartUpShaderWarmupConfig, uint> <>9__69_0; // 0x10

	// Methods

	// RVA: 0x5502BF0 Offset: 0x5502BF0 VA: 0x5502BF0
	private static void .cctor() { }

	// RVA: 0x5502C54 Offset: 0x5502C54 VA: 0x5502C54
	public void .ctor() { }

	// RVA: 0x5502C5C Offset: 0x5502C5C VA: 0x5502C5C
	internal void <Awake>b__28_0(DebugLogType logType, string content) { }

	// RVA: 0x5502D40 Offset: 0x5502D40 VA: 0x5502D40
	internal uint <LoadStartupShaderWarmupConfig>b__69_0(StartUpShaderWarmupConfig value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass51_0 // TypeDefIndex: 32073
{

	// Fields
	public GameStartup <>4__this; // 0x10
	public bool isRestart; // 0x18

	// Methods

	// RVA: 0x5502D5C Offset: 0x5502D5C VA: 0x5502D5C
	public void .ctor() { }

	// RVA: 0x5502D64 Offset: 0x5502D64 VA: 0x5502D64
	internal void <StartLauncher>b__0() { }

	// RVA: 0x5503228 Offset: 0x5503228 VA: 0x5503228
	internal UIBaseController <StartLauncher>b__1(string path, Type type) { }
}
