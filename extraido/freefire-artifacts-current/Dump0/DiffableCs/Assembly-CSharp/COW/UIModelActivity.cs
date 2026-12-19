// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelActivity : UIBaseModel // TypeDefIndex: 25266
{

	// Fields
	private List<ActivityGroupDesc> m_ActivityGroupDescList; // 0x20
	private Dictionary<uint, List<ClientActivityDesc>> m_ActivityGroupIdDic; // 0x28
	private Dictionary<uint, List<ActivityGroupDesc>> m_ActivityGroupTypeDic; // 0x30
	private List<ActivityFestivalDesc> m_ActivityFestivalDescList; // 0x38
	private List<ActivityFestivalSortRuleDesc> m_SortRuleDescList; // 0x40
	private Dictionary<uint, uint> m_TableTypeWeightDict; // 0x48
	private Dictionary<uint, ActivityClientInfo> m_ActivityInfoDic; // 0x50
	private Dictionary<uint, string> m_ActivityInfoUpdateContextCache; // 0x58
	private Dictionary<uint, List<ActivenessReward>> m_ActivenessRewardsDic; // 0x60
	private Dictionary<uint, List<ClientActivityDesc>> m_ActivityListTypeIdDic; // 0x68
	private Dictionary<uint, ClientActivityDesc> m_BigEventTaskDescDict; // 0x70
	private HashSet<uint> m_BigEventTaskTypeSet; // 0x78
	private readonly HashSet<uint> m_NotValidActivityGroupSet; // 0x80
	private Dictionary<uint, List<ClientActivityDesc>> m_BigEventActivityDict; // 0x88
	private HashSet<uint> m_BigEventActivityTypeSet; // 0x90
	private Dictionary<uint, List<ClientActivityDesc>> m_SecretActivityGroupIdDict; // 0x98
	private List<ClientActivityDesc> m_ClientActivityTempList; // 0xA0
	private List<LocalEventEntranceDesc> m_LocalEventEntranceDescs; // 0xA8
	private LocalEventEntranceDesc m_LocalEventEntranceDesc; // 0xB0
	private const string ACT_READED_FORMAT = "Activity{0}";
	private const string ACT_FEATURES_READED_FORMAT = "ReturnFeatureId{0}";
	private const string ACT_GOTO_CLICK_FORMAT = "ActivityGotoClick{0}";
	private const string ACT_EXCHANGE_REDTIPS_FORMAT = "ActivityExchangeRedTips{0}";
	private const string HTTPActivityNoRewardsAvailable = "BR_ACTIVITY_NO_REWARDS_AVAILABLE";
	private const string HTTPActivityGetRewardsFailed = "BR_ACTIVITY_GET_REWARDS_FAILED";
	private const string PREFS_CLOSE_ACTIVITY_EXCHANGE_RED_TIPS = "CLOSE_ACTIVITY_EXCHANGE_RED_TIPS";
	public const string CONFIG_CONSTANT_TIME = "2029-01-01 23:59:59";
	public const ulong REMIND_TAG_SHOW_TIME = 259200;
	public const string ACT_BIND_DAILY = "ACT_BIND_DAILY_KEY";
	public const string ACT_READED_FORMAT_TIMESTAMP = "Activity{0}_ReadedTimestamp";
	private bool m_HasFirstRecharge; // 0xB8
	private bool m_HasSecondRecharge; // 0xB9
	private CSGetActivityDescRes m_ActivityDescRes; // 0xC0
	private CSGetActivityInfoRes m_ActivityInfoRes; // 0xC8
	private CSGetActivityFeaturesRes m_ReturnFeaturesRes; // 0xD0
	private ActivenessInfo m_ActivenessInfoRes; // 0xD8
	private WaitingResponseHandler m_WaitingHandler; // 0xE0
	public List<MatchResultTaskInfo> BigEventTaskHasProgress; // 0xE8
	private Dictionary<uint, AdvertDesc> m_HistoryPathAdDict; // 0xF0
	private List<ClientActivityDesc> m_ClientTriggerActivitys; // 0xF8
	private Dictionary<uint, Dictionary<string, ActivityTemplateDesc>> m_ActivityTemplateDict; // 0x100
	private string m_ActivityESportsWebData; // 0x108
	private List<ClientActivityDesc> m_ActivityESportsWebviewDescList; // 0x110
	private bool m_ActivityESportsWebRequesting; // 0x118
	private bool m_ActivityESportsWebDataLoaded; // 0x119
	private bool m_HasBindOTPActivityTrigger; // 0x11A
	private Dictionary<uint, uint> m_ActivityEventTabETipsType; // 0x120
	private Dictionary<uint, int> m_ActivityEventTabTipsNum; // 0x128
	[CompilerGenerated]
	private ulong <EasterActivityTodayExpireTime>k__BackingField; // 0x130
	public const int PropID_UpdateActivityInfo = 2;
	public const int PropID_GetActivityReward = 4;
	public const int PropID_UpdateActivityDesc = 8;
	public const int PropID_UpdateActivityDescFailed = 16;
	public const int PropID_UpdateActivityInfoFailed = 32;
	public const int PropID_ReunionFBInvited = 64;
	public const int PropID_MegaFestivalSignin = 128;
	public const int PropID_GetMegaFestivalAttendanceInfo = 256;
	public const int PropID_GetMegaFestivalItemInfo = 512;
	public const int PropID_UpdateActivenessInfo = 1024;
	public const int PropID_UpdateActivenessRewardsList = 2048;
	public const int PropID_GetActivenessTaskReward = 4096;
	public const int PropID_SingleActivityReaded = 8192;
	public const int PropID_Hint_Reset = 16384;
	public const int PropID_FestivalGetRewards = 32768;
	public const int PropID_GetMegaFestivalAttendanceInfoFailed = 65536;
	public const int PropID_GetActivityRewardFailed = 131072;
	public const int PropID_GetActivityRewardWithActivityID = 262144;
	public const int PropID_GetLocalActivity = 524288;
	public const int PropID_GetSignetProgressPercentum = 1048576;
	private Dictionary<int, TagConfig> TagConfigDict; // 0x138
	private bool m_IsSignedTodayMegaFestival; // 0x140
	[CompilerGenerated]
	private string <InviterUIDFromLink>k__BackingField; // 0x148
	[CompilerGenerated]
	private CSGetFestivalAttendanceInfoRes <MegaFestivalAttendanceInfo>k__BackingField; // 0x150
	[CompilerGenerated]
	private List<FestivalAttendanceItem> <MegaFestivalSigninAwards>k__BackingField; // 0x158
	[CompilerGenerated]
	private bool <HasGetMegaFestivalInfoSinceLogin>k__BackingField; // 0x160
	private ulong m_ToNextDailyReFreshTime; // 0x168
	private string PLAYER_PREFS_KEY_FRIEND_REUNION_INVITEE_ACTIVITIES; // 0x170
	private Dictionary<int, Dictionary<uint, int>> m_RedDots; // 0x178
	[CompilerGenerated]
	private ActivityGroupDesc <CurrentDisplayPaymentActivity>k__BackingField; // 0x180
	private List<ActivityGroupDesc> m_NormalTopUpEventDescList; // 0x188
	public const string FIRSTTOPUPEVENTKEY = "FIRSTTOPUPEVENTKEY_{0}";
	public const string TOPUPEVENTKEY = "TOPUPEVENTKEY_{0}_{1}";
	private const string EIGHT_OPEN_CLICK = "EightSigentFirstInAnim{0}";
	private const string EIGHT_DAILY_FIRST_IN = "EIGHT_DAILY_FIRST_IN";
	protected uint m_SignetProgressPercentNum; // 0x190

	// Properties
	public ActivityESportsDesc ActivityEsportsDesc { get; }
	public string ActivityESportsWebData { get; }
	public bool HasBindOTPActivityTrigger { get; set; }
	public ulong EasterActivityTodayExpireTime { get; set; }
	public bool HasDiamondBonusRecharge { get; }
	public bool HasFirstRecharge { get; set; }
	public bool HasSecondRecharge { get; set; }
	public bool HasShareImage { get; }
	public bool ShowFriendReunion { get; }
	public string InviterUIDFromLink { get; set; }
	public CSGetFestivalAttendanceInfoRes MegaFestivalAttendanceInfo { get; set; }
	public List<FestivalAttendanceItem> MegaFestivalSigninAwards { get; set; }
	public bool HasGetMegaFestivalInfoSinceLogin { get; set; }
	public IEnumerable<ActivityGroupDesc> ActivityGroupDescList { get; }
	public ActivityGroupDesc CurrentDisplayPaymentActivity { get; set; }
	public bool IsActivityESportsWebRequesting { get; }

	// Methods

	// RVA: 0x45EE8C8 Offset: 0x45EE8C8 VA: 0x45EE8C8
	public ActivityESportsDesc get_ActivityEsportsDesc() { }

	// RVA: 0x45EE938 Offset: 0x45EE938 VA: 0x45EE938
	public bool IsActivityESportsEnabled() { }

	// RVA: 0x45EEA1C Offset: 0x45EEA1C VA: 0x45EEA1C
	public string get_ActivityESportsWebData() { }

	// RVA: 0x45EEA7C Offset: 0x45EEA7C VA: 0x45EEA7C
	public bool get_HasBindOTPActivityTrigger() { }

	// RVA: 0x45EEAD4 Offset: 0x45EEAD4 VA: 0x45EEAD4
	public void set_HasBindOTPActivityTrigger(bool value) { }

	[CompilerGenerated]
	// RVA: 0x45EEB34 Offset: 0x45EEB34 VA: 0x45EEB34
	public ulong get_EasterActivityTodayExpireTime() { }

	[CompilerGenerated]
	// RVA: 0x45EEB3C Offset: 0x45EEB3C VA: 0x45EEB3C
	private void set_EasterActivityTodayExpireTime(ulong value) { }

	// RVA: 0x45EEB44 Offset: 0x45EEB44 VA: 0x45EEB44
	public TagConfig GetActivityTagConfigByEvent(EEventTag eEvent) { }

	// RVA: 0x45EEC00 Offset: 0x45EEC00 VA: 0x45EEC00
	public bool get_HasDiamondBonusRecharge() { }

	// RVA: 0x45EEE84 Offset: 0x45EEE84 VA: 0x45EEE84
	public bool get_HasFirstRecharge() { }

	// RVA: 0x45EEEE4 Offset: 0x45EEEE4 VA: 0x45EEEE4
	private void set_HasFirstRecharge(bool value) { }

	// RVA: 0x45EEFAC Offset: 0x45EEFAC VA: 0x45EEFAC
	public bool get_HasSecondRecharge() { }

	// RVA: 0x45EF004 Offset: 0x45EF004 VA: 0x45EF004
	private void set_HasSecondRecharge(bool value) { }

	// RVA: 0x45EF064 Offset: 0x45EF064 VA: 0x45EF064
	public bool get_HasShareImage() { }

	// RVA: 0x45EF550 Offset: 0x45EF550 VA: 0x45EF550
	public bool get_ShowFriendReunion() { }

	[CompilerGenerated]
	// RVA: 0x45EFE70 Offset: 0x45EFE70 VA: 0x45EFE70
	public string get_InviterUIDFromLink() { }

	[CompilerGenerated]
	// RVA: 0x45EFE78 Offset: 0x45EFE78 VA: 0x45EFE78
	public void set_InviterUIDFromLink(string value) { }

	[CompilerGenerated]
	// RVA: 0x45EFE84 Offset: 0x45EFE84 VA: 0x45EFE84
	public CSGetFestivalAttendanceInfoRes get_MegaFestivalAttendanceInfo() { }

	[CompilerGenerated]
	// RVA: 0x45EFE8C Offset: 0x45EFE8C VA: 0x45EFE8C
	private void set_MegaFestivalAttendanceInfo(CSGetFestivalAttendanceInfoRes value) { }

	[CompilerGenerated]
	// RVA: 0x45EFE98 Offset: 0x45EFE98 VA: 0x45EFE98
	public List<FestivalAttendanceItem> get_MegaFestivalSigninAwards() { }

	[CompilerGenerated]
	// RVA: 0x45EFEA0 Offset: 0x45EFEA0 VA: 0x45EFEA0
	private void set_MegaFestivalSigninAwards(List<FestivalAttendanceItem> value) { }

	[CompilerGenerated]
	// RVA: 0x45EFEAC Offset: 0x45EFEAC VA: 0x45EFEAC
	public bool get_HasGetMegaFestivalInfoSinceLogin() { }

	[CompilerGenerated]
	// RVA: 0x45EFEB4 Offset: 0x45EFEB4 VA: 0x45EFEB4
	private void set_HasGetMegaFestivalInfoSinceLogin(bool value) { }

	// RVA: 0x45EFEBC Offset: 0x45EFEBC VA: 0x45EFEBC Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x45F02E8 Offset: 0x45F02E8 VA: 0x45F02E8
	public void UpdateEasterActivityTodayExpireTime() { }

	// RVA: 0x45F04C8 Offset: 0x45F04C8 VA: 0x45F04C8
	public bool ActivityDescDataFetched() { }

	// RVA: 0x45F0528 Offset: 0x45F0528 VA: 0x45F0528
	public bool HasActivityInfoData() { }

	// RVA: 0x45F0588 Offset: 0x45F0588 VA: 0x45F0588
	public bool HasMegaAttendanceInfoData() { }

	// RVA: 0x45F05E8 Offset: 0x45F05E8 VA: 0x45F05E8
	public bool HasActivityFeaturesResData() { }

	// RVA: 0x45F0688 Offset: 0x45F0688 VA: 0x45F0688
	public List<ActivityFeaturesDesc> GetActivityFeatures() { }

	// RVA: 0x45F06F8 Offset: 0x45F06F8 VA: 0x45F06F8
	public IEnumerable<ActivityGroupDesc> get_ActivityGroupDescList() { }

	// RVA: 0x45F0750 Offset: 0x45F0750 VA: 0x45F0750
	public HttpRequest RequestActivityDesc(float timeout = 0, HttpManager.Priority priority = 0) { }

	// RVA: 0x45F0A7C Offset: 0x45F0A7C VA: 0x45F0A7C
	public HttpRequest RequestReturnerFeaturesDesc(ActivityFestivalDesc desc, float timeout = 0, HttpManager.Priority priority = 0) { }

	// RVA: 0x45F0DC4 Offset: 0x45F0DC4 VA: 0x45F0DC4 Slot: 5
	public override void NotifyDataChanged(uint propID, object[] param) { }

	// RVA: 0x45F0A38 Offset: 0x45F0A38 VA: 0x45F0A38
	public static EActivity.Platform ActivityPlatform() { }

	// RVA: 0x45F0E4C Offset: 0x45F0E4C VA: 0x45F0E4C
	private void ClearActivityDesc() { }

	// RVA: 0x45F1258 Offset: 0x45F1258 VA: 0x45F1258
	public void ProcessAllActivityDescs(HttpManager.EHttpChannel channel = 0, bool notifyChange = true) { }

	// RVA: 0x45F274C Offset: 0x45F274C VA: 0x45F274C
	private void ProcessGroupDesc(ActivityGroupDesc groupDesc) { }

	// RVA: 0x45F2860 Offset: 0x45F2860 VA: 0x45F2860
	private void ProcessActivityGroupDesc(List<ClientActivityDesc> activityDescList) { }

	// RVA: 0x45F3708 Offset: 0x45F3708 VA: 0x45F3708
	public List<ActivityInteractionDesc> GetActivityInteractions(uint activityId) { }

	// RVA: 0x45F3A0C Offset: 0x45F3A0C VA: 0x45F3A0C
	private void OnActivityFeaturesDescResponse(HttpErrorCode errorCode, object obj) { }

	// RVA: 0x45F3F48 Offset: 0x45F3F48 VA: 0x45F3F48
	public void OnActivityDescResponse(HttpErrorCode errorCode, object obj) { }

	// RVA: 0x45F419C Offset: 0x45F419C VA: 0x45F419C
	public ClientActivityDesc GetSecretDescByGroupIdAndSubType(uint groupId, EActivity.SubType subType) { }

	// RVA: 0x45F4384 Offset: 0x45F4384 VA: 0x45F4384
	public bool IsInValidLevel(ClientActivityDesc desc) { }

	// RVA: 0x45F4490 Offset: 0x45F4490 VA: 0x45F4490
	public bool IsValidGroup(uint groupId, bool showTips = true) { }

	// RVA: 0x45F4770 Offset: 0x45F4770 VA: 0x45F4770
	public ClientActivityDesc GetActivityByGroup(uint groupId) { }

	// RVA: 0x45F487C Offset: 0x45F487C VA: 0x45F487C
	public HttpRequest RequestActivityInfo(float timeout = 0, bool forceUpdate = false, HttpManager.Priority priority = 0) { }

	// RVA: 0x45F4988 Offset: 0x45F4988 VA: 0x45F4988
	public void OnActivityInfoResponse(HttpErrorCode errorCode, CSGetActivityInfoRes obj, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x45F4C00 Offset: 0x45F4C00 VA: 0x45F4C00
	public void UpdateActivityInfos(List<ActivityInfo> activityInfos, bool notify = true, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x45F4EC8 Offset: 0x45F4EC8 VA: 0x45F4EC8
	public void SaveData() { }

	// RVA: 0x45F4F98 Offset: 0x45F4F98 VA: 0x45F4F98
	public void LoadData() { }

	// RVA: 0x45F5080 Offset: 0x45F5080 VA: 0x45F5080 Slot: 12
	protected override void OnSceneChange(object[] data) { }

	[IDTag(1)]
	// RVA: 0x45F52AC Offset: 0x45F52AC VA: 0x45F52AC
	public void RequestActivityAward(uint activityid, bool bigPriceControlCommonRewardWnd = false, bool showRewardWindow = true, UICommonRewardWndController.WndStyleEnum style = 0, bool childKeepStyle = false, Action onSuccess, int exchangeTimes = 1, bool protectBPCards = false, ActivityMultiCdtValueInfo multiCdtValueInfo) { }

	// RVA: 0x45F5850 Offset: 0x45F5850 VA: 0x45F5850
	public void RequestActivityAwardInGameScene(uint activityid) { }

	[IDTag(0)]
	// RVA: 0x45F5AFC Offset: 0x45F5AFC VA: 0x45F5AFC
	public void RequestActivityAward(uint[] activityid, bool bigPriceControlCommonRewardWnd = false, bool showRewardWindow = true, UICommonRewardWndController.WndStyleEnum style = 0, bool childKeepStyle = false, Action onSuccess, List<ActivityMultiCdtValueInfo> multiCdtValueInfos) { }

	// RVA: 0x45F55DC Offset: 0x45F55DC VA: 0x45F55DC
	private void SendActivityAwardRequest(CSGetActivityRewardsReq req, uint[] activityid, bool bigPriceControlCommonRewardWnd = false, bool showRewardWindow = true, UICommonRewardWndController.WndStyleEnum style = 0, bool childKeepStyle = false, Action onSuccess, bool protectBPCards = false) { }

	// RVA: 0x45F5CB0 Offset: 0x45F5CB0 VA: 0x45F5CB0
	public void NotifyActivityUpdate(List<ActivityUpdateInfo> updateInfos, bool updateByHTTP = false) { }

	// RVA: 0x45F6754 Offset: 0x45F6754 VA: 0x45F6754
	public void ClearBigEventMatchresultTask() { }

	// RVA: 0x45F646C Offset: 0x45F646C VA: 0x45F646C
	public ClientActivityDesc GetBigEventDescByID(uint activityID) { }

	// RVA: 0x45EF470 Offset: 0x45EF470 VA: 0x45EF470
	public ActivityClientInfo GetActicityInfo(uint activityid) { }

	// RVA: 0x45F683C Offset: 0x45F683C VA: 0x45F683C
	public ActivityRewardLimitDesc GetActivityRewardLimitDesc(uint limitId) { }

	// RVA: 0x45F6944 Offset: 0x45F6944 VA: 0x45F6944
	public ActivenessInfo GetActivenessInfo() { }

	// RVA: 0x45F0288 Offset: 0x45F0288 VA: 0x45F0288
	public void ResetActivenessTaskAndReward() { }

	// RVA: 0x45F699C Offset: 0x45F699C VA: 0x45F699C
	public EActivity.State GetActivityListState(List<ClientActivityDesc> list) { }

	// RVA: 0x45F6CE0 Offset: 0x45F6CE0 VA: 0x45F6CE0
	public EActivity.State GetActivityListStateWithTime(List<ClientActivityDesc> list) { }

	// RVA: 0x45F6F20 Offset: 0x45F6F20 VA: 0x45F6F20
	public int GetExchangeActivityLeftTimes(ClientActivityDesc desc) { }

	[IDTag(1)]
	// RVA: 0x45EF3B8 Offset: 0x45EF3B8 VA: 0x45EF3B8
	public bool IsInActivePeriod(ActivityGroupDesc group) { }

	[IDTag(1)]
	// RVA: 0x45F7014 Offset: 0x45F7014 VA: 0x45F7014
	public bool IsInShowPeriod(ClientActivityDesc desc) { }

	[IDTag(0)]
	// RVA: 0x45F70D0 Offset: 0x45F70D0 VA: 0x45F70D0
	public bool IsInShowPeriod(ActivityGroupDesc desc) { }

	[IDTag(0)]
	// RVA: 0x45F718C Offset: 0x45F718C VA: 0x45F718C
	public bool IsInActivePeriod(ClientActivityDesc desc) { }

	[IDTag(0)]
	// RVA: 0x45F7258 Offset: 0x45F7258 VA: 0x45F7258
	public bool IsInPreviewPeriod(ActivityGroupDesc group) { }

	[IDTag(1)]
	// RVA: 0x45F7380 Offset: 0x45F7380 VA: 0x45F7380
	public bool IsInPreviewPeriod(ClientActivityDesc group) { }

	// RVA: 0x45F74AC Offset: 0x45F74AC VA: 0x45F74AC
	public bool IsInPreLoginPeriod(uint groupid) { }

	// RVA: 0x45F76A8 Offset: 0x45F76A8 VA: 0x45F76A8
	public bool IsInRemindPeriod(ActivityGroupDesc group) { }

	// RVA: 0x45F7590 Offset: 0x45F7590 VA: 0x45F7590
	public ActivityGroupDesc GetActivityGroupDesc(uint groupid) { }

	[IDTag(0)]
	// RVA: 0x45F7764 Offset: 0x45F7764 VA: 0x45F7764
	public List<ActivityGroupDesc> GetActivityGroupDescs(EEventType eventType) { }

	// RVA: 0x45F2C70 Offset: 0x45F2C70 VA: 0x45F2C70
	public bool HasFriendReunionActivity() { }

	// RVA: 0x45F7A08 Offset: 0x45F7A08 VA: 0x45F7A08
	public ActivityGroupDesc GetFriendReunionActivityDesc() { }

	[IDTag(1)]
	// RVA: 0x45F7B90 Offset: 0x45F7B90 VA: 0x45F7B90
	public List<ActivityGroupDesc> GetActivityGroupDescs(EEventType eventType, EActivity.SubType subType) { }

	[IDTag(2)]
	// RVA: 0x45F7E54 Offset: 0x45F7E54 VA: 0x45F7E54
	public List<ActivityGroupDesc> GetActivityGroupDescs(EventEntryType entry, EEventType eventType) { }

	// RVA: 0x45F8304 Offset: 0x45F8304 VA: 0x45F8304
	public List<ClientActivityDesc> GetActivityDescList(uint groupid) { }

	// RVA: 0x45F83F0 Offset: 0x45F83F0 VA: 0x45F83F0
	public List<ClientActivityDesc> GetActivityDescListByType(uint groupid, uint eEventType, EActivity.CircleType circle_type) { }

	// RVA: 0x45F86F4 Offset: 0x45F86F4 VA: 0x45F86F4
	public bool IsActivityGroupHasState(uint groupID, EActivity.State state) { }

	// RVA: 0x45F88D4 Offset: 0x45F88D4 VA: 0x45F88D4
	public int GetEasterRedDotNum() { }

	// RVA: 0x45F9220 Offset: 0x45F9220 VA: 0x45F9220
	public int GetOverviewRedDotNum() { }

	// RVA: 0x45F95C4 Offset: 0x45F95C4 VA: 0x45F95C4
	public bool IsOverviewActivityRedDotValid(ClientActivityDesc activity) { }

	// RVA: 0x45F98D4 Offset: 0x45F98D4 VA: 0x45F98D4
	public int GetExchangeActivityCanExchageNum(ActivityGroupDesc groupDesc) { }

	// RVA: 0x45F9B58 Offset: 0x45F9B58 VA: 0x45F9B58
	public int GetNewOverViewRedNum(ActivityGroupDesc groupDesc) { }

	// RVA: 0x45F9D94 Offset: 0x45F9D94 VA: 0x45F9D94
	public int GetInteractiveActivityRedNum(ActivityGroupDesc groupDesc) { }

	// RVA: 0x45F9CE4 Offset: 0x45F9CE4 VA: 0x45F9CE4
	public bool GetNewOverViewRed(ClientActivityDesc activityDesc) { }

	// RVA: 0x45FA1F8 Offset: 0x45FA1F8 VA: 0x45FA1F8
	public bool IsActicityFinished(uint activityId) { }

	// RVA: 0x45F8FB8 Offset: 0x45F8FB8 VA: 0x45F8FB8
	public bool ExchangeActivityCanExchange(uint activityId) { }

	// RVA: 0x45FA680 Offset: 0x45FA680 VA: 0x45FA680
	public bool ExchangeActivityNoExchangeByUniqueItem(uint activityId) { }

	// RVA: 0x45FA518 Offset: 0x45FA518 VA: 0x45FA518
	public bool ExchangeActivityItemCountEnough(ClientActivityDesc desc) { }

	// RVA: 0x45F9AF4 Offset: 0x45F9AF4 VA: 0x45F9AF4
	private static bool IsExchangeActivityType(uint activityType) { }

	// RVA: 0x45FA87C Offset: 0x45FA87C VA: 0x45FA87C
	private bool IsExchangeActivityDescCompleted(ClientActivityDesc desc) { }

	// RVA: 0x45FA920 Offset: 0x45FA920 VA: 0x45FA920
	private bool IsExchangeRowCompleted(List<ClientActivityDesc> rowList) { }

	// RVA: 0x45FAAC0 Offset: 0x45FAAC0 VA: 0x45FAAC0
	private bool IsExchangeActivityListAwarded(List<ClientActivityDesc> activityList) { }

	// RVA: 0x45FAEC4 Offset: 0x45FAEC4 VA: 0x45FAEC4
	private bool IsNormalActivityListAwarded(List<ClientActivityDesc> activityList) { }

	// RVA: 0x45FB2F0 Offset: 0x45FB2F0 VA: 0x45FB2F0
	private bool IsMixedActivityListAwarded(List<ClientActivityDesc> activityList) { }

	// RVA: 0x45FB544 Offset: 0x45FB544 VA: 0x45FB544
	private bool IsExchangeGroupAwarded(ActivityGroupDesc group) { }

	// RVA: 0x45FA3F8 Offset: 0x45FA3F8 VA: 0x45FA3F8
	public bool IsActivityInForecastTime(uint activityId) { }

	// RVA: 0x45F4E2C Offset: 0x45F4E2C VA: 0x45F4E2C
	private void UpdateExtraInfo(bool tcpNotify = false) { }

	// RVA: 0x45FB788 Offset: 0x45FB788 VA: 0x45FB788
	private void UpdateShowActivityDescGroup() { }

	// RVA: 0x45FBAE8 Offset: 0x45FBAE8 VA: 0x45FBAE8
	public void UpdateActivityTipsNum() { }

	// RVA: 0x45FD80C Offset: 0x45FD80C VA: 0x45FD80C
	public void CloseExchangeRedTips(uint activity_id) { }

	// RVA: 0x45FD924 Offset: 0x45FD924 VA: 0x45FD924
	public void OpenExchangeRedTips(uint activity_id) { }

	// RVA: 0x45F8EA0 Offset: 0x45F8EA0 VA: 0x45F8EA0
	public bool IsExchangeRedTipsClosed(uint activity_id) { }

	// RVA: 0x45FDA3C Offset: 0x45FDA3C VA: 0x45FDA3C
	public int ReleaseNotesTipsNum() { }

	// RVA: 0x45F3EA0 Offset: 0x45F3EA0 VA: 0x45F3EA0
	public int RefreshReturnFeatureTipsNum() { }

	// RVA: 0x45FDAF0 Offset: 0x45FDAF0 VA: 0x45FDAF0
	public int ActivityTopTabTipsNum(EventTabType tabType) { }

	// RVA: 0x45FDC88 Offset: 0x45FDC88 VA: 0x45FDC88
	public int ReturnFeaturesTabTipsNum() { }

	// RVA: 0x45FEB54 Offset: 0x45FEB54 VA: 0x45FEB54
	public int GetActivityTipsNumForThirdTab(List<ClientActivityDesc> activityList) { }

	// RVA: 0x45FD180 Offset: 0x45FD180 VA: 0x45FD180
	public int ActivityGroupTipsNum(ActivityGroupDesc group) { }

	// RVA: 0x45FFB6C Offset: 0x45FFB6C VA: 0x45FFB6C
	public AdvertDesc GetHistoryPatchAdDesc(uint activityId) { }

	// RVA: 0x45FFEA0 Offset: 0x45FFEA0 VA: 0x45FFEA0
	private bool ProcessPathAdDict(string language, List<AdvertDesc> adDescs) { }

	// RVA: 0x45FF088 Offset: 0x45FF088 VA: 0x45FF088
	private int GetNormalActivityRedNum(List<ClientActivityDesc> activityList) { }

	// RVA: 0x45FF680 Offset: 0x45FF680 VA: 0x45FF680
	public int GetScoreProgressRedNum(List<ClientActivityDesc> activityList) { }

	// RVA: 0x45FF88C Offset: 0x45FF88C VA: 0x45FF88C
	public int GetBindPlatformAndOTPRedNum(List<ClientActivityDesc> activityList) { }

	[IDTag(0)]
	// RVA: 0x45FECD0 Offset: 0x45FECD0 VA: 0x45FECD0
	public bool FestivalActivityAvailble(ActivityGroupDesc group) { }

	[IDTag(1)]
	// RVA: 0x4600594 Offset: 0x4600594 VA: 0x4600594
	public bool FestivalActivityAvailble(List<ClientActivityDesc> descs) { }

	// RVA: 0x45FC2A0 Offset: 0x45FC2A0 VA: 0x45FC2A0
	private void UpdateFirstRecharge() { }

	// RVA: 0x45FC720 Offset: 0x45FC720 VA: 0x45FC720
	private void UpdateSecondRecharge() { }

	// RVA: 0x4600768 Offset: 0x4600768 VA: 0x4600768
	public EQuestState GetActivityGroupState(EEventType eventType) { }

	// RVA: 0x4600AD0 Offset: 0x4600AD0 VA: 0x4600AD0
	private List<uint> _GetDisplayedFriendReunionInviteeActivities() { }

	// RVA: 0x4600CF4 Offset: 0x4600CF4 VA: 0x4600CF4
	private void _SetDisplayedFriendReunionInviteeActivities(List<uint> group_ids) { }

	// RVA: 0x4600F14 Offset: 0x4600F14 VA: 0x4600F14
	public void OnFriendReunionInviteeActivityDisplayed(ActivityGroupDesc desc) { }

	// RVA: 0x46010B8 Offset: 0x46010B8 VA: 0x46010B8
	public bool ShowTipsForFriendReunionInviteeActivity(ActivityGroupDesc desc) { }

	// RVA: 0x4601190 Offset: 0x4601190 VA: 0x4601190
	public bool ShowInviterInputForFriendReunionInviteeActivity(ActivityGroupDesc desc) { }

	// RVA: 0x46013CC Offset: 0x46013CC VA: 0x46013CC
	public bool IsFriendReunionInviteeActivityGained(ActivityGroupDesc desc) { }

	// RVA: 0x460159C Offset: 0x460159C VA: 0x460159C
	public bool ShouldShowFriendReunionFor(FriendAccountInfo friend) { }

	// RVA: 0x4601724 Offset: 0x4601724 VA: 0x4601724
	public bool CheckFriendReunionActivityShow() { }

	// RVA: 0x45EFB14 Offset: 0x45EFB14 VA: 0x45EFB14
	public void InspectFriendReunionInviteeActivity(ActivityGroupDesc desc, out bool show, out int tips) { }

	// RVA: 0x45EFD14 Offset: 0x45EFD14 VA: 0x45EFD14
	public void InspectFriendReunionInviterActivity(ActivityGroupDesc desc, out bool show, out int tips) { }

	// RVA: 0x4601B00 Offset: 0x4601B00 VA: 0x4601B00
	public void SendFriendReunion(ulong inviterID, uint activityID, bool isFriend, uint subType) { }

	// RVA: 0x45FF498 Offset: 0x45FF498 VA: 0x45FF498
	public int GetRedDot(EEventType eventType, uint group_id) { }

	// RVA: 0x4601D1C Offset: 0x4601D1C VA: 0x4601D1C
	private void ClearRedDot(EEventType eventType) { }

	// RVA: 0x4601E74 Offset: 0x4601E74 VA: 0x4601E74
	private void SetRedDot(EEventType eventType, uint group_id, int num) { }

	// RVA: 0x4601FF0 Offset: 0x4601FF0 VA: 0x4601FF0
	private int CalcRedDots(EEventType eventType) { }

	[CompilerGenerated]
	// RVA: 0x46023DC Offset: 0x46023DC VA: 0x46023DC
	public ActivityGroupDesc get_CurrentDisplayPaymentActivity() { }

	[CompilerGenerated]
	// RVA: 0x46023E4 Offset: 0x46023E4 VA: 0x46023E4
	private void set_CurrentDisplayPaymentActivity(ActivityGroupDesc value) { }

	// RVA: 0x45FC82C Offset: 0x45FC82C VA: 0x45FC82C
	private void UpdatePaymentActivity() { }

	// RVA: 0x45FCAB8 Offset: 0x45FCAB8 VA: 0x45FCAB8
	private void UpdatePaymentTotal() { }

	// RVA: 0x45FCB5C Offset: 0x45FCB5C VA: 0x45FCB5C
	private void UpdateOptionalDownloadRewarded(bool tcpNotify = false) { }

	// RVA: 0x45F9F40 Offset: 0x45F9F40 VA: 0x45F9F40
	public bool IsNewActivity(uint groupid) { }

	// RVA: 0x4602630 Offset: 0x4602630 VA: 0x4602630
	public bool IsNewLocalActivity() { }

	// RVA: 0x46023F0 Offset: 0x46023F0 VA: 0x46023F0
	public bool IsActivityUseInterval(uint activity) { }

	// RVA: 0x4602460 Offset: 0x4602460 VA: 0x4602460
	public uint GetActivityReddotRefreshIntervalDays(uint groupid) { }

	// RVA: 0x46028B4 Offset: 0x46028B4 VA: 0x46028B4
	public uint GetLocalActivityReddotRefreshIntervalDays() { }

	// RVA: 0x4602548 Offset: 0x4602548 VA: 0x4602548
	public long GetActivityStartTime(uint groupid) { }

	// RVA: 0x46029B8 Offset: 0x46029B8 VA: 0x46029B8
	public long GetLocalActivityStartTime(uint event_id) { }

	// RVA: 0x4602A74 Offset: 0x4602A74 VA: 0x4602A74
	public void SetActivityReadedTimestamp(uint activity) { }

	// RVA: 0x4602BCC Offset: 0x4602BCC VA: 0x4602BCC
	public void SetGroupReadedTimestamp(uint groupid) { }

	// RVA: 0x45FEA04 Offset: 0x45FEA04 VA: 0x45FEA04
	public bool IsNewReturenFeature(uint featureId) { }

	// RVA: 0x4602D24 Offset: 0x4602D24 VA: 0x4602D24
	public void SetActivityReaded(uint groupid) { }

	// RVA: 0x4602E48 Offset: 0x4602E48 VA: 0x4602E48
	public void SetSingleActivityReaded(uint activity) { }

	// RVA: 0x4602F6C Offset: 0x4602F6C VA: 0x4602F6C
	public void SetLocalActivityReaded() { }

	// RVA: 0x4603018 Offset: 0x4603018 VA: 0x4603018
	public void SetReturnFeatureReaded(uint featureId) { }

	// RVA: 0x45F97C4 Offset: 0x45F97C4 VA: 0x45F97C4
	public bool IsSingleActivityGotoUnClicked(uint activityId) { }

	// RVA: 0x4603138 Offset: 0x4603138 VA: 0x4603138
	public void SetSingleActivityGotoClicked(uint activityId) { }

	// RVA: 0x46032F8 Offset: 0x46032F8 VA: 0x46032F8
	public bool IsActivityGotoUnClicked(uint groupid) { }

	// RVA: 0x4603408 Offset: 0x4603408 VA: 0x4603408
	public void SetActivityGotoClicked(uint groupid) { }

	// RVA: 0x45F62D8 Offset: 0x45F62D8 VA: 0x45F62D8
	public ClientActivityDesc GetActivityDesc(uint activityid) { }

	// RVA: 0x4603520 Offset: 0x4603520 VA: 0x4603520
	public List<uint> GetUnFinishedClientTriggerActivityByGopos(EV2NavigationPageType gopos) { }

	// RVA: 0x460388C Offset: 0x460388C VA: 0x460388C
	public uint GetTableTypeWeight(uint tableType) { }

	[IDTag(0)]
	// RVA: 0x4603950 Offset: 0x4603950 VA: 0x4603950
	public ActivityFestivalDesc GetFestivalDesc(EventTabType type) { }

	[IDTag(1)]
	// RVA: 0x4603C30 Offset: 0x4603C30 VA: 0x4603C30
	public ActivityFestivalDesc GetFestivalDesc(uint groupId, uint affiliateTab) { }

	[IDTag(0)]
	// RVA: 0x4603D7C Offset: 0x4603D7C VA: 0x4603D7C
	public ActivityTemplateDesc GetTemplateConfig(uint groupId, string configKey) { }

	[IDTag(0)]
	// RVA: 0x4603E88 Offset: 0x4603E88 VA: 0x4603E88
	public string GetTemplateParam(uint groupId, string configKey, int paramIndex = 1) { }

	[IDTag(0)]
	// RVA: 0x4603F84 Offset: 0x4603F84 VA: 0x4603F84
	public bool GetTemplateParamBool(uint groupId, string configKey) { }

	[IDTag(0)]
	// RVA: 0x4604080 Offset: 0x4604080 VA: 0x4604080
	public string GetTemplateCdnUrl(uint groupId, string configKey, int paramIndex = 1) { }

	[IDTag(0)]
	// RVA: 0x4604164 Offset: 0x4604164 VA: 0x4604164
	public bool HasTemplateCdnUrl(uint groupId, string configKey, int paramIndex = 1) { }

	[IDTag(0)]
	// RVA: 0x46041FC Offset: 0x46041FC VA: 0x46041FC
	public string GetTemplateLocStr(uint groupId, string configKey, int paramIndex = 1) { }

	[IDTag(0)]
	// RVA: 0x4604344 Offset: 0x4604344 VA: 0x4604344
	public string GetTemplateLocStrFormat(uint groupId, string configKey, object[] args) { }

	[IDTag(0)]
	// RVA: 0x46044CC Offset: 0x46044CC VA: 0x46044CC
	public uint GetTemplateParamUInt(uint groupId, string configKey, int paramIndex = 1, uint defaultValue = 0) { }

	[IDTag(0)]
	// RVA: 0x46045B4 Offset: 0x46045B4 VA: 0x46045B4
	public int GetTemplateParamInt(uint groupId, string configKey, int paramIndex = 1, int defaultValue = 0) { }

	[IDTag(1)]
	// RVA: 0x460469C Offset: 0x460469C VA: 0x460469C
	public ActivityTemplateDesc GetTemplateConfig(uint groupId, EActivityTemplateConfigKey configKey) { }

	[IDTag(1)]
	// RVA: 0x4604774 Offset: 0x4604774 VA: 0x4604774
	public string GetTemplateParam(uint groupId, EActivityTemplateConfigKey configKey, int paramIndex = 1) { }

	[IDTag(1)]
	// RVA: 0x460485C Offset: 0x460485C VA: 0x460485C
	public bool GetTemplateParamBool(uint groupId, EActivityTemplateConfigKey configKey) { }

	[IDTag(1)]
	// RVA: 0x4604934 Offset: 0x4604934 VA: 0x4604934
	public string GetTemplateCdnUrl(uint groupId, EActivityTemplateConfigKey configKey, int paramIndex = 1) { }

	[IDTag(1)]
	// RVA: 0x4604A1C Offset: 0x4604A1C VA: 0x4604A1C
	public bool HasTemplateCdnUrl(uint groupId, EActivityTemplateConfigKey configKey, int paramIndex = 1) { }

	[IDTag(1)]
	// RVA: 0x4604B64 Offset: 0x4604B64 VA: 0x4604B64
	public string GetTemplateLocStr(uint groupId, EActivityTemplateConfigKey configKey, int paramIndex = 1) { }

	[IDTag(1)]
	// RVA: 0x4604C54 Offset: 0x4604C54 VA: 0x4604C54
	public string GetTemplateLocStrFormat(uint groupId, EActivityTemplateConfigKey configKey, object[] args) { }

	[IDTag(1)]
	// RVA: 0x4604D44 Offset: 0x4604D44 VA: 0x4604D44
	public uint GetTemplateParamUInt(uint groupId, EActivityTemplateConfigKey configKey, int paramIndex = 1, uint defaultValue = 0) { }

	[IDTag(1)]
	// RVA: 0x4604E40 Offset: 0x4604E40 VA: 0x4604E40
	public int GetTemplateParamInt(uint groupId, EActivityTemplateConfigKey configKey, int paramIndex = 1, int defaultValue = 0) { }

	// RVA: 0x45FDE54 Offset: 0x45FDE54 VA: 0x45FDE54
	public List<ActivityGroupDesc> GetActivityGroupDescList(EventTabType type) { }

	// RVA: 0x4604F3C Offset: 0x4604F3C VA: 0x4604F3C Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4604F9C Offset: 0x4604F9C VA: 0x4604F9C
	public void ProcessLocalEventInfo(List<LocalEventEntranceDesc> localEventEntranceDescs) { }

	// RVA: 0x4605170 Offset: 0x4605170 VA: 0x4605170
	public bool IsLocalActivityOpen() { }

	// RVA: 0x4602958 Offset: 0x4602958 VA: 0x4602958
	public LocalEventEntranceDesc GetCurLocalEventEntranceDesc() { }

	// RVA: 0x46053BC Offset: 0x46053BC VA: 0x46053BC
	public HttpRequest GetMegaFestivalAttendanceInfo(bool silence = false, HttpManager.Priority priority = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4605630 Offset: 0x4605630 VA: 0x4605630
	public void ClaimMegaFestivalItem(uint id) { }

	// RVA: 0x46058E4 Offset: 0x46058E4 VA: 0x46058E4
	public bool CheckIsNeedAutoSignMegaFestival() { }

	// RVA: 0x46059A0 Offset: 0x46059A0 VA: 0x46059A0
	public void MegaFestivalAutoSignin() { }

	// RVA: 0x4605C0C Offset: 0x4605C0C VA: 0x4605C0C
	public int GetNowDaysSinceMegaFestivalStartDay() { }

	[IDTag(0)]
	// RVA: 0x4605D2C Offset: 0x4605D2C VA: 0x4605D2C
	public static EventEntryType GetEventEntryType(EventTabType tabType) { }

	[IDTag(1)]
	// RVA: 0x45F8130 Offset: 0x45F8130 VA: 0x45F8130
	public static EventEntryType GetEventEntryType(int tabType) { }

	// RVA: 0x4605DB0 Offset: 0x4605DB0 VA: 0x4605DB0
	public void RequestClientActivityTrigger(uint activityId) { }

	// RVA: 0x4605F50 Offset: 0x4605F50 VA: 0x4605F50
	public void RequestClientActivityTriggerWithEventType(uint activityId, uint eventType) { }

	// RVA: 0x46060F4 Offset: 0x46060F4 VA: 0x46060F4
	public bool NavigateActivityByGoPos(uint activityID, UINavigationUtil.UINavigationFrom from, string fromInfo = "", string toInfo = "") { }

	[IDTag(1)]
	// RVA: 0x460639C Offset: 0x460639C VA: 0x460639C
	public static bool TryBuildWorkshopDetailNavigateInfo(ClientActivityDesc activityDesc, out string fromInfo) { }

	[IDTag(0)]
	// RVA: 0x4606430 Offset: 0x4606430 VA: 0x4606430
	public static bool TryBuildWorkshopDetailNavigateInfo(ClientActivityDesc activityDesc, uint gosPos, string subGosPos, out string fromInfo, out string workshopCode) { }

	// RVA: 0x4606768 Offset: 0x4606768 VA: 0x4606768
	public ClientActivityDesc GetBigEventTaskDescById(uint activityID) { }

	// RVA: 0x460682C Offset: 0x460682C VA: 0x460682C
	public ClientActivityDesc GetBigEventActivityDescByTwoType(EEventType type, EActivity.SubType subType) { }

	// RVA: 0x46069BC Offset: 0x46069BC VA: 0x46069BC
	public List<ClientActivityDesc> GetBigEventSortedDescListByTwoType(EEventType type, EActivity.SubType subType) { }

	// RVA: 0x4606CC4 Offset: 0x4606CC4 VA: 0x4606CC4
	public void ProcesssNormalTopUpEvent() { }

	// RVA: 0x45FCDFC Offset: 0x45FCDFC VA: 0x45FCDFC
	public void UpdateTopUpEventRedDotTips() { }

	// RVA: 0x4606ED0 Offset: 0x4606ED0 VA: 0x4606ED0
	public bool IsNewTopUpEvent(uint groupID) { }

	// RVA: 0x4606E48 Offset: 0x4606E48 VA: 0x4606E48
	public bool HasNormalTopUpEvent() { }

	// RVA: 0x4607058 Offset: 0x4607058 VA: 0x4607058
	public List<ActivityGroupDesc> GetNormalTopUpEventDescList() { }

	// RVA: 0x46070B8 Offset: 0x46070B8 VA: 0x46070B8
	public List<ClientActivityDesc> GetSortedDescList(uint activityid) { }

	// RVA: 0x46072CC Offset: 0x46072CC VA: 0x46072CC
	private int SortNormalTopUpEventGroupDescList(ActivityGroupDesc a, ActivityGroupDesc b) { }

	// RVA: 0x46073C8 Offset: 0x46073C8 VA: 0x46073C8
	public int SortNormalTopUpEventDescList(ClientActivityDesc a, ClientActivityDesc b) { }

	// RVA: 0x4607588 Offset: 0x4607588 VA: 0x4607588
	private int CalculateWeight(EActivity.State state) { }

	// RVA: 0x46075FC Offset: 0x46075FC VA: 0x46075FC
	public bool NeedNewReleaseNotesStyle() { }

	// RVA: 0x45F2E14 Offset: 0x45F2E14 VA: 0x45F2E14
	public void ProcessFriendReunionFakingActivityData(bool isCallBackOpen, long reunionStartTime = 0, long reunionEndTime = 0) { }

	// RVA: 0x46078AC Offset: 0x46078AC VA: 0x46078AC
	public void FilterFriendReunionFakingDataByCallBackType(ActivityGroupDesc activityGroupDesc) { }

	// RVA: 0x460798C Offset: 0x460798C VA: 0x460798C
	public void UpdateFriendReunionRedTips() { }

	// RVA: 0x46000BC Offset: 0x46000BC VA: 0x46000BC
	public bool GetActivityListClaimable(List<ClientActivityDesc> list) { }

	// RVA: 0x4600474 Offset: 0x4600474 VA: 0x4600474
	public bool GetActivityClaimable(ClientActivityDesc desc) { }

	[IDTag(0)]
	// RVA: 0x4607CEC Offset: 0x4607CEC VA: 0x4607CEC
	public UIModelActivity.ActivityOperateStatus GetOperateStatus(ClientActivityDesc desc) { }

	[IDTag(1)]
	// RVA: 0x4607EA0 Offset: 0x4607EA0 VA: 0x4607EA0
	public UIModelActivity.ActivityOperateStatus GetOperateStatus(ClientActivityDesc desc, EActivity.State state) { }

	// RVA: 0x4608020 Offset: 0x4608020 VA: 0x4608020
	public bool IsMultiCdtActivity(ClientActivityDesc desc) { }

	// RVA: 0x4608130 Offset: 0x4608130 VA: 0x4608130
	private bool NeedExpandMultiCdtStages(ClientActivityDesc desc) { }

	// RVA: 0x46081B8 Offset: 0x46081B8 VA: 0x46081B8
	public List<ClientActivityDesc> ExpandMultiCdtStages(List<ClientActivityDesc> descs) { }

	// RVA: 0x45F6B78 Offset: 0x45F6B78 VA: 0x45F6B78
	public EActivity.State GetActivityTaskState(ClientActivityDesc desc, ActivityClientInfo info) { }

	// RVA: 0x4608854 Offset: 0x4608854 VA: 0x4608854
	public uint GetActivityTaskProgress(ClientActivityDesc desc, ActivityClientInfo info) { }

	// RVA: 0x4608960 Offset: 0x4608960 VA: 0x4608960
	public uint GetActivityFinalCdtValue(ClientActivityDesc desc) { }

	// RVA: 0x4608A08 Offset: 0x4608A08 VA: 0x4608A08
	public string GetActivityTaskTitle(ClientActivityDesc desc) { }

	// RVA: 0x4608BF0 Offset: 0x4608BF0 VA: 0x4608BF0
	public static int CompareActivityTaskRow(ClientActivityDesc a, ClientActivityDesc b) { }

	// RVA: 0x4608C84 Offset: 0x4608C84 VA: 0x4608C84
	public bool IsClaimedActivityTaskRow(ClientActivityDesc desc, List<ActivityMultiCdtValueInfo> claimedStages) { }

	// RVA: 0x4608E2C Offset: 0x4608E2C VA: 0x4608E2C
	public void RequestActivityTaskAward(ClientActivityDesc desc, bool bigPriceControlCommonRewardWnd = false) { }

	// RVA: 0x460920C Offset: 0x460920C VA: 0x460920C
	public void RequestActivityTaskAwards(List<uint> activityIds) { }

	// RVA: 0x4608F8C Offset: 0x4608F8C VA: 0x4608F8C
	private ActivityMultiCdtValueInfo GetFinishedMultiCdtValueInfo(ClientActivityDesc desc) { }

	// RVA: 0x4609630 Offset: 0x4609630 VA: 0x4609630
	public void RequestSignetProgressPercent(uint num) { }

	// RVA: 0x4609818 Offset: 0x4609818 VA: 0x4609818
	public uint GetSignetProgressPercent() { }

	// RVA: 0x45FEE94 Offset: 0x45FEE94 VA: 0x45FEE94
	public int GetEightEightRedPointState(ActivityGroupDesc activityList) { }

	// RVA: 0x4609C94 Offset: 0x4609C94 VA: 0x4609C94
	public void ChectActivitySpecialReaded(ActivityGroupDesc groupDesc) { }

	// RVA: 0x4609870 Offset: 0x4609870 VA: 0x4609870
	protected bool CheckSignetOpenRed(ActivityGroupDesc groupDesc) { }

	// RVA: 0x4609E5C Offset: 0x4609E5C VA: 0x4609E5C
	protected void SetSignetOpenRed(ActivityGroupDesc groupDesc) { }

	// RVA: 0x4609AF8 Offset: 0x4609AF8 VA: 0x4609AF8
	public bool IsUnreadEighthSignetMission(uint id) { }

	// RVA: 0x460A0CC Offset: 0x460A0CC VA: 0x460A0CC
	public void SetReadEighthSignetMission(uint id) { }

	// RVA: 0x460A5A0 Offset: 0x460A5A0 VA: 0x460A5A0
	public bool IsShowEighthSignetMission(uint id) { }

	// RVA: 0x460A73C Offset: 0x460A73C VA: 0x460A73C
	public void SetShowEighthSignetMission(uint id) { }

	// RVA: 0x460A268 Offset: 0x460A268 VA: 0x460A268
	public bool IsNeedEighthSignetFirstInAnim(uint index) { }

	// RVA: 0x460A404 Offset: 0x460A404 VA: 0x460A404
	public void SaveEighthSignetFirstInAnim(uint index) { }

	// RVA: 0x460A8D8 Offset: 0x460A8D8 VA: 0x460A8D8
	public bool IsNeedEighthSignetDailyFirstInAnim() { }

	// RVA: 0x460AA30 Offset: 0x460AA30 VA: 0x460AA30
	public void SaveEighthSignetDailyFirstInAnim() { }

	// RVA: 0x460AB84 Offset: 0x460AB84 VA: 0x460AB84
	public bool IsSignetGuideFirstIn() { }

	// RVA: 0x460ACE0 Offset: 0x460ACE0 VA: 0x460ACE0
	public void SaveSignetGuideFirstIn() { }

	// RVA: 0x45F01B8 Offset: 0x45F01B8 VA: 0x45F01B8
	private void ClearActivityESportsRuntimeState() { }

	// RVA: 0x45F2518 Offset: 0x45F2518 VA: 0x45F2518
	private void ProcessActivityESportsWebviewGroups() { }

	// RVA: 0x460AE3C Offset: 0x460AE3C VA: 0x460AE3C
	public bool get_IsActivityESportsWebRequesting() { }

	// RVA: 0x460AE94 Offset: 0x460AE94 VA: 0x460AE94
	public HttpRequest RequestActivityESportsDesc() { }

	// RVA: 0x460B034 Offset: 0x460B034 VA: 0x460B034
	private static bool IsActivityESportsWebCacheExpired(string originalUrl) { }

	// RVA: 0x45F2328 Offset: 0x45F2328 VA: 0x45F2328
	private bool TryLoadActivityESportsWebDataFromCache() { }

	// RVA: 0x460B2CC Offset: 0x460B2CC VA: 0x460B2CC
	private void SendActivityESportsWebRequest(string requestUrl, string originalUrl, string apiToken, uint cacheTime, float timeout = 10) { }

	[IteratorStateMachine]
	// RVA: 0x460BE2C Offset: 0x460BE2C VA: 0x460BE2C
	private IEnumerator SendActivityESportsWebRequestCoroutine(string requestUrl, string originalUrl, string apiToken, uint cacheTime, float timeout) { }

	// RVA: 0x460B164 Offset: 0x460B164 VA: 0x460B164
	private void InvalidateExpiredActivityESportsWebData(string originalUrl) { }

	// RVA: 0x460BF5C Offset: 0x460BF5C VA: 0x460BF5C
	private void RebuildAllActivityDescsFromConfig() { }

	// RVA: 0x460B1F8 Offset: 0x460B1F8 VA: 0x460B1F8
	private void ApplyActivityESportsWebDataAndRebuild() { }

	// RVA: 0x460B484 Offset: 0x460B484 VA: 0x460B484
	private static void GetActivityESportsCacheKeys(string originalUrl, out string cacheKey, out string expireKey) { }

	// RVA: 0x460C0B4 Offset: 0x460C0B4 VA: 0x460C0B4
	private static void SaveActivityESportsWebCache(string cacheKey, string expireKey, string webData, uint cacheTime) { }

	// RVA: 0x460B9A4 Offset: 0x460B9A4 VA: 0x460B9A4
	private static void ClearActivityESportsWebCache(string cacheKey, string expireKey) { }

	// RVA: 0x460C2F0 Offset: 0x460C2F0 VA: 0x460C2F0
	private static bool IsValidActivityESportsMenuResponse(UIModelActivity.ActivityESportsMenuResponse response) { }

	// RVA: 0x460B7B4 Offset: 0x460B7B4 VA: 0x460B7B4
	private bool TryParseActivityESportsWebResponse(string json, out UIModelActivity.ActivityESportsMenuResponse response) { }

	// RVA: 0x460C374 Offset: 0x460C374 VA: 0x460C374
	private static string ReplaceActivityESportsUrlPlaceholders(string url) { }

	// RVA: 0x460C618 Offset: 0x460C618 VA: 0x460C618
	private static string AppendActivityESportsQueryArgs(string url, List<object> requestArgs) { }

	// RVA: 0x460C934 Offset: 0x460C934 VA: 0x460C934
	private static List<object> GetActivityESportsCommonWebQueryArgs(string originalUrl, string currentUrl) { }

	// RVA: 0x460B258 Offset: 0x460B258 VA: 0x460B258
	private static string BuildActivityESportsRequestUrl(string originalUrl) { }

	// RVA: 0x460BA60 Offset: 0x460BA60 VA: 0x460BA60
	public void ProcessESportWebData() { }

	// RVA: 0x460CEE0 Offset: 0x460CEE0 VA: 0x460CEE0
	private string BuildActivityESportsMenuUrl(string menuPath) { }

	// RVA: 0x460D2F8 Offset: 0x460D2F8 VA: 0x460D2F8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x460DF60 Offset: 0x460DF60 VA: 0x460DF60
	private void <RequestActivityAwardInGameScene>b__146_0(HttpErrorCode errorCode, object obj) { }

	[CompilerGenerated]
	// RVA: 0x460E288 Offset: 0x460E288 VA: 0x460E288
	private void <SendFriendReunion>b__228_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x460E690 Offset: 0x460E690 VA: 0x460E690
	private bool <GetActivityGroupDescList>b__282_0(ActivityGroupDesc e) { }

	[CompilerGenerated]
	// RVA: 0x460E750 Offset: 0x460E750 VA: 0x460E750
	private void <GetMegaFestivalAttendanceInfo>b__287_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x460E998 Offset: 0x460E998 VA: 0x460E998
	private void <MegaFestivalAutoSignin>b__290_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x460EBC0 Offset: 0x460EBC0 VA: 0x460EBC0
	private bool <MegaFestivalAutoSignin>b__290_1(FestivalAttendanceItem item) { }

	[CompilerGenerated]
	// RVA: 0x460EBF4 Offset: 0x460EBF4 VA: 0x460EBF4
	private void <RequestSignetProgressPercent>b__338_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x460ECD0 Offset: 0x460ECD0 VA: 0x460ECD0
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x460ECD8 Offset: 0x460ECD8 VA: 0x460ECD8
	public void <>iFixBaseProxy_NotifyDataChanged(uint P0, object[] P1) { }

	// RVA: 0x460ECE0 Offset: 0x460ECE0 VA: 0x460ECE0
	public void <>iFixBaseProxy_OnSceneChange(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ActivityESportsMenuResponse // TypeDefIndex: 25248
{

	// Fields
	public int code; // 0x10
	public string status; // 0x18
	public string msg; // 0x20
	public UIModelActivity.ActivityESportsMenuData data; // 0x28

	// Methods

	// RVA: 0x461099C Offset: 0x461099C VA: 0x461099C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ActivityESportsMenuData // TypeDefIndex: 25249
{

	// Fields
	public List<UIModelActivity.ActivityESportsMenu> menus; // 0x10

	// Methods

	// RVA: 0x46109A4 Offset: 0x46109A4 VA: 0x46109A4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ActivityESportsMenu // TypeDefIndex: 25250
{

	// Fields
	public int id; // 0x10
	public string menu_name; // 0x18
	public string menu_path; // 0x20
	public int priority; // 0x28
	public long show_start_time; // 0x30
	public long show_end_time; // 0x38

	// Methods

	// RVA: 0x46109AC Offset: 0x46109AC VA: 0x46109AC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ActivityOperateStatus // TypeDefIndex: 25251
{

	// Fields
	public int value__; // 0x0
	public const UIModelActivity.ActivityOperateStatus NotStarted = 0;
	public const UIModelActivity.ActivityOperateStatus GoTo = 1;
	public const UIModelActivity.ActivityOperateStatus UnClaimable = 2;
	public const UIModelActivity.ActivityOperateStatus Claimable = 3;
	public const UIModelActivity.ActivityOperateStatus Claimed = 4;
	public const UIModelActivity.ActivityOperateStatus Expired = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25252
{

	// Fields
	public static readonly UIModelActivity.<>c <>9; // 0x0
	public static Comparison<ActivityGroupDesc> <>9__128_0; // 0x8
	public static Comparison<ActivityInteractionDesc> <>9__133_0; // 0x10
	public static Converter<ActivityUpdateInfo, ActivityUpdateInfo> <>9__146_1; // 0x18
	public static Converter<ActivityUpdateInfo, ActivityUpdateInfo> <>9__148_1; // 0x20
	public static Predicate<ActivityGroupDesc> <>9__176_0; // 0x28
	public static Predicate<ActivityGroupDesc> <>9__177_0; // 0x30
	public static Predicate<Item> <>9__186_0; // 0x38
	public static Comparison<AdvertDesc> <>9__207_0; // 0x40
	public static Converter<string, uint> <>9__218_0; // 0x48
	public static Converter<uint, string> <>9__219_0; // 0x50
	public static Comparison<ActivityGroupDesc> <>9__282_1; // 0x58
	public static Comparison<LocalEventEntranceDesc> <>9__284_0; // 0x60
	public static Comparison<FestivalAttendanceItem> <>9__287_1; // 0x68
	public static Converter<AwardDesc, AwardItemInfo> <>9__288_2; // 0x70
	public static Converter<AwardItemInfo, CommonRewardItemInfo> <>9__288_3; // 0x78
	public static Comparison<ClientActivityDesc> <>9__301_1; // 0x80

	// Methods

	// RVA: 0x46109B4 Offset: 0x46109B4 VA: 0x46109B4
	private static void .cctor() { }

	// RVA: 0x4610A18 Offset: 0x4610A18 VA: 0x4610A18
	public void .ctor() { }

	// RVA: 0x4610A20 Offset: 0x4610A20 VA: 0x4610A20
	internal int <ProcessAllActivityDescs>b__128_0(ActivityGroupDesc a, ActivityGroupDesc b) { }

	// RVA: 0x4610AC4 Offset: 0x4610AC4 VA: 0x4610AC4
	internal int <OnActivityDescResponse>b__133_0(ActivityInteractionDesc x, ActivityInteractionDesc y) { }

	// RVA: 0x4610AF0 Offset: 0x4610AF0 VA: 0x4610AF0
	internal ActivityUpdateInfo <RequestActivityAwardInGameScene>b__146_1(ActivityUpdateInfo updateInfo) { }

	// RVA: 0x4610B90 Offset: 0x4610B90 VA: 0x4610B90
	internal ActivityUpdateInfo <SendActivityAwardRequest>b__148_1(ActivityUpdateInfo updateInfo) { }

	// RVA: 0x4610C30 Offset: 0x4610C30 VA: 0x4610C30
	internal bool <GetEasterRedDotNum>b__176_0(ActivityGroupDesc temp) { }

	// RVA: 0x4610C50 Offset: 0x4610C50 VA: 0x4610C50
	internal bool <GetOverviewRedDotNum>b__177_0(ActivityGroupDesc temp) { }

	// RVA: 0x4610C70 Offset: 0x4610C70 VA: 0x4610C70
	internal bool <ExchangeActivityItemCountEnough>b__186_0(Item e) { }

	// RVA: 0x4610D18 Offset: 0x4610D18 VA: 0x4610D18
	internal int <GetHistoryPatchAdDesc>b__207_0(AdvertDesc a, AdvertDesc b) { }

	// RVA: 0x4610D44 Offset: 0x4610D44 VA: 0x4610D44
	internal uint <_GetDisplayedFriendReunionInviteeActivities>b__218_0(string idString) { }

	// RVA: 0x4610D7C Offset: 0x4610D7C VA: 0x4610D7C
	internal string <_SetDisplayedFriendReunionInviteeActivities>b__219_0(uint id) { }

	// RVA: 0x4610DA4 Offset: 0x4610DA4 VA: 0x4610DA4
	internal int <GetActivityGroupDescList>b__282_1(ActivityGroupDesc a, ActivityGroupDesc b) { }

	// RVA: 0x4610E48 Offset: 0x4610E48 VA: 0x4610E48
	internal int <ProcessLocalEventInfo>b__284_0(LocalEventEntranceDesc x, LocalEventEntranceDesc y) { }

	// RVA: 0x4610E7C Offset: 0x4610E7C VA: 0x4610E7C
	internal int <GetMegaFestivalAttendanceInfo>b__287_1(FestivalAttendanceItem x, FestivalAttendanceItem y) { }

	// RVA: 0x4610EA4 Offset: 0x4610EA4 VA: 0x4610EA4
	internal AwardItemInfo <ClaimMegaFestivalItem>b__288_2(AwardDesc item) { }

	// RVA: 0x4610EB0 Offset: 0x4610EB0 VA: 0x4610EB0
	internal CommonRewardItemInfo <ClaimMegaFestivalItem>b__288_3(AwardItemInfo item) { }

	// RVA: 0x4610EBC Offset: 0x4610EBC VA: 0x4610EBC
	internal int <GetBigEventSortedDescListByTwoType>b__301_1(ClientActivityDesc x, ClientActivityDesc y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass132_0 // TypeDefIndex: 25253
{

	// Fields
	public uint gameMode; // 0x10

	// Methods

	// RVA: 0x4610EE8 Offset: 0x4610EE8 VA: 0x4610EE8
	public void .ctor() { }

	// RVA: 0x4610EF0 Offset: 0x4610EF0 VA: 0x4610EF0
	internal int <OnActivityFeaturesDescResponse>b__0(ActivityFeaturesDesc x, ActivityFeaturesDesc y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass148_0 // TypeDefIndex: 25254
{

	// Fields
	public UIModelActivity <>4__this; // 0x10
	public uint[] activityid; // 0x18
	public CSGetActivityRewardsReq req; // 0x20
	public bool showRewardWindow; // 0x28
	public bool bigPriceControlCommonRewardWnd; // 0x29
	public bool protectBPCards; // 0x2A
	public UICommonRewardWndController.WndStyleEnum style; // 0x2C
	public bool childKeepStyle; // 0x30
	public Action onSuccess; // 0x38
	public Action <>9__2; // 0x40

	// Methods

	// RVA: 0x4610F60 Offset: 0x4610F60 VA: 0x4610F60
	public void .ctor() { }

	// RVA: 0x4610F68 Offset: 0x4610F68 VA: 0x4610F68
	internal void <SendActivityAwardRequest>b__0(HttpErrorCode errorCode, object obj) { }

	// RVA: 0x4611694 Offset: 0x4611694 VA: 0x4611694
	internal void <SendActivityAwardRequest>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass148_1 // TypeDefIndex: 25255
{

	// Fields
	public CSGetActivityRewardsRes res; // 0x10
	public UIModelActivity.<>c__DisplayClass148_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x461168C Offset: 0x461168C VA: 0x461168C
	public void .ctor() { }

	// RVA: 0x461175C Offset: 0x461175C VA: 0x461175C
	internal void <SendActivityAwardRequest>b__3() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass178_0 // TypeDefIndex: 25256
{

	// Fields
	public ClientActivityDesc activity; // 0x10

	// Methods

	// RVA: 0x46118A0 Offset: 0x46118A0 VA: 0x46118A0
	public void .ctor() { }

	// RVA: 0x46118A8 Offset: 0x46118A8 VA: 0x46118A8
	internal bool <IsOverviewActivityRedDotValid>b__0(AdvertDesc temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass206_0 // TypeDefIndex: 25257
{

	// Fields
	public UIModelActivity <>4__this; // 0x10
	public UIModelTenth_Special_Sys tenthModel; // 0x18

	// Methods

	// RVA: 0x46118D8 Offset: 0x46118D8 VA: 0x46118D8
	public void .ctor() { }

	// RVA: 0x46118E0 Offset: 0x46118E0 VA: 0x46118E0
	internal bool <ActivityGroupTipsNum>b__0(ClientActivityDesc desc) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass262_0 // TypeDefIndex: 25258
{

	// Fields
	public EventTabType type; // 0x10

	// Methods

	// RVA: 0x4611934 Offset: 0x4611934 VA: 0x4611934
	public void .ctor() { }

	// RVA: 0x461193C Offset: 0x461193C VA: 0x461193C
	internal bool <GetFestivalDesc>b__0(ActivityFestivalDesc item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass263_0 // TypeDefIndex: 25259
{

	// Fields
	public uint groupId; // 0x10
	public uint affiliateTab; // 0x14

	// Methods

	// RVA: 0x4611960 Offset: 0x4611960 VA: 0x4611960
	public void .ctor() { }

	// RVA: 0x4611968 Offset: 0x4611968 VA: 0x4611968
	internal bool <GetFestivalDesc>b__0(ActivityFestivalDesc item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass288_0 // TypeDefIndex: 25260
{

	// Fields
	public UIModelActivity <>4__this; // 0x10
	public uint id; // 0x18
	public Predicate<FestivalAttendanceItem> <>9__1; // 0x20

	// Methods

	// RVA: 0x46119A4 Offset: 0x46119A4 VA: 0x46119A4
	public void .ctor() { }

	// RVA: 0x46119AC Offset: 0x46119AC VA: 0x46119AC
	internal void <ClaimMegaFestivalItem>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4611DF8 Offset: 0x4611DF8 VA: 0x4611DF8
	internal bool <ClaimMegaFestivalItem>b__1(FestivalAttendanceItem item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass300_0 // TypeDefIndex: 25261
{

	// Fields
	public EActivity.SubType subType; // 0x10

	// Methods

	// RVA: 0x4611E1C Offset: 0x4611E1C VA: 0x4611E1C
	public void .ctor() { }

	// RVA: 0x4611E24 Offset: 0x4611E24 VA: 0x4611E24
	internal bool <GetBigEventActivityDescByTwoType>b__0(ClientActivityDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass301_0 // TypeDefIndex: 25262
{

	// Fields
	public EActivity.SubType subType; // 0x10

	// Methods

	// RVA: 0x4611E48 Offset: 0x4611E48 VA: 0x4611E48
	public void .ctor() { }

	// RVA: 0x4611E50 Offset: 0x4611E50 VA: 0x4611E50
	internal bool <GetBigEventSortedDescListByTwoType>b__0(ClientActivityDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass310_0 // TypeDefIndex: 25263
{

	// Fields
	public uint activityid; // 0x10

	// Methods

	// RVA: 0x4611E74 Offset: 0x4611E74 VA: 0x4611E74
	public void .ctor() { }

	// RVA: 0x4611E7C Offset: 0x4611E7C VA: 0x4611E7C
	internal bool <GetSortedDescList>b__0(ActivityGroupDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass331_0 // TypeDefIndex: 25264
{

	// Fields
	public ClientActivityDesc desc; // 0x10

	// Methods

	// RVA: 0x4611EA0 Offset: 0x4611EA0 VA: 0x4611EA0
	public void .ctor() { }

	// RVA: 0x4611EA8 Offset: 0x4611EA8 VA: 0x4611EA8
	internal bool <IsClaimedActivityTaskRow>b__0(ActivityMultiCdtValueInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SendActivityESportsWebRequestCoroutine>d__362 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 25265
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string originalUrl; // 0x20
	public string requestUrl; // 0x28
	public string apiToken; // 0x30
	public float timeout; // 0x38
	public UIModelActivity <>4__this; // 0x40
	public uint cacheTime; // 0x48
	private string <cacheKey>5__2; // 0x50
	private string <expireKey>5__3; // 0x58
	private UnityWebRequest <request>5__4; // 0x60

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4611EDC Offset: 0x4611EDC VA: 0x4611EDC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4611F08 Offset: 0x4611F08 VA: 0x4611F08 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x46120D0 Offset: 0x46120D0 VA: 0x46120D0 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x46126F8 Offset: 0x46126F8 VA: 0x46126F8
	private void <>m__Finally1() { }

	// RVA: 0x4612618 Offset: 0x4612618 VA: 0x4612618
	private void <>m__Finally2() { }

	[DebuggerHidden]
	// RVA: 0x4612750 Offset: 0x4612750 VA: 0x4612750 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4612758 Offset: 0x4612758 VA: 0x4612758 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4612798 Offset: 0x4612798 VA: 0x4612798 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
