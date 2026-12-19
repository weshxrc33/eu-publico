// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FFStopWatch // TypeDefIndex: 32154
{

	// Fields
	public static int MainThreadId; // 0x0

	// Properties
	public static bool IsMainThread { get; }

	// Methods

	// RVA: 0x55337EC Offset: 0x55337EC VA: 0x55337EC
	public static bool get_IsMainThread() { }

	// RVA: 0x5533890 Offset: 0x5533890 VA: 0x5533890
	public static void UpdateFFStopWatchConfig(Dictionary<string, string> gameVarPairFromLocalConfig) { }

	// RVA: 0x55338EC Offset: 0x55338EC VA: 0x55338EC
	public static void AddLogRecordList(string record) { }

	[Conditional("Profiler_Loading")]
	// RVA: 0x5533948 Offset: 0x5533948 VA: 0x5533948
	public static void ProfilerLoading(string record) { }

	// RVA: 0x55339A4 Offset: 0x55339A4 VA: 0x55339A4
	public static void SampleTagTimeBegin(FFStopWatch.TagType tag) { }

	// RVA: 0x55339F8 Offset: 0x55339F8 VA: 0x55339F8
	public static void SampleTagTimeEnd(FFStopWatch.TagType tag) { }

	// RVA: 0x5533A4C Offset: 0x5533A4C VA: 0x5533A4C
	public static void StartNewGame(Type game) { }

	// RVA: 0x5533AA8 Offset: 0x5533AA8 VA: 0x5533AA8
	public static void DrawSeparation() { }

	// RVA: 0x5533AF0 Offset: 0x5533AF0 VA: 0x5533AF0
	public static void SampleTagTimeSumBegin(FFStopWatch.TagType tag) { }

	// RVA: 0x5533B44 Offset: 0x5533B44 VA: 0x5533B44
	public static void SampleTagTimeSumEnd(FFStopWatch.TagType tag) { }

	// RVA: 0x5533B98 Offset: 0x5533B98 VA: 0x5533B98
	public static void SampleTagTimeCleanAndWriteAllSum() { }

	// RVA: 0x5533BD8 Offset: 0x5533BD8 VA: 0x5533BD8
	public static void SampleTagTimeWithTypeBegin(FFStopWatch.TagType tag, Type uiBaseControllerType) { }

	// RVA: 0x5533C34 Offset: 0x5533C34 VA: 0x5533C34
	public static void SampleTagTimeWithTypeEnd(FFStopWatch.TagType tag, Type uiBaseControllerType) { }

	// RVA: 0x5533C90 Offset: 0x5533C90 VA: 0x5533C90
	public static void SampleTagTimeWithStringBegin(FFStopWatch.TagType tag, string url) { }

	// RVA: 0x5533CF4 Offset: 0x5533CF4 VA: 0x5533CF4
	public static void SampleTagTimeWithStringEnd(FFStopWatch.TagType tag, string url) { }

	// RVA: 0x5533D58 Offset: 0x5533D58 VA: 0x5533D58
	public static void SampleTagTimeWithUintBegin(FFStopWatch.TagType tag, uint cmd) { }

	// RVA: 0x5533DBC Offset: 0x5533DBC VA: 0x5533DBC
	public static void SampleTagTimeWithUintEnd(FFStopWatch.TagType tag, uint cmd) { }

	[IDTag(0)]
	// RVA: 0x5533E20 Offset: 0x5533E20 VA: 0x5533E20
	public static void AddCurrentTimeSinceStart() { }

	[IDTag(1)]
	// RVA: 0x5533E68 Offset: 0x5533E68 VA: 0x5533E68
	public static void AddCurrentTimeSinceStart(string s) { }

	// RVA: 0x5533EC4 Offset: 0x5533EC4 VA: 0x5533EC4
	public static void EnterWaitAllCSVEvent() { }

	// RVA: 0x5533F0C Offset: 0x5533F0C VA: 0x5533F0C
	public static void SaveLogRecordList() { }

	// RVA: 0x5533F4C Offset: 0x5533F4C VA: 0x5533F4C
	public static void SampleUITypeTimeBegin(FFStopWatch.TagType tag, Type uiType) { }

	// RVA: 0x5533FB0 Offset: 0x5533FB0 VA: 0x5533FB0
	public static void SampleUITypeTimeEnd(FFStopWatch.TagType tag, Type uiType) { }

	// RVA: 0x5534014 Offset: 0x5534014 VA: 0x5534014
	public static void SampleDoubleTagWithTypeTimeBegin(FFStopWatch.TagType mainTag, uint subTag, Type type) { }

	// RVA: 0x553408C Offset: 0x553408C VA: 0x553408C
	public static void SampleDoubleTagWithTypeTimeEnd(FFStopWatch.TagType mainTag, uint subTag, Type type) { }

	// RVA: 0x5534104 Offset: 0x5534104 VA: 0x5534104
	public static void SampleDoubleTagWithStringTimeBegin(FFStopWatch.TagType mainTag, uint subTag, string str) { }

	// RVA: 0x553417C Offset: 0x553417C VA: 0x553417C
	public static void SampleDoubleTagWithStringTimeEnd(FFStopWatch.TagType mainTag, uint subTag, string str) { }

	// RVA: 0x55341F4 Offset: 0x55341F4 VA: 0x55341F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TagType // TypeDefIndex: 32153
{

	// Fields
	public uint value__; // 0x0
	public const FFStopWatch.TagType None = 0;
	public const FFStopWatch.TagType GetSDKDetail = 1;
	public const FFStopWatch.TagType ProcessTreasureBox = 2;
	public const FFStopWatch.TagType IntervalTree_CreateRanges = 3;
	public const FFStopWatch.TagType CreateLoginReqInfoData = 4;
	public const FFStopWatch.TagType DelayCreateLobbyStartGameContext = 5;
	public const FFStopWatch.TagType PrepareTouch = 6;
	public const FFStopWatch.TagType ProcessLocalBundle = 7;
	public const FFStopWatch.TagType MatchGameQuit2NewLobbyControllerInitFinish = 8;
	public const FFStopWatch.TagType WarmUpMessageInThread = 9;
	public const FFStopWatch.TagType UILobbyNewController_OnUIInit = 10;
	public const FFStopWatch.TagType PushNavigation_UILobbyNewController = 11;
	public const FFStopWatch.TagType FrontEndGame_OnSceneLoaded = 12;
	public const FFStopWatch.TagType WarmUpEVData = 13;
	public const FFStopWatch.TagType FrontEndGame_ReloadCSVDataFromMemory = 14;
	public const FFStopWatch.TagType FrontEndGame_ReloadTranslation = 15;
	public const FFStopWatch.TagType UIModelAvatarProfile_RequestLoginGetProfile_Finish = 16;
	public const FFStopWatch.TagType UIModelLogin_OnGetLoginDesc = 17;
	public const FFStopWatch.TagType UIModelLogin_ProcessSuccessfulLogin = 18;
	public const FFStopWatch.TagType Startup2Login = 19;
	public const FFStopWatch.TagType GameStartUp_Awake = 20;
	public const FFStopWatch.TagType GameStartUp_Awake_UGC = 21;
	public const FFStopWatch.TagType GameStartUp_Start = 22;
	public const FFStopWatch.TagType UILauncherController_OnUIOpen = 23;
	public const FFStopWatch.TagType Startup2Lobby = 24;
	public const FFStopWatch.TagType CowGameEntry_Awake = 25;
	public const FFStopWatch.TagType RetrieVeversion = 26;
	public const FFStopWatch.TagType UILauncherController_FirstLoad = 27;
	public const FFStopWatch.TagType UILauncherController_PlayerPrefs_Save_1 = 28;
	public const FFStopWatch.TagType UILauncherController_PlayerPrefs_Save_2 = 29;
	public const FFStopWatch.TagType UILauncherController_PlayerPrefs_Save_3 = 30;
	public const FFStopWatch.TagType VersionCheck = 31;
	public const FFStopWatch.TagType HotUpdateDownload = 32;
	public const FFStopWatch.TagType DownloadOptionalLocRes = 33;
	public const FFStopWatch.TagType LoadFileInfo = 34;
	public const FFStopWatch.TagType DownloadCommonShader = 35;
	public const FFStopWatch.TagType CaculateMD5 = 36;
	public const FFStopWatch.TagType StartGetLocalVersion = 37;
	public const FFStopWatch.TagType StartGetLocalVersion_Finished = 38;
	public const FFStopWatch.TagType StartVersionCheck = 39;
	public const FFStopWatch.TagType CowGameEntry_RefreshConfigData = 40;
	public const FFStopWatch.TagType CowGameEntry_ParseResourceConf = 41;
	public const FFStopWatch.TagType CowGameEntry_ParseResourceConfHotupdate = 42;
	public const FFStopWatch.TagType UILauncherController_ParseResourceConf = 43;
	public const FFStopWatch.TagType UILauncherController_LoadLoc = 44;
	public const FFStopWatch.TagType CowGameEntry_InjectFix = 45;
	public const FFStopWatch.TagType KeyValueData = 46;
	public const FFStopWatch.TagType KeyValueDataUtilReadKeyValue = 47;
	public const FFStopWatch.TagType RegionLangManagerInit = 48;
	public const FFStopWatch.TagType LocManager_LoadLoc = 49;
	public const FFStopWatch.TagType LocManager_ParseTranslation = 50;
	public const FFStopWatch.TagType SetBoolean = 51;
	public const FFStopWatch.TagType PreloadConfigData = 52;
	public const FFStopWatch.TagType TestLoadCSV = 53;
	public const FFStopWatch.TagType TestInitManager = 54;
	public const FFStopWatch.TagType TestInitManagerThread = 55;
	public const FFStopWatch.TagType UILauncherController_TestInitManager = 56;
	public const FFStopWatch.TagType AutoPickUpHelper = 57;
	public const FFStopWatch.TagType ProcessAH = 58;
	public const FFStopWatch.TagType CowGameEntry_EngineSwitchAndWarmUpShader = 59;
	public const FFStopWatch.TagType CowGameEntry_EngineSwitch = 60;
	public const FFStopWatch.TagType CowGameEntry_WarmUpShader = 61;
	public const FFStopWatch.TagType CowGameEntry_WarmUpShaderLoad = 62;
	public const FFStopWatch.TagType CowGameEntry_WarmUpShaderSetLod = 63;
	public const FFStopWatch.TagType CowGameEntry_EngineRest = 64;
	public const FFStopWatch.TagType CowGameEntry_WaitAllCSVEvent = 65;
	public const FFStopWatch.TagType MultiThreadPreloadCSVData_WaitAllCSVEvent = 66;
	public const FFStopWatch.TagType SdkLogin = 67;
	public const FFStopWatch.TagType ServerLogin = 68;
	public const FFStopWatch.TagType UMAContextSimple_InitCacheAndManagers = 69;
	public const FFStopWatch.TagType WarmupManager_WarmUpShaderProgressively = 70;
	public const FFStopWatch.TagType WarmupManager_WarmUpShaderInstantly = 71;
	public const FFStopWatch.TagType ConfigData_ReadKeyValue = 72;
	public const FFStopWatch.TagType ConfigData_LoadCsvText = 73;
	public const FFStopWatch.TagType ConfigData_ParseCSV = 74;
	public const FFStopWatch.TagType ConfigData_LoadCSVAsync = 75;
	public const FFStopWatch.TagType ConfigData_ThreadWait = 76;
	public const FFStopWatch.TagType ConfigData_ThreadParseCSV = 77;
	public const FFStopWatch.TagType ConfigData_LoopCallAfterParseData = 78;
	public const FFStopWatch.TagType KeyValueDataMap_SyncLoadOrg = 79;
	public const FFStopWatch.TagType KeyValueDataMap_SyncLoadTextOrg = 80;
	public const FFStopWatch.TagType KeyValueDataMap_SyncParseOrg = 81;
	public const FFStopWatch.TagType KeyValueDataMap_SyncLoad = 82;
	public const FFStopWatch.TagType KeyValueDataMap_SyncLoadText = 83;
	public const FFStopWatch.TagType KeyValueDataMap_SyncParse = 84;
	public const FFStopWatch.TagType KeyValueDataMap_AsyncLoadOrg = 85;
	public const FFStopWatch.TagType KeyValueDataMap_AsyncLoadTextOrg = 86;
	public const FFStopWatch.TagType KeyValueDataMap_AsyncParseOrg = 87;
	public const FFStopWatch.TagType KeyValueDataMap_AsyncLoad = 88;
	public const FFStopWatch.TagType KeyValueDataMap_AsyncLoadText = 89;
	public const FFStopWatch.TagType KeyValueDataMap_AsyncParse = 90;
	public const FFStopWatch.TagType KeyValueDataMap_LoadAsync = 91;
	public const FFStopWatch.TagType KeyValueDataMap_LoadAsyncText = 92;
	public const FFStopWatch.TagType KeyValueDataMap_Parse = 93;
	public const FFStopWatch.TagType SingletonModule_Init = 94;
	public const FFStopWatch.TagType UIModelManager_InitUIModel = 95;
	public const FFStopWatch.TagType ConfigData_ThreadWait_BundleDataManager = 96;
	public const FFStopWatch.TagType ConfigData_ThreadWait_TreasureBoxDataManager = 97;
	public const FFStopWatch.TagType ConfigData_ThreadWait_CSSharedAvatarDataManager = 98;
	public const FFStopWatch.TagType ConfigData_ThreadWait_SpawnDataManager = 99;
	public const FFStopWatch.TagType ConfigData_ThreadWait_AvatarWardrobeDataManager = 100;
	public const FFStopWatch.TagType ConfigData_ThreadWait_ElitePassDataManager = 101;
	public const FFStopWatch.TagType ConfigData_ThreadWait_CSSharedItemDataManager = 102;
	public const FFStopWatch.TagType ConfigData_ThreadWait_ItemManager = 103;
	public const FFStopWatch.TagType ConfigData_ThreadWait_CollectionDataManager = 104;
	public const FFStopWatch.TagType ConfigData_ThreadWait_AvatarProfileDataManager = 105;
	public const FFStopWatch.TagType ConfigData_ThreadParse_BundleDataManager = 106;
	public const FFStopWatch.TagType ConfigData_ThreadParse_TreasureBoxDataManager = 107;
	public const FFStopWatch.TagType ConfigData_ThreadParse_CSSharedAvatarDataManager = 108;
	public const FFStopWatch.TagType ConfigData_ThreadParse_SpawnDataManager = 109;
	public const FFStopWatch.TagType ConfigData_ThreadParse_AvatarWardrobeDataManager = 110;
	public const FFStopWatch.TagType ConfigData_ThreadParse_ElitePassDataManager = 111;
	public const FFStopWatch.TagType ConfigData_ThreadParse_CSSharedItemDataManager = 112;
	public const FFStopWatch.TagType ConfigData_ThreadParse_ItemManager = 113;
	public const FFStopWatch.TagType ConfigData_ThreadParse_CollectionDataManager = 114;
	public const FFStopWatch.TagType ConfigData_ThreadParse_AvatarProfileDataManager = 115;
	public const FFStopWatch.TagType ConfigData_ThreadWait_DevSpecWhitelistDataManager = 116;
	public const FFStopWatch.TagType ConfigData_ThreadParse_DevSpecWhitelistDataManager = 117;
	public const FFStopWatch.TagType ConfigData_ThreadWait_SkinDataManager = 118;
	public const FFStopWatch.TagType ConfigData_ThreadParse_SkinDataManager = 119;
	public const FFStopWatch.TagType ConfigData_ThreadWait_AudioConfigDataManager = 120;
	public const FFStopWatch.TagType ConfigData_ThreadParse_AudioConfigDataManager = 121;
	public const FFStopWatch.TagType ConfigData_ThreadWait_VoucherDataManager = 122;
	public const FFStopWatch.TagType ConfigData_ThreadParse_VoucherDataManager = 123;
	public const FFStopWatch.TagType ConfigData_ThreadWait_WeaponTabDataManager = 124;
	public const FFStopWatch.TagType ConfigData_ThreadParse_WeaponTabDataManager = 125;
	public const FFStopWatch.TagType ConfigData_ThreadWait_LoadingTipsDataManager = 126;
	public const FFStopWatch.TagType ConfigData_ThreadParse_LoadingTipsDataManager = 127;
	public const FFStopWatch.TagType ConfigData_ThreadWait_AchievementsDataManager = 128;
	public const FFStopWatch.TagType ConfigData_ThreadParse_AchievementsDataManager = 129;
	public const FFStopWatch.TagType ConfigData_ThreadWait_SoundTipsDataManager = 130;
	public const FFStopWatch.TagType ConfigData_ThreadParse_SoundTipsDataManager = 131;
	public const FFStopWatch.TagType ConfigData_ThreadWait_GameFunctionSwitchDataManager = 132;
	public const FFStopWatch.TagType ConfigData_ThreadParse_GameFunctionSwitchDataManager = 133;
	public const FFStopWatch.TagType ConfigData_ThreadWait_LadderConfigDataManager = 134;
	public const FFStopWatch.TagType ConfigData_ThreadParse_LadderConfigDataManager = 135;
	public const FFStopWatch.TagType ConfigData_ThreadWait_IceWallManager = 136;
	public const FFStopWatch.TagType ConfigData_ThreadParse_IceWallManager = 137;
	public const FFStopWatch.TagType ConfigData_ThreadWait_OptionalBundleDataManager = 138;
	public const FFStopWatch.TagType ConfigData_ThreadParse_OptionalBundleDataManager = 139;
	public const FFStopWatch.TagType ConfigData_ThreadWait_WebTutorialDataManager = 140;
	public const FFStopWatch.TagType ConfigData_ThreadParse_WebTutorialDataManager = 141;
	public const FFStopWatch.TagType ConfigData_ThreadWait_ClanBadgeInfoDataManager = 142;
	public const FFStopWatch.TagType ConfigData_ThreadParse_ClanBadgeInfoDataManager = 143;
	public const FFStopWatch.TagType ConfigData_ThreadWait_MentorTitleDataManager = 144;
	public const FFStopWatch.TagType ConfigData_ThreadParse_MentorTitleDataManager = 145;
	public const FFStopWatch.TagType ConfigData_ThreadWait_EventClothEffectDataManager = 146;
	public const FFStopWatch.TagType ConfigData_ThreadParse_EventClothEffectDataManager = 147;
	public const FFStopWatch.TagType ConfigData_ThreadWait_SpecialCharacterVoiceConfigDataManager = 148;
	public const FFStopWatch.TagType ConfigData_ThreadParse_SpecialCharacterVoiceConfigDataManager = 149;
	public const FFStopWatch.TagType ConfigData_ThreadWait_TutorialSoundDataManager = 150;
	public const FFStopWatch.TagType ConfigData_ThreadParse_TutorialSoundDataManager = 151;
	public const FFStopWatch.TagType ConfigData_ThreadWait_PVETalentDataManager = 152;
	public const FFStopWatch.TagType ConfigData_ThreadParse_PVETalentDataManager = 153;
	public const FFStopWatch.TagType ConfigData_ThreadWait_GameAssistantConfigDataManager = 154;
	public const FFStopWatch.TagType ConfigData_ThreadParse_GameAssistantConfigDataManager = 155;
	public const FFStopWatch.TagType ConfigData_ThreadWait_GameMissionDataManager = 156;
	public const FFStopWatch.TagType ConfigData_ThreadParse_GameMissionDataManager = 157;
	public const FFStopWatch.TagType ConfigData_ThreadWait_GameGlobalMissionDataManager = 158;
	public const FFStopWatch.TagType ConfigData_ThreadParse_GameGlobalMissionDataManager = 159;
	public const FFStopWatch.TagType ConfigData_ThreadWait_AutoPickUpHelper = 160;
	public const FFStopWatch.TagType ConfigData_ThreadParse_AutoPickUpHelper = 161;
	public const FFStopWatch.TagType ConfigData_ThreadWait_RegionActivityDataManager = 162;
	public const FFStopWatch.TagType ConfigData_ThreadParse_RegionActivityDataManager = 163;
	public const FFStopWatch.TagType ConfigData_ThreadWait_ClimbingTriggerSettingManager = 164;
	public const FFStopWatch.TagType ConfigData_ThreadParse_ClimbingTriggerSettingManager = 165;
	public const FFStopWatch.TagType ConfigData_ThreadWait_FullScreenPreviewDataManager = 166;
	public const FFStopWatch.TagType ConfigData_ThreadParse_FullScreenPreviewDataManager = 167;
	public const FFStopWatch.TagType ConfigData_ThreadWait_RoomGameSettingDataManager = 168;
	public const FFStopWatch.TagType ConfigData_ThreadParse_RoomGameSettingDataManager = 169;
	public const FFStopWatch.TagType ConfigData_ThreadWait_RoomOBEventDataManager = 170;
	public const FFStopWatch.TagType ConfigData_ThreadParse_RoomOBEventDataManager = 171;
	public const FFStopWatch.TagType ConfigData_ThreadWait_CSShopRecommendSetManager = 172;
	public const FFStopWatch.TagType ConfigData_ThreadParse_CSShopRecommendSetManager = 173;
	public const FFStopWatch.TagType ConfigData_ThreadWait_AvatarSkillDataManager = 174;
	public const FFStopWatch.TagType ConfigData_ThreadParse_AvatarSkillDataManager = 175;
	public const FFStopWatch.TagType ConfigData_ThreadWait_WeaponUpgradeInfoDataManager = 176;
	public const FFStopWatch.TagType ConfigData_ThreadParse_WeaponUpgradeInfoDataManager = 177;
	public const FFStopWatch.TagType ManagerInit_1 = 178;
	public const FFStopWatch.TagType ManagerInit_2 = 179;
	public const FFStopWatch.TagType ManagerInit_3 = 180;
	public const FFStopWatch.TagType LoopCallAfterParseData = 181;
	public const FFStopWatch.TagType GameEngine_CleanAssets_1 = 182;
	public const FFStopWatch.TagType GameEngine_CleanAssets_2 = 183;
	public const FFStopWatch.TagType GameEngine_CleanAssets_2_1 = 184;
	public const FFStopWatch.TagType GameEngine_CleanAssets_2_2 = 185;
	public const FFStopWatch.TagType GameEngine_LoadAndRun = 186;
	public const FFStopWatch.TagType GameEngine_SceneChange = 187;
	public const FFStopWatch.TagType GameEngine_SceneChange_UIModelManager = 188;
	public const FFStopWatch.TagType GameEngine_SceneChange_ServiceConnectionManager = 189;
	public const FFStopWatch.TagType GameEngine_SceneChange_Remove = 190;
	public const FFStopWatch.TagType GameEngine_SceneChange_OnSceneChange = 191;
	public const FFStopWatch.TagType GameEngine_SceneChange_UIModelMall = 192;
	public const FFStopWatch.TagType GameEngine_SceneChange_UIModelMall_LoadData = 193;
	public const FFStopWatch.TagType GameEngine_SceneChange_UIModelMall_SaveData = 194;
	public const FFStopWatch.TagType GameEngine_SceneChange_UIModelLobbyPing = 195;
	public const FFStopWatch.TagType GameEngine_SceneChange_UIModelAvatar = 196;
	public const FFStopWatch.TagType GameEngine_SceneChange_UIModelActivity = 197;
	public const FFStopWatch.TagType GameEngine_CustomUIAtlasSetValid = 198;
	public const FFStopWatch.TagType GameEngine_CleanAssets = 199;
	public const FFStopWatch.TagType GameEngine_LoadLoadingScene = 200;
	public const FFStopWatch.TagType UILoadingControllerAwake2Desrtoy = 201;
	public const FFStopWatch.TagType GameEngine_LoadPendingGame_WithoutCoroutine = 202;
	public const FFStopWatch.TagType GameEngine_LoadPendingGame_ObjectPoolRepositoryClearAll = 203;
	public const FFStopWatch.TagType GameEngine_LoadGameProcess = 204;
	public const FFStopWatch.TagType GameEngine_UnloadShaderSource = 205;
	public const FFStopWatch.TagType GameEngine_ClearAllLoadedResource = 206;
	public const FFStopWatch.TagType GameEngine_LoadGameScene = 207;
	public const FFStopWatch.TagType VegetationManager_Start = 208;
	public const FFStopWatch.TagType SceneGraphics_Start = 209;
	public const FFStopWatch.TagType Streamer_Start = 210;
	public const FFStopWatch.TagType GameEngine_SetGraphicsQuality = 211;
	public const FFStopWatch.TagType GameEngine_SceneLoaded = 212;
	public const FFStopWatch.TagType GameEngine_AsyncLoadPreloadResource = 213;
	public const FFStopWatch.TagType GameEngine_AsyncLoadPreloadUMAResource = 214;
	public const FFStopWatch.TagType MultiplePlayerGame_OnGameServerJoinMatch = 215;
	public const FFStopWatch.TagType UIInGameScene_OpenHud = 216;
	public const FFStopWatch.TagType GameEngine_PreloadUMA = 217;
	public const FFStopWatch.TagType GameEngine_PreloadBaseUMA = 218;
	public const FFStopWatch.TagType GameEngine_AsyncLoadPreloadAudioResource = 219;
	public const FFStopWatch.TagType GameEngine_GamePreloaded = 220;
	public const FFStopWatch.TagType GameEngine_LoadGameProcess_1 = 221;
	public const FFStopWatch.TagType GameEngine_LoadGameProcess_2 = 222;
	public const FFStopWatch.TagType GameEngine_LoadGameProcess_GameInit = 223;
	public const FFStopWatch.TagType GameEngine_LoadLoadingScene_StartLoadingSceneAsync = 224;
	public const FFStopWatch.TagType GameEngine_LoadLoadingScene_1 = 225;
	public const FFStopWatch.TagType GameEngine_LoadLoadingScene_2 = 226;
	public const FFStopWatch.TagType GameEngine_Graphic_9 = 227;
	public const FFStopWatch.TagType GameEngine_Graphic_10 = 228;
	public const FFStopWatch.TagType GameEngine_LoadPreLoadAudioPure = 229;
	public const FFStopWatch.TagType MultiplePlayerGameMessageHandler_OnMsgPlayerJoin = 230;
	public const FFStopWatch.TagType GameEngine_LoadPreloadResource = 231;
	public const FFStopWatch.TagType GameEngine_LoadPreLoadPure = 232;
	public const FFStopWatch.TagType UIInGameScene_OpenUI = 233;
	public const FFStopWatch.TagType MultiplePlayerGameSendJoinAndReciveJoin = 234;
	public const FFStopWatch.TagType UMAGeneratorBuiltin_GC_Collect = 235;
	public const FFStopWatch.TagType UMAGeneratorBuiltin_Work = 236;
	public const FFStopWatch.TagType UMAGeneratorBuiltin_WorkSync = 237;
	public const FFStopWatch.TagType HttpManager_curReq_Notify = 238;
	public const FFStopWatch.TagType HttpManager_curReq_Deserialize = 239;
	public const FFStopWatch.TagType NetworkMessageDispatcher_MsgHandlerContinueRudp = 240;
	public const FFStopWatch.TagType NetworkMessageDispatcher_MsgHandlerInvoke = 241;
	public const FFStopWatch.TagType UIBaseScene_OpenUI = 242;
	public const FFStopWatch.TagType UIBaseScene_LoadUI = 243;
	public const FFStopWatch.TagType UIBaseScene_InstanceUI = 244;
	public const FFStopWatch.TagType LoadingLevelObjectSyncAction = 245;
	public const FFStopWatch.TagType UILobbyV2Controller_OnUIInit = 246;
	public const FFStopWatch.TagType UILobbyV2Controller_OnNavigationShow = 247;
	public const FFStopWatch.TagType PushNavigation_UILobbyV2Controller = 248;
	public const FFStopWatch.TagType Login_WaitPreload = 249;
	public const FFStopWatch.TagType ConfigData_LoadCSV = 250;
	public const FFStopWatch.TagType UILoadingPrintOpenedUI = 251;
	public const FFStopWatch.TagType OnCabinWaitingStart = 252;
	public const FFStopWatch.TagType GetCabinResource = 253;
	public const FFStopWatch.TagType Player_BuildCharacterImmediatly = 254;
	public const FFStopWatch.TagType AvatarManager_Instant = 255;
	public const FFStopWatch.TagType Player_InitCollider = 256;
	public const FFStopWatch.TagType Player_Init = 257;
	public const FFStopWatch.TagType Player_CreatePlayer_Instant = 258;
	public const FFStopWatch.TagType GcUtil_Collect = 259;
	public const FFStopWatch.TagType MultiplePlayerGameMessageHandler_OnMsgSyncPRIData = 260;
	public const FFStopWatch.TagType NetworkMessageDispatcher_MsgHandlerInvokeSum = 261;
	public const FFStopWatch.TagType UIBlackScreen = 262;
	public const FFStopWatch.TagType UILoading_DestroyImmediate = 263;
	public const FFStopWatch.TagType UILoading_OnDestroy = 264;
	public const FFStopWatch.TagType UnloadUnusedAssets_1 = 265;
	public const FFStopWatch.TagType UnloadUnusedAssets_2 = 266;
	public const FFStopWatch.TagType UnloadUnusedAssets_3 = 267;
	public const FFStopWatch.TagType UnloadUnusedAssets_4 = 268;
	public const FFStopWatch.TagType UnloadUnusedAssets_5 = 269;
	public const FFStopWatch.TagType Test1_Load = 270;
	public const FFStopWatch.TagType Test2_Load = 271;
	public const FFStopWatch.TagType UIBaseView_Dump = 272;
	public const FFStopWatch.TagType NetworkMessageDispatcher_MsgFameEndHandlerInvokeSum = 273;
	public const FFStopWatch.TagType OptionalDownloadOnTimeDelFileWrite = 274;
	public const FFStopWatch.TagType LobbySocialArea_OnSceneLoaded = 275;
}
