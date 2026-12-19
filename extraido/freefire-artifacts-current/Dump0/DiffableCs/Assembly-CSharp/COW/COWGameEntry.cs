// Dll : Assembly-CSharp.dll
// Namespace: COW
public class COWGameEntry : MonoBehaviour // TypeDefIndex: 12145
{

	// Fields
	private GameEngine m_GameEngine; // 0x20
	private StringBuilder m_OperChain; // 0x28
	[CompilerGenerated]
	private bool <Paused>k__BackingField; // 0x30
	[CompilerGenerated]
	private bool <UseInitCoroutine>k__BackingField; // 0x31
	private bool m_GameInitializeCompleted; // 0x32
	private bool m_ShaderWarmupCompleted; // 0x33
	private bool m_EnteredFrontEndGame; // 0x34
	private bool m_MultiRegionDownloadSettled; // 0x35
	private bool m_FrontEndEntryRequested; // 0x36
	private bool m_FrontEndEntryWaitAssetCleanUp; // 0x37
	private int m_MultiRegionDownloadGeneration; // 0x38
	private bool m_disableGcForCsv; // 0x3C
	private long m_DelayedAwakeEclipsedMs; // 0x40
	public const string PREF_LOAD_TRANS_LAZY = "LOAD_TRANS_LAZY";
	public const string PREF_USE_EN_IDX = "USE_EN_IDX";
	private static float lowMemoryLastTime; // 0x0
	private static float lowMemoryReportLastTime; // 0x4
	private static int lowMemoryCount; // 0x8
	private static float lowMemoryUnloadLastTime; // 0xC

