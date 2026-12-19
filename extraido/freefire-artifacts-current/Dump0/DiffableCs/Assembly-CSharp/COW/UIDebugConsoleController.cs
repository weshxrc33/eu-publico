// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIDebugConsoleController : UIPopupWindowController // TypeDefIndex: 16435
{

	// Fields
	private UIDebugConsoleView m_View; // 0xF0
	private bool m_DebugInfoState; // 0xF8
	public static bool s_InitNotchDebugButton; // 0x0
	public static bool s_ToggleSnowMode; // 0x1
	private static GameObject m_loadPrefabGo; // 0x8
	private static List<UIMaleAvatar> m_teammateFemaleList; // 0x10
	private static List<UIMaleAvatar> m_teammateMaleList; // 0x18
	public static bool IsDebugMessage; // 0x20
	private const string Cmd_Offline = "Offline";
	private const string Cmd_DebugLogin = "DebugLogin";
	private const string Cmd_PCSelectServer = "PCSelectServer";
	private const string Cmd_SoloTestBattleA = "SoloTestBattleA";
	private const string Cmd_SoloTestBattleB = "SoloTestBattleB";
	private const string Cmd_SoloTestBattleC = "SoloTestBattleC";
	private const string Cmd_SoloTestBattleNEO = "SoloTestBattleNEO";
	private const string Cmd_SoloTestBattleNEOMAX = "SoloTestBattleNeoMax";
	private const string Cmd_SoloOfflineBattle = "SoloOfflineGame";
	private const string Cmd_MSAA_OFF = "MSAAOff";
	private const string Cmd_MSAA_2X = "MSAA2X";
	private const string Cmd_MSAA_4X = "MSAA4X";
	private const string Cmd_SwitchVFXTestCase = "SwitchVFXTestCase";
	private const string Cmd_SparkPet = "SparkPet";
	private const string Cmd_ColliderDebug = "Collider Debug";
	private const string Cmd_MultiParadise = "MultiParadise";
	private const string Cmd_MultiAzores = "MultiAzores";
	private const string Cmd_Wating = "Wating";
	private const string Cmd_SetNickName = "NickName";
	private const string Cmd_MultiGame = "MultiGame";
	private const string Cmd_JoinAsFriendOB = "JoinAsFriendOB";
	private const string Cmd_ShowJira = "ShowJira";
	private const string Cmd_ShowLobbyWeather = "ShowLobbyWeather";
	private const string Cmd_SingleGame = "SingleGame";
	private const string Cmd_SingleGamePopup = "SingleGamePopup";
	private const string Cmd_TestParadiseLabelBase = "TestParadiseLabelBase";
	private const string Cmd_TestParadiseLabelExchangeA = "TestParadiseLabelExchangeA";
	private const string Cmd_TestParadiseLabelExchangeB = "TestParadiseLabelExchangeB";
	private const string Cmd_CustomSingleGame = "CustomSingleGame";
	private const string Cmd_Room = "Room";
	private const string Cmd_AIObserver = "AIObserver";
	private const string Cmd_SetAITrainingGS = "SetAITrainingGS";
	private const string Cmd_TutorialGame = "TutorialGame";
	private const string Cmd_Cloth = "Cloth";
	private const string Cmd_LDWhiteBox = "LDWhiteBox";
	private const string Cmd_SetGS = "SetGS";
	private const string Cmd_SetOnlineGS = "SetOnlineGS";
	private const string Cmd_SetGatewayGS = "SetGatewayGS";
	private const string Cmd_SetDebugSamoAI = "SetSamoAI";
	private const string Cmd_DebugSetPrimeTestData = "PrimeActivityTest";
	private const string Cmd_GyroSettings = "GyroSettings";
	private const string cmd_OptionSimulate = "OptionSimulate";
	private const string Cmd_HDAnimationOB54Simulate = "HDAnimOB54";
	private const string Cmd_TestMode = "SetTestMode";
	private const string Cmd_Notch = "Notch";
	private const string Cmd_ChangeServer = "ChangeServer";
	private const string Cmd_LobbyBGSwitch = "LobbyBGSwitch";
	private const string Cmd_BountyWaiting = "BountyWaiting";
	private const string Cmd_Monopoly = "Monopoly";
	private const string Cmd_ChangeLanguage = "ChangeLanguage";
	private const string Cmd_ShowTestBtn = "ShowTestBtn";
	private const string Cmd_ShowPreviewToolBtn = "ShowPreviewToolBtn";
	private const string Cmd_ShowLabelParam = "ShowLabelParam";
	private const string Cmd_LocStyleSwitch = "LocStyleSwitch";
	private const string Cmd_WereWholves = "WereWholves";
	private const string Cmd_SingleWereWholves = "SingleWereWholves";
	private const string Cmd_CupMatchFaction = "CupMatchFaction";
	private const string Cmd_CupMatchCourse = "CupMatchCourse";
	private const string Cmd_CupMatchChampion = "CupMatchChampion";
	private const string Cmd_CupMatchReward = "CupMatchReward";
	private const string Cmd_CallsignRankUpRemain = "CallsignRankUpRemain";
	private const string Cmd_CallsignRankUpReached = "CallsignRankUpReached";
	private const string Cmd_Navigate = "Navigate";
	private const string Cmd_PlayerprefDeleteAll = "PlayerprefDeleteAll";
	private const string Cmd_PrintCompatibleInfo = "PrintCompatibleInfo";
	private const string Cmd_EnableDebugUpload = "EnableDebugUpload";
	private const string CMD_BetterListUsePool = "BetterListUsePool";
	private const string CMD_DebugQuickMatch = "DebugQuickMatch";
	private const string Cmd_SetDevId = "SetDevId";
	private const string Cmd_ResetIngameTutorial = "ResetIngameTutorial";
	private const string Cmd_Replay = "Replay";
	private const string Cmd_SetVoiceDebug = "SetVoiceDebug";
	private const string Cmd_KillCamDump = "KillCamDump";
	private const string Cmd_OpenProxy = "Proxy";
	private const string Cmd_LivePay = "LivePay";
	private const string Cmd_ClearIconCDNCachce = "ClearCDNCache";
	private const string Cmd_AutoClear = "AutoClear";
	private const string Cmd_RunUGC = "UGCEditMode";
	private const string Cmd_SetUGCParams = "SetUGCParams";
	private const string Cmd_VeteranReturn = "VeteranReturn";
	private const string Cmd_LobbyRepop = "LobbyRepop";
	private const string Cmd_TestBigEventLobbyIcon = "TestBigEventLobbyIcon";
	private const string Cmd_ReturnRepop = "ReturnRepop";
	private const string Cmd_CopyPlatformInfo = "CopyPlatformInfo";
	private const string Cmd_DebugPlatformLogin = "DebugPlatformLogin";
	private const string Cmd_TutorialBR = "TutorialBR";
	private const string Cmd_DebugPlatformProductionExchange = "DebugPlatformProductionExchange";
	private const string Cmd_TutorialCS = "TutorialCS";
	private const string Cmd_LegentClothVault = "LegentClothVault";
	private const string Cmd_ResetTutorial = "ResetTutorial";
	private const string Cmd_LobbyAutoTaskPop = "LobbyAutoTaskPop";
	private const string Cmd_ToggleTcp = "ToggleTcp";
	private const string Cmd_ResetGuest = "ResetGuest";
	private const string Cmd_3pPosLog = "3pSyncPosLog";
	private const string Cmd_PreDropMatch = "PreDropMatch";
	public const string KeyLobbyAutoTaskPop = "KeyLobbyAutoTaskPop";
	private const string Cmd_SkipTutorialBR = "SkipTutorialBR";
	public const string KeySkipTutorialBR = "KeySkipTutorialBR";
	public const string Key3pPosLog = "Key3pPosLog";
	public const string KeyPreDropMatchBeforeJoin = "KeyPreDropMatchBeforeJoin";
	private const string Cmd_NewPreviewTest = "NewPreviewTest";
	private const string Cmd_HideClientDamage = "HideClientDamage";
	public const string Cmd_AutoAddPlayer = "AutoAddPlayer";
	private const string Cmd_AdminCreateRoom = "AdminCreateRoom";
	private const string Cmd_CustomAdminCreateRoom = "CustomAdminCreateRoom";
	private const string Cmd_WeaponTTKGame = "WeaponTTKGame";
	private const string Cmd_IgnoreScreenShotWnd = "IgnoreScreenShotWnd";
	private const string Cmd_PlayerPrefsDeleteAll = "PlayerPrefsDeleteAll";
	private const string KeyIgnoreScreenShotWnd = "KeyIgnoreScreenShotWnd";
	private const string Cmd_Log = "Log";
	private const string Cmd_OptionalDownloadTaskMode = "OptionalDL TaskMode";
	private const string Cmd_DisableLobbyAutoPopup = "DisableLobbyAutoPopup";
	private const string Cmd_EnableBackendLog = "EnableBackendLog";
	private const string Cmd_ProfilingUI = "Profiling UI";
	private const string Cmd_EvoGunMain = "EvoGunMain";
	private const string Cmd_DrawShop = "DrawShop";
	private const string Cmd_PhotoWall = "PhotoWall";
	private const string Cmd_CompatibleLogin = "Compatible Login";
	private const string Cmd_LoadPrefab = "LoadPrefab";
	private const string Cmd_RemovePrefab = "RemovePrefab";
	private const string Cmd_ShowLoadPrefabBtn = "ShowLoadPrefabBtn";
	private const string Cmd_PlayWeaponPreviewEffectByName = "PlayWeaponPreviewEffectByName";
	private const string Cmd_FakeTeammate = "FakeTeammate";
	private const string Cmd_ClearFakeTeammate = "ClearFakeTeammate";
	private const string Cmd_Anniversary10RingOpened = "Anniversary10RingOpened";
	private const string Cmd_ClearAnniversary10RingOpened = "ClearAnniversary10RingOpened";
	private const string Cmd_PlayEnterTeamAnim = "PlayEnterTeamAnim";
	private const string Cmd_PlayEmoteAnim = "PlayEmoteAnim";
	private const string Cmd_GameAssistantPlayerType = "GameAssistantPlayerType";
	private const string Cmd_ClearGameAssistantPlayerType = "ClearGameAssistantPlayerType";
	private const string Cmd_SetCDNMaxDownloadNum = "SetCDNMaxDownloadNUM";
	private const string Cmd_SetCDNMaxLoadNum = "SetCDNMaxLoadNUM";
	private const string Cmd_DeleteCDNUrl = "DeleteCDNUrlCache";
	private const string Cmd_OldReleaseVersion = "OldReleaseVersion";
	private const string Cmd_DebugFFI = "DebugFFI";
	private const string Cmd_ASRDebugSave = "ASRDebugSave";
	private const string Cmd_DebugBR = "DebugBR";
	private const string Cmd_PlayItemCollectionEffect = "PlayItemCollectinEffect";
	private const string Cmd_PlayItemCollectionEffectGacha = "PlayItemCollectinEffectGacha";
	private const string Cmd_SilverbladeTokenReward = "SilverbladeTokenReward";
	private const string Cmd_SilverbladeGyroFallback = "SilverbladeGyroFallback";
	private const string Cmd_ShowClickLog = "ShowClickLog";
	private const string Cmd_DebugHudHeatmap = "DebugHudHeatmap";
	private const string Cmd_TestGroupAnim = "TestGroupAnim";
	private const string Cmd_TCPClose = "TCPClose";
	private const string Cmd_TCPConnect = "TCPConnect";
	private const string Cmd_AudioVolumeMonitor = "AudioVolumeMonitor";
	private const string Cmd_AudioPlayingInfoMonitor = "AudioPlayingInfoMonitor";
	private const string Cmd_LobbyPingDesc = "LobbyPingDesc";
	private const string Cmd_OpenUnityMobileInfoViewer = "OpenUnityMobileInfoViewer";
	private const string Cmd_ShowTopUpLimit = "ShowTopUpLimit";
	private const string Cmd_SetFakeGSIDCPing = "SetFakeGSIDCPing";
	private const string Cmd_ShowUGCDevDebug = "ShowUGCDevDebug";
	private const string Cmd_BypassUploadLengthMD5Validation = "BypassUploadMD5";
	private const string Cmd_DebugUseOldWayToDeserializeUGCVersionControlData = "ugcdw";
	private const string Cmd_UGCHackSlotPrefix = "ugchackslot";
	private const string Cmd_SetReadyForPT = "SetReadyForPT";
	private const string Cmd_IMessageSwitch = "IMessage Switch";
	private const string Cmd_OfflineTraining = "OfflineTrainingTest";
	private const string Cmd_TestDeepLink = "TestDeepLink";
	private const string Cmd_DefaultCloth = "ChangeDefaultCloth";
	private const string Cmd_CustomHideUI = "CustomHideUI";
	private const string Cmd_SettingLocalVersionMinus = "Cmd_SettingLocalVersionMinus";
	private const string Cmd_SettingLocalVersionAdd = "Cmd_SettingLocalVersionAdd";
	private const string Cmd_ShowSettingVersion = "Cmd_ShowSettingVersion";
	private const string CMD_StopAllAudio = "StopAllAudio";
	private const string Cmd_AudioFullPlayTest = "AudioFullPlayTest";
	private const string Cmd_ForceTutorialV2 = "ForceTutorialV2";
	private const string Cmd_AdminAbuseEntry = "AdminAbuseEntry";
	private const string Cmd_AdminAbuseShareResult = "matchresultAdminAbuseShare";
	private const string Cmd_AdminAbuseShareScene = "matchresultAdminAbuseShareScene";
	private const string Cmd_AdminAbuseShareBodyShape = "matchresultAdminAbuseShareBodyShape";
	private const string Cmd_LevelUpNextLevelAnnounce = "LevelUpNextLevelAnnounce";
	private const string Cmd_OpenHighlightDebugLog = "OpenHighlightDebugLog";
	private const string Cmd_AudioEvt_PlayOneShot = "AudioEvt_PlayOneShot";
	private const string Cmd_SetAppIcon = "SetAppIcon";
	private const string Cmd_ForbidAFK = "ForbidAFK";
	private const string Cmd_PlayMvpAnim = "PlayMvpAnim";
	private const string Cmd_TournamentInvite = "TournamentInvite";
	private const string Cmd_ToggleSnowMode = "ToggleSnowMode";
	private const string Cmd_TestBooyahRating = "TestBooyahRating";
	private const string Cmd_SeasonCertHack = "SeasonCertHack";
	private const string Cmd_SeasonCertHackCase = "SeasonCertHackCase";
	private const string Cmd_InstantSurvey = "InstantSurvey";
	private const string Cmd_BRMatchReviewByID = "BRMatchReviewByID";
	private const string Cmd_BRMatchReviewLocalUID = "BRReviewLocalUID";
	private const string Cmd_BRMatchReviewSpeedupOff = "BRReviewSpeedupOff";
	private const string Cmd_BRMatchReviewAutoScaleRect = "BRReviewAutoScaleRect";
	private const string Cmd_BRMatchReviewFakeArrowBlack = "BRReviewFakeArrowBlack";
	private const string Cmd_SwitchLoginBG = "SwitchLoginBG";
	private const string Cmd_ClaimDanceTitle = "ClaimDanceTitle";
	private const string Cmd_UGCTutorialReset = "UGCTutorialReset";
	private const string Cmd_LadderMatch2027 = "LadderMatch2027";
	private static readonly Dictionary<string, int> m_overwriteQualityData; // 0x28
	private UILobbyPingDescController m_LobbyPingDescController; // 0x100
	private UIHudClanGameInfoController m_ClanWarGameInfoCtrl; // 0x108
	private string audioInfoCsvRPathName; // 0x110
	private string audioInfoCsvWPathName; // 0x118
	private bool cmdAudioFullPlayTestState; // 0x120
	private AudioSource currentAudioSource; // 0x128
	private float maxWavLen; // 0x130
	private bool counting; // 0x134
	private float timer; // 0x138
	private StreamReader reader; // 0x140
	private StreamWriter writer; // 0x148
	private float cmdStartTime; // 0x150
	private string line; // 0x158

	// Properties
	public static bool DropMatchBeforeJoinEnabled { get; set; }

	// Methods

	// RVA: 0x1D77338 Offset: 0x1D77338 VA: 0x1D77338
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D773DC Offset: 0x1D773DC VA: 0x1D773DC
	public static bool get_DropMatchBeforeJoinEnabled() { }

	// RVA: 0x1D77490 Offset: 0x1D77490 VA: 0x1D77490
	private static void set_DropMatchBeforeJoinEnabled(bool value) { }

	// RVA: 0x1D77544 Offset: 0x1D77544 VA: 0x1D77544 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D7BEFC Offset: 0x1D7BEFC VA: 0x1D7BEFC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1D77820 Offset: 0x1D77820 VA: 0x1D77820
	private void InitCmdTemplate() { }

	// RVA: 0x1D77B98 Offset: 0x1D77B98 VA: 0x1D77B98
	private void InitCmds() { }

	// RVA: 0x1D7BFB4 Offset: 0x1D7BFB4 VA: 0x1D7BFB4
	public void RunCmdDebugLogin() { }

	// RVA: 0x1D7C058 Offset: 0x1D7C058 VA: 0x1D7C058
	private void RunCmd(string cmd, object[] args) { }

	// RVA: 0x1D88C74 Offset: 0x1D88C74 VA: 0x1D88C74
	private void GotoNewPreviewTest() { }

	// RVA: 0x1D819C4 Offset: 0x1D819C4 VA: 0x1D819C4
	private void OnBtnLoginOfflineClick() { }

	// RVA: 0x1D81E30 Offset: 0x1D81E30 VA: 0x1D81E30
	private void OnBtnIMessageSwitchClick() { }

	// RVA: 0x1D81F88 Offset: 0x1D81F88 VA: 0x1D81F88
	private void OnBtnPCSelectServerClick() { }

	// RVA: 0x1D82500 Offset: 0x1D82500 VA: 0x1D82500
	private void GotoSinglePlayerGame(ulong matchID, uint mapID) { }

	// RVA: 0x1D82AB8 Offset: 0x1D82AB8 VA: 0x1D82AB8
	private void OnBtnEnterGameMGClick(uint matchID, uint mapID) { }

	// RVA: 0x1D83048 Offset: 0x1D83048 VA: 0x1D83048
	private void OnBtnTestSingleplayerGameClick(uint mapID, uint modeID) { }

	// RVA: 0x1D833F4 Offset: 0x1D833F4 VA: 0x1D833F4
	private void OnBtnTestParadiseLabelClick(uint mapID, uint modeID, string label) { }

	// RVA: 0x1D834D4 Offset: 0x1D834D4 VA: 0x1D834D4
	private void OnStartCustomSingleGame() { }

	// RVA: 0x1D82CBC Offset: 0x1D82CBC VA: 0x1D82CBC
	private void OnBtnTestMultiplayerGameClick(uint mapID, uint modeID, ulong friendObTrackingUserId, uint mapLayerId = 0, string debugGameplayAffixIDs = "") { }

	// RVA: 0x1D83528 Offset: 0x1D83528 VA: 0x1D83528
	private void OnRoomTestClick(uint mapID, uint modeID) { }

	// RVA: 0x1D838E4 Offset: 0x1D838E4 VA: 0x1D838E4
	private void OnAIObserverTestClick(uint roomID, uint mapID, uint mapLayerId, uint gameMode) { }

	// RVA: 0x1D84008 Offset: 0x1D84008 VA: 0x1D84008
	private void OnBtnTestClothClick() { }

	// RVA: 0x1D8405C Offset: 0x1D8405C VA: 0x1D8405C
	private void OnBtnLDWhiteBoxClick() { }

	// RVA: 0x1D840B0 Offset: 0x1D840B0 VA: 0x1D840B0
	private void OnWatingClick() { }

	// RVA: 0x1D84458 Offset: 0x1D84458 VA: 0x1D84458
	private void OnBountyWaitingClick() { }

	// RVA: 0x1D84654 Offset: 0x1D84654 VA: 0x1D84654
	private void OnTutorialGameClick() { }

	// RVA: 0x1D88DC0 Offset: 0x1D88DC0 VA: 0x1D88DC0
	private void SetAntiHackButton() { }

	// RVA: 0x1D8585C Offset: 0x1D8585C VA: 0x1D8585C
	private void OnWereWholvesClick() { }

	// RVA: 0x1D85AC0 Offset: 0x1D85AC0 VA: 0x1D85AC0
	private void OnSingleWereWovlesClick() { }

	// RVA: 0x1D83DA4 Offset: 0x1D83DA4 VA: 0x1D83DA4
	private void SetGS(string gsIP, string port) { }

	// RVA: 0x1D8489C Offset: 0x1D8489C VA: 0x1D8489C
	private void SetNotch() { }

	// RVA: 0x1D88EF0 Offset: 0x1D88EF0 VA: 0x1D88EF0
	private void LoadSinglePlayerForceTutorialGame() { }

	// RVA: 0x1D8932C Offset: 0x1D8932C VA: 0x1D8932C
	private void SetOverMaskShow(bool show) { }

	// RVA: 0x1D84E44 Offset: 0x1D84E44 VA: 0x1D84E44
	private void LobbyBGSwitch() { }

	// RVA: 0x1D84A78 Offset: 0x1D84A78 VA: 0x1D84A78
	private void ChangeServer() { }

	// RVA: 0x1D84F08 Offset: 0x1D84F08 VA: 0x1D84F08
	private void ChangeLanguage() { }

	// RVA: 0x1D851B8 Offset: 0x1D851B8 VA: 0x1D851B8
	private void ShowTestBtn(bool show) { }

	// RVA: 0x1D85288 Offset: 0x1D85288 VA: 0x1D85288
	private void SetPreviewToolBtnVisible(bool show) { }

	// RVA: 0x1D85338 Offset: 0x1D85338 VA: 0x1D85338
	private void ShowLabelParam(bool show) { }

	// RVA: 0x1D85CFC Offset: 0x1D85CFC VA: 0x1D85CFC
	private void OnCupMatchFactionClick(string win) { }

	// RVA: 0x1D8615C Offset: 0x1D8615C VA: 0x1D8615C
	private void OnCupMatchCouseClick(string result) { }

	// RVA: 0x1D866D8 Offset: 0x1D866D8 VA: 0x1D866D8
	private void OnCupMatchChampionClick() { }

	// RVA: 0x1D868B0 Offset: 0x1D868B0 VA: 0x1D868B0
	private void OnCupMatchRewardClick(string result) { }

	// RVA: 0x1D894C0 Offset: 0x1D894C0 VA: 0x1D894C0
	private void OpenProxy() { }

	// RVA: 0x1D88BC8 Offset: 0x1D88BC8 VA: 0x1D88BC8
	private void OnCopyPlatformInfo() { }

	// RVA: 0x1D88A30 Offset: 0x1D88A30 VA: 0x1D88A30
	private void TestBigEventLobbyIcon() { }

	// RVA: 0x1D89514 Offset: 0x1D89514 VA: 0x1D89514
	private void OnCustomCmdRunClick() { }

	// RVA: 0x1D914DC Offset: 0x1D914DC VA: 0x1D914DC
	private void CmdHDAnimationOB54Simulate(string mode) { }

	// RVA: 0x1D919A0 Offset: 0x1D919A0 VA: 0x1D919A0
	private void DeleteHDAnimationPrefs() { }

	// RVA: 0x1D91AA0 Offset: 0x1D91AA0 VA: 0x1D91AA0
	private void ShowHDAnimationCacheStatus(string action) { }

	// RVA: 0x1D91DE0 Offset: 0x1D91DE0 VA: 0x1D91DE0
	private string GetHDAnimationPrefValue(string key) { }

	// RVA: 0x1D912F4 Offset: 0x1D912F4 VA: 0x1D912F4
	private void ShowSettingVersion() { }

	// RVA: 0x1D85394 Offset: 0x1D85394 VA: 0x1D85394
	private void OnLocStyleSwitch() { }

	// RVA: 0x1D85494 Offset: 0x1D85494 VA: 0x1D85494
	private void OnDebugExchangeProdution() { }

	// RVA: 0x1D91F14 Offset: 0x1D91F14 VA: 0x1D91F14
	private void ShowPlatformPromotionProductMessageBox() { }

	// RVA: 0x1D88CC8 Offset: 0x1D88CC8 VA: 0x1D88CC8
	private void OnToggleIgnoreScreenShotWndClick(bool isChecked) { }

	// RVA: 0x1D9208C Offset: 0x1D9208C VA: 0x1D9208C
	private void ApplySeasonCertHackCmd(string cmd, string[] args) { }

	// RVA: 0x1D86BB4 Offset: 0x1D86BB4 VA: 0x1D86BB4
	private void CheckCustomCmd(string cmd, string[] args) { }

	// RVA: 0x1D925A8 Offset: 0x1D925A8 VA: 0x1D925A8
	private void DebugShow2027SeasonYear() { }

	// RVA: 0x1D92B74 Offset: 0x1D92B74 VA: 0x1D92B74
	private static SeasonYearDesc CreateDebug2027SeasonYearDesc() { }

	// RVA: 0x1D92E4C Offset: 0x1D92E4C VA: 0x1D92E4C
	private static void InjectDebug2027SeasonYearConfig() { }

	// RVA: 0x1D8273C Offset: 0x1D8273C VA: 0x1D8273C
	private void SwitchVFXCmd() { }

	[IteratorStateMachine]
	// RVA: 0x1D93300 Offset: 0x1D93300 VA: 0x1D93300
	private IEnumerator AudioFullPlayTestCoroutine() { }

	// RVA: 0x1D933AC Offset: 0x1D933AC VA: 0x1D933AC
	public void .ctor() { }

	// RVA: 0x1D9343C Offset: 0x1D9343C VA: 0x1D9343C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x1D93728 Offset: 0x1D93728 VA: 0x1D93728
	private UITable2.IUITable2Item <InitCmdTemplate>b__212_0() { }

	[CompilerGenerated]
	// RVA: 0x1D93848 Offset: 0x1D93848 VA: 0x1D93848
	private void <InitCmdTemplate>b__212_9(string cmd) { }

	[CompilerGenerated]
	// RVA: 0x1D938AC Offset: 0x1D938AC VA: 0x1D938AC
	private UITable2.IUITable2Item <InitCmdTemplate>b__212_1() { }

	[CompilerGenerated]
	// RVA: 0x1D939CC Offset: 0x1D939CC VA: 0x1D939CC
	private void <InitCmdTemplate>b__212_10(string cmd, string arg) { }

	[CompilerGenerated]
	// RVA: 0x1D93A8C Offset: 0x1D93A8C VA: 0x1D93A8C
	private UITable2.IUITable2Item <InitCmdTemplate>b__212_2() { }

	[CompilerGenerated]
	// RVA: 0x1D93BAC Offset: 0x1D93BAC VA: 0x1D93BAC
	private void <InitCmdTemplate>b__212_11(string cmd, string arg1, string arg2) { }

	[CompilerGenerated]
	// RVA: 0x1D93CA4 Offset: 0x1D93CA4 VA: 0x1D93CA4
	private UITable2.IUITable2Item <InitCmdTemplate>b__212_3() { }

	[CompilerGenerated]
	// RVA: 0x1D93DC4 Offset: 0x1D93DC4 VA: 0x1D93DC4
	private void <InitCmdTemplate>b__212_12(string cmd, string arg1, string arg2) { }

	[CompilerGenerated]
	// RVA: 0x1D93EBC Offset: 0x1D93EBC VA: 0x1D93EBC
	private UITable2.IUITable2Item <InitCmdTemplate>b__212_4() { }

	[CompilerGenerated]
	// RVA: 0x1D93FDC Offset: 0x1D93FDC VA: 0x1D93FDC
	private void <InitCmdTemplate>b__212_13(string cmd, bool arg1) { }

	[CompilerGenerated]
	// RVA: 0x1D940D0 Offset: 0x1D940D0 VA: 0x1D940D0
	private UITable2.IUITable2Item <InitCmdTemplate>b__212_5() { }

	[CompilerGenerated]
	// RVA: 0x1D94240 Offset: 0x1D94240 VA: 0x1D94240
	private UITable2.IUITable2Item <InitCmdTemplate>b__212_6() { }

	[CompilerGenerated]
	// RVA: 0x1D94360 Offset: 0x1D94360 VA: 0x1D94360
	private void <InitCmdTemplate>b__212_16(string cmd, string arg1, string arg2, string arg3, string arg4) { }

	[CompilerGenerated]
	// RVA: 0x1D944D0 Offset: 0x1D944D0 VA: 0x1D944D0
	private UITable2.IUITable2Item <InitCmdTemplate>b__212_7() { }

	[CompilerGenerated]
	// RVA: 0x1D945F0 Offset: 0x1D945F0 VA: 0x1D945F0
	private void <InitCmdTemplate>b__212_17(string cmd, bool arg1, float arg2, Component arg3) { }

	[CompilerGenerated]
	// RVA: 0x1D9478C Offset: 0x1D9478C VA: 0x1D9478C
	private UITable2.IUITable2Item <InitCmdTemplate>b__212_8() { }

	[CompilerGenerated]
	// RVA: 0x1D94940 Offset: 0x1D94940 VA: 0x1D94940
	private void <InitCmdTemplate>b__212_18(string cmd, string arg1, string arg2, string arg3) { }

	[CompilerGenerated]
	// RVA: 0x1D94A78 Offset: 0x1D94A78 VA: 0x1D94A78
	private void <LoadSinglePlayerForceTutorialGame>b__238_1() { }

	// RVA: 0x1D94A80 Offset: 0x1D94A80 VA: 0x1D94A80
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D94A88 Offset: 0x1D94A88 VA: 0x1D94A88
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CmdType // TypeDefIndex: 16422
{

	// Fields
	public int value__; // 0x0
	public const UIDebugConsoleController.CmdType NoArg = 0;
	public const UIDebugConsoleController.CmdType Arg1 = 1;
	public const UIDebugConsoleController.CmdType Arg2 = 2;
	public const UIDebugConsoleController.CmdType Arg3 = 3;
	public const UIDebugConsoleController.CmdType ArgPopup2 = 4;
	public const UIDebugConsoleController.CmdType Toggle = 5;
	public const UIDebugConsoleController.CmdType ToggleArgs = 6;
	public const UIDebugConsoleController.CmdType Arg4 = 7;
	public const UIDebugConsoleController.CmdType ToggleSlider = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LoadPrefabType // TypeDefIndex: 16423
{

	// Fields
	public int value__; // 0x0
	public const UIDebugConsoleController.LoadPrefabType Login = 0;
	public const UIDebugConsoleController.LoadPrefabType Lobby = 1;
	public const UIDebugConsoleController.LoadPrefabType Mall = 2;
	public const UIDebugConsoleController.LoadPrefabType Cutscene = 3;
	public const UIDebugConsoleController.LoadPrefabType WeaponPreview = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16424
{

	// Fields
	public static readonly UIDebugConsoleController.<>c <>9; // 0x0
	public static Action <>9__238_0; // 0x8
	public static Converter<int, string> <>9__242_0; // 0x10
	public static Action <>9__252_0; // 0x18
	public static Converter<CSVBaseData, PlatformPromotionProductsData> <>9__260_0; // 0x20

	// Methods

	// RVA: 0x1D9EA8C Offset: 0x1D9EA8C VA: 0x1D9EA8C
	private static void .cctor() { }

	// RVA: 0x1D9EAF0 Offset: 0x1D9EAF0 VA: 0x1D9EAF0
	public void .ctor() { }

	// RVA: 0x1D9EAF8 Offset: 0x1D9EAF8 VA: 0x1D9EAF8
	internal void <LoadSinglePlayerForceTutorialGame>b__238_0() { }

	// RVA: 0x1D9EB9C Offset: 0x1D9EB9C VA: 0x1D9EB9C
	internal string <ChangeLanguage>b__242_0(int lang) { }

	// RVA: 0x1D9EC24 Offset: 0x1D9EC24 VA: 0x1D9EC24
	internal void <TestBigEventLobbyIcon>b__252_0() { }

	// RVA: 0x1D9ED64 Offset: 0x1D9ED64 VA: 0x1D9ED64
	internal PlatformPromotionProductsData <OnDebugExchangeProdution>b__260_0(CSVBaseData temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass212_0 // TypeDefIndex: 16425
{

	// Fields
	public UIDebugConsoleToggleArgs item; // 0x10
	public UIDebugConsoleController <>4__this; // 0x18

	// Methods

	// RVA: 0x1D9EDE8 Offset: 0x1D9EDE8 VA: 0x1D9EDE8
	public void .ctor() { }

	// RVA: 0x1D9EDF0 Offset: 0x1D9EDF0 VA: 0x1D9EDF0
	internal void <InitCmdTemplate>b__14(string cmd, bool togglevalue, object[] args) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass212_1 // TypeDefIndex: 16426
{

	// Fields
	public string cmd; // 0x10
	public UIDebugConsoleController.<>c__DisplayClass212_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x1D9EF48 Offset: 0x1D9EF48 VA: 0x1D9EF48
	public void .ctor() { }

	// RVA: 0x1D9F00C Offset: 0x1D9F00C VA: 0x1D9F00C
	internal void <InitCmdTemplate>b__15(string c, bool t, object[] a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass215_0 // TypeDefIndex: 16427
{

	// Fields
	public UIPopupMessageBoxController quitDialog; // 0x10

	// Methods

	// RVA: 0x1D9F14C Offset: 0x1D9F14C VA: 0x1D9F14C
	public void .ctor() { }

	// RVA: 0x1D9F154 Offset: 0x1D9F154 VA: 0x1D9F154
	internal void <RunCmd>b__0() { }

	// RVA: 0x1D9F1F4 Offset: 0x1D9F1F4 VA: 0x1D9F1F4
	internal void <RunCmd>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass241_0 // TypeDefIndex: 16428
{

	// Fields
	public List<ServerSettingsData> serverSettings; // 0x10
	public UIDebugConsoleController <>4__this; // 0x18

	// Methods

	// RVA: 0x1D9F200 Offset: 0x1D9F200 VA: 0x1D9F200
	public void .ctor() { }

	// RVA: 0x1D9F208 Offset: 0x1D9F208 VA: 0x1D9F208
	internal void <ChangeServer>b__0(string server) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass242_0 // TypeDefIndex: 16429
{

	// Fields
	public List<int> langList; // 0x10
	public UIDebugConsoleController <>4__this; // 0x18

	// Methods

	// RVA: 0x1D9F4D4 Offset: 0x1D9F4D4 VA: 0x1D9F4D4
	public void .ctor() { }

	// RVA: 0x1D9F4DC Offset: 0x1D9F4DC VA: 0x1D9F4DC
	internal void <ChangeLanguage>b__1(string langName) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass253_0 // TypeDefIndex: 16430
{

	// Fields
	public string DEBUG_GRAPH_ID; // 0x10

	// Methods

	// RVA: 0x1D9F804 Offset: 0x1D9F804 VA: 0x1D9F804
	public void .ctor() { }

	// RVA: 0x1D9F80C Offset: 0x1D9F80C VA: 0x1D9F80C
	internal bool <OnCustomCmdRunClick>b__0(GraphData e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass253_1 // TypeDefIndex: 16431
{

	// Fields
	public string DEBUG_GRAPH_ID; // 0x10

	// Methods

	// RVA: 0x1D9F830 Offset: 0x1D9F830 VA: 0x1D9F830
	public void .ctor() { }

	// RVA: 0x1D9F838 Offset: 0x1D9F838 VA: 0x1D9F838
	internal bool <OnCustomCmdRunClick>b__1(GraphData e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass253_2 // TypeDefIndex: 16432
{

	// Fields
	public UIModelLobbySocial model; // 0x10

	// Methods

	// RVA: 0x1D9F85C Offset: 0x1D9F85C VA: 0x1D9F85C
	public void .ctor() { }

	// RVA: 0x1D9F864 Offset: 0x1D9F864 VA: 0x1D9F864
	internal void <OnCustomCmdRunClick>b__2(bool success) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass264_0 // TypeDefIndex: 16433
{

	// Fields
	public double latitude; // 0x10
	public double longitude; // 0x18

	// Methods

	// RVA: 0x1D9F9E4 Offset: 0x1D9F9E4 VA: 0x1D9F9E4
	public void .ctor() { }

	// RVA: 0x1D9F9EC Offset: 0x1D9F9EC VA: 0x1D9F9EC
	internal void <CheckCustomCmd>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AudioFullPlayTestCoroutine>d__280 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16434
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIDebugConsoleController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1D9FBFC Offset: 0x1D9FBFC VA: 0x1D9FBFC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1D9FC28 Offset: 0x1D9FC28 VA: 0x1D9FC28 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1D9FC2C Offset: 0x1D9FC2C VA: 0x1D9FC2C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1DA05DC Offset: 0x1DA05DC VA: 0x1DA05DC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1DA05E4 Offset: 0x1DA05E4 VA: 0x1DA05E4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1DA0624 Offset: 0x1DA0624 VA: 0x1DA0624 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
