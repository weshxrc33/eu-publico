// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class SceneEditOfflineManager : SingletonModule<SceneEditOfflineManager> // TypeDefIndex: 32831
{

	// Fields
	public const string OFFLINE_MODE_SWITCH_KEY = "offline_mode_switch";
	public const string OFFLINE_MODE_ACCOUNT_ID_KEY = "offline_mode_account_id";
	public const string OFFLINE_MODE_REGION_KEY = "offline_mode_region";
	public const string OFFLINE_MODE_LANG_RES_LACK_KEY = "offline_mode_lang_res_lack";
	public const string OFFLINE_MODE_TRAINING_GROUND_WORKSHOP_CODE_KEY = "offline_mode_training_ground_workshop_code";
	public const string OFFLINE_GAME_MODE_GUIDE_1_KEY = "offline_game_mode_guide_1";
	public const string OFFLINE_GAME_MODE_GUIDE_2_KEY = "offline_game_mode_guide_2";
	public const string OFFLINE_MODE_METADATA_DIR = "MetaData";
	public const string CONFIG_DIR = "Config";
	public const string OFFLINE_MODE_GAME_DATA_DIR = "GameData";
	public const string OFFLINE_MODE_LOCAL_LOG_DIR = "LocalLog";
	public static uint OfflineTag; // 0x0
	public Dictionary<string, SceneEditSlotInfo> OfflineSlotInfos; // 0x18
	public Dictionary<string, string> ExportDataUrlToOfflineDataUrl; // 0x20
	public Dictionary<string, byte[]> OfflineDataUrlToExportData; // 0x28
	private Dictionary<string, UGCSimpleDownloadTask> m_OfflineDownloadTaskCache; // 0x30
	private List<DMNHCJBPMFC> OfflineLog; // 0x38
	private bool m_IsOfflineLogEmpty; // 0x40
	public const string OFFLINE_MODE_AUTO_DOWNLOAD_VERSION_KEY = "offline_mode_auto_download_version";
	public Dictionary<string, SceneEditSlotInfo> OfflineAutoDownloadWorkshopCodes; // 0x48
	private bool m_AutoDownloadingFirstTime; // 0x50
	private int m_AutoDownloadCnt; // 0x54
	private static int m_IsOfflineModeSwitchState; // 0x4
	private MonoBehaviour m_CorObject; // 0x58
	private uint m_DelayCallAutoWriteOfflineLogID; // 0x60
	private uint m_DelayCallAutoSendOfflineLogID; // 0x64

	// Properties
	public static bool IsOfflineModeSwitch { get; set; }
	public static bool IsOfflineAdultContentWarning { get; }
	public static string OfflineAge18Region { get; }
	public static ulong OfflineModeAccountID { get; set; }
	public static string OfflineModeRegion { get; set; }
	public static bool OfflineModeLangResLack { get; set; }
	public static string OfflineModeTrainingGroundWorkshopCode { get; set; }

	// Methods

	// RVA: 0x5751B38 Offset: 0x5751B38 VA: 0x5751B38
	public void AddOfflineDownloadTask(string offlineDataUrl, UGCSimpleDownloadTask downloadTask) { }

	// RVA: 0x5751C04 Offset: 0x5751C04 VA: 0x5751C04
	public void RemoveOfflineDownloadTask(string offlineDataUrl) { }

	// RVA: 0x5751CC4 Offset: 0x5751CC4 VA: 0x5751CC4
	public UGCSimpleDownloadTask GetOfflineDownloadTask(string offlineDataUrl) { }

	// RVA: 0x5751DA0 Offset: 0x5751DA0 VA: 0x5751DA0
	public void ClearOfflineDownloadTask() { }

	// RVA: 0x5751E28 Offset: 0x5751E28 VA: 0x5751E28
	public void AddOfflineAutoDownloadWorkshopCode(string workshopCode, int index) { }

	// RVA: 0x5752A24 Offset: 0x5752A24 VA: 0x5752A24
	public void UpdateOfflineAutoDownloadWorkshopCode(string workshopCode, SceneEditSlotInfo slotInfo) { }

	// RVA: 0x5752B88 Offset: 0x5752B88 VA: 0x5752B88
	public void OnGameDataReady(string workshopCode) { }

	// RVA: 0x5753600 Offset: 0x5753600 VA: 0x5753600
	public void OfflineAutoDownloadWorkshopCodeFinished(string workshopCode) { }

	// RVA: 0x57520FC Offset: 0x57520FC VA: 0x57520FC
	private bool CanAutoDownloadWorkshopCodeByIndex(int index) { }

	// RVA: 0x5753744 Offset: 0x5753744 VA: 0x5753744
	private string GetAutoDownloadIndexKey(string workshopCode) { }

	// RVA: 0x57538CC Offset: 0x57538CC VA: 0x57538CC
	public static bool get_IsOfflineModeSwitch() { }

	// RVA: 0x5753A20 Offset: 0x5753A20 VA: 0x5753A20
	public static void set_IsOfflineModeSwitch(bool value) { }

	// RVA: 0x5753CC8 Offset: 0x5753CC8 VA: 0x5753CC8
	public static bool get_IsOfflineAdultContentWarning() { }

	// RVA: 0x5753D84 Offset: 0x5753D84 VA: 0x5753D84
	public static bool TryGetOfflineLobbyAge18Logo(out string cdnUrl) { }

	// RVA: 0x5754018 Offset: 0x5754018 VA: 0x5754018
	public static bool TryGetOfflineInGameAge18Logo(out string cdnUrl) { }

	// RVA: 0x5753E70 Offset: 0x5753E70 VA: 0x5753E70
	public static string get_OfflineAge18Region() { }

	// RVA: 0x57541C4 Offset: 0x57541C4 VA: 0x57541C4
	public static ulong get_OfflineModeAccountID() { }

	// RVA: 0x57542AC Offset: 0x57542AC VA: 0x57542AC
	public static void set_OfflineModeAccountID(ulong value) { }

	// RVA: 0x575438C Offset: 0x575438C VA: 0x575438C
	public static void InitOfflineModeRegion() { }

	// RVA: 0x57540FC Offset: 0x57540FC VA: 0x57540FC
	public static string get_OfflineModeRegion() { }

	// RVA: 0x57545AC Offset: 0x57545AC VA: 0x57545AC
	public static void set_OfflineModeRegion(string value) { }

	// RVA: 0x575465C Offset: 0x575465C VA: 0x575465C
	public static bool get_OfflineModeLangResLack() { }

	// RVA: 0x5754718 Offset: 0x5754718 VA: 0x5754718
	public static void set_OfflineModeLangResLack(bool value) { }

	// RVA: 0x57547CC Offset: 0x57547CC VA: 0x57547CC
	public static string get_OfflineModeTrainingGroundWorkshopCode() { }

	// RVA: 0x5754894 Offset: 0x5754894 VA: 0x5754894
	public static void set_OfflineModeTrainingGroundWorkshopCode(string value) { }

	// RVA: 0x5754944 Offset: 0x5754944 VA: 0x5754944
	public void Init(MonoBehaviour coroutineRoot) { }

	// RVA: 0x57549B4 Offset: 0x57549B4 VA: 0x57549B4
	private static bool CanAutoDownloadOfflineMapRes() { }

	// RVA: 0x5754A4C Offset: 0x5754A4C VA: 0x5754A4C
	private static bool CheckUserLevelReachSwitchLimit(ESwitch.SwitchFunc switchFunc) { }

	// RVA: 0x5754BAC Offset: 0x5754BAC VA: 0x5754BAC
	public void InitSwitchData() { }

	// RVA: 0x5755364 Offset: 0x5755364 VA: 0x5755364 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x57553C0 Offset: 0x57553C0 VA: 0x57553C0 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x5755470 Offset: 0x5755470 VA: 0x5755470
	private void LoadOfflineSlotInfos() { }

	// RVA: 0x5753B98 Offset: 0x5753B98 VA: 0x5753B98
	public bool CheckOfflineModeTraningGround() { }

	// RVA: 0x5755C1C Offset: 0x5755C1C VA: 0x5755C1C
	public void CheckAllOfflineRes(bool localUpdate = false) { }

	// RVA: 0x5754FC8 Offset: 0x5754FC8 VA: 0x5754FC8
	public void StartAutoDownloadForOfflineRes() { }

	// RVA: 0x5752F1C Offset: 0x5752F1C VA: 0x5752F1C
	private bool CheckResReady(string shareCode, bool localUpdate = false) { }

	// RVA: 0x5755DAC Offset: 0x5755DAC VA: 0x5755DAC
	private bool CheckGameDataExists(string shareCode) { }

	// RVA: 0x5756138 Offset: 0x5756138 VA: 0x5756138
	private bool CheckGameDataExistsInFile(string offlineDataUrl) { }

	// RVA: 0x5752278 Offset: 0x5752278 VA: 0x5752278
	private void StartAutoDownloadTask() { }

	// RVA: 0x5755720 Offset: 0x5755720 VA: 0x5755720
	private void LoadExportDataUrlToOfflineDataUrl() { }

	// RVA: 0x5756260 Offset: 0x5756260 VA: 0x5756260
	public bool CheckOfflineModeUpdate(SceneEditSlotInfo info) { }

	// RVA: 0x5752008 Offset: 0x5752008 VA: 0x5752008
	private bool CheckOfflineMapValid(string shareCode) { }

	// RVA: 0x5752C8C Offset: 0x5752C8C VA: 0x5752C8C
	public void UpdateOfflineData(SceneEditSlotInfo info, bool forceUpdate = false, Action onUpdateComplete) { }

	// RVA: 0x5756D40 Offset: 0x5756D40 VA: 0x5756D40
	public void UpdatePartialOfflineMetaData(SceneEditSlotInfo info) { }

	// RVA: 0x5756BC4 Offset: 0x5756BC4 VA: 0x5756BC4
	private void UpdateOfflineMetaDataInternal(SceneEditSlotInfo info) { }

	// RVA: 0x57563C8 Offset: 0x57563C8 VA: 0x57563C8
	private bool UpdateOfflineExportUrlInternal(string originalExportDataUrl, string newExportDataUrl) { }

	// RVA: 0x5756E34 Offset: 0x5756E34 VA: 0x5756E34
	private void RemoveOfflineGameDataInternal(string gameDataUrl) { }

	// RVA: 0x57568F8 Offset: 0x57568F8 VA: 0x57568F8
	private void UpdateOfflineGameDataInternal(string exportDataUrl) { }

	// RVA: 0x5755EAC Offset: 0x5755EAC VA: 0x5755EAC
	public byte[] GetOfflineGameData(string exportDataUrl, bool cache = false) { }

	// RVA: 0x5756F40 Offset: 0x5756F40 VA: 0x5756F40
	public void InitOfflineLogCache(bool start = true) { }

	// RVA: 0x57570D8 Offset: 0x57570D8 VA: 0x57570D8
	public void InitOfflineLogSend(bool start = true) { }

	// RVA: 0x5757270 Offset: 0x5757270 VA: 0x5757270
	public void CacheOfflineCareLog(string eventType, EventLogger.EventLoggerBase payload) { }

	// RVA: 0x5757ADC Offset: 0x5757ADC VA: 0x5757ADC
	private void AutoWriteOfflineLog() { }

	// RVA: 0x57575F8 Offset: 0x57575F8 VA: 0x57575F8
	public void WriteOfflineLog(bool login = false) { }

	// RVA: 0x5757C30 Offset: 0x5757C30 VA: 0x5757C30
	private void SendOfflineLog() { }

	// RVA: 0x5755A24 Offset: 0x5755A24 VA: 0x5755A24
	public static string GetLocalFileDirectory(string subDir) { }

	// RVA: 0x57581A4 Offset: 0x57581A4 VA: 0x57581A4
	public void .ctor() { }

	// RVA: 0x57583C0 Offset: 0x57583C0 VA: 0x57583C0
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 32830
{

	// Fields
	public static readonly SceneEditOfflineManager.<>c <>9; // 0x0
	public static Func<KeyValuePair<string, string>, OOPDLEHLFMB> <>9__76_0; // 0x8
	public static Func<FileInfo, DateTime> <>9__87_0; // 0x10

	// Methods

	// RVA: 0x5758414 Offset: 0x5758414 VA: 0x5758414
	private static void .cctor() { }

	// RVA: 0x5758478 Offset: 0x5758478 VA: 0x5758478
	public void .ctor() { }

	// RVA: 0x5758480 Offset: 0x5758480 VA: 0x5758480
	internal OOPDLEHLFMB <UpdateOfflineExportUrlInternal>b__76_0(KeyValuePair<string, string> item) { }

	// RVA: 0x5758528 Offset: 0x5758528 VA: 0x5758528
	internal DateTime <SendOfflineLog>b__87_0(FileInfo f) { }
}
