// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelNewPlayerV3 : UIBaseModel, IUIModelDataChangeObserver // TypeDefIndex: 24950
{

	// Fields
	public static uint GROW_PATH_MAX_LEVEL; // 0x0
	public const uint PropID_GetTeamUpBufDesc = 1;
	public const uint PropID_FreshInfo = 2;
	public const uint PropID_ActivityUpdate = 4;
	public const uint PropID_GetSignReward = 8;
	public const uint PropID_TaskRewardsClaimInMatchResult = 16;
	public const uint PropID_ShowBubble = 32;
	public const uint PropID_LevelRewards = 64;
	public const uint PropID_GetExploreDescAndInfo = 128;
	public const uint PropID_ExploreInfoUpdate = 256;
	public const uint PropID_NewPlayerReady = 512;
	public const uint PropID_LimitTaskSettingReady = 1024;
	public const uint PropID_LimitTaskChanged = 2048;
	public const uint PropID_NewPlayerGoal = 4096;
	private WaitingResponseHandler m_WaitingHandlerResponse; // 0x20
	private readonly List<MatchResultTaskInfo> m_NPMatchResultTaskFinishedInfoList; // 0x28
	private readonly List<MatchResultTaskInfo> m_NPMatchResultTaskReceivedInfoList; // 0x30
	private List<TeamUpBonusDesc> m_TeamUpBufDesc; // 0x38
	private readonly Dictionary<uint, ActivityInfo> m_DictIDToActivityInfo; // 0x40
	private readonly Dictionary<uint, FreshRewardItem> m_DictDayToFreshAwardItem; // 0x48
	private List<NewPlayerSurveyEntranceDesc> m_SurveyEntranceDescList; // 0x50
	private BaseItemInfo[] m_SignRewardsInfoList; // 0x58
	private readonly Dictionary<uint, NewPlayerGrowPathData> m_DicLevelToGrowPathData; // 0x60
	private readonly Dictionary<uint, LevelRewardsDesc> m_DictLevelToLevelRewradsDesc; // 0x68
	private CSGetAccountFreshInfoRes m_FreshInfo; // 0x70
	private bool m_IsNewPlayerGoalEnabled; // 0x78
	private readonly Dictionary<uint, NewPlayerGoalInfo> m_DicIdToNewPlayerGoalInfo; // 0x80
	private readonly List<NewPlayerGoalInfo> m_NewPlayerGoalList; // 0x88
	private Dictionary<uint, NewbieExploreSectionDesc> m_DicSectionIDToNewPlayerExploreSectionDesc; // 0x90
	private Dictionary<uint, NewbieExploreTaskDesc> m_DicTaskIDToNewPlayerExploreTaskDesc; // 0x98
	private Dictionary<uint, ActivityInfo> m_DicSectionIDToNewPlayerExploreSectionInfo; // 0xA0
	private Dictionary<uint, ActivityInfo> m_DicTaskIDToNewPlayerExploreTaskInfo; // 0xA8
	private List<uint> m_NewPlayerExploreSectionIDList; // 0xB0
	private bool m_HasFreshInfo; // 0xB8
	private bool m_IsNewPlayer; // 0xB9
	private bool m_IsNewPlayerEnd; // 0xBA
	private bool m_IsInventoryBagpackReady; // 0xBB
	private bool m_HasSetAchievementEntrancePoint; // 0xBC
	private uint m_LimitLevel; // 0xC0
	private uint m_LimitDay; // 0xC4
	private uint m_StoreLevel; // 0xC8
	private int m_TotalAwardsNum; // 0xCC
	private int m_HasAwardsToClaimMinDay; // 0xD0
	private int m_HasOnlyOneNormalTaskToFinishBigRewardDay; // 0xD4
	private int m_HasSignRewardsOrDailyBigRewardsToClaim; // 0xD8
	private bool m_FreshGachaStart; // 0xDC
	private readonly HashSet<uint> m_UnlockAnimPlayLevelSet; // 0xE0
	public string SECONDEDAY_GUIDE_PLAYERPREFS; // 0xE8
	public string PLAYERPREFS_UNLOCKANIMPALY_LEVEL; // 0xF0
	public string PLAYERPREFS_SURFVEY_VFX; // 0xF8
	public string PLAYERPREFS_CS_PLAYTIMES; // 0x100
	private uint m_ReadyFlag; // 0x108
	private const uint ALL_STEP_READY = 1090;
	private CSGetFreshDescRes m_FreshDescData; // 0x110
	private CSGetNewbiePushDescRes m_NewbiePushDescData; // 0x118
	private Dictionary<uint, LimitTaskAwardInfo> m_DicLimitTaskIdToLimitAward; // 0x120
	private NewPlayerLimitedTaskMainDesc m_ValidLimitTaskMainDesc; // 0x128

	// Properties
	private uint ReadyFlag { get; set; }
	public bool IsReady { get; }
	public uint UnLockDay { get; }
	public ulong ExpireTimeStamp { get; }
	public int TotalDays { get; }
	public bool[] GuideRewardClaimed { get; }
	public bool IsNewPlayerGoalEnabled { get; }
	public bool HasNewPlayerGoalInfo { get; }
	public bool HasFreshInfo { get; }
	public bool IsNewPlayer { get; }
	public bool IsNewPlayerEnd { get; }
	private string OnceIsNewPlayer { get; }
	public static string DailySignPlayerPrefs { get; }
	public List<MatchResultTaskInfo> NPMatchResultTaskFinishedInfoList { get; }
	public List<MatchResultTaskInfo> NPMatchResultTaskReceivedInfoList { get; }
	public bool NeedLobbyV2Guide { get; }
	public bool IsInventoryBagPackReady { get; set; }
	public bool IsExploreDescReady { get; }
	public bool IsExploreInfoReady { get; }
	public bool FreshGachaStart { get; }
	public NewPlayerLimitedTaskMainDesc CurrentLimitTaskMainDesc { get; }

	// Methods

	// RVA: 0x455BEF0 Offset: 0x455BEF0 VA: 0x455BEF0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x455BF50 Offset: 0x455BF50 VA: 0x455BF50 Slot: 4
	public override void Init() { }

	// RVA: 0x455BFB4 Offset: 0x455BFB4 VA: 0x455BFB4 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x455C248 Offset: 0x455C248 VA: 0x455C248 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x455C5D4 Offset: 0x455C5D4 VA: 0x455C5D4 Slot: 14
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x455C924 Offset: 0x455C924 VA: 0x455C924 Slot: 15
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x455C9B0 Offset: 0x455C9B0 VA: 0x455C9B0
	private uint get_ReadyFlag() { }

	// RVA: 0x455CA10 Offset: 0x455CA10 VA: 0x455CA10
	private void set_ReadyFlag(uint value) { }

	// RVA: 0x455CBA0 Offset: 0x455CBA0 VA: 0x455CBA0
	public bool get_IsReady() { }

	// RVA: 0x455CC08 Offset: 0x455CC08 VA: 0x455CC08
	public uint get_UnLockDay() { }

	// RVA: 0x455CC78 Offset: 0x455CC78 VA: 0x455CC78
	public ulong get_ExpireTimeStamp() { }

	// RVA: 0x455CCF0 Offset: 0x455CCF0 VA: 0x455CCF0
	public int get_TotalDays() { }

	// RVA: 0x455CD88 Offset: 0x455CD88 VA: 0x455CD88
	public bool[] get_GuideRewardClaimed() { }

	// RVA: 0x455CE00 Offset: 0x455CE00 VA: 0x455CE00
	public bool get_IsNewPlayerGoalEnabled() { }

	// RVA: 0x455CE58 Offset: 0x455CE58 VA: 0x455CE58
	public bool get_HasNewPlayerGoalInfo() { }

	// RVA: 0x455CEE8 Offset: 0x455CEE8 VA: 0x455CEE8
	public bool get_HasFreshInfo() { }

	// RVA: 0x455BA3C Offset: 0x455BA3C VA: 0x455BA3C
	public bool get_IsNewPlayer() { }

	// RVA: 0x455CF40 Offset: 0x455CF40 VA: 0x455CF40
	public bool get_IsNewPlayerEnd() { }

	// RVA: 0x455CFA0 Offset: 0x455CFA0 VA: 0x455CFA0
	private string get_OnceIsNewPlayer() { }

	// RVA: 0x455D06C Offset: 0x455D06C VA: 0x455D06C
	public static string get_DailySignPlayerPrefs() { }

	// RVA: 0x455D12C Offset: 0x455D12C VA: 0x455D12C
	public List<MatchResultTaskInfo> get_NPMatchResultTaskFinishedInfoList() { }

	// RVA: 0x455D184 Offset: 0x455D184 VA: 0x455D184
	public List<MatchResultTaskInfo> get_NPMatchResultTaskReceivedInfoList() { }

	// RVA: 0x455D1DC Offset: 0x455D1DC VA: 0x455D1DC
	public bool get_NeedLobbyV2Guide() { }

	// RVA: 0x455D318 Offset: 0x455D318 VA: 0x455D318
	public bool get_IsInventoryBagPackReady() { }

	// RVA: 0x455D378 Offset: 0x455D378 VA: 0x455D378
	public void set_IsInventoryBagPackReady(bool value) { }

	// RVA: 0x455D3D8 Offset: 0x455D3D8 VA: 0x455D3D8
	public bool get_IsExploreDescReady() { }

	// RVA: 0x455D4A8 Offset: 0x455D4A8 VA: 0x455D4A8
	public bool get_IsExploreInfoReady() { }

	// RVA: 0x455D564 Offset: 0x455D564 VA: 0x455D564
	public bool get_FreshGachaStart() { }

	// RVA: 0x455D5BC Offset: 0x455D5BC VA: 0x455D5BC
	public NewPlayerLimitedTaskMainDesc get_CurrentLimitTaskMainDesc() { }

	// RVA: 0x455D61C Offset: 0x455D61C VA: 0x455D61C
	private AwardDesc GetNewPlayerDisplayLevelReward(uint level) { }

	// RVA: 0x455D7C0 Offset: 0x455D7C0 VA: 0x455D7C0
	private void SetSignRewardsTipsData(FreshRewardItem freshRewardItem, ref int signNeedToClaimCount) { }

	// RVA: 0x455D848 Offset: 0x455D848 VA: 0x455D848
	private void SetDailyBigRewardTipsData(FreshRewardItem freshRewardItem, ref int missionNeedToFinishCount, ref int missionNeedToClaimCount, ref int bigRewardMissionNeedToClaimCount) { }

	// RVA: 0x455D980 Offset: 0x455D980 VA: 0x455D980
	private void SetNormalMissionRewardsTipsData(FreshRewardItem freshRewardItem, ref int missionNeedToFinishCount, ref int missionNeedToClaimCount, ref int normalMissionNeedToFinishCount, out int normalMissionCnt) { }

	// RVA: 0x455DB14 Offset: 0x455DB14 VA: 0x455DB14
	private NewPlayerLimitedTaskMainDesc FindValidLimitedTaskMainDesc() { }

	// RVA: 0x455DC8C Offset: 0x455DC8C VA: 0x455DC8C
	public void ProcessActivityInfoDict(CSGetAccountFreshInfoRes freshInfo) { }

	// RVA: 0x455DE90 Offset: 0x455DE90 VA: 0x455DE90
	public void ProcessFreshAwardDict(CSGetAccountFreshInfoRes freshInfo) { }

	// RVA: 0x455E094 Offset: 0x455E094 VA: 0x455E094
	public void ProcessNewPlayerTag(CSGetAccountFreshInfoRes freshInfo) { }

	// RVA: 0x455E1C0 Offset: 0x455E1C0 VA: 0x455E1C0
	public void ProcessNewPlayerGoal(CSGetNewPlayerGoalRes goalRes) { }

	// RVA: 0x455E4C8 Offset: 0x455E4C8 VA: 0x455E4C8
	public NewPlayerGoalInfo GetFirstUnfinishedNewPlayerGoal() { }

	// RVA: 0x455E5B4 Offset: 0x455E5B4 VA: 0x455E5B4
	public void ProcessSignRewrads() { }

	// RVA: 0x455E958 Offset: 0x455E958 VA: 0x455E958
	public uint GetNewPlayerLimitDays() { }

	// RVA: 0x455EAEC Offset: 0x455EAEC VA: 0x455EAEC
	public uint GetNewPlayerStoreLevel() { }

	// RVA: 0x455EC80 Offset: 0x455EC80 VA: 0x455EC80
	public uint GetNewPlayerLevelUpperLimit() { }

	// RVA: 0x455EE14 Offset: 0x455EE14 VA: 0x455EE14
	public uint GetNewPlayerDays() { }

	// RVA: 0x455EFB8 Offset: 0x455EFB8 VA: 0x455EFB8
	public uint GetNewBieOfferDays() { }

	// RVA: 0x455F154 Offset: 0x455F154 VA: 0x455F154
	public ulong GetNewbieOfferExpireTime() { }

	// RVA: 0x455F260 Offset: 0x455F260 VA: 0x455F260
	public bool IsPlayerLevelMeetLimit() { }

	// RVA: 0x455F324 Offset: 0x455F324 VA: 0x455F324
	public bool HasTeamBufDesc() { }

	// RVA: 0x455F3BC Offset: 0x455F3BC VA: 0x455F3BC
	public uint GetTeamUpTokenIdByType(uint type) { }

	// RVA: 0x455F6FC Offset: 0x455F6FC VA: 0x455F6FC
	public void GetTeamUpBuffFactorValue(out uint value, out uint nextValue) { }

	// RVA: 0x455F84C Offset: 0x455F84C VA: 0x455F84C
	public ActivityInfo GetActivityInfoById(uint activityId) { }

	// RVA: 0x455F908 Offset: 0x455F908 VA: 0x455F908
	public FreshRewardItem GetAttendanceRewardData(uint day) { }

	// RVA: 0x455F9C4 Offset: 0x455F9C4 VA: 0x455F9C4
	public bool IsSubMission(uint id) { }

	// RVA: 0x455FB40 Offset: 0x455FB40 VA: 0x455FB40
	public bool IsAwardedAllSevenDays() { }

	// RVA: 0x455FF04 Offset: 0x455FF04 VA: 0x455FF04
	public int GetDefaultSelectIndex() { }

	// RVA: 0x455FFD8 Offset: 0x455FFD8 VA: 0x455FFD8
	public void RefreshRedTips() { }

	// RVA: 0x45604FC Offset: 0x45604FC VA: 0x45604FC
	private void RefreshGrowPathRedTips() { }

	// RVA: 0x45605DC Offset: 0x45605DC VA: 0x45605DC
	public bool HasAwardsToClaim() { }

	// RVA: 0x456063C Offset: 0x456063C VA: 0x456063C
	public int GetNormalMissionHasFinishedCount(int day) { }

	// RVA: 0x45607D0 Offset: 0x45607D0 VA: 0x45607D0
	public bool HasOnlyOneNormalTaskToFinishBigReward() { }

	// RVA: 0x4560830 Offset: 0x4560830 VA: 0x4560830
	public bool HasSignRewardsOrDailyBigRewardsToClaim() { }

	// RVA: 0x4560898 Offset: 0x4560898 VA: 0x4560898
	public string[] GetAllTabName() { }

	// RVA: 0x455E7E0 Offset: 0x455E7E0 VA: 0x455E7E0
	public BaseItemInfo GetSignRewardItemByIndex(int index) { }

	// RVA: 0x4560A60 Offset: 0x4560A60 VA: 0x4560A60
	public BaseItemInfo GetDailyBigRewardItemByIndex(int index) { }

	// RVA: 0x4560C1C Offset: 0x4560C1C VA: 0x4560C1C
	public void SetNewPlayerEnd(bool isEnd) { }

	// RVA: 0x4560C8C Offset: 0x4560C8C VA: 0x4560C8C
	public bool IsNewPlayerEntranceOpen() { }

	// RVA: 0x4560D90 Offset: 0x4560D90 VA: 0x4560D90
	public bool IsNewPlayerEntranceOpenLoginIn() { }

	// RVA: 0x4560EC8 Offset: 0x4560EC8 VA: 0x4560EC8
	public bool IsNewBieOfferLoginIn() { }

	// RVA: 0x4560FD0 Offset: 0x4560FD0 VA: 0x4560FD0
	public List<NewPlayerGrowPathData> GetNewPLayerGrowPathDatas() { }

	// RVA: 0x456107C Offset: 0x456107C VA: 0x456107C
	public bool IsNewPlayerGrowPathDataReady() { }

	// RVA: 0x4561118 Offset: 0x4561118 VA: 0x4561118
	public int GetGrowPathIndex(uint level) { }

	// RVA: 0x4561268 Offset: 0x4561268 VA: 0x4561268
	public bool IsShowTipInLobbyStartGameTop() { }

	// RVA: 0x4561464 Offset: 0x4561464 VA: 0x4561464
	public AwardDesc GetNextLevelItemInfo() { }

	// RVA: 0x456151C Offset: 0x456151C VA: 0x456151C
	public bool IsShowGrowPathTip() { }

	// RVA: 0x45615D0 Offset: 0x45615D0 VA: 0x45615D0
	public void SetGrowPathTipPlayerPrefs() { }

	// RVA: 0x45616A8 Offset: 0x45616A8 VA: 0x45616A8
	public void RefreshNewBieOfferRemind() { }

	// RVA: 0x4561834 Offset: 0x4561834 VA: 0x4561834
	public bool CheckShowSurvey(out NewPlayerSurveyData surveyOutData) { }

	// RVA: 0x4561F20 Offset: 0x4561F20 VA: 0x4561F20
	public bool NeedShowSurvey() { }

	// RVA: 0x455C098 Offset: 0x455C098 VA: 0x455C098
	public void ProcessSystemUnlockAnimPlaySet() { }

	// RVA: 0x4561F98 Offset: 0x4561F98 VA: 0x4561F98
	public void SetPlayerPrefsSystemUnlockAnim(uint level) { }

	// RVA: 0x45622B8 Offset: 0x45622B8 VA: 0x45622B8
	public bool IsSystemUnlockAnimPlayed(uint level) { }

	// RVA: 0x4562360 Offset: 0x4562360 VA: 0x4562360
	public bool IsShowMatchResultWnd() { }

	// RVA: 0x456240C Offset: 0x456240C VA: 0x456240C
	public void ClearMatchResultTaskInfoList() { }

	// RVA: 0x45624F4 Offset: 0x45624F4 VA: 0x45624F4
	public List<ActivityInfo> GetAllUnLockNpMission() { }

	// RVA: 0x456299C Offset: 0x456299C VA: 0x456299C
	private void RefreshAchievementEntranceRedPoint(int claimableSectionCount) { }

	// RVA: 0x4562AA8 Offset: 0x4562AA8 VA: 0x4562AA8
	public NewbieExploreSectionDesc GetNewPlayerExploreSectionDescByID(uint id) { }

	// RVA: 0x4562B64 Offset: 0x4562B64 VA: 0x4562B64
	public List<uint> GetNewPlayerExploreSectionIDList() { }

	// RVA: 0x4562E44 Offset: 0x4562E44 VA: 0x4562E44
	public List<uint> GetNewPlayerExploreTaskIDListBySectionID(uint sectionID) { }

	// RVA: 0x45631A8 Offset: 0x45631A8 VA: 0x45631A8
	public NewbieExploreTaskDesc GetNewPlayerExploreTaskDescByID(uint id) { }

	// RVA: 0x456326C Offset: 0x456326C VA: 0x456326C
	public ActivityInfo GetNewPlayerExploreSectionInfoByID(uint id) { }

	// RVA: 0x4563328 Offset: 0x4563328 VA: 0x4563328
	public ActivityInfo GetNewPlayerExploreTaskInfoByID(uint id) { }

	// RVA: 0x45633EC Offset: 0x45633EC VA: 0x45633EC
	public bool IsNewPlayerExploreSectionUnlock(uint sectionID) { }

	// RVA: 0x456359C Offset: 0x456359C VA: 0x456359C
	public uint GetNewPlayerExploreNeweastUnlockSectionID() { }

	// RVA: 0x45636A8 Offset: 0x45636A8 VA: 0x45636A8
	public int GetNewPlayerExploreSectionNeedToClaimCount() { }

	// RVA: 0x4563888 Offset: 0x4563888 VA: 0x4563888
	public List<uint> GetNewPlayerExploreSectionClaimableList() { }

	// RVA: 0x4563B34 Offset: 0x4563B34 VA: 0x4563B34
	public void RequestFreshDesc() { }

	// RVA: 0x4563D98 Offset: 0x4563D98 VA: 0x4563D98
	private bool IsFreshDescDataValid() { }

	// RVA: 0x4563E20 Offset: 0x4563E20 VA: 0x4563E20
	public void ForceDebugSetLimitTaskEndTime() { }

	// RVA: 0x4563E74 Offset: 0x4563E74 VA: 0x4563E74
	public void RefreshAndNotifyLimitTaskAward() { }

	// RVA: 0x4564274 Offset: 0x4564274 VA: 0x4564274
	private bool CheckLimitTaskAwardValid() { }

	// RVA: 0x4564524 Offset: 0x4564524 VA: 0x4564524
	public AwardDesc GetLimitTaskAwardByTaskId(uint taskId) { }

	// RVA: 0x456465C Offset: 0x456465C VA: 0x456465C
	public void ProcessSurveyEntranceDesc(CSGetNewPlayerSurveyEntranceDescRes surveyEntranceDesc) { }

	// RVA: 0x4564738 Offset: 0x4564738 VA: 0x4564738
	public void RequestAccountFreshInfo(uint httpOp = 0, LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x455C6AC Offset: 0x455C6AC VA: 0x455C6AC
	public void RequestNewPlayerGoal(uint httpOp = 0, LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x45649D0 Offset: 0x45649D0 VA: 0x45649D0
	public void RequestTeamUpBufDesc() { }

	// RVA: 0x4564CE8 Offset: 0x4564CE8 VA: 0x4564CE8
	public void RequestClaimSignRewards(uint day) { }

	// RVA: 0x4564F64 Offset: 0x4564F64 VA: 0x4564F64
	public void RequestClaimMissionReward(uint activityId) { }

	// RVA: 0x4565298 Offset: 0x4565298 VA: 0x4565298
	public void RequestClaimMissionDailyBigReward(uint activityId) { }

	// RVA: 0x4565308 Offset: 0x4565308 VA: 0x4565308
	public void RequestBatchActivityRewards(List<uint> activityIds, bool isDailyBigReward = false, bool forMatchResult = true) { }

	// RVA: 0x4564FD4 Offset: 0x4564FD4 VA: 0x4564FD4
	private void RequestClaimFreshActivityRewards(uint activityId, bool isDailyBigReward = false) { }

	// RVA: 0x45655DC Offset: 0x45655DC VA: 0x45655DC
	public void RequestRewardLevelData(HttpManager.Priority priority = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4565DA0 Offset: 0x4565DA0 VA: 0x4565DA0
	public AwardDesc GetLevelFreshAward(uint levelID) { }

	// RVA: 0x4565894 Offset: 0x4565894 VA: 0x4565894
	public void ProcessGrowPathData() { }

	// RVA: 0x45662A4 Offset: 0x45662A4 VA: 0x45662A4
	private void ProcessNewPlayerFirstLevel(uint userCurLevel, uint userCurExp, Dictionary<uint, LevelEntranceData> dictLevelToLevelEntranceData) { }

	// RVA: 0x456641C Offset: 0x456641C VA: 0x456641C
	private void SetGrowPathDataNodeState(uint targetLevel, uint userCurLevel, NewPlayerGrowPathData data) { }

	// RVA: 0x4566514 Offset: 0x4566514 VA: 0x4566514
	private void SetGrowPathDataProgress(uint targetLevel, uint userCurExp, NewPlayerGrowPathData data) { }

	// RVA: 0x45668C0 Offset: 0x45668C0 VA: 0x45668C0
	private uint GetExpFromConfig(uint level) { }

	// RVA: 0x45666C4 Offset: 0x45666C4 VA: 0x45666C4
	private void SetGrowPathDataSystemType(int index, uint targetLevel, Dictionary<uint, LevelEntranceData> dictLevelToLevelEntranceData, NewPlayerGrowPathData data) { }

	// RVA: 0x4565E80 Offset: 0x4565E80 VA: 0x4565E80
	private Dictionary<uint, LevelEntranceData> GetGrowPathTypeDict() { }

	// RVA: 0x45669B0 Offset: 0x45669B0 VA: 0x45669B0
	public void RequestExploreDesc() { }

	// RVA: 0x4566BF4 Offset: 0x4566BF4 VA: 0x4566BF4
	public void RequestExploreInfo(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4566E6C Offset: 0x4566E6C VA: 0x4566E6C
	public void RequestClaimExploreReward(List<uint> sectionIDList) { }

	// RVA: 0x45670FC Offset: 0x45670FC VA: 0x45670FC
	public void RequestPushDesc() { }

	// RVA: 0x4567378 Offset: 0x4567378 VA: 0x4567378
	public void UpdateActivities(List<FreshActivityUpdateInfo> infos) { }

	// RVA: 0x4567DB8 Offset: 0x4567DB8 VA: 0x4567DB8
	public void UpdateExploreSectionsAndTasks(FreshExploreDataUpdateNtf refreshInfos) { }

	// RVA: 0x4568230 Offset: 0x4568230 VA: 0x4568230
	public bool CheckShowNewbieCSGuideGuide(ulong accountId) { }

	// RVA: 0x4568488 Offset: 0x4568488 VA: 0x4568488
	public void ProcessNewbieCSGuide(ulong accountId) { }

	// RVA: 0x45685C4 Offset: 0x45685C4 VA: 0x45685C4
	private void SetPlayerPrefsCSPlayTimes(uint matchMode, ulong accountId) { }

	// RVA: 0x45687A0 Offset: 0x45687A0 VA: 0x45687A0
	public void ArangeNewbieRetentionNotification() { }

	// RVA: 0x4568860 Offset: 0x4568860 VA: 0x4568860
	private void HandleNewbieRetentionNotification(string title1, string content1, string title2, string content2) { }

	// RVA: 0x4568D08 Offset: 0x4568D08 VA: 0x4568D08
	private void ScheduleNewbiePushForSpecificDay(LocalNotificationManager.NotifyType notifyType, int targetDay) { }

	// RVA: 0x4568E30 Offset: 0x4568E30 VA: 0x4568E30
	public void .ctor() { }

	// RVA: 0x4569474 Offset: 0x4569474 VA: 0x4569474
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x45694C4 Offset: 0x45694C4 VA: 0x45694C4
	private void <RequestExploreDesc>b__197_0(HttpErrorCode err, object res) { }

	[CompilerGenerated]
	// RVA: 0x45698F4 Offset: 0x45698F4 VA: 0x45698F4
	private void <RequestExploreInfo>b__198_0(HttpErrorCode err, object res) { }

	// RVA: 0x4569CC4 Offset: 0x4569CC4 VA: 0x4569CC4
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4569CCC Offset: 0x4569CCC VA: 0x4569CCC
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4569CD4 Offset: 0x4569CD4 VA: 0x4569CD4
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24936
{

	// Fields
	public static readonly UIModelNewPlayerV3.<>c <>9; // 0x0
	public static Comparison<LevelRewardsDesc> <>9__190_0; // 0x8
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__199_1; // 0x10
	public static Converter<AwardDesc, BaseItemInfo> <>9__201_0; // 0x18

	// Methods

	// RVA: 0x4569CDC Offset: 0x4569CDC VA: 0x4569CDC
	private static void .cctor() { }

	// RVA: 0x4569D40 Offset: 0x4569D40 VA: 0x4569D40
	public void .ctor() { }

	// RVA: 0x4569D48 Offset: 0x4569D48 VA: 0x4569D48
	internal int <ProcessGrowPathData>b__190_0(LevelRewardsDesc x, LevelRewardsDesc y) { }

	// RVA: 0x4569D74 Offset: 0x4569D74 VA: 0x4569D74
	internal CommonRewardItemInfo <RequestClaimExploreReward>b__199_1(BaseItemInfo item) { }

	// RVA: 0x4569D80 Offset: 0x4569D80 VA: 0x4569D80
	internal BaseItemInfo <UpdateActivities>b__201_0(AwardDesc item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass111_0 // TypeDefIndex: 24937
{

	// Fields
	public ulong currentTime; // 0x10

	// Methods

	// RVA: 0x455DC84 Offset: 0x455DC84 VA: 0x455DC84
	public void .ctor() { }

	// RVA: 0x4569E08 Offset: 0x4569E08 VA: 0x4569E08
	internal bool <FindValidLimitedTaskMainDesc>b__0(NewPlayerLimitedTaskMainDesc mainDesc) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass173_0 // TypeDefIndex: 24938
{

	// Fields
	public UIModelNewPlayerV3 <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4563D90 Offset: 0x4563D90 VA: 0x4563D90
	public void .ctor() { }

	// RVA: 0x4569E40 Offset: 0x4569E40 VA: 0x4569E40
	internal void <RequestFreshDesc>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass176_0 // TypeDefIndex: 24939
{

	// Fields
	public uint taskId; // 0x10

	// Methods

	// RVA: 0x456426C Offset: 0x456426C VA: 0x456426C
	public void .ctor() { }

	// RVA: 0x456A120 Offset: 0x456A120 VA: 0x456A120
	internal bool <RefreshAndNotifyLimitTaskAward>b__0(NewPlayerLimitedTaskDesc task) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass180_0 // TypeDefIndex: 24940
{

	// Fields
	public UIModelNewPlayerV3 <>4__this; // 0x10
	public string cmd; // 0x18
	public HttpManager.EHttpChannel channel; // 0x20

	// Methods

	// RVA: 0x45649C0 Offset: 0x45649C0 VA: 0x45649C0
	public void .ctor() { }

	// RVA: 0x456A144 Offset: 0x456A144 VA: 0x456A144
	internal void <RequestAccountFreshInfo>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass181_0 // TypeDefIndex: 24941
{

	// Fields
	public UIModelNewPlayerV3 <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x45649C8 Offset: 0x45649C8 VA: 0x45649C8
	public void .ctor() { }

	// RVA: 0x456A444 Offset: 0x456A444 VA: 0x456A444
	internal void <RequestNewPlayerGoal>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass182_0 // TypeDefIndex: 24942
{

	// Fields
	public UIModelNewPlayerV3 <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4564CE0 Offset: 0x4564CE0 VA: 0x4564CE0
	public void .ctor() { }

	// RVA: 0x456A5A0 Offset: 0x456A5A0 VA: 0x456A5A0
	internal void <RequestTeamUpBufDesc>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass183_0 // TypeDefIndex: 24943
{

	// Fields
	public UIModelNewPlayerV3 <>4__this; // 0x10
	public string cmd; // 0x18
	public uint day; // 0x20

	// Methods

	// RVA: 0x4564F5C Offset: 0x4564F5C VA: 0x4564F5C
	public void .ctor() { }

	// RVA: 0x456A6B8 Offset: 0x456A6B8 VA: 0x456A6B8
	internal void <RequestClaimSignRewards>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass186_0 // TypeDefIndex: 24944
{

	// Fields
	public UIModelNewPlayerV3 <>4__this; // 0x10
	public string cmd; // 0x18
	public List<uint> activityIds; // 0x20
	public bool forMatchResult; // 0x28

	// Methods

	// RVA: 0x45655CC Offset: 0x45655CC VA: 0x45655CC
	public void .ctor() { }

	// RVA: 0x456A91C Offset: 0x456A91C VA: 0x456A91C
	internal void <RequestBatchActivityRewards>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass187_0 // TypeDefIndex: 24945
{

	// Fields
	public UIModelNewPlayerV3 <>4__this; // 0x10
	public string cmd; // 0x18
	public uint activityId; // 0x20

	// Methods

	// RVA: 0x45655D4 Offset: 0x45655D4 VA: 0x45655D4
	public void .ctor() { }

	// RVA: 0x456AD38 Offset: 0x456AD38 VA: 0x456AD38
	internal void <RequestClaimFreshActivityRewards>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass188_0 // TypeDefIndex: 24946
{

	// Fields
	public UIModelNewPlayerV3 <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x456588C Offset: 0x456588C VA: 0x456588C
	public void .ctor() { }

	// RVA: 0x456AEE8 Offset: 0x456AEE8 VA: 0x456AEE8
	internal void <RequestRewardLevelData>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass199_0 // TypeDefIndex: 24947
{

	// Fields
	public List<uint> sectionIDList; // 0x10
	public UIModelNewPlayerV3 <>4__this; // 0x18

	// Methods

	// RVA: 0x45670F4 Offset: 0x45670F4 VA: 0x45670F4
	public void .ctor() { }

	// RVA: 0x456B420 Offset: 0x456B420 VA: 0x456B420
	internal void <RequestClaimExploreReward>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass200_0 // TypeDefIndex: 24948
{

	// Fields
	public UIModelNewPlayerV3 <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x456B86C Offset: 0x456B86C VA: 0x456B86C
	public void .ctor() { }

	// RVA: 0x456B874 Offset: 0x456B874 VA: 0x456B874
	internal void <RequestPushDesc>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass207_0 // TypeDefIndex: 24949
{

	// Fields
	public string title1; // 0x10
	public string content1; // 0x18
	public string title2; // 0x20
	public string content2; // 0x28

	// Methods

	// RVA: 0x456BAA4 Offset: 0x456BAA4 VA: 0x456BAA4
	public void .ctor() { }

	// RVA: 0x456BAAC Offset: 0x456BAAC VA: 0x456BAAC
	internal string <HandleNewbieRetentionNotification>b__0() { }

	// RVA: 0x456BB3C Offset: 0x456BB3C VA: 0x456BB3C
	internal string <HandleNewbieRetentionNotification>b__1() { }

	// RVA: 0x456BBCC Offset: 0x456BBCC VA: 0x456BBCC
	internal string <HandleNewbieRetentionNotification>b__2() { }

	// RVA: 0x456BC5C Offset: 0x456BC5C VA: 0x456BC5C
	internal string <HandleNewbieRetentionNotification>b__3() { }
}
