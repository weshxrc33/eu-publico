// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelVeteran : UIBaseModel // TypeDefIndex: 27435
{

	// Fields
	public const byte PropID_VeteranRewardInfo = 1;
	public const byte PropID_VeteranInfo = 2;
	public const byte PropID_GetTaskInfo = 4;
	public const byte PropID_GetVeteranConfig = 8;
	public const byte PropID_GetTaskDesc = 16;
	public const uint PropID_TaskRewardsClaim = 32;
	public const uint PropID_DailyRewardsClaim = 64;
	public const uint PropID_UpdateTaskInfo = 128;
	public const uint PropID_ActivenessRewardsClaim = 256;
	public const uint PropID_TaskRewardsClaimInMatchResult = 512;
	public const uint PropID_VeteranFirstGameUpdate = 1024;
	public const uint PropID_VeteranCallBackBuffCountUpdate = 4096;
	public const uint PropID_VeteranReady = 8192;
	public const uint PropID_VeteranBarrageInfo = 16384;
	private const byte ALL_STEP_READY = 3;
	public const string PROGRESS_FORMAT = "{0}/{1}";
	public const int ACTIVINESS_REWARD_NUM = 4;
	public const int MAX_PROGRESS_REWARD_NUM = 8;
	public const int MISSION_REWARD_NUM = 3;
	public const int DAILY_REWARD_NUM = 7;
	public const string DEFAULTLANG = "default";
	public const uint VETERANTOKENID = 278629581;
	private const float FIRST_AWARD_PROGRESS_RATE = 0.175;
	private const float OTHER_AWARD_PROGRESS_RATE = 0.275;
	private const int CLOCK_4_REFRESH_DELAY = 3;
	private byte m_ReadyFlag; // 0x1C
	private uint m_RecommendAvatarID; // 0x20
	private uint[] m_RecommendSkillsID; // 0x28
	private ulong m_LoginTime; // 0x30
	private bool m_IsVeteran; // 0x38
	private EAttendance.VeteranLeaveDays m_LeaveDaysTag; // 0x3C
	private CSGetVeteranRewardListRes m_VeteranInfo; // 0x40
	private CSVAsyncDataUIntKeyMap<VeteranSurvey> m_SurveyData; // 0x48
	private ulong m_SurveyCompletedMatchID; // 0x50
	private ulong m_SurveyMatchCompletedAt; // 0x58
	private VeteranConfigDesc m_VeteranConfigDesc; // 0x60
	private CSGetVetBarrageInfoRes m_VetBarrageInfo; // 0x68
	private Dictionary<uint, VeteranModeMainDesc> m_VeteranModeMainDescDict; // 0x70
	private Dictionary<uint, VeteranModeSubDesc> m_VeteranModeSubDescDict; // 0x78
	private List<VeteranTaskInfo> m_TaskInfosList; // 0x80
	private uint m_VeteranDiscount; // 0x88
	private List<ClientVeteranTaskDesc> m_TaskDescList; // 0x90
	private readonly List<VeteranAwardDesc> m_ActivenessRewardDescList; // 0x98
	private readonly List<VeteranAwardDesc> m_AllProgressRewardDescList; // 0xA0
	private readonly List<MatchResultTaskInfo> m_VeteranMatchResultTaskFinishedInfoList; // 0xA8
	private readonly List<MatchResultTaskInfo> m_VeteranMatchResultTaskReceivedInfoList; // 0xB0
	private WaitingResponseHandler m_WaitingHandlerResponse; // 0xB8
	private List<BatchShowContentDesc> m_BatchShowContentList; // 0xC0
	private Queue<BarrageData> m_VetBarrageInfoQueue; // 0xC8
	private uint m_CSRank; // 0xD0
	public bool GetBarrageInfos; // 0xD4
	public bool GetFriendPresenceState; // 0xD5
	public bool HasAddFriendData; // 0xD6
	public bool HasAddWPData; // 0xD7
	private List<VeteranModeDesc> m_VeteranModeDatas; // 0xD8
	private readonly Dictionary<uint, VeteranRightsDesc> m_VeteranRightsDic; // 0xE0
	private string OpenItemNewHotTagInGamePlayerPrefs; // 0xE8
	public static string LobbyEventIconWithVeteranPlayerPrefs; // 0x0
	public static string LobbyBuildIconWithVeteranPlayerPrefs; // 0x8
	public static string DailySignPlayerPrefs; // 0x10
	public static string SayHelloFriendsPlayerPrefs; // 0x18
	public static string VeteranSayHello; // 0x20
	private bool needShowItemNewHotTagByPlayerPrefs; // 0xF0
	private bool m_CanRequestOfflineFriendsNotify; // 0xF1
	private bool m_SayHelloToConfidantFriendAlredy; // 0xF2
	private bool m_InviteGroupMeetIntimacyFriendsAlredy; // 0xF3
	private const int INVITE_FRIENDS_INTIMACY_LIMIT = 5;
	private bool m_IsFirstVeteran; // 0xF4
	public bool FirstGameTcpFlgDone; // 0xF5
	public bool IsWaitingForSecondGame; // 0xF6
	public VeteranABTestMode GotoAbTestMode; // 0xF8
	[CompilerGenerated]
	private ulong <VeteranEndTimeStamp>k__BackingField; // 0x100
	[CompilerGenerated]
	private uint <VeteranBrCallBackBuffCount>k__BackingField; // 0x108
	[CompilerGenerated]
	private uint <VeteranCsCallBackBuffCount>k__BackingField; // 0x10C
	[CompilerGenerated]
	private uint <VeteranBrCallBackBuffMaxCount>k__BackingField; // 0x110
	[CompilerGenerated]
	private uint <VeteranCsCallBackBuffMaxCount>k__BackingField; // 0x114
	[CompilerGenerated]
	private bool <HasRequestedCallBackBuffCounts>k__BackingField; // 0x118
	[CompilerGenerated]
	private long <VeteranCallBackBufRefreshTime>k__BackingField; // 0x120
	private EventDispatcher.VEventHandler m_InviteVeteranLambda; // 0x128

	// Properties
	public List<VeteranTaskInfo> TaskInfosList { get; }
	public uint CsRank { get; }
	public List<VeteranModeDesc> VeteranModeDatas { get; }
	public Dictionary<uint, VeteranModeMainDesc> VeteranModeMainDescDict { get; }
	public Dictionary<uint, VeteranModeSubDesc> VeteranModeSubDescDict { get; }
	public CSGetVetBarrageInfoRes VetBarrageInfo { get; }
	private byte ReadyFlag { get; set; }
	public bool IsVeteran { get; }
	public bool IsFirstVeteran { get; }
	public bool IsFirstGamePlayed { get; }
	public uint VeteranDiscount { get; }
	public bool IsVeteranDiscountGet { get; }
	public ulong ReturnAt { get; }
	public uint RecommendAvatarID { get; }
	public uint[] RecommendSkillsID { get; }
	public bool HasSecondGamePlayed { get; set; }
	private int ReminderDays { get; }
	public ulong VeteranStartTimeStamp { get; }
	public ulong VeteranEndTimeStamp { get; set; }
	public ulong VeteranDailyMissionRefreshTime { get; }
	private ulong VeteranDailyMissionRefreshTimeEachLogin { get; }
	public VeteranConfigDesc VeteranConfigDesc { get; }
	public List<MatchResultTaskInfo> VeteranMatchResultTaskFinishedInfoList { get; }
	public List<MatchResultTaskInfo> VeteranMatchResultTaskReceivedInfoList { get; }
	public List<BatchShowContentDesc> BatchShowContentList { get; }
	public string LocLang { get; }
	public uint VeteranBrCallBackBuffCount { get; set; }
	public uint VeteranCsCallBackBuffCount { get; set; }
	public uint VeteranBrCallBackBuffMaxCount { get; set; }
	public uint VeteranCsCallBackBuffMaxCount { get; set; }
	public bool HasRequestedCallBackBuffCounts { get; set; }
	public long VeteranCallBackBufRefreshTime { get; set; }
	public bool IsOpenItemNewHotTagInGame { get; }
	public bool IsVeteranAndValidTime { get; }

	// Methods

	// RVA: 0x4DC8FD0 Offset: 0x4DC8FD0 VA: 0x4DC8FD0
	public List<VeteranTaskInfo> get_TaskInfosList() { }

	// RVA: 0x4DC9030 Offset: 0x4DC9030 VA: 0x4DC9030
	public uint get_CsRank() { }

	// RVA: 0x4DC9090 Offset: 0x4DC9090 VA: 0x4DC9090
	public List<VeteranModeDesc> get_VeteranModeDatas() { }

	// RVA: 0x4DC90E8 Offset: 0x4DC90E8 VA: 0x4DC90E8
	public Dictionary<uint, VeteranModeMainDesc> get_VeteranModeMainDescDict() { }

	// RVA: 0x4DC9148 Offset: 0x4DC9148 VA: 0x4DC9148
	public Dictionary<uint, VeteranModeSubDesc> get_VeteranModeSubDescDict() { }

	// RVA: 0x4DC91A8 Offset: 0x4DC91A8 VA: 0x4DC91A8
	public CSGetVetBarrageInfoRes get_VetBarrageInfo() { }

	// RVA: 0x4DC9208 Offset: 0x4DC9208 VA: 0x4DC9208
	private byte get_ReadyFlag() { }

	// RVA: 0x4DC9260 Offset: 0x4DC9260 VA: 0x4DC9260
	private void set_ReadyFlag(byte value) { }

	// RVA: 0x4DC93E4 Offset: 0x4DC93E4 VA: 0x4DC93E4
	public bool get_IsVeteran() { }

	// RVA: 0x4DC943C Offset: 0x4DC943C VA: 0x4DC943C
	public bool get_IsFirstVeteran() { }

	// RVA: 0x4DC9494 Offset: 0x4DC9494 VA: 0x4DC9494
	public bool get_IsFirstGamePlayed() { }

	// RVA: 0x4DC94F8 Offset: 0x4DC94F8 VA: 0x4DC94F8
	public uint get_VeteranDiscount() { }

	// RVA: 0x4DC9558 Offset: 0x4DC9558 VA: 0x4DC9558
	public bool get_IsVeteranDiscountGet() { }

	// RVA: 0x4DC95C0 Offset: 0x4DC95C0 VA: 0x4DC95C0
	public ulong get_ReturnAt() { }

	// RVA: 0x4DC9630 Offset: 0x4DC9630 VA: 0x4DC9630
	public uint get_RecommendAvatarID() { }

	// RVA: 0x4DC9688 Offset: 0x4DC9688 VA: 0x4DC9688
	public uint[] get_RecommendSkillsID() { }

	// RVA: 0x4DC96E0 Offset: 0x4DC96E0 VA: 0x4DC96E0
	public bool get_HasSecondGamePlayed() { }

	// RVA: 0x4DC97A8 Offset: 0x4DC97A8 VA: 0x4DC97A8
	public void set_HasSecondGamePlayed(bool value) { }

	// RVA: 0x4DC98C0 Offset: 0x4DC98C0 VA: 0x4DC98C0
	private int get_ReminderDays() { }

	// RVA: 0x4DC996C Offset: 0x4DC996C VA: 0x4DC996C
	public ulong get_VeteranStartTimeStamp() { }

	[CompilerGenerated]
	// RVA: 0x4DC9AFC Offset: 0x4DC9AFC VA: 0x4DC9AFC
	private void set_VeteranEndTimeStamp(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x4DC9B04 Offset: 0x4DC9B04 VA: 0x4DC9B04
	public ulong get_VeteranEndTimeStamp() { }

	// RVA: 0x4DC9B0C Offset: 0x4DC9B0C VA: 0x4DC9B0C
	public ulong get_VeteranDailyMissionRefreshTime() { }

	// RVA: 0x4DC9D38 Offset: 0x4DC9D38 VA: 0x4DC9D38
	private ulong get_VeteranDailyMissionRefreshTimeEachLogin() { }

	// RVA: 0x4DC9F60 Offset: 0x4DC9F60 VA: 0x4DC9F60
	public VeteranConfigDesc get_VeteranConfigDesc() { }

	// RVA: 0x4DC9FC0 Offset: 0x4DC9FC0 VA: 0x4DC9FC0
	public List<MatchResultTaskInfo> get_VeteranMatchResultTaskFinishedInfoList() { }

	// RVA: 0x4DCA018 Offset: 0x4DCA018 VA: 0x4DCA018
	public List<MatchResultTaskInfo> get_VeteranMatchResultTaskReceivedInfoList() { }

	// RVA: 0x4DCA070 Offset: 0x4DCA070 VA: 0x4DCA070
	public List<BatchShowContentDesc> get_BatchShowContentList() { }

	// RVA: 0x4DCA0D0 Offset: 0x4DCA0D0 VA: 0x4DCA0D0
	public string get_LocLang() { }

	[CompilerGenerated]
	// RVA: 0x4DCA1D4 Offset: 0x4DCA1D4 VA: 0x4DCA1D4
	public uint get_VeteranBrCallBackBuffCount() { }

	[CompilerGenerated]
	// RVA: 0x4DCA1DC Offset: 0x4DCA1DC VA: 0x4DCA1DC
	public void set_VeteranBrCallBackBuffCount(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4DCA1E4 Offset: 0x4DCA1E4 VA: 0x4DCA1E4
	public uint get_VeteranCsCallBackBuffCount() { }

	[CompilerGenerated]
	// RVA: 0x4DCA1EC Offset: 0x4DCA1EC VA: 0x4DCA1EC
	public void set_VeteranCsCallBackBuffCount(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4DCA1F4 Offset: 0x4DCA1F4 VA: 0x4DCA1F4
	public uint get_VeteranBrCallBackBuffMaxCount() { }

	[CompilerGenerated]
	// RVA: 0x4DCA1FC Offset: 0x4DCA1FC VA: 0x4DCA1FC
	public void set_VeteranBrCallBackBuffMaxCount(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4DCA204 Offset: 0x4DCA204 VA: 0x4DCA204
	public uint get_VeteranCsCallBackBuffMaxCount() { }

	[CompilerGenerated]
	// RVA: 0x4DCA20C Offset: 0x4DCA20C VA: 0x4DCA20C
	public void set_VeteranCsCallBackBuffMaxCount(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4DCA214 Offset: 0x4DCA214 VA: 0x4DCA214
	public bool get_HasRequestedCallBackBuffCounts() { }

	[CompilerGenerated]
	// RVA: 0x4DCA21C Offset: 0x4DCA21C VA: 0x4DCA21C
	private void set_HasRequestedCallBackBuffCounts(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4DCA224 Offset: 0x4DCA224 VA: 0x4DCA224
	public long get_VeteranCallBackBufRefreshTime() { }

	[CompilerGenerated]
	// RVA: 0x4DCA22C Offset: 0x4DCA22C VA: 0x4DCA22C
	private void set_VeteranCallBackBufRefreshTime(long value) { }

	// RVA: 0x4DCA234 Offset: 0x4DCA234 VA: 0x4DCA234
	public bool get_IsOpenItemNewHotTagInGame() { }

	// RVA: 0x4DCA344 Offset: 0x4DCA344 VA: 0x4DCA344
	public bool get_IsVeteranAndValidTime() { }

	// RVA: 0x4DCA400 Offset: 0x4DCA400 VA: 0x4DCA400 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4DCA7B0 Offset: 0x4DCA7B0 VA: 0x4DCA7B0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4DCA810 Offset: 0x4DCA810 VA: 0x4DCA810 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4DCA8D4 Offset: 0x4DCA8D4 VA: 0x4DCA8D4 Slot: 4
	public override void Init() { }

	// RVA: 0x4DCA948 Offset: 0x4DCA948 VA: 0x4DCA948
	public void SetPlayerPrefsKeys() { }

	// RVA: 0x4DCAC14 Offset: 0x4DCAC14 VA: 0x4DCAC14
	public void SetVeteran() { }

	// RVA: 0x4DCAC70 Offset: 0x4DCAC70 VA: 0x4DCAC70
	public void SetVeteranLeaveDays(EAttendance.VeteranLeaveDays tag) { }

	// RVA: 0x4DCACD0 Offset: 0x4DCACD0 VA: 0x4DCACD0
	public void SetVeteranStoreDiscount(uint discount) { }

	// RVA: 0x4DCAD30 Offset: 0x4DCAD30 VA: 0x4DCAD30
	public bool IsReady() { }

	// RVA: 0x4DCADD0 Offset: 0x4DCADD0 VA: 0x4DCADD0
	public void ClearVeteranMatchResultTaskInfoList() { }

	// RVA: 0x4DCAEB8 Offset: 0x4DCAEB8 VA: 0x4DCAEB8
	public VeteranTaskInfo GetTaskInfo(uint taskId) { }

	// RVA: 0x4DCAFE4 Offset: 0x4DCAFE4 VA: 0x4DCAFE4
	public ClientVeteranTaskDesc GetTaskDesc(uint taskId) { }

	// RVA: 0x4DCB110 Offset: 0x4DCB110 VA: 0x4DCB110
	public List<AwardDesc> GetFirstReturnRewardList() { }

	// RVA: 0x4DCB188 Offset: 0x4DCB188 VA: 0x4DCB188
	public List<AwardDesc> GetFirstGameRewardList() { }

	// RVA: 0x4DCB38C Offset: 0x4DCB38C VA: 0x4DCB38C
	public AwardDesc GetDailyRewardToday() { }

	// RVA: 0x4DCB600 Offset: 0x4DCB600 VA: 0x4DCB600
	public AwardDesc GetDailyRewardNextDay() { }

	// RVA: 0x4DCB794 Offset: 0x4DCB794 VA: 0x4DCB794
	public uint GetCurActiveness() { }

	// RVA: 0x4DCB804 Offset: 0x4DCB804 VA: 0x4DCB804
	public List<VeteranAwardDesc> GetProgressAwardList() { }

	// RVA: 0x4DCB8E4 Offset: 0x4DCB8E4 VA: 0x4DCB8E4
	public uint GetLimitActiveness() { }

	// RVA: 0x4DCBAC4 Offset: 0x4DCBAC4 VA: 0x4DCBAC4
	public bool IsAllAwardClaimed() { }

	// RVA: 0x4DCBF68 Offset: 0x4DCBF68 VA: 0x4DCBF68
	public int GetShortTaskCurIndex() { }

	// RVA: 0x4DCC08C Offset: 0x4DCC08C VA: 0x4DCC08C
	public int GetDailyRewardIndex() { }

	// RVA: 0x4DCC108 Offset: 0x4DCC108 VA: 0x4DCC108
	public AwardDesc GetAwardDescByIndex(int levelID) { }

	// RVA: 0x4DCC2A0 Offset: 0x4DCC2A0 VA: 0x4DCC2A0
	public bool GetMissionDescList(out List<ClientVeteranTaskDesc> missionList, bool isLongTerm) { }

	// RVA: 0x4DCC5FC Offset: 0x4DCC5FC VA: 0x4DCC5FC
	public List<VeteranRewardItem> GetDailyRewardList() { }

	// RVA: 0x4DCC674 Offset: 0x4DCC674 VA: 0x4DCC674
	public uint GetShortTermTaskState(uint taskid) { }

	// RVA: 0x4DCC720 Offset: 0x4DCC720 VA: 0x4DCC720
	public float GetCurProgressStageRate(float curNum) { }

	// RVA: 0x4DCC970 Offset: 0x4DCC970 VA: 0x4DCC970
	public bool IsDailyRewardSpecialByIndex(int index) { }

	// RVA: 0x4DCB310 Offset: 0x4DCB310 VA: 0x4DCB310
	public bool IsLongTermVeteran() { }

	// RVA: 0x4DCCAA4 Offset: 0x4DCCAA4 VA: 0x4DCCAA4
	public bool IsLongTermVeteranAndValidTime() { }

	// RVA: 0x4DCCBA8 Offset: 0x4DCCBA8 VA: 0x4DCCBA8
	public VeteranSurvey GetCurrentSurvey() { }

	// RVA: 0x4DCCF20 Offset: 0x4DCCF20 VA: 0x4DCCF20
	public void RecordSurveyMatchCompleted() { }

	// RVA: 0x4DCCFFC Offset: 0x4DCCFFC VA: 0x4DCCFFC
	public bool CanAutoShowSurvey(VeteranSurvey survey) { }

	// RVA: 0x4DCD488 Offset: 0x4DCD488 VA: 0x4DCD488
	public void RecordSurveyShown(uint day) { }

	// RVA: 0x4DCD180 Offset: 0x4DCD180 VA: 0x4DCD180
	private string GetSurveyShownKey(uint day) { }

	// RVA: 0x4DCD554 Offset: 0x4DCD554 VA: 0x4DCD554
	public EAttendance.VeteranLeaveDays GetLeaveDaysTag() { }

	// RVA: 0x4DCD5AC Offset: 0x4DCD5AC VA: 0x4DCD5AC
	public bool IsDailyRewardTodayClaimed() { }

	// RVA: 0x4DCBCF8 Offset: 0x4DCBCF8 VA: 0x4DCBCF8
	public bool IsAllDailyRewardClaimed() { }

	// RVA: 0x4DCD674 Offset: 0x4DCD674 VA: 0x4DCD674
	public bool IsAllShortTaskDone() { }

	// RVA: 0x4DCD8D4 Offset: 0x4DCD8D4 VA: 0x4DCD8D4
	public bool IsAutoOpenShortVeteranTask() { }

	// RVA: 0x4DCDAE8 Offset: 0x4DCDAE8 VA: 0x4DCDAE8
	public bool IsShowMatchResultWnd() { }

	// RVA: 0x4DCBEF0 Offset: 0x4DCBEF0 VA: 0x4DCBEF0
	public bool IsRandomTaskNull() { }

	// RVA: 0x4DCDB94 Offset: 0x4DCDB94 VA: 0x4DCDB94
	public void ResetItemNewHotTagInGamePlayerPrefs() { }

	// RVA: 0x4DCDC3C Offset: 0x4DCDC3C VA: 0x4DCDC3C
	public bool NeedReRequestVeteranInfo() { }

	// RVA: 0x4DCDE8C Offset: 0x4DCDE8C VA: 0x4DCDE8C
	private List<uint> GetCanClaimProgressAwardStages() { }

	// RVA: 0x4DCE1D8 Offset: 0x4DCE1D8 VA: 0x4DCE1D8
	public VeteranRightsDesc GetValidVeteranRightsDataByPrivilegeType(uint type) { }

	// RVA: 0x4DCE3F4 Offset: 0x4DCE3F4 VA: 0x4DCE3F4
	private bool CheckIsActivityValid(uint type) { }

	// RVA: 0x4DCE534 Offset: 0x4DCE534 VA: 0x4DCE534
	public void GetThreeRightStyleRes(string style, out string vfxName, out string key, out string icon) { }

	// RVA: 0x4DCE6B8 Offset: 0x4DCE6B8 VA: 0x4DCE6B8
	public void RescheduleLocalNotifications() { }

	// RVA: 0x4DCC31C Offset: 0x4DCC31C VA: 0x4DCC31C
	private bool GetMissionDescListInternal(out List<ClientVeteranTaskDesc> missionList, bool isLongTerm) { }

	// RVA: 0x4DCB428 Offset: 0x4DCB428 VA: 0x4DCB428
	private VeteranRewardItem GetDailyRewardItemToday(out int index) { }

	// RVA: 0x4DCEC44 Offset: 0x4DCEC44 VA: 0x4DCEC44
	private bool HasProgressAwardCanClaim() { }

	// RVA: 0x4DCEDAC Offset: 0x4DCEDAC VA: 0x4DCEDAC
	private void SetClaimedStageIDInActivenessRewardDescList() { }

	// RVA: 0x4DCF0F0 Offset: 0x4DCF0F0 VA: 0x4DCF0F0
	private void FilterActivenessAwardList(List<VeteranAwardDesc> activenessAwardList) { }

	// RVA: 0x4DC9A4C Offset: 0x4DC9A4C VA: 0x4DC9A4C
	private uint GetVeteranTime() { }

	// RVA: 0x4DCF4E8 Offset: 0x4DCF4E8 VA: 0x4DCF4E8
	private void RefreshProgressAwardClaimState(List<uint> stageIDs) { }

	// RVA: 0x4DCF808 Offset: 0x4DCF808 VA: 0x4DCF808
	private void RandomSetItemNewHotTag() { }

	// RVA: 0x4DCF98C Offset: 0x4DCF98C VA: 0x4DCF98C
	private bool HaveNewRewardAvailable() { }

	// RVA: 0x4DCFB70 Offset: 0x4DCFB70 VA: 0x4DCFB70
	public int GetWaitClaimNum() { }

	// RVA: 0x4DCFD64 Offset: 0x4DCFD64 VA: 0x4DCFD64
	public void RequestPresense() { }

	// RVA: 0x4DD00E8 Offset: 0x4DD00E8 VA: 0x4DD00E8
	private void SendLogIntimacyInfos() { }

	// RVA: 0x4DD05EC Offset: 0x4DD05EC VA: 0x4DD05EC
	private void SayHelloToIntimacyFriends() { }

	// RVA: 0x4DD1024 Offset: 0x4DD1024 VA: 0x4DD1024
	private void RequestInteractionSend(ulong id, string playername) { }

	// RVA: 0x4DD11C4 Offset: 0x4DD11C4 VA: 0x4DD11C4
	public void RequestDefaultSend(ulong id, string playername) { }

	// RVA: 0x4DD139C Offset: 0x4DD139C VA: 0x4DD139C
	public void SendClanMessage() { }

	// RVA: 0x4DD1538 Offset: 0x4DD1538 VA: 0x4DD1538
	public bool RequestAllVeteranIfNotReady() { }

	// RVA: 0x4DD1870 Offset: 0x4DD1870 VA: 0x4DD1870
	public void ProcessVeteranInfo(CSGetVeteranRewardListRes res, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4DCDD94 Offset: 0x4DCDD94 VA: 0x4DCDD94
	public void RequestVeteranData(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4DD2194 Offset: 0x4DD2194 VA: 0x4DD2194
	public void ProcessBatchShowContentRes(CSGetBatchShowContentRes res) { }

	// RVA: 0x4DD1658 Offset: 0x4DD1658 VA: 0x4DD1658
	public void RequestVeteranInfo(HttpManager.Priority priority = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4DD1F5C Offset: 0x4DD1F5C VA: 0x4DD1F5C
	public void RequestVeteranBarrageInfo(HttpManager.Priority priority = 2, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4DD2450 Offset: 0x4DD2450 VA: 0x4DD2450
	private void ProcessBarrageData() { }

	// RVA: 0x4DD29BC Offset: 0x4DD29BC VA: 0x4DD29BC
	private bool CheckBarrageDataMatchType(uint type, VetBarrageInfo barrageInfo) { }

	// RVA: 0x4DD2CAC Offset: 0x4DD2CAC VA: 0x4DD2CAC
	public bool TryGetVetBarrageData(out BarrageData vetBarrageData) { }

	// RVA: 0x4DD2DA0 Offset: 0x4DD2DA0 VA: 0x4DD2DA0
	public void AddFriendPresenceBarrageData() { }

	// RVA: 0x4DD3190 Offset: 0x4DD3190 VA: 0x4DD3190
	public void AddWeaponPowerBarrageData() { }

	// RVA: 0x4DD3584 Offset: 0x4DD3584 VA: 0x4DD3584
	private void OnProcessTaskDesc(CSGetVeteranTaskDescRes dest) { }

	// RVA: 0x4DD36B8 Offset: 0x4DD36B8 VA: 0x4DD36B8
	private void OnProcessVeteranConfig(CSGetVeteranConfigDescRes res) { }

	// RVA: 0x4DD383C Offset: 0x4DD383C VA: 0x4DD383C
	private void ProcessModeMainAndSubDesc(List<VeteranModeMainDesc> mainDescs, List<VeteranModeSubDesc> subDescs) { }

	// RVA: 0x4DD3C88 Offset: 0x4DD3C88 VA: 0x4DD3C88
	private void OnProcessTaskInfo(CSGetVeteranTaskInfoRes resInfo) { }

	// RVA: 0x4DD3DEC Offset: 0x4DD3DEC VA: 0x4DD3DEC
	private void OnProcessVeteranRights(List<VeteranRightsDesc> resList) { }

	// RVA: 0x4DD4048 Offset: 0x4DD4048 VA: 0x4DD4048
	private void OnProcessVeteranModeDesc(List<VeteranModeDesc> modeDatas, uint csRank) { }

	// RVA: 0x4DD40D4 Offset: 0x4DD40D4 VA: 0x4DD40D4
	public void RequestClaimTaskRewards(ClientVeteranTaskDesc desc, int index = 0, bool isLongterm = false) { }

	// RVA: 0x4DD43C0 Offset: 0x4DD43C0 VA: 0x4DD43C0
	public void RequestClaimTaskRewardsInMatchResult(List<uint> taskIDList, List<uint> taskActivenessList) { }

	// RVA: 0x4DD46B0 Offset: 0x4DD46B0 VA: 0x4DD46B0
	public void RequestClaimDailyReward(int rewardIndex, bool urgent) { }

	// RVA: 0x4DD49A0 Offset: 0x4DD49A0 VA: 0x4DD49A0
	public void RequestClaimActivinessRewards() { }

	// RVA: 0x4DD4C70 Offset: 0x4DD4C70 VA: 0x4DD4C70
	public void OnTcpUpdateTaskInfos(List<VeteranTaskUpdateInfo> taskinfos) { }

	// RVA: 0x4DD57FC Offset: 0x4DD57FC VA: 0x4DD57FC
	public void OnTcpUpdateFirstGameInfos() { }

	// RVA: 0x4DD58C0 Offset: 0x4DD58C0 VA: 0x4DD58C0
	public void RequestVeteranOfflineRemind() { }

	// RVA: 0x4DD5EAC Offset: 0x4DD5EAC VA: 0x4DD5EAC
	public void AddCallBackRequestVeteranOfflineRemind() { }

	// RVA: 0x4DD5FBC Offset: 0x4DD5FBC VA: 0x4DD5FBC
	public void InviteVeteranFriendAfterGroupCreate(ulong veteranAccountId) { }

	// RVA: 0x4DD61FC Offset: 0x4DD61FC VA: 0x4DD61FC
	public void InviteVeteranFriend(ulong veteranAccountId) { }

	// RVA: 0x4DD66D0 Offset: 0x4DD66D0 VA: 0x4DD66D0
	public void SetVeteranLogs() { }

	// RVA: 0x4DD6850 Offset: 0x4DD6850 VA: 0x4DD6850
	public bool CheckVeteranInfoIsNull() { }

	// RVA: 0x4DD68B0 Offset: 0x4DD68B0 VA: 0x4DD68B0
	public void .ctor() { }

	// RVA: 0x4DD6C4C Offset: 0x4DD6C4C VA: 0x4DD6C4C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x4DD6D30 Offset: 0x4DD6D30 VA: 0x4DD6D30
	private bool <GetShortTaskCurIndex>b__175_0(ClientVeteranTaskDesc x) { }

	[CompilerGenerated]
	// RVA: 0x4DD6D60 Offset: 0x4DD6D60 VA: 0x4DD6D60
	private void <RequestVeteranInfo>b__224_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4DD6F38 Offset: 0x4DD6F38 VA: 0x4DD6F38
	private void <RequestVeteranBarrageInfo>b__225_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4DD702C Offset: 0x4DD702C VA: 0x4DD702C
	private void <RequestVeteranOfflineRemind>b__243_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4DD703C Offset: 0x4DD703C VA: 0x4DD703C
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x4DD7044 Offset: 0x4DD7044 VA: 0x4DD7044
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4DD704C Offset: 0x4DD704C VA: 0x4DD704C
	public void <>iFixBaseProxy_Init() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27419
{

	// Fields
	public static readonly UIModelVeteran.<>c <>9; // 0x0
	public static Comparison<VeteranAwardDesc> <>9__208_0; // 0x8
	public static Comparison<FriendAccountInfo> <>9__215_0; // 0x10
	public static Comparison<VeteranRewardItem> <>9__221_0; // 0x18
	public static Predicate<BatchShowContentDesc> <>9__223_0; // 0x20
	public static Predicate<uint> <>9__229_0; // 0x28
	public static Predicate<uint> <>9__230_0; // 0x30
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__239_1; // 0x38
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__240_1; // 0x40
	public static Converter<AwardDesc, BaseItemInfo> <>9__241_1; // 0x48

	// Methods

	// RVA: 0x4DEE3EC Offset: 0x4DEE3EC VA: 0x4DEE3EC
	private static void .cctor() { }

	// RVA: 0x4DEE450 Offset: 0x4DEE450 VA: 0x4DEE450
	public void .ctor() { }

	// RVA: 0x4DEE458 Offset: 0x4DEE458 VA: 0x4DEE458
	internal int <FilterActivenessAwardList>b__208_0(VeteranAwardDesc x, VeteranAwardDesc y) { }

	// RVA: 0x4DEE484 Offset: 0x4DEE484 VA: 0x4DEE484
	internal int <SendLogIntimacyInfos>b__215_0(FriendAccountInfo x, FriendAccountInfo y) { }

	// RVA: 0x4DEE4AC Offset: 0x4DEE4AC VA: 0x4DEE4AC
	internal int <ProcessVeteranInfo>b__221_0(VeteranRewardItem a, VeteranRewardItem b) { }

	// RVA: 0x4DEE4E4 Offset: 0x4DEE4E4 VA: 0x4DEE4E4
	internal bool <ProcessBatchShowContentRes>b__223_0(BatchShowContentDesc x) { }

	// RVA: 0x4DEE504 Offset: 0x4DEE504 VA: 0x4DEE504
	internal bool <AddFriendPresenceBarrageData>b__229_0(uint type) { }

	// RVA: 0x4DEE510 Offset: 0x4DEE510 VA: 0x4DEE510
	internal bool <AddWeaponPowerBarrageData>b__230_0(uint type) { }

	// RVA: 0x4DEE51C Offset: 0x4DEE51C VA: 0x4DEE51C
	internal CommonRewardItemInfo <RequestClaimDailyReward>b__239_1(BaseItemInfo item) { }

	// RVA: 0x4DEE528 Offset: 0x4DEE528 VA: 0x4DEE528
	internal CommonRewardItemInfo <RequestClaimActivinessRewards>b__240_1(BaseItemInfo item) { }

	// RVA: 0x4DEE534 Offset: 0x4DEE534 VA: 0x4DEE534
	internal BaseItemInfo <OnTcpUpdateTaskInfos>b__241_1(AwardDesc item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass165_0 // TypeDefIndex: 27420
{

	// Fields
	public uint taskId; // 0x10

	// Methods

	// RVA: 0x4DEE5BC Offset: 0x4DEE5BC VA: 0x4DEE5BC
	public void .ctor() { }

	// RVA: 0x4DEE5C4 Offset: 0x4DEE5C4 VA: 0x4DEE5C4
	internal bool <GetTaskInfo>b__0(VeteranTaskInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass166_0 // TypeDefIndex: 27421
{

	// Fields
	public uint taskId; // 0x10

	// Methods

	// RVA: 0x4DEE5E8 Offset: 0x4DEE5E8 VA: 0x4DEE5E8
	public void .ctor() { }

	// RVA: 0x4DEE5F0 Offset: 0x4DEE5F0 VA: 0x4DEE5F0
	internal bool <GetTaskDesc>b__0(ClientVeteranTaskDesc temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass177_0 // TypeDefIndex: 27422
{

	// Fields
	public int levelID; // 0x10

	// Methods

	// RVA: 0x4DEE614 Offset: 0x4DEE614 VA: 0x4DEE614
	public void .ctor() { }

	// RVA: 0x4DEE61C Offset: 0x4DEE61C VA: 0x4DEE61C
	internal bool <GetAwardDescByIndex>b__0(VeteranAwardDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass207_0 // TypeDefIndex: 27423
{

	// Fields
	public VeteranAwardDesc item; // 0x10

	// Methods

	// RVA: 0x4DEE644 Offset: 0x4DEE644 VA: 0x4DEE644
	public void .ctor() { }

	// RVA: 0x4DEE64C Offset: 0x4DEE64C VA: 0x4DEE64C
	internal bool <SetClaimedStageIDInActivenessRewardDescList>b__0(uint x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass210_0 // TypeDefIndex: 27424
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x4DEE670 Offset: 0x4DEE670 VA: 0x4DEE670
	public void .ctor() { }

	// RVA: 0x4DEE678 Offset: 0x4DEE678 VA: 0x4DEE678
	internal bool <RefreshProgressAwardClaimState>b__0(VeteranAwardDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass216_0 // TypeDefIndex: 27425
{

	// Fields
	public int rangeValue; // 0x10
	public string[] sayHelloFriendIDs; // 0x18

	// Methods

	// RVA: 0x4DEE69C Offset: 0x4DEE69C VA: 0x4DEE69C
	public void .ctor() { }

	// RVA: 0x4DEE6A4 Offset: 0x4DEE6A4 VA: 0x4DEE6A4
	internal int <SayHelloToIntimacyFriends>b__0(FriendAccountInfo x, FriendAccountInfo y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass216_1 // TypeDefIndex: 27426
{

	// Fields
	public string[] listMeetIntimacyFriendIDString; // 0x10
	public UIModelVeteran.<>c__DisplayClass216_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x4DEE6F0 Offset: 0x4DEE6F0 VA: 0x4DEE6F0
	public void .ctor() { }

	// RVA: 0x4DEE6F8 Offset: 0x4DEE6F8 VA: 0x4DEE6F8
	internal void <SayHelloToIntimacyFriends>b__1(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass237_0 // TypeDefIndex: 27427
{

	// Fields
	public UIModelVeteran <>4__this; // 0x10
	public string cmd; // 0x18
	public ClientVeteranTaskDesc desc; // 0x20
	public bool isLongterm; // 0x28
	public int index; // 0x2C
	public Predicate<VeteranTaskInfo> <>9__1; // 0x30
	public Action <>9__2; // 0x38

	// Methods

	// RVA: 0x4DEE87C Offset: 0x4DEE87C VA: 0x4DEE87C
	public void .ctor() { }

	// RVA: 0x4DEE884 Offset: 0x4DEE884 VA: 0x4DEE884
	internal void <RequestClaimTaskRewards>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4DEECF8 Offset: 0x4DEECF8 VA: 0x4DEECF8
	internal bool <RequestClaimTaskRewards>b__1(VeteranTaskInfo temp) { }

	// RVA: 0x4DEED28 Offset: 0x4DEED28 VA: 0x4DEED28
	internal void <RequestClaimTaskRewards>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass238_0 // TypeDefIndex: 27428
{

	// Fields
	public UIModelVeteran <>4__this; // 0x10
	public string cmd; // 0x18
	public List<uint> taskIDList; // 0x20
	public List<uint> taskActivenessList; // 0x28

	// Methods

	// RVA: 0x4DEEE44 Offset: 0x4DEEE44 VA: 0x4DEEE44
	public void .ctor() { }

	// RVA: 0x4DEEE4C Offset: 0x4DEEE4C VA: 0x4DEEE4C
	internal void <RequestClaimTaskRewardsInMatchResult>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass238_1 // TypeDefIndex: 27429
{

	// Fields
	public int i; // 0x10
	public UIModelVeteran.<>c__DisplayClass238_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x4DEF30C Offset: 0x4DEF30C VA: 0x4DEF30C
	public void .ctor() { }

	// RVA: 0x4DEF314 Offset: 0x4DEF314 VA: 0x4DEF314
	internal bool <RequestClaimTaskRewardsInMatchResult>b__1(VeteranTaskInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass239_0 // TypeDefIndex: 27430
{

	// Fields
	public UIModelVeteran <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4DEF394 Offset: 0x4DEF394 VA: 0x4DEF394
	public void .ctor() { }

	// RVA: 0x4DEF39C Offset: 0x4DEF39C VA: 0x4DEF39C
	internal void <RequestClaimDailyReward>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass239_1 // TypeDefIndex: 27431
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x4DEF924 Offset: 0x4DEF924 VA: 0x4DEF924
	public void .ctor() { }

	// RVA: 0x4DEF92C Offset: 0x4DEF92C VA: 0x4DEF92C
	internal bool <RequestClaimDailyReward>b__2(VeteranRewardItem x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass240_0 // TypeDefIndex: 27432
{

	// Fields
	public UIModelVeteran <>4__this; // 0x10
	public List<uint> stageIDs; // 0x18

	// Methods

	// RVA: 0x4DEF954 Offset: 0x4DEF954 VA: 0x4DEF954
	public void .ctor() { }

	// RVA: 0x4DEF95C Offset: 0x4DEF95C VA: 0x4DEF95C
	internal void <RequestClaimActivinessRewards>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass241_0 // TypeDefIndex: 27433
{

	// Fields
	public VeteranTaskUpdateInfo taskInfoUnpdate; // 0x10

	// Methods

	// RVA: 0x4DEFD9C Offset: 0x4DEFD9C VA: 0x4DEFD9C
	public void .ctor() { }

	// RVA: 0x4DEFDA4 Offset: 0x4DEFDA4 VA: 0x4DEFDA4
	internal bool <OnTcpUpdateTaskInfos>b__0(ClientVeteranTaskDesc x) { }

	// RVA: 0x4DEFDD4 Offset: 0x4DEFDD4 VA: 0x4DEFDD4
	internal bool <OnTcpUpdateTaskInfos>b__2(VeteranTaskInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass246_0 // TypeDefIndex: 27434
{

	// Fields
	public UIModelVeteran <>4__this; // 0x10
	public ulong veteranAccountId; // 0x18

	// Methods

	// RVA: 0x4DEFE04 Offset: 0x4DEFE04 VA: 0x4DEFE04
	public void .ctor() { }

	// RVA: 0x4DEFE0C Offset: 0x4DEFE0C VA: 0x4DEFE0C
	internal void <InviteVeteranFriendAfterGroupCreate>b__0() { }

	// RVA: 0x4DEFE30 Offset: 0x4DEFE30 VA: 0x4DEFE30
	internal void <InviteVeteranFriendAfterGroupCreate>b__1() { }
}
