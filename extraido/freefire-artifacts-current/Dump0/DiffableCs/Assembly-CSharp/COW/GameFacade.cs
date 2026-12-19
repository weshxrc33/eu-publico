// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class GameFacade // TypeDefIndex: 13530
{

	// Fields
	public static BaseGame CurrentGame; // 0x0
	public static MatchGame CurrentMatchGame; // 0x8
	public const string NO_BLOOD_RESOURCE = "_India";
	public static readonly string KEY_IS_BLACK_BLOOD; // 0x10
	private static readonly string KEY_CUSTOMROOM_IS_BLOOD_SHOW; // 0x18
	private static readonly string KEY_CUSTOMROOM_IS_SAFEZONE_DAMAGE_EFFECT_SHOW; // 0x20
	public static readonly string KEY_DEMAGE_LABELTYPE; // 0x28
	public static readonly string UILOADING; // 0x30
	public static readonly string UIRELOADING; // 0x38
	public static readonly string INDIA_NO_BLOOD_KILL_ICON; // 0x40
	private static BloodType m_bloodType; // 0x48
	private static BloodConfigType m_BloodConfigType; // 0x4C
	public static readonly bool IsPCClient; // 0x50
	public static ulong LocalPlayerUserID; // 0x58
	public static byte RegionID; // 0x60
	public static string RegionName; // 0x68
	public static string NotiRegionName; // 0x70
	public static string LastLoginRegionName; // 0x78
	public static bool UseRegionalGameVar; // 0x80
	public static bool OfflineMode; // 0x81
	public static string m_GameServerAddr; // 0x88
	public static int m_GameServerPort; // 0x90
	public static int GameServerProxyPort; // 0x94
	public static string m_ProxyGameServerAddr; // 0x98
	public static int m_ProxyGameServerPort; // 0xA0
	public static ulong GameServerMatchID; // 0xA8
	public static ulong GameServerServiceMatchID; // 0xB0
	public static string GameServerToken; // 0xB8
	public static string GameServerSecretKey; // 0xC0
	public static string GameServerUDPHeadSecret; // 0xC8
	public static string GameProxyServerSecretKey; // 0xD0
	public static string GameProxyServerUDPHeadSecret; // 0xD8
	public static string DebugNickName; // 0xE0
	public static bool IsMUDP; // 0xE8
	public static bool ReadMultiRegionCSVError; // 0xE9
	public static bool NeedSaveSettingContentLog; // 0xEA
	public static bool ShowReplayFakeLoading; // 0xEB
	private static MapLayer m_GameServerMapLayer; // 0xF0
	private static MapConfigData m_GameServerMapConfigData; // 0xF8
	private static MapConfigData m_LobbySocialAreaMapConfigData; // 0x100
	public static uint GameServerGameModeReconnectCache; // 0x108
	public static uint GameServerMapIDReconnectCache; // 0x10C
	private static uint m_GameServerMapID; // 0x110
	private static uint m_GameServerGameMode; // 0x114
	public static bool isCabinBR; // 0x118
	private static uint m_GameServerSceneLayer; // 0x11C
	public static bool TestModeButton; // 0x120
	public static uint GameServerMatchMode; // 0x124
	public static uint GameServerGroupMode; // 0x128
	public static bool GameServerIsHonorChallenge; // 0x12C
	public static uint GameServerRoomRole; // 0x130
	public static uint GameServerRoomType; // 0x134
	public static bool GameServerCustomRoomFastSafeZone; // 0x138
	public static uint GameServerDifficult; // 0x13C
	public static bool IsGameAdmin; // 0x140
	public static ulong EsportsID; // 0x148
	public static int LastGameReturnToLobbyReason; // 0x150
	public static bool NeedShowLocalColliderAntiHackTips; // 0x154
	public static bool IsReconnect; // 0x155
	public static bool IsReconnectFromLobby; // 0x156
	public static bool IsReconnectWithoutParseToken; // 0x157
	public static bool IsLobbyReconnect; // 0x158
	public static bool IsLobbyRoomMatchReconnect; // 0x159
	public static bool NeedClearReconnectInfo; // 0x15A
	public static bool IsObserver; // 0x15B
	public static bool IsFriendObserver; // 0x15C
	public static bool LastGameNeedReconnect; // 0x15D
	public static string LastGameReturnToLobbyReasonTxt; // 0x160
	public static ulong LastGameNeedReconnectServiceMatchID; // 0x168
	public static uint LastGameReconnectTimes; // 0x170
	public static ulong LastGameReconnectStartMoment; // 0x178
	public static bool LastGameReconnectIsFriendOB; // 0x180
	public static uint LobbyCustomRoomIndex; // 0x184
	public static uint CustomRoomGroupIcon; // 0x188
	public static bool IsROGPhone; // 0x18C
	public static bool IsSpecialPool; // 0x18D
	public static bool IsEmulatorPool; // 0x18E
	public static bool GameMainSceneLoadedByAb; // 0x18F
	public static bool IsUGCGameDataLoadedByRunner; // 0x190
	public static string GameServerUGCGameDataUrl; // 0x198
	public static byte[] GameServerWorkshopModeSettings; // 0x1A0
	public static GOMNMIEHAGH GameServerWorkshopModeSettingsDeserialized; // 0x1A8
	public static string GameServerWorkshopShareCode; // 0x1B0
	public static string GameServerWorkshopOriginalCode; // 0x1B8
	public static string GameServerWorkshopMapName; // 0x1C0
	public static uint GameServerWorkshopResLevelMark; // 0x1C8
	public static LNNELAFKAAI LobbyUGCLoadingResourceState; // 0x1CC
	public static List<ulong> LobbyUGCLoadingUnfinishedPlayers; // 0x1D0
	public static ulong DebugFriendOBTrackingUserID; // 0x1D8
	public static bool GameServerConnected; // 0x1E0
	public static bool IsHighFps; // 0x1E1
	public static string InGameSplitSceneReplaceLabel; // 0x1E8
	[CompilerGenerated]
	private static byte[] <UGCGSGameData_MD5>k__BackingField; // 0x1F0
	[CompilerGenerated]
	private static KLKGABNDALD <UGCGSGameData>k__BackingField; // 0x1F8
	public static UGCResInfo UGCGameResInfoForLocalTest; // 0x200
	public static byte[] UGCGameDataBytesForLocalTest; // 0x208
	public static bool IsUGCDownloadingNotNecessaryResInGame; // 0x210
	public static bool IsMatchStarted; // 0x211
	public static uint LevelVisualStyle; // 0x214
	public static uint GamePlayOpen; // 0x218
	public static uint SpecialModeEventID; // 0x21C
	public static uint GamePattern; // 0x220
	public static bool IsHalfWayJoin; // 0x224
	public static bool IsUGCFriendHalfWayJoin; // 0x225
	public static EQuitGameReason LastUGCGameQuitReason; // 0x228
	public static bool HideLobbyShadow; // 0x22C
	public static float ReplayLobbyBGAnimTimeStamp; // 0x230
	public static bool FirstPlayLobbyBGAnim; // 0x234
	public static bool IsUILobbyInGame; // 0x235
	public static bool NeedStopBGAnimWhenLogin; // 0x236
	public static GameFacade.ELobbyEntryReason LobbyEntryReason; // 0x238
	public static bool HasRunLoginAutoTask; // 0x23C
	private static bool _IsAddicticUser; // 0x23D
	private static bool _IsAddictMatchUser; // 0x23E
	public static string AddicticFloating; // 0x240
	public static ulong AddictAllTime; // 0x248
	public static ulong AddictMatchTime; // 0x250
	public static ulong StartTvTime; // 0x258
	public static ulong FinishTvTime; // 0x260
	public static ulong LastTvTime; // 0x268
	public static bool _DeviceMaxConfirm; // 0x270
	public static uint chessType; // 0x274
	public static uint booyahtimes; // 0x278
	public static uint SuperEmoteJoinPlayRoleNum; // 0x27C
	public static uint BooyahSuperEmoteId; // 0x280
	public static bool ReleaseLightmapMemoryOnUnloading; // 0x284
	public static bool UnloadEmbeddedSceneObjects; // 0x285
	public static bool IsUGCUserEventlogSended; // 0x286
	public static string[] m_WeaponDecreaseBackType; // 0x288
	public static float STREAMING_BAND_RANGE_X; // 0x290
	public static float STREAMING_BAND_RANGE_Y; // 0x294
	public static float STREAMING_BAND_RANGE_Z; // 0x298
	public static bool NeedReloadCSVDataToMemory; // 0x29C
	public static List<CSVBaseData> VersionGameVar; // 0x2A0
	public static bool IsCloseScreenShotWnd; // 0x2A8
	public static bool IsCloseSaveImageWnd; // 0x2A9
	public static bool NeedRejoinWorldChannel; // 0x2AA
	public static bool NeedRejoinNewbieChannel; // 0x2AB
	public static bool NeedToLoadMPScene; // 0x2AC
	public static bool IsFinishFirstGotoLobbyAfterLogin; // 0x2AD
	public static ulong ShardKey; // 0x2B0
	public static bool LobbySocialAreaMatchSucc; // 0x2B8
	public static string SettingLanguageToCollectionQuickChatData; // 0x2C0
	public static DevSpecWhitelistData VersionWhitelistData; // 0x2C8
	public static DeviceWhiteListSpecialData VersionWhitelistSpData; // 0x2D0
	private static PerformacneMonitor m_BattlePerfMonitor; // 0x2D8
	private static bool m_CheckUnregister; // 0x2E0
	private static int s_UseNewRunning; // 0x2E4
	public static bool IsGroupUIOpen; // 0x2E8
	public static bool IsHCGroupUIOpen; // 0x2E9
	public const float DEFAULT_TIME_SCALE = 1;
	private static bool s_ugcInGameMatchmakingPendingEnterNextMatch; // 0x2EA
	private const float UGC_INGAME_MATCHMAKING_SUSS_WAIT_SEC = 8;
	private static uint s_ugcInGameMatchmakingSussWaitDelayCallId; // 0x2EC
	private static bool m_iceWallMakerState; // 0x2F0
	private static int m_KillCamFrameCount; // 0x2F4
	private static int m_ExecuteSkillFrameCount; // 0x2F8
	private static int m_ExtendCount; // 0x2FC
	public static bool IsOnEighthLand; // 0x300
	private static int m_OnEighthLandFrameCount; // 0x304
	private static UIModelWeaponProficiency m_UIModelWeaponProficiency; // 0x308
	private static UIModelWishList m_UIModelWishList; // 0x310
	private static UIModelNewVault m_UIModelNewVault; // 0x318
	private static UIModelMatch m_UIModelMatch; // 0x320
	private static UIModelSpectator m_UIModelSpectator; // 0x328
	private static UIModelCollection m_UIModelCollection; // 0x330
	private static UIModelOptionalDownload m_ModelOptionalDownload; // 0x338
	private static UIModelStoreBox m_UIModelStoreBox; // 0x340
	private static UIModelFriends m_UIModelFriends; // 0x348
	private static UIModelLobbySocial m_UIModelLobbySocial; // 0x350
	private static UIModelRole m_modelRole; // 0x358
	private static UIModelPrime m_modelPrime; // 0x360
	private static UIModelGameAssistantIntroduction m_UIModelGameAssistantIntroduction; // 0x368
	[CompilerGenerated]
	private static uint <ResourceLoadCount>k__BackingField; // 0x370
	public static bool HasPlayedFirstGameFlag; // 0x374
	public static bool HasFirstGameLandFlag; // 0x375
	private static bool openingMovieRegionEnable; // 0x376
	private static bool m_EmulatorChecked; // 0x377
	private static bool m_IsEmulator; // 0x378
	private static bool m_InitSocialVoiceSet; // 0x379
	private static bool EnableSocialVoice; // 0x37A
	public static ulong NewVersionStartTime; // 0x380
	public static ulong OldVersionEndTime; // 0x388
	public static bool IsLatestReleaseVersionByVersionList; // 0x390
	public static bool IsLatestReleaseVersionByServer; // 0x391
	private static List<uint> m_ListPreCloseTime; // 0x398
	private static int[] m_SaveInstructItemTypes; // 0x3A0
	public static bool BotAgentEnabledInGame; // 0x3A8
	private const string DebugCSRandomEventAffixIDsKey = "CSRandomEventDebugAffixIDs";
	private const int DebugCSRandomEventAffixIDsMaxCount = 32;
	private static readonly string m_ShowGetOffSlideGuideKey; // 0x3B0
	public static bool LoginDescGetAccountSwitch; // 0x3B8
	public static float PacketLossRateForEditorTest; // 0x3BC
	public static bool IsDefault3DLobby; // 0x3C0
	public static bool IsSocialLobbyRoom; // 0x3C1
	public static GameFacade.ESocialLobbyState SocialLobbyState; // 0x3C4

	// Properties
	public static string GameServerAddr { get; set; }
	public static int GameServerPort { get; set; }
	public static string ProxyGameServerAddr { get; set; }
	public static int ProxyGameServerPort { get; set; }
	public static bool IsCameraMode { get; set; }
	public static bool IsCameraModeZooming { get; set; }
	public static bool IsInVerticalCameraMode { get; set; }
	public static bool IsInFreeViewMode { get; set; }
	public static bool IsLocalPlayerHideByCameraMode { get; set; }
	public static bool IsTeammateHideByCameraMode { get; set; }
	public static bool IsEnemyHideByCameraMode { get; set; }
	public static bool CanShowEnemyToggleInCameraMode { get; }
	public static MapLayer GameServerMapLayer { get; }
	public static MapConfigData GameServerMapConfigData { get; }
	public static uint GameServerMapID { get; set; }
	public static uint GameServerGameMode { get; set; }
	public static uint GameServerSceneLayer { get; set; }
	public static byte[] UGCGSGameData_MD5 { get; set; }
	public static KLKGABNDALD UGCGSGameData { get; set; }
	public static PerformacneMonitor BattleGamePerfMonitor { get; }
	public static bool CheckUnregister { get; set; }
	public static int UseNewRunning { get; set; }
	public static bool UseBooyahEmote { get; set; }
	public static bool ReplaceBooyahEmote { get; set; }
	public static uint DefaultFollowEmoteItemId { get; set; }
	public static bool IsDebtUser { get; }
	public static bool IsAddicticUser { get; set; }
	public static bool DeviceMaxConfirm { get; set; }
	public static bool IsAddicticMatchUser { get; set; }
	public static bool IsUsePCWaitingRoomRankUI { get; }
	public static bool IsUGCDebuggerMode { get; }
	public static UIModelWeaponProficiency UIModelWeaponProficiency { get; }
	public static UIModelWishList UIModelWishList { get; }
	public static UIModelNewVault UIModelNewVault { get; }
	public static UIModelMatch UIModelMatch { get; }
	public static UIModelSpectator UIModelSpectator { get; }
	public static UIModelCollection UIModelCollection { get; }
	public static UIModelOptionalDownload ModelOptionalDownload { get; }
	public static UIModelStoreBox UIModelStoreBox { get; }
	public static UIModelFriends UIModelFriends { get; }
	public static UIModelLobbySocial UIModelLobbySocial { get; }
	public static UIModelRole UIModelRole { get; }
	public static UIModelPrime UIModelPrime { get; }
	public static UIModelGameAssistantIntroduction UIModelGameAssistantIntroduction { get; }
	public static uint ResourceLoadCount { get; set; }
	public static bool IsFriendDamage { get; }
	public static bool IsHardCore { get; }
	public static NDBAPALGBFN SelectedGameMode { get; }
	public static bool IsCompatibleLogin { get; }
	public static bool IsDuringDuoVersion { get; }
	public static bool IsLatestReleaseVersion { get; }
	public static List<uint> ListPreCloseTime { get; }
	public static bool UseExtremeOpt { get; }

	// Methods

	// RVA: 0x5DAF680 Offset: 0x5DAF680 VA: 0x5DAF680
	public static string get_GameServerAddr() { }

	// RVA: 0x5DAF724 Offset: 0x5DAF724 VA: 0x5DAF724
	public static void set_GameServerAddr(string value) { }

	// RVA: 0x5DAF888 Offset: 0x5DAF888 VA: 0x5DAF888
	public static int get_GameServerPort() { }

	// RVA: 0x5DAF92C Offset: 0x5DAF92C VA: 0x5DAF92C
	public static void set_GameServerPort(int value) { }

	// RVA: 0x5DAFAB4 Offset: 0x5DAFAB4 VA: 0x5DAFAB4
	public static string get_ProxyGameServerAddr() { }

	// RVA: 0x5DAFB58 Offset: 0x5DAFB58 VA: 0x5DAFB58
	public static void set_ProxyGameServerAddr(string value) { }

	// RVA: 0x5DAFCBC Offset: 0x5DAFCBC VA: 0x5DAFCBC
	public static int get_ProxyGameServerPort() { }

	// RVA: 0x5DAFD60 Offset: 0x5DAFD60 VA: 0x5DAFD60
	public static void set_ProxyGameServerPort(int value) { }

	// RVA: 0x5DAFEE8 Offset: 0x5DAFEE8 VA: 0x5DAFEE8
	public static bool get_IsCameraMode() { }

	// RVA: 0x5DB00E0 Offset: 0x5DB00E0 VA: 0x5DB00E0
	public static void set_IsCameraMode(bool value) { }

	// RVA: 0x5DB0190 Offset: 0x5DB0190 VA: 0x5DB0190
	public static bool get_IsCameraModeZooming() { }

	// RVA: 0x5DB0240 Offset: 0x5DB0240 VA: 0x5DB0240
	public static void set_IsCameraModeZooming(bool value) { }

	// RVA: 0x5DB02F0 Offset: 0x5DB02F0 VA: 0x5DB02F0
	public static bool get_IsInVerticalCameraMode() { }

	// RVA: 0x5DB03A0 Offset: 0x5DB03A0 VA: 0x5DB03A0
	public static void set_IsInVerticalCameraMode(bool value) { }

	// RVA: 0x5DB0450 Offset: 0x5DB0450 VA: 0x5DB0450
	public static bool get_IsInFreeViewMode() { }

	// RVA: 0x5DB0500 Offset: 0x5DB0500 VA: 0x5DB0500
	public static void set_IsInFreeViewMode(bool value) { }

	// RVA: 0x5DB05B0 Offset: 0x5DB05B0 VA: 0x5DB05B0
	public static bool get_IsLocalPlayerHideByCameraMode() { }

	// RVA: 0x5DB0660 Offset: 0x5DB0660 VA: 0x5DB0660
	public static void set_IsLocalPlayerHideByCameraMode(bool value) { }

	// RVA: 0x5DB0710 Offset: 0x5DB0710 VA: 0x5DB0710
	public static bool get_IsTeammateHideByCameraMode() { }

	// RVA: 0x5DB07C0 Offset: 0x5DB07C0 VA: 0x5DB07C0
	public static void set_IsTeammateHideByCameraMode(bool value) { }

	// RVA: 0x5DB0870 Offset: 0x5DB0870 VA: 0x5DB0870
	public static bool get_IsEnemyHideByCameraMode() { }

	// RVA: 0x5DB0920 Offset: 0x5DB0920 VA: 0x5DB0920
	public static void set_IsEnemyHideByCameraMode(bool value) { }

	// RVA: 0x5DB09D0 Offset: 0x5DB09D0 VA: 0x5DB09D0
	public static bool get_CanShowEnemyToggleInCameraMode() { }

	// RVA: 0x5DB0A80 Offset: 0x5DB0A80 VA: 0x5DB0A80
	public static bool CheckVisibleByCameraMode(HMGPJFPFGNN playerID) { }

	// RVA: 0x5DB0B6C Offset: 0x5DB0B6C VA: 0x5DB0B6C
	public static bool IsCameraModeEnable() { }

	// RVA: 0x5DB0E14 Offset: 0x5DB0E14 VA: 0x5DB0E14
	public static bool IsCustomRoomTakePhotoDisabled() { }

	// RVA: 0x5DB1108 Offset: 0x5DB1108 VA: 0x5DB1108
	public static bool IsFullCameraModeGameMode() { }

	// RVA: 0x5DB11AC Offset: 0x5DB11AC VA: 0x5DB11AC
	public static MapLayer get_GameServerMapLayer() { }

	// RVA: 0x5DB1250 Offset: 0x5DB1250 VA: 0x5DB1250
	public static void ClearLobbySocialAreaMapConfigData() { }

	// RVA: 0x5DB12E8 Offset: 0x5DB12E8 VA: 0x5DB12E8
	public static MapConfigData get_GameServerMapConfigData() { }

	// RVA: 0x5DB1644 Offset: 0x5DB1644 VA: 0x5DB1644
	private static void RefreshMapConfig() { }

	// RVA: 0x5DB18B0 Offset: 0x5DB18B0 VA: 0x5DB18B0
	private static void RefreshMapLayer() { }

	// RVA: 0x5DB19F4 Offset: 0x5DB19F4 VA: 0x5DB19F4
	public static void PreloadGlooWorldRes() { }

	// RVA: 0x5DB23CC Offset: 0x5DB23CC VA: 0x5DB23CC
	private static void OnAsyncPreLoaded(uint ticket, bool succeeded, Object resObj) { }

	// RVA: 0x5DB1768 Offset: 0x5DB1768 VA: 0x5DB1768
	public static uint get_GameServerMapID() { }

	// RVA: 0x5DB243C Offset: 0x5DB243C VA: 0x5DB243C
	public static void set_GameServerMapID(uint value) { }

	// RVA: 0x5DB180C Offset: 0x5DB180C VA: 0x5DB180C
	public static uint get_GameServerGameMode() { }

	// RVA: 0x5DB24E8 Offset: 0x5DB24E8 VA: 0x5DB24E8
	public static void set_GameServerGameMode(uint value) { }

	// RVA: 0x5DB25E4 Offset: 0x5DB25E4 VA: 0x5DB25E4
	public static uint get_GameServerSceneLayer() { }

	// RVA: 0x5DB2688 Offset: 0x5DB2688 VA: 0x5DB2688
	public static void set_GameServerSceneLayer(uint value) { }

	[CompilerGenerated]
	// RVA: 0x5DB2734 Offset: 0x5DB2734 VA: 0x5DB2734
	public static byte[] get_UGCGSGameData_MD5() { }

	[CompilerGenerated]
	// RVA: 0x5DB27B0 Offset: 0x5DB27B0 VA: 0x5DB27B0
	private static void set_UGCGSGameData_MD5(byte[] value) { }

	[CompilerGenerated]
	// RVA: 0x5DB2820 Offset: 0x5DB2820 VA: 0x5DB2820
	public static KLKGABNDALD get_UGCGSGameData() { }

	[CompilerGenerated]
	// RVA: 0x5DB289C Offset: 0x5DB289C VA: 0x5DB289C
	private static void set_UGCGSGameData(KLKGABNDALD value) { }

	// RVA: 0x5DB290C Offset: 0x5DB290C VA: 0x5DB290C
	public static void SetUGCGSGameData(KLKGABNDALD gameData, byte[] md5) { }

	// RVA: 0x5DB2A54 Offset: 0x5DB2A54 VA: 0x5DB2A54
	public static PerformacneMonitor get_BattleGamePerfMonitor() { }

	// RVA: 0x5DB2B7C Offset: 0x5DB2B7C VA: 0x5DB2B7C
	public static void RefreshStreamerSize() { }

	// RVA: 0x5DB2C8C Offset: 0x5DB2C8C VA: 0x5DB2C8C
	public static void ToggleAllCameraUI() { }

	// RVA: 0x5DB3168 Offset: 0x5DB3168 VA: 0x5DB3168
	public static bool IsBackDecreaseWeaponType(int WeaponType) { }

	// RVA: 0x5DB32E8 Offset: 0x5DB32E8 VA: 0x5DB32E8
	public static bool get_CheckUnregister() { }

	// RVA: 0x5DB338C Offset: 0x5DB338C VA: 0x5DB338C
	public static void set_CheckUnregister(bool value) { }

	// RVA: 0x5DB3438 Offset: 0x5DB3438 VA: 0x5DB3438
	public static int get_UseNewRunning() { }

	// RVA: 0x5DB358C Offset: 0x5DB358C VA: 0x5DB358C
	public static void set_UseNewRunning(int value) { }

	// RVA: 0x5DB3678 Offset: 0x5DB3678 VA: 0x5DB3678
	public static void DeleteUseNewRunningKey() { }

	// RVA: 0x5DB3768 Offset: 0x5DB3768 VA: 0x5DB3768
	public static bool get_UseBooyahEmote() { }

	// RVA: 0x5DB381C Offset: 0x5DB381C VA: 0x5DB381C
	public static void set_UseBooyahEmote(bool value) { }

	// RVA: 0x5DB38FC Offset: 0x5DB38FC VA: 0x5DB38FC
	public static bool get_ReplaceBooyahEmote() { }

	// RVA: 0x5DB39B0 Offset: 0x5DB39B0 VA: 0x5DB39B0
	public static void set_ReplaceBooyahEmote(bool value) { }

	// RVA: 0x5DB3A90 Offset: 0x5DB3A90 VA: 0x5DB3A90
	public static uint get_DefaultFollowEmoteItemId() { }

	// RVA: 0x5DB3B9C Offset: 0x5DB3B9C VA: 0x5DB3B9C
	public static void set_DefaultFollowEmoteItemId(uint value) { }

	// RVA: 0x5DB3CA8 Offset: 0x5DB3CA8 VA: 0x5DB3CA8
	public static void ClearManualFollowEmoteDefaultIfRemovedFromWheel(UIModelInventory inventory) { }

	// RVA: 0x5DB3D80 Offset: 0x5DB3D80 VA: 0x5DB3D80
	public static bool IsFollowEmoteMode() { }

	// RVA: 0x5DB3F20 Offset: 0x5DB3F20 VA: 0x5DB3F20
	public static bool IsFollowEmoteHudClosed() { }

	// RVA: 0x5DB3FB8 Offset: 0x5DB3FB8 VA: 0x5DB3FB8
	public static bool CanShowFollowEmoteHud() { }

	// RVA: 0x5DB4218 Offset: 0x5DB4218 VA: 0x5DB4218
	public static bool CanShowEnemyFollowMoveEmoteToLocalViewer() { }

	// RVA: 0x5DB4588 Offset: 0x5DB4588 VA: 0x5DB4588
	public static bool get_IsDebtUser() { }

	// RVA: 0x5DB4634 Offset: 0x5DB4634 VA: 0x5DB4634
	public static bool get_IsAddicticUser() { }

	// RVA: 0x5DB46D8 Offset: 0x5DB46D8 VA: 0x5DB46D8
	public static void set_IsAddicticUser(bool value) { }

	// RVA: 0x5DB4784 Offset: 0x5DB4784 VA: 0x5DB4784
	public static bool get_DeviceMaxConfirm() { }

	// RVA: 0x5DB4828 Offset: 0x5DB4828 VA: 0x5DB4828
	public static void set_DeviceMaxConfirm(bool value) { }

	// RVA: 0x5DB48D4 Offset: 0x5DB48D4 VA: 0x5DB48D4
	public static bool get_IsAddicticMatchUser() { }

	// RVA: 0x5DB4978 Offset: 0x5DB4978 VA: 0x5DB4978
	public static void set_IsAddicticMatchUser(bool value) { }

	// RVA: 0x5DB4A24 Offset: 0x5DB4A24 VA: 0x5DB4A24
	public static bool get_IsUsePCWaitingRoomRankUI() { }

	// RVA: 0x5DB4AC8 Offset: 0x5DB4AC8 VA: 0x5DB4AC8
	public static void Cleanup() { }

	// RVA: 0x5DB4BA0 Offset: 0x5DB4BA0 VA: 0x5DB4BA0
	public static void SetCurrentGame(BaseGame game) { }

	// RVA: 0x5DB508C Offset: 0x5DB508C VA: 0x5DB508C
	public static UICOWBaseScene CurrentUIScene() { }

	// RVA: 0x5DB51A4 Offset: 0x5DB51A4 VA: 0x5DB51A4
	public static UIFrontEndScene CurrentFrontEndScene() { }

	// RVA: 0x5DB5280 Offset: 0x5DB5280 VA: 0x5DB5280
	public static UIAvatarWindowController GetFrontEndSceneAvatarWnd() { }

	// RVA: 0x5DB5324 Offset: 0x5DB5324 VA: 0x5DB5324
	public static UIInGameScene CurrentInGameUIScene() { }

	// RVA: 0x5DB5400 Offset: 0x5DB5400 VA: 0x5DB5400
	public static bool IsInGameUIScene() { }

	// RVA: 0x5DB54DC Offset: 0x5DB54DC VA: 0x5DB54DC
	public static PIPCPNCPOKF GetBuffHUDDataByUID(ulong uid) { }

	// RVA: 0x5DB55B4 Offset: 0x5DB55B4 VA: 0x5DB55B4
	public static PIPCPNCPOKF GetSpecatorBuffHUDDataByUID(ulong uid, HMGPJFPFGNN playerID) { }

	// RVA: 0x5DB56BC Offset: 0x5DB56BC VA: 0x5DB56BC
	public static List<PIPCPNCPOKF> GetAllSpectatorBuffHUDDataByPlayerID(HMGPJFPFGNN playerID) { }

	// RVA: 0x5DB57AC Offset: 0x5DB57AC VA: 0x5DB57AC
	public static GNHIAAEGGMD GetBuffHUDCustomVFXDataByUID(ulong uid) { }

	// RVA: 0x5DB5884 Offset: 0x5DB5884 VA: 0x5DB5884
	public static void RefreshAllDebuffList() { }

	// RVA: 0x5DB594C Offset: 0x5DB594C VA: 0x5DB594C
	public static List<Player.HHGFFNFHCGI> GetAllDebuffDataList() { }

	[IDTag(0)]
	// RVA: 0x5DB5A18 Offset: 0x5DB5A18 VA: 0x5DB5A18
	public static bool IsCurrentWeaponSkinGunBuff() { }

	[IDTag(1)]
	// RVA: 0x5DB5D4C Offset: 0x5DB5D4C VA: 0x5DB5D4C
	public static bool IsCurrentWeaponSkinGunBuff(uint behaviorID) { }

	// RVA: 0x5DB5F38 Offset: 0x5DB5F38 VA: 0x5DB5F38
	public static bool UsePlayerUpMiniMap() { }

	// RVA: 0x5DB5FF8 Offset: 0x5DB5FF8 VA: 0x5DB5FF8
	public static UIForceTutorialGameScene ForceTutorialGameUIScene() { }

	// RVA: 0x5DB60D4 Offset: 0x5DB60D4 VA: 0x5DB60D4
	public static UITutorialCSGameScene TutorialCSGameUIScene() { }

	// RVA: 0x5DB61B0 Offset: 0x5DB61B0 VA: 0x5DB61B0
	public static UICollectionTrialScene CollectionTrialUIScene() { }

	// RVA: 0x5DB628C Offset: 0x5DB628C VA: 0x5DB628C
	public static TimeService CurrentGameTimer() { }

	// RVA: 0x5DB6324 Offset: 0x5DB6324 VA: 0x5DB6324
	public static void SetTimeScale(float scale = 1) { }

	// RVA: 0x5DB6380 Offset: 0x5DB6380 VA: 0x5DB6380
	public static void ResetTimeScale() { }

	// RVA: 0x5DB30D0 Offset: 0x5DB30D0 VA: 0x5DB30D0
	public static EventDispatcher CurrentGameEventDispatcher() { }

	// RVA: 0x5DB63C8 Offset: 0x5DB63C8 VA: 0x5DB63C8
	public static TimeService CurrentGameSimulationTimer() { }

	// RVA: 0x5DB6460 Offset: 0x5DB6460 VA: 0x5DB6460
	public static float CurrentGameFixedDeltaTime() { }

	// RVA: 0x5DB6500 Offset: 0x5DB6500 VA: 0x5DB6500
	public static LOBEEKHDMFE CurrentAvatarAttributeManager() { }

	// RVA: 0x5DB6648 Offset: 0x5DB6648 VA: 0x5DB6648
	public static BHJGCMGBBGL CurrentOniQuestManager() { }

	// RVA: 0x5DB67A4 Offset: 0x5DB67A4 VA: 0x5DB67A4
	public static GGDEDFFNGLK CurrentDeadLootBoardManager() { }

	// RVA: 0x5DB68EC Offset: 0x5DB68EC VA: 0x5DB68EC
	public static AFDNBPBJHOH GetAdminAbuseManager() { }

	// RVA: 0x5DB6A34 Offset: 0x5DB6A34 VA: 0x5DB6A34
	public static FBMNONFAKIN CurrentCSRandomBuffManager() { }

	// RVA: 0x5DB6B7C Offset: 0x5DB6B7C VA: 0x5DB6B7C
	public static IFLNDGOOGEJ GetSpecialCSEnv() { }

	// RVA: 0x5DB6CF0 Offset: 0x5DB6CF0 VA: 0x5DB6CF0
	public static GBBAGBLMGBH CurrentCSChooseSkillManager() { }

	// RVA: 0x5DB6E48 Offset: 0x5DB6E48 VA: 0x5DB6E48
	public static bool IsEnableDualSkill() { }

	// RVA: 0x5DB6EF0 Offset: 0x5DB6EF0 VA: 0x5DB6EF0
	public static bool IsInChooseSkillPhase() { }

	// RVA: 0x5DB704C Offset: 0x5DB704C VA: 0x5DB704C
	public static bool IsRecoverEpForbiddenMatchPhase() { }

	// RVA: 0x5DB7154 Offset: 0x5DB7154 VA: 0x5DB7154
	public static KIHJILMDHKM GetVerticleViewBuffGenerator() { }

	// RVA: 0x5DAFF98 Offset: 0x5DAFF98 VA: 0x5DAFF98
	public static HHINIDMHHNH CurrentCameraModeManager() { }

	// RVA: 0x5DB729C Offset: 0x5DB729C VA: 0x5DB729C
	public static FPPHJPPDHAJ CurrentZoneObjectManager() { }

	// RVA: 0x5DB73E4 Offset: 0x5DB73E4 VA: 0x5DB73E4
	public static LPLGGKDIGIF CurrentLevelObjectManager() { }

	// RVA: 0x5DB752C Offset: 0x5DB752C VA: 0x5DB752C
	public static BJCCBEEOHEO CurrentMetaManager() { }

	// RVA: 0x5DB7674 Offset: 0x5DB7674 VA: 0x5DB7674
	public static GLDEJHDFNOK CurrentInGameShopManager() { }

	// RVA: 0x5DB0C30 Offset: 0x5DB0C30 VA: 0x5DB0C30
	public static GameModeSetting CurrentGameModeSetting() { }

	// RVA: 0x5DB776C Offset: 0x5DB776C VA: 0x5DB776C
	public static bool IsUGCEnabledInGame() { }

	// RVA: 0x5DB7978 Offset: 0x5DB7978 VA: 0x5DB7978
	public static bool IsGamePaused() { }

	// RVA: 0x5DB4E58 Offset: 0x5DB4E58 VA: 0x5DB4E58
	public static bool IsLobbyGameType(ELobbyGameType lobbyGameType) { }

	// RVA: 0x5DB44E0 Offset: 0x5DB44E0 VA: 0x5DB44E0
	public static bool IsLobbySocialAreaMode() { }

	// RVA: 0x5DB7AD8 Offset: 0x5DB7AD8 VA: 0x5DB7AD8
	public static bool IsLobbySocialAreaArenaRelatedState() { }

	// RVA: 0x5DB7BF4 Offset: 0x5DB7BF4 VA: 0x5DB7BF4
	public static bool IsLobbySocialAreaArenaMatchBlocked() { }

	// RVA: 0x5DB7D10 Offset: 0x5DB7D10 VA: 0x5DB7D10
	public static void ShowLobbySocialAreaArenaBlockedTips() { }

	// RVA: 0x5DB7DE4 Offset: 0x5DB7DE4 VA: 0x5DB7DE4
	public static void TrySelectLobbySocialAreaInteractionTarget(Player target, EventLogger.ESocialHubPersonalInfoTriggerSource source) { }

	// RVA: 0x5DB7F50 Offset: 0x5DB7F50 VA: 0x5DB7F50
	public static HGLGCJPLLHH CurrentMatch() { }

	// RVA: 0x5DB8118 Offset: 0x5DB8118 VA: 0x5DB8118
	public static bool CurrentMatchHasBot() { }

	// RVA: 0x5DB826C Offset: 0x5DB826C VA: 0x5DB826C
	public static ulong GetLocalPlayerUserID() { }

	// RVA: 0x5DB8310 Offset: 0x5DB8310 VA: 0x5DB8310
	public static ONIFEDDFOOH CurrentLocalPawn() { }

	// RVA: 0x5DB5B98 Offset: 0x5DB5B98 VA: 0x5DB5B98
	public static Player GetLocalPlayerOrObServer() { }

	// RVA: 0x5DB8C6C Offset: 0x5DB8C6C VA: 0x5DB8C6C
	public static bool IsLocalTeammate(Player player) { }

	// RVA: 0x5DB906C Offset: 0x5DB906C VA: 0x5DB906C
	public static bool IsLocalTeammateIncludeDead(Player player) { }

	// RVA: 0x5DB939C Offset: 0x5DB939C VA: 0x5DB939C
	public static bool IsLocalPlayerOrObServerFPPMode() { }

	// RVA: 0x5DB94A4 Offset: 0x5DB94A4 VA: 0x5DB94A4
	public static bool IsFPPOrUGCGameMode() { }

	// RVA: 0x5DB9760 Offset: 0x5DB9760 VA: 0x5DB9760
	public static bool NeedLoadFPPConfigWhenEnterGame() { }

	// RVA: 0x5DB83E4 Offset: 0x5DB83E4 VA: 0x5DB83E4
	public static Player CurrentLocalPlayer() { }

	// RVA: 0x5DB9864 Offset: 0x5DB9864 VA: 0x5DB9864
	public static AttackableEntity GetPlayerByIDIncludePendingReviveOrMatchAI(HMGPJFPFGNN playerID) { }

	// RVA: 0x5DB99C0 Offset: 0x5DB99C0 VA: 0x5DB99C0
	public static PlayerWereWolves CurrentLocalWereWolvesPlayer() { }

	// RVA: 0x5DB9A9C Offset: 0x5DB9A9C VA: 0x5DB9A9C
	public static Player CurrentLocalPlayerWithPending() { }

	// RVA: 0x5DB9CA4 Offset: 0x5DB9CA4 VA: 0x5DB9CA4
	public static HMGPJFPFGNN CurrentLocalPlayerID() { }

	// RVA: 0x5DB9EA4 Offset: 0x5DB9EA4 VA: 0x5DB9EA4
	public static Player GetLocalDeadGhostOwnerPlayer() { }

	// RVA: 0x5DB9254 Offset: 0x5DB9254 VA: 0x5DB9254
	public static Player GetViewingDeadGhostOwnerPlayer() { }

	// RVA: 0x5DBA050 Offset: 0x5DBA050 VA: 0x5DBA050
	public static HMGPJFPFGNN GetViewingDeadGhostOwnerPlayerId() { }

	// RVA: 0x5DBA1AC Offset: 0x5DBA1AC VA: 0x5DBA1AC
	public static bool TryGetLocalViewPosition(out Vector3 position) { }

	// RVA: 0x5DBA4A8 Offset: 0x5DBA4A8 VA: 0x5DBA4A8
	public static uint CurrentLocalPlayerTeamIndex() { }

	// RVA: 0x5DBA654 Offset: 0x5DBA654 VA: 0x5DBA654
	public static MatchTeam CurrentLocalTeam() { }

	// RVA: 0x5DBA858 Offset: 0x5DBA858 VA: 0x5DBA858
	public static Player GetLocalTeammateByTeamIndex(int teamIndex) { }

	// RVA: 0x5DB8590 Offset: 0x5DB8590 VA: 0x5DB8590
	public static GDKBIHNOKBH CurrentLocalObserver() { }

	// RVA: 0x5DBAB40 Offset: 0x5DBAB40 VA: 0x5DBAB40
	public static bool IsReplayDeadGhostView() { }

	// RVA: 0x5DBABE4 Offset: 0x5DBABE4 VA: 0x5DBABE4
	public static GDKBIHNOKBH GetLocalObserverNotRoomSpectator() { }

	// RVA: 0x5DBAC8C Offset: 0x5DBAC8C VA: 0x5DBAC8C
	public static DICMNNPIHPD GetObserverAssistantManager() { }

	// RVA: 0x5DB873C Offset: 0x5DB873C VA: 0x5DB873C
	public static KDDNKHOINLM CurrentLocalSpectator() { }

	// RVA: 0x5DBAD48 Offset: 0x5DBAD48 VA: 0x5DBAD48
	public static Player GetLocalPlayerOrObserverTarget() { }

	// RVA: 0x5DBAEF0 Offset: 0x5DBAEF0 VA: 0x5DBAEF0
	public static bool TryGetReplayOrKillCamViewTeamId(out int teamId) { }

	// RVA: 0x5DBB070 Offset: 0x5DBB070 VA: 0x5DBB070
	public static Player GetReplayOrKillCamViewPlayer() { }

	// RVA: 0x5DBB474 Offset: 0x5DBB474 VA: 0x5DBB474
	private static bool IsReplayOrKillCamState() { }

	// RVA: 0x5DBB550 Offset: 0x5DBB550 VA: 0x5DBB550
	public static HMGPJFPFGNN GetLocalPlayerOrObserverTargetId() { }

	// RVA: 0x5DBB6AC Offset: 0x5DBB6AC VA: 0x5DBB6AC
	public static bool IsLocalPlayerOrObserverTarget(HMGPJFPFGNN playerID) { }

	// RVA: 0x5DBB7C4 Offset: 0x5DBB7C4 VA: 0x5DBB7C4
	public static bool IsLocalPlayerOrObserverTargetTeammate(HMGPJFPFGNN playerID) { }

	// RVA: 0x5DBBB2C Offset: 0x5DBBB2C VA: 0x5DBBB2C
	public static SceneEditFocus CurrentSceneEditFocus() { }

	// RVA: 0x5DBBCB4 Offset: 0x5DBBCB4 VA: 0x5DBBCB4
	public static SceneEditAgent CurrentSceneEditAgent() { }

	// RVA: 0x5DBBE3C Offset: 0x5DBBE3C VA: 0x5DBBE3C
	public static SceneEditResourceShopManager CurrentResourceShopManager() { }

	// RVA: 0x5DBBFC4 Offset: 0x5DBBFC4 VA: 0x5DBBFC4
	public static WorkshopPrefabItemManager CurrentPrefabItemManager() { }

	// RVA: 0x5DBC14C Offset: 0x5DBC14C VA: 0x5DBC14C
	public static BEGMFKCIIBO CurrentAsyncLoadManager() { }

	// RVA: 0x5DBC2E0 Offset: 0x5DBC2E0 VA: 0x5DBC2E0
	public static BNOIPMIBMLF CurrentSceneEditGame() { }

	// RVA: 0x5DBC41C Offset: 0x5DBC41C VA: 0x5DBC41C
	public static bool IsCurrentSceneEditGameInEditPhase() { }

	// RVA: 0x5DB95C8 Offset: 0x5DB95C8 VA: 0x5DB95C8
	public static bool IsSceneEditGame() { }

	// RVA: 0x5DBC588 Offset: 0x5DBC588 VA: 0x5DBC588
	public static bool IsCurrentUGCInGameMatchmaking() { }

	// RVA: 0x5DBC79C Offset: 0x5DBC79C VA: 0x5DBC79C
	public static void MarkUGCInGameMatchmakingPendingEnterNextMatch() { }

	// RVA: 0x5DBCA64 Offset: 0x5DBCA64 VA: 0x5DBCA64
	public static void ClearUGCInGameMatchmakingPendingEnterNextMatch() { }

	// RVA: 0x5DBCB98 Offset: 0x5DBCB98 VA: 0x5DBCB98
	public static bool IsUGCInGameMatchmakingPendingEnterNextMatch() { }

	// RVA: 0x5DBCC3C Offset: 0x5DBCC3C VA: 0x5DBCC3C
	public static bool IsWaitingUGCInGameMatchmakingSuss() { }

	// RVA: 0x5DBCCD4 Offset: 0x5DBCCD4 VA: 0x5DBCCD4
	public static void BeginWaitUGCInGameMatchmakingSuss() { }

	// RVA: 0x5DBC898 Offset: 0x5DBC898 VA: 0x5DBC898
	public static void CancelWaitUGCInGameMatchmakingSuss() { }

	// RVA: 0x5DBD01C Offset: 0x5DBD01C VA: 0x5DBD01C
	public static bool AbortWaitUGCInGameMatchmakingSussAndLeave() { }

	// RVA: 0x5DBCF30 Offset: 0x5DBCF30 VA: 0x5DBCF30
	private static void OnUGCInGameMatchmakingSussWaitTimeout() { }

	// RVA: 0x5DBD0F0 Offset: 0x5DBD0F0 VA: 0x5DBD0F0
	private static void LeaveAfterUGCInGameMatchmakingSussWaitFailed() { }

	// RVA: 0x5DBD3B4 Offset: 0x5DBD3B4 VA: 0x5DBD3B4
	public static bool HasCustomLevelObjectEditor(string logTitle) { }

	// RVA: 0x5DBD464 Offset: 0x5DBD464 VA: 0x5DBD464
	public static EFPAIPBFPCG CurrentSceneBuilder() { }

	// RVA: 0x5DBD7B4 Offset: 0x5DBD7B4 VA: 0x5DBD7B4
	public static UGCMiniMapMgr CurrentUGCMiniMap() { }

	// RVA: 0x5DBDA74 Offset: 0x5DBDA74 VA: 0x5DBDA74
	public static void EnableCheckUpperPanelForLeftRightAxisInput(bool enable) { }

	// RVA: 0x5DBDBE0 Offset: 0x5DBDBE0 VA: 0x5DBDBE0
	public static void EnableCheckUpperPanelForLeftAxisInput(bool enable) { }

	// RVA: 0x5DBDD30 Offset: 0x5DBDD30 VA: 0x5DBDD30
	public static void EnableCheckUpperPanelForRightAxisInput(bool enable) { }

	// RVA: 0x5DBDE80 Offset: 0x5DBDE80 VA: 0x5DBDE80
	public static void EnablePopupMaskForLeftRightAxisInput(bool enable) { }

	// RVA: 0x5DBDFEC Offset: 0x5DBDFEC VA: 0x5DBDFEC
	public static void OnMatchSuccessLoading(uint ret, MatchmakingSussNtf resData, string outAddr, int outPort) { }

	// RVA: 0x5DC25C0 Offset: 0x5DC25C0 VA: 0x5DC25C0
	public static bool IsSameFaction(Player p1, Player p2) { }

	[IDTag(1)]
	// RVA: 0x5DB8DEC Offset: 0x5DB8DEC VA: 0x5DB8DEC
	public static bool IsSameTeam(Player p1, Player p2) { }

	[IDTag(0)]
	// RVA: 0x5DBB894 Offset: 0x5DBB894 VA: 0x5DBB894
	public static bool IsSameTeam(HMGPJFPFGNN p1, HMGPJFPFGNN p2) { }

	[IDTag(0)]
	// RVA: 0x5DC27A0 Offset: 0x5DC27A0 VA: 0x5DC27A0
	public static EFactionRelationType GetRelationWithTrackedPlayer(HMGPJFPFGNN playerID) { }

	[IDTag(1)]
	// RVA: 0x5DC2AC0 Offset: 0x5DC2AC0 VA: 0x5DC2AC0
	public static EFactionRelationType GetRelationWithTrackedPlayer(HMGPJFPFGNN playerID, HMGPJFPFGNN trackedPlayerID) { }

	// RVA: 0x5DC2CEC Offset: 0x5DC2CEC VA: 0x5DC2CEC
	public static bool CheckSameTeam(Player p1, Player p2) { }

	// RVA: 0x5DB88E8 Offset: 0x5DB88E8 VA: 0x5DB88E8
	public static IHHCFFLPANI CurrentLocalFixedObserverEntity() { }

	// RVA: 0x5DC2F70 Offset: 0x5DC2F70 VA: 0x5DC2F70
	public static float GetRevisedValueByFPS(float v, float deltaTime) { }

	// RVA: 0x5DC2FE0 Offset: 0x5DC2FE0 VA: 0x5DC2FE0
	public static float GetRevisedValueBySystemFPS(float v) { }

	// RVA: 0x5DC30E4 Offset: 0x5DC30E4 VA: 0x5DC30E4
	public static bool IsOnlineGame() { }

	// RVA: 0x5DC3244 Offset: 0x5DC3244 VA: 0x5DC3244
	public static bool Send(uint messageID, UDPClientMessageBase msg, byte sendOption = 0, bool cacheMsgAnyWay = false) { }

	// RVA: 0x5DC3370 Offset: 0x5DC3370 VA: 0x5DC3370
	public static MatchGameClient CurretOnlineMatchClient() { }

	[IDTag(1)]
	// RVA: 0x5DC349C Offset: 0x5DC349C VA: 0x5DC349C
	public static void DoCache(ICollection<ResourceID> rids, int insID = 268435455, ResourceManager.LoadPriority priority = 1, bool preload = false, int instCount = -1) { }

	[IDTag(0)]
	// RVA: 0x5DC35F4 Offset: 0x5DC35F4 VA: 0x5DC35F4
	public static void DoCache(ResourceID rid, int insID = 268435455, ResourceManager.LoadPriority priority = 1, bool preload = false, int instCount = -1) { }

	// RVA: 0x5DC374C Offset: 0x5DC374C VA: 0x5DC374C
	public static void UnCache(ICollection<ResourceID> rids, int insID = 268435455) { }

	// RVA: 0x5DC3870 Offset: 0x5DC3870 VA: 0x5DC3870
	public static bool IsCabinWaitingGame() { }

	// RVA: 0x5DC3964 Offset: 0x5DC3964 VA: 0x5DC3964
	public static ResourceID GetRealPlayAudio(ResourceID rid) { }

	// RVA: 0x5DC3A6C Offset: 0x5DC3A6C VA: 0x5DC3A6C
	public static void GetRealPlayAudios(ref ICollection<ResourceID> rids) { }

	// RVA: 0x5DC3D84 Offset: 0x5DC3D84 VA: 0x5DC3D84
	public static float CurrentTotalServerTime() { }

	// RVA: 0x5DC3ED4 Offset: 0x5DC3ED4 VA: 0x5DC3ED4
	public static float CurrentServerTime() { }

	// RVA: 0x5DC4014 Offset: 0x5DC4014 VA: 0x5DC4014
	public static float CurrentServerDeltaTime() { }

	// RVA: 0x5DC4154 Offset: 0x5DC4154 VA: 0x5DC4154
	public static uint CurrentServerTick() { }

	// RVA: 0x5DC4294 Offset: 0x5DC4294 VA: 0x5DC4294
	public static uint CurrentGameTick() { }

	// RVA: 0x5DC435C Offset: 0x5DC435C VA: 0x5DC435C
	public static uint CurrentGameRealDoLogicTick() { }

	// RVA: 0x5DC4424 Offset: 0x5DC4424 VA: 0x5DC4424
	public static CameraControllerManager CurrentCameraControllerManager() { }

	// RVA: 0x5DC456C Offset: 0x5DC456C VA: 0x5DC456C
	public static bool CanShowLobbyTaskEntry() { }

	// RVA: 0x5DC4718 Offset: 0x5DC4718 VA: 0x5DC4718
	public static bool CheckIceWallMakerState() { }

	// RVA: 0x5DC4980 Offset: 0x5DC4980 VA: 0x5DC4980
	public static void SetEnabelIceWallMaker(bool enable) { }

	// RVA: 0x5DC481C Offset: 0x5DC481C VA: 0x5DC481C
	public static bool CheckGamePlayOpen(PAABIDADNIN id) { }

	// RVA: 0x5DC4ADC Offset: 0x5DC4ADC VA: 0x5DC4ADC
	public static void SyncBloodOptionConfig() { }

	// RVA: 0x5DC4FD0 Offset: 0x5DC4FD0 VA: 0x5DC4FD0
	public static BloodConfigType GetCurrentBloodConfigType() { }

	// RVA: 0x5DC5074 Offset: 0x5DC5074 VA: 0x5DC5074
	public static bool NeedShowBloodOption() { }

	// RVA: 0x5DC511C Offset: 0x5DC511C VA: 0x5DC511C
	public static BloodType GetCurrentBloodType(bool pcIgnoreBloodSwitch = false) { }

	// RVA: 0x5DC51C8 Offset: 0x5DC51C8 VA: 0x5DC51C8
	public static bool IsIndiaNoblood() { }

	// RVA: 0x5DC52C0 Offset: 0x5DC52C0 VA: 0x5DC52C0
	public static BloodType GetCurrentSafeZoneDmgEffectType(bool pcIgnoreBloodSwitch = false) { }

	// RVA: 0x5DC4EC4 Offset: 0x5DC4EC4 VA: 0x5DC4EC4
	public static void SetCurrentBloodType(BloodType bloodType) { }

	// RVA: 0x5DC536C Offset: 0x5DC536C VA: 0x5DC536C
	public static bool GetBloodVisibility() { }

	// RVA: 0x5DC5454 Offset: 0x5DC5454 VA: 0x5DC5454
	public static bool GetSafeZoneDmgEffectVisibility() { }

	// RVA: 0x5DC553C Offset: 0x5DC553C VA: 0x5DC553C
	public static void SetBloodVisibility(bool visibility) { }

	// RVA: 0x5DC5654 Offset: 0x5DC5654 VA: 0x5DC5654
	public static void SetSafeZoneDmgEffectVisibility(bool visibility) { }

	// RVA: 0x5DBF4D8 Offset: 0x5DBF4D8 VA: 0x5DBF4D8
	public static void LoadMPBattleGame(GameFacade.EMPConnectionType connType) { }

	// RVA: 0x5DC5870 Offset: 0x5DC5870 VA: 0x5DC5870
	private static void SetUGCGameDataUrlBySocialArea() { }

	// RVA: -1 Offset: -1
	public static HttpRequest SendServerRequest<TRes>(string url, string cmd, object data, Action<HttpErrorCode, object> onFinished, float timeout = 0, uint http_option = 0, bool encrypt = true, LoadingType loadingType = 0, HttpManager.Priority priority = 0, int urgentAfterIndex = -1, bool sendImmediately = false, HttpManager.EHttpChannel channel = 0, Action OnDeserialize) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79503C4 Offset: 0x79503C4 VA: 0x79503C4
	|-GameFacade.SendServerRequest<object>
	|
	|-RVA: 0x79505D8 Offset: 0x79505D8 VA: 0x79505D8
	|-GameFacade.SendServerRequest<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x5DC59DC Offset: 0x5DC59DC VA: 0x5DC59DC
	public static void ReportNetworkMetricEvent(NetworkMetricEvent networkMetricEvent, string network_detail = "", uint gameMode = 0, uint matchMode = 0, uint mapID = 0, uint groupMode = 0) { }

	// RVA: 0x5DC5BFC Offset: 0x5DC5BFC VA: 0x5DC5BFC
	public static bool IsCurrentGameMode(uint gamemode, bool gamemodeNoneFilter) { }

	// RVA: 0x5DC5CC4 Offset: 0x5DC5CC4 VA: 0x5DC5CC4
	public static bool IsCasualMatch() { }

	// RVA: 0x5DC5D5C Offset: 0x5DC5D5C VA: 0x5DC5D5C
	public static bool IsCSRanking() { }

	// RVA: 0x5DC5DF4 Offset: 0x5DC5DF4 VA: 0x5DC5DF4
	public static bool IsBRRanking() { }

	// RVA: 0x5DC5E8C Offset: 0x5DC5E8C VA: 0x5DC5E8C
	public static bool IsFuncAliveLoadingShowPlayerInfo() { }

	// RVA: 0x5DC5F18 Offset: 0x5DC5F18 VA: 0x5DC5F18
	public static bool IsFuncAliveBRLoadingShowPlayerInfo() { }

	// RVA: 0x5DC5FA4 Offset: 0x5DC5FA4 VA: 0x5DC5FA4
	public static bool IsFuncAliveCSPeakLoadingShowPlayerInfo() { }

	// RVA: 0x5DC6090 Offset: 0x5DC6090 VA: 0x5DC6090
	public static bool DoesLoadingShowPlayerInfo() { }

	// RVA: 0x5DC6128 Offset: 0x5DC6128 VA: 0x5DC6128
	public static bool IsPeriodicRanking() { }

	// RVA: 0x5DB0EDC Offset: 0x5DB0EDC VA: 0x5DB0EDC
	public static bool IsCustomRoom() { }

	// RVA: 0x5DC61C0 Offset: 0x5DC61C0 VA: 0x5DC61C0
	public static bool IsCustomRoomCasual() { }

	// RVA: 0x5DC6284 Offset: 0x5DC6284 VA: 0x5DC6284
	public static bool IsCustomRoomLeague() { }

	// RVA: 0x5DC639C Offset: 0x5DC639C VA: 0x5DC639C
	public static bool IsCustomRoomWorkshop() { }

	// RVA: 0x5DC6460 Offset: 0x5DC6460 VA: 0x5DC6460
	public static bool IsCustomRoomNotWorkshop() { }

	// RVA: 0x5DC6524 Offset: 0x5DC6524 VA: 0x5DC6524
	public static bool IsCustomRoomObserver() { }

	// RVA: 0x5DC6644 Offset: 0x5DC6644 VA: 0x5DC6644
	public static bool IsSpectatorOrCreator() { }

	// RVA: 0x5DC6768 Offset: 0x5DC6768 VA: 0x5DC6768
	public static bool DuringKillCam() { }

	// RVA: 0x5DC6894 Offset: 0x5DC6894 VA: 0x5DC6894
	public static bool DuringExecuteSkill() { }

	// RVA: 0x5DC6CC0 Offset: 0x5DC6CC0 VA: 0x5DC6CC0
	public static void SetDuringExecuteSkill(bool start) { }

	// RVA: 0x5DC69E0 Offset: 0x5DC69E0 VA: 0x5DC69E0
	private static bool IsPlayerInExecuteSkill(Player player) { }

	// RVA: 0x5DC6ACC Offset: 0x5DC6ACC VA: 0x5DC6ACC
	private static bool HasPlayerInExecuteSkill() { }

	// RVA: 0x5DC6D90 Offset: 0x5DC6D90 VA: 0x5DC6D90
	public static bool DuringEighthLand() { }

	// RVA: 0x5DC6E98 Offset: 0x5DC6E98 VA: 0x5DC6E98
	public static bool IsRoomSpectator() { }

	// RVA: 0x5DC6F48 Offset: 0x5DC6F48 VA: 0x5DC6F48
	public static bool IsRoomOBFreeCamMode() { }

	// RVA: 0x5DC6FEC Offset: 0x5DC6FEC VA: 0x5DC6FEC
	public static bool IsRoomOBFreeCamEnabled() { }

	// RVA: 0x5DC721C Offset: 0x5DC721C VA: 0x5DC721C
	public static bool IsRoomOBUsingSingleItem() { }

	// RVA: 0x5DC70C8 Offset: 0x5DC70C8 VA: 0x5DC70C8
	private static bool IsCurrentGameModeInConfigList(string config) { }

	// RVA: 0x5DC72F8 Offset: 0x5DC72F8 VA: 0x5DC72F8
	public static bool IsObserverLikeRole() { }

	// RVA: 0x5DC7440 Offset: 0x5DC7440 VA: 0x5DC7440
	public static bool IsWorkShopShowFeedBackQuit() { }

	// RVA: 0x5DC7580 Offset: 0x5DC7580 VA: 0x5DC7580
	public static bool IsWorkShopDebugModeQuit() { }

	// RVA: 0x5DC7674 Offset: 0x5DC7674 VA: 0x5DC7674
	public static bool IsBattleRoomType() { }

	// RVA: 0x5DC776C Offset: 0x5DC776C VA: 0x5DC776C
	public static bool IsCSLikePreparePhase() { }

	// RVA: 0x5DB43DC Offset: 0x5DB43DC VA: 0x5DB43DC
	public static bool IsWaitingCabinPhase() { }

	[IDTag(1)]
	// RVA: 0x5DC7AAC Offset: 0x5DC7AAC VA: 0x5DC7AAC
	public static bool NeedShowSkillEffect(HMGPJFPFGNN skillOwnerOrEffectTaker) { }

	[IDTag(0)]
	// RVA: 0x5DC7B84 Offset: 0x5DC7B84 VA: 0x5DC7B84
	public static bool NeedShowSkillEffect(Player skillOwnerOrEffectTaker) { }

	// RVA: 0x5DC7DFC Offset: 0x5DC7DFC VA: 0x5DC7DFC
	private static bool NeedShowSkillEffectV2(Player skillOwnerOrEffectTaker) { }

	// RVA: 0x5DC8014 Offset: 0x5DC8014 VA: 0x5DC8014
	public static bool IsInvisibleInCabinWaitingPhase(Player player) { }

	// RVA: 0x5DC815C Offset: 0x5DC815C VA: 0x5DC815C
	public static bool IsBattleRoyale() { }

	// RVA: 0x5DC8238 Offset: 0x5DC8238 VA: 0x5DC8238
	public static bool IsBRTutorialTaskEnabled() { }

	// RVA: 0x5DC83CC Offset: 0x5DC83CC VA: 0x5DC83CC
	private static bool IsFormalBRTutorialTaskEnabled() { }

	// RVA: 0x5DC84B0 Offset: 0x5DC84B0 VA: 0x5DC84B0
	private static bool IsBRTutorialTaskMatchModeEnabled() { }

	// RVA: 0x5DC85A8 Offset: 0x5DC85A8 VA: 0x5DC85A8
	private static bool IsWithinBRTutorialTaskPlayerLevel() { }

	// RVA: 0x5DC86E0 Offset: 0x5DC86E0 VA: 0x5DC86E0
	private static bool IsWithinBRTutorialTaskRank() { }

	// RVA: 0x5DC886C Offset: 0x5DC886C VA: 0x5DC886C
	public static bool IsBrScoreBoardNeeded() { }

	// RVA: 0x5DC8324 Offset: 0x5DC8324 VA: 0x5DC8324
	public static bool IsTutorialBR() { }

	// RVA: 0x5DC8958 Offset: 0x5DC8958 VA: 0x5DC8958
	public static bool IsTutorialCS() { }

	// RVA: 0x5DC8A00 Offset: 0x5DC8A00 VA: 0x5DC8A00
	public static bool IsSpeedMode() { }

	// RVA: 0x5DC8AE0 Offset: 0x5DC8AE0 VA: 0x5DC8AE0
	public static bool IsPVEMatch() { }

	// RVA: 0x5DC8B78 Offset: 0x5DC8B78 VA: 0x5DC8B78
	public static bool EnablePveWeaponSkinProperty() { }

	// RVA: 0x5DC8D94 Offset: 0x5DC8D94 VA: 0x5DC8D94
	public static bool UGCDisableEnemyFootstepVibrate() { }

	// RVA: 0x5DC8FB0 Offset: 0x5DC8FB0 VA: 0x5DC8FB0
	public static bool EnableOnBoardFlight() { }

	// RVA: 0x5DC91F4 Offset: 0x5DC91F4 VA: 0x5DC91F4
	public static bool IsGameAllowFlight() { }

	// RVA: 0x5DC9354 Offset: 0x5DC9354 VA: 0x5DC9354
	public static bool IsGameShowAllFlight() { }

	// RVA: 0x5DC94B4 Offset: 0x5DC94B4 VA: 0x5DC94B4
	public static bool UseNewDeathCamera() { }

	// RVA: 0x5DB4104 Offset: 0x5DB4104 VA: 0x5DB4104
	public static bool IsCSMode() { }

	// RVA: 0x5DC9644 Offset: 0x5DC9644 VA: 0x5DC9644
	public static bool CheckGameModeIsCS(uint gameMode) { }

	// RVA: 0x5DC96D4 Offset: 0x5DC96D4 VA: 0x5DC96D4
	public static bool IsFPPCSMode() { }

	// RVA: 0x5DC977C Offset: 0x5DC977C VA: 0x5DC977C
	public static bool IsCSPeakMode() { }

	// RVA: 0x5DC9814 Offset: 0x5DC9814 VA: 0x5DC9814
	public static bool NeedShowScoreGameMode() { }

	// RVA: 0x5DCA1CC Offset: 0x5DCA1CC VA: 0x5DCA1CC
	public static bool IsClanWarMode() { }

	// RVA: 0x5DCA38C Offset: 0x5DCA38C VA: 0x5DCA38C
	public static bool IsClanWarChampionshipMode() { }

	// RVA: 0x5DCA424 Offset: 0x5DCA424 VA: 0x5DCA424
	public static bool IsClanWarOrTournament() { }

	// RVA: 0x5DCA4E4 Offset: 0x5DCA4E4 VA: 0x5DCA4E4
	public static bool IsShowBRAceTeamIcon() { }

	// RVA: 0x5DCA620 Offset: 0x5DCA620 VA: 0x5DCA620
	public static bool IsMetropolisMode() { }

	// RVA: 0x5DCA6C8 Offset: 0x5DCA6C8 VA: 0x5DCA6C8
	public static bool IsFateRandomMode() { }

	// RVA: 0x5DC9FD4 Offset: 0x5DC9FD4 VA: 0x5DC9FD4
	public static bool IsFightClubMode() { }

	// RVA: 0x5DCA124 Offset: 0x5DCA124 VA: 0x5DCA124
	public static bool IsLoneWolfSpecialMode() { }

	// RVA: 0x5DCA770 Offset: 0x5DCA770 VA: 0x5DCA770
	public static bool IsLoneWolfMultiMode() { }

	// RVA: 0x5DCA818 Offset: 0x5DCA818 VA: 0x5DCA818
	public static bool IsHonorChallengeMode() { }

	// RVA: 0x5DCA8BC Offset: 0x5DCA8BC VA: 0x5DCA8BC
	public static bool IsFateRoyaleMode() { }

	// RVA: 0x5DCA964 Offset: 0x5DCA964 VA: 0x5DCA964
	public static bool IsFateRoyaleFastMode() { }

	// RVA: 0x5DCAA0C Offset: 0x5DCAA0C VA: 0x5DCAA0C
	public static bool IsTKMode() { }

	// RVA: 0x5DC9A94 Offset: 0x5DC9A94 VA: 0x5DC9A94
	public static bool IsTDMMode() { }

	// RVA: 0x5DC9E84 Offset: 0x5DC9E84 VA: 0x5DC9E84
	public static bool IsTokenMode() { }

	// RVA: 0x5DC9C8C Offset: 0x5DC9C8C VA: 0x5DC9C8C
	public static bool IsGiantMode() { }

	// RVA: 0x5DCAAB4 Offset: 0x5DCAAB4 VA: 0x5DCAAB4
	public static bool IsOnlyShowOneWeapon() { }

	// RVA: 0x5DCAB74 Offset: 0x5DCAB74 VA: 0x5DCAB74
	public static bool IsArmsRaceMode() { }

	// RVA: 0x5DC9B3C Offset: 0x5DC9B3C VA: 0x5DC9B3C
	public static bool IsArmsRaceTeamMode() { }

	// RVA: 0x5DCAC1C Offset: 0x5DCAC1C VA: 0x5DCAC1C
	public static bool IsReaperMode() { }

	// RVA: 0x5DC99EC Offset: 0x5DC99EC VA: 0x5DC99EC
	public static bool IsBombMode() { }

	// RVA: 0x5DCACC4 Offset: 0x5DCACC4 VA: 0x5DCACC4
	public static bool IsBombQuadMode() { }

	// RVA: 0x5DB42FC Offset: 0x5DB42FC VA: 0x5DB42FC
	public static bool IsTrainingMode() { }

	[IDTag(0)]
	// RVA: 0x5DCAD94 Offset: 0x5DCAD94 VA: 0x5DCAD94
	public static bool IsEnableInviteInGamePlayerSwitchOpen() { }

	[IDTag(1)]
	// RVA: 0x5DCAE24 Offset: 0x5DCAE24 VA: 0x5DCAE24
	public static bool IsEnableInviteInGamePlayerSwitchOpen(uint gameMode, uint matchMode) { }

	// RVA: 0x5DCB140 Offset: 0x5DCB140 VA: 0x5DCB140
	public static bool IsEnableMatchResultInviteSwitchOpen(uint gameMode, uint matchMode) { }

	// RVA: 0x5DCAF54 Offset: 0x5DCAF54 VA: 0x5DCAF54
	private static bool ParseGameModeAndMatchMode(string content, uint gameMode, uint matchMode) { }

	// RVA: 0x5DCB268 Offset: 0x5DCB268 VA: 0x5DCB268
	public static bool IsTrainingGame() { }

	// RVA: 0x5DCB310 Offset: 0x5DCB310 VA: 0x5DCB310
	public static bool IsHippoCrisisMode() { }

	// RVA: 0x5DCB3D8 Offset: 0x5DCB3D8 VA: 0x5DCB3D8
	public static bool IsHippoCrisisTutorialMode() { }

	// RVA: 0x5DCB480 Offset: 0x5DCB480 VA: 0x5DCB480
	public static bool IsTrainingOrSocialArea() { }

	// RVA: 0x5DCB58C Offset: 0x5DCB58C VA: 0x5DCB58C
	public static bool IsOfflineTrainingMode() { }

	// RVA: 0x5DCB634 Offset: 0x5DCB634 VA: 0x5DCB634
	public static bool IsSocialMode() { }

	// RVA: 0x5DCB6DC Offset: 0x5DCB6DC VA: 0x5DCB6DC
	public static bool IsForceTutorialGameMode() { }

	// RVA: 0x5DCB784 Offset: 0x5DCB784 VA: 0x5DCB784
	public static bool IsSinglePlayerGame() { }

	// RVA: 0x5DCB884 Offset: 0x5DCB884 VA: 0x5DCB884
	public static bool IsNoPlayDeadGameMode() { }

	// RVA: 0x5DCB914 Offset: 0x5DCB914 VA: 0x5DCB914
	public static bool IsPartyMode() { }

	// RVA: 0x5DCB9BC Offset: 0x5DCB9BC VA: 0x5DCB9BC
	public static bool IsHypeRelatedMode() { }

	// RVA: 0x5DCBD74 Offset: 0x5DCBD74 VA: 0x5DCBD74
	public static bool IsZombiePlusMode() { }

	// RVA: 0x5DCBAD4 Offset: 0x5DCBAD4 VA: 0x5DCBAD4
	public static bool IsHypeMode() { }

	// RVA: 0x5DCBB7C Offset: 0x5DCBB7C VA: 0x5DCBB7C
	public static bool IsSnowManMode() { }

	// RVA: 0x5DCBE1C Offset: 0x5DCBE1C VA: 0x5DCBE1C
	public static bool IsNightHunterMode() { }

	// RVA: 0x5DCBEC4 Offset: 0x5DCBEC4 VA: 0x5DCBEC4
	public static bool IsRushHourMode() { }

	// RVA: 0x5DCBFFC Offset: 0x5DCBFFC VA: 0x5DCBFFC
	public static bool IsIgnoreMultiTeamFlightMode() { }

	// RVA: 0x5DCBC24 Offset: 0x5DCBC24 VA: 0x5DCBC24
	public static bool IsFourSymbolsMode() { }

	// RVA: 0x5DCBCCC Offset: 0x5DCBCCC VA: 0x5DCBCCC
	public static bool IsHEXBRMode() { }

	// RVA: 0x5DCC0E0 Offset: 0x5DCC0E0 VA: 0x5DCC0E0
	public static bool IsSnowManModeBattleGame() { }

	// RVA: 0x5DCC1C4 Offset: 0x5DCC1C4 VA: 0x5DCC1C4
	public static bool IsBigHeadMode() { }

	// RVA: 0x5DC9DDC Offset: 0x5DC9DDC VA: 0x5DC9DDC
	public static bool IsAttackOnHeadMode() { }

	// RVA: 0x5DCC26C Offset: 0x5DCC26C VA: 0x5DCC26C
	public static bool IsDGGMode() { }

	// RVA: 0x5DC9BE4 Offset: 0x5DC9BE4 VA: 0x5DC9BE4
	public static bool IsControlMode() { }

	// RVA: 0x5DCC314 Offset: 0x5DCC314 VA: 0x5DCC314
	public static bool IsCSStrikeOutMode() { }

	// RVA: 0x5DCC3BC Offset: 0x5DCC3BC VA: 0x5DCC3BC
	public static bool IsTeamCsMode() { }

	// RVA: 0x5DC9F2C Offset: 0x5DC9F2C VA: 0x5DC9F2C
	public static bool IsBanknoteMode() { }

	// RVA: 0x5DC9D34 Offset: 0x5DC9D34 VA: 0x5DC9D34
	public static bool IsADSMode() { }

	// RVA: 0x5DCC578 Offset: 0x5DCC578 VA: 0x5DCC578
	public static bool IsWereWolvesMode() { }

	// RVA: 0x5DCC620 Offset: 0x5DCC620 VA: 0x5DCC620
	public static bool IsRushingPetsMode() { }

	[IDTag(0)]
	// RVA: 0x5DC576C Offset: 0x5DC576C VA: 0x5DC576C
	public static bool IsWorkshopMap() { }

	[IDTag(1)]
	// RVA: 0x5DCC6C8 Offset: 0x5DCC6C8 VA: 0x5DCC6C8
	public static bool IsWorkshopMap(uint mapId, uint gameMode) { }

	// RVA: 0x5DCC870 Offset: 0x5DCC870 VA: 0x5DCC870
	public static bool IsNeedPrewarmEnumParse() { }

	[IDTag(2)]
	// RVA: 0x5DCC9CC Offset: 0x5DCC9CC VA: 0x5DCC9CC
	public static bool IsWorkshopMap(uint mapID) { }

	// RVA: 0x5DCCA2C Offset: 0x5DCCA2C VA: 0x5DCCA2C
	public static bool IsUGCPartyMode() { }

	// RVA: 0x5DCCAD4 Offset: 0x5DCCAD4 VA: 0x5DCCAD4
	public static bool IsLWSOMode() { }

	// RVA: 0x5DCA07C Offset: 0x5DCA07C VA: 0x5DCA07C
	public static bool IsFlagBattleMode() { }

	[IDTag(1)]
	// RVA: 0x5DB96C8 Offset: 0x5DB96C8 VA: 0x5DB96C8
	public static bool IsUGCCommonMode() { }

	[IDTag(0)]
	// RVA: 0x5DCCB7C Offset: 0x5DCCB7C VA: 0x5DCCB7C
	public static bool IsUGCCommonMode(uint gameMode) { }

	[IDTag(1)]
	// RVA: 0x5DCCC54 Offset: 0x5DCCC54 VA: 0x5DCCC54
	public static bool IsNewPGCMode() { }

	[IDTag(0)]
	// RVA: 0x5DCCD34 Offset: 0x5DCCD34 VA: 0x5DCCD34
	public static bool IsNewPGCMode(uint gameMode) { }

	// RVA: 0x5DCCD90 Offset: 0x5DCCD90 VA: 0x5DCCD90
	public static bool get_IsUGCDebuggerMode() { }

	// RVA: 0x5DCCE34 Offset: 0x5DCCE34 VA: 0x5DCCE34
	public static bool IsUGCPVETtemplate(int gsModeTemplateID) { }

	// RVA: 0x5DCCE94 Offset: 0x5DCCE94 VA: 0x5DCCE94
	public static bool IsPDMMode() { }

	// RVA: 0x5DCD07C Offset: 0x5DCD07C VA: 0x5DCD07C
	public static bool IsHuntingGround() { }

	// RVA: 0x5DCD124 Offset: 0x5DCD124 VA: 0x5DCD124
	public static bool IsHuntingGroundSnow() { }

	// RVA: 0x5DCD1CC Offset: 0x5DCD1CC VA: 0x5DCD1CC
	public static bool IsUGCInfectionMode() { }

	// RVA: 0x5DCD274 Offset: 0x5DCD274 VA: 0x5DCD274
	public static bool HasShopItemReinforce() { }

	// RVA: 0x5DC2710 Offset: 0x5DC2710 VA: 0x5DC2710
	public static bool IsTeammateOfSameFaction() { }

	// RVA: 0x5DCD374 Offset: 0x5DCD374 VA: 0x5DCD374
	public static bool IsSkyDivingRevive() { }

	// RVA: 0x5DCD434 Offset: 0x5DCD434 VA: 0x5DCD434
	public static bool IsLowFallingRevive() { }

	// RVA: 0x5DCD4C4 Offset: 0x5DCD4C4 VA: 0x5DCD4C4
	public static bool IsPlayerReadyNeedDelay() { }

	// RVA: 0x5DCD7B0 Offset: 0x5DCD7B0 VA: 0x5DCD7B0
	public static bool GameModeSupportRevive() { }

	// RVA: 0x5DCD92C Offset: 0x5DCD92C VA: 0x5DCD92C
	public static bool GameModeCanChangeSkills() { }

	[IDTag(1)]
	// RVA: 0x5DCD9FC Offset: 0x5DCD9FC VA: 0x5DCD9FC
	public static bool GameModeSupportChangeTeam() { }

	[IDTag(0)]
	// RVA: 0x5DCDB40 Offset: 0x5DCDB40 VA: 0x5DCDB40
	public static bool GameModeSupportChangeTeam(uint gameMode) { }

	// RVA: 0x5DCDBA0 Offset: 0x5DCDBA0 VA: 0x5DCDBA0
	public static bool EnableOptimizeParachuteProcess() { }

	// RVA: 0x5DCDC68 Offset: 0x5DCDC68 VA: 0x5DCDC68
	public static bool EnableOptimizeParachuteProcessV2() { }

	// RVA: 0x5DCDD18 Offset: 0x5DCDD18 VA: 0x5DCDD18
	public static float GetSkyDivingMinVSpeed() { }

	// RVA: 0x5DCDDD8 Offset: 0x5DCDDD8 VA: 0x5DCDDD8
	public static float GetSkyDivingMaxVSpeed() { }

	// RVA: 0x5DCDE98 Offset: 0x5DCDE98 VA: 0x5DCDE98
	public static float GetSkyDivingMinHSpeed() { }

	// RVA: 0x5DCDF58 Offset: 0x5DCDF58 VA: 0x5DCDF58
	public static float GetSkyDivingMaxHSpeedRatio() { }

	// RVA: 0x5DCE020 Offset: 0x5DCE020 VA: 0x5DCE020
	public static float GetSkyDivingMaxHSpeed() { }

	// RVA: 0x5DCE0E0 Offset: 0x5DCE0E0 VA: 0x5DCE0E0
	public static float GetSkySurfingMinVSpeed() { }

	// RVA: 0x5DCE1A0 Offset: 0x5DCE1A0 VA: 0x5DCE1A0
	public static float GetSkySurfingMaxVSpeed() { }

	// RVA: 0x5DCE260 Offset: 0x5DCE260 VA: 0x5DCE260
	public static float GetSkySurfingMinHSpeed() { }

	// RVA: 0x5DCE320 Offset: 0x5DCE320 VA: 0x5DCE320
	public static float GetSkySurfingMaxHSpeed() { }

	// RVA: 0x5DCE3E0 Offset: 0x5DCE3E0 VA: 0x5DCE3E0
	public static float GetParachutingMinHSpeed() { }

	// RVA: 0x5DCE4A0 Offset: 0x5DCE4A0 VA: 0x5DCE4A0
	public static float GetParachutingMaxHSpeed() { }

	// RVA: 0x5DCE560 Offset: 0x5DCE560 VA: 0x5DCE560
	public static float GetParachutingMinVSpeed() { }

	// RVA: 0x5DCE620 Offset: 0x5DCE620 VA: 0x5DCE620
	public static float GetParachutingMaxVSpeed() { }

	// RVA: 0x5DCE6E0 Offset: 0x5DCE6E0 VA: 0x5DCE6E0
	public static bool IsFootballMatch() { }

	// RVA: 0x5DCE788 Offset: 0x5DCE788 VA: 0x5DCE788
	public static bool EnableCheckButtonPressedDirty() { }

	// RVA: 0x5DCE8D8 Offset: 0x5DCE8D8 VA: 0x5DCE8D8
	public static void SetFrameRate(EHighFPS FrameRateLevel) { }

	// RVA: 0x5DCEBF0 Offset: 0x5DCEBF0 VA: 0x5DCEBF0
	public static int GetFrameRate() { }

	// RVA: 0x5DCEC88 Offset: 0x5DCEC88 VA: 0x5DCEC88
	public static bool IsNoSafeZone() { }

	// RVA: 0x5DCED3C Offset: 0x5DCED3C VA: 0x5DCED3C
	public static bool IsNoJumping() { }

	// RVA: 0x5DCEDF0 Offset: 0x5DCEDF0 VA: 0x5DCEDF0
	public static bool IsGameSafeZoneIgnoreFirstOne() { }

	// RVA: 0x5DCF03C Offset: 0x5DCF03C VA: 0x5DCF03C
	public static bool ShowGuideToSafeZone() { }

	// RVA: 0x5DCF2E8 Offset: 0x5DCF2E8 VA: 0x5DCF2E8
	public static InGameCutsceneManager CurrentInGameCutsceneManager() { }

	// RVA: 0x5DCF430 Offset: 0x5DCF430 VA: 0x5DCF430
	public static void RegisterInGameCutsceneManager(InGameCutsceneManager manager) { }

	// RVA: 0x5DCF590 Offset: 0x5DCF590 VA: 0x5DCF590
	public static void PlayUIBlackMaskAnim(EMaskAnimType animType, float fadeDuration, float lightDuration, float stableDuration, bool disableMaskAfterFinished = true) { }

	// RVA: 0x5DCF6F4 Offset: 0x5DCF6F4 VA: 0x5DCF6F4
	public static bool IsBossByType(ACPDBPDCAFM aiType) { }

	// RVA: 0x5DCF760 Offset: 0x5DCF760 VA: 0x5DCF760
	public static UIModelWeaponProficiency get_UIModelWeaponProficiency() { }

	// RVA: 0x5DCF8A0 Offset: 0x5DCF8A0 VA: 0x5DCF8A0
	public static UIModelWishList get_UIModelWishList() { }

	// RVA: 0x5DCF9E0 Offset: 0x5DCF9E0 VA: 0x5DCF9E0
	public static UIModelNewVault get_UIModelNewVault() { }

	// RVA: 0x5DB0FC8 Offset: 0x5DB0FC8 VA: 0x5DB0FC8
	public static UIModelMatch get_UIModelMatch() { }

	// RVA: 0x5DCFB20 Offset: 0x5DCFB20 VA: 0x5DCFB20
	public static UIModelSpectator get_UIModelSpectator() { }

	// RVA: 0x5DCFC60 Offset: 0x5DCFC60 VA: 0x5DCFC60
	public static UIModelCollection get_UIModelCollection() { }

	// RVA: 0x5DCFDA0 Offset: 0x5DCFDA0 VA: 0x5DCFDA0
	public static UIModelOptionalDownload get_ModelOptionalDownload() { }

	// RVA: 0x5DCFEE0 Offset: 0x5DCFEE0 VA: 0x5DCFEE0
	public static UIModelStoreBox get_UIModelStoreBox() { }

	// RVA: 0x5DD0020 Offset: 0x5DD0020 VA: 0x5DD0020
	public static UIModelFriends get_UIModelFriends() { }

	// RVA: 0x5DD0160 Offset: 0x5DD0160 VA: 0x5DD0160
	public static UIModelLobbySocial get_UIModelLobbySocial() { }

	// RVA: 0x5DD02A0 Offset: 0x5DD02A0 VA: 0x5DD02A0
	public static UIModelRole get_UIModelRole() { }

	// RVA: 0x5DD03E0 Offset: 0x5DD03E0 VA: 0x5DD03E0
	public static UIModelPrime get_UIModelPrime() { }

	// RVA: 0x5DD0520 Offset: 0x5DD0520 VA: 0x5DD0520
	public static UIModelGameAssistantIntroduction get_UIModelGameAssistantIntroduction() { }

	// RVA: 0x5DD0660 Offset: 0x5DD0660 VA: 0x5DD0660
	public static bool IsUnlimitedAmmo() { }

	// RVA: 0x5DD091C Offset: 0x5DD091C VA: 0x5DD091C
	public static bool IsUnlimitedGloowall() { }

	// RVA: 0x5DD09FC Offset: 0x5DD09FC VA: 0x5DD09FC
	public static bool IsUnlimitedThrowables() { }

	[CompilerGenerated]
	// RVA: 0x5DD0ADC Offset: 0x5DD0ADC VA: 0x5DD0ADC
	public static uint get_ResourceLoadCount() { }

	[CompilerGenerated]
	// RVA: 0x5DD0B58 Offset: 0x5DD0B58 VA: 0x5DD0B58
	public static void set_ResourceLoadCount(uint value) { }

	// RVA: 0x5DD0BE4 Offset: 0x5DD0BE4 VA: 0x5DD0BE4
	public static bool get_IsFriendDamage() { }

	// RVA: 0x5DD0CB4 Offset: 0x5DD0CB4 VA: 0x5DD0CB4
	public static bool IsFateRoyalMode(uint mode) { }

	// RVA: 0x5DD0D3C Offset: 0x5DD0D3C VA: 0x5DD0D3C
	public static void HasPlayedFirstGame() { }

	// RVA: 0x5DD0EDC Offset: 0x5DD0EDC VA: 0x5DD0EDC
	public static void PlayFirstGame() { }

	// RVA: 0x5DD1180 Offset: 0x5DD1180 VA: 0x5DD1180
	public static void HasFirstGameLand() { }

	// RVA: 0x5DD1320 Offset: 0x5DD1320 VA: 0x5DD1320
	public static void FirstGameLand() { }

	// RVA: 0x5DD14C0 Offset: 0x5DD14C0 VA: 0x5DD14C0
	public static void UpdateOpeningMovieRegion() { }

	// RVA: 0x5DD15C8 Offset: 0x5DD15C8 VA: 0x5DD15C8
	public static bool IsOpeningMovieRegionEnabled() { }

	// RVA: 0x5DD166C Offset: 0x5DD166C VA: 0x5DD166C
	public static float GetFakePingInRegion() { }

	// RVA: 0x5DD18EC Offset: 0x5DD18EC VA: 0x5DD18EC
	public static bool IsSonoranMap() { }

	// RVA: 0x5DD1994 Offset: 0x5DD1994 VA: 0x5DD1994
	public static bool IsParadiseNeoMap() { }

	// RVA: 0x5DD1A3C Offset: 0x5DD1A3C VA: 0x5DD1A3C
	public static bool IsParadiseMap() { }

	// RVA: 0x5DD1AE4 Offset: 0x5DD1AE4 VA: 0x5DD1AE4
	public static bool IsRushBBombMap() { }

	// RVA: 0x5DD1B8C Offset: 0x5DD1B8C VA: 0x5DD1B8C
	public static List<ACOABBANGHF> GetArmsRaceInfo() { }

	// RVA: 0x5DD1C98 Offset: 0x5DD1C98 VA: 0x5DD1C98
	public static ResourceID GetWeaponIconByArmsLevel(int armsLevel) { }

	[IDTag(0)]
	// RVA: 0x5DD1E20 Offset: 0x5DD1E20 VA: 0x5DD1E20
	public static bool NeedSyncInfoInTrainingMode(HMGPJFPFGNN fromPlayerID) { }

	[IDTag(1)]
	// RVA: 0x5DD203C Offset: 0x5DD203C VA: 0x5DD203C
	public static bool NeedSyncInfoInTrainingMode() { }

	// RVA: 0x5DD2184 Offset: 0x5DD2184 VA: 0x5DD2184
	public static bool IsTrainingSubZone(BKOAICCOHNF z) { }

	// RVA: 0x5DD21EC Offset: 0x5DD21EC VA: 0x5DD21EC
	public static void SetUIRootOnAwake(Action<UIRoot> onAwake) { }

	// RVA: 0x5DD22A0 Offset: 0x5DD22A0 VA: 0x5DD22A0
	public static ANFFLNNNPCM GetSinglePlayerForceTutorialGame() { }

	// RVA: 0x5DD1080 Offset: 0x5DD1080 VA: 0x5DD1080
	public static bool IsSinglePlayerForceTutorialGame() { }

	// RVA: 0x5DD23A0 Offset: 0x5DD23A0 VA: 0x5DD23A0
	public static bool IsUGCOfflineGame() { }

	// RVA: 0x5DD24A0 Offset: 0x5DD24A0 VA: 0x5DD24A0
	public static KBHFJMHFIKJ GetSingleplayerCollectionTrialGame() { }

	// RVA: 0x5DB3E20 Offset: 0x5DB3E20 VA: 0x5DB3E20
	public static bool IsSinglePlayerCollectionTrialGame() { }

	// RVA: 0x5DD25A0 Offset: 0x5DD25A0 VA: 0x5DD25A0
	public static bool IsBountGameIgnoreOneShotSound() { }

	// RVA: 0x5DD25E0 Offset: 0x5DD25E0 VA: 0x5DD25E0
	public static UIRushingPetsGameScene GetRushingPetsGameUIScene() { }

	// RVA: 0x5DD26BC Offset: 0x5DD26BC VA: 0x5DD26BC
	public static MultiplePlayerWereWolvesGame GetWereWolvesGame() { }

	// RVA: 0x5DD27BC Offset: 0x5DD27BC VA: 0x5DD27BC
	public static UIWereWolvesGameScene GetWereWolvesGameUIScene() { }

	// RVA: 0x5DD2898 Offset: 0x5DD2898 VA: 0x5DD2898
	public static PlayerWereWolves GetLocalWereWolvesPlayer() { }

	// RVA: 0x5DD2974 Offset: 0x5DD2974 VA: 0x5DD2974
	public static WereWolvesBodyManager GetWereWolvesBodyManager() { }

	// RVA: 0x5DD2A18 Offset: 0x5DD2A18 VA: 0x5DD2A18
	public static Color GetWereWolveColorByIndex(int index) { }

	// RVA: 0x5DD2B6C Offset: 0x5DD2B6C VA: 0x5DD2B6C
	public static WereWolvesRoleData GetWereWolveRoleInfoByIndex(int index) { }

	// RVA: 0x5DD2CCC Offset: 0x5DD2CCC VA: 0x5DD2CCC
	public static KDOGECPLLFM GetWereWolvesGameOverState() { }

	// RVA: 0x5DD2D70 Offset: 0x5DD2D70 VA: 0x5DD2D70
	public static OIJEDHMLGEK GetWereWolvesGameMatchEndInfo() { }

	// RVA: 0x5DD2E14 Offset: 0x5DD2E14 VA: 0x5DD2E14
	public static WolfTrapManager CurrentWolfTrapManager() { }

	// RVA: 0x5DD2F5C Offset: 0x5DD2F5C VA: 0x5DD2F5C
	public static LEIHIHJGLLC GetHealRobotXRayManager() { }

	// RVA: 0x5DD30A4 Offset: 0x5DD30A4 VA: 0x5DD30A4
	public static int GetWereWolveVoteCenterCDEndTimeMS() { }

	// RVA: 0x5DD3148 Offset: 0x5DD3148 VA: 0x5DD3148
	public static MMJHBGCMEFI GetSpeedScaleGroupInfo() { }

	// RVA: 0x5DD321C Offset: 0x5DD321C VA: 0x5DD321C
	public static AAHEHMCDAOP GetPoteniallyVisibleSetManager() { }

	// RVA: 0x5DD3364 Offset: 0x5DD3364 VA: 0x5DD3364
	public static bool IsShowPlayerDeadPopMsg() { }

	// RVA: 0x5DD345C Offset: 0x5DD345C VA: 0x5DD345C
	public static bool IsPlayerEnterPendingReviveNeedHideModel() { }

	// RVA: 0x5DD358C Offset: 0x5DD358C VA: 0x5DD358C
	public static bool IsShowGodUI() { }

	// RVA: 0x5DD377C Offset: 0x5DD377C VA: 0x5DD377C
	public static bool IsEmulator() { }

	// RVA: 0x5DD38A4 Offset: 0x5DD38A4 VA: 0x5DD38A4
	public static void SetIsEmulator(bool emulator) { }

	// RVA: 0x5DD394C Offset: 0x5DD394C VA: 0x5DD394C
	public static bool IsGameNeedCheckObserverMatchEnd() { }

	// RVA: 0x5DD3A30 Offset: 0x5DD3A30 VA: 0x5DD3A30
	public static bool IsTimeHandleTeamParachuteMarkChat() { }

	// RVA: 0x5DD3BD4 Offset: 0x5DD3BD4 VA: 0x5DD3BD4
	public static ResourceID GetUGCMoveTemplateCSVResID(uint mapID) { }

	// RVA: 0x5DD3D34 Offset: 0x5DD3D34 VA: 0x5DD3D34
	public static UILoadingController GetLoadingController() { }

	// RVA: 0x5DD3E98 Offset: 0x5DD3E98 VA: 0x5DD3E98
	public static UIReloadingController GetReloadingController() { }

	// RVA: 0x5DD3FFC Offset: 0x5DD3FFC VA: 0x5DD3FFC
	public static UGCEntityDataStore GetUGCEntityDataStore() { }

	// RVA: 0x5DD415C Offset: 0x5DD415C VA: 0x5DD415C
	public static void DispatchUGCEvent(string entityID, long eventType, object[] param) { }

	// RVA: 0x5DD4234 Offset: 0x5DD4234 VA: 0x5DD4234
	public static UGCRuntime GetUGCClientRuntime() { }

	// RVA: 0x5DD4400 Offset: 0x5DD4400 VA: 0x5DD4400
	public static OCFCHPGPLOO GetUGCBridge() { }

	// RVA: 0x5DD44E4 Offset: 0x5DD44E4 VA: 0x5DD44E4
	public static OCFCHPGPLOO GetUGCGame(bool includeSceneEditGame = false, bool includeSocialGame = true) { }

	// RVA: 0x5DD4680 Offset: 0x5DD4680 VA: 0x5DD4680
	public static bool IsInGameUGCSocial() { }

	// RVA: 0x5DD475C Offset: 0x5DD475C VA: 0x5DD475C
	public static bool IsUGCChatEntryEnabled() { }

	// RVA: 0x5DD4B44 Offset: 0x5DD4B44 VA: 0x5DD4B44
	public static bool EnableSocialFriendList() { }

	// RVA: 0x5DD48E4 Offset: 0x5DD48E4 VA: 0x5DD48E4
	public static bool EnableSocialDialogBox() { }

	// RVA: 0x5DD4D68 Offset: 0x5DD4D68 VA: 0x5DD4D68
	public static bool EnableSocialPlayerDetail() { }

	// RVA: 0x5DD4F8C Offset: 0x5DD4F8C VA: 0x5DD4F8C
	public static int GetLastPing() { }

	// RVA: 0x5DD5084 Offset: 0x5DD5084 VA: 0x5DD5084
	public static IUGCModuleTransform GetUGCTransformManager() { }

	// RVA: 0x5DD5148 Offset: 0x5DD5148 VA: 0x5DD5148
	public static UGCCommerceIAPModule GetUGCCommerceIAPModule() { }

	// RVA: 0x5DD5234 Offset: 0x5DD5234 VA: 0x5DD5234
	public static UGCPropertyFormulaMgr GetUGCPropertyFormulaMgr() { }

	// RVA: 0x5DD539C Offset: 0x5DD539C VA: 0x5DD539C
	public static UGCHostilityModule GetUGCHostilityModule() { }

	// RVA: 0x5DD5488 Offset: 0x5DD5488 VA: 0x5DD5488
	public static IUGCModuleArchTypeMgr GetUGCArchTypeMgr() { }

	// RVA: 0x5DD55E8 Offset: 0x5DD55E8 VA: 0x5DD55E8
	public static UGCRunnerManager GetUGCRunnerMgr() { }

	// RVA: 0x5DD5748 Offset: 0x5DD5748 VA: 0x5DD5748
	public static UGCHardCodeManager GetUGCHardCodeMgr() { }

	// RVA: 0x5DD58B0 Offset: 0x5DD58B0 VA: 0x5DD58B0
	public static void SendUGCChannelEvent(int evtType, string channelID, string userID) { }

	// RVA: 0x5DC2340 Offset: 0x5DC2340 VA: 0x5DC2340
	public static void JoinVoiceRoom(MHDHIJFMCHE groupMode, ulong voiceId, bool is_for_loading = false, RoomInfo.EVoiceJoinScene join_scene = 0) { }

	// RVA: 0x5DD6648 Offset: 0x5DD6648 VA: 0x5DD6648
	public static bool DisableInGameUGCVoice() { }

	[IDTag(1)]
	// RVA: 0x5DD6784 Offset: 0x5DD6784 VA: 0x5DD6784
	public static bool TryJoinLobbySocialAreaVoiceRoom(bool is_for_loading = false) { }

	[IDTag(0)]
	// RVA: 0x5DD682C Offset: 0x5DD682C VA: 0x5DD682C
	public static bool TryJoinLobbySocialAreaVoiceRoom(out bool didJoinRoom, bool is_for_loading = false) { }

	// RVA: 0x5DD5CC8 Offset: 0x5DD5CC8 VA: 0x5DD5CC8
	public static bool NeedJoinRoom(MHDHIJFMCHE groupMode, ulong voiceId, ref string voiceIdStr) { }

	// RVA: 0x5DD6F3C Offset: 0x5DD6F3C VA: 0x5DD6F3C
	public static bool EnableCasualCustomRoomPrivilegeVoice() { }

	// RVA: 0x5DD63BC Offset: 0x5DD63BC VA: 0x5DD63BC
	public static bool EnableAreaTalkMode() { }

	// RVA: 0x5DD71DC Offset: 0x5DD71DC VA: 0x5DD71DC
	public static int GetInGameTokenUnit() { }

	// RVA: 0x5DD72D0 Offset: 0x5DD72D0 VA: 0x5DD72D0
	public static uint GetTreasuryUpgradeCost() { }

	// RVA: 0x5DD745C Offset: 0x5DD745C VA: 0x5DD745C
	public static uint GetTreasuryUpgradeCostByVaultKey(bool hasVaultKey) { }

	// RVA: 0x5DD756C Offset: 0x5DD756C VA: 0x5DD756C
	public static uint GetLocalPlayerTreasuryUpgradeCost() { }

	// RVA: 0x5DD76AC Offset: 0x5DD76AC VA: 0x5DD76AC
	public static ResourceID GetHealEffectResourceId(Player p) { }

	// RVA: -1 Offset: -1
	public static T GetWorkshopModeData<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7950068 Offset: 0x7950068 VA: 0x7950068
	|-GameFacade.GetWorkshopModeData<object>
	|
	|-RVA: 0x7950170 Offset: 0x7950170 VA: 0x7950170
	|-GameFacade.GetWorkshopModeData<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x5DD77F4 Offset: 0x5DD77F4 VA: 0x5DD77F4
	public static bool get_IsHardCore() { }

	// RVA: 0x5DD789C Offset: 0x5DD789C VA: 0x5DD789C
	public static NDBAPALGBFN get_SelectedGameMode() { }

	// RVA: 0x5DD79EC Offset: 0x5DD79EC VA: 0x5DD79EC
	public static void TryBuyWeaponInTrainingMode() { }

	// RVA: 0x5DD7CC0 Offset: 0x5DD7CC0 VA: 0x5DD7CC0
	public static EAuth.ClientUsingVersion ClientUsingVersion() { }

	// RVA: 0x5DD7D30 Offset: 0x5DD7D30 VA: 0x5DD7D30
	public static bool NeedffantihackEmulatorCheck() { }

	// RVA: 0x5DD8074 Offset: 0x5DD8074 VA: 0x5DD8074
	public static bool IsEnemyAtPreparePhase(HMGPJFPFGNN enemyID) { }

	// RVA: 0x5DD8290 Offset: 0x5DD8290 VA: 0x5DD8290
	public static void OnSystemScreenShot() { }

	// RVA: 0x5DD839C Offset: 0x5DD839C VA: 0x5DD839C
	public static bool IsAtLobby() { }

	// RVA: 0x5DD84B4 Offset: 0x5DD84B4 VA: 0x5DD84B4
	public static void TryCloseBigMap() { }

	// RVA: 0x5DD85B4 Offset: 0x5DD85B4 VA: 0x5DD85B4
	public static bool get_IsCompatibleLogin() { }

	// RVA: 0x5DD86F4 Offset: 0x5DD86F4 VA: 0x5DD86F4
	public static bool get_IsDuringDuoVersion() { }

	// RVA: 0x5DD8860 Offset: 0x5DD8860 VA: 0x5DD8860
	public static bool get_IsLatestReleaseVersion() { }

	// RVA: 0x5DD8938 Offset: 0x5DD8938 VA: 0x5DD8938
	public static bool IsPreClose(uint minute) { }

	// RVA: 0x5DD8AD4 Offset: 0x5DD8AD4 VA: 0x5DD8AD4
	public static List<uint> get_ListPreCloseTime() { }

	// RVA: 0x5DD8D50 Offset: 0x5DD8D50 VA: 0x5DD8D50
	public static bool IsSideWeapon(LGDPEFPFOBK item) { }

	// RVA: 0x5DD8E9C Offset: 0x5DD8E9C VA: 0x5DD8E9C
	public static void AddPreCloseTime(uint value) { }

	// RVA: 0x5DD8FF8 Offset: 0x5DD8FF8 VA: 0x5DD8FF8
	public static Dictionary<HMGPJFPFGNN, Player> LocalUGCFactionMembers() { }

	// RVA: 0x5DD909C Offset: 0x5DD909C VA: 0x5DD909C
	public static bool IsPlayerInLocalUGCFaction(Player player) { }

	// RVA: 0x5DD91D4 Offset: 0x5DD91D4 VA: 0x5DD91D4
	public static string LocalUGCFactionEntityID() { }

	// RVA: 0x5DD9400 Offset: 0x5DD9400 VA: 0x5DD9400
	public static string LocalUGCTeamEntityID() { }

	// RVA: 0x5DD962C Offset: 0x5DD962C VA: 0x5DD962C
	public static bool ShowUGCFactionUI(KGBDNFLPHCL param = 2) { }

	// RVA: 0x5DD9834 Offset: 0x5DD9834 VA: 0x5DD9834
	public static bool ShowUGCTeamUI(OGALCIPJCNF param = 1) { }

	// RVA: 0x5DD997C Offset: 0x5DD997C VA: 0x5DD997C
	public static bool ShowUGCCustomMatchResult() { }

	// RVA: 0x5DD9B80 Offset: 0x5DD9B80 VA: 0x5DD9B80
	public static bool IsPlayerInLocalUGCTeam(Player player) { }

	// RVA: 0x5DD9CB8 Offset: 0x5DD9CB8 VA: 0x5DD9CB8
	public static bool IsGameEnableDelaySyncAvatarSyncAvatarProperties() { }

	// RVA: 0x5DD9E80 Offset: 0x5DD9E80 VA: 0x5DD9E80
	public static void ShowMsgPop(string content, float duration = 2) { }

	// RVA: 0x5DDA00C Offset: 0x5DDA00C VA: 0x5DDA00C
	public static int[] GetSaveInstructItemType() { }

	// RVA: 0x5DDA0B0 Offset: 0x5DDA0B0 VA: 0x5DDA0B0
	public static void SetSaveInstructItemType(List<int> types) { }

	// RVA: 0x5DDA1E0 Offset: 0x5DDA1E0 VA: 0x5DDA1E0
	public static bool get_UseExtremeOpt() { }

	// RVA: 0x5DD0754 Offset: 0x5DD0754 VA: 0x5DD0754
	public static bool GetOverrideUnlimitedAmmoSetting() { }

	// RVA: 0x5DD0838 Offset: 0x5DD0838 VA: 0x5DD0838
	public static bool IsSpecialUnLimitedAmmo() { }

	// RVA: 0x5DDA274 Offset: 0x5DDA274 VA: 0x5DDA274
	public static bool IsHighRankReviveCard(uint cardID) { }

	// RVA: 0x5DDA2DC Offset: 0x5DDA2DC VA: 0x5DDA2DC
	public static bool IsReviveCard(uint cardID) { }

	// RVA: 0x5DDA3D8 Offset: 0x5DDA3D8 VA: 0x5DDA3D8
	public static bool DebugFFI() { }

	// RVA: 0x5DDA418 Offset: 0x5DDA418 VA: 0x5DDA418
	public static bool DebugBRAntiAddiction() { }

	// RVA: 0x5DDA458 Offset: 0x5DDA458 VA: 0x5DDA458
	public static bool IsInGameRegionRankListEnabled() { }

	// RVA: 0x5DDA53C Offset: 0x5DDA53C VA: 0x5DDA53C
	public static bool TryGetBattleLevelModule(out BJEJIPHIAKJ module) { }

	// RVA: 0x5DDA694 Offset: 0x5DDA694 VA: 0x5DDA694
	public static bool CanOpenUI() { }

	// RVA: 0x5DDA758 Offset: 0x5DDA758 VA: 0x5DDA758
	public static bool CanOpenFrontendUI() { }

	// RVA: 0x5DDA868 Offset: 0x5DDA868 VA: 0x5DDA868
	public static bool NeedShowGlooAirdropGuide() { }

	// RVA: 0x5DDA96C Offset: 0x5DDA96C VA: 0x5DDA96C
	public static void AlreadyShowGlooAirdropGuide() { }

	// RVA: 0x5DDAB04 Offset: 0x5DDAB04 VA: 0x5DDAB04
	public static string HashStringToFileName(string inputString) { }

	// RVA: 0x5DDACC0 Offset: 0x5DDACC0 VA: 0x5DDACC0
	public static JNIAJLKONLL GetAIECAManager() { }

	// RVA: 0x5DDAD74 Offset: 0x5DDAD74 VA: 0x5DDAD74
	public static void TryRegisterBotAgentUI(BGFENGKFIAD type, UIButton button, bool register) { }

	// RVA: 0x5DDAE4C Offset: 0x5DDAE4C VA: 0x5DDAE4C
	public static void TryRegisterBotAgentPinReceiver(bool register, GameObject obj, string actionName, Func<string> runtimeData, bool isCircleHighlight, bool colliderOnlyOnWhenStartReceive = false) { }

	// RVA: 0x5DDAFA0 Offset: 0x5DDAFA0 VA: 0x5DDAFA0
	public static bool IsUseSplitMiniMap() { }

	// RVA: 0x5DDB0C8 Offset: 0x5DDB0C8 VA: 0x5DDB0C8
	public static bool CheckCanRankMatch(JAOINJHFCPM matchMode, bool showTips = true) { }

	// RVA: 0x5DDB7C0 Offset: 0x5DDB7C0 VA: 0x5DDB7C0
	public static bool IsGatewayGS() { }

	// RVA: 0x5DDB8D0 Offset: 0x5DDB8D0 VA: 0x5DDB8D0
	public static string GetDebugCSRandomEventAffixIDs() { }

	// RVA: 0x5DDBE80 Offset: 0x5DDBE80 VA: 0x5DDBE80
	public static bool SetDebugCSRandomEventAffixIDs(string rawValue) { }

	// RVA: 0x5DDB9E8 Offset: 0x5DDB9E8 VA: 0x5DDB9E8
	private static bool TryNormalizeDebugCSRandomEventAffixIDs(string rawValue, out string normalizedValue) { }

	// RVA: 0x5DDBFA4 Offset: 0x5DDBFA4 VA: 0x5DDBFA4
	public static void AddArcGeneratorToMatch(ArcGenerator arc) { }

	// RVA: 0x5DDC080 Offset: 0x5DDC080 VA: 0x5DDC080
	public static ArcGenerator FindArcGeneratorFromMatch(int groupID, int number) { }

	// RVA: 0x5DDC17C Offset: 0x5DDC17C VA: 0x5DDC17C
	public static void AddSlideDoorManager(SlideDoorManager door) { }

	// RVA: 0x5DDC258 Offset: 0x5DDC258 VA: 0x5DDC258
	public static List<SlideDoorManager> FindSlideDoorManager(uint groupID) { }

	// RVA: 0x5DDC338 Offset: 0x5DDC338 VA: 0x5DDC338
	public static void AddSlideColorManager(SlideColorManager mgr) { }

	// RVA: 0x5DDC414 Offset: 0x5DDC414 VA: 0x5DDC414
	public static SlideColorManager GetSlideColorManager() { }

	// RVA: 0x5DDC4E4 Offset: 0x5DDC4E4 VA: 0x5DDC4E4
	public static void UpdateSlideEnemyInfo(uint groupID, bool hasEnemy) { }

	// RVA: 0x5DDC5DC Offset: 0x5DDC5DC VA: 0x5DDC5DC
	public static bool SlideHasEnemyNearby(uint groupID) { }

	// RVA: 0x5DDC6BC Offset: 0x5DDC6BC VA: 0x5DDC6BC
	public static void UpdateSlideScanAreaInfo(uint groupID, bool isEnter) { }

	// RVA: 0x5DDC7B4 Offset: 0x5DDC7B4 VA: 0x5DDC7B4
	public static void ClearSlideScanAreaInfo() { }

	// RVA: 0x5DDC884 Offset: 0x5DDC884 VA: 0x5DDC884
	public static void SetEnterSlideScanAreaFlag() { }

	// RVA: 0x5DDC954 Offset: 0x5DDC954 VA: 0x5DDC954
	public static bool CheckEnterSlideScanAreaFlag() { }

	// RVA: 0x5DDCA28 Offset: 0x5DDCA28 VA: 0x5DDCA28
	public static bool IsEnterSlideScanArea(uint groupID) { }

	// RVA: 0x5DDCB08 Offset: 0x5DDCB08 VA: 0x5DDCB08
	public static SortedList<int, SortedList<int, ArcGenerator>> GetAllArcGenerator() { }

	// RVA: 0x5DDCBDC Offset: 0x5DDCBDC VA: 0x5DDCBDC
	public static Dictionary<int, BezierSlide> GetAllBezierSlides() { }

	// RVA: 0x5DDCCB0 Offset: 0x5DDCCB0 VA: 0x5DDCCB0
	public static BezierSlide GetBezierSlideByGroup(int groupID) { }

	// RVA: 0x5DDCD90 Offset: 0x5DDCD90 VA: 0x5DDCD90
	public static void AddBezierSlideToMatch(BezierSlide slide) { }

	// RVA: 0x5DDCE6C Offset: 0x5DDCE6C VA: 0x5DDCE6C
	public static void LoadSlideCsvConfig() { }

	// RVA: 0x5DDCF3C Offset: 0x5DDCF3C VA: 0x5DDCF3C
	public static Dictionary<uint, SlidePrefabConfig> GetSlidePrefabConfigs() { }

	// RVA: 0x5DDD00C Offset: 0x5DDD00C VA: 0x5DDD00C
	public static int GetShowGetOffSlideGuideCnt() { }

	// RVA: 0x5DDD0E8 Offset: 0x5DDD0E8 VA: 0x5DDD0E8
	public static void SetShowGetOffSlideGuide() { }

	// RVA: 0x5DDD1D8 Offset: 0x5DDD1D8 VA: 0x5DDD1D8
	public static bool IsFriendOBWithDelay() { }

	// RVA: 0x5DDD2C8 Offset: 0x5DDD2C8 VA: 0x5DDD2C8
	public static ulong GetAccountID() { }

	// RVA: 0x5DDD36C Offset: 0x5DDD36C VA: 0x5DDD36C
	public static float ReconnectTime() { }

	// RVA: 0x5DDD450 Offset: 0x5DDD450 VA: 0x5DDD450
	public static bool CheckTrainingModeMapNeedDownload(uint gameMode) { }

	// RVA: 0x5DCD6C4 Offset: 0x5DCD6C4 VA: 0x5DCD6C4
	public static bool IsSpecialWaitingIsland() { }

	// RVA: 0x5DDD7E8 Offset: 0x5DDD7E8 VA: 0x5DDD7E8
	public static uint CurReviveZoneRemainCount() { }

	// RVA: 0x5DDD8E0 Offset: 0x5DDD8E0 VA: 0x5DDD8E0
	public static uint CurReviveZoneUseMaxCount() { }

	// RVA: 0x5DDD9D8 Offset: 0x5DDD9D8 VA: 0x5DDD9D8
	public static float CurReviveZoneCloseTime() { }

	// RVA: 0x5DDDAD0 Offset: 0x5DDDAD0 VA: 0x5DDDAD0
	public static float CurReviveZoneDuration() { }

	// RVA: 0x5DDDBC8 Offset: 0x5DDDBC8 VA: 0x5DDDBC8
	public static bool IsIngameEighthOpen() { }

	// RVA: 0x5DDDC78 Offset: 0x5DDDC78 VA: 0x5DDDC78
	public static EighthLandModelLoadHelper EighthLandModeLoadHelper() { }

	// RVA: 0x5DDDD70 Offset: 0x5DDDD70 VA: 0x5DDDD70
	public static EntityVisualEffectManager GetGameVisualEffectManager() { }

	// RVA: 0x5DDDE40 Offset: 0x5DDDE40 VA: 0x5DDDE40
	public static ResourceID GetOnBoardPlaneSoundResID() { }

	// RVA: 0x5DDE1F4 Offset: 0x5DDE1F4 VA: 0x5DDE1F4
	public static int GetCurGroupModeOneSidePlayerCount(MHDHIJFMCHE groupMode) { }

	// RVA: 0x5DDE26C Offset: 0x5DDE26C VA: 0x5DDE26C
	public static ResourceID CurMatchParachutingBGM() { }

	// RVA: 0x5DDE354 Offset: 0x5DDE354 VA: 0x5DDE354
	public static bool IsLobbyTakephotoState() { }

	// RVA: 0x5DDE44C Offset: 0x5DDE44C VA: 0x5DDE44C
	public static bool IsPortraitCloseupTakePhotoState() { }

	// RVA: 0x5DDE544 Offset: 0x5DDE544 VA: 0x5DDE544
	public static bool IsProfileTakePhotoState() { }

	// RVA: 0x5DDE63C Offset: 0x5DDE63C VA: 0x5DDE63C
	public static UITakePhotoController GetLobbyTakephotoCtrl() { }

	// RVA: 0x5DDE728 Offset: 0x5DDE728 VA: 0x5DDE728
	public static bool IsSfRoleplayOpen() { }

	// RVA: 0x5DDE848 Offset: 0x5DDE848 VA: 0x5DDE848
	public static void PlaySFXAccordingToRole(HMGPJFPFGNN playerID, ResourceID sound, float volumeSelf = 0.9, float volumeTeammate = 0.9, float volumeEnemy = 1, bool lp2D = false) { }

	// RVA: 0x5DDECE4 Offset: 0x5DDECE4 VA: 0x5DDECE4
	public static bool IsAttachmentInValidForReinforcedWeapon(HIBNAJHCNIM type, LGDPEFPFOBK item) { }

	// RVA: 0x5DDEDDC Offset: 0x5DDEDDC VA: 0x5DDEDDC
	public static HKABCCFINIC GetWinterLand25MatchManager() { }

	// RVA: 0x5DDEED4 Offset: 0x5DDEED4 VA: 0x5DDEED4
	public static CMILJNEIBAM GetCarni25GPManager() { }

	// RVA: 0x5DDEFCC Offset: 0x5DDEFCC VA: 0x5DDEFCC
	public static bool IsCarni25GPOpen() { }

	// RVA: 0x5DDE118 Offset: 0x5DDE118 VA: 0x5DDE118
	public static bool IsNIP26_GPOpen() { }

	// RVA: 0x5DDF09C Offset: 0x5DDF09C VA: 0x5DDF09C
	public static CGNABIPCLIJ GetEnabledActivityBuildType() { }

	// RVA: 0x5DDF180 Offset: 0x5DDF180 VA: 0x5DDF180
	public static bool IsWL26_GPOpen() { }

	// RVA: 0x5DDF25C Offset: 0x5DDF25C VA: 0x5DDF25C
	public static bool IsCarni25CSOpen() { }

	// RVA: 0x5DDF32C Offset: 0x5DDF32C VA: 0x5DDF32C
	public static bool IsWinterLand25Open() { }

	// RVA: 0x5DDF3DC Offset: 0x5DDF3DC VA: 0x5DDF3DC
	public static bool IsWinterLand25SkateboardOpen() { }

	// RVA: 0x5DDF48C Offset: 0x5DDF48C VA: 0x5DDF48C
	public static bool IsTreasureHuntOpen() { }

	// RVA: 0x5DDF568 Offset: 0x5DDF568 VA: 0x5DDF568
	public static bool IsGB_GPOpen() { }

	// RVA: 0x5DDF644 Offset: 0x5DDF644 VA: 0x5DDF644
	public static bool IsJS_GPOpen() { }

	// RVA: 0x5DDF720 Offset: 0x5DDF720 VA: 0x5DDF720
	public static bool IsJSGhostOpen() { }

	// RVA: 0x5DDF844 Offset: 0x5DDF844 VA: 0x5DDF844
	public static bool IsSA_GPOpen() { }

	// RVA: 0x5DDF8DC Offset: 0x5DDF8DC VA: 0x5DDF8DC
	public static bool IsNinthGPCabinTipsOpen() { }

	// RVA: 0x5DDF974 Offset: 0x5DDF974 VA: 0x5DDF974
	public static bool IsLandingFightProtectGroupOpen() { }

	// RVA: 0x5DDFA0C Offset: 0x5DDFA0C VA: 0x5DDFA0C
	public static bool IsBloodmoonGPOpen() { }

	// RVA: 0x5DDFAA4 Offset: 0x5DDFAA4 VA: 0x5DDFAA4
	public static bool IsLoneWolfCasualMode() { }

	// RVA: 0x5DDFBC4 Offset: 0x5DDFBC4 VA: 0x5DDFBC4
	public static bool IsLoneWolfCasualSoloMode() { }

	// RVA: 0x5DDFC88 Offset: 0x5DDFC88 VA: 0x5DDFC88
	public static bool IsLoneWolfCasualDualMode() { }

	// RVA: 0x5DD7078 Offset: 0x5DD7078 VA: 0x5DD7078
	public static bool IsLoneWolfIntraTeamDuel() { }

	// RVA: 0x5DDFD4C Offset: 0x5DDFD4C VA: 0x5DDFD4C
	private static bool HasInGameLocalTeammate() { }

	// RVA: 0x5DDFE7C Offset: 0x5DDFE7C VA: 0x5DDFE7C
	public static bool IsSpecialPickupEffect() { }

	// RVA: 0x5DDFF0C Offset: 0x5DDFF0C VA: 0x5DDFF0C
	public static bool IsLocalTargetInLikeIIV1v1BattleScene() { }

	// RVA: 0x5DE0010 Offset: 0x5DE0010 VA: 0x5DE0010
	public static bool IsRelatedWeaponIDSwitch() { }

	// RVA: 0x5DE00A0 Offset: 0x5DE00A0 VA: 0x5DE00A0
	public static bool IsFullScreenPreviewRelatedUI() { }

	// RVA: 0x5DBD268 Offset: 0x5DBD268 VA: 0x5DBD268
	public static void SendDropMatchToService(EDropMatchReason reason, ulong matchId) { }

	// RVA: 0x5DE02C4 Offset: 0x5DE02C4 VA: 0x5DE02C4
	public static bool IsAdminAbuseMatch() { }

	// RVA: 0x5DE03C8 Offset: 0x5DE03C8 VA: 0x5DE03C8
	public static bool IsSoloGroupMode() { }

	// RVA: 0x5DE048C Offset: 0x5DE048C VA: 0x5DE048C
	public static bool IsMobileReplayJumping() { }

	// RVA: 0x5DE0534 Offset: 0x5DE0534 VA: 0x5DE0534
	public static bool IsLobbyVerticalPreviewAvatar() { }

	// RVA: 0x5DC48BC Offset: 0x5DC48BC VA: 0x5DC48BC
	public static bool IsModifierAvailable(DLOHMGBDAHA modify) { }

	// RVA: 0x5DE06B0 Offset: 0x5DE06B0 VA: 0x5DE06B0
	public static bool IsReplayJumping() { }

	// RVA: 0x5DE0770 Offset: 0x5DE0770 VA: 0x5DE0770
	public static DDDGAPMMKCL CurrentLandCollapseManager() { }

	// RVA: 0x5DE0868 Offset: 0x5DE0868 VA: 0x5DE0868
	public static DDDGAPMMKCL GetAndCreateLandCollapseManager() { }

	// RVA: 0x5DE0960 Offset: 0x5DE0960 VA: 0x5DE0960
	public static ResourceFallback GetCachedLocalizedResFallback(string resourceStr, ResourceID defaultResourceID) { }

	// RVA: 0x5DE0B40 Offset: 0x5DE0B40 VA: 0x5DE0B40
	public void .ctor() { }

	// RVA: 0x5DE0B48 Offset: 0x5DE0B48 VA: 0x5DE0B48
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ELobbyEntryReason // TypeDefIndex: 13526
{

	// Fields
	public int value__; // 0x0
	public const GameFacade.ELobbyEntryReason Default = 0;
	public const GameFacade.ELobbyEntryReason ReturnFromInGame = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EMPConnectionType // TypeDefIndex: 13527
{

	// Fields
	public int value__; // 0x0
	public const GameFacade.EMPConnectionType CREATE_NEW_CONN = 0;
	public const GameFacade.EMPConnectionType REUSE_OLD_CONN = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESocialLobbyState // TypeDefIndex: 13528
{

	// Fields
	public int value__; // 0x0
	public const GameFacade.ESocialLobbyState None = 0;
	public const GameFacade.ESocialLobbyState EnterNinthArea = 1;
	public const GameFacade.ESocialLobbyState EnterSocialArea = 2;
	public const GameFacade.ESocialLobbyState ExitNinthArea = 3;
	public const GameFacade.ESocialLobbyState ExitSocialArea = 4;
	public const GameFacade.ESocialLobbyState GotoMapMode = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass412_0<TRes> // TypeDefIndex: 13529
{

	// Fields
	public Action<HttpErrorCode, object> onFinished; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B35610 Offset: 0x7B35610 VA: 0x7B35610
	|-GameFacade.<>c__DisplayClass412_0<object>..ctor
	|
	|-RVA: 0x7B35834 Offset: 0x7B35834 VA: 0x7B35834
	|-GameFacade.<>c__DisplayClass412_0<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void <SendServerRequest>b__0(HttpErrorCode errorCode, object res) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B35618 Offset: 0x7B35618 VA: 0x7B35618
	|-GameFacade.<>c__DisplayClass412_0<object>.<SendServerRequest>b__0
	|
	|-RVA: 0x7B3583C Offset: 0x7B3583C VA: 0x7B3583C
	|-GameFacade.<>c__DisplayClass412_0<__Il2CppFullySharedGenericType>.<SendServerRequest>b__0
	*/
}
