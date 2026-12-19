// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelRankingTips : UIBaseModel, IUIModelDataChangeObserver // TypeDefIndex: 26885
{

	// Fields
	public const uint PropID_RankingTipsRefresh = 1;
	public const uint PropID_ForceDisplayActivityTipsDebug = 2;
	private uint m_IntervalTime; // 0x1C
	private uint m_DurationTime; // 0x20
	private ulong m_ChangeTime; // 0x28
	public uint m_IntervalTimeDelayCallId; // 0x30
	public uint m_DurationTimeDelayCallId; // 0x34
	public uint m_ChangeTimeDelayCallId; // 0x38
	public uint m_CSIntervalTimeDelayCallId; // 0x3C
	public uint m_CSDurationTimeDelayCallId; // 0x40
	public uint m_CSChangeTimeDelayCallId; // 0x44
	private uint m_SpecialTaskShowDelayCallId; // 0x48
	private bool m_InitCSVReady; // 0x4C
	private bool m_MapOpeningInfoReady; // 0x4D
	private bool m_BRRankReady; // 0x4E
	private bool m_CSRankReady; // 0x4F
	private bool m_FriendDataReady; // 0x50
	private bool m_BRTaskReady; // 0x51
	private bool m_CSTaskReady; // 0x52
	private bool m_BRSeasonInfoReady; // 0x53
	private bool m_CSSeasonInfoReady; // 0x54
	private bool m_CSPeakSeasonInfoReady; // 0x55
	private bool m_CSPeakSeasonNextSeasonInfoReady; // 0x56
	private bool m_BRGrandMasterPositionReady; // 0x57
	private bool m_CSGrandMasterPositionReady; // 0x58
	private bool m_ActivityDataReady; // 0x59
	public List<uint> m_BrInGameRankingTipsShowNumberList; // 0x60
	public List<uint> m_CSInGameRankingTipsShowNumberList; // 0x68
	public uint m_BrQueueMaxLength; // 0x70
	public uint m_CsQueueMaxLength; // 0x74
	public uint m_BeginTime; // 0x78
	public uint scoreCache; // 0x7C
	public uint csPointsNeededForCSPeakUnlock; // 0x80
	[CompilerGenerated]
	private uint <GoldMedalsNeededToUpgrade>k__BackingField; // 0x84
	[CompilerGenerated]
	private uint <SilverMedalsNeededToUpgrade>k__BackingField; // 0x88
	public int rankCache; // 0x8C
	public uint csrankCache; // 0x90
	private bool m_NeedChangeBr; // 0x94
	private bool m_NeedChangeCS; // 0x95
	private ulong m_BrModeLastRemainTime; // 0x98
	private ulong m_CsModeLastRemainTime; // 0xA0
	private ulong m_BrChangeCountDownBeginTime; // 0xA8
	private ulong m_CsChangeCountDownBeginTime; // 0xB0
	private bool m_GameModeIsBr; // 0xB8
	public bool IsBrSeasonToShow; // 0xB9
	public bool IsBrSpecialTaskAlreadyShowed; // 0xBA
	public bool IsCsSpecialTaskAlreadyShowed; // 0xBB
	private bool IsSpecialTaskShowOver; // 0xBC
	public bool IsLogFirstLoginShow; // 0xBD
	public bool IsLogReturnToLobbyShow; // 0xBE
	public bool IsLogLobbyNextBrMissionShow; // 0xBF
	public bool IsLogLobbyNextCsMissionShow; // 0xC0
	public bool IsLogChangeGameModeShow; // 0xC1
	public GameModelLogState LogLastShowGameState; // 0xC4
	public FriendAccountInfo m_TargetBRFriendInfo; // 0xC8
	public FriendAccountInfo m_TargetCSFriendInfo; // 0xD0
	private Dictionary<uint, List<RankingTipsLobby>> m_DictRankingTipsLobby; // 0xD8
	private Dictionary<uint, List<RankingTipsPlayAgain>> m_DictRankingTipsPlayAgain; // 0xE0
	private Queue<uint> m_BrRankingTispTypeQueue; // 0xE8
	private Dictionary<uint, List<uint>> m_FrequencyLobbyLimitDict; // 0xF0
	public RankingTaskInfo m_BrCacheTask; // 0xF8
	public CSRankingTaskInfo m_CsCacheTask; // 0x100
	public FriendAccountInfo m_FriendCacheInfo; // 0x108
	private RankingTipsLobby m_CurrentShowBRTipsLobbyData; // 0x110
	private RankingTipsLobby m_CurrentShowCSTipsLobbyData; // 0x118
	public bool m_CurrentModeIsBr; // 0x120
	private RankingTipsPlayAgain m_CurrentShowInGameData; // 0x128
	private Queue<uint> m_BrRankingTipsShowIndexQueue; // 0x130
	private Queue<uint> m_CsRankingTipsShowIndexQueue; // 0x138
	private UIModelMapOpeningInfo m_UIModelMapOpeningInfo; // 0x140
	private UIModelCSLadderMatch m_UIModelCSLadderMatch; // 0x148
	private UIModelLadderMatch m_UIModelLadderMatch; // 0x150
	private UIModelFriends m_UIModelFriends; // 0x158
	private UIModelCSPeakTournamentLadderMatch m_UIModelCSPeakTournament; // 0x160
	private bool m_IsGameAssistBubbleOpen; // 0x168
	private ulong m_GameAssistantBubbleShowTimestamp; // 0x170
	private bool m_WasGameAssistBubbleForcedHidden; // 0x178
	private List<ClientActivityTipsDesc> m_ClientActivityTipsList; // 0x180
	private bool m_InGameActivityTaskTcpReceived; // 0x188
	private const string PREFS_CACHED_GENERAL_START_ACTIVITY_ID = "RankingTips_CachedGeneralStartActivityId";
	private const string PREFS_CACHED_GENERAL_START_EXPIRE_TIME = "RankingTips_CachedGeneralStartExpireTime";
	private const string PREFS_CACHED_LAST_ACTIVITY_WILL_LAST_TIMESTAMP = "RankingTips_CachedNext4AMShowTimestamp";
	private const string PREFS_CACHED_LAST_SHOW_ACTIVITYID = "RankingTips_CachedLastShowActivityId";
	private const string PREFS_CACHED_GAME_VERSION = "RankingTips_CachedGameVersion";
	private RankingTipsActivityData m_CurrentActivityTaskData; // 0x190
	private bool m_ForceDisplayActivityTipsDebug; // 0x198
	private ActivityTipsNtf m_ForcedActivityTipsDataDebug; // 0x1A0
	private bool m_IsPetPanelOpen; // 0x1A8
	private bool m_IsGameAssistWndOpen; // 0x1A9

	// Properties
	public uint GoldMedalsNeededToUpgrade { get; set; }
	public uint SilverMedalsNeededToUpgrade { get; set; }
	public RankingTipsLobby CurrentShowBRTipsLobbyData { get; }
	public RankingTipsLobby CurrentShowCSTipsLobbyData { get; }
	public bool CurrentModeIsBr { get; }
	public RankingTipsPlayAgain CurrentShowInGameData { get; }
	public uint IntervalTime { get; }
	public uint DurationTime { get; }
	public RankingTipsActivityData CurrentActivityTaskData { get; }
	public bool IsGameAssistBubbleOpen { get; set; }
	public bool IsPetPanelOpen { get; set; }
	public bool IsGameAssistWndOpen { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4C1B904 Offset: 0x4C1B904 VA: 0x4C1B904
	public uint get_GoldMedalsNeededToUpgrade() { }

	[CompilerGenerated]
	// RVA: 0x4C1B90C Offset: 0x4C1B90C VA: 0x4C1B90C
	private void set_GoldMedalsNeededToUpgrade(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4C1B914 Offset: 0x4C1B914 VA: 0x4C1B914
	public uint get_SilverMedalsNeededToUpgrade() { }

	[CompilerGenerated]
	// RVA: 0x4C1B91C Offset: 0x4C1B91C VA: 0x4C1B91C
	private void set_SilverMedalsNeededToUpgrade(uint value) { }

	// RVA: 0x4C1B924 Offset: 0x4C1B924 VA: 0x4C1B924
	public RankingTipsLobby get_CurrentShowBRTipsLobbyData() { }

	// RVA: 0x4C1B984 Offset: 0x4C1B984 VA: 0x4C1B984
	public RankingTipsLobby get_CurrentShowCSTipsLobbyData() { }

	// RVA: 0x4C1B9E4 Offset: 0x4C1B9E4 VA: 0x4C1B9E4
	public bool get_CurrentModeIsBr() { }

	// RVA: 0x4C1BAD8 Offset: 0x4C1BAD8 VA: 0x4C1BAD8
	public RankingTipsPlayAgain get_CurrentShowInGameData() { }

	// RVA: 0x4C1BB38 Offset: 0x4C1BB38 VA: 0x4C1BB38
	public uint get_IntervalTime() { }

	// RVA: 0x4C1BB98 Offset: 0x4C1BB98 VA: 0x4C1BB98
	public uint get_DurationTime() { }

	// RVA: 0x4C1BBF8 Offset: 0x4C1BBF8 VA: 0x4C1BBF8
	public RankingTipsActivityData get_CurrentActivityTaskData() { }

	// RVA: 0x4C1BC58 Offset: 0x4C1BC58 VA: 0x4C1BC58
	public void set_IsGameAssistBubbleOpen(bool value) { }

	// RVA: 0x4C1BCC0 Offset: 0x4C1BCC0 VA: 0x4C1BCC0
	public bool get_IsGameAssistBubbleOpen() { }

	// RVA: 0x4C1BD20 Offset: 0x4C1BD20 VA: 0x4C1BD20
	public void RecordGameAssistantBubbleShowTime() { }

	// RVA: 0x4C1BDC4 Offset: 0x4C1BDC4 VA: 0x4C1BDC4
	public void MarkGameAssistBubbleForcedHidden() { }

	// RVA: 0x4C1BE28 Offset: 0x4C1BE28 VA: 0x4C1BE28
	public bool ShouldRestoreGameAssistBubble() { }

	// RVA: 0x4C1BEAC Offset: 0x4C1BEAC VA: 0x4C1BEAC
	public void ClearGameAssistBubbleRestoreFlag() { }

	// RVA: 0x4C1BF0C Offset: 0x4C1BF0C VA: 0x4C1BF0C
	public void set_IsPetPanelOpen(bool value) { }

	// RVA: 0x4C1BF74 Offset: 0x4C1BF74 VA: 0x4C1BF74
	public bool get_IsPetPanelOpen() { }

	// RVA: 0x4C1BFD4 Offset: 0x4C1BFD4 VA: 0x4C1BFD4
	public void set_IsGameAssistWndOpen(bool value) { }

	// RVA: 0x4C1C03C Offset: 0x4C1C03C VA: 0x4C1C03C
	public bool get_IsGameAssistWndOpen() { }

	// RVA: 0x4C1C09C Offset: 0x4C1C09C VA: 0x4C1C09C Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4C1C0FC Offset: 0x4C1C0FC VA: 0x4C1C0FC Slot: 4
	public override void Init() { }

	// RVA: 0x4C1C4D4 Offset: 0x4C1C4D4 VA: 0x4C1C4D4 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4C1C8D8 Offset: 0x4C1C8D8 VA: 0x4C1C8D8 Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x4C1C9D4 Offset: 0x4C1C9D4 VA: 0x4C1C9D4 Slot: 14
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4C1CB84 Offset: 0x4C1CB84 VA: 0x4C1CB84 Slot: 15
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4C1CC40 Offset: 0x4C1CC40 VA: 0x4C1CC40
	private void InitCSVData(uint ruleId, uint groupId) { }

	// RVA: 0x4C1BA44 Offset: 0x4C1BA44 VA: 0x4C1BA44
	private bool CheckGameMode() { }

	// RVA: 0x4C1E0F8 Offset: 0x4C1E0F8 VA: 0x4C1E0F8
	private bool CheckIsFrequency(uint TipsId) { }

	// RVA: 0x4C1E208 Offset: 0x4C1E208 VA: 0x4C1E208
	public void AddFrequency(uint TipsId) { }

	// RVA: 0x4C1E320 Offset: 0x4C1E320 VA: 0x4C1E320
	private TipsShowState CheckNewBie() { }

	// RVA: 0x4C1E550 Offset: 0x4C1E550 VA: 0x4C1E550
	private TipsShowState CheckGacha() { }

	// RVA: 0x4C1E850 Offset: 0x4C1E850 VA: 0x4C1E850
	private bool CheckNewBieForNoFrequency() { }

	// RVA: 0x4C1E970 Offset: 0x4C1E970 VA: 0x4C1E970
	private TipsShowState CheckSeason() { }

	// RVA: 0x4C1EC94 Offset: 0x4C1EC94 VA: 0x4C1EC94
	private TipsShowState CheckCSPeakSeasonEnd() { }

	// RVA: 0x4C1EF3C Offset: 0x4C1EF3C VA: 0x4C1EF3C
	private TipsShowState CheckCSPeakSeasonStart() { }

	// RVA: 0x4C1F1F8 Offset: 0x4C1F1F8 VA: 0x4C1F1F8
	private TipsShowState CheckDailyTask() { }

	// RVA: 0x4C1F8AC Offset: 0x4C1F8AC VA: 0x4C1F8AC
	private TipsShowState CheckSpecialTask() { }

	// RVA: 0x4C1FE40 Offset: 0x4C1FE40 VA: 0x4C1FE40
	private TipsShowState CheckRank() { }

	// RVA: 0x4C20410 Offset: 0x4C20410 VA: 0x4C20410
	private TipsShowState CheckFriendRank() { }

	// RVA: 0x4C20D18 Offset: 0x4C20D18 VA: 0x4C20D18
	private TipsShowState CheckCSRankCSPeakUnlock() { }

	// RVA: 0x4C21040 Offset: 0x4C21040 VA: 0x4C21040
	private TipsShowState CheckBRMissionUpdated() { }

	// RVA: 0x4C2137C Offset: 0x4C2137C VA: 0x4C2137C
	private TipsShowState CheckMedalRankUp(RankingTipsType tipsType, bool isGold) { }

	// RVA: 0x4C21694 Offset: 0x4C21694 VA: 0x4C21694
	private TipsShowState GetCurrentShowData(uint type) { }

	// RVA: 0x4C21BA0 Offset: 0x4C21BA0 VA: 0x4C21BA0
	public bool GetLobbyShowData() { }

	// RVA: 0x4C21EF4 Offset: 0x4C21EF4 VA: 0x4C21EF4
	private bool CheckIsNewSpecialTaskFromGame(bool isBr) { }

	// RVA: 0x4C22444 Offset: 0x4C22444 VA: 0x4C22444
	public void SetCurrentSeasonInfoReady(bool isBr) { }

	// RVA: 0x4C22510 Offset: 0x4C22510 VA: 0x4C22510
	public void SetTaskReady(bool isBr) { }

	// RVA: 0x4C225DC Offset: 0x4C225DC VA: 0x4C225DC
	public void SetMapOpenInfoReady() { }

	// RVA: 0x4C22688 Offset: 0x4C22688 VA: 0x4C22688
	public void SetFriendReady() { }

	// RVA: 0x4C22734 Offset: 0x4C22734 VA: 0x4C22734
	public void SetCSPeakSeasonInfoReady() { }

	// RVA: 0x4C227E0 Offset: 0x4C227E0 VA: 0x4C227E0
	public void SetCSPeakSeasonNextSeasonInfoReady() { }

	// RVA: 0x4C22894 Offset: 0x4C22894 VA: 0x4C22894
	public RankingTipsLobby GetDebugData(uint id) { }

	// RVA: 0x4C229B0 Offset: 0x4C229B0 VA: 0x4C229B0
	public void SetActivityDataReady() { }

	// RVA: 0x4C22A5C Offset: 0x4C22A5C VA: 0x4C22A5C
	public void NotifyActivityTipsDebug(ActivityTipsNtf ntf) { }

	// RVA: 0x4C23260 Offset: 0x4C23260 VA: 0x4C23260
	public void ClearForceDisplayActivityTipsDebug() { }

	// RVA: 0x4C23348 Offset: 0x4C23348 VA: 0x4C23348
	public void ProcessActivityTipsDesc(List<ActivityTipsDesc> activityTipsDescList) { }

	// RVA: 0x4C23844 Offset: 0x4C23844 VA: 0x4C23844
	public void ResetInGameActivityTaskState() { }

	// RVA: 0x4C2389C Offset: 0x4C2389C VA: 0x4C2389C
	public void CacheActivityUpdates(List<ActivityUpdateInfo> updateInfos) { }

	// RVA: 0x4C2393C Offset: 0x4C2393C VA: 0x4C2393C
	private List<uint> GetCachedGeneralStartActivityIds() { }

	// RVA: 0x4C23BDC Offset: 0x4C23BDC VA: 0x4C23BDC
	private uint GetMostRecentCachedActivityId() { }

	// RVA: 0x4C23C90 Offset: 0x4C23C90 VA: 0x4C23C90
	private bool IsActivityIdInCachedList(uint activityId) { }

	// RVA: 0x4C23D7C Offset: 0x4C23D7C VA: 0x4C23D7C
	private ulong GetCachedGeneralStartExpireTime() { }

	// RVA: 0x4C23E98 Offset: 0x4C23E98 VA: 0x4C23E98
	private void SetCachedGeneralStartActivity(uint activityId, ulong expireTime) { }

	// RVA: 0x4C24044 Offset: 0x4C24044 VA: 0x4C24044
	private void ClearCachedGeneralStartActivity() { }

	// RVA: 0x4C1C2FC Offset: 0x4C1C2FC VA: 0x4C1C2FC
	private void CheckAndClearCacheOnVersionChange() { }

	// RVA: 0x4C22FB8 Offset: 0x4C22FB8 VA: 0x4C22FB8
	private ClientActivityTipsDesc GetActivityTipsConfigGroup(uint activityId) { }

	// RVA: 0x4C2411C Offset: 0x4C2411C VA: 0x4C2411C
	public RankingTipsActivityData GetActivityTaskData(bool isQuickMatch = false) { }

	// RVA: 0x4C230AC Offset: 0x4C230AC VA: 0x4C230AC
	private RankingTipsActivityData ConstructActivityData(ClientActivityDesc activityDesc, uint progressData, ActivityTipsDesc tipsDesc, ActivityTipsShowType showType) { }

	// RVA: 0x4C21808 Offset: 0x4C21808 VA: 0x4C21808
	private TipsShowState CheckActivityTask() { }

	// RVA: 0x4C245E8 Offset: 0x4C245E8 VA: 0x4C245E8
	public bool GetIngameShowActivityTask() { }

	// RVA: 0x4C2484C Offset: 0x4C2484C VA: 0x4C2484C
	public bool ShouldShowBRInGameRankingTips() { }

	// RVA: 0x4C24B10 Offset: 0x4C24B10 VA: 0x4C24B10
	public bool ShouldShowCSInGameRankingTips() { }

	// RVA: 0x4C24AA4 Offset: 0x4C24AA4 VA: 0x4C24AA4
	private bool CanTipsShowInNonRankingMode(uint tipsType) { }

	// RVA: 0x4C24D68 Offset: 0x4C24D68 VA: 0x4C24D68
	public bool GetInGameShowData(int rank, uint rankScore, bool isSpecialTask, bool isBrGame = true, bool isCSWinOrBRAddScore = true) { }

	// RVA: 0x4C2503C Offset: 0x4C2503C VA: 0x4C2503C
	public bool GetInGameShowSwitch(uint type, bool isBr, int rank, uint rankScore, bool hasSpeical, bool isCSWinOrBRAddScore = true) { }

	// RVA: 0x4C2638C Offset: 0x4C2638C VA: 0x4C2638C
	public bool GetIngameShowMedalRankUp(RankingTipsType tipsType, bool isGold, bool isBr, int rank) { }

	// RVA: 0x4C2559C Offset: 0x4C2559C VA: 0x4C2559C
	public bool GetIngameShowRankData(bool isBr, int rank, uint RankScore) { }

	// RVA: 0x4C25A18 Offset: 0x4C25A18 VA: 0x4C25A18
	public bool GetIngameShowFriendRankData(bool isBr, int rank, uint RankScore) { }

	// RVA: 0x4C26274 Offset: 0x4C26274 VA: 0x4C26274
	public bool GetIngameShowSpeicalTask() { }

	// RVA: 0x4C25308 Offset: 0x4C25308 VA: 0x4C25308
	public bool GetIngameShowPeakSeasonUnlock(uint rankScore) { }

	// RVA: 0x4C22034 Offset: 0x4C22034 VA: 0x4C22034
	private void TimeMangerChange(bool isBr) { }

	// RVA: 0x4C26848 Offset: 0x4C26848 VA: 0x4C26848
	public void TimeManagerAllPause() { }

	// RVA: 0x4C26754 Offset: 0x4C26754 VA: 0x4C26754
	private void TimeManagerBrPause() { }

	// RVA: 0x4C26660 Offset: 0x4C26660 VA: 0x4C26660
	private void TimeManagerCsPause() { }

	// RVA: 0x4C22304 Offset: 0x4C22304 VA: 0x4C22304
	private void TimeManagerSpecialTask() { }

	[IDTag(0)]
	// RVA: 0x4C26948 Offset: 0x4C26948 VA: 0x4C26948
	public void RecordMedalNeededToUpgrade(MatchIncome income) { }

	[IDTag(1)]
	// RVA: 0x4C269B4 Offset: 0x4C269B4 VA: 0x4C269B4
	public void RecordMedalNeededToUpgrade(MatchStatsBrief incomeBrief) { }

	// RVA: 0x4C26A1C Offset: 0x4C26A1C VA: 0x4C26A1C
	public void ProcessABTestData(RankingTipsABTestDesc data) { }

	// RVA: 0x4C26A90 Offset: 0x4C26A90 VA: 0x4C26A90
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4C26D00 Offset: 0x4C26D00 VA: 0x4C26D00
	private void <TimeMangerChange>b__183_0() { }

	[CompilerGenerated]
	// RVA: 0x4C26D14 Offset: 0x4C26D14 VA: 0x4C26D14
	private void <TimeMangerChange>b__183_1() { }

	[CompilerGenerated]
	// RVA: 0x4C26D28 Offset: 0x4C26D28 VA: 0x4C26D28
	private void <TimeManagerSpecialTask>b__187_0() { }

	// RVA: 0x4C26D38 Offset: 0x4C26D38 VA: 0x4C26D38
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4C26D40 Offset: 0x4C26D40 VA: 0x4C26D40
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x4C26D48 Offset: 0x4C26D48 VA: 0x4C26D48
	public void <>iFixBaseProxy_OnCleanup() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26884
{

	// Fields
	public static readonly UIModelRankingTips.<>c <>9; // 0x0
	public static Comparison<RankingTipsLobby> <>9__128_0; // 0x8
	public static Comparison<RankingTipsLobby> <>9__128_1; // 0x10
	public static Comparison<RankingTipsPlayAgain> <>9__128_2; // 0x18
	public static Comparison<RankingTipsPlayAgain> <>9__128_3; // 0x20
	public static Comparison<ClientActivityTipsDesc> <>9__158_0; // 0x28

	// Methods

	// RVA: 0x4C26D50 Offset: 0x4C26D50 VA: 0x4C26D50
	private static void .cctor() { }

	// RVA: 0x4C26DB4 Offset: 0x4C26DB4 VA: 0x4C26DB4
	public void .ctor() { }

	// RVA: 0x4C26DBC Offset: 0x4C26DBC VA: 0x4C26DBC
	internal int <InitCSVData>b__128_0(RankingTipsLobby a, RankingTipsLobby b) { }

	// RVA: 0x4C26DE4 Offset: 0x4C26DE4 VA: 0x4C26DE4
	internal int <InitCSVData>b__128_1(RankingTipsLobby a, RankingTipsLobby b) { }

	// RVA: 0x4C26E0C Offset: 0x4C26E0C VA: 0x4C26E0C
	internal int <InitCSVData>b__128_2(RankingTipsPlayAgain a, RankingTipsPlayAgain b) { }

	// RVA: 0x4C26E34 Offset: 0x4C26E34 VA: 0x4C26E34
	internal int <InitCSVData>b__128_3(RankingTipsPlayAgain a, RankingTipsPlayAgain b) { }

	// RVA: 0x4C26E5C Offset: 0x4C26E5C VA: 0x4C26E5C
	internal int <ProcessActivityTipsDesc>b__158_0(ClientActivityTipsDesc a, ClientActivityTipsDesc b) { }
}
