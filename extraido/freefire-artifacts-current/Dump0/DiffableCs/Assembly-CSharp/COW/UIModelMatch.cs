// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIModelMatch : UIBaseModel // TypeDefIndex: 26620
{

	// Fields
	private const string MatchResultTrainingTipLastShownKey = "MatchResultTrainingTipLastShown";
	public Nullable<Vector3> LobbySocialAreaLastPlayerPos; // 0x1C
	public Nullable<Vector3> LobbySocialAreaLastPlayerForward; // 0x2C
	public Nullable<Quaternion> LobbySocialAreaLastPlayerAimRotation; // 0x3C
	public HashSet<ulong> LobbySocialAreaSkipGroupAnimUserIds; // 0x50
	public const uint PropID_NewbieGuideDesc = 1;
	public const uint PropID_MatchTime = 2;
	public const uint PropID_LocalPlayerKillCount = 4;
	public const uint PropID_RemainingPlayer = 8;
	public const uint PropID_KillOccurs = 16;
	public const uint PropID_TeammateAceEnemyTeam = 32;
	public const uint PropID_PickupListChanged = 64;
	public const uint PropID_SniperOn = 128;
	public const uint PropID_RefreshMatchResult = 256;
	public const uint PropID_TeammateAdd = 512;
	public const uint PropID_TeammateDel = 1024;
	public const uint PropID_ObservePlayerKillCount = 2048;
	public const uint PropID_ObserverPlayerChanged = 4096;
	public const uint PropID_BattleInfo = 8192;
	public const uint PropID_TargetPlayerKillOccurs = 16384;
	public const uint PropID_TeamateKnockDown = 32768;
	public const uint PropID_ObserverTeammateSwitch = 65536;
	public const uint PropID_KnockOtherDown = 131072;
	public const uint PropID_EPRankingChange = 262144;
	public const uint PropID_EPRankingTopChange = 524288;
	public const uint PropID_RedEnvelopeInfo = 1048576;
	public const uint PropID_PVEEnemyRemaingCount = 2097152;
	public const uint PropID_PVEEnemyKillCount = 4194304;
	public const uint PropID_PVETurnCount = 8388608;
	public const uint PropID_LocalPlayerDeathCount = 16777216;
	public const uint PropID_ObservePlayerDeathCount = 33554432;
	public const uint PropID_BombMatchBombInfoChange = 67108864;
	public const uint PropID_BanknoteMatchUnlockInfoChange = 134217728;
	public const uint PropID_AskPurchaseUpdate = 268435456;
	public const uint PropID_REVIVEINFO = 268435456;
	public const uint PropID_SYSTEMKILL = 268435456;
	public const uint PropID_GetMatchBlackList = 268435456;
	public const uint KILL_FLAG_FIRST_BLOOD = 1;
	private Dictionary<HMGPJFPFGNN, int> m_MatchKillCount; // 0x58
	private Dictionary<HMGPJFPFGNN, int> m_MatchDeathCount; // 0x60
	public Dictionary<HMGPJFPFGNN, string> KilledBySystemPlayerDict; // 0x68
	public Dictionary<HMGPJFPFGNN, string> KilledBySystemTeammateDict; // 0x70
	private Dictionary<HMGPJFPFGNN, ulong> m_PlayerAceTimeDict; // 0x78
	private bool m_IsMatchMaking; // 0x80
	private MatchModelKillData m_Data; // 0x88
	private Dictionary<ulong, int> m_AccountIDToTeamIndex; // 0x90
	public const int COUNT_DOWN_SECOND = 5;
	public uint RunningMatchingTime; // 0x98
	public uint EstimateTime; // 0x9C
	public uint ReShowGameMode; // 0xA0
	public uint ReShowMatchMode; // 0xA4
	private const int ContinueKnockDownNeedCountBeforeAceInBr = 4;
	private HashSet<uint> m_MapLegendSet; // 0xA8
	private int m_MatchTime; // 0xB0
	private const int ObserverTrackingItemStateSlotCount = 4;
	private readonly UIModelMatch.ObserverTrackingItemStateSlotCache[] m_ObserverTrackingItemStateSlots; // 0xB8
	private uint m_ObserverTrackingItemStatePlayerID; // 0xC0
	private const int EPBADGE_RANKING_FILTER = 10;
	private List<EPPlayerInfo> m_ElitePassRankingList; // 0xC8
	private EPPlayerInfo m_LocalPlayerElitePassInfo; // 0xD0
	public List<uint> ListOverloadSceneCount; // 0xD8
	public bool SaveLocalPlayerTeammates; // 0xE0
	public List<PlayerData> LocalPlayerTeammates; // 0xE8
	public int MatchEndRank; // 0xF0
	public List<byte> GroupMedals; // 0xF8
	private List<ulong> m_LastMatchPlayerTeammates; // 0x100
	private Queue<List<ulong>> m_Last10MatchPlayerTeammates; // 0x108
	private int m_PreRank; // 0x110
	private int m_CurRank; // 0x114
	private JAOINJHFCPM m_RankPromoteMatchMode; // 0x118
	public byte LocalTeamId; // 0x11C
	public int Team1Score; // 0x120
	public int Team2Score; // 0x124
	private List<CandidateReporteeData> m_KillerList; // 0x128
	private CandidateReporteeData m_KillerData; // 0x130
	private CandidateReporteeData m_KnockDownerData; // 0x138
	public bool BanAvatarActiveSkill; // 0x140
	public bool BanAvatarPassiveSkill; // 0x141
	public uint CDPercentForAllActiveSkill; // 0x144
	public Dictionary<string, uint> CDPercentPerActiveSkill; // 0x148
	[CompilerGenerated]
	private bool <IsChickenPlayerObserver>k__BackingField; // 0x150
	[CompilerGenerated]
	private bool <IsCustomRoomSettingHideKillInfo>k__BackingField; // 0x151
	[CompilerGenerated]
	private bool <IsCustomRoomSettingNoSkill>k__BackingField; // 0x152
	[CompilerGenerated]
	private bool <IsCustomRoomSettingHideCloth>k__BackingField; // 0x153
	[CompilerGenerated]
	private bool <IsCustomRoomSettingUnlimitedAmmo>k__BackingField; // 0x154
	[CompilerGenerated]
	private bool <IsCustomRoomSettingUnlimitedGloowall>k__BackingField; // 0x155
	[CompilerGenerated]
	private bool <IsCustomRoomSettingUnlimitedThrowables>k__BackingField; // 0x156
	[CompilerGenerated]
	private bool <MapUIShowDeadBoxEnable>k__BackingField; // 0x157
	[CompilerGenerated]
	private bool <IsNoPowerGun>k__BackingField; // 0x158
	[CompilerGenerated]
	private bool <IsCustomRoomSettingNoHud>k__BackingField; // 0x159
	[CompilerGenerated]
	private bool <IsCustomRoomSettingFriendDmg>k__BackingField; // 0x15A
	[CompilerGenerated]
	private bool <IsCustomRoomSettingInGameChatOpen>k__BackingField; // 0x15B
	[CompilerGenerated]
	private bool <IsCustomRoomSettingNoAuxAim>k__BackingField; // 0x15C
	[CompilerGenerated]
	private bool <IsCustomRoomSettingAutoReviveEnabled>k__BackingField; // 0x15D
	[CompilerGenerated]
	private bool <IsSoloReviveMatchMode>k__BackingField; // 0x15E
	[CompilerGenerated]
	private bool <IsSoloRevivePointEnabled>k__BackingField; // 0x15F
	[CompilerGenerated]
	private bool <IsCustomRoomPrivilageVoiceOpen>k__BackingField; // 0x160
	[CompilerGenerated]
	private bool <IsCustomRoomSettingNoTakePhoto>k__BackingField; // 0x161
	[CompilerGenerated]
	private bool <IsCustomRoomAndHeadShotOnly>k__BackingField; // 0x162
	private bool isMobileReplayEnabled; // 0x163
	private string m_WorkshopShareCode; // 0x168
	[CompilerGenerated]
	private string <WorkshopMapName>k__BackingField; // 0x170
	[CompilerGenerated]
	private bool <ShowingHallOverMask>k__BackingField; // 0x178
	[CompilerGenerated]
	private bool <UserControlDirty>k__BackingField; // 0x179
	[CompilerGenerated]
	private bool <EnableEPRecoveryOverwrite>k__BackingField; // 0x17A
	[CompilerGenerated]
	private ulong <MVPPlayerUID>k__BackingField; // 0x180
	[CompilerGenerated]
	private TeammateStats <RecommendCriticalData>k__BackingField; // 0x188
	[CompilerGenerated]
	private EMatchRecommendCriticalType <RecommendCriticalType>k__BackingField; // 0x190
	public List<GroupJoinRequestNtf> CacheGroupJoinRequestNtf; // 0x198
	public List<GroupInviteNtf> CacheGroupInviteNtf; // 0x1A0
	[CompilerGenerated]
	private MatchResultHighlightWindowInfo <HighlightWindowInfo>k__BackingField; // 0x1A8
	[CompilerGenerated]
	private bool <HideClientDamageShow>k__BackingField; // 0x1B0
	[CompilerGenerated]
	private int <PlayerShowDamageTypePref>k__BackingField; // 0x1B4
	[CompilerGenerated]
	private bool <IsKickOutByUGC>k__BackingField; // 0x1B8
	[CompilerGenerated]
	private float <InventoryTransferItemDis>k__BackingField; // 0x1BC
	private List<HMGPJFPFGNN> m_LocalTeamPlayerIDs; // 0x1C0
	private List<HMGPJFPFGNN> m_OppoTeamPlayerIDs; // 0x1C8
	private Dictionary<byte, List<HMGPJFPFGNN>> m_TeamPlayerIDs; // 0x1D0
	private List<ulong> m_LocalSubTeamIDs; // 0x1D8
	private Dictionary<byte, List<PlayerData>> m_TeamPlayerDic; // 0x1E0
	private List<ResultTeamData> m_MatchResult; // 0x1E8
	private List<PlayerData> m_PlayerDataList; // 0x1F0
	private MatchStatsRes m_PendingMatchResultData; // 0x1F8
	private List<TeammateStats> m_ArmsRaceAllPlayerStats; // 0x200
	private Dictionary<ulong, ExternalIconInfo> m_DicExternalInfos; // 0x208
	private List<Vector4> m_MotionPlatformCheckAreas; // 0x210
	private List<Vector4> m_MotionPlatformForbiddenDummyZones; // 0x218
	private List<Vector4> m_MotionPlatformForbiddenPersonalAirdropZones; // 0x220
	[CompilerGenerated]
	private NDBAPALGBFN <OnlineGameMode>k__BackingField; // 0x228
	[CompilerGenerated]
	private int <AveragePing>k__BackingField; // 0x22C
	[CompilerGenerated]
	private int <OverPingCount>k__BackingField; // 0x230
	[CompilerGenerated]
	private bool <IsWifiAndCellularConnected>k__BackingField; // 0x234
	[CompilerGenerated]
	private bool <NeedShowRematchReason>k__BackingField; // 0x235
	[CompilerGenerated]
	private bool <NeedShowMatchMakingRematchUIFX>k__BackingField; // 0x236
	[CompilerGenerated]
	private EMatchReasonTextKey <ReShowMatchReasonTextKey>k__BackingField; // 0x238
	private bool m_HasGetGameplaySurvey; // 0x23C
	private bool m_IsRequestingGameplaySurvey; // 0x23D
	private List<GameplaySurveyDesc> m_GameplayWebSurveyDescs; // 0x240
	private List<GameplayFeedbackQuestionDesc> m_GameplayFeedbackQuestionDesc; // 0x248
	private Dictionary<uint, GameplayFeedbackOptionDesc> m_DicOptionIdToOptionDesc; // 0x250
	private List<GameplayFeedbackDesc> m_GameplayFeedbackDescs; // 0x258
	private List<QuickFeedbackQuestDesc> m_QuickFeedbackQuestDescs; // 0x260
	private uint m_CurrentMatchFeedbackQuestionId; // 0x268
	private HashSet<HMGPJFPFGNN> m_HasRequestedAddFriendInGame; // 0x270
	private MatchStatsBrief m_MatchStatsBrief; // 0x278
	private CSMatchStatsBrief m_CSMatchStatsBrief; // 0x280
	private List<ProficiencyChangeNtf> m_CacheProficiencyChangeNtfList; // 0x288
	private bool m_NeedShowExtraResultBG; // 0x290
	private ulong m_LastMatchRecordUserID; // 0x298
	private string m_LastMatchRecordUserName; // 0x2A0
	private bool m_RecordedPlayer; // 0x2A8
	private bool m_HasLeaveGame; // 0x2A9
	public bool KeepLastMatchResultOnNextStartMatch; // 0x2AA
	private bool m_IsInviteInGamePlayerEnabled; // 0x2AB
	private ulong m_VFXLobbyStartMatchMakingNextPlayTime; // 0x2B0
	public List<uint> QuickMatchShowList; // 0x2B8
	public List<uint> QuickMatchMatchModeList; // 0x2C0
	public List<uint> QuickMatchGameModeList; // 0x2C8
	public List<uint> QuickMatchGroupModeList; // 0x2D0
	public Dictionary<long, MatchmakingTipsNewDesc> m_DictParamToMatchmakingTipsNewDesc; // 0x2D8
	private List<AccountInfoBasic> m_MatchBlackList; // 0x2E0
	private bool m_GetMatchBlackList; // 0x2E8
	private int m_MaxMatchBlacklistCount; // 0x2EC
	public int MaxMatchBlacklistDay; // 0x2F0
	public int MaxMatchBlackListPrimaAdditional; // 0x2F4
	[CompilerGenerated]
	private bool <NeedGuideBlockAfterReport>k__BackingField; // 0x2F8
	public bool IsPostMatchMatchMaking; // 0x2F9
	private Dictionary<ulong, long> m_MatchBlackPlayerTimeDict; // 0x300
	private List<ThumbUpTutorialDesc> m_ThumbUpTutorialDesc; // 0x308
	private List<NewbiePresetDesc> m_NewbiePresetDesc; // 0x310
	public bool m_DisableRequestGuideAvatar; // 0x318
	private bool m_HaveGetNewbieGuideDesc; // 0x319
	public bool IsForceTutorialGameFinished; // 0x31A
	private List<MatchResultRewardInfo> m_MatchResultRewardList; // 0x320
	private List<MatchPregameInfo> m_LoadingPlayerInfo; // 0x328
	public ulong LastMatchTs; // 0x330
	public UIModelMatch.LastMatchTypeEnum LastMatchType; // 0x338
	private int m_LocalPlayerKillCount; // 0x33C
	private int m_LocalPlayerDeathCount; // 0x340
	public int LocalPlayerPendingReviveEndTimeMs; // 0x344
	public uint LocalPlayerCurLeftFreeAutoReviveNum; // 0x348
	public uint LocalPlayerCurMaxFreeAutoReviveNum; // 0x34C
	public uint LocalPlayerCurReviveCoinNum; // 0x350
	public uint LocalPlayerCurReviveCoinCost; // 0x354
	public uint LocalPlayerCurGemNum; // 0x358
	public uint LocalPlayerCurReviveGemCost; // 0x35C
	public bool IsLocalPlayerCanUseGemRevive; // 0x360
	private int m_RemainingPlayerCount_max; // 0x364
	private int m_RemainingPlayerCount; // 0x368
	private UIModelMatch.PlayerDeadInfo m_PlayerDeadInfoData; // 0x370
	private UIModelMatch.PlayerDeadInfo m_LocalPlayerDeadInfoData; // 0x378
	private ulong m_LastMatchEndTimeStamp; // 0x380
	private MatchIncome m_LastMatchIncome; // 0x388
	private MatchStats m_LastMatchStats; // 0x390
	private HuntingGroundRecords m_LastHuntingGroundRecords; // 0x398
	private HippoMatchStatsBrief m_LastHippoMatchStatsBrief; // 0x3A0
	private HuntingGroundLikePVERecords m_LastHGLikePVERecords; // 0x3A8
	private bool m_IsLowest; // 0x3B0
	private bool m_HasPendingMatchRequest; // 0x3B1
	private float m_TimeLastKnockDown; // 0x3B4
	private float m_TimeLastKill; // 0x3B8
	private float m_TimeNoQuickChat; // 0x3BC
	private float m_TimeNoOverlapQuickChat; // 0x3C0
	private IEnumerator AcceptInviteToSocialCoroutine; // 0x3C8
	private IEnumerator RequestJoinSocialAreaCoroutine; // 0x3D0
	private const string CarryNoticeShownKeyFmt = "SocialLobbySRB_NoticeCarry_{0}";
	private const string RideNoticeShownKeyFmt = "SocialLobbySRB_NoticeRide_{0}";
	private const string CarryTriggerGuideShownKeyFmt = "SocialLobbySRB_TriggerGuide_{0}";
	private const string CarryBattleFireBtnUsedKeyPrefix = "CarryBattleAttackBtnFireUsed_";
	private bool m_CarryNoticeLoaded; // 0x3D8
	private bool m_ShownCarryNotice; // 0x3D9
	private bool m_ShownRideNotice; // 0x3DA
	private bool m_ShownCarryTriggerGuide; // 0x3DB
	private bool m_CarryBattleFireBtnUsedLoaded; // 0x3DC
	private bool m_CarryBattleFireBtnUsed; // 0x3DD
	private List<HMGPJFPFGNN> m_EmoteLeaderList; // 0x3E0
	private HMGPJFPFGNN m_LocalFollowEmoteLeader; // 0x3E8
	private uint m_LeadEmoteSimTick; // 0x400
	private bool m_HasClickWaitingPhaseThumbUp; // 0x404
	private HashSet<HMGPJFPFGNN> m_LikedPlayerSet; // 0x408
	private HashSet<ulong> m_ReportedPlayerSet; // 0x410
	private HashSet<HMGPJFPFGNN> m_FriendlyInteractionPlayerSet; // 0x418
	private Dictionary<ulong, HashSet<ulong>> m_Match2ReportedPlayer; // 0x420
	private Dictionary<ulong, byte> m_CacheUserPlatform; // 0x428
	private Dictionary<ulong, string> m_CacheUserClientVersion; // 0x430
	private Dictionary<ulong, uint> m_CacheUserClientType; // 0x438
	private HashSet<HMGPJFPFGNN> m_RequestedPlayerSet; // 0x440
	private int m_PVERemainingEnemyCount; // 0x448
	private int m_PVETurnCount; // 0x44C
	private int m_PVEMaxTurnCount; // 0x450
	public Dictionary<HMGPJFPFGNN, int> m_PlayerPVEEnemyKillMap; // 0x458
	private int m_CSWinTeamIdCurRound; // 0x460
	private int m_LocalFactionID; // 0x464
	private FakeSubmitRes m_ClanMatchResult; // 0x468
	private int m_ODLocalFactionID; // 0x470
	private int m_LocalPlayerArmsLevel; // 0x474
	private int m_OpponentPlayerArmsLevel; // 0x478
	private int m_UnlockItemIndex; // 0x47C
	private int m_UnlockLevel; // 0x480
	private List<uint> m_AllLevelEquipList; // 0x488
	private int m_OneLevelSetCount; // 0x490
	private List<byte> m_PlayerSelectedEquipIndexList; // 0x498
	private uint m_CommonEquipSetGroupBit; // 0x4A0
	private List<uint> m_CommonEquipSetList; // 0x4A8
	private List<byte> m_CSSORankList; // 0x4B0
	private List<byte> m_CSSOLastRoundRankList; // 0x4B8
	private List<byte> m_CSSOTeamsHPList; // 0x4C0
	private List<byte> m_CSSOLastRoundTeamsHPList; // 0x4C8
	private Dictionary<byte, int> m_CSSOTeamIndexDict; // 0x4D0
	private Dictionary<HMGPJFPFGNN, uint> m_CSSOPlayerZoneIndexDict; // 0x4D8
	private Dictionary<byte, bool> m_CSSOBattleResults; // 0x4E0
	private Dictionary<HMGPJFPFGNN, GDOBFJAHNPH> m_CSSOPlayerKillInfos; // 0x4E8
	private Dictionary<uint, bool> m_CSSOZoneIndexSpecial; // 0x4F0
	private Dictionary<byte, byte> m_CSSOTeamEliminateInfo; // 0x4F8
	private Dictionary<int, uint> m_CSSOTeamColorDict; // 0x500
	private Dictionary<int, uint> m_CSSOTeamNameColorDict; // 0x508
	private Dictionary<int, string> m_CSSOTeamBBCodeColorDict; // 0x510
	private Dictionary<int, string> m_CSSOTeamNameDict; // 0x518
	private Dictionary<int, string> m_CSSORankStringDict; // 0x520
	private Dictionary<int, float> m_TDShowOverEffectTime; // 0x528
	[CompilerGenerated]
	private bool <HideArrowOnMinimap>k__BackingField; // 0x530
	private Dictionary<HMGPJFPFGNN, AskCSPurchaseInfo> m_PlayerAskPurchaseDic; // 0x538
	private static int s_NextAskSequence; // 0x0
	private Dictionary<byte, NDMBFNHPDMG> m_LWSOTeamInfoDict; // 0x540
	private Dictionary<byte, int> m_LWSOTeamInfoLastRoundResult; // 0x548
	private Dictionary<uint, BPLMMFEBONM> m_LWSOPlayerKillInfoDict; // 0x550
	private HMGPJFPFGNN m_DeathMatchKillerKingID; // 0x558
	private Dictionary<HMGPJFPFGNN, uint> m_FootballPlayerSkillRelation; // 0x570
	private Dictionary<uint, int> m_FootballSkillPlayerRelation; // 0x578
	private Dictionary<uint, uint> m_InGameFeedBackIdToPriorityId; // 0x580
	private bool m_PersistentDataCurPlayerDicDirty; // 0x588
	private Dictionary<HMGPJFPFGNN, UIHudRegionLeaderboardItemController.CurMatchPlayerInfo> m_PersistentDataCurMatchPlayerDic; // 0x590
	private List<UIHudRegionLeaderboardItemController.RegionRankPlayerInfo> m_PersistentDataRegionRankPlayerList; // 0x598
	public byte OpenEvents; // 0x5A0
	private HashSet<HMGPJFPFGNN> m_SuperEmoteLikedPlayerSet; // 0x5A8
	private bool m_CanSendHonorChallengeChat; // 0x5B0
	private HMGPJFPFGNN m_HonorChallengeChatTargetPlayerID; // 0x5B8
	public ulong LonewolfTargetAccountID; // 0x5D0
	public bool LonewolfTargetIsLogout; // 0x5D8
	private string m_LonewolfTargetLockRegion; // 0x5E0
	private List<LBKJJLOAPDN> m_TrainingMatchBattleReviveShopList; // 0x5E8
	private IEnumerator m_CancelMemberReadyCoroutine; // 0x5F0
	private uint m_Match3DLobbyCoroutineID; // 0x5F8
	private UIWaitingForRequestController m_WaitingForRequestController; // 0x600
	private const string TrainingShopNewTagItemKeyPrefix = "TrainingShopNewTagItem_";
	private readonly HashSet<uint> m_TrainingShopUnreadNewItemIds; // 0x608
	private readonly HashSet<uint> m_TrainingShopSeenNewItemIds; // 0x610
	private readonly HashSet<uint> m_TrainingShopCheckedNewItemIds; // 0x618
	private ulong m_TrainingShopNewTagAccountId; // 0x620

	// Properties
	public bool IsMatchMaking { get; set; }
	public int MatchTime { get; }
	public MapConfigData MapConfig { get; }
	public List<EPPlayerInfo> ElitePassRankingList { get; }
	public EPPlayerInfo LocalPlayerElitePassInfo { get; }
	public List<ulong> LastMatchPlayerTeammates { get; }
	public Queue<List<ulong>> Last10MatchPlayerTeammates { get; }
	public bool IsChickenPlayerObserver { get; set; }
	public bool IsCustomRoomSettingHideKillInfo { get; set; }
	public bool IsCustomRoomSettingNoSkill { get; set; }
	public bool IsCustomRoomSettingHideCloth { get; set; }
	public bool IsCustomRoomSettingUnlimitedAmmo { get; set; }
	public bool IsCustomRoomSettingUnlimitedGloowall { get; set; }
	public bool IsCustomRoomSettingUnlimitedThrowables { get; set; }
	public bool MapUIShowDeadBoxEnable { get; set; }
	public bool IsNoPowerGun { get; set; }
	public bool IsCustomRoomSettingNoHud { get; set; }
	public bool IsCustomRoomSettingFriendDmg { get; set; }
	public bool IsCustomRoomSettingInGameChatOpen { get; set; }
	public bool IsCustomRoomSettingNoAuxAim { get; set; }
	public bool IsCustomRoomSettingAutoReviveEnabled { get; set; }
	public bool IsSoloReviveMatchMode { get; set; }
	public bool IsSoloRevivePointEnabled { get; set; }
	public bool IsCustomRoomPrivilageVoiceOpen { get; set; }
	public bool IsCustomRoomSettingNoTakePhoto { get; set; }
	public bool IsCustomRoomAndHeadShotOnly { get; set; }
	public bool IsMobileReplayEnabled { get; set; }
	public string WorkshopShareCode { get; set; }
	public string WorkshopMapName { get; set; }
	public bool ShowingHallOverMask { get; set; }
	public bool UserControlDirty { get; set; }
	public bool EnableEPRecoveryOverwrite { get; set; }
	public ulong MVPPlayerUID { get; set; }
	public TeammateStats RecommendCriticalData { get; set; }
	public EMatchRecommendCriticalType RecommendCriticalType { get; set; }
	public MatchResultHighlightWindowInfo HighlightWindowInfo { get; set; }
	public bool HideClientDamageShow { get; set; }
	public int PlayerShowDamageTypePref { get; set; }
	public bool IsKickOutByUGC { get; set; }
	public float InventoryTransferItemDis { get; set; }
	public List<TeammateStats> ArmsRaceAllPlayerStats { get; }
	public NDBAPALGBFN OnlineGameMode { get; set; }
	public int AveragePing { get; set; }
	public int OverPingCount { get; set; }
	public bool IsWifiAndCellularConnected { get; set; }
	public bool NeedShowRematchReason { get; set; }
	public bool NeedShowMatchMakingRematchUIFX { get; set; }
	public EMatchReasonTextKey ReShowMatchReasonTextKey { get; set; }
	public MatchStatsBrief MatchStatsBrief { get; set; }
	public CSMatchStatsBrief CSMatchStatsBrief { get; set; }
	public List<ProficiencyChangeNtf> CacheProficiencyChangeNtfList { get; }
	public List<HMGPJFPFGNN> MLocalTeamPlayerIDs { get; }
	public List<HMGPJFPFGNN> MOppoTeamPlayerIDs { get; }
	public bool NeedShowExtraResultBG { get; set; }
	public ulong LastMatchRecordUserID { get; set; }
	public string LastMatchRecordUserName { get; set; }
	public bool HasLeaveGame { get; }
	public bool IsInviteInGamePlayerEnabled { get; }
	public ulong VFXLobbyStartMatchMakingNextPlayTime { get; set; }
	public Dictionary<ulong, ExternalIconInfo> DicExternalIconInfos { get; }
	public List<GameplayFeedbackQuestionDesc> GameplayFeedbackQuestionDescs { get; }
	public Dictionary<uint, GameplayFeedbackOptionDesc> DicOptionIdToOptionDesc { get; }
	public List<GameplaySurveyDesc> GameplaySurveyDescs { get; }
	public List<GameplayFeedbackDesc> GameplayFeedbackDescs { get; }
	public List<QuickFeedbackQuestDesc> QuickFeedbackQuestDescs { get; }
	public bool HasGetGameplaySurvey { get; }
	public uint CurrentMatchFeedbackQuestionId { get; set; }
	public List<AccountInfoBasic> MatchBlackList { get; }
	public int MaxMatchBlacklistCount { get; }
	public bool NeedGuideBlockAfterReport { get; set; }
	public List<MatchResultRewardInfo> MatchResultRewardList { get; }
	public int LocalPlayerKillCount { get; }
	public int LocalPlayerDeathCount { get; }
	public int LocalPlayerAssistCount { get; }
	public float LocalPlayerKDA { get; }
	public int RemainingPlayerCountMax { get; }
	public int RemainingPlayerCount { get; }
	public UIModelMatch.PlayerDeadInfo PlayerDeadInfoData { get; }
	public UIModelMatch.PlayerDeadInfo LocalPlayerDeadInfoData { get; }
	public ulong LastMatchEndTimeStamp { get; }
	public MatchIncome LastMatchIncome { get; }
	public MatchStats LastMatchStats { get; }
	public HuntingGroundRecords LastHuntingGroundRecords { get; }
	public HippoMatchStatsBrief LastHippoMatchStatsBrief { get; }
	public HuntingGroundLikePVERecords LastHGLikePVERecords { get; }
	public bool HasPendingMatchRequest { get; set; }
	public bool HasShownCarryNotice { get; }
	public bool HasShownRideNotice { get; }
	public bool HasShownCarryTriggerGuide { get; }
	public bool HasClickWaitingPhaseThumbUp { get; }
	public HashSet<HMGPJFPFGNN> LikedPlayerSet { get; }
	public HashSet<ulong> ReportedPlayerSet { get; }
	public HashSet<HMGPJFPFGNN> FriendlyInteractionPlayerSet { get; }
	public Dictionary<ulong, HashSet<ulong>> Match2ReportedPlayer { get; }
	public HashSet<HMGPJFPFGNN> RequestedPlayerSet { get; }
	public int PVERemainingEnemyCount { get; }
	public int PVETurnCount { get; }
	public int PVEMaxTurnCount { get; }
	public int LocalPlayerPveEnemyKillCount { get; }
	public int MCSLocalTeamId { get; }
	public int CSTeamIdEyesOn { get; }
	public int CSWinTeamIdCurRound { get; }
	public int LocalODFaction { get; }
	public int LocalFactionID { get; }
	public bool IsLocalFactionInLeft { get; }
	public int LocalPlayerArmsLevel { get; }
	public int OpponentPlayerArmsLevel { get; }
	public int UnlockItemIndex { get; }
	public int UnlockLevel { get; }
	public List<uint> AllLevelEquipList { get; }
	public int OneLevelSetCount { get; }
	public List<byte> PlayerSelectedEquipIndexList { get; }
	public List<uint> CommonEquipSetGroup { get; }
	public bool HideArrowOnMinimap { get; set; }
	public HMGPJFPFGNN DeathMatchKillerKing { get; set; }
	private Dictionary<uint, uint> InGameFeedBackIdToPriorityId { get; }
	public HashSet<HMGPJFPFGNN> SuperEmoteLikedPlayerSet { get; }
	public bool CanSendHonorChallengeChat { get; }
	public string LonewolfTargetLockRegion { get; set; }

	// Methods

	// RVA: 0x4A98254 Offset: 0x4A98254 VA: 0x4A98254
	public List<uint> GetMatchResultTrainingRecommendations(MatchIncome income) { }

	// RVA: 0x4A985A4 Offset: 0x4A985A4 VA: 0x4A985A4
	public void RecordMatchResultTrainingTipShown() { }

	// RVA: 0x4A986F0 Offset: 0x4A986F0 VA: 0x4A986F0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4A9874C Offset: 0x4A9874C VA: 0x4A9874C
	public bool get_IsMatchMaking() { }

	// RVA: 0x4A987A4 Offset: 0x4A987A4 VA: 0x4A987A4
	public void set_IsMatchMaking(bool value) { }

	// RVA: 0x4A98AA4 Offset: 0x4A98AA4 VA: 0x4A98AA4
	public int get_MatchTime() { }

	// RVA: 0x4A98AFC Offset: 0x4A98AFC VA: 0x4A98AFC
	public MapConfigData get_MapConfig() { }

	// RVA: 0x4A98B9C Offset: 0x4A98B9C VA: 0x4A98B9C
	public List<EPPlayerInfo> get_ElitePassRankingList() { }

	// RVA: 0x4A98BF4 Offset: 0x4A98BF4 VA: 0x4A98BF4
	public EPPlayerInfo get_LocalPlayerElitePassInfo() { }

	// RVA: 0x4A98C4C Offset: 0x4A98C4C VA: 0x4A98C4C
	public List<ulong> get_LastMatchPlayerTeammates() { }

	// RVA: 0x4A98CAC Offset: 0x4A98CAC VA: 0x4A98CAC
	public Queue<List<ulong>> get_Last10MatchPlayerTeammates() { }

	[CompilerGenerated]
	// RVA: 0x4A98D0C Offset: 0x4A98D0C VA: 0x4A98D0C
	public bool get_IsChickenPlayerObserver() { }

	[CompilerGenerated]
	// RVA: 0x4A98D14 Offset: 0x4A98D14 VA: 0x4A98D14
	public void set_IsChickenPlayerObserver(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A98D1C Offset: 0x4A98D1C VA: 0x4A98D1C
	public bool get_IsCustomRoomSettingHideKillInfo() { }

	[CompilerGenerated]
	// RVA: 0x4A98D24 Offset: 0x4A98D24 VA: 0x4A98D24
	public void set_IsCustomRoomSettingHideKillInfo(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A98D2C Offset: 0x4A98D2C VA: 0x4A98D2C
	public bool get_IsCustomRoomSettingNoSkill() { }

	[CompilerGenerated]
	// RVA: 0x4A98D34 Offset: 0x4A98D34 VA: 0x4A98D34
	public void set_IsCustomRoomSettingNoSkill(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A98D3C Offset: 0x4A98D3C VA: 0x4A98D3C
	public bool get_IsCustomRoomSettingHideCloth() { }

	[CompilerGenerated]
	// RVA: 0x4A98D44 Offset: 0x4A98D44 VA: 0x4A98D44
	public void set_IsCustomRoomSettingHideCloth(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A98D4C Offset: 0x4A98D4C VA: 0x4A98D4C
	public bool get_IsCustomRoomSettingUnlimitedAmmo() { }

	[CompilerGenerated]
	// RVA: 0x4A98D54 Offset: 0x4A98D54 VA: 0x4A98D54
	public void set_IsCustomRoomSettingUnlimitedAmmo(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A98D5C Offset: 0x4A98D5C VA: 0x4A98D5C
	public bool get_IsCustomRoomSettingUnlimitedGloowall() { }

	[CompilerGenerated]
	// RVA: 0x4A98D64 Offset: 0x4A98D64 VA: 0x4A98D64
	public void set_IsCustomRoomSettingUnlimitedGloowall(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A98D6C Offset: 0x4A98D6C VA: 0x4A98D6C
	public bool get_IsCustomRoomSettingUnlimitedThrowables() { }

	[CompilerGenerated]
	// RVA: 0x4A98D74 Offset: 0x4A98D74 VA: 0x4A98D74
	public void set_IsCustomRoomSettingUnlimitedThrowables(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A98D7C Offset: 0x4A98D7C VA: 0x4A98D7C
	public bool get_MapUIShowDeadBoxEnable() { }

	[CompilerGenerated]
	// RVA: 0x4A98D84 Offset: 0x4A98D84 VA: 0x4A98D84
	public void set_MapUIShowDeadBoxEnable(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A98D8C Offset: 0x4A98D8C VA: 0x4A98D8C
	public bool get_IsNoPowerGun() { }

	[CompilerGenerated]
	// RVA: 0x4A98D94 Offset: 0x4A98D94 VA: 0x4A98D94
	public void set_IsNoPowerGun(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A98D9C Offset: 0x4A98D9C VA: 0x4A98D9C
	public bool get_IsCustomRoomSettingNoHud() { }

	[CompilerGenerated]
	// RVA: 0x4A98DA4 Offset: 0x4A98DA4 VA: 0x4A98DA4
	public void set_IsCustomRoomSettingNoHud(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A98DAC Offset: 0x4A98DAC VA: 0x4A98DAC
	public bool get_IsCustomRoomSettingFriendDmg() { }

	[CompilerGenerated]
	// RVA: 0x4A98DB4 Offset: 0x4A98DB4 VA: 0x4A98DB4
	public void set_IsCustomRoomSettingFriendDmg(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A98DBC Offset: 0x4A98DBC VA: 0x4A98DBC
	public bool get_IsCustomRoomSettingInGameChatOpen() { }

	[CompilerGenerated]
	// RVA: 0x4A98DC4 Offset: 0x4A98DC4 VA: 0x4A98DC4
	public void set_IsCustomRoomSettingInGameChatOpen(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A98DCC Offset: 0x4A98DCC VA: 0x4A98DCC
	public bool get_IsCustomRoomSettingNoAuxAim() { }

	[CompilerGenerated]
	// RVA: 0x4A98DD4 Offset: 0x4A98DD4 VA: 0x4A98DD4
	public void set_IsCustomRoomSettingNoAuxAim(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A98DDC Offset: 0x4A98DDC VA: 0x4A98DDC
	public bool get_IsCustomRoomSettingAutoReviveEnabled() { }

	[CompilerGenerated]
	// RVA: 0x4A98DE4 Offset: 0x4A98DE4 VA: 0x4A98DE4
	public void set_IsCustomRoomSettingAutoReviveEnabled(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A98DEC Offset: 0x4A98DEC VA: 0x4A98DEC
	public bool get_IsSoloReviveMatchMode() { }

	[CompilerGenerated]
	// RVA: 0x4A98DF4 Offset: 0x4A98DF4 VA: 0x4A98DF4
	public void set_IsSoloReviveMatchMode(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A98DFC Offset: 0x4A98DFC VA: 0x4A98DFC
	public bool get_IsSoloRevivePointEnabled() { }

	[CompilerGenerated]
	// RVA: 0x4A98E04 Offset: 0x4A98E04 VA: 0x4A98E04
	public void set_IsSoloRevivePointEnabled(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A98E0C Offset: 0x4A98E0C VA: 0x4A98E0C
	public bool get_IsCustomRoomPrivilageVoiceOpen() { }

	[CompilerGenerated]
	// RVA: 0x4A98E14 Offset: 0x4A98E14 VA: 0x4A98E14
	public void set_IsCustomRoomPrivilageVoiceOpen(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A98E1C Offset: 0x4A98E1C VA: 0x4A98E1C
	public bool get_IsCustomRoomSettingNoTakePhoto() { }

	[CompilerGenerated]
	// RVA: 0x4A98E24 Offset: 0x4A98E24 VA: 0x4A98E24
	public void set_IsCustomRoomSettingNoTakePhoto(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A98E2C Offset: 0x4A98E2C VA: 0x4A98E2C
	public bool get_IsCustomRoomAndHeadShotOnly() { }

	[CompilerGenerated]
	// RVA: 0x4A98E34 Offset: 0x4A98E34 VA: 0x4A98E34
	public void set_IsCustomRoomAndHeadShotOnly(bool value) { }

	// RVA: 0x4A98E3C Offset: 0x4A98E3C VA: 0x4A98E3C
	public bool get_IsMobileReplayEnabled() { }

	// RVA: 0x4A98E94 Offset: 0x4A98E94 VA: 0x4A98E94
	public void set_IsMobileReplayEnabled(bool value) { }

	// RVA: 0x4A9900C Offset: 0x4A9900C VA: 0x4A9900C
	public string get_WorkshopShareCode() { }

	// RVA: 0x4A99098 Offset: 0x4A99098 VA: 0x4A99098
	public void set_WorkshopShareCode(string value) { }

	[CompilerGenerated]
	// RVA: 0x4A99100 Offset: 0x4A99100 VA: 0x4A99100
	public string get_WorkshopMapName() { }

	[CompilerGenerated]
	// RVA: 0x4A99108 Offset: 0x4A99108 VA: 0x4A99108
	public void set_WorkshopMapName(string value) { }

	[CompilerGenerated]
	// RVA: 0x4A99114 Offset: 0x4A99114 VA: 0x4A99114
	public bool get_ShowingHallOverMask() { }

	[CompilerGenerated]
	// RVA: 0x4A9911C Offset: 0x4A9911C VA: 0x4A9911C
	public void set_ShowingHallOverMask(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A99124 Offset: 0x4A99124 VA: 0x4A99124
	public bool get_UserControlDirty() { }

	[CompilerGenerated]
	// RVA: 0x4A9912C Offset: 0x4A9912C VA: 0x4A9912C
	public void set_UserControlDirty(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A99134 Offset: 0x4A99134 VA: 0x4A99134
	public bool get_EnableEPRecoveryOverwrite() { }

	[CompilerGenerated]
	// RVA: 0x4A9913C Offset: 0x4A9913C VA: 0x4A9913C
	public void set_EnableEPRecoveryOverwrite(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A99144 Offset: 0x4A99144 VA: 0x4A99144
	public ulong get_MVPPlayerUID() { }

	[CompilerGenerated]
	// RVA: 0x4A9914C Offset: 0x4A9914C VA: 0x4A9914C
	public void set_MVPPlayerUID(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x4A99154 Offset: 0x4A99154 VA: 0x4A99154
	public TeammateStats get_RecommendCriticalData() { }

	[CompilerGenerated]
	// RVA: 0x4A9915C Offset: 0x4A9915C VA: 0x4A9915C
	public void set_RecommendCriticalData(TeammateStats value) { }

	[CompilerGenerated]
	// RVA: 0x4A99168 Offset: 0x4A99168 VA: 0x4A99168
	public EMatchRecommendCriticalType get_RecommendCriticalType() { }

	[CompilerGenerated]
	// RVA: 0x4A99170 Offset: 0x4A99170 VA: 0x4A99170
	public void set_RecommendCriticalType(EMatchRecommendCriticalType value) { }

	[CompilerGenerated]
	// RVA: 0x4A99178 Offset: 0x4A99178 VA: 0x4A99178
	public MatchResultHighlightWindowInfo get_HighlightWindowInfo() { }

	[CompilerGenerated]
	// RVA: 0x4A99180 Offset: 0x4A99180 VA: 0x4A99180
	public void set_HighlightWindowInfo(MatchResultHighlightWindowInfo value) { }

	[CompilerGenerated]
	// RVA: 0x4A9918C Offset: 0x4A9918C VA: 0x4A9918C
	public bool get_HideClientDamageShow() { }

	[CompilerGenerated]
	// RVA: 0x4A99194 Offset: 0x4A99194 VA: 0x4A99194
	public void set_HideClientDamageShow(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A9919C Offset: 0x4A9919C VA: 0x4A9919C
	public int get_PlayerShowDamageTypePref() { }

	[CompilerGenerated]
	// RVA: 0x4A991A4 Offset: 0x4A991A4 VA: 0x4A991A4
	public void set_PlayerShowDamageTypePref(int value) { }

	[CompilerGenerated]
	// RVA: 0x4A991AC Offset: 0x4A991AC VA: 0x4A991AC
	public bool get_IsKickOutByUGC() { }

	[CompilerGenerated]
	// RVA: 0x4A991B4 Offset: 0x4A991B4 VA: 0x4A991B4
	public void set_IsKickOutByUGC(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A991BC Offset: 0x4A991BC VA: 0x4A991BC
	public float get_InventoryTransferItemDis() { }

	[CompilerGenerated]
	// RVA: 0x4A991C4 Offset: 0x4A991C4 VA: 0x4A991C4
	public void set_InventoryTransferItemDis(float value) { }

	// RVA: 0x4A991CC Offset: 0x4A991CC VA: 0x4A991CC
	public List<TeammateStats> get_ArmsRaceAllPlayerStats() { }

	[CompilerGenerated]
	// RVA: 0x4A9922C Offset: 0x4A9922C VA: 0x4A9922C
	public NDBAPALGBFN get_OnlineGameMode() { }

	[CompilerGenerated]
	// RVA: 0x4A99234 Offset: 0x4A99234 VA: 0x4A99234
	public void set_OnlineGameMode(NDBAPALGBFN value) { }

	[CompilerGenerated]
	// RVA: 0x4A9923C Offset: 0x4A9923C VA: 0x4A9923C
	public int get_AveragePing() { }

	[CompilerGenerated]
	// RVA: 0x4A99244 Offset: 0x4A99244 VA: 0x4A99244
	public void set_AveragePing(int value) { }

	[CompilerGenerated]
	// RVA: 0x4A9924C Offset: 0x4A9924C VA: 0x4A9924C
	public int get_OverPingCount() { }

	[CompilerGenerated]
	// RVA: 0x4A99254 Offset: 0x4A99254 VA: 0x4A99254
	public void set_OverPingCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x4A9925C Offset: 0x4A9925C VA: 0x4A9925C
	public bool get_IsWifiAndCellularConnected() { }

	[CompilerGenerated]
	// RVA: 0x4A99264 Offset: 0x4A99264 VA: 0x4A99264
	public void set_IsWifiAndCellularConnected(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A9926C Offset: 0x4A9926C VA: 0x4A9926C
	public bool get_NeedShowRematchReason() { }

	[CompilerGenerated]
	// RVA: 0x4A99274 Offset: 0x4A99274 VA: 0x4A99274
	public void set_NeedShowRematchReason(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A9927C Offset: 0x4A9927C VA: 0x4A9927C
	public bool get_NeedShowMatchMakingRematchUIFX() { }

	[CompilerGenerated]
	// RVA: 0x4A99284 Offset: 0x4A99284 VA: 0x4A99284
	public void set_NeedShowMatchMakingRematchUIFX(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A9928C Offset: 0x4A9928C VA: 0x4A9928C
	public EMatchReasonTextKey get_ReShowMatchReasonTextKey() { }

	[CompilerGenerated]
	// RVA: 0x4A99294 Offset: 0x4A99294 VA: 0x4A99294
	public void set_ReShowMatchReasonTextKey(EMatchReasonTextKey value) { }

	// RVA: 0x4A9929C Offset: 0x4A9929C VA: 0x4A9929C
	public MatchStatsBrief get_MatchStatsBrief() { }

	// RVA: 0x4A992F4 Offset: 0x4A992F4 VA: 0x4A992F4
	public void set_MatchStatsBrief(MatchStatsBrief value) { }

	// RVA: 0x4A9935C Offset: 0x4A9935C VA: 0x4A9935C
	public CSMatchStatsBrief get_CSMatchStatsBrief() { }

	// RVA: 0x4A993BC Offset: 0x4A993BC VA: 0x4A993BC
	public void set_CSMatchStatsBrief(CSMatchStatsBrief value) { }

	// RVA: 0x4A99424 Offset: 0x4A99424 VA: 0x4A99424
	public List<ProficiencyChangeNtf> get_CacheProficiencyChangeNtfList() { }

	// RVA: 0x4A99484 Offset: 0x4A99484 VA: 0x4A99484
	public List<HMGPJFPFGNN> get_MLocalTeamPlayerIDs() { }

	// RVA: 0x4A994DC Offset: 0x4A994DC VA: 0x4A994DC
	public bool IsSubTeammate(ulong otherId) { }

	// RVA: 0x4A995C4 Offset: 0x4A995C4 VA: 0x4A995C4
	public List<HMGPJFPFGNN> get_MOppoTeamPlayerIDs() { }

	// RVA: 0x4A9961C Offset: 0x4A9961C VA: 0x4A9961C
	public bool get_NeedShowExtraResultBG() { }

	// RVA: 0x4A9967C Offset: 0x4A9967C VA: 0x4A9967C
	public void set_NeedShowExtraResultBG(bool value) { }

	// RVA: 0x4A996DC Offset: 0x4A996DC VA: 0x4A996DC
	public ulong get_LastMatchRecordUserID() { }

	// RVA: 0x4A9973C Offset: 0x4A9973C VA: 0x4A9973C
	public void set_LastMatchRecordUserID(ulong value) { }

	// RVA: 0x4A997A4 Offset: 0x4A997A4 VA: 0x4A997A4
	public string get_LastMatchRecordUserName() { }

	// RVA: 0x4A99804 Offset: 0x4A99804 VA: 0x4A99804
	public void set_LastMatchRecordUserName(string value) { }

	// RVA: 0x4A99874 Offset: 0x4A99874 VA: 0x4A99874
	public bool get_HasLeaveGame() { }

	// RVA: 0x4A998D4 Offset: 0x4A998D4 VA: 0x4A998D4
	public bool get_IsInviteInGamePlayerEnabled() { }

	// RVA: 0x4A9992C Offset: 0x4A9992C VA: 0x4A9992C
	public void set_VFXLobbyStartMatchMakingNextPlayTime(ulong value) { }

	// RVA: 0x4A99994 Offset: 0x4A99994 VA: 0x4A99994
	public ulong get_VFXLobbyStartMatchMakingNextPlayTime() { }

	// RVA: 0x4A999F4 Offset: 0x4A999F4 VA: 0x4A999F4
	public Dictionary<ulong, ExternalIconInfo> get_DicExternalIconInfos() { }

	// RVA: 0x4A99A4C Offset: 0x4A99A4C VA: 0x4A99A4C
	public List<GameplayFeedbackQuestionDesc> get_GameplayFeedbackQuestionDescs() { }

	// RVA: 0x4A99AAC Offset: 0x4A99AAC VA: 0x4A99AAC
	public Dictionary<uint, GameplayFeedbackOptionDesc> get_DicOptionIdToOptionDesc() { }

	// RVA: 0x4A99B0C Offset: 0x4A99B0C VA: 0x4A99B0C
	public List<GameplaySurveyDesc> get_GameplaySurveyDescs() { }

	// RVA: 0x4A99B6C Offset: 0x4A99B6C VA: 0x4A99B6C
	public List<GameplayFeedbackDesc> get_GameplayFeedbackDescs() { }

	// RVA: 0x4A99BCC Offset: 0x4A99BCC VA: 0x4A99BCC
	public List<QuickFeedbackQuestDesc> get_QuickFeedbackQuestDescs() { }

	// RVA: 0x4A99C24 Offset: 0x4A99C24 VA: 0x4A99C24
	public bool get_HasGetGameplaySurvey() { }

	// RVA: 0x4A99C7C Offset: 0x4A99C7C VA: 0x4A99C7C
	public uint get_CurrentMatchFeedbackQuestionId() { }

	// RVA: 0x4A99CDC Offset: 0x4A99CDC VA: 0x4A99CDC
	public void set_CurrentMatchFeedbackQuestionId(uint value) { }

	// RVA: 0x4A99D44 Offset: 0x4A99D44 VA: 0x4A99D44
	public List<AccountInfoBasic> get_MatchBlackList() { }

	// RVA: 0x4A99DA4 Offset: 0x4A99DA4 VA: 0x4A99DA4
	public int get_MaxMatchBlacklistCount() { }

	[CompilerGenerated]
	// RVA: 0x4A99E74 Offset: 0x4A99E74 VA: 0x4A99E74
	public bool get_NeedGuideBlockAfterReport() { }

	[CompilerGenerated]
	// RVA: 0x4A99E7C Offset: 0x4A99E7C VA: 0x4A99E7C
	public void set_NeedGuideBlockAfterReport(bool value) { }

	// RVA: 0x4A99E84 Offset: 0x4A99E84 VA: 0x4A99E84
	public long GetBlockTime(ulong accountId) { }

	// RVA: 0x4A99F8C Offset: 0x4A99F8C VA: 0x4A99F8C
	public void ParseQuickMatch() { }

	// RVA: 0x4A9A218 Offset: 0x4A9A218 VA: 0x4A9A218
	private void ParseStringToList(string src, List<uint> target) { }

	// RVA: 0x4A9A3AC Offset: 0x4A9A3AC VA: 0x4A9A3AC
	public int GetTutorialFakeThumbUpNumByRank(uint rank) { }

	// RVA: 0x4A9A7C4 Offset: 0x4A9A7C4 VA: 0x4A9A7C4
	public NewbiePresetDesc GetNewbiePresetListForNewbie() { }

	// RVA: 0x4A9A87C Offset: 0x4A9A87C VA: 0x4A9A87C
	public List<NewbiePresetDesc> GetNewbiePresetListForVeteran() { }

	// RVA: 0x4A9A8DC Offset: 0x4A9A8DC VA: 0x4A9A8DC
	public bool NewbiePresetDataForVeteranIsValid() { }

	// RVA: 0x4A9A97C Offset: 0x4A9A97C VA: 0x4A9A97C
	public List<MatchResultRewardInfo> get_MatchResultRewardList() { }

	// RVA: 0x4A9A9D4 Offset: 0x4A9A9D4 VA: 0x4A9A9D4
	public void SetLoadingPlayerInfo(List<MatchPregameInfo> list, JAOINJHFCPM matchMode) { }

	// RVA: 0x4A9ACF4 Offset: 0x4A9ACF4 VA: 0x4A9ACF4
	public UIModelMatch.GroupTypeToPlayClanWar CheckCanPlayForClanWarAndTournament(bool showTip, uint matchMode) { }

	// RVA: 0x4A9ADA8 Offset: 0x4A9ADA8 VA: 0x4A9ADA8
	public UIModelMatch.GroupTypeToPlayClanWar CheckCanPlayInClanWar(bool showTips = false) { }

	// RVA: 0x4A9B2E8 Offset: 0x4A9B2E8 VA: 0x4A9B2E8
	public UIModelMatch.GroupTypeToPlayClanWar CheckCanPlayClanWarTournament(bool showTip = false) { }

	// RVA: 0x4A9B870 Offset: 0x4A9B870 VA: 0x4A9B870
	public List<MatchPregameInfo> GetListLoadingPlayerInfo() { }

	// RVA: 0x4A9B8C8 Offset: 0x4A9B8C8 VA: 0x4A9B8C8
	public ELoadingBattleType GetLoadingBattleType() { }

	// RVA: 0x4A9BA68 Offset: 0x4A9BA68 VA: 0x4A9BA68
	public void updateLeaveGame(bool flag) { }

	// RVA: 0x4A9BAE0 Offset: 0x4A9BAE0 VA: 0x4A9BAE0
	public void UpdateMatchTime(int time) { }

	// RVA: 0x4A9BBD0 Offset: 0x4A9BBD0 VA: 0x4A9BBD0
	public void StartMatch() { }

	// RVA: 0x4A9DAD0 Offset: 0x4A9DAD0 VA: 0x4A9DAD0
	public void SetObserverTrackingItemStateSync(uint playerID, List<KPMMIFEEIIO> items) { }

	// RVA: 0x4A9DEAC Offset: 0x4A9DEAC VA: 0x4A9DEAC
	public void ApplyObserverTrackingItemStateUpdate(uint playerID, List<BDHMCDLNNGB> updates) { }

	// RVA: 0x4A9E058 Offset: 0x4A9E058 VA: 0x4A9E058
	public bool TryGetObserverTrackingItemState(out uint playerID, out List<KPMMIFEEIIO> items) { }

	// RVA: 0x4A9D1FC Offset: 0x4A9D1FC VA: 0x4A9D1FC
	public void ClearObserverTrackingItemState() { }

	// RVA: 0x4A9DBC4 Offset: 0x4A9DBC4 VA: 0x4A9DBC4
	private void ClearObserverTrackingItemStateSlots() { }

	// RVA: 0x4A9DC74 Offset: 0x4A9DC74 VA: 0x4A9DC74
	private void ApplyObserverTrackingItemState(KPMMIFEEIIO item, bool removeWhenZero) { }

	// RVA: 0x4A9E42C Offset: 0x4A9E42C VA: 0x4A9E42C
	private UIModelMatch.ObserverTrackingItemStateSlotCache GetObserverTrackingItemStateSlot(int slotIdx) { }

	[IDTag(1)]
	// RVA: 0x4A9E694 Offset: 0x4A9E694 VA: 0x4A9E694
	private KPMMIFEEIIO CloneObserverTrackingItemState(KPMMIFEEIIO item) { }

	[IDTag(0)]
	// RVA: 0x4A9E560 Offset: 0x4A9E560 VA: 0x4A9E560
	private KPMMIFEEIIO CloneObserverTrackingItemState(KPMMIFEEIIO item, float elapsedSec) { }

	// RVA: 0x4A9E6FC Offset: 0x4A9E6FC VA: 0x4A9E6FC
	public void OnApplicationPause(bool paused) { }

	// RVA: 0x4A9E820 Offset: 0x4A9E820 VA: 0x4A9E820
	public void ClearEPRankingList() { }

	// RVA: 0x4A9E8D4 Offset: 0x4A9E8D4 VA: 0x4A9E8D4
	public int get_LocalPlayerKillCount() { }

	// RVA: 0x4A9EBCC Offset: 0x4A9EBCC VA: 0x4A9EBCC
	public int get_LocalPlayerDeathCount() { }

	// RVA: 0x4A9EECC Offset: 0x4A9EECC VA: 0x4A9EECC
	public int get_LocalPlayerAssistCount() { }

	// RVA: 0x4A9F15C Offset: 0x4A9F15C VA: 0x4A9F15C
	public float get_LocalPlayerKDA() { }

	// RVA: 0x4A9F200 Offset: 0x4A9F200 VA: 0x4A9F200
	public int get_RemainingPlayerCountMax() { }

	// RVA: 0x4A9F258 Offset: 0x4A9F258 VA: 0x4A9F258
	public int get_RemainingPlayerCount() { }

	// RVA: 0x4A9F2B0 Offset: 0x4A9F2B0 VA: 0x4A9F2B0
	public UIModelMatch.PlayerDeadInfo get_PlayerDeadInfoData() { }

	// RVA: 0x4A9F310 Offset: 0x4A9F310 VA: 0x4A9F310
	public UIModelMatch.PlayerDeadInfo get_LocalPlayerDeadInfoData() { }

	// RVA: 0x4A9F370 Offset: 0x4A9F370 VA: 0x4A9F370
	public ulong get_LastMatchEndTimeStamp() { }

	// RVA: 0x4A9F3C8 Offset: 0x4A9F3C8 VA: 0x4A9F3C8
	public MatchIncome get_LastMatchIncome() { }

	// RVA: 0x4A9F420 Offset: 0x4A9F420 VA: 0x4A9F420
	public MatchStats get_LastMatchStats() { }

	// RVA: 0x4A9F478 Offset: 0x4A9F478 VA: 0x4A9F478
	public HuntingGroundRecords get_LastHuntingGroundRecords() { }

	// RVA: 0x4A9F4D8 Offset: 0x4A9F4D8 VA: 0x4A9F4D8
	public HippoMatchStatsBrief get_LastHippoMatchStatsBrief() { }

	// RVA: 0x4A9F538 Offset: 0x4A9F538 VA: 0x4A9F538
	public HuntingGroundLikePVERecords get_LastHGLikePVERecords() { }

	// RVA: 0x4A9F598 Offset: 0x4A9F598 VA: 0x4A9F598
	public bool get_HasPendingMatchRequest() { }

	// RVA: 0x4A9F5F0 Offset: 0x4A9F5F0 VA: 0x4A9F5F0
	public void set_HasPendingMatchRequest(bool value) { }

	// RVA: 0x4A9F814 Offset: 0x4A9F814 VA: 0x4A9F814
	public void AddKnockDownInfo(string playerName, int weaponDataID, uint skinID, HMGPJFPFGNN beKilledId, HMGPJFPFGNN killerId, bool isHeadShot = false, uint knockDownPlayerRole = 0) { }

	// RVA: 0x4AA0238 Offset: 0x4AA0238 VA: 0x4AA0238
	public void OnKnockOtherDown(ESPKillOperateNoti operate = 0, bool isCounterAttack = false, uint killerID = 0, uint gainCoins = 0, int KnockedDownCount = 0, uint SkinID = 0, bool isHeadShot = false, int weaponDataID = 0) { }

	// RVA: 0x4AA03D4 Offset: 0x4AA03D4 VA: 0x4AA03D4
	public void AddInstantKilledInfo(string playerName, HMGPJFPFGNN playerID) { }

	// RVA: 0x4AA0720 Offset: 0x4AA0720 VA: 0x4AA0720
	public void SyncInstantKilledInfo(List<uint> playerIDs, List<string> playerNames) { }

	// RVA: 0x4AA0AF8 Offset: 0x4AA0AF8 VA: 0x4AA0AF8
	public void AddBattleInfo(string battleInfo) { }

	// RVA: 0x4AA0BF8 Offset: 0x4AA0BF8 VA: 0x4AA0BF8
	public void AddRedEnvelopeInfo(string battleInfo) { }

	// RVA: 0x4AA0CF8 Offset: 0x4AA0CF8 VA: 0x4AA0CF8
	public void UpdateKillInfo(HMGPJFPFGNN killerID, int killCount) { }

	// RVA: 0x4AA112C Offset: 0x4AA112C VA: 0x4AA112C
	public void UpdateLikeCountInfo(HMGPJFPFGNN playerID, byte likeCount) { }

	// RVA: 0x4AA1344 Offset: 0x4AA1344 VA: 0x4AA1344
	public void UpdateDeathInfo(HMGPJFPFGNN playerId, int deathCount) { }

	// RVA: 0x4AA1778 Offset: 0x4AA1778 VA: 0x4AA1778
	public void UpdateBombInfo(BBBGNMGGMLJ infoType, object[] param) { }

	// RVA: 0x4AA1D6C Offset: 0x4AA1D6C VA: 0x4AA1D6C
	public void OnLandmineExplode(Player landmineOwner) { }

	// RVA: 0x4AA1FE0 Offset: 0x4AA1FE0 VA: 0x4AA1FE0
	private void CheckShowTutorial() { }

	// RVA: 0x4AA21A8 Offset: 0x4AA21A8 VA: 0x4AA21A8
	public void OnRevived(HMGPJFPFGNN killId, HMGPJFPFGNN beKillId) { }

	// RVA: 0x4AA2378 Offset: 0x4AA2378 VA: 0x4AA2378
	public void OnKill(HMGPJFPFGNN killerID, HMGPJFPFGNN beKilledID, int weaponDataID, uint hitbodyPart, uint skinId, bool isPendingRevive = false, int killStacks = 0, byte flags = 0, int killerScore = 0, int killerTeamScore = 0, int killerHypeLvl = 0, uint assis = 0, uint hitRate = 0, uint headShotRate = 0, uint bekilledKillStack = 0, uint scannerMarkExtraCoin = 0, bool isAceTeam = false, int knockDownNum = 0, bool isLastKill = false, bool isCounterAttack = false, byte kingKillType = 0, uint loadoutReinforceToken = 0) { }

	// RVA: 0x4AA5EF8 Offset: 0x4AA5EF8 VA: 0x4AA5EF8
	private void ShowLeaderboardTitleTeamAcer(HMGPJFPFGNN killerID, HMGPJFPFGNN beKilledID) { }

	// RVA: 0x4AA614C Offset: 0x4AA614C VA: 0x4AA614C
	public ESPKillOperateNoti GetOperateWhenKill(uint weaponid, HMGPJFPFGNN bekilled) { }

	// RVA: 0x4AA66CC Offset: 0x4AA66CC VA: 0x4AA66CC
	public bool NeedReplaceNameWithEllipsis(Player player) { }

	// RVA: 0x4AA5944 Offset: 0x4AA5944 VA: 0x4AA5944
	public void OnKillByZombie(HMGPJFPFGNN killerID, HMGPJFPFGNN beKilledID, int weaponDataID, uint hitbodyPart, uint skinId) { }

	// RVA: 0x4A9FE60 Offset: 0x4A9FE60 VA: 0x4A9FE60
	public string GetWeaponName(int weaponDataID) { }

	// RVA: 0x4AA686C Offset: 0x4AA686C VA: 0x4AA686C
	public void OnPlayerQuit(HMGPJFPFGNN playerID) { }

	// RVA: 0x4AA63E4 Offset: 0x4AA63E4 VA: 0x4AA63E4
	public void OnAlivePlayerCountChanged(int remainingPlayers) { }

	// RVA: 0x4AA6C30 Offset: 0x4AA6C30 VA: 0x4AA6C30
	public void OnAddPlayer(HMGPJFPFGNN playerID, Player player) { }

	// RVA: 0x4AA841C Offset: 0x4AA841C VA: 0x4AA841C
	private void SaveTeammateInfo(PlayerData playerData) { }

	// RVA: 0x4AA86E4 Offset: 0x4AA86E4 VA: 0x4AA86E4
	private void SaveTeammateInfoForRecommand(PlayerData playerData) { }

	// RVA: 0x4AA9158 Offset: 0x4AA9158 VA: 0x4AA9158
	public void SaveMatchTeammateInfoForRecommand() { }

	// RVA: 0x4AA7F58 Offset: 0x4AA7F58 VA: 0x4AA7F58
	private PlayerData CreatePlayerData(Player player) { }

	// RVA: 0x4AA941C Offset: 0x4AA941C VA: 0x4AA941C
	public void UpdateSocialLobbyPlayerData(Player player) { }

	// RVA: 0x4AA95F0 Offset: 0x4AA95F0 VA: 0x4AA95F0
	private PlayerData GetTeammateData(HMGPJFPFGNN pid) { }

	// RVA: 0x4AA974C Offset: 0x4AA974C VA: 0x4AA974C
	public void OnTeammateHeadScaleChange(HMGPJFPFGNN pid, float scale) { }

	// RVA: 0x4AA98A4 Offset: 0x4AA98A4 VA: 0x4AA98A4
	public void OnTeammateEpicClothesUpdate(HMGPJFPFGNN pid, uint oldClohtes, uint newClothes) { }

	// RVA: 0x4AA9A9C Offset: 0x4AA9A9C VA: 0x4AA9A9C
	public void OnTeammateHeadAvatarChange(HMGPJFPFGNN pid, uint avatardataID) { }

	// RVA: 0x4AA9B58 Offset: 0x4AA9B58 VA: 0x4AA9B58
	private void RefreshEPRankingSurroundEffect() { }

	// RVA: 0x4AA9F68 Offset: 0x4AA9F68 VA: 0x4AA9F68
	public void UpdateEPRankingList(ulong userID, HMGPJFPFGNN pID, bool isAI, object syncInfo) { }

	// RVA: 0x4AAACBC Offset: 0x4AAACBC VA: 0x4AAACBC
	public EPPlayerInfo FindElitePassRankingInfoByUserID(ulong userID) { }

	// RVA: 0x4AA8D90 Offset: 0x4AA8D90 VA: 0x4AA8D90
	public void OnSwitchObserver(HMGPJFPFGNN trackingTargetID) { }

	// RVA: 0x4AAAE6C Offset: 0x4AAAE6C VA: 0x4AAAE6C
	public void OnDelPlayer(HMGPJFPFGNN playerID) { }

	// RVA: 0x4AAB118 Offset: 0x4AAB118 VA: 0x4AAB118
	public void OnRemoveTeam(byte teamID) { }

	// RVA: 0x4AAB174 Offset: 0x4AAB174 VA: 0x4AAB174
	public void SniperOn(bool v) { }

	// RVA: 0x4AAB2B4 Offset: 0x4AAB2B4 VA: 0x4AAB2B4
	public void RecordPlayerForDriftBottle() { }

	// RVA: 0x4AAB954 Offset: 0x4AAB954 VA: 0x4AAB954
	public void RequestDebugQuickMatch(int botNum) { }

	// RVA: 0x4AAB9B8 Offset: 0x4AAB9B8 VA: 0x4AAB9B8
	public void RequestInviteToSocial(ulong inviteeId, uint gameMode) { }

	// RVA: 0x4AABC04 Offset: 0x4AABC04 VA: 0x4AABC04
	public void AcceptInviteToSocial(InviteSocialNtf inviteSocialNtf) { }

	// RVA: 0x4AAC1F4 Offset: 0x4AAC1F4 VA: 0x4AAC1F4
	private void AcceptInviteToSocial_CallBack(InviteSocialNtf inviteSocialNtf, bool isCancelReady) { }

	[IteratorStateMachine]
	// RVA: 0x4AAC118 Offset: 0x4AAC118 VA: 0x4AAC118
	private IEnumerator WaitGroupInfoNotReady_Accept(InviteSocialNtf inviteSocialNtf, bool isCancelReady) { }

	// RVA: 0x4AAC3DC Offset: 0x4AAC3DC VA: 0x4AAC3DC
	public void StopWaitGroupInfoNotReadyCoroutine() { }

	// RVA: 0x4AAC4D0 Offset: 0x4AAC4D0 VA: 0x4AAC4D0
	public void RefuseInviteToSocial(InviteSocialNtf inviteSocialNtf) { }

	// RVA: 0x4AAC5C0 Offset: 0x4AAC5C0 VA: 0x4AAC5C0
	public void RequestJoinSocialArea(ulong targetPlayerId, uint gameMode) { }

	// RVA: 0x4AACC5C Offset: 0x4AACC5C VA: 0x4AACC5C
	private void RequestJoinSocialArea_CallBack(ulong targetPlayerId, uint gameMode, bool isCancelReady) { }

	[IteratorStateMachine]
	// RVA: 0x4AACB6C Offset: 0x4AACB6C VA: 0x4AACB6C
	private IEnumerator WaitGroupInfoNotReady_Request(ulong targetPlayerId, uint gameMode, bool isCancelReady) { }

	// RVA: 0x4AACFB4 Offset: 0x4AACFB4 VA: 0x4AACFB4
	public void RequestNewbieGuideDescRes(uint httpOp = 0, LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 0, bool force = false, HttpManager.Priority priority = 0) { }

	// RVA: 0x4AAD320 Offset: 0x4AAD320 VA: 0x4AAD320
	public void RequestPresetGuideAvatar() { }

	// RVA: 0x4AAD248 Offset: 0x4AAD248 VA: 0x4AAD248
	private EFresh.PresetType GetPresetType() { }

	// RVA: 0x4AAD404 Offset: 0x4AAD404 VA: 0x4AAD404
	private bool TryRequestPresetGuideAvatar() { }

	[IDTag(1)]
	// RVA: 0x4AAD728 Offset: 0x4AAD728 VA: 0x4AAD728
	public void RequestStartMatchMaking(uint map_id, NDBAPALGBFN game_mode = 1, JAOINJHFCPM match_mode = 1, uint map_difficulty = 0, bool isRandomMap = false, bool isFirstGuideMatch = false, ulong groupId = 0) { }

	[IDTag(0)]
	// RVA: 0x4AAD8DC Offset: 0x4AAD8DC VA: 0x4AAD8DC
	public void RequestStartMatchMaking(List<uint> map_ids, NDBAPALGBFN game_mode = 1, JAOINJHFCPM match_mode = 1, uint map_difficulty = 0, bool isRandomMap = false, bool isFirstGuideMatch = false, ulong groupId = 0) { }

	// RVA: 0x4AAE174 Offset: 0x4AAE174 VA: 0x4AAE174
	private bool RequestStartMatchMakingInternal(List<uint> map_ids, NDBAPALGBFN game_mode = 1, JAOINJHFCPM match_mode = 1, uint map_difficulty = 0, bool isRandomMap = false, bool isFirstGuideMatch = false, ulong groupId = 0) { }

	// RVA: 0x4AAF1B8 Offset: 0x4AAF1B8 VA: 0x4AAF1B8
	public void RequestStartMatchmakingSpectate(ulong accountID, uint matchMode, uint gameMode) { }

	// RVA: 0x4AAF450 Offset: 0x4AAF450 VA: 0x4AAF450
	private void RequestStartMatchmakingSpectateAfterCancelReady(ulong accountID, uint matchMode, uint gameMode) { }

	// RVA: 0x4AAF6DC Offset: 0x4AAF6DC VA: 0x4AAF6DC
	public bool RequestStartMatchmakingSpectateInternal(ulong accountID, uint matchMode, uint gameMode) { }

	// RVA: 0x4AADB8C Offset: 0x4AADB8C VA: 0x4AADB8C
	public void CheckIfNeedRequestWorkshopInfo(uint match_mode, uint game_mode, Action callBack) { }

	// RVA: 0x4AAFD8C Offset: 0x4AAFD8C VA: 0x4AAFD8C
	public void RequestCancelMatchMaking() { }

	// RVA: 0x4AAFE2C Offset: 0x4AAFE2C VA: 0x4AAFE2C
	public void RequestDropMatch(EDropMatchReason reason, ulong matchId) { }

	// RVA: 0x4AB0248 Offset: 0x4AB0248 VA: 0x4AB0248
	public void RequestClearReconnectInfo() { }

	// RVA: 0x4AB02E8 Offset: 0x4AB02E8 VA: 0x4AB02E8
	public void PendingMatchResult(MatchStatsRes data) { }

	// RVA: 0x4AB0D48 Offset: 0x4AB0D48 VA: 0x4AB0D48
	public void ProcessMatchStatsBrief(MatchStatsBrief data) { }

	// RVA: 0x4AB1218 Offset: 0x4AB1218 VA: 0x4AB1218
	public void ProcessCSMatchStatsBrief(CSMatchStatsBrief data) { }

	// RVA: 0x4AB1400 Offset: 0x4AB1400 VA: 0x4AB1400
	public void UpdateLadderMatchPlayCnt(uint matchMode, uint cnt = 1) { }

	[IDTag(1)]
	// RVA: 0x4AB1658 Offset: 0x4AB1658 VA: 0x4AB1658
	private void InitRankUpData(JAOINJHFCPM matchMode, int rankAfterMatch) { }

	// RVA: 0x4AB1884 Offset: 0x4AB1884 VA: 0x4AB1884
	public void RequestMatchResultViaHTTP() { }

	// RVA: 0x4AB1B24 Offset: 0x4AB1B24 VA: 0x4AB1B24
	public void RequestExternalIconInfos(List<ulong> accountIds) { }

	// RVA: 0x4AB1F9C Offset: 0x4AB1F9C VA: 0x4AB1F9C
	public void RequestBRExternalIconInfosInGame() { }

	// RVA: 0x4AB23E0 Offset: 0x4AB23E0 VA: 0x4AB23E0
	public void RequestCSExternalIconInfosInGame() { }

	// RVA: 0x4AB27E8 Offset: 0x4AB27E8 VA: 0x4AB27E8
	public ExternalIconInfo FindExternalIconInfos(ulong accountId) { }

	// RVA: 0x4AA898C Offset: 0x4AA898C VA: 0x4AA898C
	private bool CanShowPlatformHeadpic() { }

	// RVA: 0x4AB28C8 Offset: 0x4AB28C8 VA: 0x4AB28C8
	public void RequestMatchSurvey() { }

	// RVA: 0x4AB2BA8 Offset: 0x4AB2BA8 VA: 0x4AB2BA8
	public void ProcessMatchBlackListParam(CSGetAllFriendDescRes desc) { }

	// RVA: 0x4AB2C28 Offset: 0x4AB2C28 VA: 0x4AB2C28
	public void RequestMatchBlackList(ulong accountId = 0, bool onlyNeedBlackListCount = false, bool forceRequest = false, bool fromClickBlock = false) { }

	// RVA: 0x4AB3494 Offset: 0x4AB3494 VA: 0x4AB3494
	public bool IsPlayerInBlackList(ulong accountId) { }

	// RVA: 0x4AB35C8 Offset: 0x4AB35C8 VA: 0x4AB35C8
	public int GetCurMatchBlackListCount() { }

	// RVA: 0x4AB2FAC Offset: 0x4AB2FAC VA: 0x4AB2FAC
	private void ProcessExpireMatchBlackList() { }

	// RVA: 0x4AB3870 Offset: 0x4AB3870 VA: 0x4AB3870
	private void ProcessRemoveMatchBlackList(ulong[] removeBlacklistIds) { }

	// RVA: 0x4AB3A0C Offset: 0x4AB3A0C VA: 0x4AB3A0C
	public void RequestAddMatchBlackListPlayer(ulong blacklistId, uint gameMode, uint matchMode, ulong matchID) { }

	// RVA: 0x4AB3CA8 Offset: 0x4AB3CA8 VA: 0x4AB3CA8
	public void RequestRemoveMatchBlackListPlayer(ulong[] blacklistIds) { }

	// RVA: 0x4AB3EF4 Offset: 0x4AB3EF4 VA: 0x4AB3EF4
	public bool IsOpenMatchBlackList() { }

	// RVA: 0x4AB3F88 Offset: 0x4AB3F88 VA: 0x4AB3F88
	public void ProcessMatchFeedbackDesc(List<GameplayFeedbackDesc> desc) { }

	// RVA: 0x4AB4000 Offset: 0x4AB4000 VA: 0x4AB4000
	public bool IsRankUp() { }

	// RVA: 0x4AB4084 Offset: 0x4AB4084 VA: 0x4AB4084
	public void ClearRankUpData() { }

	// RVA: 0x4AB40E0 Offset: 0x4AB40E0 VA: 0x4AB40E0
	public void GetRankUpData(out int preRank, out int curRank, out JAOINJHFCPM matchMode) { }

	[IDTag(0)]
	// RVA: 0x4AB1800 Offset: 0x4AB1800 VA: 0x4AB1800
	public void InitRankUpData(int preRank, int curRank, JAOINJHFCPM matchMode) { }

	// RVA: 0x4AB4170 Offset: 0x4AB4170 VA: 0x4AB4170
	public bool HasPendingReviveTeammates() { }

	// RVA: 0x4AB435C Offset: 0x4AB435C VA: 0x4AB435C
	public bool HasGulagBattleTeammates() { }

	// RVA: 0x4AB4804 Offset: 0x4AB4804 VA: 0x4AB4804
	public List<Player> OnFloatingLandTeammatesCount() { }

	// RVA: 0x4AB0444 Offset: 0x4AB0444 VA: 0x4AB0444
	public bool UnpackMatchResult(bool force = true) { }

	// RVA: 0x4AB4BD4 Offset: 0x4AB4BD4 VA: 0x4AB4BD4
	private static void InvalidateHonorChallengePlayerBriefInfoCache(MatchStats stats) { }

	// RVA: 0x4AB4D68 Offset: 0x4AB4D68 VA: 0x4AB4D68
	private static void TrySaveBRLastMatchStats(MatchStats stats) { }

	// RVA: 0x4AB0FE8 Offset: 0x4AB0FE8 VA: 0x4AB0FE8
	private static void TrySaveBRLastMatchStatsFromBrief(MatchStatsBrief brief) { }

	// RVA: 0x4AB4F44 Offset: 0x4AB4F44 VA: 0x4AB4F44
	public static void GetBRLastMatchStats(uint gameMode, uint matchMode, out int kills, out int rank, out int reviveTeammateCount) { }

	// RVA: 0x4AB5150 Offset: 0x4AB5150 VA: 0x4AB5150
	public bool HasPendingMatchResult() { }

	// RVA: 0x4AB51B0 Offset: 0x4AB51B0 VA: 0x4AB51B0
	private void EnsureCarryNoticeLoaded() { }

	// RVA: 0x4AB5384 Offset: 0x4AB5384 VA: 0x4AB5384
	public bool get_HasShownCarryNotice() { }

	// RVA: 0x4AB53EC Offset: 0x4AB53EC VA: 0x4AB53EC
	public bool get_HasShownRideNotice() { }

	// RVA: 0x4AB5454 Offset: 0x4AB5454 VA: 0x4AB5454
	public bool get_HasShownCarryTriggerGuide() { }

	// RVA: 0x4AB54BC Offset: 0x4AB54BC VA: 0x4AB54BC
	public void MarkCarryNoticeShown() { }

	// RVA: 0x4AB55E8 Offset: 0x4AB55E8 VA: 0x4AB55E8
	public void MarkRideNoticeShown() { }

	// RVA: 0x4AB5714 Offset: 0x4AB5714 VA: 0x4AB5714
	public void MarkCarryTriggerGuideShown() { }

	// RVA: 0x4AB5840 Offset: 0x4AB5840 VA: 0x4AB5840
	public bool HasUsedCarryBattleFireBtn(ulong userId) { }

	// RVA: 0x4AB5944 Offset: 0x4AB5944 VA: 0x4AB5944
	public void MarkCarryBattleFireBtnUsed(ulong userId) { }

	// RVA: 0x4AB5A28 Offset: 0x4AB5A28 VA: 0x4AB5A28
	private void ClearCarryNoticeCache() { }

	// RVA: 0x4AB5A8C Offset: 0x4AB5A8C VA: 0x4AB5A8C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4AB60D0 Offset: 0x4AB60D0 VA: 0x4AB60D0
	public bool CheckReportByMatchID(ulong matchID, ulong userID) { }

	// RVA: 0x4AB62A0 Offset: 0x4AB62A0 VA: 0x4AB62A0
	public void AddReportRecordByMatchID(ulong matchID, ulong userID) { }

	// RVA: 0x4AB6570 Offset: 0x4AB6570 VA: 0x4AB6570
	public bool CanUseQuickChat(bool soloCanChat = false) { }

	// RVA: 0x4AB67E8 Offset: 0x4AB67E8 VA: 0x4AB67E8
	public bool CanUseTextChat() { }

	// RVA: 0x4AB6948 Offset: 0x4AB6948 VA: 0x4AB6948
	public bool CanUseVoiceToText() { }

	// RVA: 0x4AB6C34 Offset: 0x4AB6C34 VA: 0x4AB6C34
	public Player GetNearestEmoteLeader(uint emoteID, Vector3 pos) { }

	// RVA: 0x4AB7080 Offset: 0x4AB7080 VA: 0x4AB7080
	public int CountDanceGroupMembers(Player leader, EmoteData leadData) { }

	// RVA: 0x4AB73FC Offset: 0x4AB73FC VA: 0x4AB73FC
	public bool IsEmoteLeader(HMGPJFPFGNN pid) { }

	// RVA: 0x4AB74D0 Offset: 0x4AB74D0 VA: 0x4AB74D0
	public void SetEmoteLeader(HMGPJFPFGNN pid) { }

	// RVA: 0x4AB77CC Offset: 0x4AB77CC VA: 0x4AB77CC
	public void RemoveEmoteLeader(HMGPJFPFGNN pid, bool isStopEmotion = true) { }

	// RVA: 0x4AB7A44 Offset: 0x4AB7A44 VA: 0x4AB7A44
	public void FollowEmoteLeader(HMGPJFPFGNN leaderPid) { }

	// RVA: 0x4AB7724 Offset: 0x4AB7724 VA: 0x4AB7724
	public void UnFollowEmoteLeader() { }

	// RVA: 0x4AB7BA8 Offset: 0x4AB7BA8 VA: 0x4AB7BA8
	public HMGPJFPFGNN GetFollowEmotePlayerID() { }

	// RVA: 0x4AB7C18 Offset: 0x4AB7C18 VA: 0x4AB7C18
	public void UpdateLeadEmoteSimTick(uint simTick) { }

	// RVA: 0x4AB7C78 Offset: 0x4AB7C78 VA: 0x4AB7C78
	public uint GetLeadEmoteSimTick() { }

	// RVA: 0x4AB7CD0 Offset: 0x4AB7CD0 VA: 0x4AB7CD0
	public void UpdateFollowerEmote(HMGPJFPFGNN leaderPid, uint emoteID) { }

	// RVA: 0x4AB7FD8 Offset: 0x4AB7FD8 VA: 0x4AB7FD8
	public void GenerateMatchResult(NAJBCFONMGE msg) { }

	// RVA: 0x4AB8620 Offset: 0x4AB8620 VA: 0x4AB8620
	public PlayerData GetTutorialPlayerDataByPlayerID(ulong playerId) { }

	// RVA: 0x4AA62B8 Offset: 0x4AA62B8 VA: 0x4AA62B8
	public PlayerData GetPlayerDataByAccountID(ulong accountID) { }

	// RVA: 0x4AA11E8 Offset: 0x4AA11E8 VA: 0x4AA11E8
	public PlayerData GetPlayerDataByPlayerID(HMGPJFPFGNN playerID) { }

	// RVA: 0x4AB87AC Offset: 0x4AB87AC VA: 0x4AB87AC
	public PlayerData GetPlayerDataByNickName(string nickName) { }

	// RVA: 0x4AB8900 Offset: 0x4AB8900 VA: 0x4AB8900
	public void SetTeamScore(int idx, int score) { }

	// RVA: 0x4AB8998 Offset: 0x4AB8998 VA: 0x4AB8998
	public void UpdateTeamScore(int score) { }

	// RVA: 0x4AB8BFC Offset: 0x4AB8BFC VA: 0x4AB8BFC
	public bool get_HasClickWaitingPhaseThumbUp() { }

	// RVA: 0x4AB8C5C Offset: 0x4AB8C5C VA: 0x4AB8C5C
	public HashSet<HMGPJFPFGNN> get_LikedPlayerSet() { }

	// RVA: 0x4AB8CB4 Offset: 0x4AB8CB4 VA: 0x4AB8CB4
	public HashSet<ulong> get_ReportedPlayerSet() { }

	// RVA: 0x4AB8D0C Offset: 0x4AB8D0C VA: 0x4AB8D0C
	public HashSet<HMGPJFPFGNN> get_FriendlyInteractionPlayerSet() { }

	// RVA: 0x4AB6248 Offset: 0x4AB6248 VA: 0x4AB6248
	public Dictionary<ulong, HashSet<ulong>> get_Match2ReportedPlayer() { }

	// RVA: 0x4AB8D64 Offset: 0x4AB8D64 VA: 0x4AB8D64
	public void CacheUserPlatform(ulong user_id, byte platform) { }

	// RVA: 0x4AB8E10 Offset: 0x4AB8E10 VA: 0x4AB8E10
	public byte GetUserPlatform(ulong user_id) { }

	// RVA: 0x4AB8EDC Offset: 0x4AB8EDC VA: 0x4AB8EDC
	public void CacheUserClientVersion(ulong user_id, string client_version) { }

	// RVA: 0x4AB8F88 Offset: 0x4AB8F88 VA: 0x4AB8F88
	public string GetUserClientVersion(ulong user_id) { }

	// RVA: 0x4AB905C Offset: 0x4AB905C VA: 0x4AB905C
	public void CacheUserClientType(ulong user_id, uint client_type) { }

	// RVA: 0x4AB9108 Offset: 0x4AB9108 VA: 0x4AB9108
	public uint GetUserClientType(ulong user_id) { }

	// RVA: 0x4AB91C4 Offset: 0x4AB91C4 VA: 0x4AB91C4
	public List<ulong> GetAllUserPlayerIDs() { }

	// RVA: 0x4AB9500 Offset: 0x4AB9500 VA: 0x4AB9500
	public List<ulong> GetSameTeamPlayerIds() { }

	// RVA: 0x4AB9834 Offset: 0x4AB9834 VA: 0x4AB9834
	public void RequestLikePlayer(HMGPJFPFGNN id, ulong accountID) { }

	// RVA: 0x4AB9C94 Offset: 0x4AB9C94 VA: 0x4AB9C94
	public void SendWaitingPhaseThumbUp(int index) { }

	// RVA: 0x4AB9DC8 Offset: 0x4AB9DC8 VA: 0x4AB9DC8
	public void SendEmojiToPlayer(HMGPJFPFGNN id, string resName, uint sendType) { }

	// RVA: 0x4AB9A7C Offset: 0x4AB9A7C VA: 0x4AB9A7C
	private HMGPJFPFGNN GetSourcePlayerID() { }

	// RVA: 0x4AB9F78 Offset: 0x4AB9F78 VA: 0x4AB9F78
	public HashSet<HMGPJFPFGNN> get_RequestedPlayerSet() { }

	// RVA: 0x4AB9FD0 Offset: 0x4AB9FD0 VA: 0x4AB9FD0
	public int get_PVERemainingEnemyCount() { }

	// RVA: 0x4ABA030 Offset: 0x4ABA030 VA: 0x4ABA030
	public int get_PVETurnCount() { }

	// RVA: 0x4ABA090 Offset: 0x4ABA090 VA: 0x4ABA090
	public int get_PVEMaxTurnCount() { }

	// RVA: 0x4ABA0F0 Offset: 0x4ABA0F0 VA: 0x4ABA0F0
	public int get_LocalPlayerPveEnemyKillCount() { }

	// RVA: 0x4ABA39C Offset: 0x4ABA39C VA: 0x4ABA39C
	public void UpdatePVEEmemyKillCount(int count, HMGPJFPFGNN playerId) { }

	// RVA: 0x4ABA4C4 Offset: 0x4ABA4C4 VA: 0x4ABA4C4
	public int get_MCSLocalTeamId() { }

	// RVA: 0x4ABA524 Offset: 0x4ABA524 VA: 0x4ABA524
	public int get_CSTeamIdEyesOn() { }

	// RVA: 0x4ABA57C Offset: 0x4ABA57C VA: 0x4ABA57C
	public bool IsCSPlayerOnLeft(HMGPJFPFGNN pId) { }

	// RVA: 0x4ABA688 Offset: 0x4ABA688 VA: 0x4ABA688
	public bool IsCSTeamOnLeft(int teamId) { }

	// RVA: 0x4ABA750 Offset: 0x4ABA750 VA: 0x4ABA750
	public int get_CSWinTeamIdCurRound() { }

	// RVA: 0x4ABA7A8 Offset: 0x4ABA7A8 VA: 0x4ABA7A8
	public void UpdateWinTeamIdCurRound(int teamId) { }

	// RVA: 0x4ABA808 Offset: 0x4ABA808 VA: 0x4ABA808
	public void UpdateLocalFactionID(int factionID) { }

	// RVA: 0x4ABA870 Offset: 0x4ABA870 VA: 0x4ABA870
	public int get_LocalODFaction() { }

	// RVA: 0x4ABA8D0 Offset: 0x4ABA8D0 VA: 0x4ABA8D0
	public void UpdateLocalODFaction(int factionID) { }

	// RVA: 0x4ABA9E4 Offset: 0x4ABA9E4 VA: 0x4ABA9E4
	public void SetClanMatchResult(FakeSubmitRes tcpClanMatchResult) { }

	// RVA: 0x4ABAA4C Offset: 0x4ABAA4C VA: 0x4ABAA4C
	public FakeSubmitRes GetClanMatchResult() { }

	// RVA: 0x4ABAAAC Offset: 0x4ABAAAC VA: 0x4ABAAAC
	public int get_LocalFactionID() { }

	// RVA: 0x4ABAB04 Offset: 0x4ABAB04 VA: 0x4ABAB04
	public bool get_IsLocalFactionInLeft() { }

	// RVA: 0x4ABABA0 Offset: 0x4ABABA0 VA: 0x4ABABA0
	public bool IsFactionInLeft(int factionID) { }

	// RVA: 0x4ABAD20 Offset: 0x4ABAD20 VA: 0x4ABAD20
	public int get_LocalPlayerArmsLevel() { }

	// RVA: 0x4ABAD78 Offset: 0x4ABAD78 VA: 0x4ABAD78
	public void UpdateLocalPlayerArmsLevel(int level) { }

	// RVA: 0x4ABADE0 Offset: 0x4ABADE0 VA: 0x4ABADE0
	public int get_OpponentPlayerArmsLevel() { }

	// RVA: 0x4ABAE38 Offset: 0x4ABAE38 VA: 0x4ABAE38
	public void UpdateOpponentPlayerArmsLevel(int level) { }

	// RVA: 0x4ABAEA0 Offset: 0x4ABAEA0 VA: 0x4ABAEA0
	public int get_UnlockItemIndex() { }

	// RVA: 0x4ABAEF8 Offset: 0x4ABAEF8 VA: 0x4ABAEF8
	public int get_UnlockLevel() { }

	// RVA: 0x4ABAF50 Offset: 0x4ABAF50 VA: 0x4ABAF50
	public void UpdateEquipUnlockInfo(int unlockItemIndex, int unlockLevel) { }

	// RVA: 0x4ABB018 Offset: 0x4ABB018 VA: 0x4ABB018
	public List<uint> get_AllLevelEquipList() { }

	// RVA: 0x4ABB078 Offset: 0x4ABB078 VA: 0x4ABB078
	public int get_OneLevelSetCount() { }

	// RVA: 0x4ABB0D8 Offset: 0x4ABB0D8 VA: 0x4ABB0D8
	public void UpdateAllLevelEquipListInfo(List<uint> list, int oneLevelSetCount) { }

	// RVA: 0x4ABB15C Offset: 0x4ABB15C VA: 0x4ABB15C
	public List<byte> get_PlayerSelectedEquipIndexList() { }

	// RVA: 0x4ABB1BC Offset: 0x4ABB1BC VA: 0x4ABB1BC
	public void UpdatePlayerSelectedEquipIndexList(List<byte> list) { }

	// RVA: 0x4ABB224 Offset: 0x4ABB224 VA: 0x4ABB224
	public List<uint> get_CommonEquipSetGroup() { }

	// RVA: 0x4ABB284 Offset: 0x4ABB284 VA: 0x4ABB284
	public void UpdateEquipGroup(uint groupID) { }

	// RVA: 0x4A9D258 Offset: 0x4A9D258 VA: 0x4A9D258
	public void ClearCSSOData() { }

	// RVA: 0x4ABB4E0 Offset: 0x4ABB4E0 VA: 0x4ABB4E0
	public void RefreshCSSOLastRoundRankList(List<byte> list) { }

	// RVA: 0x4ABB5A0 Offset: 0x4ABB5A0 VA: 0x4ABB5A0
	public void RefreshCSSORankList(List<byte> list) { }

	// RVA: 0x4ABB660 Offset: 0x4ABB660 VA: 0x4ABB660
	public void RefreshCSSOLastRoundTeamsHPList() { }

	// RVA: 0x4ABB70C Offset: 0x4ABB70C VA: 0x4ABB70C
	public void RefreshCSSOTeamsHPList(List<byte> list) { }

	// RVA: 0x4ABB7FC Offset: 0x4ABB7FC VA: 0x4ABB7FC
	public List<byte> GetCSSORankList() { }

	// RVA: 0x4ABB854 Offset: 0x4ABB854 VA: 0x4ABB854
	public List<byte> GetCSSOLastRoundRankList() { }

	// RVA: 0x4ABB8AC Offset: 0x4ABB8AC VA: 0x4ABB8AC
	public int GetRankByTeamID(byte teamID) { }

	// RVA: 0x4ABB9CC Offset: 0x4ABB9CC VA: 0x4ABB9CC
	public int GetLastRankByTeamID(byte teamID) { }

	// RVA: 0x4ABBAEC Offset: 0x4ABBAEC VA: 0x4ABBAEC
	public byte GetTeamHPByTeamID(byte teamID) { }

	// RVA: 0x4ABBC8C Offset: 0x4ABBC8C VA: 0x4ABBC8C
	public byte GetLastRoundTeamHPByTeamID(byte teamID) { }

	// RVA: 0x4ABBD68 Offset: 0x4ABBD68 VA: 0x4ABBD68
	public byte GetOppoTeamID(HMGPJFPFGNN playerID) { }

	// RVA: 0x4ABC0F0 Offset: 0x4ABC0F0 VA: 0x4ABC0F0
	public void SetCSSOTeamIndex(byte teamID, int teamIndex) { }

	// RVA: 0x4ABC19C Offset: 0x4ABC19C VA: 0x4ABC19C
	public void ClearCSSOPlayerZoneIndex() { }

	[IDTag(1)]
	// RVA: 0x4ABC224 Offset: 0x4ABC224 VA: 0x4ABC224
	public bool IsCSSOSameZone(Player p) { }

	[IDTag(0)]
	// RVA: 0x4ABC434 Offset: 0x4ABC434 VA: 0x4ABC434
	public bool IsCSSOSameZone(HMGPJFPFGNN p) { }

	// RVA: 0x4ABC5D4 Offset: 0x4ABC5D4 VA: 0x4ABC5D4
	public void SetCSSOPlayerZoneIndex(HMGPJFPFGNN playerID, uint zoneIndex) { }

	// RVA: 0x4ABC6B4 Offset: 0x4ABC6B4 VA: 0x4ABC6B4
	public void SetZoneIndexSpecial(uint zoneIndex, bool special) { }

	// RVA: 0x4ABC760 Offset: 0x4ABC760 VA: 0x4ABC760
	public bool IsZoneIndexSpecial(uint zoneIndex) { }

	// RVA: 0x4ABBBC4 Offset: 0x4ABBBC4 VA: 0x4ABBBC4
	public int GetCSSOTeamIndex(byte teamID) { }

	// RVA: 0x4ABC004 Offset: 0x4ABC004 VA: 0x4ABC004
	public uint GetCSSOPlayerZoneIndex(HMGPJFPFGNN playerID) { }

	// RVA: 0x4ABC81C Offset: 0x4ABC81C VA: 0x4ABC81C
	public void ResetPlayerIds(HMGPJFPFGNN playerID) { }

	// RVA: 0x4ABCD9C Offset: 0x4ABCD9C VA: 0x4ABCD9C
	public string GetCSSOTeamName(byte teamID) { }

	// RVA: 0x4ABCE84 Offset: 0x4ABCE84 VA: 0x4ABCE84
	public uint GetCSSOTeamColor(byte teamID) { }

	// RVA: 0x4ABCF50 Offset: 0x4ABCF50 VA: 0x4ABCF50
	public uint GetCSSOTeamNameColor(byte teamID) { }

	// RVA: 0x4ABD01C Offset: 0x4ABD01C VA: 0x4ABD01C
	public string GetCSSOBBCodeTeamColor(byte teamID) { }

	// RVA: 0x4ABD104 Offset: 0x4ABD104 VA: 0x4ABD104
	public void SetRoundBattleResults(List<JABANGEKLEH> battleResult) { }

	// RVA: 0x4ABD238 Offset: 0x4ABD238 VA: 0x4ABD238
	public bool GetBattleResultByTeamID(byte teamID) { }

	// RVA: 0x4ABD2F4 Offset: 0x4ABD2F4 VA: 0x4ABD2F4
	public void ClearCSSOBattleResult() { }

	// RVA: 0x4ABD384 Offset: 0x4ABD384 VA: 0x4ABD384
	public void SetCSSOPlayerKillInfos(DKCPIGPNEHG msg) { }

	// RVA: 0x4ABD624 Offset: 0x4ABD624 VA: 0x4ABD624
	public GDOBFJAHNPH GetCSSOPlayerKillInfo(HMGPJFPFGNN playerID) { }

	// RVA: 0x4ABD704 Offset: 0x4ABD704 VA: 0x4ABD704
	public void SetCSSOTeamEliminateInfo(MEAAIDLDKMI msg) { }

	// RVA: 0x4ABD928 Offset: 0x4ABD928 VA: 0x4ABD928
	public byte GetCSSOTeamEliminateRound(byte teamID) { }

	// RVA: 0x4ABD9E4 Offset: 0x4ABD9E4 VA: 0x4ABD9E4
	public bool IsCSSOTeamEliminate(byte teamID) { }

	// RVA: 0x4ABDA54 Offset: 0x4ABDA54 VA: 0x4ABDA54
	public string GetCSSORankString(byte teamID) { }

	// RVA: 0x4ABDB3C Offset: 0x4ABDB3C VA: 0x4ABDB3C
	public int GetCSSOAliveTeamCnt() { }

	// RVA: 0x4ABDCA8 Offset: 0x4ABDCA8 VA: 0x4ABDCA8
	public void RecordTDShowOverEffectTime(ABFDAELODLA type, float time) { }

	// RVA: 0x4ABDD60 Offset: 0x4ABDD60 VA: 0x4ABDD60
	public float GetTDShowOverEffectTime(ABFDAELODLA type) { }

	// RVA: 0x4ABDE48 Offset: 0x4ABDE48 VA: 0x4ABDE48
	public void RemoveTDShowOverEffectTime(ABFDAELODLA type) { }

	[CompilerGenerated]
	// RVA: 0x4ABDF24 Offset: 0x4ABDF24 VA: 0x4ABDF24
	public void set_HideArrowOnMinimap(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4ABDF2C Offset: 0x4ABDF2C VA: 0x4ABDF2C
	public bool get_HideArrowOnMinimap() { }

	// RVA: 0x4A9D4A8 Offset: 0x4A9D4A8 VA: 0x4A9D4A8
	public void ClearAskPurchaseInfo() { }

	// RVA: 0x4ABDF34 Offset: 0x4ABDF34 VA: 0x4ABDF34
	public void OnOtherAskPurchase(LOKMEOPIALC res) { }

	// RVA: 0x4ABE6A4 Offset: 0x4ABE6A4 VA: 0x4ABE6A4
	public void OnPlayerPurchaseForOther(NKKDKEOFHCC res) { }

	// RVA: 0x4ABF058 Offset: 0x4ABF058 VA: 0x4ABF058
	public void AskCSPurchase(List<uint> itemids) { }

	// RVA: 0x4ABF1FC Offset: 0x4ABF1FC VA: 0x4ABF1FC
	public void CancelAskCSPurchase() { }

	// RVA: 0x4ABF358 Offset: 0x4ABF358 VA: 0x4ABF358
	public bool HasLocalPendingAskPurchase() { }

	// RVA: 0x4ABF4C0 Offset: 0x4ABF4C0 VA: 0x4ABF4C0
	public bool TryGetLocalPendingAskItems(out List<uint> items) { }

	// RVA: 0x4ABF66C Offset: 0x4ABF66C VA: 0x4ABF66C
	public bool PayForOther(HMGPJFPFGNN sender) { }

	// RVA: 0x4A9D3F4 Offset: 0x4A9D3F4 VA: 0x4A9D3F4
	private void ClearLWSOData() { }

	// RVA: 0x4ABFC90 Offset: 0x4ABFC90 VA: 0x4ABFC90
	public List<NDMBFNHPDMG> GetLWSOTeamInfoList() { }

	// RVA: 0x4ABFF50 Offset: 0x4ABFF50 VA: 0x4ABFF50
	public void SetLWSOPlayerKillInfo(AHJAMOFLDLG msg) { }

	// RVA: 0x4AC0170 Offset: 0x4AC0170 VA: 0x4AC0170
	public BPLMMFEBONM GetLWSOPlayerKillInfo(HMGPJFPFGNN playerID) { }

	// RVA: 0x4AC029C Offset: 0x4AC029C VA: 0x4AC029C
	public void RefreshLWSOTeamInfo(List<NDMBFNHPDMG> teamInfos) { }

	// RVA: 0x4AC0494 Offset: 0x4AC0494 VA: 0x4AC0494
	public NDMBFNHPDMG GetLWSOTeamInfoByTeamID(byte teamID) { }

	// RVA: 0x4AC0558 Offset: 0x4AC0558 VA: 0x4AC0558
	public void RefreshLWSOTeamLastRoundResult(List<KFBDIMEKMNE> results) { }

	// RVA: 0x4ABFC08 Offset: 0x4ABFC08 VA: 0x4ABFC08
	public void ClearLWSOTeamLastRoundResult() { }

	// RVA: 0x4AC0754 Offset: 0x4AC0754 VA: 0x4AC0754
	public GJAMFFFAGKO GetLWSOTeamLastRoundResult(byte teamID) { }

	// RVA: 0x4AC0810 Offset: 0x4AC0810 VA: 0x4AC0810
	public NDMBFNHPDMG GetLWSOEnemyTeamInfo(byte teamID) { }

	[IDTag(1)]
	// RVA: 0x4AC0A40 Offset: 0x4AC0A40 VA: 0x4AC0A40
	public bool LWSOTeamIsEliminate(byte teamID) { }

	[IDTag(0)]
	// RVA: 0x4AC0AB8 Offset: 0x4AC0AB8 VA: 0x4AC0AB8
	public bool LWSOTeamIsEliminate(NDMBFNHPDMG teamInfo) { }

	// RVA: 0x4AC0C10 Offset: 0x4AC0C10 VA: 0x4AC0C10
	public bool LWSOTeamIsLastRoundEliminate(NDMBFNHPDMG teamInfo) { }

	// RVA: 0x4AC0D6C Offset: 0x4AC0D6C VA: 0x4AC0D6C
	public string GetLWSOTeamRankString(byte rank) { }

	[IDTag(1)]
	// RVA: 0x4AC0E64 Offset: 0x4AC0E64 VA: 0x4AC0E64
	public bool IsLWSOSameFightZone(Player p) { }

	[IDTag(0)]
	// RVA: 0x4AC0F88 Offset: 0x4AC0F88 VA: 0x4AC0F88
	public bool IsLWSOSameFightZone(HMGPJFPFGNN pID) { }

	// RVA: 0x4AC1130 Offset: 0x4AC1130 VA: 0x4AC1130
	public byte GetLWSOPlayerFightZoneIndex(HMGPJFPFGNN playerID) { }

	// RVA: 0x4A9D604 Offset: 0x4A9D604 VA: 0x4A9D604
	public void set_DeathMatchKillerKing(HMGPJFPFGNN value) { }

	// RVA: 0x4AC1218 Offset: 0x4AC1218 VA: 0x4AC1218
	public HMGPJFPFGNN get_DeathMatchKillerKing() { }

	// RVA: 0x4AC1290 Offset: 0x4AC1290 VA: 0x4AC1290
	public bool IsDeathMatchKillerKing(HMGPJFPFGNN playerID) { }

	// RVA: 0x4AC13AC Offset: 0x4AC13AC VA: 0x4AC13AC
	public bool IsShowMatchResultRewardWnd() { }

	// RVA: 0x4AC1944 Offset: 0x4AC1944 VA: 0x4AC1944
	public uint GetBuffValueAndRemainTime(out float value, out float nextValue) { }

	// RVA: 0x4AC19C4 Offset: 0x4AC19C4 VA: 0x4AC19C4
	public bool IsShowResultBuffValue() { }

	// RVA: 0x4AC1A20 Offset: 0x4AC1A20 VA: 0x4AC1A20
	public void GetGameBufValue(out uint gainToday, out uint gainTodayLimit) { }

	// RVA: 0x4AC1AC0 Offset: 0x4AC1AC0 VA: 0x4AC1AC0
	public bool HasTeamUPGameBuf() { }

	// RVA: 0x4AC1B48 Offset: 0x4AC1B48 VA: 0x4AC1B48
	public void OnKillerUpdate(GBFDJHGDNMI msg) { }

	// RVA: 0x4AC1E44 Offset: 0x4AC1E44 VA: 0x4AC1E44
	public void OnKnockDownerUpdate(NHHMGOJADMA msg) { }

	// RVA: 0x4AC2034 Offset: 0x4AC2034 VA: 0x4AC2034
	public List<CandidateReporteeData> GetCandiateReportees() { }

	// RVA: 0x4AC30B8 Offset: 0x4AC30B8 VA: 0x4AC30B8
	public bool HasAnyCandidateReporteeBeforeFilter() { }

	// RVA: 0x4AC2B74 Offset: 0x4AC2B74 VA: 0x4AC2B74
	private List<CandidateReporteeData> GetTeamCandidateReporteeList() { }

	// RVA: 0x4AC3BAC Offset: 0x4AC3BAC VA: 0x4AC3BAC
	public void SetSKillCDMatchSetting(ECALFFCDOJL generalData) { }

	// RVA: 0x4AC4134 Offset: 0x4AC4134 VA: 0x4AC4134
	public void SetFootballTeammateSkillChoose(HMGPJFPFGNN playerID, uint id) { }

	// RVA: 0x4AC4528 Offset: 0x4AC4528 VA: 0x4AC4528
	public int GetFootballTeammateSkillChooseCount(uint id) { }

	// RVA: 0x4AC45F4 Offset: 0x4AC45F4 VA: 0x4AC45F4
	public InGameLeaderBoardTitleInfo GetBetterTitleInfoByAccountID(ulong uid) { }

	// RVA: 0x4AC466C Offset: 0x4AC466C VA: 0x4AC466C
	public bool IsShowGroupMedals() { }

	// RVA: 0x4AC47F8 Offset: 0x4AC47F8 VA: 0x4AC47F8
	public bool IsKilledBySystem(HMGPJFPFGNN id) { }

	// RVA: 0x4AC48CC Offset: 0x4AC48CC VA: 0x4AC48CC
	public int GetTeamIndexByAccountID(ulong accountID) { }

	// RVA: 0x4AC4990 Offset: 0x4AC4990 VA: 0x4AC4990
	public void ClearAccountIDToTeamIndex() { }

	// RVA: 0x4A9D0B4 Offset: 0x4A9D0B4 VA: 0x4A9D0B4
	public void ClearRecommendCriticalInfo() { }

	// RVA: 0x4A9D11C Offset: 0x4A9D11C VA: 0x4A9D11C
	public void ClearCacheRecommendNtf() { }

	// RVA: 0x4AC4A20 Offset: 0x4AC4A20 VA: 0x4AC4A20
	public Dictionary<byte, List<HMGPJFPFGNN>> GetAllTeamPlayerIDs() { }

	// RVA: 0x4AC4A80 Offset: 0x4AC4A80 VA: 0x4AC4A80
	public List<HMGPJFPFGNN> GetPlayerIDsByTeamId(byte teamId) { }

	// RVA: 0x4AC4B28 Offset: 0x4AC4B28 VA: 0x4AC4B28
	public void OnAvatarProficiencyChange(BatchProficiencyChangeNtf res) { }

	// RVA: 0x4AC4D60 Offset: 0x4AC4D60 VA: 0x4AC4D60
	public bool IsAvatarProficiencyChange() { }

	// RVA: 0x4A989F4 Offset: 0x4A989F4 VA: 0x4A989F4
	public void ClearStoreMatchMakingTime() { }

	// RVA: 0x4A98A4C Offset: 0x4A98A4C VA: 0x4A98A4C
	public void ClearReshowModeType() { }

	// RVA: 0x4A9D054 Offset: 0x4A9D054 VA: 0x4A9D054
	public void ClearRematchShowLabelState() { }

	// RVA: 0x4AB600C Offset: 0x4AB600C VA: 0x4AB600C
	public void OnStopMatchMaking() { }

	// RVA: 0x4AC4F44 Offset: 0x4AC4F44 VA: 0x4AC4F44
	public void AddOverPingCount() { }

	// RVA: 0x4AC4FAC Offset: 0x4AC4FAC VA: 0x4AC4FAC
	private Dictionary<uint, uint> get_InGameFeedBackIdToPriorityId() { }

	// RVA: 0x4AC52C8 Offset: 0x4AC52C8 VA: 0x4AC52C8
	public bool CanShowMapLegend() { }

	// RVA: 0x4AC54D8 Offset: 0x4AC54D8 VA: 0x4AC54D8
	public bool CheckPositionInMotionPlatformArea(Vector3 position) { }

	// RVA: 0x4AC59F8 Offset: 0x4AC59F8 VA: 0x4AC59F8
	public bool CheckPositionInMotionPlatformInternal(Vector3 position, List<Vector4> zones, string zoneConfig) { }

	// RVA: 0x4AC5DD4 Offset: 0x4AC5DD4 VA: 0x4AC5DD4
	public bool CheckPositionInMotionPlatformForbiddenPersonalAirdropZones(Vector3 position) { }

	// RVA: 0x4AC5F3C Offset: 0x4AC5F3C VA: 0x4AC5F3C
	public bool CheckPositionInMotionPlatformForbiddenDummyZones(Vector3 position) { }

	// RVA: 0x4AC60A4 Offset: 0x4AC60A4 VA: 0x4AC60A4
	public List<IngameFeedbackData> GetMatchResultBadgeInfo(TeammateStats stats) { }

	// RVA: 0x4AC6450 Offset: 0x4AC6450 VA: 0x4AC6450
	public void RequestPersistentData() { }

	// RVA: 0x4AC65E8 Offset: 0x4AC65E8 VA: 0x4AC65E8
	public void UpdatePersistentDataCurMatchPlayerKillCnt(HMGPJFPFGNN id, int cnt) { }

	// RVA: 0x4AC66E4 Offset: 0x4AC66E4 VA: 0x4AC66E4
	public void UpdatePersistentDataCurMatchPlayerDeathCnt(HMGPJFPFGNN id, int cnt) { }

	// RVA: 0x4AC67E0 Offset: 0x4AC67E0 VA: 0x4AC67E0
	public void HandleRecPersistentData(DHBJIOLBCOL msg) { }

	// RVA: 0x4AC72DC Offset: 0x4AC72DC VA: 0x4AC72DC
	public List<UIHudRegionLeaderboardItemController.CurMatchPlayerInfo> GetSortedCurMatchPlayerList() { }

	// RVA: 0x4AC785C Offset: 0x4AC785C VA: 0x4AC785C
	public List<UIHudRegionLeaderboardItemController.RegionRankPlayerInfo> GetSortedRegionRankPlayerList() { }

	// RVA: 0x4AC78BC Offset: 0x4AC78BC VA: 0x4AC78BC
	public bool IsNBEventOpen() { }

	// RVA: 0x4AC7918 Offset: 0x4AC7918 VA: 0x4AC7918
	public bool IsRamadanEventOpen() { }

	// RVA: 0x4AC797C Offset: 0x4AC797C VA: 0x4AC797C
	public List<MatchmakingTipsNewDesc> GetMatchMakingTipsWhenStartMatch(uint gameMode, uint matchMode, int teamMatesRankingGap) { }

	// RVA: 0x4AC8300 Offset: 0x4AC8300 VA: 0x4AC8300
	public void ProcessMatchMakingTipsDataDict(List<MatchmakingTipsNewDesc> matchmakingTipsNewDescList) { }

	// RVA: 0x4AC85EC Offset: 0x4AC85EC VA: 0x4AC85EC
	public uint GetRankingGapInGroup(uint matchMode) { }

	// RVA: 0x4AC8894 Offset: 0x4AC8894 VA: 0x4AC8894
	public bool IsPlayerHasBadge(List<TeammateStats> teammates) { }

	// RVA: 0x4AC8AD4 Offset: 0x4AC8AD4 VA: 0x4AC8AD4
	public string GetGameModeString(bool isShowInFrontEndScene, uint matchMode, uint gameMode, uint specialModeEventId = 0) { }

	// RVA: 0x4AC8E40 Offset: 0x4AC8E40 VA: 0x4AC8E40
	public void RequestAvatarSkillOverwrite(HttpManager.EHttpChannel channel) { }

	// RVA: 0x4AC90C0 Offset: 0x4AC90C0 VA: 0x4AC90C0
	public bool NeedSetMVPPlayer(uint gameMode) { }

	// RVA: 0x4AC9124 Offset: 0x4AC9124 VA: 0x4AC9124
	public void RecordAddFriendInGame(HMGPJFPFGNN playerId) { }

	// RVA: 0x4AC9254 Offset: 0x4AC9254 VA: 0x4AC9254
	public bool HasAddFriendInGame(HMGPJFPFGNN playerId) { }

	// RVA: 0x4A9DA48 Offset: 0x4A9DA48 VA: 0x4A9DA48
	public void ClearAddedFriendInGameList() { }

	// RVA: 0x4AC9328 Offset: 0x4AC9328 VA: 0x4AC9328
	public HashSet<HMGPJFPFGNN> get_SuperEmoteLikedPlayerSet() { }

	// RVA: 0x4AC9380 Offset: 0x4AC9380 VA: 0x4AC9380
	public void RequestLikeSuperEmote(HMGPJFPFGNN playerID) { }

	// RVA: 0x4AC9554 Offset: 0x4AC9554 VA: 0x4AC9554
	public bool get_CanSendHonorChallengeChat() { }

	// RVA: 0x4A9CED8 Offset: 0x4A9CED8 VA: 0x4A9CED8
	public void SetHonorChallengeChatEnabled(bool enabled) { }

	// RVA: 0x4AC96B4 Offset: 0x4AC96B4 VA: 0x4AC96B4
	public void TryUpdateHonorChallengeChatOnNewPhase(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x4AC9850 Offset: 0x4AC9850 VA: 0x4AC9850
	private void TryEnableHonorChallengeChat() { }

	// RVA: 0x4AC9B84 Offset: 0x4AC9B84 VA: 0x4AC9B84
	public void TryCloseHonorChallengeChat() { }

	// RVA: 0x4AC9984 Offset: 0x4AC9984 VA: 0x4AC9984
	public HMGPJFPFGNN GetHonorChallengeChatTargetPlayerID() { }

	// RVA: 0x4AC9BE8 Offset: 0x4AC9BE8 VA: 0x4AC9BE8
	public void RequestHonorChallengeChat(HMGPJFPFGNN targetPlayerID, bool isWin) { }

	// RVA: 0x4AC9E40 Offset: 0x4AC9E40 VA: 0x4AC9E40
	public void OnHonorChallengeChat(HMGPJFPFGNN chatPlayerID, bool isWin) { }

	// RVA: 0x4AC9FC0 Offset: 0x4AC9FC0 VA: 0x4AC9FC0
	public bool NeedToShowRatingBoard(MatchIncome income) { }

	// RVA: 0x4ACA0A8 Offset: 0x4ACA0A8 VA: 0x4ACA0A8
	public ERatingLevel GetRatingLevel(float rating) { }

	// RVA: 0x4ACA1F0 Offset: 0x4ACA1F0 VA: 0x4ACA1F0
	public void SetRatingUIFX(GameObject uiFxGold, GameObject uiFxSilvery, float rating, GameObject GoldMedal, GameObject SilverMedal) { }

	// RVA: 0x4ACA488 Offset: 0x4ACA488 VA: 0x4ACA488
	public void SetRatingMVPUIFX(GameObject uiFxMvpWin, GameObject uiFxMvpLose, float rating) { }

	// RVA: 0x4ACA5B8 Offset: 0x4ACA5B8 VA: 0x4ACA5B8
	public void SetRatingBgSprite(UISprite bg, float rating) { }

	// RVA: 0x4ACA780 Offset: 0x4ACA780 VA: 0x4ACA780
	public void SetRatingLabelColor(UILabel label, float rating, bool greyUseWhiteCol = false) { }

	// RVA: 0x4ACA988 Offset: 0x4ACA988 VA: 0x4ACA988
	public void SetRatingLabelColorSpecial(UILabel GoldLabel, UILabel SilverLabel, UILabel NormalLabel, float rating) { }

	// RVA: 0x4ACAADC Offset: 0x4ACAADC VA: 0x4ACAADC
	public float GetLocalPlayerOrObserverTargetBRRating() { }

	// RVA: 0x4ACABF4 Offset: 0x4ACABF4 VA: 0x4ACABF4
	public string get_LonewolfTargetLockRegion() { }

	// RVA: 0x4ACAC54 Offset: 0x4ACAC54 VA: 0x4ACAC54
	public void set_LonewolfTargetLockRegion(string value) { }

	// RVA: 0x4ACADF0 Offset: 0x4ACADF0 VA: 0x4ACADF0
	public void OnGetTrainingBattleReviveShopConfig(List<LBKJJLOAPDN> list) { }

	// RVA: 0x4ACB20C Offset: 0x4ACB20C VA: 0x4ACB20C
	public void ReqTrainingBattleReviveShopState(bool isStart) { }

	// RVA: 0x4ACB3C0 Offset: 0x4ACB3C0 VA: 0x4ACB3C0
	private void TryOpenTrainingMatchBattleReviveShop() { }

	// RVA: 0x4ACB4F4 Offset: 0x4ACB4F4 VA: 0x4ACB4F4
	private UIMatchMakingManager GetCurrentMatchMakingManager() { }

	// RVA: 0x4ACB6AC Offset: 0x4ACB6AC VA: 0x4ACB6AC
	public bool TryRestoreMemberReady() { }

	// RVA: 0x4ACB82C Offset: 0x4ACB82C VA: 0x4ACB82C
	public bool TryCancelMemberReady() { }

	// RVA: 0x4AAF2E4 Offset: 0x4AAF2E4 VA: 0x4AAF2E4
	public bool RunAfterCancelMemberReady(Action onReady, Action onFailed) { }

	[IteratorStateMachine]
	// RVA: 0x4ACB9D8 Offset: 0x4ACB9D8 VA: 0x4ACB9D8
	private IEnumerator WaitMemberNotReady(Action onReady, Action onFailed) { }

	// RVA: 0x4ACBAC0 Offset: 0x4ACBAC0 VA: 0x4ACBAC0
	public void RequestGotoLobbySocialArea(Action onFailed, bool needBlock = true) { }

	// RVA: 0x4ACBD68 Offset: 0x4ACBD68 VA: 0x4ACBD68
	private void RequestGotoLobbySocialAreaInternal(Action onFailed, bool needBlock) { }

	// RVA: 0x4ACBFE8 Offset: 0x4ACBFE8 VA: 0x4ACBFE8
	public void CreateBlockForMatch3DLobby() { }

	// RVA: 0x4ACC250 Offset: 0x4ACC250 VA: 0x4ACC250
	public void DestroyBlockForMatch3DLobby() { }

	// RVA: 0x4ACC38C Offset: 0x4ACC38C VA: 0x4ACC38C
	public void ResetTrainingShopNewTagState() { }

	// RVA: 0x4ACC560 Offset: 0x4ACC560 VA: 0x4ACC560
	public void OnTrainingShopNewTagPreSync(uint shopId, List<LBKJJLOAPDN> itemList) { }

	// RVA: 0x4ACC918 Offset: 0x4ACC918 VA: 0x4ACC918
	public bool HasTrainingShopNewTag() { }

	// RVA: 0x4ACC9B0 Offset: 0x4ACC9B0 VA: 0x4ACC9B0
	public bool IsTrainingShopNewTagItemUnread(uint itemId) { }

	// RVA: 0x4ACCA58 Offset: 0x4ACCA58 VA: 0x4ACCA58
	public void MarkTrainingShopNewTagItemsSeen(IEnumerable<uint> itemIds) { }

	// RVA: 0x4ACC79C Offset: 0x4ACC79C VA: 0x4ACC79C
	private bool TryAddTrainingShopUnreadNewItem(uint itemId) { }

	// RVA: 0x4ACC698 Offset: 0x4ACC698 VA: 0x4ACC698
	private void EnsureTrainingShopNewTagAccount() { }

	// RVA: 0x4ACCE8C Offset: 0x4ACCE8C VA: 0x4ACCE8C
	private string GetTrainingShopNewTagItemKey(uint itemId) { }

	// RVA: 0x4ACC474 Offset: 0x4ACC474 VA: 0x4ACC474
	private void DispatchTrainingShopNewTagChange() { }

	// RVA: 0x4ACCF74 Offset: 0x4ACCF74 VA: 0x4ACCF74
	private static bool IsInBROrCSMatchGame(MatchGame game) { }

	// RVA: 0x4ACD100 Offset: 0x4ACD100 VA: 0x4ACD100
	public void ProcessReconnect(MatchmakingSussNtf resData, string serverAddr, int serverPort) { }

	// RVA: 0x4ACDC30 Offset: 0x4ACDC30 VA: 0x4ACDC30
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4ACF6B0 Offset: 0x4ACF6B0 VA: 0x4ACF6B0
	private void <RequestNewbieGuideDescRes>b__513_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4ACF938 Offset: 0x4ACF938 VA: 0x4ACF938
	private void <RequestMatchResultViaHTTP>b__532_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4AD0074 Offset: 0x4AD0074 VA: 0x4AD0074
	private void <RequestExternalIconInfos>b__533_0(HttpErrorCode errorCode, object obj) { }

	[CompilerGenerated]
	// RVA: 0x4AD02E4 Offset: 0x4AD02E4 VA: 0x4AD02E4
	private void <RequestMatchSurvey>b__538_0(HttpErrorCode errorCode, object obj) { }

	[CompilerGenerated]
	// RVA: 0x4AD0650 Offset: 0x4AD0650 VA: 0x4AD0650
	private int <GetMatchResultBadgeInfo>b__846_0(IngameFeedbackData a, IngameFeedbackData b) { }

	// RVA: 0x4AD0734 Offset: 0x4AD0734 VA: 0x4AD0734
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ObserverTrackingItemStateCache // TypeDefIndex: 26581
{

	// Fields
	public KPMMIFEEIIO State; // 0x10
	public float SyncedServerTimeSec; // 0x18

	// Methods

	// RVA: 0x4ADC7F0 Offset: 0x4ADC7F0 VA: 0x4ADC7F0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ObserverTrackingItemStateSlotCache // TypeDefIndex: 26582
{

	// Fields
	public readonly Dictionary<uint, UIModelMatch.ObserverTrackingItemStateCache> Entries; // 0x10
	public readonly List<uint> OrderedDataIDs; // 0x18

	// Methods

	// RVA: 0x4ADC7F8 Offset: 0x4ADC7F8 VA: 0x4ADC7F8
	public void Clear() { }

	// RVA: 0x4ADC8A4 Offset: 0x4ADC8A4 VA: 0x4ADC8A4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MatchMakingTipsRuleType // TypeDefIndex: 26583
{

	// Fields
	public int value__; // 0x0
	public const UIModelMatch.MatchMakingTipsRuleType RankingGap = 1;
	public const UIModelMatch.MatchMakingTipsRuleType TroughPeriod = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GroupTypeToPlayClanWar // TypeDefIndex: 26584
{

	// Fields
	public int value__; // 0x0
	public const UIModelMatch.GroupTypeToPlayClanWar False = 0;
	public const UIModelMatch.GroupTypeToPlayClanWar GroupOnlyOnePerson = 1;
	public const UIModelMatch.GroupTypeToPlayClanWar GroupNotFull = 2;
	public const UIModelMatch.GroupTypeToPlayClanWar GroupFull = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LastMatchTypeEnum // TypeDefIndex: 26585
{

	// Fields
	public int value__; // 0x0
	public const UIModelMatch.LastMatchTypeEnum Solo = 0;
	public const UIModelMatch.LastMatchTypeEnum Group = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PlayerDeadInfo // TypeDefIndex: 26586
{

	// Fields
	public string KillerName; // 0x10
	public string WeaponName; // 0x18
	public Vector3 KillerPos; // 0x20
	public bool KillerIsZombie; // 0x2C

	// Methods

	// RVA: 0x4ADC984 Offset: 0x4ADC984 VA: 0x4ADC984
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26587
{

	// Fields
	public static readonly UIModelMatch.<>c <>9; // 0x0
	public static Comparison<EPPlayerInfo> <>9__494_0; // 0x8
	public static Comparison<NewbiePresetDesc> <>9__513_1; // 0x10
	public static Converter<MapModeData, uint> <>9__519_0; // 0x18
	public static Comparison<MatchmakingBlacklistPlayerInfo> <>9__540_1; // 0x20
	public static Comparison<ResultTeamData> <>9__605_0; // 0x28
	public static Comparison<MatchmakingTipsNewDesc> <>9__859_0; // 0x30
	public static Action<HttpErrorCode, object> <>9__864_0; // 0x38

	// Methods

	// RVA: 0x4ADC98C Offset: 0x4ADC98C VA: 0x4ADC98C
	private static void .cctor() { }

	// RVA: 0x4ADC9F0 Offset: 0x4ADC9F0 VA: 0x4ADC9F0
	public void .ctor() { }

	// RVA: 0x4ADC9F8 Offset: 0x4ADC9F8 VA: 0x4ADC9F8
	internal int <UpdateEPRankingList>b__494_0(EPPlayerInfo a, EPPlayerInfo b) { }

	// RVA: 0x4ADCA48 Offset: 0x4ADCA48 VA: 0x4ADCA48
	internal int <RequestNewbieGuideDescRes>b__513_1(NewbiePresetDesc a, NewbiePresetDesc b) { }

	// RVA: 0x4ADCA74 Offset: 0x4ADCA74 VA: 0x4ADCA74
	internal uint <RequestStartMatchMakingInternal>b__519_0(MapModeData item) { }

	// RVA: 0x4ADCA8C Offset: 0x4ADCA8C VA: 0x4ADCA8C
	internal int <RequestMatchBlackList>b__540_1(MatchmakingBlacklistPlayerInfo x, MatchmakingBlacklistPlayerInfo y) { }

	// RVA: 0x4ADCAB4 Offset: 0x4ADCAB4 VA: 0x4ADCAB4
	internal int <GenerateMatchResult>b__605_0(ResultTeamData a, ResultTeamData b) { }

	// RVA: 0x4ADCAE0 Offset: 0x4ADCAE0 VA: 0x4ADCAE0
	internal int <GetMatchMakingTipsWhenStartMatch>b__859_0(MatchmakingTipsNewDesc x, MatchmakingTipsNewDesc y) { }

	// RVA: 0x4ADCB30 Offset: 0x4ADCB30 VA: 0x4ADCB30
	internal void <RequestAvatarSkillOverwrite>b__864_0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass379_0 // TypeDefIndex: 26588
{

	// Fields
	public ulong myAccountId; // 0x10

	// Methods

	// RVA: 0x4ADCD88 Offset: 0x4ADCD88 VA: 0x4ADCD88
	public void .ctor() { }

	// RVA: 0x4ADCD90 Offset: 0x4ADCD90 VA: 0x4ADCD90
	internal int <SetLoadingPlayerInfo>b__0(MatchPregameInfo x, MatchPregameInfo y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass483_0 // TypeDefIndex: 26589
{

	// Fields
	public HMGPJFPFGNN playerID; // 0x10

	// Methods

	// RVA: 0x4ADCDE4 Offset: 0x4ADCDE4 VA: 0x4ADCDE4
	public void .ctor() { }

	// RVA: 0x4ADCDEC Offset: 0x4ADCDEC VA: 0x4ADCDEC
	internal bool <OnAddPlayer>b__1(PlayerData a) { }

	// RVA: 0x4ADCEAC Offset: 0x4ADCEAC VA: 0x4ADCEAC
	internal bool <OnAddPlayer>b__0(PlayerData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass489_0 // TypeDefIndex: 26590
{

	// Fields
	public HMGPJFPFGNN pid; // 0x10

	// Methods

	// RVA: 0x4ADCF6C Offset: 0x4ADCF6C VA: 0x4ADCF6C
	public void .ctor() { }

	// RVA: 0x4ADCF74 Offset: 0x4ADCF74 VA: 0x4ADCF74
	internal bool <GetTeammateData>b__0(PlayerData p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass518_0 // TypeDefIndex: 26591
{

	// Fields
	public UIModelMatch <>4__this; // 0x10
	public JAOINJHFCPM match_mode; // 0x18
	public NDBAPALGBFN game_mode; // 0x1C
	public List<uint> map_ids; // 0x20
	public uint map_difficulty; // 0x28
	public bool isRandomMap; // 0x2C
	public bool isFirstGuideMatch; // 0x2D
	public ulong groupId; // 0x30
	public Action <>9__2; // 0x38

	// Methods

	// RVA: 0x4ADD034 Offset: 0x4ADD034 VA: 0x4ADD034
	public void .ctor() { }

	// RVA: 0x4ADD03C Offset: 0x4ADD03C VA: 0x4ADD03C
	internal void <RequestStartMatchMaking>b__0(ResErrorCode error, ResDownloadType download_type) { }

	// RVA: 0x4ADD1A0 Offset: 0x4ADD1A0 VA: 0x4ADD1A0
	internal void <RequestStartMatchMaking>b__2() { }

	// RVA: 0x4ADD1E8 Offset: 0x4ADD1E8 VA: 0x4ADD1E8
	internal void <RequestStartMatchMaking>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass520_0 // TypeDefIndex: 26592
{

	// Fields
	public UIModelMatch <>4__this; // 0x10
	public ulong accountID; // 0x18
	public uint matchMode; // 0x20
	public uint gameMode; // 0x24

	// Methods

	// RVA: 0x4ADD230 Offset: 0x4ADD230 VA: 0x4ADD230
	public void .ctor() { }

	// RVA: 0x4ADD238 Offset: 0x4ADD238 VA: 0x4ADD238
	internal void <RequestStartMatchmakingSpectate>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass521_0 // TypeDefIndex: 26593
{

	// Fields
	public UIModelMatch <>4__this; // 0x10
	public uint matchMode; // 0x18
	public uint gameMode; // 0x1C
	public ulong accountID; // 0x20
	public Action <>9__2; // 0x28

	// Methods

	// RVA: 0x4ADD260 Offset: 0x4ADD260 VA: 0x4ADD260
	public void .ctor() { }

	// RVA: 0x4ADD268 Offset: 0x4ADD268 VA: 0x4ADD268
	internal void <RequestStartMatchmakingSpectateAfterCancelReady>b__0(ResErrorCode error, ResDownloadType download_type) { }

	// RVA: 0x4ADD3CC Offset: 0x4ADD3CC VA: 0x4ADD3CC
	internal void <RequestStartMatchmakingSpectateAfterCancelReady>b__2() { }

	// RVA: 0x4ADD3F4 Offset: 0x4ADD3F4 VA: 0x4ADD3F4
	internal void <RequestStartMatchmakingSpectateAfterCancelReady>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass523_0 // TypeDefIndex: 26594
{

	// Fields
	public UIModelMapOpeningInfo openningInfo; // 0x10
	public Action callBack; // 0x18

	// Methods

	// RVA: 0x4ADD41C Offset: 0x4ADD41C VA: 0x4ADD41C
	public void .ctor() { }

	// RVA: 0x4ADD424 Offset: 0x4ADD424 VA: 0x4ADD424
	internal void <CheckIfNeedRequestWorkshopInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass540_0 // TypeDefIndex: 26595
{

	// Fields
	public UIModelMatch <>4__this; // 0x10
	public bool fromClickBlock; // 0x18
	public ulong accountId; // 0x20

	// Methods

	// RVA: 0x4ADD5D8 Offset: 0x4ADD5D8 VA: 0x4ADD5D8
	public void .ctor() { }

	// RVA: 0x4ADD5E0 Offset: 0x4ADD5E0 VA: 0x4ADD5E0
	internal void <RequestMatchBlackList>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass541_0 // TypeDefIndex: 26596
{

	// Fields
	public ulong accountId; // 0x10

	// Methods

	// RVA: 0x4ADDE1C Offset: 0x4ADDE1C VA: 0x4ADDE1C
	public void .ctor() { }

	// RVA: 0x4ADDE24 Offset: 0x4ADDE24 VA: 0x4ADDE24
	internal bool <IsPlayerInBlackList>b__0(AccountInfoBasic player) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass544_0 // TypeDefIndex: 26597
{

	// Fields
	public ulong[] removeBlacklistIds; // 0x10
	public int i; // 0x18
	public Predicate<AccountInfoBasic> <>9__0; // 0x20

	// Methods

	// RVA: 0x4ADDE48 Offset: 0x4ADDE48 VA: 0x4ADDE48
	public void .ctor() { }

	// RVA: 0x4ADDE50 Offset: 0x4ADDE50 VA: 0x4ADDE50
	internal bool <ProcessRemoveMatchBlackList>b__0(AccountInfoBasic player) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass545_0 // TypeDefIndex: 26598
{

	// Fields
	public UIModelMatch <>4__this; // 0x10
	public ulong blacklistId; // 0x18
	public uint gameMode; // 0x20
	public uint matchMode; // 0x24
	public ulong matchID; // 0x28
	public int curCount; // 0x30
	public CSAddMatchmakingBlacklistReq req; // 0x38

	// Methods

	// RVA: 0x4ADDE98 Offset: 0x4ADDE98 VA: 0x4ADDE98
	public void .ctor() { }

	// RVA: 0x4ADDEA0 Offset: 0x4ADDEA0 VA: 0x4ADDEA0
	internal void <RequestAddMatchBlackListPlayer>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass546_0 // TypeDefIndex: 26599
{

	// Fields
	public UIModelMatch <>4__this; // 0x10
	public ulong[] blacklistIds; // 0x18

	// Methods

	// RVA: 0x4ADE1A8 Offset: 0x4ADE1A8 VA: 0x4ADE1A8
	public void .ctor() { }

	// RVA: 0x4ADE1B0 Offset: 0x4ADE1B0 VA: 0x4ADE1B0
	internal void <RequestRemoveMatchBlackListPlayer>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass606_0 // TypeDefIndex: 26600
{

	// Fields
	public ulong playerId; // 0x10

	// Methods

	// RVA: 0x4ADE25C Offset: 0x4ADE25C VA: 0x4ADE25C
	public void .ctor() { }

	// RVA: 0x4ADE264 Offset: 0x4ADE264 VA: 0x4ADE264
	internal bool <GetTutorialPlayerDataByPlayerID>b__0(PlayerData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass607_0 // TypeDefIndex: 26601
{

	// Fields
	public ulong accountID; // 0x10

	// Methods

	// RVA: 0x4ADE30C Offset: 0x4ADE30C VA: 0x4ADE30C
	public void .ctor() { }

	// RVA: 0x4ADE314 Offset: 0x4ADE314 VA: 0x4ADE314
	internal bool <GetPlayerDataByAccountID>b__0(PlayerData p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass608_0 // TypeDefIndex: 26602
{

	// Fields
	public HMGPJFPFGNN playerID; // 0x10

	// Methods

	// RVA: 0x4ADE338 Offset: 0x4ADE338 VA: 0x4ADE338
	public void .ctor() { }

	// RVA: 0x4ADE340 Offset: 0x4ADE340 VA: 0x4ADE340
	internal bool <GetPlayerDataByPlayerID>b__0(PlayerData p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass609_0 // TypeDefIndex: 26603
{

	// Fields
	public string nickName; // 0x10

	// Methods

	// RVA: 0x4ADE400 Offset: 0x4ADE400 VA: 0x4ADE400
	public void .ctor() { }

	// RVA: 0x4ADE408 Offset: 0x4ADE408 VA: 0x4ADE408
	internal bool <GetPlayerDataByNickName>b__0(PlayerData p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass735_0 // TypeDefIndex: 26604
{

	// Fields
	public byte teamID; // 0x10

	// Methods

	// RVA: 0x4ADE434 Offset: 0x4ADE434 VA: 0x4ADE434
	public void .ctor() { }

	// RVA: 0x4ADE43C Offset: 0x4ADE43C VA: 0x4ADE43C
	internal bool <GetRankByTeamID>b__0(byte t) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass736_0 // TypeDefIndex: 26605
{

	// Fields
	public byte teamID; // 0x10

	// Methods

	// RVA: 0x4ADE44C Offset: 0x4ADE44C VA: 0x4ADE44C
	public void .ctor() { }

	// RVA: 0x4ADE454 Offset: 0x4ADE454 VA: 0x4ADE454
	internal bool <GetLastRankByTeamID>b__0(byte t) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass814_0 // TypeDefIndex: 26606
{

	// Fields
	public CandidateReporteeData killer; // 0x10

	// Methods

	// RVA: 0x4ADE464 Offset: 0x4ADE464 VA: 0x4ADE464
	public void .ctor() { }

	// RVA: 0x4ADE46C Offset: 0x4ADE46C VA: 0x4ADE46C
	internal bool <GetCandiateReportees>b__0(CandidateReporteeData x) { }

	// RVA: 0x4ADE49C Offset: 0x4ADE49C VA: 0x4ADE49C
	internal bool <GetCandiateReportees>b__1(CandidateReporteeData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass814_1 // TypeDefIndex: 26607
{

	// Fields
	public PlayerData damagerData; // 0x10

	// Methods

	// RVA: 0x4ADE4CC Offset: 0x4ADE4CC VA: 0x4ADE4CC
	public void .ctor() { }

	// RVA: 0x4ADE4D4 Offset: 0x4ADE4D4 VA: 0x4ADE4D4
	internal bool <GetCandiateReportees>b__2(CandidateReporteeData x) { }

	// RVA: 0x4ADE504 Offset: 0x4ADE504 VA: 0x4ADE504
	internal bool <GetCandiateReportees>b__3(CandidateReporteeData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass814_2 // TypeDefIndex: 26608
{

	// Fields
	public CandidateReporteeData teammate; // 0x10

	// Methods

	// RVA: 0x4ADE534 Offset: 0x4ADE534 VA: 0x4ADE534
	public void .ctor() { }

	// RVA: 0x4ADE53C Offset: 0x4ADE53C VA: 0x4ADE53C
	internal bool <GetCandiateReportees>b__4(CandidateReporteeData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass815_0 // TypeDefIndex: 26609
{

	// Fields
	public CandidateReporteeData killer; // 0x10

	// Methods

	// RVA: 0x4ADE56C Offset: 0x4ADE56C VA: 0x4ADE56C
	public void .ctor() { }

	// RVA: 0x4ADE574 Offset: 0x4ADE574 VA: 0x4ADE574
	internal bool <HasAnyCandidateReporteeBeforeFilter>b__0(CandidateReporteeData x) { }

	// RVA: 0x4ADE5A4 Offset: 0x4ADE5A4 VA: 0x4ADE5A4
	internal bool <HasAnyCandidateReporteeBeforeFilter>b__1(CandidateReporteeData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass815_1 // TypeDefIndex: 26610
{

	// Fields
	public PlayerData damagerData; // 0x10

	// Methods

	// RVA: 0x4ADE5D4 Offset: 0x4ADE5D4 VA: 0x4ADE5D4
	public void .ctor() { }

	// RVA: 0x4ADE5DC Offset: 0x4ADE5DC VA: 0x4ADE5DC
	internal bool <HasAnyCandidateReporteeBeforeFilter>b__2(CandidateReporteeData x) { }

	// RVA: 0x4ADE60C Offset: 0x4ADE60C VA: 0x4ADE60C
	internal bool <HasAnyCandidateReporteeBeforeFilter>b__3(CandidateReporteeData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass815_2 // TypeDefIndex: 26611
{

	// Fields
	public CandidateReporteeData teammate; // 0x10

	// Methods

	// RVA: 0x4ADE63C Offset: 0x4ADE63C VA: 0x4ADE63C
	public void .ctor() { }

	// RVA: 0x4ADE644 Offset: 0x4ADE644 VA: 0x4ADE644
	internal bool <HasAnyCandidateReporteeBeforeFilter>b__4(CandidateReporteeData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass846_0 // TypeDefIndex: 26612
{

	// Fields
	public IngameFeedbackData feedData; // 0x10

	// Methods

	// RVA: 0x4ADE674 Offset: 0x4ADE674 VA: 0x4ADE674
	public void .ctor() { }

	// RVA: 0x4ADE67C Offset: 0x4ADE67C VA: 0x4ADE67C
	internal bool <GetMatchResultBadgeInfo>b__1(IngameFeedbackData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass853_0 // TypeDefIndex: 26613
{

	// Fields
	public GameModeStatsConfigManager.ESortOrder sortOrder; // 0x10

	// Methods

	// RVA: 0x4ADE6AC Offset: 0x4ADE6AC VA: 0x4ADE6AC
	public void .ctor() { }

	// RVA: 0x4ADE6B4 Offset: 0x4ADE6B4 VA: 0x4ADE6B4
	internal int <HandleRecPersistentData>b__0(UIHudRegionLeaderboardItemController.RegionRankPlayerInfo a, UIHudRegionLeaderboardItemController.RegionRankPlayerInfo b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass854_0 // TypeDefIndex: 26614
{

	// Fields
	public GameModeStatsConfigManager.ESortOrder sortOrder; // 0x10

	// Methods

	// RVA: 0x4ADE7C8 Offset: 0x4ADE7C8 VA: 0x4ADE7C8
	public void .ctor() { }

	// RVA: 0x4ADE7D0 Offset: 0x4ADE7D0 VA: 0x4ADE7D0
	internal int <GetSortedCurMatchPlayerList>b__0(UIHudRegionLeaderboardItemController.CurMatchPlayerInfo a, UIHudRegionLeaderboardItemController.CurMatchPlayerInfo b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass910_0 // TypeDefIndex: 26615
{

	// Fields
	public UIModelMatch <>4__this; // 0x10
	public Action onFailed; // 0x18
	public bool needBlock; // 0x20

	// Methods

	// RVA: 0x4ADE83C Offset: 0x4ADE83C VA: 0x4ADE83C
	public void .ctor() { }

	// RVA: 0x4ADE844 Offset: 0x4ADE844 VA: 0x4ADE844
	internal void <RequestGotoLobbySocialArea>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass911_0 // TypeDefIndex: 26616
{

	// Fields
	public bool needBlock; // 0x10
	public UIModelMatch <>4__this; // 0x18
	public Action onFailed; // 0x20

	// Methods

	// RVA: 0x4ADE86C Offset: 0x4ADE86C VA: 0x4ADE86C
	public void .ctor() { }

	// RVA: 0x4ADE874 Offset: 0x4ADE874 VA: 0x4ADE874
	internal void <RequestGotoLobbySocialAreaInternal>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitGroupInfoNotReady_Accept>d__507 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 26617
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIModelMatch <>4__this; // 0x20
	public InviteSocialNtf inviteSocialNtf; // 0x28
	public bool isCancelReady; // 0x30
	private float <timeout>5__2; // 0x34
	private float <startTime>5__3; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4ADE93C Offset: 0x4ADE93C VA: 0x4ADE93C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4ADE968 Offset: 0x4ADE968 VA: 0x4ADE968 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4ADE96C Offset: 0x4ADE96C VA: 0x4ADE96C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4ADEBE8 Offset: 0x4ADEBE8 VA: 0x4ADEBE8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4ADEBF0 Offset: 0x4ADEBF0 VA: 0x4ADEBF0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4ADEC30 Offset: 0x4ADEC30 VA: 0x4ADEC30 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitGroupInfoNotReady_Request>d__512 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 26618
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIModelMatch <>4__this; // 0x20
	public ulong targetPlayerId; // 0x28
	public uint gameMode; // 0x30
	public bool isCancelReady; // 0x34
	private float <timeout>5__2; // 0x38
	private float <startTime>5__3; // 0x3C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4ADEC38 Offset: 0x4ADEC38 VA: 0x4ADEC38
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4ADEC64 Offset: 0x4ADEC64 VA: 0x4ADEC64 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4ADEC68 Offset: 0x4ADEC68 VA: 0x4ADEC68 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4ADEEBC Offset: 0x4ADEEBC VA: 0x4ADEEBC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4ADEEC4 Offset: 0x4ADEEC4 VA: 0x4ADEEC4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4ADEF04 Offset: 0x4ADEF04 VA: 0x4ADEF04 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitMemberNotReady>d__907 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 26619
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIModelMatch <>4__this; // 0x20
	public Action onReady; // 0x28
	public Action onFailed; // 0x30
	private float <timeout>5__2; // 0x38
	private float <startTime>5__3; // 0x3C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4ADEF0C Offset: 0x4ADEF0C VA: 0x4ADEF0C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4ADEF38 Offset: 0x4ADEF38 VA: 0x4ADEF38 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4ADEF3C Offset: 0x4ADEF3C VA: 0x4ADEF3C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4ADF108 Offset: 0x4ADF108 VA: 0x4ADF108 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4ADF110 Offset: 0x4ADF110 VA: 0x4ADF110 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4ADF150 Offset: 0x4ADF150 VA: 0x4ADF150 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