	// Properties
	public bool Paused { get; set; }
	public bool UseInitCoroutine { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x5262720 Offset: 0x5262720 VA: 0x5262720
	public bool get_Paused() { }

	[CompilerGenerated]
	// RVA: 0x5262728 Offset: 0x5262728 VA: 0x5262728
	public void set_Paused(bool value) { }

	[CompilerGenerated]
	// RVA: 0x5262730 Offset: 0x5262730 VA: 0x5262730
	public bool get_UseInitCoroutine() { }

	[CompilerGenerated]
	// RVA: 0x5262738 Offset: 0x5262738 VA: 0x5262738
	private void set_UseInitCoroutine(bool value) { }

	// RVA: 0x5262740 Offset: 0x5262740 VA: 0x5262740
	private void Awake() { }

	// RVA: 0x5262C14 Offset: 0x5262C14 VA: 0x5262C14
	private static void FinishCoroutine(IEnumerator ie) { }

	[IteratorStateMachine]
	// RVA: 0x5262B38 Offset: 0x5262B38 VA: 0x5262B38
	public IEnumerator InitCoroutine(bool fromAwake, Action<COWGameEntry> afterAwake) { }

	// RVA: 0x5262820 Offset: 0x5262820 VA: 0x5262820
	private void InitBeforeRefreshConfigData() { }

	// RVA: 0x5262E60 Offset: 0x5262E60 VA: 0x5262E60
	private void InitAfterRefreshConfigData() { }

	// RVA: 0x52641D8 Offset: 0x52641D8 VA: 0x52641D8
	private void Start() { }

	// RVA: 0x526504C Offset: 0x526504C VA: 0x526504C
	private void Update() { }

	// RVA: 0x52655B4 Offset: 0x52655B4 VA: 0x52655B4
	private void FixedUpdate() { }

	// RVA: 0x5265628 Offset: 0x5265628 VA: 0x5265628
	private void LateUpdate() { }

	// RVA: 0x5265688 Offset: 0x5265688 VA: 0x5265688
	private void OnApplicationQuit() { }

	// RVA: 0x5265A1C Offset: 0x5265A1C VA: 0x5265A1C
	private void OnApplicationPause(bool paused) { }

	// RVA: 0x52661B8 Offset: 0x52661B8 VA: 0x52661B8
	private void OnApplicationFocus(bool focus) { }

	// RVA: 0x5266388 Offset: 0x5266388 VA: 0x5266388
	private void WarmUpEnum(object state) { }

	// RVA: 0x5266440 Offset: 0x5266440 VA: 0x5266440
	private void HandleLog(string logString, string stackTrace, LogType type) { }

	// RVA: 0x526677C Offset: 0x526677C VA: 0x526677C
	public string GetVersionString() { }

	// RVA: 0x5266808 Offset: 0x5266808 VA: 0x5266808
	public void Restart() { }

	// RVA: 0x5263FF4 Offset: 0x5263FF4 VA: 0x5263FF4
	private void StartMultiRegionDownloadBeforeFrontEnd() { }

	// RVA: 0x5266BD8 Offset: 0x5266BD8 VA: 0x5266BD8
	private void OnMultiRegionDownloadSettled(int generation) { }

	// RVA: 0x5264EB8 Offset: 0x5264EB8 VA: 0x5264EB8
	private void EnterFrontEndGame(bool waitAssetCleanUp = true) { }

	// RVA: 0x5266C6C Offset: 0x5266C6C VA: 0x5266C6C
	private void RecordEnableLoadResconfAndLocEarly() { }

	// RVA: 0x5266D5C Offset: 0x5266D5C VA: 0x5266D5C
	private void RecordEnableBugReportEarly() { }

	// RVA: 0x5266E4C Offset: 0x5266E4C VA: 0x5266E4C
	private static void ParseResourceConf() { }

	// RVA: 0x5267174 Offset: 0x5267174 VA: 0x5267174
	private static void ParseResconfHotupdate() { }

	// RVA: 0x5266AD4 Offset: 0x5266AD4 VA: 0x5266AD4
	private void RefreshConfigData(bool isRestart) { }

	// RVA: 0x5267310 Offset: 0x5267310 VA: 0x5267310
	private void ResetRefreshConfigDataCorFields() { }

	[IteratorStateMachine]
	// RVA: 0x526736C Offset: 0x526736C VA: 0x526736C
	private IEnumerator RefreshConfigDataCoroutine(bool isRestart, int callPos) { }

	// RVA: 0x526743C Offset: 0x526743C VA: 0x526743C
	private void LoadResconf() { }

	// RVA: 0x52674F4 Offset: 0x52674F4 VA: 0x52674F4
	private void LoadIFix() { }

	// RVA: 0x52677CC Offset: 0x52677CC VA: 0x52677CC
	private void LoadGameVar(bool isRestart) { }

	// RVA: 0x5267DFC Offset: 0x5267DFC VA: 0x5267DFC
	private void ApplyGameVar(bool disableGcForCsv) { }

	// RVA: 0x5268F1C Offset: 0x5268F1C VA: 0x5268F1C
	public static void SaveDelayLoadIl2cppOption(int val) { }

	// RVA: 0x5268B30 Offset: 0x5268B30 VA: 0x5268B30
	private static void SaveUnityPlayerPrefs() { }

	// RVA: 0x5269160 Offset: 0x5269160 VA: 0x5269160
	private void InitRegionLangManager() { }

	// RVA: 0x52694D8 Offset: 0x52694D8 VA: 0x52694D8
	private void InitSetBoolean() { }

	// RVA: 0x526AC48 Offset: 0x526AC48 VA: 0x526AC48
	private void LoadCsvs_1() { }

	// RVA: 0x526AF80 Offset: 0x526AF80 VA: 0x526AF80
	private void InitManagers_1() { }

	// RVA: 0x526BD14 Offset: 0x526BD14 VA: 0x526BD14
	private void InitAutoPickup() { }

	// RVA: 0x526BF30 Offset: 0x526BF30 VA: 0x526BF30
	private void LoadCsvs_2() { }

	// RVA: 0x526E0CC Offset: 0x526E0CC VA: 0x526E0CC
	private void InitManagers_2() { }

	// RVA: 0x5272198 Offset: 0x5272198 VA: 0x5272198
	private void InitServer() { }

	// RVA: 0x52722D4 Offset: 0x52722D4 VA: 0x52722D4
	private void InitHttp() { }

	// RVA: 0x527256C Offset: 0x527256C VA: 0x527256C
	private void ReleaseAnoymousMappingTmp() { }

	// RVA: 0x5272670 Offset: 0x5272670 VA: 0x5272670
	private static void RefreshConfigForPlatformUtility() { }

	// RVA: -1 Offset: -1
	public static KeyValuePair<TKey, TValue> Pair<TKey, TValue>(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78DF8F4 Offset: 0x78DF8F4 VA: 0x78DF8F4
	|-COWGameEntry.Pair<ResourceID, object>
	|
	|-RVA: 0x78DF978 Offset: 0x78DF978 VA: 0x78DF978
	|-COWGameEntry.Pair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	// RVA: 0x52727DC Offset: 0x52727DC VA: 0x52727DC
	private void PreloadConfigData(Action actionBeforeWaitAllThreads) { }

	// RVA: 0x527AFEC Offset: 0x527AFEC VA: 0x527AFEC
	private static Dictionary<Type, Func<CSVBaseData>> CreateStartupCsvConstructors() { }

	// RVA: 0x52729DC Offset: 0x52729DC VA: 0x52729DC
	private List<KeyValuePair<ResourceID, Type>> GetPreloadConfigData() { }

	// RVA: 0x5284B7C Offset: 0x5284B7C VA: 0x5284B7C
	private void LoadLoc() { }

	// RVA: 0x52854A4 Offset: 0x52854A4 VA: 0x52854A4
	public static bool LoadLocLazyInNeed(TextAsset id_res, bool beforeGameVar = false) { }

	// RVA: 0x52858E0 Offset: 0x52858E0 VA: 0x52858E0
	private static FileStream OpenTransIdxFile() { }

	// RVA: 0x5263FA0 Offset: 0x5263FA0 VA: 0x5263FA0
	private void RefreshPrezEnable() { }

	// RVA: 0x5262DD8 Offset: 0x5262DD8 VA: 0x5262DD8
	private void InitShaderGlobalVariant() { }

	// RVA: 0x526E858 Offset: 0x526E858 VA: 0x526E858
	private void EngineSwitchAndWarmUpShader() { }

	// RVA: 0x5285AA8 Offset: 0x5285AA8 VA: 0x5285AA8
	private static void WarmupStartupShaderCollection(int warmupStep, Action warmupCallback) { }

	// RVA: 0x5285C88 Offset: 0x5285C88 VA: 0x5285C88
	private static void SetMetalShaderCompilationState(bool isCompiling) { }

	// RVA: 0x5285A68 Offset: 0x5285A68 VA: 0x5285A68
	private static void ApplyFMODVol0VirtualSetting() { }

	// RVA: 0x5285D88 Offset: 0x5285D88 VA: 0x5285D88
	private void PreloadConfigMainThreadWork() { }

	// RVA: 0x5285E38 Offset: 0x5285E38 VA: 0x5285E38
	private void CloseTripleBuffers() { }

	// RVA: 0x5285F7C Offset: 0x5285F7C VA: 0x5285F7C
	private void OnScreenSizeChanged() { }

	[IteratorStateMachine]
	// RVA: 0x5285FE4 Offset: 0x5285FE4 VA: 0x5285FE4
	private IEnumerator ChangeResolution() { }

	// RVA: 0x528607C Offset: 0x528607C VA: 0x528607C
	private static void OnLowMemory() { }

	// RVA: 0x52653C8 Offset: 0x52653C8 VA: 0x52653C8
	private void OnGGPUpdate() { }

	// RVA: 0x5264D50 Offset: 0x5264D50 VA: 0x5264D50
	private void OnGameInitializationReady() { }

	// RVA: 0x5286884 Offset: 0x5286884 VA: 0x5286884
	private void OnShaderWarmupReady() { }

	// RVA: 0x52867EC Offset: 0x52867EC VA: 0x52867EC
	private void TryEnterFrontEndGame(bool waitAssetCleanUp = true) { }

	// RVA: 0x5286A2C Offset: 0x5286A2C VA: 0x5286A2C
	public void .ctor() { }

	// RVA: 0x5286AAC Offset: 0x5286AAC VA: 0x5286AAC
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 12138
{

	// Fields
	public static readonly COWGameEntry.<>c <>9; // 0x0
	public static Func<CSVBaseData> <>9__64_0; // 0x8
	public static Func<CSVBaseData> <>9__64_1; // 0x10
	public static Func<CSVBaseData> <>9__64_2; // 0x18
	public static Func<CSVBaseData> <>9__64_3; // 0x20
	public static Func<CSVBaseData> <>9__64_4; // 0x28
	public static Func<CSVBaseData> <>9__64_5; // 0x30
	public static Func<CSVBaseData> <>9__64_6; // 0x38
	public static Func<CSVBaseData> <>9__64_7; // 0x40
	public static Func<CSVBaseData> <>9__64_8; // 0x48
	public static Func<CSVBaseData> <>9__64_9; // 0x50
	public static Func<CSVBaseData> <>9__64_10; // 0x58
	public static Func<CSVBaseData> <>9__64_11; // 0x60
	public static Func<CSVBaseData> <>9__64_12; // 0x68
	public static Func<CSVBaseData> <>9__64_13; // 0x70
	public static Func<CSVBaseData> <>9__64_14; // 0x78
	public static Func<CSVBaseData> <>9__64_15; // 0x80
	public static Func<CSVBaseData> <>9__64_16; // 0x88
	public static Func<CSVBaseData> <>9__64_17; // 0x90
	public static Func<CSVBaseData> <>9__64_18; // 0x98
	public static Func<CSVBaseData> <>9__64_19; // 0xA0
	public static Func<CSVBaseData> <>9__64_20; // 0xA8
	public static Func<CSVBaseData> <>9__64_21; // 0xB0
	public static Func<CSVBaseData> <>9__64_22; // 0xB8
	public static Func<CSVBaseData> <>9__64_23; // 0xC0
	public static Func<CSVBaseData> <>9__64_24; // 0xC8
	public static Func<CSVBaseData> <>9__64_25; // 0xD0
	public static Func<CSVBaseData> <>9__64_26; // 0xD8
	public static Func<CSVBaseData> <>9__64_27; // 0xE0
	public static Func<CSVBaseData> <>9__64_28; // 0xE8
	public static Func<CSVBaseData> <>9__64_29; // 0xF0
	public static Func<CSVBaseData> <>9__64_30; // 0xF8
	public static Func<CSVBaseData> <>9__64_31; // 0x100
	public static Func<CSVBaseData> <>9__64_32; // 0x108
	public static Func<CSVBaseData> <>9__64_33; // 0x110
	public static Func<CSVBaseData> <>9__64_34; // 0x118
	public static Func<CSVBaseData> <>9__64_35; // 0x120
	public static Func<CSVBaseData> <>9__64_36; // 0x128
	public static Func<CSVBaseData> <>9__64_37; // 0x130
	public static Func<CSVBaseData> <>9__64_38; // 0x138
	public static Func<CSVBaseData> <>9__64_39; // 0x140
	public static Func<CSVBaseData> <>9__64_40; // 0x148
	public static Func<CSVBaseData> <>9__64_41; // 0x150
	public static Func<CSVBaseData> <>9__64_42; // 0x158
	public static Func<CSVBaseData> <>9__64_43; // 0x160
	public static Func<CSVBaseData> <>9__64_44; // 0x168
	public static Func<CSVBaseData> <>9__64_45; // 0x170
	public static Func<CSVBaseData> <>9__64_46; // 0x178
	public static Func<CSVBaseData> <>9__64_47; // 0x180
	public static Func<CSVBaseData> <>9__64_48; // 0x188
	public static Func<CSVBaseData> <>9__64_49; // 0x190
	public static Func<CSVBaseData> <>9__64_50; // 0x198
	public static Func<CSVBaseData> <>9__64_51; // 0x1A0
	public static Func<CSVBaseData> <>9__64_52; // 0x1A8
	public static Func<CSVBaseData> <>9__64_53; // 0x1B0
	public static Func<CSVBaseData> <>9__64_54; // 0x1B8
	public static Func<CSVBaseData> <>9__64_55; // 0x1C0
	public static Func<CSVBaseData> <>9__64_56; // 0x1C8
	public static Func<CSVBaseData> <>9__64_57; // 0x1D0
	public static Func<CSVBaseData> <>9__64_58; // 0x1D8
	public static Func<CSVBaseData> <>9__64_59; // 0x1E0
	public static Func<CSVBaseData> <>9__64_60; // 0x1E8
	public static Func<CSVBaseData> <>9__64_61; // 0x1F0
	public static Func<CSVBaseData> <>9__64_62; // 0x1F8
	public static Func<CSVBaseData> <>9__64_63; // 0x200
	public static Func<CSVBaseData> <>9__64_64; // 0x208
	public static Func<CSVBaseData> <>9__64_65; // 0x210
	public static Func<CSVBaseData> <>9__64_66; // 0x218
	public static Func<CSVBaseData> <>9__64_67; // 0x220
	public static Func<CSVBaseData> <>9__64_68; // 0x228
	public static Func<CSVBaseData> <>9__64_69; // 0x230
	public static Func<CSVBaseData> <>9__64_70; // 0x238
	public static Func<CSVBaseData> <>9__64_71; // 0x240
	public static Func<CSVBaseData> <>9__64_72; // 0x248
	public static Func<CSVBaseData> <>9__64_73; // 0x250
	public static Func<CSVBaseData> <>9__64_74; // 0x258
	public static Func<CSVBaseData> <>9__64_75; // 0x260
	public static Func<CSVBaseData> <>9__64_76; // 0x268
	public static Func<CSVBaseData> <>9__64_77; // 0x270
	public static Func<CSVBaseData> <>9__64_78; // 0x278
	public static Func<CSVBaseData> <>9__64_79; // 0x280
	public static Func<CSVBaseData> <>9__64_80; // 0x288
	public static Func<CSVBaseData> <>9__64_81; // 0x290
	public static Func<CSVBaseData> <>9__64_82; // 0x298
	public static Func<CSVBaseData> <>9__64_83; // 0x2A0
	public static Func<CSVBaseData> <>9__64_84; // 0x2A8
	public static Func<CSVBaseData> <>9__64_85; // 0x2B0
	public static Func<CSVBaseData> <>9__64_86; // 0x2B8
	public static Func<CSVBaseData> <>9__64_87; // 0x2C0
	public static Func<CSVBaseData> <>9__64_88; // 0x2C8
	public static Func<CSVBaseData> <>9__64_89; // 0x2D0
	public static Func<CSVBaseData> <>9__64_90; // 0x2D8
	public static Func<CSVBaseData> <>9__64_91; // 0x2E0
	public static Func<CSVBaseData> <>9__64_92; // 0x2E8
	public static Func<CSVBaseData> <>9__64_93; // 0x2F0
	public static Func<CSVBaseData> <>9__64_94; // 0x2F8
	public static Func<CSVBaseData> <>9__64_95; // 0x300
	public static Func<CSVBaseData> <>9__64_96; // 0x308
	public static Func<CSVBaseData> <>9__64_97; // 0x310
	public static Func<CSVBaseData> <>9__64_98; // 0x318
	public static Func<CSVBaseData> <>9__64_99; // 0x320
	public static Func<CSVBaseData> <>9__64_100; // 0x328
	public static Func<CSVBaseData> <>9__64_101; // 0x330
	public static Func<CSVBaseData> <>9__64_102; // 0x338
	public static Func<CSVBaseData> <>9__64_103; // 0x340
	public static Func<CSVBaseData> <>9__64_104; // 0x348
	public static Func<CSVBaseData> <>9__64_105; // 0x350
	public static Func<CSVBaseData> <>9__64_106; // 0x358
	public static Func<CSVBaseData> <>9__64_107; // 0x360
	public static Func<CSVBaseData> <>9__64_108; // 0x368
	public static Func<CSVBaseData> <>9__64_109; // 0x370
	public static Func<CSVBaseData> <>9__64_110; // 0x378
	public static Func<CSVBaseData> <>9__64_111; // 0x380
	public static Func<CSVBaseData> <>9__64_112; // 0x388
	public static Func<CSVBaseData> <>9__64_113; // 0x390
	public static Func<CSVBaseData> <>9__64_114; // 0x398
	public static Func<CSVBaseData> <>9__64_115; // 0x3A0
	public static Func<CSVBaseData> <>9__64_116; // 0x3A8
	public static Func<CSVBaseData> <>9__64_117; // 0x3B0
	public static Func<CSVBaseData> <>9__64_118; // 0x3B8
	public static Func<CSVBaseData> <>9__64_119; // 0x3C0
	public static Func<CSVBaseData> <>9__64_120; // 0x3C8
	public static Func<CSVBaseData> <>9__64_121; // 0x3D0
	public static Func<CSVBaseData> <>9__64_122; // 0x3D8
	public static Func<CSVBaseData> <>9__64_123; // 0x3E0
	public static Func<CSVBaseData> <>9__64_124; // 0x3E8
	public static Func<CSVBaseData> <>9__64_125; // 0x3F0
	public static Func<CSVBaseData> <>9__64_126; // 0x3F8
	public static Func<CSVBaseData> <>9__64_127; // 0x400
	public static Func<CSVBaseData> <>9__64_128; // 0x408
	public static Func<CSVBaseData> <>9__64_129; // 0x410
	public static Func<CSVBaseData> <>9__64_130; // 0x418
	public static Func<CSVBaseData> <>9__64_131; // 0x420
	public static Func<CSVBaseData> <>9__64_132; // 0x428
	public static Func<CSVBaseData> <>9__64_133; // 0x430
	public static Func<CSVBaseData> <>9__64_134; // 0x438
	public static Func<CSVBaseData> <>9__64_135; // 0x440
	public static Func<CSVBaseData> <>9__64_136; // 0x448
	public static Func<CSVBaseData> <>9__64_137; // 0x450
	public static Func<CSVBaseData> <>9__64_138; // 0x458
	public static Func<CSVBaseData> <>9__64_139; // 0x460
	public static Func<CSVBaseData> <>9__64_140; // 0x468
	public static Func<CSVBaseData> <>9__64_141; // 0x470
	public static Func<CSVBaseData> <>9__64_142; // 0x478
	public static Func<CSVBaseData> <>9__64_143; // 0x480
	public static Func<CSVBaseData> <>9__64_144; // 0x488
	public static Func<CSVBaseData> <>9__64_145; // 0x490
	public static Func<CSVBaseData> <>9__64_146; // 0x498
	public static Func<CSVBaseData> <>9__64_147; // 0x4A0
	public static Func<CSVBaseData> <>9__64_148; // 0x4A8
	public static Func<CSVBaseData> <>9__64_149; // 0x4B0
	public static Func<CSVBaseData> <>9__64_150; // 0x4B8
	public static Func<CSVBaseData> <>9__64_151; // 0x4C0
	public static Func<CSVBaseData> <>9__64_152; // 0x4C8
	public static Func<CSVBaseData> <>9__64_153; // 0x4D0
	public static Func<CSVBaseData> <>9__64_154; // 0x4D8
	public static Func<CSVBaseData> <>9__64_155; // 0x4E0
	public static Func<CSVBaseData> <>9__64_156; // 0x4E8
	public static Func<CSVBaseData> <>9__64_157; // 0x4F0
	public static Func<CSVBaseData> <>9__64_158; // 0x4F8
	public static Func<CSVBaseData> <>9__64_159; // 0x500
	public static Func<CSVBaseData> <>9__64_160; // 0x508
	public static Func<CSVBaseData> <>9__64_161; // 0x510
	public static Func<CSVBaseData> <>9__64_162; // 0x518
	public static Func<CSVBaseData> <>9__64_163; // 0x520
	public static Func<CSVBaseData> <>9__64_164; // 0x528
	public static Func<CSVBaseData> <>9__64_165; // 0x530
	public static Func<CSVBaseData> <>9__64_166; // 0x538
	public static Func<CSVBaseData> <>9__64_167; // 0x540
	public static Func<CSVBaseData> <>9__64_168; // 0x548
	public static Func<CSVBaseData> <>9__64_169; // 0x550
	public static Func<CSVBaseData> <>9__64_170; // 0x558
	public static Func<CSVBaseData> <>9__64_171; // 0x560
	public static Func<CSVBaseData> <>9__64_172; // 0x568
	public static Func<CSVBaseData> <>9__64_173; // 0x570

	// Methods

	// RVA: 0x533FA20 Offset: 0x533FA20 VA: 0x533FA20
	private static void .cctor() { }

	// RVA: 0x533FA84 Offset: 0x533FA84 VA: 0x533FA84
	public void .ctor() { }

	// RVA: 0x533FA8C Offset: 0x533FA8C VA: 0x533FA8C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_0() { }

	// RVA: 0x533FAE4 Offset: 0x533FAE4 VA: 0x533FAE4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_1() { }

	// RVA: 0x533FB3C Offset: 0x533FB3C VA: 0x533FB3C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_2() { }

	// RVA: 0x533FB94 Offset: 0x533FB94 VA: 0x533FB94
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_3() { }

	// RVA: 0x533FBEC Offset: 0x533FBEC VA: 0x533FBEC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_4() { }

	// RVA: 0x533FC44 Offset: 0x533FC44 VA: 0x533FC44
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_5() { }

	// RVA: 0x533FC9C Offset: 0x533FC9C VA: 0x533FC9C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_6() { }

	// RVA: 0x533FCF4 Offset: 0x533FCF4 VA: 0x533FCF4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_7() { }

	// RVA: 0x533FD4C Offset: 0x533FD4C VA: 0x533FD4C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_8() { }

	// RVA: 0x533FDA4 Offset: 0x533FDA4 VA: 0x533FDA4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_9() { }

	// RVA: 0x533FDFC Offset: 0x533FDFC VA: 0x533FDFC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_10() { }

	// RVA: 0x533FE54 Offset: 0x533FE54 VA: 0x533FE54
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_11() { }

	// RVA: 0x533FEAC Offset: 0x533FEAC VA: 0x533FEAC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_12() { }

	// RVA: 0x533FF04 Offset: 0x533FF04 VA: 0x533FF04
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_13() { }

	// RVA: 0x533FF5C Offset: 0x533FF5C VA: 0x533FF5C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_14() { }

	// RVA: 0x533FFB4 Offset: 0x533FFB4 VA: 0x533FFB4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_15() { }

	// RVA: 0x534000C Offset: 0x534000C VA: 0x534000C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_16() { }

	// RVA: 0x5340064 Offset: 0x5340064 VA: 0x5340064
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_17() { }

	// RVA: 0x53400BC Offset: 0x53400BC VA: 0x53400BC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_18() { }

	// RVA: 0x5340114 Offset: 0x5340114 VA: 0x5340114
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_19() { }

	// RVA: 0x534016C Offset: 0x534016C VA: 0x534016C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_20() { }

	// RVA: 0x53401C4 Offset: 0x53401C4 VA: 0x53401C4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_21() { }

	// RVA: 0x534021C Offset: 0x534021C VA: 0x534021C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_22() { }

	// RVA: 0x5340274 Offset: 0x5340274 VA: 0x5340274
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_23() { }

	// RVA: 0x53402CC Offset: 0x53402CC VA: 0x53402CC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_24() { }

	// RVA: 0x5340324 Offset: 0x5340324 VA: 0x5340324
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_25() { }

	// RVA: 0x534037C Offset: 0x534037C VA: 0x534037C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_26() { }

	// RVA: 0x53403D4 Offset: 0x53403D4 VA: 0x53403D4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_27() { }

	// RVA: 0x534042C Offset: 0x534042C VA: 0x534042C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_28() { }

	// RVA: 0x5340484 Offset: 0x5340484 VA: 0x5340484
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_29() { }

	// RVA: 0x53404DC Offset: 0x53404DC VA: 0x53404DC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_30() { }

	// RVA: 0x5340534 Offset: 0x5340534 VA: 0x5340534
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_31() { }

	// RVA: 0x534058C Offset: 0x534058C VA: 0x534058C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_32() { }

	// RVA: 0x53405E4 Offset: 0x53405E4 VA: 0x53405E4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_33() { }

	// RVA: 0x534063C Offset: 0x534063C VA: 0x534063C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_34() { }

	// RVA: 0x5340694 Offset: 0x5340694 VA: 0x5340694
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_35() { }

	// RVA: 0x53406EC Offset: 0x53406EC VA: 0x53406EC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_36() { }

	// RVA: 0x5340744 Offset: 0x5340744 VA: 0x5340744
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_37() { }

	// RVA: 0x534079C Offset: 0x534079C VA: 0x534079C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_38() { }

	// RVA: 0x53407F4 Offset: 0x53407F4 VA: 0x53407F4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_39() { }

	// RVA: 0x534084C Offset: 0x534084C VA: 0x534084C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_40() { }

	// RVA: 0x53408A4 Offset: 0x53408A4 VA: 0x53408A4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_41() { }

	// RVA: 0x53408FC Offset: 0x53408FC VA: 0x53408FC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_42() { }

	// RVA: 0x5340954 Offset: 0x5340954 VA: 0x5340954
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_43() { }

	// RVA: 0x53409AC Offset: 0x53409AC VA: 0x53409AC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_44() { }

	// RVA: 0x5340A04 Offset: 0x5340A04 VA: 0x5340A04
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_45() { }

	// RVA: 0x5340A5C Offset: 0x5340A5C VA: 0x5340A5C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_46() { }

	// RVA: 0x5340AB4 Offset: 0x5340AB4 VA: 0x5340AB4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_47() { }

	// RVA: 0x5340B0C Offset: 0x5340B0C VA: 0x5340B0C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_48() { }

	// RVA: 0x5340B64 Offset: 0x5340B64 VA: 0x5340B64
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_49() { }

	// RVA: 0x5340BBC Offset: 0x5340BBC VA: 0x5340BBC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_50() { }

	// RVA: 0x5340C14 Offset: 0x5340C14 VA: 0x5340C14
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_51() { }

	// RVA: 0x5340C6C Offset: 0x5340C6C VA: 0x5340C6C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_52() { }

	// RVA: 0x5340CC4 Offset: 0x5340CC4 VA: 0x5340CC4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_53() { }

	// RVA: 0x5340D1C Offset: 0x5340D1C VA: 0x5340D1C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_54() { }

	// RVA: 0x5340D74 Offset: 0x5340D74 VA: 0x5340D74
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_55() { }

	// RVA: 0x5340DCC Offset: 0x5340DCC VA: 0x5340DCC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_56() { }

	// RVA: 0x5340E24 Offset: 0x5340E24 VA: 0x5340E24
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_57() { }

	// RVA: 0x5340E7C Offset: 0x5340E7C VA: 0x5340E7C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_58() { }

	// RVA: 0x5340ED4 Offset: 0x5340ED4 VA: 0x5340ED4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_59() { }

	// RVA: 0x5340F2C Offset: 0x5340F2C VA: 0x5340F2C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_60() { }

	// RVA: 0x5340F84 Offset: 0x5340F84 VA: 0x5340F84
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_61() { }

	// RVA: 0x5340FDC Offset: 0x5340FDC VA: 0x5340FDC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_62() { }

	// RVA: 0x5341034 Offset: 0x5341034 VA: 0x5341034
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_63() { }

	// RVA: 0x534108C Offset: 0x534108C VA: 0x534108C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_64() { }

	// RVA: 0x53410E4 Offset: 0x53410E4 VA: 0x53410E4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_65() { }

	// RVA: 0x534113C Offset: 0x534113C VA: 0x534113C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_66() { }

	// RVA: 0x5341194 Offset: 0x5341194 VA: 0x5341194
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_67() { }

	// RVA: 0x53411EC Offset: 0x53411EC VA: 0x53411EC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_68() { }

	// RVA: 0x5341244 Offset: 0x5341244 VA: 0x5341244
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_69() { }

	// RVA: 0x534129C Offset: 0x534129C VA: 0x534129C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_70() { }

	// RVA: 0x53412F4 Offset: 0x53412F4 VA: 0x53412F4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_71() { }

	// RVA: 0x534134C Offset: 0x534134C VA: 0x534134C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_72() { }

	// RVA: 0x53413A4 Offset: 0x53413A4 VA: 0x53413A4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_73() { }

	// RVA: 0x53413FC Offset: 0x53413FC VA: 0x53413FC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_74() { }

	// RVA: 0x5341454 Offset: 0x5341454 VA: 0x5341454
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_75() { }

	// RVA: 0x53414AC Offset: 0x53414AC VA: 0x53414AC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_76() { }

	// RVA: 0x5341504 Offset: 0x5341504 VA: 0x5341504
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_77() { }

	// RVA: 0x534155C Offset: 0x534155C VA: 0x534155C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_78() { }

	// RVA: 0x53415B4 Offset: 0x53415B4 VA: 0x53415B4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_79() { }

	// RVA: 0x534160C Offset: 0x534160C VA: 0x534160C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_80() { }

	// RVA: 0x5341664 Offset: 0x5341664 VA: 0x5341664
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_81() { }

	// RVA: 0x53416BC Offset: 0x53416BC VA: 0x53416BC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_82() { }

	// RVA: 0x5341714 Offset: 0x5341714 VA: 0x5341714
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_83() { }

	// RVA: 0x534176C Offset: 0x534176C VA: 0x534176C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_84() { }

	// RVA: 0x53417C4 Offset: 0x53417C4 VA: 0x53417C4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_85() { }

	// RVA: 0x534181C Offset: 0x534181C VA: 0x534181C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_86() { }

	// RVA: 0x5341874 Offset: 0x5341874 VA: 0x5341874
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_87() { }

	// RVA: 0x53418CC Offset: 0x53418CC VA: 0x53418CC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_88() { }

	// RVA: 0x5341924 Offset: 0x5341924 VA: 0x5341924
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_89() { }

	// RVA: 0x534197C Offset: 0x534197C VA: 0x534197C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_90() { }

	// RVA: 0x53419D4 Offset: 0x53419D4 VA: 0x53419D4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_91() { }

	// RVA: 0x5341A2C Offset: 0x5341A2C VA: 0x5341A2C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_92() { }

	// RVA: 0x5341A84 Offset: 0x5341A84 VA: 0x5341A84
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_93() { }

	// RVA: 0x5341ADC Offset: 0x5341ADC VA: 0x5341ADC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_94() { }

	// RVA: 0x5341B34 Offset: 0x5341B34 VA: 0x5341B34
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_95() { }

	// RVA: 0x5341B8C Offset: 0x5341B8C VA: 0x5341B8C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_96() { }

	// RVA: 0x5341BE4 Offset: 0x5341BE4 VA: 0x5341BE4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_97() { }

	// RVA: 0x5341C3C Offset: 0x5341C3C VA: 0x5341C3C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_98() { }

	// RVA: 0x5341C94 Offset: 0x5341C94 VA: 0x5341C94
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_99() { }

	// RVA: 0x5341CEC Offset: 0x5341CEC VA: 0x5341CEC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_100() { }

	// RVA: 0x5341D44 Offset: 0x5341D44 VA: 0x5341D44
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_101() { }

	// RVA: 0x5341D9C Offset: 0x5341D9C VA: 0x5341D9C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_102() { }

	// RVA: 0x5341DF4 Offset: 0x5341DF4 VA: 0x5341DF4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_103() { }

	// RVA: 0x5341E4C Offset: 0x5341E4C VA: 0x5341E4C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_104() { }

	// RVA: 0x5341EA4 Offset: 0x5341EA4 VA: 0x5341EA4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_105() { }

	// RVA: 0x5341EFC Offset: 0x5341EFC VA: 0x5341EFC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_106() { }

	// RVA: 0x5341F54 Offset: 0x5341F54 VA: 0x5341F54
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_107() { }

	// RVA: 0x5341FAC Offset: 0x5341FAC VA: 0x5341FAC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_108() { }

	// RVA: 0x5342004 Offset: 0x5342004 VA: 0x5342004
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_109() { }

	// RVA: 0x534205C Offset: 0x534205C VA: 0x534205C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_110() { }

	// RVA: 0x53420B4 Offset: 0x53420B4 VA: 0x53420B4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_111() { }

	// RVA: 0x534210C Offset: 0x534210C VA: 0x534210C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_112() { }

	// RVA: 0x5342164 Offset: 0x5342164 VA: 0x5342164
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_113() { }

	// RVA: 0x53421BC Offset: 0x53421BC VA: 0x53421BC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_114() { }

	// RVA: 0x5342214 Offset: 0x5342214 VA: 0x5342214
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_115() { }

	// RVA: 0x534226C Offset: 0x534226C VA: 0x534226C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_116() { }

	// RVA: 0x53422C4 Offset: 0x53422C4 VA: 0x53422C4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_117() { }

	// RVA: 0x534231C Offset: 0x534231C VA: 0x534231C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_118() { }

	// RVA: 0x5342374 Offset: 0x5342374 VA: 0x5342374
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_119() { }

	// RVA: 0x53423CC Offset: 0x53423CC VA: 0x53423CC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_120() { }

	// RVA: 0x5342424 Offset: 0x5342424 VA: 0x5342424
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_121() { }

	// RVA: 0x534247C Offset: 0x534247C VA: 0x534247C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_122() { }

	// RVA: 0x53424D4 Offset: 0x53424D4 VA: 0x53424D4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_123() { }

	// RVA: 0x534252C Offset: 0x534252C VA: 0x534252C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_124() { }

	// RVA: 0x5342584 Offset: 0x5342584 VA: 0x5342584
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_125() { }

	// RVA: 0x53425DC Offset: 0x53425DC VA: 0x53425DC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_126() { }

	// RVA: 0x5342634 Offset: 0x5342634 VA: 0x5342634
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_127() { }

	// RVA: 0x534268C Offset: 0x534268C VA: 0x534268C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_128() { }

	// RVA: 0x53426E4 Offset: 0x53426E4 VA: 0x53426E4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_129() { }

	// RVA: 0x534273C Offset: 0x534273C VA: 0x534273C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_130() { }

	// RVA: 0x5342794 Offset: 0x5342794 VA: 0x5342794
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_131() { }

	// RVA: 0x53427EC Offset: 0x53427EC VA: 0x53427EC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_132() { }

	// RVA: 0x5342844 Offset: 0x5342844 VA: 0x5342844
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_133() { }

	// RVA: 0x534289C Offset: 0x534289C VA: 0x534289C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_134() { }

	// RVA: 0x53428F4 Offset: 0x53428F4 VA: 0x53428F4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_135() { }

	// RVA: 0x534294C Offset: 0x534294C VA: 0x534294C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_136() { }

	// RVA: 0x53429A4 Offset: 0x53429A4 VA: 0x53429A4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_137() { }

	// RVA: 0x53429FC Offset: 0x53429FC VA: 0x53429FC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_138() { }

	// RVA: 0x5342A54 Offset: 0x5342A54 VA: 0x5342A54
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_139() { }

	// RVA: 0x5342AAC Offset: 0x5342AAC VA: 0x5342AAC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_140() { }

	// RVA: 0x5342B04 Offset: 0x5342B04 VA: 0x5342B04
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_141() { }

	// RVA: 0x5342B5C Offset: 0x5342B5C VA: 0x5342B5C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_142() { }

	// RVA: 0x5342BB4 Offset: 0x5342BB4 VA: 0x5342BB4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_143() { }

	// RVA: 0x5342C0C Offset: 0x5342C0C VA: 0x5342C0C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_144() { }

	// RVA: 0x5342C64 Offset: 0x5342C64 VA: 0x5342C64
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_145() { }

	// RVA: 0x5342CBC Offset: 0x5342CBC VA: 0x5342CBC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_146() { }

	// RVA: 0x5342D14 Offset: 0x5342D14 VA: 0x5342D14
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_147() { }

	// RVA: 0x5342D6C Offset: 0x5342D6C VA: 0x5342D6C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_148() { }

	// RVA: 0x5342DC4 Offset: 0x5342DC4 VA: 0x5342DC4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_149() { }

	// RVA: 0x5342E1C Offset: 0x5342E1C VA: 0x5342E1C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_150() { }

	// RVA: 0x5342E74 Offset: 0x5342E74 VA: 0x5342E74
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_151() { }

	// RVA: 0x5342ECC Offset: 0x5342ECC VA: 0x5342ECC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_152() { }

	// RVA: 0x5342F24 Offset: 0x5342F24 VA: 0x5342F24
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_153() { }

	// RVA: 0x5342F7C Offset: 0x5342F7C VA: 0x5342F7C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_154() { }

	// RVA: 0x5342FD4 Offset: 0x5342FD4 VA: 0x5342FD4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_155() { }

	// RVA: 0x534302C Offset: 0x534302C VA: 0x534302C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_156() { }

	// RVA: 0x5343084 Offset: 0x5343084 VA: 0x5343084
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_157() { }

	// RVA: 0x53430DC Offset: 0x53430DC VA: 0x53430DC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_158() { }

	// RVA: 0x5343134 Offset: 0x5343134 VA: 0x5343134
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_159() { }

	// RVA: 0x534318C Offset: 0x534318C VA: 0x534318C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_160() { }

	// RVA: 0x53431E4 Offset: 0x53431E4 VA: 0x53431E4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_161() { }

	// RVA: 0x534323C Offset: 0x534323C VA: 0x534323C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_162() { }

	// RVA: 0x5343294 Offset: 0x5343294 VA: 0x5343294
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_163() { }

	// RVA: 0x53432EC Offset: 0x53432EC VA: 0x53432EC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_164() { }

	// RVA: 0x5343344 Offset: 0x5343344 VA: 0x5343344
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_165() { }

	// RVA: 0x534339C Offset: 0x534339C VA: 0x534339C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_166() { }

	// RVA: 0x53433F4 Offset: 0x53433F4 VA: 0x53433F4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_167() { }

	// RVA: 0x534344C Offset: 0x534344C VA: 0x534344C
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_168() { }

	// RVA: 0x53434A4 Offset: 0x53434A4 VA: 0x53434A4
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_169() { }

	// RVA: 0x53434FC Offset: 0x53434FC VA: 0x53434FC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_170() { }

	// RVA: 0x5343554 Offset: 0x5343554 VA: 0x5343554
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_171() { }

	// RVA: 0x53435AC Offset: 0x53435AC VA: 0x53435AC
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_172() { }

	// RVA: 0x5343604 Offset: 0x5343604 VA: 0x5343604
	internal CSVBaseData <CreateStartupCsvConstructors>b__64_173() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_0 // TypeDefIndex: 12139
{

	// Fields
	public COWGameEntry <>4__this; // 0x10
	public int generation; // 0x18

	// Methods

	// RVA: 0x534365C Offset: 0x534365C VA: 0x534365C
	public void .ctor() { }

	// RVA: 0x5343664 Offset: 0x5343664 VA: 0x5343664
	internal void <StartMultiRegionDownloadBeforeFrontEnd>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_0 // TypeDefIndex: 12140
{

	// Fields
	public COWGameEntry <>4__this; // 0x10
	public bool waitAssetCleanUp; // 0x18

	// Methods

	// RVA: 0x5343688 Offset: 0x5343688 VA: 0x5343688
	public void .ctor() { }

	// RVA: 0x5343690 Offset: 0x5343690 VA: 0x5343690
	internal void <EnterFrontEndGame>b__0(Dictionary<int, bool> results) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_1 // TypeDefIndex: 12141
{

	// Fields
	public Scene scene; // 0x10

	// Methods

	// RVA: 0x53437B4 Offset: 0x53437B4 VA: 0x53437B4
	public void .ctor() { }

	// RVA: 0x53437BC Offset: 0x53437BC VA: 0x53437BC
	internal void <EnterFrontEndGame>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ChangeResolution>d__80 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 12142
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5343898 Offset: 0x5343898 VA: 0x5343898
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x53438C4 Offset: 0x53438C4 VA: 0x53438C4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x53438C8 Offset: 0x53438C8 VA: 0x53438C8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5343B54 Offset: 0x5343B54 VA: 0x5343B54 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5343B5C Offset: 0x5343B5C VA: 0x5343B5C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5343B9C Offset: 0x5343B9C VA: 0x5343B9C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InitCoroutine>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 12143
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public COWGameEntry <>4__this; // 0x20
	public bool fromAwake; // 0x28
	public Action<COWGameEntry> afterAwake; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5343BA4 Offset: 0x5343BA4 VA: 0x5343BA4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x5343BD0 Offset: 0x5343BD0 VA: 0x5343BD0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5343BD4 Offset: 0x5343BD4 VA: 0x5343BD4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5343D18 Offset: 0x5343D18 VA: 0x5343D18 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5343D20 Offset: 0x5343D20 VA: 0x5343D20 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5343D60 Offset: 0x5343D60 VA: 0x5343D60 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshConfigDataCoroutine>d__44 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 12144
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public int callPos; // 0x20
	public COWGameEntry <>4__this; // 0x28
	public bool isRestart; // 0x30
	private bool <delayedAwake>5__2; // 0x31
	private Stopwatch <sw>5__3; // 0x38
	private int <yieldMs>5__4; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5343D68 Offset: 0x5343D68 VA: 0x5343D68
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x5343D94 Offset: 0x5343D94 VA: 0x5343D94 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5343D98 Offset: 0x5343D98 VA: 0x5343D98 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5344864 Offset: 0x5344864 VA: 0x5344864 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x534486C Offset: 0x534486C VA: 0x534486C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x53448AC Offset: 0x53448AC VA: 0x53448AC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
