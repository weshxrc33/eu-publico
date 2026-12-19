// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelSetting : UIBaseModel // TypeDefIndex: 27154
{

	// Fields
	public const int PropID_UploadSettingCover = 1;
	public const int PropID_UploadSettingStart = 2;
	public const int PropID_UploadSettingFinish = 4;
	public const int PropID_DownloadSettingCover = 8;
	public const int PropID_DownloadSettingFailure = 16;
	public const int PropID_DownloadSettingFinish = 32;
	public const int PropID_UploadFailure = 64;
	public const int PropID_DownloadFailure = 128;
	public const int PropId_HasUnknownDevice = 256;
	public const int PropId_GetLoginHistory = 512;
	public const int PropId_UnbindSuccessful = 1024;
	public const int PropID_GetAllHudShareCodeOK = 2048;
	public const int PropID_GenerateHudShareCodeOK = 4096;
	public const int PropID_UseHudShareCodeOK = 8192;
	private const string m_HudShareCodePrefix = "#FFHUD";
	private StringBuilder m_StringBuilder; // 0x20
	private const int m_HudShareCodeFromBackendLength = 16;
	public const string KEY_UPLOAD_SETTING_VN_LAST_SHOW_TIME = "KEY_UPLOAD_SETTING_VN_LAST_SHOW_TIME";
	public const string KEY_UPLOAD_SETTING_IND_LAST_SHOW_TIME = "KEY_UPLOAD_SETTING_IND_LAST_SHOW_TIME";
	private Dictionary<string, CustomHudDescData> m_CustomHudDescDataDic; // 0x28
	private Dictionary<string, HudConfigItem> m_HudDefaultConfigDic; // 0x30
	private Dictionary<string, HudConfigItem> m_HudCustomizeConfigDic; // 0x38
	private Dictionary<string, HudConfigItem> m_HudChangedConfigDic; // 0x40
	private Dictionary<string, HudConfigItem> m_HudNewDefaultConfigDic; // 0x48
	private Dictionary<string, HudConfigItem> m_HudNewCustomizeConfigDic; // 0x50
	private Dictionary<string, HudConfigItem> m_HudNewChangedConfigDic; // 0x58
	private Dictionary<string, HudConfigItem> m_HudThreeChangedConfigDic; // 0x60
	private Dictionary<string, HudConfigItem> m_HudThreeDefaultConfigDic; // 0x68
	private Dictionary<string, HudConfigItem> m_HudThreeCustomizeConfigDic; // 0x70
	private Dictionary<string, HudConfigItem> m_HudFourChangedConfigDic; // 0x78
	private Dictionary<string, HudConfigItem> m_HudFourDefaultConfigDic; // 0x80
	private Dictionary<string, HudConfigItem> m_HudFourCustomizeConfigDic; // 0x88
	private Dictionary<string, HudConfigItem> m_HudVehicleChangedConfigDic; // 0x90
	private Dictionary<string, bool> m_EventHudAvalibleDic; // 0x98
	private byte[] m_SettingDetailSerialized; // 0xA0
	private string m_Version; // 0xA8
	private SettingsTransferStatus m_Flag; // 0xB0
	private int m_UIRootWidth; // 0xB4
	private CustomerReportDesc m_CustermerReportDesc; // 0xB8
	private List<DeviceInfo> m_LoginHistoryInfo; // 0xC0
	private bool m_HasUnknownDevice; // 0xC8
	private string m_AccountCenterUrl; // 0xD0
	private List<uint> m_HasBindAccountPlatforms; // 0xD8
	private bool m_HasRequestLoginHistory; // 0xE0
	private bool m_HasDifferentDevice; // 0xE1
	private Dictionary<int, List<GlobalClickRecorder.ClickRecord>> m_HudClickRecordBuckets; // 0xE8
	private int m_CurrentHudPresetIndex; // 0xF0
	private UISettingController m_SettingCtrl; // 0xF8
	private static bool _ShownGuestRestorePopUp; // 0x0
	public const string OVERWRITE_INSTALL_FIRST_STARTUP = "OVERWRITE_INSTALL_FIRST_STARTUP_{0}";
	public const string LOCAL_SETTING_VERSION = "LOCALSETTINGVERSION_{0}";
	private const string SETTING_DOWNLOADED = "SettingDownloaded_{0}";
	private const string AUTO_SYNC_SETTING_LOG = "AutoSyncSetting {0}  localVer:{1}    serverVer:{2}";
	public static string Auto_Download_Tried; // 0x8
	public static bool FirstStartUp; // 0x10
	public static int INVILD_SETTING_VERSION; // 0x14
	public bool IsAutoPopSyncWndNeeded; // 0x100
	[CompilerGenerated]
	private int <ServerSettingVersion>k__BackingField; // 0x104
	private Dictionary<KeyValuePair<uint, uint>, SettingPic> m_SettingPicDict; // 0x108
	private Dictionary<string, string> m_SettingPicCDNExchangeDict; // 0x110
	private float m_GenetateHudShareCodeLastTime; // 0x118
	private float m_UseHudShareCodeLastTime; // 0x11C

	// Properties
	private Dictionary<string, CustomHudDescData> CustomHudDescDataDic { get; }
	public bool HasRequestLoginHistory { get; }
	public bool HasDifferentDevice { get; }
	public int UIRootWidth { get; }
	public List<DeviceInfo> LoginHistoryInfo { get; }
	public bool HasUnknownDevice { get; }
	public string AccountCenterUrl { get; }
	public List<uint> HasBindAccountPlatforms { get; }
	public UIModelSetting.LocalSyncStatus CurrentSyncStatus { get; }
	private bool IsAutoDownloadTried { get; }
	public bool IsCurrentAccoundSynced { get; }
	public int ServerSettingVersion { get; set; }
	public int LocalSettingVersion { get; set; }

	// Methods

	// RVA: 0x4CF85C4 Offset: 0x4CF85C4 VA: 0x4CF85C4
	private Dictionary<string, CustomHudDescData> get_CustomHudDescDataDic() { }

	// RVA: 0x4CF88D0 Offset: 0x4CF88D0 VA: 0x4CF88D0
	public bool get_HasRequestLoginHistory() { }

	// RVA: 0x4CF8930 Offset: 0x4CF8930 VA: 0x4CF8930
	public bool get_HasDifferentDevice() { }

	// RVA: 0x4CF8990 Offset: 0x4CF8990 VA: 0x4CF8990
	public int get_UIRootWidth() { }

	// RVA: 0x4CF8A6C Offset: 0x4CF8A6C VA: 0x4CF8A6C
	public List<DeviceInfo> get_LoginHistoryInfo() { }

	// RVA: 0x4CF8ACC Offset: 0x4CF8ACC VA: 0x4CF8ACC
	public bool get_HasUnknownDevice() { }

	// RVA: 0x4CF8B2C Offset: 0x4CF8B2C VA: 0x4CF8B2C
	public string get_AccountCenterUrl() { }

	// RVA: 0x4CF8B8C Offset: 0x4CF8B8C VA: 0x4CF8B8C
	public List<uint> get_HasBindAccountPlatforms() { }

	// RVA: 0x4CF8C60 Offset: 0x4CF8C60 VA: 0x4CF8C60 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4CF8D7C Offset: 0x4CF8D7C VA: 0x4CF8D7C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4CF8ED0 Offset: 0x4CF8ED0 VA: 0x4CF8ED0
	public void SendHudDiffLog() { }

	// RVA: 0x4CF92CC Offset: 0x4CF92CC VA: 0x4CF92CC
	private bool IsDifferentHudConfig(Dictionary<string, HudConfigItem> hudOne, Dictionary<string, HudConfigItem> hudTwo) { }

	// RVA: 0x4CF956C Offset: 0x4CF956C VA: 0x4CF956C Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x4CF97E0 Offset: 0x4CF97E0 VA: 0x4CF97E0
	public Dictionary<string, HudConfigItem> GetHudChangedConfigDic() { }

	// RVA: 0x4CF9838 Offset: 0x4CF9838 VA: 0x4CF9838
	public Dictionary<string, HudConfigItem> GetNewChangedConfigDic() { }

	// RVA: 0x4CF9890 Offset: 0x4CF9890 VA: 0x4CF9890
	public Dictionary<string, HudConfigItem> GetThreeChangedConfigDic() { }

	// RVA: 0x4CF98E8 Offset: 0x4CF98E8 VA: 0x4CF98E8
	public Dictionary<string, HudConfigItem> GetFourChangedConfigDic() { }

	// RVA: 0x4CF9940 Offset: 0x4CF9940 VA: 0x4CF9940
	public byte[] ZipString(string unCompressedString) { }

	// RVA: 0x4CF9AB8 Offset: 0x4CF9AB8 VA: 0x4CF9AB8
	public string UnZipString(byte[] bytData) { }

	// RVA: 0x4CF9D60 Offset: 0x4CF9D60 VA: 0x4CF9D60
	public string GetHudConfigsJson(HudConfigs hudConfigs) { }

	// RVA: 0x4CF9F5C Offset: 0x4CF9F5C VA: 0x4CF9F5C
	public void ProcessURLSettingDesc(LoginDescRes desc) { }

	// RVA: 0x4CF9FEC Offset: 0x4CF9FEC VA: 0x4CF9FEC
	public CustomerReportDesc GetCustomerReportDesc() { }

	// RVA: 0x4CFA044 Offset: 0x4CFA044 VA: 0x4CFA044
	public string GetUploadSettingMD5() { }

	// RVA: 0x4CFA898 Offset: 0x4CFA898 VA: 0x4CFA898
	public string GetSettingMD5() { }

	// RVA: 0x4CFBABC Offset: 0x4CFBABC VA: 0x4CFBABC
	public void CheckUploadSetting() { }

	// RVA: 0x4CFBEA4 Offset: 0x4CFBEA4 VA: 0x4CFBEA4
	public void UploadSetting() { }

	// RVA: 0x4CFC3E0 Offset: 0x4CFC3E0 VA: 0x4CFC3E0
	public void LobbyManualUploadSetting() { }

	// RVA: 0x4CFC564 Offset: 0x4CFC564 VA: 0x4CFC564
	public void ForceUploadSetting() { }

	// RVA: 0x4CFC6D8 Offset: 0x4CFC6D8 VA: 0x4CFC6D8
	public void AutoUploadSetting() { }

	// RVA: 0x4CFC0B0 Offset: 0x4CFC0B0 VA: 0x4CFC0B0
	public void RequestUploadSetting(CSPlayerSettingsReq actualReq, bool isAuto = false, bool isLobbyManual = false) { }

	// RVA: 0x4CFCA80 Offset: 0x4CFCA80 VA: 0x4CFCA80
	public void CheckDownloadSetting() { }

	// RVA: 0x4CFCCF4 Offset: 0x4CFCCF4 VA: 0x4CFCCF4
	public void DownloadSettingInConflict() { }

	// RVA: 0x4CFCEF8 Offset: 0x4CFCEF8 VA: 0x4CFCEF8
	public void AutoDownloadSetting(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4CFD10C Offset: 0x4CFD10C VA: 0x4CFD10C
	public void DownloadSetting() { }

	// RVA: 0x4CFD318 Offset: 0x4CFD318 VA: 0x4CFD318
	public void ProcessSettingDownload(CSPlayerSettingsRes playerSettings) { }

	// RVA: 0x4D00090 Offset: 0x4D00090 VA: 0x4D00090
	private void SendSettingDownloadInfoLog(UIModelSetting.SettingDownloadType downloadType, bool isSuccess, UIModelSetting.SettingDownloadFail failReason = 0) { }

	// RVA: 0x4D002A8 Offset: 0x4D002A8 VA: 0x4D002A8
	private void SendSettingFirstStartUpLog() { }

	// RVA: 0x4D003C4 Offset: 0x4D003C4 VA: 0x4D003C4
	private void SendSettingUploadInfoLog(UIModelSetting.SettingUploadType uploadType, bool isSuccess, UIModelSetting.SettingUploadFail failReason = 0) { }

	// RVA: 0x4D001B4 Offset: 0x4D001B4 VA: 0x4D001B4
	private void GenerateSettingContentBaseContent(EventLogger.SettingContentBase baseLog) { }

	// RVA: 0x4D004E8 Offset: 0x4D004E8 VA: 0x4D004E8
	public void SetSettingCtrl(UISettingController ctrl) { }

	// RVA: 0x4D00558 Offset: 0x4D00558 VA: 0x4D00558
	public bool IsSettingCtrlOpen() { }

	// RVA: 0x4CFDBA8 Offset: 0x4CFDBA8 VA: 0x4CFDBA8
	public void GetDownloadedHudConfig(string pos, Dictionary<string, HudConfigItem> hudChanged, bool isVehicle = false, bool needTryBuild51AddedHud = false, bool needTryBuild50AddedHud = false) { }

	// RVA: 0x4CFE3C8 Offset: 0x4CFE3C8 VA: 0x4CFE3C8
	private void CompareHudConfigForDownload() { }

	// RVA: 0x4CFEAEC Offset: 0x4CFEAEC VA: 0x4CFEAEC
	private void SetHudConfig() { }

	// RVA: 0x4CFEC54 Offset: 0x4CFEC54 VA: 0x4CFEC54
	private void SetOtherConfig(SettingDetail settingDetail) { }

	// RVA: 0x4CF90BC Offset: 0x4CF90BC VA: 0x4CF90BC
	public void GetDefaultHudConfig() { }

	// RVA: 0x4CF91C4 Offset: 0x4CF91C4 VA: 0x4CF91C4
	public void LoadHudConfigFromPlayerPref() { }

	// RVA: 0x4CFA0F8 Offset: 0x4CFA0F8 VA: 0x4CFA0F8
	public void CompareHudConfigForUpload() { }

	// RVA: 0x4D006F4 Offset: 0x4D006F4 VA: 0x4D006F4
	public void InitSettingLogAll() { }

	// RVA: 0x4D02ADC Offset: 0x4D02ADC VA: 0x4D02ADC
	public bool ShowGuestRestoreInSettings() { }

	// RVA: 0x4D02BDC Offset: 0x4D02BDC VA: 0x4D02BDC
	public bool ShowGuestBackupInSettings() { }

	// RVA: 0x4D02C38 Offset: 0x4D02C38 VA: 0x4D02C38
	public void GuestRestore() { }

	// RVA: 0x4D02DC0 Offset: 0x4D02DC0 VA: 0x4D02DC0
	public void GuestBackUp() { }

	// RVA: 0x4D02E1C Offset: 0x4D02E1C VA: 0x4D02E1C
	public bool ShowGuestRestorePopUp() { }

	// RVA: 0x4D02F48 Offset: 0x4D02F48 VA: 0x4D02F48
	public void ShowGuestRestorePopUpDone() { }

	// RVA: 0x4D03004 Offset: 0x4D03004 VA: 0x4D03004
	public void GetNowSettingLogAll() { }

	// RVA: 0x4D0546C Offset: 0x4D0546C VA: 0x4D0546C Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4D054CC Offset: 0x4D054CC VA: 0x4D054CC
	public void RequestCsSetHideMyLobbyInPrefersReq(bool show) { }

	// RVA: 0x4D0574C Offset: 0x4D0574C VA: 0x4D0574C
	public void RequestLoginHistory(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4D05B20 Offset: 0x4D05B20 VA: 0x4D05B20
	public void RequestBindDelete(AccountPlatform unbindPlatform) { }

	// RVA: 0x4D05E28 Offset: 0x4D05E28 VA: 0x4D05E28
	public void ProcessAccountCenterDesc(CSAccountCenterDescRes desc) { }

	// RVA: 0x4D05EB8 Offset: 0x4D05EB8 VA: 0x4D05EB8
	public bool HasBindPlatformToday(AccountPlatform platform) { }

	// RVA: 0x4D0603C Offset: 0x4D0603C VA: 0x4D0603C
	public UIModelSetting.LocalSyncStatus get_CurrentSyncStatus() { }

	// RVA: 0x4D061E0 Offset: 0x4D061E0 VA: 0x4D061E0
	private bool get_IsAutoDownloadTried() { }

	// RVA: 0x4D06308 Offset: 0x4D06308 VA: 0x4D06308
	public bool get_IsCurrentAccoundSynced() { }

	[CompilerGenerated]
	// RVA: 0x4D06444 Offset: 0x4D06444 VA: 0x4D06444
	public int get_ServerSettingVersion() { }

	[CompilerGenerated]
	// RVA: 0x4D0644C Offset: 0x4D0644C VA: 0x4D0644C
	public void set_ServerSettingVersion(int value) { }

	// RVA: 0x4CFBD28 Offset: 0x4CFBD28 VA: 0x4CFBD28
	public int get_LocalSettingVersion() { }

	// RVA: 0x4CFDA5C Offset: 0x4CFDA5C VA: 0x4CFDA5C
	public void set_LocalSettingVersion(int value) { }

	// RVA: 0x4D06454 Offset: 0x4D06454 VA: 0x4D06454
	public bool IsAutoDownloadNeeded() { }

	// RVA: 0x4D06568 Offset: 0x4D06568 VA: 0x4D06568
	public void TryAutoDownloadSetting(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4D06790 Offset: 0x4D06790 VA: 0x4D06790
	public void SettingContentLog(string contentKey) { }

	// RVA: 0x4CFBFC0 Offset: 0x4CFBFC0 VA: 0x4CFBFC0
	public bool UpdateLocalVersionCode() { }

	// RVA: 0x4D06A78 Offset: 0x4D06A78 VA: 0x4D06A78
	public void TryShowSyncPop(UIModelSetting.SyncStatus syncStatus) { }

	// RVA: 0x4CFC840 Offset: 0x4CFC840 VA: 0x4CFC840
	public void SettingVersionLog(string desc = "") { }

	// RVA: 0x4D06D80 Offset: 0x4D06D80 VA: 0x4D06D80
	public void UpdateDefaultSettingOnlyOnce() { }

	// RVA: 0x4D07BA4 Offset: 0x4D07BA4 VA: 0x4D07BA4
	public void UpdateDefaultSettingInForceTutorial(EAccount.NewbieChoice newbieType, bool isHud4) { }

	// RVA: 0x4D07A10 Offset: 0x4D07A10 VA: 0x4D07A10
	private bool OnGrenadeSlotSet(int value) { }

	// RVA: 0x4D078E4 Offset: 0x4D078E4 VA: 0x4D078E4
	private int GetNewbieSettingValueByType(EAccount.NewbieChoice newbieType, string settingVar) { }

	// RVA: 0x4D07F70 Offset: 0x4D07F70 VA: 0x4D07F70
	public SettingPic GetSettingPicData(uint TypeID, uint stateIndex) { }

	// RVA: 0x4D08090 Offset: 0x4D08090 VA: 0x4D08090
	private void LoadSettingPicData() { }

	// RVA: 0x4D083F0 Offset: 0x4D083F0 VA: 0x4D083F0
	public string GetExchangedSettingPicCDN(string originalCDN) { }

	// RVA: 0x4D08554 Offset: 0x4D08554 VA: 0x4D08554
	private void LoadSettingPicCDNExchangeData() { }

	// RVA: 0x4D08880 Offset: 0x4D08880 VA: 0x4D08880
	private bool CurrentIsSameWithDefault(int currentPreset) { }

	// RVA: 0x4D08A24 Offset: 0x4D08A24 VA: 0x4D08A24
	public void UpdateEventHud() { }

	// RVA: 0x4D08E08 Offset: 0x4D08E08 VA: 0x4D08E08
	public bool IsEventHudAvailable(string hudName) { }

	// RVA: 0x4D08EF4 Offset: 0x4D08EF4 VA: 0x4D08EF4
	public void ReqGenetateHudShareCode(int index) { }

	// RVA: 0x4D095A8 Offset: 0x4D095A8 VA: 0x4D095A8
	public bool ReqUseHudShareCode(string clientCode, bool isFromKolHudPopWnd = false, Action<CSUseHudSettingsShareCodeRes> onComplete) { }

	// RVA: 0x4D099A8 Offset: 0x4D099A8 VA: 0x4D099A8
	public bool HudShareCodeClientCheckValid(string clientCode) { }

	// RVA: 0x4D09A84 Offset: 0x4D09A84 VA: 0x4D09A84
	public CustomHudDescData GetCustomHudDescData(string hudName) { }

	// RVA: 0x4D09BE4 Offset: 0x4D09BE4 VA: 0x4D09BE4
	public bool IsSeletionDefaultByIdx(int idx) { }

	// RVA: 0x4D09CA8 Offset: 0x4D09CA8 VA: 0x4D09CA8
	public bool ShouldShowUploadSetting() { }

	// RVA: 0x4D09EA8 Offset: 0x4D09EA8 VA: 0x4D09EA8
	public bool CheckCanShowUploadSettingForCompliance() { }

	// RVA: 0x4D0A0BC Offset: 0x4D0A0BC VA: 0x4D0A0BC
	public void SetCurrentHudPreset(int presetIndex) { }

	// RVA: 0x4D0A1C8 Offset: 0x4D0A1C8 VA: 0x4D0A1C8
	public void AddHudClickRecord(float x, float y, float timestamp, int fingerId) { }

	// RVA: 0x4D0A4A4 Offset: 0x4D0A4A4 VA: 0x4D0A4A4
	public List<GlobalClickRecorder.ClickRecord> GetHudClickRecords(int presetIndex) { }

	// RVA: 0x4D0A5A8 Offset: 0x4D0A5A8 VA: 0x4D0A5A8
	private List<GlobalClickRecorder.ClickRecord> LoadClickRecordsFromFiles(int presetIndex) { }

	// RVA: 0x4D0AC68 Offset: 0x4D0AC68 VA: 0x4D0AC68
	public Dictionary<int, List<GlobalClickRecorder.ClickRecord>> GetAllHudClickRecordBuckets() { }

	// RVA: 0x4D0ACC0 Offset: 0x4D0ACC0 VA: 0x4D0ACC0
	public int GetHudClickRecordsCount() { }

	// RVA: 0x4D0AE58 Offset: 0x4D0AE58 VA: 0x4D0AE58
	public void ClearHudClickRecords() { }

	// RVA: 0x4D0AFC0 Offset: 0x4D0AFC0 VA: 0x4D0AFC0
	public void .ctor() { }

	// RVA: 0x4D0B308 Offset: 0x4D0B308 VA: 0x4D0B308
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x4D0B390 Offset: 0x4D0B390 VA: 0x4D0B390
	private void <CheckUploadSetting>b__81_0(HttpErrorCode errorCode, object obj) { }

	[CompilerGenerated]
	// RVA: 0x4D0B71C Offset: 0x4D0B71C VA: 0x4D0B71C
	private void <CheckDownloadSetting>b__87_0(HttpErrorCode errorCode, object obj) { }

	[CompilerGenerated]
	// RVA: 0x4D0BB48 Offset: 0x4D0BB48 VA: 0x4D0BB48
	private void <DownloadSettingInConflict>b__88_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4D0BDA8 Offset: 0x4D0BDA8 VA: 0x4D0BDA8
	private void <AutoDownloadSetting>b__89_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4D0C014 Offset: 0x4D0C014 VA: 0x4D0C014
	private void <DownloadSetting>b__90_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4D0C2D8 Offset: 0x4D0C2D8 VA: 0x4D0C2D8
	private void <RequestLoginHistory>b__120_0(HttpErrorCode errorCode, object obj) { }

	[CompilerGenerated]
	// RVA: 0x4D0C500 Offset: 0x4D0C500 VA: 0x4D0C500
	private void <ReqGenetateHudShareCode>b__167_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4D0C694 Offset: 0x4D0C694 VA: 0x4D0C694
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4D0C69C Offset: 0x4D0C69C VA: 0x4D0C69C
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x4D0C6A4 Offset: 0x4D0C6A4 VA: 0x4D0C6A4
	public void <>iFixBaseProxy_OnCleanup() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SyncStatus // TypeDefIndex: 27143
{

	// Fields
	public int value__; // 0x0
	public const UIModelSetting.SyncStatus UpCover = 0;
	public const UIModelSetting.SyncStatus DownCover = 1;
	public const UIModelSetting.SyncStatus DownloadNotFound = 2;
	public const UIModelSetting.SyncStatus ConflictResolve = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum SettingDownloadFail // TypeDefIndex: 27144
{

	// Fields
	public int value__; // 0x0
	public const UIModelSetting.SettingDownloadFail None = 0;
	public const UIModelSetting.SettingDownloadFail NetworkErr = 1;
	public const UIModelSetting.SettingDownloadFail EmptyData = 2;
	public const UIModelSetting.SettingDownloadFail Confilct = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum SettingDownloadType // TypeDefIndex: 27145
{

	// Fields
	public int value__; // 0x0
	public const UIModelSetting.SettingDownloadType None = 0;
	public const UIModelSetting.SettingDownloadType Manual = 1;
	public const UIModelSetting.SettingDownloadType Auto = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum SettingUploadFail // TypeDefIndex: 27146
{

	// Fields
	public int value__; // 0x0
	public const UIModelSetting.SettingUploadFail None = 0;
	public const UIModelSetting.SettingUploadFail NetworkErr = 1;
	public const UIModelSetting.SettingUploadFail EmptyData = 2;
	public const UIModelSetting.SettingUploadFail Confilct = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum SettingUploadType // TypeDefIndex: 27147
{

	// Fields
	public int value__; // 0x0
	public const UIModelSetting.SettingUploadType None = 0;
	public const UIModelSetting.SettingUploadType Manual = 1;
	public const UIModelSetting.SettingUploadType Auto = 2;
	public const UIModelSetting.SettingUploadType LobbyManual = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LocalSyncStatus // TypeDefIndex: 27148
{

	// Fields
	public int value__; // 0x0
	public const UIModelSetting.LocalSyncStatus None = 0;
	public const UIModelSetting.LocalSyncStatus DownloadFailure = 1;
	public const UIModelSetting.LocalSyncStatus UploadFailure = 2;
	public const UIModelSetting.LocalSyncStatus SyncSuccess = 3;
	public const UIModelSetting.LocalSyncStatus DontNeedSync = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum NewbieSettingType // TypeDefIndex: 27149
{

	// Fields
	public int value__; // 0x0
	public const UIModelSetting.NewbieSettingType Default = 0;
	public const UIModelSetting.NewbieSettingType QuickReload = 1;
	public const UIModelSetting.NewbieSettingType FreeLook = 2;
	public const UIModelSetting.NewbieSettingType RunMode = 3;
	public const UIModelSetting.NewbieSettingType VehicleControlMode = 4;
	public const UIModelSetting.NewbieSettingType SmartIceWallShow = 5;
	public const UIModelSetting.NewbieSettingType FootStepsVibrate = 6;
	public const UIModelSetting.NewbieSettingType CrossHairReload = 7;
	public const UIModelSetting.NewbieSettingType CrossHairMode = 8;
	public const UIModelSetting.NewbieSettingType HudButtonHint = 9;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27150
{

	// Fields
	public static readonly UIModelSetting.<>c <>9; // 0x0
	public static SDKLogin.SAFGuestCb <>9__112_0; // 0x8
	public static Action<HttpErrorCode, object> <>9__119_0; // 0x10
	public static Comparison<DeviceInfo> <>9__120_1; // 0x18

	// Methods

	// RVA: 0x4D0C6AC Offset: 0x4D0C6AC VA: 0x4D0C6AC
	private static void .cctor() { }

	// RVA: 0x4D0C710 Offset: 0x4D0C710 VA: 0x4D0C710
	public void .ctor() { }

	// RVA: 0x4D0C718 Offset: 0x4D0C718 VA: 0x4D0C718
	internal void <GuestRestore>b__112_0(SDKLogin.SAFGuestResult safResult) { }

	// RVA: 0x4D0CC3C Offset: 0x4D0CC3C VA: 0x4D0CC3C
	internal void <RequestCsSetHideMyLobbyInPrefersReq>b__119_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4D0CC40 Offset: 0x4D0CC40 VA: 0x4D0CC40
	internal int <RequestLoginHistory>b__120_1(DeviceInfo a, DeviceInfo b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass121_0 // TypeDefIndex: 27151
{

	// Fields
	public UIModelSetting <>4__this; // 0x10
	public AccountPlatform unbindPlatform; // 0x18
	public Action<SDKBind.PlatformBindingInfo> <>9__1; // 0x20

	// Methods

	// RVA: 0x4D0CC68 Offset: 0x4D0CC68 VA: 0x4D0CC68
	public void .ctor() { }

	// RVA: 0x4D0CC70 Offset: 0x4D0CC70 VA: 0x4D0CC70
	internal void <RequestBindDelete>b__0(HttpErrorCode errorCode, object obj) { }

	// RVA: 0x4D0CD80 Offset: 0x4D0CD80 VA: 0x4D0CD80
	internal void <RequestBindDelete>b__1(SDKBind.PlatformBindingInfo rsp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass169_0 // TypeDefIndex: 27152
{

	// Fields
	public Action<CSUseHudSettingsShareCodeRes> onComplete; // 0x10
	public UIModelSetting <>4__this; // 0x18
	public bool isFromKolHudPopWnd; // 0x20

	// Methods

	// RVA: 0x4D0CF7C Offset: 0x4D0CF7C VA: 0x4D0CF7C
	public void .ctor() { }

	// RVA: 0x4D0CF84 Offset: 0x4D0CF84 VA: 0x4D0CF84
	internal void <ReqUseHudShareCode>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass86_0 // TypeDefIndex: 27153
{

	// Fields
	public UIModelSetting <>4__this; // 0x10
	public bool isAuto; // 0x18
	public bool isLobbyManual; // 0x19
	public CSPlayerSettingsReq actualReq; // 0x20

	// Methods

	// RVA: 0x4D0D140 Offset: 0x4D0D140 VA: 0x4D0D140
	public void .ctor() { }

	// RVA: 0x4D0D148 Offset: 0x4D0D148 VA: 0x4D0D148
	internal void <RequestUploadSetting>b__0(HttpErrorCode errorCode, object obj) { }
}
