// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIModelLogin : UIBaseModel // TypeDefIndex: 26473
{

	// Fields
	public const uint PropID_LoginRetOK = 2;
	public const uint PropID_LoginRetNewUser = 4;
	public const uint PropID_GuestBindSuccess = 8;
	public const uint PropID_SDKLogin = 16;
	public const uint PropID_LoginRegionChoose = 32;
	public const uint PropID_LoginRegionReChoose = 64;
	public const uint PropID_LoginServerFailure_Logout = 128;
	public const uint PropID_RegisterSuccess = 256;
	public const uint PropID_ShowMaintenanceMessage = 1024;
	public const uint PropID_LoginLoadOver = 2048;
	public const uint PropID_MajorLoginSuccess = 4096;
	public const uint PropID_PlatformBindSuccess = 8192;
	public const uint PropID_GetPlatformBindInfoSuccess = 16384;
	public const uint PropID_MajorRegisterResponed = 32768;
	public const uint PropID_ServerFatalError = 65536;
	public const uint PropID_GetLoginDescFailed = 131072;
	public const uint PropID_LoginError = 262144;
	public const uint PropID_SDKLoginError = 524288;
	public const uint PropID_PGSTokenSyncStateChange = 1048576;
	public const uint PropID_StartLoginGame = 2097152;
	public const uint PropID_GetLoginDataSuccess = 4194304;
	public const uint PropID_DebugLogin = 8388608;
	public const uint PropID_SDKSwap = 16777216;
	public const uint PropID_GetAccountBriefInfoBeforeLogin = 67108864;
	public const uint PropID_ChangeNewbieVeteranChoose = 134217728;
	public const uint PropID_PlatformVerifyFailedRejectedLogin = 268435456;
	public const uint PropID_SettingVerificationInfoReady = 268435456;
	public const uint PropID_BRAgeVerifyStepFinished = 268435456;
	private const float TIMEOUT_LOGIN = 10;
	private const float TIMEOUT_LOGOUT = 10;
	private const float TIMEOUT_REGISTER = 20;
	private const float TIMEOUT_BINDING = 20;
	private const string KEY_InstantApp = "instantapp";
	public const string KEY_GUIDE_BINDACCOUNT = "KEY_GUIDE_BINDACCOUNT";
	public const string KEY_NEW_WEEK_BINDACCOUNT = "KEY_NEW_WEEK_BINDACCOUNT";
	public const string KEY_OTP_WEEK_BINDACCOUNT = "KEY_OTP_WEEK_BINDACCOUNT";
	public const string KEY_BIND_ACCOUNT_VN_LAST_SHOW_TIME = "KEY_BIND_ACCOUNT_VN_LAST_SHOW_TIME";
	public const string KEY_BIND_ACCOUNT_IND_LAST_SHOW_TIME = "KEY_BIND_ACCOUNT_IND_LAST_SHOW_TIME";
	public const string KEY_INSTANCEGAME = "KEY_INSTANCEGAME";
	private const int ReRequestLogInterval = 5;
	private uint m_CurRequestLoginDelayCallID; // 0x1C
	private EAccount.DownloadType m_DownLoadType; // 0x20
	private bool IsSendingChooseNewbieChoice; // 0x24
	public bool FirstTimeInLobby; // 0x25
	private bool m_HasEverLoggedIn; // 0x26
	private bool ffantihackGPPProcessed; // 0x27
	public string loginRegion; // 0x28
	public string IpCity; // 0x30
	public string IpSubdivision; // 0x38
	public string IpRegion; // 0x40
	public static string EnableBugReporter; // 0x0
	private string AgoraEnvironment; // 0x48
	public static ELoginType LastHotUpdateErrorType; // 0x8
	public static bool IsOfflineSkipVersionCheck; // 0x9
	public static bool IsSkipPopEnteringOfflineScene; // 0xA
	private List<AndroidApplicationToDetectDesc> m_AndroidApplicationToDetectDescs; // 0x50
	private Dictionary<uint, WorkshopFriendStatesSwitchDesc> m_WorkshopFriendStatesSwitchDescs; // 0x58
	private Thread m_GenerateLibMapAndMemThread; // 0x60
	private Thread m_ResetScheduleNotifyThread; // 0x68
	private uint m_RegisterCreateNameDuration; // 0x70
	private bool m_ForbidenRepeatLogin; // 0x74
	public bool IsDefaultNewbieChoice; // 0x75
	private string m_Region; // 0x78
	private bool m_LastLoginMtpEnabled; // 0x80
	private bool m_HasLastLoginMtpInfo; // 0x81
	public const uint GIN_INIT_GGP_ENABLE = 1;
	public const uint GIN_INIT_EARLY_SWITCH = 4;
	private static readonly Dictionary<byte, string> m_DictLoginErrorMessage; // 0x10
	[CompilerGenerated]
	private bool <IsLogout>k__BackingField; // 0x82
	private UIModelLogin.EPGSTokenSyncStates m_PGSTokenSyncState; // 0x84
	[CompilerGenerated]
	private bool <GetSwitchFromServer>k__BackingField; // 0x88
	[CompilerGenerated]
	private uint <m_LoginTryTimes>k__BackingField; // 0x8C
	private bool m_EnableDebugUpload; // 0x90
	private bool m_AutoUploadLastLog; // 0x91
	private bool m_EnableBotAgent; // 0x92
	[CompilerGenerated]
	private uint <TodayWeatherId>k__BackingField; // 0x94
	private Dictionary<string, DMAPolicyControlData> m_DMAPolicyControlDataDic; // 0x98
	private Dictionary<string, List<DMAPolicyLinkData>> m_DMAPolicyLinkDataDic; // 0xA0
	private Thread m_GetEVDataThread; // 0xA8
	private byte[] m_CachedEVData; // 0xB0
	private string m_CachedEVDataScreenKey; // 0xB8
	private uint m_GinRandom; // 0xC0
	private bool m_HasGinRandom; // 0xC4
	private WaitingResponseHandler m_WaitingHandlerResponse; // 0xC8
	private HashSet<string> m_EmailLoginOnRegions; // 0xD0
	private HashSet<string> m_EmailRegisterOffRegions; // 0xD8
	private UIPopupMessageBoxController m_LoginQueuePopupController; // 0xE0
	private UILoginQueueInfoPopupWndController m_LoginQueueInfoCtrl; // 0xE8
	private LoginQueueInfo m_CacheQueueInfo; // 0xF0
	private ulong m_LastFetchQueueInfoTime; // 0xF8
	private string m_CachedRegion; // 0x100
	private bool _PendingLoginSDK_Garena; // 0x108
	private AccountPlatform _PendingLoginSDK_Garena_AccountPlatform; // 0x10C
	private const int GMSDK_LOGIN_RETRY_INTERVAL_MAX = 20;
	private const int GMSDK_LOGIN_RETRY_INTERVAL_STEP = 5;
	private int _GMSDKLoginRetryTimes; // 0x110
	private const int PGS_READ_TIMEOUT_S = 5;
	private uint _DelayCallId_AbortLoginSDK_Garena; // 0x114
	private static int s_LoginMetadataQueued; // 0x18
	private static int s_LoginMetadataState; // 0x1C
	private static int s_LoginMetadataTypeCount; // 0x20
	private static int s_LoginMetadataContainerCount; // 0x24
	private static int s_LoginMetadataFailedIndex; // 0x28
	private static long s_LoginMetadataQueueTicks; // 0x30
	private static long s_LoginMetadataBeginTicks; // 0x38
	private static long s_LoginMetadataEndTicks; // 0x40
	public const string PLAYER_PREFS_KEY_PGS_TOKEN_DIGEST = "PGSRecallTokenDigest";
	public const string PLAYER_PREFS_KEY_MSDK_REG_FORM_IDENTIFIED_OPENIDS = "MSDK_REG_FORM_IDENTIFIED_OPENIDS";
	public static readonly char[] OPEN_ID_SEPARATOR; // 0x48
	private bool _JustLoggedOut; // 0x118
	private string m_ffantiUrl; // 0x120
	private POAALEBDLMC m_TempLoginRes; // 0x128
	private MajorLoginRes m_TempMajorLoginRes; // 0x130
	private bool m_DelayVeteranLocalNotificationReschedule; // 0x138
	private bool ffantihackEnabled; // 0x139
	private bool ffantihackHPEEnabled; // 0x13A
	private bool _LogGuestMigrationResult; // 0x13B
	private int _GuestMigrationResult; // 0x13C
	private bool _MigratedGuestInvalid; // 0x140
	private List<string> m_ChatWebWhiteListServer; // 0x148
	public static string PREFS_KEY_RECHECK_APPEAL; // 0x50
	public bool HasLoginGetAccountInfo; // 0x150
	private const float SETTING_VERIFICATION_INFO_REQUEST_TIMEOUT_SECONDS = 15;
	private ulong m_LastTRSettingVerificationInfoResponseTime; // 0x158
	private uint m_SettingVerificationInfoRequestVersion; // 0x160
	private bool m_IsTRSettingVerificationInfoRefreshQueued; // 0x164
	private bool m_IsSettingVerificationInfoRequestPending; // 0x165
	private bool m_HasValidSettingVerificationInfo; // 0x166
	private RegFormObserverBR m_RegFormObserverBR; // 0x168

	// Properties
	public bool IsLogout { get; set; }
	public UIModelLogin.EPGSTokenSyncStates PGSTokenSyncState { get; }
	public bool GetSwitchFromServer { get; set; }
	public uint m_LoginTryTimes { get; set; }
	public bool EnableDebugUpload { get; }
	public bool EnableBotAgent { get; }
	public uint TodayWeatherId { get; set; }
	private Dictionary<string, DMAPolicyControlData> DMAPolicyControlDataDic { get; }
	private Dictionary<string, List<DMAPolicyLinkData>> DMAPolicyLinkDataDic { get; }
	public string CachedRegion { get; }
	public string DeviceUniqueIdentifier { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4A14CDC Offset: 0x4A14CDC VA: 0x4A14CDC
	public bool get_IsLogout() { }

	[CompilerGenerated]
	// RVA: 0x4A14CE4 Offset: 0x4A14CE4 VA: 0x4A14CE4
	public void set_IsLogout(bool value) { }

	// RVA: 0x4A14CEC Offset: 0x4A14CEC VA: 0x4A14CEC
	public UIModelLogin.EPGSTokenSyncStates get_PGSTokenSyncState() { }

	[CompilerGenerated]
	// RVA: 0x4A14D4C Offset: 0x4A14D4C VA: 0x4A14D4C
	public bool get_GetSwitchFromServer() { }

	[CompilerGenerated]
	// RVA: 0x4A14D54 Offset: 0x4A14D54 VA: 0x4A14D54
	private void set_GetSwitchFromServer(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A14D5C Offset: 0x4A14D5C VA: 0x4A14D5C
	public uint get_m_LoginTryTimes() { }

	[CompilerGenerated]
	// RVA: 0x4A14D64 Offset: 0x4A14D64 VA: 0x4A14D64
	public void set_m_LoginTryTimes(uint value) { }

	// RVA: 0x4A14D6C Offset: 0x4A14D6C VA: 0x4A14D6C
	public bool get_EnableDebugUpload() { }

	// RVA: 0x4A14DC4 Offset: 0x4A14DC4 VA: 0x4A14DC4
	public bool get_EnableBotAgent() { }

	[CompilerGenerated]
	// RVA: 0x4A14E1C Offset: 0x4A14E1C VA: 0x4A14E1C
	public uint get_TodayWeatherId() { }

	[CompilerGenerated]
	// RVA: 0x4A14E24 Offset: 0x4A14E24 VA: 0x4A14E24
	private void set_TodayWeatherId(uint value) { }

	// RVA: 0x4A14E2C Offset: 0x4A14E2C VA: 0x4A14E2C
	private Dictionary<string, DMAPolicyControlData> get_DMAPolicyControlDataDic() { }

	// RVA: 0x4A15144 Offset: 0x4A15144 VA: 0x4A15144
	private Dictionary<string, List<DMAPolicyLinkData>> get_DMAPolicyLinkDataDic() { }

	// RVA: 0x4A155CC Offset: 0x4A155CC VA: 0x4A155CC Slot: 4
	public override void Init() { }

	// RVA: 0x4A15640 Offset: 0x4A15640 VA: 0x4A15640
	public void LogVerbose(string log) { }

	[IDTag(1)]
	// RVA: 0x4A15708 Offset: 0x4A15708 VA: 0x4A15708
	public static string GetLoginErrorMessage(ELoginType loginType, string errorMessage) { }

	[IDTag(0)]
	// RVA: 0x4A1599C Offset: 0x4A1599C VA: 0x4A1599C
	public static string GetLoginErrorMessage(ELoginType loginType) { }

	// RVA: 0x4A15CA8 Offset: 0x4A15CA8 VA: 0x4A15CA8
	public bool SupportSwapTo(string swappingRegion, PlatformType platformType) { }

	// RVA: 0x4A16034 Offset: 0x4A16034 VA: 0x4A16034
	public bool SupportBind(PlatformType platformType) { }

	// RVA: 0x4A15FCC Offset: 0x4A15FCC VA: 0x4A15FCC
	private bool IsOAuthAvailable(PlatformType platformType) { }

	// RVA: 0x4A161D0 Offset: 0x4A161D0 VA: 0x4A161D0
	public bool SupportSignIn(PlatformType platformType) { }

	// RVA: 0x4A1652C Offset: 0x4A1652C VA: 0x4A1652C
	private HashSet<string> ParseRegionSet(string raw) { }

	// RVA: 0x4A1635C Offset: 0x4A1635C VA: 0x4A1635C
	public bool IsEmailLoginOpen() { }

	// RVA: 0x4A15E24 Offset: 0x4A15E24 VA: 0x4A15E24
	public bool IsEmailRegisterOpen() { }

	// RVA: 0x4A16770 Offset: 0x4A16770 VA: 0x4A16770
	private void ShowEmailRegisterForbiddenTips() { }

	// RVA: 0x4A168A8 Offset: 0x4A168A8 VA: 0x4A168A8
	public bool CheckPlatformAuthorizableOrPrompt(PlatformType platformType) { }

	// RVA: 0x4A16AD8 Offset: 0x4A16AD8 VA: 0x4A16AD8
	public bool IsNewWeekLoginInWhenLevelMeet() { }

	// RVA: 0x4A17024 Offset: 0x4A17024 VA: 0x4A17024
	public bool IsNewWeekLoginInWhenOTPLevelMeet() { }

	// RVA: 0x4A16BF0 Offset: 0x4A16BF0 VA: 0x4A16BF0
	private bool IsNewWeekLogin(string formatKey) { }

	// RVA: 0x4A1719C Offset: 0x4A1719C VA: 0x4A1719C
	public void SaveRegisterCreateNameDuration(uint duration) { }

	// RVA: 0x4A17204 Offset: 0x4A17204 VA: 0x4A17204
	public void SaveRegisterIsDefaultChooseNewBie(bool if_newbie_choice) { }

	// RVA: 0x4A1726C Offset: 0x4A1726C VA: 0x4A1726C
	public void TryGetRegisterCreateNameDurationAndSendLog() { }

	// RVA: 0x4A17380 Offset: 0x4A17380 VA: 0x4A17380
	private void StopReRequestLoginProcess() { }

	// RVA: 0x4A1743C Offset: 0x4A1743C VA: 0x4A1743C
	public string get_CachedRegion() { }

	// RVA: 0x4A1749C Offset: 0x4A1749C VA: 0x4A1749C Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4A174FC Offset: 0x4A174FC VA: 0x4A174FC
	public string get_DeviceUniqueIdentifier() { }

	// RVA: 0x4A1759C Offset: 0x4A1759C VA: 0x4A1759C
	public void .ctor() { }

	// RVA: 0x4A176F0 Offset: 0x4A176F0 VA: 0x4A176F0
	public void RequestServerStatus(string region) { }

	// RVA: 0x4A17C18 Offset: 0x4A17C18 VA: 0x4A17C18
	public void ShowFailedPanel(ELoginType loginType) { }

	// RVA: 0x4A17FFC Offset: 0x4A17FFC VA: 0x4A17FFC
	public void ShowRegionNotOpenPanel(uint time, ELoginType loginType) { }

	// RVA: 0x4A18250 Offset: 0x4A18250 VA: 0x4A18250
	public void LoginSDK(PlatformType platformType, bool autoLogin) { }

	// RVA: 0x4A18A04 Offset: 0x4A18A04 VA: 0x4A18A04
	private void LoginSDK_Garena_Abort_Cancel() { }

	// RVA: 0x4A18AC0 Offset: 0x4A18AC0 VA: 0x4A18AC0
	private void LoginSDK_Garena_Abort() { }

	// RVA: 0x4A18FBC Offset: 0x4A18FBC VA: 0x4A18FBC
	private void LoginSDK_PGSRead_Abort() { }

	// RVA: 0x4A19418 Offset: 0x4A19418 VA: 0x4A19418
	private void OnLoginSDK_Garena_Success(LoginResp rsp) { }

	// RVA: 0x4A19B90 Offset: 0x4A19B90 VA: 0x4A19B90
	private void ProcessAutosaveGuest() { }

	// RVA: 0x4A19E44 Offset: 0x4A19E44 VA: 0x4A19E44
	private void _OnLoginSDK_Garena_Failure(ErrorCode errCode) { }

	// RVA: 0x4A18B88 Offset: 0x4A18B88 VA: 0x4A18B88
	private void OnLoginSDK_Garena_Failure(LoginResp resp) { }

	// RVA: 0x4A1A800 Offset: 0x4A1A800 VA: 0x4A1A800
	private int GetLoginSDKGarenaTimeoutSeconds(AccountPlatform accountPlatform, bool autoLogin) { }

	// RVA: 0x4A1A960 Offset: 0x4A1A960 VA: 0x4A1A960
	private void ScheduleLoginSDKGarenaAbort(AccountPlatform accountPlatform, bool autoLogin) { }

	// RVA: 0x4A183C4 Offset: 0x4A183C4 VA: 0x4A183C4
	private void LoginSDK_Garena(AccountPlatform accountPlatform, bool autoLogin) { }

	// RVA: 0x4A1AAA4 Offset: 0x4A1AAA4 VA: 0x4A1AAA4
	private void QueueLoginCollectionMetadata(string phase) { }

	// RVA: 0x4A1AE2C Offset: 0x4A1AE2C VA: 0x4A1AE2C
	private static void PrepareLoginCollectionMetadataWork(object state) { }

	// RVA: 0x4A1B0C0 Offset: 0x4A1B0C0 VA: 0x4A1B0C0
	private static void PrepareLoginCollectionMetadataCore() { }

	// RVA: 0x4A1B9E4 Offset: 0x4A1B9E4 VA: 0x4A1B9E4
	private static void PrepareLoginCollectionMetadataForType(Type owner) { }

	// RVA: 0x4A1ADD8 Offset: 0x4A1ADD8 VA: 0x4A1ADD8
	private static void RecordLoginCollectionMetadata(string phase) { }

	// RVA: 0x4A1BCF0 Offset: 0x4A1BCF0 VA: 0x4A1BCF0
	public bool IsPGSReadIPRegion() { }

	// RVA: 0x4A1BFA8 Offset: 0x4A1BFA8 VA: 0x4A1BFA8
	public bool ShouldReadFromPGSRecall() { }

	// RVA: 0x4A1C1B4 Offset: 0x4A1C1B4 VA: 0x4A1C1B4
	public string MakePGSTokenDigest(string token) { }

	// RVA: 0x4A1C554 Offset: 0x4A1C554 VA: 0x4A1C554
	public bool IsPGSWriteIPRegion() { }

	// RVA: 0x4A1C8A0 Offset: 0x4A1C8A0 VA: 0x4A1C8A0
	private bool ShouldWriteToPGSRecall() { }

	// RVA: 0x4A1CCB8 Offset: 0x4A1CCB8 VA: 0x4A1CCB8
	private void ProcessPGSRecallAfterGarenaLogin() { }

	// RVA: 0x4A1CE00 Offset: 0x4A1CE00 VA: 0x4A1CE00
	public void SetPGSTokenSyncState(uint syncState) { }

	// RVA: 0x4A1CEE0 Offset: 0x4A1CEE0 VA: 0x4A1CEE0
	public void CheckPGSTokenSyncState() { }

	// RVA: 0x4A1D030 Offset: 0x4A1D030 VA: 0x4A1D030
	public void ProcessPGSRecallBeforeGarenaLogin() { }

	// RVA: 0x4A1D3F8 Offset: 0x4A1D3F8 VA: 0x4A1D3F8
	private void OnPGSRecallReadSuccess(LoginResp rsp) { }

	// RVA: 0x4A1906C Offset: 0x4A1906C VA: 0x4A1906C
	private void OnPGSRecallReadFailure(string msg) { }

	// RVA: 0x4A1D640 Offset: 0x4A1D640 VA: 0x4A1D640
	private void _OnPGSRecallReadFailure(string msg) { }

	// RVA: 0x4A1D6FC Offset: 0x4A1D6FC VA: 0x4A1D6FC
	public static bool PlayerPrefsHasOpenID(string key, string openID) { }

	// RVA: 0x4A1D938 Offset: 0x4A1D938 VA: 0x4A1D938
	public static bool AddOpenIDToPlayerPrefs(string key, string openID) { }

	// RVA: 0x4A1DCCC Offset: 0x4A1DCCC VA: 0x4A1DCCC
	public static bool RemoveOpenIDFromPlayerPrefs(string key, string openID) { }

	// RVA: 0x4A1D820 Offset: 0x4A1D820 VA: 0x4A1D820
	private static string[] GetOpenIDsFromPlayerPrefs(string key) { }

	// RVA: 0x4A1DBC0 Offset: 0x4A1DBC0 VA: 0x4A1DBC0
	private static void SetOpenIDsToPlayerPrefs(string key, string[] openIDs) { }

	// RVA: 0x4A1DE98 Offset: 0x4A1DE98 VA: 0x4A1DE98
	private void FixReleaseVersion() { }

	// RVA: 0x4A1DEF4 Offset: 0x4A1DEF4 VA: 0x4A1DEF4
	private string ReleaseVersionAdd(string releaseVesion, int add) { }

	// RVA: 0x4A1E064 Offset: 0x4A1E064 VA: 0x4A1E064
	public void RequestLogin() { }

	// RVA: 0x4A1FA10 Offset: 0x4A1FA10 VA: 0x4A1FA10
	public void RequestRegionChoose(string region) { }

	// RVA: 0x4A1FC6C Offset: 0x4A1FC6C VA: 0x4A1FC6C
	public void RequestGetPlatformProfile(bool isBind = false, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4A1FF58 Offset: 0x4A1FF58 VA: 0x4A1FF58
	private EAccount.DownloadType GetDownloadType() { }

	// RVA: 0x4A1FFB8 Offset: 0x4A1FFB8 VA: 0x4A1FFB8
	private void ClearCookie() { }

	// RVA: 0x4A2000C Offset: 0x4A2000C VA: 0x4A2000C
	private void WarmUpLobby() { }

	// RVA: 0x4A201CC Offset: 0x4A201CC VA: 0x4A201CC
	public void RequestGenerateNickname() { }

	// RVA: 0x4A2052C Offset: 0x4A2052C VA: 0x4A2052C
	public void RequestPlatformRegister(string nickname, uint avatar_id, bool isDefaultChooseNewbie) { }

	// RVA: 0x4A20D34 Offset: 0x4A20D34 VA: 0x4A20D34
	public void SetRegisterFlowBit(ulong account_id, CSChooseNewbieChoiceRes chooseNewbieChoiceRes, bool needResetCSFirst = true) { }

	// RVA: 0x4A21064 Offset: 0x4A21064 VA: 0x4A21064
	public void RequestBind(PlatformType oldPlatform, PlatformType newPlatform, string newOpenId, string newToken) { }

	// RVA: 0x4A21540 Offset: 0x4A21540 VA: 0x4A21540
	public void RequestLogout(UIModelLogin.ELogoutType type, bool logoutSdk = true, Action onLoginSceneLoaded, Action onFail) { }

	// RVA: 0x4A21DC0 Offset: 0x4A21DC0 VA: 0x4A21DC0
	public bool ShouldRestorePlatformLogin() { }

	// RVA: 0x4A21A14 Offset: 0x4A21A14 VA: 0x4A21A14
	private void ClearAfterLogout() { }

	// RVA: 0x4A21E28 Offset: 0x4A21E28 VA: 0x4A21E28 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4A22164 Offset: 0x4A22164 VA: 0x4A22164
	private void PopupWrongVersionMessage(ELoginType loginType) { }

	// RVA: 0x4A1E9CC Offset: 0x4A1E9CC VA: 0x4A1E9CC
	private void PopupLoginQueueIsFull() { }

	// RVA: 0x4A1ECD0 Offset: 0x4A1ECD0 VA: 0x4A1ECD0
	private void UpdateLoginQueueInfo(LoginQueueInfo info, bool isNew = false) { }

	// RVA: 0x4A224F8 Offset: 0x4A224F8 VA: 0x4A224F8
	private void ClearQueueInfo() { }

	// RVA: 0x4A19968 Offset: 0x4A19968 VA: 0x4A19968
	private void InitCachedLockRegion() { }

	// RVA: 0x4A225F8 Offset: 0x4A225F8 VA: 0x4A225F8
	private void UpdateCachedLockRegion(string region) { }

	// RVA: 0x4A227A4 Offset: 0x4A227A4 VA: 0x4A227A4
	private void ProcessLoginError(HttpErrorCode errorCode, ELoginType loginType) { }

	// RVA: 0x4A242D8 Offset: 0x4A242D8 VA: 0x4A242D8
	private void ProcessAccountForbidden(BlacklistInfoRes blackList) { }

	// RVA: 0x4A24518 Offset: 0x4A24518 VA: 0x4A24518
	private void OnMiddleLoginRes(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4A25130 Offset: 0x4A25130 VA: 0x4A25130
	private void ReportLoginDnsFailure(UIModelLogin.LoginFailScene failScene, ulong accountId = 0, string region) { }

	// RVA: 0x4A245A0 Offset: 0x4A245A0 VA: 0x4A245A0
	private void ProcessMiddleLoginRes(HttpErrorCode errorCode, object res, uint login_by = 0) { }

	// RVA: 0x4A25688 Offset: 0x4A25688 VA: 0x4A25688
	private void SetVeteranState(POAALEBDLMC loginRes) { }

	// RVA: 0x4A25874 Offset: 0x4A25874 VA: 0x4A25874
	private void FlushPendingVeteranLocalNotificationReschedule() { }

	// RVA: 0x4A25944 Offset: 0x4A25944 VA: 0x4A25944
	private void SendLogBRTutorialABTest() { }

	// RVA: 0x4A25A48 Offset: 0x4A25A48 VA: 0x4A25A48
	public void SendLoginAppFlyerEvent(POAALEBDLMC loginRes) { }

	// RVA: 0x4A25E28 Offset: 0x4A25E28 VA: 0x4A25E28
	private void SendTrackableEventToAnalytics(string eventName, ulong accountID) { }

	// RVA: 0x4A2613C Offset: 0x4A2613C VA: 0x4A2613C
	private void ProcessLastLoginRes(HttpErrorCode errorCode, POAALEBDLMC loginRes, MajorLoginRes majorRes) { }

	// RVA: 0x4A28F48 Offset: 0x4A28F48 VA: 0x4A28F48
	public void ContinueToGoToLobbyAfterChooseAgeBR(AccountAntiAddictionInfo antiAddictionInfo) { }

	// RVA: -1 Offset: -1
	public static KeyValuePair<TKey, TValue> Pair<TKey, TValue>(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DFEEC Offset: 0x79DFEEC VA: 0x79DFEEC
	|-UIModelLogin.Pair<ResourceID, object>
	|
	|-RVA: 0x79DFF70 Offset: 0x79DFF70 VA: 0x79DFF70
	|-UIModelLogin.Pair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	// RVA: 0x4A2964C Offset: 0x4A2964C VA: 0x4A2964C
	private void PreloadConfigData() { }

	// RVA: 0x4A25504 Offset: 0x4A25504 VA: 0x4A25504
	private void AfterRequestMiddleLogin() { }

	// RVA: 0x4A27210 Offset: 0x4A27210 VA: 0x4A27210
	private void PrefetchLoginGetSplash(POAALEBDLMC loginRes) { }

	// RVA: 0x4A2AB18 Offset: 0x4A2AB18 VA: 0x4A2AB18
	private void OnGetLoginDesc(HttpErrorCode errorCode, object obj) { }

	// RVA: 0x4A2E6A4 Offset: 0x4A2E6A4 VA: 0x4A2E6A4
	public void GotoLobby() { }

	// RVA: 0x4A2E888 Offset: 0x4A2E888 VA: 0x4A2E888
	public void ReportIL2cppStartPos() { }

	[IteratorStateMachine]
	// RVA: 0x4A2E7D4 Offset: 0x4A2E7D4 VA: 0x4A2E7D4
	private IEnumerator GotoLobbyV2Coroutine() { }

	// RVA: 0x4A2E8E4 Offset: 0x4A2E8E4 VA: 0x4A2E8E4
	public static void PauseAsyncLoadingIfLowMachine() { }

	// RVA: 0x4A2E9F8 Offset: 0x4A2E9F8 VA: 0x4A2E9F8
	public void DelaySendBattleNotify() { }

	// RVA: 0x4A2EE64 Offset: 0x4A2EE64 VA: 0x4A2EE64
	private static void ResumeAsyncLoadingIfLowMachine() { }

	// RVA: 0x4A2EF78 Offset: 0x4A2EF78 VA: 0x4A2EF78
	private void StartDetachAndroidApp() { }

	// RVA: 0x4A2D9DC Offset: 0x4A2D9DC VA: 0x4A2D9DC
	private void ProcessReleaseVersion(List<ReleaseVersion> releaseVersions) { }

	[IDTag(0)]
	// RVA: 0x4A28568 Offset: 0x4A28568 VA: 0x4A28568
	private void RequestStaticDescOnLogin() { }

	[IDTag(1)]
	// RVA: 0x4A281E4 Offset: 0x4A281E4 VA: 0x4A281E4
	private void RequestStaticDescOnLogin(POAALEBDLMC loginRes, MajorLoginRes majorRes) { }

	// RVA: 0x4A2EFF4 Offset: 0x4A2EFF4 VA: 0x4A2EFF4
	public void RequestLobbyMessage() { }

	// RVA: 0x4A2F8D4 Offset: 0x4A2F8D4 VA: 0x4A2F8D4
	private void RequestLobbyMessageLater() { }

	// RVA: 0x4A30FCC Offset: 0x4A30FCC VA: 0x4A30FCC
	private void RequestLobbyMessageLater_iOS() { }

	// RVA: 0x4A31080 Offset: 0x4A31080 VA: 0x4A31080
	private void RequestLobbyMessageLater_Android() { }

	// RVA: 0x4A28878 Offset: 0x4A28878 VA: 0x4A28878
	private void ProcessSuccessfulLogin(POAALEBDLMC loginRes, MajorLoginRes majorRes) { }

	// RVA: 0x4A329F8 Offset: 0x4A329F8 VA: 0x4A329F8
	public void SecPlayerLogin(bool isReconnect = false) { }

	// RVA: 0x4A310DC Offset: 0x4A310DC VA: 0x4A310DC
	private void GenerateLibMapAndMem(POAALEBDLMC loginRes) { }

	// RVA: 0x4A326F0 Offset: 0x4A326F0 VA: 0x4A326F0
	private void SetOptionalWhiteListState(POAALEBDLMC loginRes) { }

	// RVA: 0x4A32BEC Offset: 0x4A32BEC VA: 0x4A32BEC
	private void GenerateLibMapAndMemThread(object loginResParam) { }

	// RVA: 0x4A32C74 Offset: 0x4A32C74 VA: 0x4A32C74
	private void WaitGenerateLibMapAndMemThread() { }

	// RVA: 0x4A32CF8 Offset: 0x4A32CF8 VA: 0x4A32CF8
	private void WaitResetScheduleNotifyThread() { }

	// RVA: 0x4A31438 Offset: 0x4A31438 VA: 0x4A31438
	private void ProcessIngameHUDSetting(POAALEBDLMC loginRes) { }

	// RVA: 0x4A31570 Offset: 0x4A31570 VA: 0x4A31570
	private void ProcessBugReport(POAALEBDLMC loginRes) { }

	// RVA: 0x4A27098 Offset: 0x4A27098 VA: 0x4A27098
	public void ProcessffantihackOpen(FFAntiConfigDesc mtpSwitchDesc) { }

	// RVA: 0x4A32D7C Offset: 0x4A32D7C VA: 0x4A32D7C
	public bool GetffantihackEnabled() { }

	// RVA: 0x4A32DD4 Offset: 0x4A32DD4 VA: 0x4A32DD4
	private bool GetEffectiveffantihackEnabled() { }

	// RVA: 0x4A253B8 Offset: 0x4A253B8 VA: 0x4A253B8
	public bool GetffantihackEnabledTempValue(FFAntiConfigDesc mtpSwitchDesc) { }

	// RVA: 0x4A2DE74 Offset: 0x4A2DE74 VA: 0x4A2DE74
	private void ProcessffantihackGGP(POAALEBDLMC loginRes) { }

	// RVA: 0x4A32E84 Offset: 0x4A32E84 VA: 0x4A32E84
	private void CleanFFAntiState(bool enable) { }

	// RVA: 0x4A32F6C Offset: 0x4A32F6C VA: 0x4A32F6C
	private void ResetScheduleNotificationsWork() { }

	// RVA: 0x4A31B40 Offset: 0x4A31B40 VA: 0x4A31B40
	private void ResetScheduleNotifications() { }

	// RVA: 0x4A32504 Offset: 0x4A32504 VA: 0x4A32504
	private void ProcessAH(POAALEBDLMC loginRes) { }

	// RVA: 0x4A31D54 Offset: 0x4A31D54 VA: 0x4A31D54
	private void ProcessModelInitAfterLogin(POAALEBDLMC loginRes, MajorLoginRes majorRes) { }

	// RVA: 0x4A2D030 Offset: 0x4A2D030 VA: 0x4A2D030
	private void ProcessVoiceEngine(POAALEBDLMC loginRes) { }

	// RVA: 0x4A32828 Offset: 0x4A32828 VA: 0x4A32828
	private void ProcessEighthLobbySetting(POAALEBDLMC loginRes) { }

	// RVA: 0x4A32900 Offset: 0x4A32900 VA: 0x4A32900
	private void ProcessSceneEditOfflineMode(POAALEBDLMC loginRes) { }

	// RVA: 0x4A32630 Offset: 0x4A32630 VA: 0x4A32630
	private void ProcessConnectTCPServer(POAALEBDLMC loginRes) { }

	// RVA: 0x4A33068 Offset: 0x4A33068 VA: 0x4A33068
	private void ConnectTCPServerThread(object loginResParam) { }

	// RVA: 0x4A331E0 Offset: 0x4A331E0 VA: 0x4A331E0
	private void GetMobileNumberBindInfo() { }

	// RVA: 0x4A327D4 Offset: 0x4A327D4 VA: 0x4A327D4
	private void CheckAstcAnd64bitSupport() { }

	// RVA: 0x4A1EF7C Offset: 0x4A1EF7C VA: 0x4A1EF7C
	private void CreateLoginReqInfoData(ref FJEGMJLAJOP req) { }

	// RVA: 0x4A336DC Offset: 0x4A336DC VA: 0x4A336DC
	public bool ShouldShowBindAccount() { }

	// RVA: 0x4A33784 Offset: 0x4A33784 VA: 0x4A33784
	public bool ShouldShowBindAccountForCompliance() { }

	// RVA: 0x4A3399C Offset: 0x4A3399C VA: 0x4A3399C
	public bool CheckBindAccountForComplianceNeedLoginShow() { }

	// RVA: 0x4A33BE4 Offset: 0x4A33BE4 VA: 0x4A33BE4
	public static bool CheckCanShowByIntervalDays(SwitchDesc desc, string playerPrefsKey) { }

	// RVA: 0x4A33EE4 Offset: 0x4A33EE4 VA: 0x4A33EE4
	public bool PlatformBtnNeedShowOutOfMoreButton(PlatformType platformType) { }

	// RVA: 0x4A33FA0 Offset: 0x4A33FA0 VA: 0x4A33FA0
	private bool _ShowPlatformLoginBtnDirectly(PlatformType platformType) { }

	// RVA: 0x4A34498 Offset: 0x4A34498 VA: 0x4A34498
	public void Bind(PlatformType platform) { }

	// RVA: 0x4A345E0 Offset: 0x4A345E0 VA: 0x4A345E0
	private void BindGarena(PlatformType platform) { }

	// RVA: 0x4A347A8 Offset: 0x4A347A8 VA: 0x4A347A8
	private void BindSecondaryPlatform(PlatformType platform) { }

	// RVA: 0x4A34B94 Offset: 0x4A34B94 VA: 0x4A34B94
	private string ProcessBindErrcode(ErrorCode errCode) { }

	// RVA: 0x4A34E28 Offset: 0x4A34E28 VA: 0x4A34E28
	private void PlatformLoginDone(PlatformType platformType, string userId, string accessToken) { }

	// RVA: 0x4A34FB4 Offset: 0x4A34FB4 VA: 0x4A34FB4
	public void RequestSecondaryBind(PlatformType newPlatform, string newOpenId, string newToken) { }

	// RVA: 0x4A35320 Offset: 0x4A35320 VA: 0x4A35320
	private void ShowAccountBindResult() { }

	// RVA: 0x4A35540 Offset: 0x4A35540 VA: 0x4A35540
	public void OnGuestMigrationResult(int result) { }

	// RVA: 0x4A355B4 Offset: 0x4A355B4 VA: 0x4A355B4
	private void LogGuestMigration() { }

	// RVA: 0x4A237CC Offset: 0x4A237CC VA: 0x4A237CC
	private void ProcesssLoginErrorBRCodeVersion(ELoginType loginType) { }

	// RVA: 0x4A23A30 Offset: 0x4A23A30 VA: 0x4A23A30
	private void ProcessHighReleaseVersionLogin(ELoginType loginType) { }

	// RVA: 0x4A23DD4 Offset: 0x4A23DD4 VA: 0x4A23DD4
	private void ShowFFIBlockedPopup(string text, EFFIBlockType blockType = 0) { }

	// RVA: 0x4A2D770 Offset: 0x4A2D770 VA: 0x4A2D770
	private void ProcessChatWebWhitelist(CSGetChatWebWhiteListRes desc) { }

	// RVA: 0x4A356D4 Offset: 0x4A356D4 VA: 0x4A356D4
	public bool ContainWhiteList(string msg) { }

	// RVA: 0x4A311F4 Offset: 0x4A311F4 VA: 0x4A311F4
	public void ProcessDebugUploadSwitch(bool open) { }

	// RVA: 0x4A35898 Offset: 0x4A35898 VA: 0x4A35898
	public void ChangeEnableDebugUploadSwitch(bool isOpen) { }

	// RVA: 0x4A30BEC Offset: 0x4A30BEC VA: 0x4A30BEC
	private void UploadLastLog() { }

	// RVA: 0x4A273E4 Offset: 0x4A273E4 VA: 0x4A273E4
	private void ProcessMtpChangeOnLogin(ref bool canGoToLobby) { }

	// RVA: 0x4A27780 Offset: 0x4A27780 VA: 0x4A27780
	private void ProcessAntiAddictionInfoOnLogin(POAALEBDLMC loginRes, MajorLoginRes majorRes, ref bool canGoToLobby) { }

	// RVA: 0x4A29168 Offset: 0x4A29168 VA: 0x4A29168
	private void ProcessAntiAddictionInfoAfterVerifyAge(AccountAntiAddictionInfo antiAddictionInfo, ref bool canGoToLobby) { }

	// RVA: 0x4A35940 Offset: 0x4A35940 VA: 0x4A35940
	private void BuildAntiAddictionHistoryInfo(POAALEBDLMC loginRes) { }

	// RVA: 0x4A2807C Offset: 0x4A2807C VA: 0x4A2807C
	private void ClearAppealCache(ulong accountId) { }

	// RVA: 0x4A309E8 Offset: 0x4A309E8 VA: 0x4A309E8
	private void RequestKocInfo(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4A35DA4 Offset: 0x4A35DA4 VA: 0x4A35DA4
	public UserPrivacyManager.GoogleConsentMode.UserApplicability GetDMASwitch() { }

	// RVA: 0x4A36004 Offset: 0x4A36004 VA: 0x4A36004
	public DMAPolicyLinkData GetDMAPolicyLinkData() { }

	// RVA: 0x4A36540 Offset: 0x4A36540 VA: 0x4A36540
	public void StartGetEVData() { }

	// RVA: 0x4A36724 Offset: 0x4A36724 VA: 0x4A36724
	private void CalculateEVDataWork(string screenKey) { }

	// RVA: 0x4A334F8 Offset: 0x4A334F8 VA: 0x4A334F8
	private byte[] WaitAndGetCachedEVData(string screenKey) { }

	// RVA: 0x4A2532C Offset: 0x4A2532C VA: 0x4A2532C
	private void ReleaseCachedEVData() { }

	// RVA: 0x4A3332C Offset: 0x4A3332C VA: 0x4A3332C
	private uint GetOrCreateGinRandom() { }

	// RVA: 0x4A3342C Offset: 0x4A3342C VA: 0x4A3342C
	private string GetEVDataScreenKey(uint ginRandom, uint screenWidth, uint screenHight) { }

	// RVA: 0x4A36894 Offset: 0x4A36894 VA: 0x4A36894
	public void RequestAccountBriefInfoBeforeLogin() { }

	// RVA: 0x4A36AC0 Offset: 0x4A36AC0 VA: 0x4A36AC0
	public void RequestSetNewbieVeteranChoose(ulong accountId, EAccount.NewbieChoice choice) { }

	// RVA: 0x4A36D84 Offset: 0x4A36D84 VA: 0x4A36D84
	public bool GetFriendStatesSwitch(uint gameMode) { }

	// RVA: 0x4A36E6C Offset: 0x4A36E6C VA: 0x4A36E6C
	public bool GetReserveButtonSwitch(uint gameMode) { }

	// RVA: 0x4A36F5C Offset: 0x4A36F5C VA: 0x4A36F5C
	public UIDMAInquiryWndController.WndInfo ConstructDMAInquiryWndInfo(Action callback) { }

	// RVA: 0x4A37104 Offset: 0x4A37104 VA: 0x4A37104
	public CSChooseNewbieChoiceRes CreateChooseNewbieChoiceResByRegister(PlatformRegisterRes registerRes) { }

	// RVA: 0x4A2CD14 Offset: 0x4A2CD14 VA: 0x4A2CD14
	public void RequestLoginGetAccountInfo() { }

	// RVA: 0x4A371DC Offset: 0x4A371DC VA: 0x4A371DC
	public void OnSwapCompleteLogin(AccountPlatform accountPlatform) { }

	// RVA: 0x4A35B74 Offset: 0x4A35B74 VA: 0x4A35B74
	public bool CheckBRAgeVerifyAntiAddictionBR(bool forceDisplay = false, bool isBeforeLogin = false, bool playerRefresh = false, bool reauth = false, bool isOnlyGetVerificationInfo = false) { }

	// RVA: 0x4A37578 Offset: 0x4A37578 VA: 0x4A37578
	private bool RequestBRPlatformAgeVerify(bool forceDisplay, bool isBeforeLogin, bool playerRefresh, bool reauth, bool isOnlyGetVerificationInfo, bool hasCallerFallback, uint retryCount = 0) { }

	// RVA: 0x4A37F28 Offset: 0x4A37F28 VA: 0x4A37F28
	private void OnBRGoogleUserIdentification(SdkUserIdentification.GoogleUserIdentificationInfo info, bool forceDisplay, bool isBeforeLogin, bool playerRefresh, bool reauth, bool isOnlyGetVerificationInfo, uint retryCount) { }

	// RVA: 0x4A38748 Offset: 0x4A38748 VA: 0x4A38748
	private void OnBRAppleUserIdentification(SdkUserIdentification.AppleUserIdentificationInfo info, bool forceDisplay, bool isBeforeLogin, bool playerRefresh, bool reauth, bool isOnlyGetVerificationInfo, uint retryCount) { }

	// RVA: 0x4A385B4 Offset: 0x4A385B4 VA: 0x4A385B4
	private void UpdateBRAgeAuthInfoFromPlatformVerification(SdkUserIdentification.VerificationInfo verificationInfo, bool isBeforeLogin, bool playerRefresh, bool isOnlyGetVerificationInfo, bool reauth, uint retryCount) { }

	// RVA: 0x4A381B8 Offset: 0x4A381B8 VA: 0x4A381B8
	private bool HandleBRPlatformAgeVerifyFailed(bool forceDisplay, bool isBeforeLogin, bool playerRefresh, bool reauth, bool isOnlyGetVerificationInfo, uint retryCount, bool canRetry, bool hasCallerFallback) { }

	// RVA: 0x4A37898 Offset: 0x4A37898 VA: 0x4A37898
	public bool CheckMsdkRegFormAntiAddictionBR(bool forceDisplay = false, bool isBeforeLogin = false, bool playerRefresh = false, bool reauth = false) { }

	// RVA: 0x4A38CB8 Offset: 0x4A38CB8 VA: 0x4A38CB8
	private bool OpenMsdkRegistrationForm(string regionName, string locale, bool forceDisplay) { }

	// RVA: 0x4A38F9C Offset: 0x4A38F9C VA: 0x4A38F9C
	public void RequestVerificationInfoInSettingIfVerifying(bool forceTRRequest = false) { }

	// RVA: 0x4A394A0 Offset: 0x4A394A0 VA: 0x4A394A0
	private void RequestBRVerificationInfoInSettingIfVerifying(UIModelAntiAddiction modelAntiAddiction) { }

	// RVA: 0x4A39B44 Offset: 0x4A39B44 VA: 0x4A39B44
	public void NotifyBRSettingVerificationInfoReady() { }

	// RVA: 0x4A38998 Offset: 0x4A38998 VA: 0x4A38998
	public void NotifyBRAgeVerifyStepFinished() { }

	// RVA: 0x4A39BF0 Offset: 0x4A39BF0 VA: 0x4A39BF0
	public void RecordTRSettingVerificationInfoResponseTime() { }

	// RVA: 0x4A39CA8 Offset: 0x4A39CA8 VA: 0x4A39CA8
	public bool IsSettingVerificationInfoRequestPending() { }

	// RVA: 0x4A39D08 Offset: 0x4A39D08 VA: 0x4A39D08
	public bool HasValidSettingVerificationInfo() { }

	// RVA: 0x4A398B8 Offset: 0x4A398B8 VA: 0x4A398B8
	public bool IsSettingVerificationInfoRequestVersionCurrent(uint requestVersion) { }

	// RVA: 0x4A39D68 Offset: 0x4A39D68 VA: 0x4A39D68
	public uint GetSettingVerificationInfoRequestContextVersion() { }

	// RVA: 0x4A39DC0 Offset: 0x4A39DC0 VA: 0x4A39DC0
	public bool IsSettingVerificationInfoRequestContextCurrent(uint requestContextVersion) { }

	// RVA: 0x4A39940 Offset: 0x4A39940 VA: 0x4A39940
	public bool IsSettingVerificationInfoRequestModeCurrent() { }

	// RVA: 0x4A396F0 Offset: 0x4A396F0 VA: 0x4A396F0
	public void CompleteSettingVerificationInfoRequest(bool succeeded, uint settingVerificationInfoRequestVersion = 0) { }

	// RVA: 0x4A399F8 Offset: 0x4A399F8 VA: 0x4A399F8
	private void StartSettingVerificationInfoRequestTimeout(uint requestVersion) { }

	// RVA: 0x4A22084 Offset: 0x4A22084 VA: 0x4A22084
	private void ResetSettingVerificationInfoRequest(bool notifyDataChanged) { }

	[IDTag(1)]
	// RVA: 0x4A39E3C Offset: 0x4A39E3C VA: 0x4A39E3C
	public void CancelSettingVerificationInfoRequest() { }

	[IDTag(0)]
	// RVA: 0x4A37498 Offset: 0x4A37498 VA: 0x4A37498
	private void CancelSettingVerificationInfoRequest(bool notifyDataChanged) { }

	// RVA: 0x4A38C04 Offset: 0x4A38C04 VA: 0x4A38C04
	public bool WaitForMsdkRegForm(string region) { }

	// RVA: 0x4A38A3C Offset: 0x4A38A3C VA: 0x4A38A3C
	public bool IsInListOfRegions(string region, string list) { }

	[IDTag(1)]
	// RVA: 0x4A22028 Offset: 0x4A22028 VA: 0x4A22028
	public void UnRegisterRegFormObserverBR() { }

	[IDTag(0)]
	// RVA: 0x4A39EB0 Offset: 0x4A39EB0 VA: 0x4A39EB0
	public void UnRegisterRegFormObserverBR(RegFormObserverBR observer) { }

	// RVA: 0x4A39F4C Offset: 0x4A39F4C VA: 0x4A39F4C
	public bool IsRegFormObserverCurrent(RegFormObserverBR observer) { }

	// RVA: 0x4A39FD0 Offset: 0x4A39FD0 VA: 0x4A39FD0
	public void ShowWebViewErrorQuitPopup() { }

	// RVA: 0x4A3A380 Offset: 0x4A3A380 VA: 0x4A3A380
	private void Create2DLobby() { }

	// RVA: 0x4A3A510 Offset: 0x4A3A510 VA: 0x4A3A510
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x4A3A7E8 Offset: 0x4A3A7E8 VA: 0x4A3A7E8
	private void <ProcessPGSRecallAfterGarenaLogin>b__181_0(string msg) { }

	[CompilerGenerated]
	// RVA: 0x4A3A9E0 Offset: 0x4A3A9E0 VA: 0x4A3A9E0
	private void <ProcessPGSRecallAfterGarenaLogin>b__181_1(string str) { }

	[CompilerGenerated]
	// RVA: 0x4A3AB84 Offset: 0x4A3AB84 VA: 0x4A3AB84
	private void <CheckPGSTokenSyncState>b__183_0(string msg) { }

	[CompilerGenerated]
	// RVA: 0x4A3AD68 Offset: 0x4A3AD68 VA: 0x4A3AD68
	private void <ProcessPGSRecallBeforeGarenaLogin>b__184_0(string msg) { }

	[CompilerGenerated]
	// RVA: 0x4A3B0B0 Offset: 0x4A3B0B0 VA: 0x4A3B0B0
	private void <ProcessPGSRecallBeforeGarenaLogin>b__184_1(string msg) { }

	[CompilerGenerated]
	// RVA: 0x4A3B41C Offset: 0x4A3B41C VA: 0x4A3B41C
	private void <ProcessLastLoginRes>b__232_0() { }

	[CompilerGenerated]
	// RVA: 0x4A3B420 Offset: 0x4A3B420 VA: 0x4A3B420
	private void <OnGetLoginDesc>b__241_0() { }

	[CompilerGenerated]
	// RVA: 0x4A3B424 Offset: 0x4A3B424 VA: 0x4A3B424
	private void <BindGarena>b__292_0(BindSessionResp rsp) { }

	[CompilerGenerated]
	// RVA: 0x4A3B444 Offset: 0x4A3B444 VA: 0x4A3B444
	private void <BindGarena>b__292_1(BindSessionResp rsp) { }

	[CompilerGenerated]
	// RVA: 0x4A3B78C Offset: 0x4A3B78C VA: 0x4A3B78C
	private void <BindSecondaryPlatform>b__293_0(BindSessionResp rsp) { }

	[CompilerGenerated]
	// RVA: 0x4A3BB94 Offset: 0x4A3BB94 VA: 0x4A3BB94
	private void <RequestKocInfo>b__318_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4A3BC9C Offset: 0x4A3BC9C VA: 0x4A3BC9C
	private void <RequestAccountBriefInfoBeforeLogin>b__327_0(HttpErrorCode errorCode, object obj) { }

	[CompilerGenerated]
	// RVA: 0x4A3BFDC Offset: 0x4A3BFDC VA: 0x4A3BFDC
	private void <OnSwapCompleteLogin>b__335_0(LoginResp resp) { }

	// RVA: 0x4A3C1FC Offset: 0x4A3C1FC VA: 0x4A3C1FC
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4A3C204 Offset: 0x4A3C204 VA: 0x4A3C204
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EPGSTokenSyncStates // TypeDefIndex: 26442
{

	// Fields
	public int value__; // 0x0
	public const UIModelLogin.EPGSTokenSyncStates Unauthorized = 0;
	public const UIModelLogin.EPGSTokenSyncStates AuthorizedButNotSync = 1;
	public const UIModelLogin.EPGSTokenSyncStates AuthorizedAndSync = 2;
	public const UIModelLogin.EPGSTokenSyncStates Max = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ServerStatusInfo // TypeDefIndex: 26443
{

	// Fields
	public uint code; // 0x10
	public string billboard_msg; // 0x18

	// Methods

	// RVA: 0x4A3C7F4 Offset: 0x4A3C7F4 VA: 0x4A3C7F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ELogoutType // TypeDefIndex: 26444
{

	// Fields
	public int value__; // 0x0
	public const UIModelLogin.ELogoutType Manually = 0;
	public const UIModelLogin.ELogoutType Exception = 1;
	public const UIModelLogin.ELogoutType LogOutAll = 2;
	public const UIModelLogin.ELogoutType Bind = 3;
	public const UIModelLogin.ELogoutType KickOut = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum LoginFailScene // TypeDefIndex: 26445
{

	// Fields
	public int value__; // 0x0
	public const UIModelLogin.LoginFailScene CenterServer = 1;
	public const UIModelLogin.LoginFailScene Auth = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum LoginFailReason // TypeDefIndex: 26446
{

	// Fields
	public int value__; // 0x0
	public const UIModelLogin.LoginFailReason CannotResolveDestinationHost = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum BRPlatformVerifyFailStrategy // TypeDefIndex: 26447
{

	// Fields
	public int value__; // 0x0
	public const UIModelLogin.BRPlatformVerifyFailStrategy None = 0;
	public const UIModelLogin.BRPlatformVerifyFailStrategy Allow = 1;
	public const UIModelLogin.BRPlatformVerifyFailStrategy Reject = 2;
	public const UIModelLogin.BRPlatformVerifyFailStrategy OpenForm = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26448
{

	// Fields
	public static readonly UIModelLogin.<>c <>9; // 0x0
	public static Action<HttpErrorCode, object> <>9__141_0; // 0x8
	public static SDKLogin.SAFGuestCb <>9__151_0; // 0x10
	public static Action<HttpErrorCode, object> <>9__203_0; // 0x18
	public static Action <>9__213_0; // 0x20
	public static Predicate<AbTestChoice> <>9__232_1; // 0x28
	public static Action<MSDKResult, SDKOTP.MobileNumberBindInfo> <>9__282_0; // 0x30
	public static Predicate<CSVBaseData> <>9__290_0; // 0x38
	public static Predicate<CSVBaseData> <>9__290_1; // 0x40
	public static Action <>9__304_0; // 0x48
	public static Action <>9__312_0; // 0x50
	public static Predicate<DMAPolicyLinkData> <>9__320_1; // 0x58
	public static Action <>9__350_0; // 0x60
	public static Action <>9__373_0; // 0x68

	// Methods

	// RVA: 0x4A3C7FC Offset: 0x4A3C7FC VA: 0x4A3C7FC
	private static void .cctor() { }

	// RVA: 0x4A3C860 Offset: 0x4A3C860 VA: 0x4A3C860
	public void .ctor() { }

	// RVA: 0x4A3C868 Offset: 0x4A3C868 VA: 0x4A3C868
	internal void <RequestServerStatus>b__141_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4A3CB54 Offset: 0x4A3CB54 VA: 0x4A3CB54
	internal void <ProcessAutosaveGuest>b__151_0(SDKLogin.SAFGuestResult safResult) { }

	// RVA: 0x4A3CE14 Offset: 0x4A3CE14 VA: 0x4A3CE14
	internal void <RequestGenerateNickname>b__203_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4A3CF28 Offset: 0x4A3CF28 VA: 0x4A3CF28
	internal void <PopupWrongVersionMessage>b__213_0() { }

	// RVA: 0x4A3CF98 Offset: 0x4A3CF98 VA: 0x4A3CF98
	internal bool <ProcessLastLoginRes>b__232_1(AbTestChoice newChoice) { }

	// RVA: 0x4A3CFB8 Offset: 0x4A3CFB8 VA: 0x4A3CFB8
	internal void <GetMobileNumberBindInfo>b__282_0(MSDKResult res, SDKOTP.MobileNumberBindInfo info) { }

	// RVA: 0x4A3D064 Offset: 0x4A3D064 VA: 0x4A3D064
	internal bool <_ShowPlatformLoginBtnDirectly>b__290_0(CSVBaseData x) { }

	// RVA: 0x4A3D12C Offset: 0x4A3D12C VA: 0x4A3D12C
	internal bool <_ShowPlatformLoginBtnDirectly>b__290_1(CSVBaseData x) { }

	// RVA: 0x4A3D1D8 Offset: 0x4A3D1D8 VA: 0x4A3D1D8
	internal void <ProcessHighReleaseVersionLogin>b__304_0() { }

	// RVA: 0x4A3D248 Offset: 0x4A3D248 VA: 0x4A3D248
	internal void <ProcessMtpChangeOnLogin>b__312_0() { }

	// RVA: 0x4A3D2B8 Offset: 0x4A3D2B8 VA: 0x4A3D2B8
	internal bool <GetDMAPolicyLinkData>b__320_1(DMAPolicyLinkData x) { }

	// RVA: 0x4A3D310 Offset: 0x4A3D310 VA: 0x4A3D310
	internal void <CheckMsdkRegFormAntiAddictionBR>b__350_0() { }

	// RVA: 0x4A3D404 Offset: 0x4A3D404 VA: 0x4A3D404
	internal void <ShowWebViewErrorQuitPopup>b__373_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass155_0 // TypeDefIndex: 26449
{

	// Fields
	public UIPopupMessageBoxController messageBox; // 0x10

	// Methods

	// RVA: 0x4A3D4C0 Offset: 0x4A3D4C0 VA: 0x4A3D4C0
	public void .ctor() { }

	// RVA: 0x4A3D4C8 Offset: 0x4A3D4C8 VA: 0x4A3D4C8
	internal void <_OnLoginSDK_Garena_Failure>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass156_0 // TypeDefIndex: 26450
{

	// Fields
	public UIModelLogin <>4__this; // 0x10
	public LoginResp resp; // 0x18

	// Methods

	// RVA: 0x4A3D688 Offset: 0x4A3D688 VA: 0x4A3D688
	public void .ctor() { }

	// RVA: 0x4A3D690 Offset: 0x4A3D690 VA: 0x4A3D690
	internal void <OnLoginSDK_Garena_Failure>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass186_0 // TypeDefIndex: 26451
{

	// Fields
	public UIModelLogin <>4__this; // 0x10
	public string msg; // 0x18

	// Methods

	// RVA: 0x4A3D6BC Offset: 0x4A3D6BC VA: 0x4A3D6BC
	public void .ctor() { }

	// RVA: 0x4A3D6C4 Offset: 0x4A3D6C4 VA: 0x4A3D6C4
	internal void <OnPGSRecallReadFailure>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass198_0 // TypeDefIndex: 26452
{

	// Fields
	public UIModelLogin <>4__this; // 0x10
	public string region; // 0x18

	// Methods

	// RVA: 0x4A3D6E8 Offset: 0x4A3D6E8 VA: 0x4A3D6E8
	public void .ctor() { }

	// RVA: 0x4A3D6F0 Offset: 0x4A3D6F0 VA: 0x4A3D6F0
	internal void <RequestRegionChoose>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass199_0 // TypeDefIndex: 26453
{

	// Fields
	public bool isBind; // 0x10

	// Methods

	// RVA: 0x4A3DAE4 Offset: 0x4A3DAE4 VA: 0x4A3DAE4
	public void .ctor() { }

	// RVA: 0x4A3DAEC Offset: 0x4A3DAEC VA: 0x4A3DAEC
	internal void <RequestGetPlatformProfile>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass204_0 // TypeDefIndex: 26454
{

	// Fields
	public UIModelLogin <>4__this; // 0x10
	public uint avatar_id; // 0x18

	// Methods

	// RVA: 0x4A3DBE8 Offset: 0x4A3DBE8 VA: 0x4A3DBE8
	public void .ctor() { }

	// RVA: 0x4A3DBF0 Offset: 0x4A3DBF0 VA: 0x4A3DBF0
	internal void <RequestPlatformRegister>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass206_0 // TypeDefIndex: 26455
{

	// Fields
	public PlatformType newPlatform; // 0x10
	public UIModelLogin <>4__this; // 0x18

	// Methods

	// RVA: 0x4A3E864 Offset: 0x4A3E864 VA: 0x4A3E864
	public void .ctor() { }

	// RVA: 0x4A3E86C Offset: 0x4A3E86C VA: 0x4A3E86C
	internal void <RequestBind>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass208_0 // TypeDefIndex: 26456
{

	// Fields
	public UIModelLogin <>4__this; // 0x10
	public bool logoutSdk; // 0x18
	public UIModelLogin.ELogoutType type; // 0x1C
	public Action onLoginSceneLoaded; // 0x20
	public Action onFail; // 0x28

	// Methods

	// RVA: 0x4A3ED34 Offset: 0x4A3ED34 VA: 0x4A3ED34
	public void .ctor() { }

	// RVA: 0x4A3ED3C Offset: 0x4A3ED3C VA: 0x4A3ED3C
	internal void <RequestLogout>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass225_0 // TypeDefIndex: 26457
{

	// Fields
	public UIModelLogin <>4__this; // 0x10
	public MajorLoginRes majorRes; // 0x18

	// Methods

	// RVA: 0x4A3F1A0 Offset: 0x4A3F1A0 VA: 0x4A3F1A0
	public void .ctor() { }

	// RVA: 0x4A3F1A8 Offset: 0x4A3F1A8 VA: 0x4A3F1A8
	internal void <ProcessMiddleLoginRes>b__0(HttpErrorCode errorCode1, object loginDataRes) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass251_0 // TypeDefIndex: 26458
{

	// Fields
	public UIModelLogin <>4__this; // 0x10
	public POAALEBDLMC loginRes; // 0x18

	// Methods

	// RVA: 0x4A3F254 Offset: 0x4A3F254 VA: 0x4A3F254
	public void .ctor() { }

	// RVA: 0x4A3F25C Offset: 0x4A3F25C VA: 0x4A3F25C
	internal void <RequestStaticDescOnLogin>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass296_0 // TypeDefIndex: 26459
{

	// Fields
	public UIModelLogin <>4__this; // 0x10
	public PlatformType newPlatform; // 0x18
	public Action<SDKBind.PlatformBindingInfo> <>9__1; // 0x20

	// Methods

	// RVA: 0x4A3F280 Offset: 0x4A3F280 VA: 0x4A3F280
	public void .ctor() { }

	// RVA: 0x4A3F288 Offset: 0x4A3F288 VA: 0x4A3F288
	internal void <RequestSecondaryBind>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4A3F9E0 Offset: 0x4A3F9E0 VA: 0x4A3F9E0
	internal void <RequestSecondaryBind>b__1(SDKBind.PlatformBindingInfo rsp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass305_0 // TypeDefIndex: 26460
{

	// Fields
	public EFFIBlockType blockType; // 0x10
	public UISecondConfirmBigController confirmWnd; // 0x18

	// Methods

	// RVA: 0x4A3FAE0 Offset: 0x4A3FAE0 VA: 0x4A3FAE0
	public void .ctor() { }

	// RVA: 0x4A3FAE8 Offset: 0x4A3FAE8 VA: 0x4A3FAE8
	internal void <ShowFFIBlockedPopup>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass305_1 // TypeDefIndex: 26461
{

	// Fields
	public string customerLink; // 0x10
	public string storeLink; // 0x18
	public UIModelLogin.<>c__DisplayClass305_0 CS$<>8__locals1; // 0x20

	// Methods

	// RVA: 0x4A3FC88 Offset: 0x4A3FC88 VA: 0x4A3FC88
	public void .ctor() { }

	// RVA: 0x4A3FC90 Offset: 0x4A3FC90 VA: 0x4A3FC90
	internal void <ShowFFIBlockedPopup>b__1() { }

	// RVA: 0x4A3FDE4 Offset: 0x4A3FDE4 VA: 0x4A3FDE4
	internal void <ShowFFIBlockedPopup>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass313_0 // TypeDefIndex: 26462
{

	// Fields
	public UIModelAntiAddiction modelAntiAddiction; // 0x10

	// Methods

	// RVA: 0x4A3FF80 Offset: 0x4A3FF80 VA: 0x4A3FF80
	public void .ctor() { }

	// RVA: 0x4A3FF88 Offset: 0x4A3FF88 VA: 0x4A3FF88
	internal void <ProcessAntiAddictionInfoOnLogin>b__0() { }

	// RVA: 0x4A4002C Offset: 0x4A4002C VA: 0x4A4002C
	internal void <ProcessAntiAddictionInfoOnLogin>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass314_0 // TypeDefIndex: 26463
{

	// Fields
	public UIModelAntiAddiction modelAntiAddiction; // 0x10

	// Methods

	// RVA: 0x4A400D0 Offset: 0x4A400D0 VA: 0x4A400D0
	public void .ctor() { }

	// RVA: 0x4A400D8 Offset: 0x4A400D8 VA: 0x4A400D8
	internal void <ProcessAntiAddictionInfoAfterVerifyAge>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass320_0 // TypeDefIndex: 26464
{

	// Fields
	public string lang; // 0x10

	// Methods

	// RVA: 0x4A4017C Offset: 0x4A4017C VA: 0x4A4017C
	public void .ctor() { }

	// RVA: 0x4A40184 Offset: 0x4A40184 VA: 0x4A40184
	internal bool <GetDMAPolicyLinkData>b__0(DMAPolicyLinkData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass321_0 // TypeDefIndex: 26465
{

	// Fields
	public UIModelLogin <>4__this; // 0x10
	public string screenKey; // 0x18

	// Methods

	// RVA: 0x4A401A8 Offset: 0x4A401A8 VA: 0x4A401A8
	public void .ctor() { }

	// RVA: 0x4A401B0 Offset: 0x4A401B0 VA: 0x4A401B0
	internal void <StartGetEVData>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass328_0 // TypeDefIndex: 26466
{

	// Fields
	public UIModelLogin <>4__this; // 0x10
	public EAccount.NewbieChoice choice; // 0x18
	public ulong accountId; // 0x20

	// Methods

	// RVA: 0x4A401D4 Offset: 0x4A401D4 VA: 0x4A401D4
	public void .ctor() { }

	// RVA: 0x4A401DC Offset: 0x4A401DC VA: 0x4A401DC
	internal void <RequestSetNewbieVeteranChoose>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass331_0 // TypeDefIndex: 26467
{

	// Fields
	public UIModelLogin <>4__this; // 0x10
	public Action callback; // 0x18

	// Methods

	// RVA: 0x4A4033C Offset: 0x4A4033C VA: 0x4A4033C
	public void .ctor() { }

	// RVA: 0x4A40344 Offset: 0x4A40344 VA: 0x4A40344
	internal void <ConstructDMAInquiryWndInfo>b__0() { }

	// RVA: 0x4A403AC Offset: 0x4A403AC VA: 0x4A403AC
	internal void <ConstructDMAInquiryWndInfo>b__1(bool consentForAnalytics, bool consentForAds) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass334_0 // TypeDefIndex: 26468
{

	// Fields
	public UIModelLogin <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4A4043C Offset: 0x4A4043C VA: 0x4A4043C
	public void .ctor() { }

	// RVA: 0x4A40444 Offset: 0x4A40444 VA: 0x4A40444
	internal void <RequestLoginGetAccountInfo>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass345_0 // TypeDefIndex: 26469
{

	// Fields
	public UIModelLogin <>4__this; // 0x10
	public bool forceDisplay; // 0x18
	public bool isBeforeLogin; // 0x19
	public bool playerRefresh; // 0x1A
	public bool reauth; // 0x1B
	public bool isOnlyGetVerificationInfo; // 0x1C
	public uint retryCount; // 0x20

	// Methods

	// RVA: 0x4A406B0 Offset: 0x4A406B0 VA: 0x4A406B0
	public void .ctor() { }

	// RVA: 0x4A406B8 Offset: 0x4A406B8 VA: 0x4A406B8
	internal void <RequestBRPlatformAgeVerify>b__0(SdkUserIdentification.GoogleUserIdentificationInfo info) { }

	// RVA: 0x4A40700 Offset: 0x4A40700 VA: 0x4A40700
	internal void <RequestBRPlatformAgeVerify>b__1(SdkUserIdentification.AppleUserIdentificationInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass364_0 // TypeDefIndex: 26470
{

	// Fields
	public UIModelLogin <>4__this; // 0x10
	public uint requestVersion; // 0x18

	// Methods

	// RVA: 0x4A40748 Offset: 0x4A40748 VA: 0x4A40748
	public void .ctor() { }

	// RVA: 0x4A40750 Offset: 0x4A40750 VA: 0x4A40750
	internal void <StartSettingVerificationInfoRequestTimeout>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass369_0 // TypeDefIndex: 26471
{

	// Fields
	public string region; // 0x10

	// Methods

	// RVA: 0x4A408A0 Offset: 0x4A408A0 VA: 0x4A408A0
	public void .ctor() { }

	// RVA: 0x4A408A8 Offset: 0x4A408A8 VA: 0x4A408A8
	internal bool <IsInListOfRegions>b__0(string r) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <GotoLobbyV2Coroutine>d__244 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 26472
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIModelLogin <>4__this; // 0x20
	private string <httpLoginGetSplash>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4A408C8 Offset: 0x4A408C8 VA: 0x4A408C8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4A408F4 Offset: 0x4A408F4 VA: 0x4A408F4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4A408F8 Offset: 0x4A408F8 VA: 0x4A408F8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4A410C4 Offset: 0x4A410C4 VA: 0x4A410C4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4A410CC Offset: 0x4A410CC VA: 0x4A410CC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4A4110C Offset: 0x4A4110C VA: 0x4A4110C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
