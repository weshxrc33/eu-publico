// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelGameAssistantIntroduction : UIBaseModel // TypeDefIndex: 26055
{

	// Fields
	public const byte PropID_GetMessages = 1;
	public const byte PropID_UpdateMessages = 2;
	public const byte PropID_RefreshAssistWndView = 4;
	public const byte PropID_RefreshClanSearchView = 8;
	public const byte PropID_GetDailyRankingSummary = 16;
	public const byte PropID_GetDailyCSRankingSummary = 32;
	public const ulong EXPIRE_DAYS = 3;
	private const uint FRIEND_REQUEST_NUM_BORDER = 8;
	private bool m_ReadyTriggerFlag; // 0x1C
	private bool m_IsRegionOpen; // 0x1D
	private bool m_MeetVeteranCondition; // 0x1E
	public const string ASSISTBUBBLEDEFAULTICON = "UI_Assistant_MessageBox";
	public const string MEMBERSHIP_CRAD_REWARD_KEY = "GAMEASSIST_MEMBERSHIP_REWARD_CARD_{0}_{1}";
	public const string MEMBERSHIP_CRAD_TIPS_KEY = "GAMEASSIST_MEMBERSHIP_TIPS_CARD_{0}_{1}";
	public const string EVO_PASS_CARD_TIPS_KEY = "GAMEASSIST_EVO_PASS_CARD_TIPS_CARD_{0}";
	public const string UGC_PREMIUM_CARD_TIPS_KEY = "GAMEASSIST_UGC_PREMIUM_TIPS_CARD_{0}";
	public const string ASSIST_TAB_RED_POINT = "GAMEASSIST_TAB_REDPOINT_{0}_{1}";
	private const ulong ALWAYS_ON_TODAY_BATTLE_REPORT_ASSIST_ID = 18446744073709551615;
	private const long TODAY_BATTLE_REPORT_MATCH_REVIEW_MIN_DURATION_MS = 360000;
	private const string TODAY_BATTLE_REPORT_TEXT_BUBBLE_KEY = "GAMEASSIST_TODAY_BATTLE_REPORT_TEXT_BUBBLE_{0}_{1}";
	private const string TODAY_BATTLE_REPORT_PRIORITY_KEY = "GAMEASSIST_TODAY_BATTLE_REPORT_PRIORITY_{0}_{1}";
	private const int TODAY_BATTLE_REPORT_BUBBLE_STATE_NONE = 0;
	private const int TODAY_BATTLE_REPORT_BUBBLE_STATE_TEXT_SHOWN = 1;
	private const int TODAY_BATTLE_REPORT_BUBBLE_STATE_CLICKED = 2;
	private const int TODAY_BATTLE_REPORT_BUBBLE_STATE_TEXT_PENDING_COMMIT = 3;
	private readonly List<HelperMessageDesc> m_ListCurMatchUnReadMessageConfigData; // 0x20
	private WaitingResponseHandler m_WaitingHandlerResponse; // 0x28
	private int m_TestPlayerType; // 0x30
	private EGameAssistantMessageType m_WishListMessageType; // 0x34
	private Dictionary<uint, List<IGameAssistItemData>> m_DictStateIdToDataDic; // 0x38
	private bool[] m_BubbleHasDataArray; // 0x40
	private Dictionary<uint, uint> m_IDToFFAssistLogTypeDict; // 0x48
	private Dictionary<uint, EventLogger.EventTypeAssistNoticeInfos> m_IDToFFAssistNoticeLogTypeDict; // 0x50
	private List<ulong> m_AssistClanInviteIDList; // 0x58
	public bool[] HasInitTitle; // 0x60
	private ELobbyAssistDataType m_LastBubbleType; // 0x68
	private readonly Dictionary<uint, HelperMessageDesc> m_DicIDToHelperMessageData; // 0x70
	private NewHelperParamDesc m_NewHelperParamDesc; // 0x78
	private CSGetDailyRankingSummaryRes m_DailyRankingSummaryRes; // 0x80
	private CSGetDailyCSRankingSummaryRes m_DailyCSRankingSummaryRes; // 0x88
	private TodayBattleReportBubbleSource m_CurrentTodayBattleReportBubbleSource; // 0x90
	private readonly List<AssistHighlightMomentInfo> m_TodayBattleReportHighlightMomentItems; // 0x98
	private UIModelGameAssistantIntroduction.DailyReportRankChartAdapterResult m_DailyReportRankChartAdapterResult; // 0xA0
	private bool m_DailyRankingSummaryArrived; // 0xA8
	private bool m_DailyCSRankingSummaryArrived; // 0xA9
	private bool m_GameAssistantDescReady; // 0xAA
	public static int PickWeaponType; // 0x0
	private bool m_RequestExpiredTeamUpPresenceing; // 0xAB
	private List<IGameAssistItemData> m_AssistExpiredTeamUpAllInfos; // 0xB0
	private Dictionary<ulong, IGameAssistItemData> m_AssistExpiredTeamUpInfoDict; // 0xB8
	private List<IGameAssistItemData> m_AssistExpiredTeamUpInfos; // 0xC0
	private Dictionary<ulong, bool> m_AssistExpiredTeamUpRequestAddFriendDict; // 0xC8

	// Properties
	public EGameAssistantMessageType WishListMessageType { get; set; }
	public bool MeetVeteranCondition { get; }
	public Dictionary<uint, List<IGameAssistItemData>> DictStateIdToDataDic { get; }
	public int TestPlayerType { get; }
	public bool NeedLowerTodayBattleReportPriority { get; set; }
	public Dictionary<ulong, bool> AssistExpiredTeamUpRequestAddFriendDict { get; }

	// Methods

	// RVA: 0x486D384 Offset: 0x486D384 VA: 0x486D384
	public EGameAssistantMessageType get_WishListMessageType() { }

	// RVA: 0x486D3E4 Offset: 0x486D3E4 VA: 0x486D3E4
	public void set_WishListMessageType(EGameAssistantMessageType value) { }

	// RVA: 0x486D44C Offset: 0x486D44C VA: 0x486D44C
	public bool get_MeetVeteranCondition() { }

	// RVA: 0x486D4A4 Offset: 0x486D4A4 VA: 0x486D4A4
	public Dictionary<uint, List<IGameAssistItemData>> get_DictStateIdToDataDic() { }

	// RVA: 0x486D504 Offset: 0x486D504 VA: 0x486D504
	public int get_TestPlayerType() { }

	// RVA: 0x486D564 Offset: 0x486D564 VA: 0x486D564 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x486D5C4 Offset: 0x486D5C4 VA: 0x486D5C4 Slot: 4
	public override void Init() { }

	// RVA: 0x486D638 Offset: 0x486D638 VA: 0x486D638 Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x486D69C Offset: 0x486D69C VA: 0x486D69C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x486DA04 Offset: 0x486DA04 VA: 0x486DA04
	private void ResetHasInitTitle() { }

	// RVA: 0x486DA80 Offset: 0x486DA80 VA: 0x486DA80
	private bool CheckHasSameItemData(List<IGameAssistItemData> itemDataList, IGameAssistItemData itemData) { }

	// RVA: 0x486DC8C Offset: 0x486DC8C VA: 0x486DC8C
	private List<uint> GetAssistContentPriorityNum() { }

	// RVA: 0x486E754 Offset: 0x486E754 VA: 0x486E754
	public List<int> GetAssistTabPriority() { }

	// RVA: 0x486EB18 Offset: 0x486EB18 VA: 0x486EB18
	private List<uint> GetAssistBubblePriorityNum() { }

	// RVA: 0x486F320 Offset: 0x486F320 VA: 0x486F320
	private AssistTodayBattleReportInfo CreateAlwaysOnTodayBattleReportInfo() { }

	// RVA: 0x486F3E8 Offset: 0x486F3E8 VA: 0x486F3E8
	public void RefreshTodayBattleReportHighlightMomentAssist(bool needRefreshAssistView) { }

	// RVA: 0x486FE64 Offset: 0x486FE64 VA: 0x486FE64
	public void InvalidateTodayBattleReportSummary(bool invalidateBR, bool invalidateCS) { }

	// RVA: 0x486FF20 Offset: 0x486FF20 VA: 0x486FF20
	public void PrepareTodayBattleReportData(bool needRefreshAssistView = true) { }

	// RVA: 0x486F5B4 Offset: 0x486F5B4 VA: 0x486F5B4
	private void FilterTodayBattleReportHighlightMomentItems(List<IGameAssistItemData> aggregateList) { }

	// RVA: 0x48705C4 Offset: 0x48705C4 VA: 0x48705C4
	private void BuildDailyReportRankChartAdapterResult() { }

	// RVA: 0x48706C0 Offset: 0x48706C0 VA: 0x48706C0
	private void NotifyTodayBattleReportBubbleRefresh() { }

	// RVA: 0x487091C Offset: 0x487091C VA: 0x487091C
	private bool HasUnreadHighlightBubbleData() { }

	// RVA: 0x4870A78 Offset: 0x4870A78 VA: 0x4870A78
	private bool HasUnreadPostReviewBubbleData() { }

	// RVA: 0x4870C10 Offset: 0x4870C10 VA: 0x4870C10
	public int GetTodayBattleReportBubbleAggregateCount(bool includeHighlight) { }

	// RVA: 0x4870E60 Offset: 0x4870E60 VA: 0x4870E60
	public bool NeedShowTodayBattleReportTextBubble(ELobbyAssistDataType bubbleType) { }

	// RVA: 0x4870FF0 Offset: 0x4870FF0 VA: 0x4870FF0
	public void MarkTodayBattleReportTextBubbleShown() { }

	// RVA: 0x487120C Offset: 0x487120C VA: 0x487120C
	public void MarkTodayBattleReportBubbleClicked() { }

	// RVA: 0x48712D4 Offset: 0x48712D4 VA: 0x48712D4
	public bool NeedShowTodayBattleReportBubbleReminder() { }

	// RVA: 0x48718EC Offset: 0x48718EC VA: 0x48718EC
	public TodayBattleReportBubbleSource GetCurrentTodayBattleReportBubbleSource() { }

	// RVA: 0x48710B8 Offset: 0x48710B8 VA: 0x48710B8
	private string GetTodayBattleReportTextBubbleKey() { }

	// RVA: 0x486E648 Offset: 0x486E648 VA: 0x486E648
	public bool get_NeedLowerTodayBattleReportPriority() { }

	// RVA: 0x4871A98 Offset: 0x4871A98 VA: 0x4871A98
	public void set_NeedLowerTodayBattleReportPriority(bool value) { }

	// RVA: 0x487194C Offset: 0x487194C VA: 0x487194C
	private string GetTodayBattleReportPriorityKey() { }

	// RVA: 0x4870EEC Offset: 0x4870EEC VA: 0x4870EEC
	private int GetTodayBattleReportBubbleState() { }

	// RVA: 0x487173C Offset: 0x487173C VA: 0x487173C
	private bool HasDailyReportBubbleData() { }

	// RVA: 0x4870BA8 Offset: 0x4870BA8 VA: 0x4870BA8
	private int GetPositiveConfigValue(uint value) { }

	// RVA: 0x4870010 Offset: 0x4870010 VA: 0x4870010
	public bool IsBattlereportOpen() { }

	// RVA: 0x48707D8 Offset: 0x48707D8 VA: 0x48707D8
	private bool IsTodayBattleReportConfigOpen() { }

	// RVA: 0x4870854 Offset: 0x4870854 VA: 0x4870854
	private bool IsHighLightOpen() { }

	// RVA: 0x48708B8 Offset: 0x48708B8 VA: 0x48708B8
	private bool IsMatchReviewOpen() { }

	// RVA: 0x4871B70 Offset: 0x4871B70 VA: 0x4871B70
	private bool IsDailyReportOpen() { }

	// RVA: 0x4871BDC Offset: 0x4871BDC VA: 0x4871BDC
	private bool IsTodayBattleReportABMatched() { }

	// RVA: 0x4871D30 Offset: 0x4871D30 VA: 0x4871D30
	public void SetAssistTypeLogToDict(uint id, uint type) { }

	// RVA: 0x4871E5C Offset: 0x4871E5C VA: 0x4871E5C
	public void SendAssistLog() { }

	// RVA: 0x48721B8 Offset: 0x48721B8 VA: 0x48721B8
	public void SetAssistNoticeLogToDict(uint tabID, string itemID) { }

	// RVA: 0x4872448 Offset: 0x4872448 VA: 0x4872448
	public void SendAssistNoticeLog() { }

	// RVA: 0x4872848 Offset: 0x4872848 VA: 0x4872848
	public bool checkWndTabEqualDataType(ELobbyAssistWndTab wndTabType, IGameAssistItemData data) { }

	// RVA: 0x48732E8 Offset: 0x48732E8 VA: 0x48732E8
	public string GetTitleKeyByDataType(ELobbyAssistDataType type) { }

	// RVA: 0x487395C Offset: 0x487395C VA: 0x487395C
	public string GetCardSpriteNameByVipCardType(EVipCard.VipCardType vipCardType, bool isBig = false) { }

	// RVA: 0x4873B28 Offset: 0x4873B28 VA: 0x4873B28
	public IGameAssistItemData GetAssistItemByTypeAndId(ELobbyAssistDataType type, uint Id) { }

	// RVA: 0x4873710 Offset: 0x4873710 VA: 0x4873710
	public int GetDataListNumByDataType(ELobbyAssistDataType type) { }

	// RVA: 0x4873CA4 Offset: 0x4873CA4 VA: 0x4873CA4
	public void RequestAssistClanInviteList() { }

	// RVA: 0x4873D80 Offset: 0x4873D80 VA: 0x4873D80
	public void StoreClanInviteData(ulong clanId) { }

	// RVA: 0x4873E8C Offset: 0x4873E8C VA: 0x4873E8C
	public void GetGoPosByDataType(ELobbyAssistDataType type, out uint goPos, out string param) { }

	// RVA: 0x4874130 Offset: 0x4874130 VA: 0x4874130
	public string GetTitleSpriteNameByDataType(ELobbyAssistDataType type) { }

	// RVA: 0x48743F8 Offset: 0x48743F8 VA: 0x48743F8
	public string GetBubbleSpriteNameByDataType(ELobbyAssistDataType type) { }

	// RVA: 0x48745D8 Offset: 0x48745D8 VA: 0x48745D8
	public string GetTabSpriteNameByTabType(ELobbyAssistWndTab type) { }

	// RVA: 0x4874718 Offset: 0x4874718 VA: 0x4874718
	public bool[] GetBubbleDataArray() { }

	// RVA: 0x4872A14 Offset: 0x4872A14 VA: 0x4872A14
	public List<int> GetDataTypeListByWndType(ELobbyAssistWndTab type) { }

	// RVA: 0x4874778 Offset: 0x4874778 VA: 0x4874778
	public ELobbyAssistWndTab GetWndTabByDataType(ELobbyAssistDataType bubbleType) { }

	// RVA: 0x48747FC Offset: 0x48747FC VA: 0x48747FC
	public List<IGameAssistItemData> GetOneOfAssistDataListByType(uint type) { }

	// RVA: 0x48748C0 Offset: 0x48748C0 VA: 0x48748C0
	public List<IGameAssistItemData> GetAssistDataList(bool firstBuild) { }

	// RVA: 0x4874D90 Offset: 0x4874D90 VA: 0x4874D90
	public List<IGameAssistItemData> DataListSort(uint stateId, List<IGameAssistItemData> list) { }

	// RVA: 0x4874E8C Offset: 0x4874E8C VA: 0x4874E8C
	public int DataListSortWishList(IGameAssistItemData x, IGameAssistItemData y) { }

	// RVA: 0x4875038 Offset: 0x4875038 VA: 0x4875038
	public void SetBubbleDicByType(int index, bool noData) { }

	// RVA: 0x4875130 Offset: 0x4875130 VA: 0x4875130
	public void OneOfAssistDataReady(int type) { }

	// RVA: 0x4875408 Offset: 0x4875408 VA: 0x4875408
	public bool CheckAllAssistDataReady() { }

	// RVA: 0x4875568 Offset: 0x4875568 VA: 0x4875568
	public void HideAllCdnItemNextTime() { }

	// RVA: 0x4875754 Offset: 0x4875754 VA: 0x4875754
	public void RemoveDataListFromDataDic(ELobbyAssistDataType type, bool needRefreshAssistView) { }

	// RVA: 0x48758C8 Offset: 0x48758C8 VA: 0x48758C8
	public void AddDataToDataDic(ELobbyAssistDataType type, IGameAssistItemData itemData) { }

	// RVA: 0x486F9AC Offset: 0x486F9AC VA: 0x486F9AC
	public void ReAddDataToDataDic(ELobbyAssistDataType type, List<IGameAssistItemData> assistItemDataList, bool needRefreshAssistView) { }

	// RVA: 0x4875BA4 Offset: 0x4875BA4 VA: 0x4875BA4
	public void ResetAssistDataAddByType(uint type) { }

	// RVA: 0x4875E80 Offset: 0x4875E80 VA: 0x4875E80
	public bool CheckShowBigAssistWnd(ELobbyAssistDataType type) { }

	// RVA: 0x4875F04 Offset: 0x4875F04 VA: 0x4875F04
	public ELobbyAssistDataType GetCurBubbleType(bool checkNewMessage) { }

	// RVA: 0x4876568 Offset: 0x4876568 VA: 0x4876568
	public bool ReadyCheck() { }

	// RVA: 0x4876668 Offset: 0x4876668 VA: 0x4876668
	public bool HasAssistDataTriggered(uint type, uint id) { }

	// RVA: 0x4876884 Offset: 0x4876884 VA: 0x4876884
	public void ClearLastMatchCacheData() { }

	// RVA: 0x4876934 Offset: 0x4876934 VA: 0x4876934
	public void UpdateEventMessageTypeByTrigger(HelperMessageDesc gameAssistantData) { }

	// RVA: 0x4876CF4 Offset: 0x4876CF4 VA: 0x4876CF4
	public void UpdateNotifyMessageQueue() { }

	// RVA: 0x4877494 Offset: 0x4877494 VA: 0x4877494
	public void SendTriggeredUnReadLog() { }

	// RVA: 0x4877844 Offset: 0x4877844 VA: 0x4877844
	public void ProcessGameAssistantDesc(List<HelperMessageDesc> helperMessageDescList, List<NewHelperParamDesc> newHelperParamDescList) { }

	// RVA: 0x487010C Offset: 0x487010C VA: 0x487010C
	public void RequestDailyRankingSummary(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4870368 Offset: 0x4870368 VA: 0x4870368
	public void RequestDailyCSRankingSummary(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4877B64 Offset: 0x4877B64 VA: 0x4877B64
	public void RequestSmartAssistantMessagesData(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4877E6C Offset: 0x4877E6C VA: 0x4877E6C
	public void UpdateSmartAssistantReadMessagesData() { }

	// RVA: 0x487851C Offset: 0x487851C VA: 0x487851C
	public void UpdateWishListStatusData(List<WishItemOutputInfoNtf> items) { }

	// RVA: 0x4878714 Offset: 0x4878714 VA: 0x4878714
	public Dictionary<uint, HelperMessageDesc> GetGameAssistantConfigDataDic() { }

	// RVA: 0x487876C Offset: 0x487876C VA: 0x487876C
	public HelperMessageDesc GetGameAssistantConfigDataById(uint id) { }

	// RVA: 0x4878830 Offset: 0x4878830 VA: 0x4878830
	public UIModelGameAssistantIntroduction.DailyReportRankChartAdapterResult GetDailyReportRankChartAdapterResult() { }

	// RVA: 0x48788F0 Offset: 0x48788F0 VA: 0x48788F0
	public bool IsPlayerTypeCorrect(HelperMessageDesc configData) { }

	// RVA: 0x4878BB4 Offset: 0x4878BB4 VA: 0x4878BB4
	public void SetTestPlayerType(int type) { }

	// RVA: 0x4878C1C Offset: 0x4878C1C VA: 0x4878C1C
	public Dictionary<ulong, bool> get_AssistExpiredTeamUpRequestAddFriendDict() { }

	// RVA: 0x4878C7C Offset: 0x4878C7C VA: 0x4878C7C
	public void AddExpiredTeamUpToList(GroupInviteNtf inviteNtf) { }

	// RVA: 0x4878E8C Offset: 0x4878E8C VA: 0x4878E8C
	public void AddExpiredTournamentToList(RoomInviteNtf inviteNtf) { }

	// RVA: 0x487901C Offset: 0x487901C VA: 0x487901C
	public void RequestExpiredTeamUpPresence() { }

	// RVA: 0x4879CFC Offset: 0x4879CFC VA: 0x4879CFC
	public void RefreshExpiredTeamUpPresence() { }

	// RVA: 0x487A128 Offset: 0x487A128 VA: 0x487A128
	public void UpdateExpiredTeamUp() { }

	// RVA: 0x487A780 Offset: 0x487A780 VA: 0x487A780
	public GroupInviteNtf GetAssistExpiredTeamUpInfoByID(ulong accountId) { }

	// RVA: 0x487A904 Offset: 0x487A904 VA: 0x487A904
	public void RemoveGetGiftDataFromDic(ulong mailID) { }

	// RVA: 0x487AB40 Offset: 0x487AB40 VA: 0x487AB40
	public void .ctor() { }

	// RVA: 0x487AF7C Offset: 0x487AF7C VA: 0x487AF7C
	private static void .cctor() { }

	// RVA: 0x487AFCC Offset: 0x487AFCC VA: 0x487AFCC
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x487AFD4 Offset: 0x487AFD4 VA: 0x487AFD4
	public void <>iFixBaseProxy_OnCleanup() { }

	// RVA: 0x487AFDC Offset: 0x487AFDC VA: 0x487AFDC
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class TodayBattleReportHighlightMomentAdapter // TypeDefIndex: 26042
{

	// Fields
	private const int MaxAssistItemCount = 10;
	private readonly MobileReplayManager m_ReplayManager; // 0x10
	private readonly List<UIModelBRMatchReview.TodayReviewAssistInfo> m_TodayReviewAssistInfoList; // 0x18
	private readonly ulong m_TodayStartTimeStamp; // 0x20
	private readonly ulong m_TodayEndTimeStamp; // 0x28
	private readonly ulong m_CurrentAccountId; // 0x30

	// Methods

	// RVA: 0x48E24E4 Offset: 0x48E24E4 VA: 0x48E24E4
	public void .ctor(MobileReplayManager replayManager, List<UIModelBRMatchReview.TodayReviewAssistInfo> todayReviewAssistInfoList) { }

	// RVA: 0x48E25F8 Offset: 0x48E25F8 VA: 0x48E25F8
	public List<IGameAssistItemData> BuildAssistDataList() { }

	// RVA: 0x48E26C8 Offset: 0x48E26C8 VA: 0x48E26C8
	private void CollectHighlightAssistInfo(Dictionary<ulong, AssistHighlightMomentInfo> assistInfoMap) { }

	// RVA: 0x48E2864 Offset: 0x48E2864 VA: 0x48E2864
	private void CollectPostReviewAssistInfo(Dictionary<ulong, AssistHighlightMomentInfo> assistInfoMap) { }

	// RVA: 0x48E2E6C Offset: 0x48E2E6C VA: 0x48E2E6C
	private bool TryGetTodayHighlightEndTimeStamp(MobileReplayInfo replayInfo, out ulong endMatchTimeStamp) { }

	// RVA: 0x48E30EC Offset: 0x48E30EC VA: 0x48E30EC
	private AssistHighlightMomentInfo GetOrCreateAssistInfo(Dictionary<ulong, AssistHighlightMomentInfo> assistInfoMap, ulong matchId, ulong endMatchTimeStamp) { }

	// RVA: 0x48E29E0 Offset: 0x48E29E0 VA: 0x48E29E0
	private List<IGameAssistItemData> BuildSortedAssistDataList(Dictionary<ulong, AssistHighlightMomentInfo> assistInfoMap) { }

	// RVA: 0x48E3314 Offset: 0x48E3314 VA: 0x48E3314
	private int CompareAssistInfo(AssistHighlightMomentInfo left, AssistHighlightMomentInfo right) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DailyReportRankChartAdapterResult // TypeDefIndex: 26043
{

	// Fields
	public static readonly UIModelGameAssistantIntroduction.DailyReportRankChartAdapterResult Empty; // 0x0
	[CompilerGenerated]
	private List<UILobbyV2GameAssistTodayBattleReportRankChartController.RankChartRecord> <BRRecords>k__BackingField; // 0x10
	[CompilerGenerated]
	private List<UILobbyV2GameAssistTodayBattleReportRankChartController.RankChartRecord> <CSRecords>k__BackingField; // 0x18
	[CompilerGenerated]
	private bool <DefaultIsBR>k__BackingField; // 0x20
	[CompilerGenerated]
	private uint <BRMinCalibration>k__BackingField; // 0x24
	[CompilerGenerated]
	private uint <CSMinCalibration>k__BackingField; // 0x28

	// Properties
	public List<UILobbyV2GameAssistTodayBattleReportRankChartController.RankChartRecord> BRRecords { get; set; }
	public List<UILobbyV2GameAssistTodayBattleReportRankChartController.RankChartRecord> CSRecords { get; set; }
	public bool DefaultIsBR { get; set; }
	public uint BRMinCalibration { get; set; }
	public uint CSMinCalibration { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x48E3438 Offset: 0x48E3438 VA: 0x48E3438
	public List<UILobbyV2GameAssistTodayBattleReportRankChartController.RankChartRecord> get_BRRecords() { }

	[CompilerGenerated]
	// RVA: 0x48E3440 Offset: 0x48E3440 VA: 0x48E3440
	private void set_BRRecords(List<UILobbyV2GameAssistTodayBattleReportRankChartController.RankChartRecord> value) { }

	[CompilerGenerated]
	// RVA: 0x48E3448 Offset: 0x48E3448 VA: 0x48E3448
	public List<UILobbyV2GameAssistTodayBattleReportRankChartController.RankChartRecord> get_CSRecords() { }

	[CompilerGenerated]
	// RVA: 0x48E3450 Offset: 0x48E3450 VA: 0x48E3450
	private void set_CSRecords(List<UILobbyV2GameAssistTodayBattleReportRankChartController.RankChartRecord> value) { }

	[CompilerGenerated]
	// RVA: 0x48E3458 Offset: 0x48E3458 VA: 0x48E3458
	public bool get_DefaultIsBR() { }

	[CompilerGenerated]
	// RVA: 0x48E3460 Offset: 0x48E3460 VA: 0x48E3460
	private void set_DefaultIsBR(bool value) { }

	[CompilerGenerated]
	// RVA: 0x48E3468 Offset: 0x48E3468 VA: 0x48E3468
	public uint get_BRMinCalibration() { }

	[CompilerGenerated]
	// RVA: 0x48E3470 Offset: 0x48E3470 VA: 0x48E3470
	private void set_BRMinCalibration(uint value) { }

	[CompilerGenerated]
	// RVA: 0x48E3478 Offset: 0x48E3478 VA: 0x48E3478
	public uint get_CSMinCalibration() { }

	[CompilerGenerated]
	// RVA: 0x48E3480 Offset: 0x48E3480 VA: 0x48E3480
	private void set_CSMinCalibration(uint value) { }

	// RVA: 0x48E3488 Offset: 0x48E3488 VA: 0x48E3488
	public void .ctor(List<UILobbyV2GameAssistTodayBattleReportRankChartController.RankChartRecord> brRecords, List<UILobbyV2GameAssistTodayBattleReportRankChartController.RankChartRecord> csRecords, bool defaultIsBR, uint brMinCalibration, uint csMinCalibration) { }

	// RVA: 0x48E359C Offset: 0x48E359C VA: 0x48E359C
	public int GetMatchCount(bool isBR) { }

	// RVA: 0x48E3678 Offset: 0x48E3678 VA: 0x48E3678
	public List<UILobbyV2GameAssistTodayBattleReportRankChartController.RankChartRecord> GetRecords(bool isBR) { }

	// RVA: 0x48E36EC Offset: 0x48E36EC VA: 0x48E36EC
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class DailyReportRankChartAdapter // TypeDefIndex: 26045
{

	// Fields
	private const uint DefaultBRMinCalibration = 50;
	private const uint DefaultCSMinCalibration = 1;
	private readonly CSGetDailyRankingSummaryRes m_DailyRankingSummaryRes; // 0x10
	private readonly CSGetDailyCSRankingSummaryRes m_DailyCSRankingSummaryRes; // 0x18
	private readonly NewHelperParamDesc m_NewHelperParamDesc; // 0x20
	private readonly MobileReplayManager m_ReplayManager; // 0x28

	// Methods

	// RVA: 0x48E37B8 Offset: 0x48E37B8 VA: 0x48E37B8
	public void .ctor(CSGetDailyRankingSummaryRes dailyRankingSummaryRes, CSGetDailyCSRankingSummaryRes dailyCSRankingSummaryRes, NewHelperParamDesc newHelperParamDesc, MobileReplayManager replayManager) { }

	// RVA: 0x48E3838 Offset: 0x48E3838 VA: 0x48E3838
	public UIModelGameAssistantIntroduction.DailyReportRankChartAdapterResult Build() { }

	[IDTag(0)]
	// RVA: 0x48E39E8 Offset: 0x48E39E8 VA: 0x48E39E8
	private List<UILobbyV2GameAssistTodayBattleReportRankChartController.RankChartRecord> ConvertFrom(CSGetDailyRankingSummaryRes response) { }

	[IDTag(1)]
	// RVA: 0x48E3ECC Offset: 0x48E3ECC VA: 0x48E3ECC
	private List<UILobbyV2GameAssistTodayBattleReportRankChartController.RankChartRecord> ConvertFrom(CSGetDailyCSRankingSummaryRes response) { }

	// RVA: 0x48E447C Offset: 0x48E447C VA: 0x48E447C
	private bool IsDefaultBR(DailyRankingSummary brSummary, DailyCSRankingSummary csSummary) { }

	[IDTag(0)]
	// RVA: 0x48E49C0 Offset: 0x48E49C0 VA: 0x48E49C0
	private long GetLatestEndAt(DailyRankingSummary summary) { }

	[IDTag(1)]
	// RVA: 0x48E4B0C Offset: 0x48E4B0C VA: 0x48E4B0C
	private long GetLatestEndAt(DailyCSRankingSummary summary) { }

	// RVA: 0x48E458C Offset: 0x48E458C VA: 0x48E458C
	private uint GetBRMinCalibration() { }

	// RVA: 0x48E45F8 Offset: 0x48E45F8 VA: 0x48E45F8
	private uint GetCSMinCalibration() { }

	// RVA: 0x48E46D8 Offset: 0x48E46D8 VA: 0x48E46D8
	private string GetInitialTimeText() { }

	// RVA: 0x48E4670 Offset: 0x48E4670 VA: 0x48E4670
	private int ConvertToInt(uint value) { }

	// RVA: 0x48E477C Offset: 0x48E477C VA: 0x48E477C
	private EHighLightPlayType GetHighlightType(ulong matchId) { }

	// RVA: 0x48E4878 Offset: 0x48E4878 VA: 0x48E4878
	private string FormatTimeText(long endAt) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26044
{

	// Fields
	public static readonly UIModelGameAssistantIntroduction.DailyReportRankChartAdapter.<>c <>9; // 0x0
	public static Comparison<DailyRankingSummary.match> <>9__8_0; // 0x8
	public static Comparison<DailyCSRankingSummary.match> <>9__9_0; // 0x10

	// Methods

	// RVA: 0x48E4C58 Offset: 0x48E4C58 VA: 0x48E4C58
	private static void .cctor() { }

	// RVA: 0x48E4CBC Offset: 0x48E4CBC VA: 0x48E4CBC
	public void .ctor() { }

	// RVA: 0x48E4CC4 Offset: 0x48E4CC4 VA: 0x48E4CC4
	internal int <ConvertFrom>b__8_0(DailyRankingSummary.match left, DailyRankingSummary.match right) { }

	// RVA: 0x48E4D1C Offset: 0x48E4D1C VA: 0x48E4D1C
	internal int <ConvertFrom>b__9_0(DailyCSRankingSummary.match left, DailyCSRankingSummary.match right) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26046
{

	// Fields
	public static readonly UIModelGameAssistantIntroduction.<>c <>9; // 0x0
	public static Comparison<IGameAssistItemData> <>9__155_0; // 0x8

	// Methods

	// RVA: 0x48E4D74 Offset: 0x48E4D74 VA: 0x48E4D74
	private static void .cctor() { }

	// RVA: 0x48E4DD8 Offset: 0x48E4DD8 VA: 0x48E4DD8
	public void .ctor() { }

	// RVA: 0x48E4DE0 Offset: 0x48E4DE0 VA: 0x48E4DE0
	internal int <RequestExpiredTeamUpPresence>b__155_0(IGameAssistItemData a, IGameAssistItemData b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass104_0 // TypeDefIndex: 26047
{

	// Fields
	public uint Id; // 0x10

	// Methods

	// RVA: 0x48E4F38 Offset: 0x48E4F38 VA: 0x48E4F38
	public void .ctor() { }

	// RVA: 0x48E4F40 Offset: 0x48E4F40 VA: 0x48E4F40
	internal bool <GetAssistItemByTypeAndId>b__0(IGameAssistItemData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass130_0 // TypeDefIndex: 26048
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x48E5008 Offset: 0x48E5008 VA: 0x48E5008
	public void .ctor() { }

	// RVA: 0x48E5010 Offset: 0x48E5010 VA: 0x48E5010
	internal bool <HasAssistDataTriggered>b__0(IGameAssistItemData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass136_0 // TypeDefIndex: 26049
{

	// Fields
	public UIModelGameAssistantIntroduction <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x48E50D8 Offset: 0x48E50D8 VA: 0x48E50D8
	public void .ctor() { }

	// RVA: 0x48E50E0 Offset: 0x48E50E0 VA: 0x48E50E0
	internal void <RequestDailyRankingSummary>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass137_0 // TypeDefIndex: 26050
{

	// Fields
	public UIModelGameAssistantIntroduction <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x48E51C4 Offset: 0x48E51C4 VA: 0x48E51C4
	public void .ctor() { }

	// RVA: 0x48E51CC Offset: 0x48E51CC VA: 0x48E51CC
	internal void <RequestDailyCSRankingSummary>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass138_0 // TypeDefIndex: 26051
{

	// Fields
	public UIModelGameAssistantIntroduction <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x48E52B0 Offset: 0x48E52B0 VA: 0x48E52B0
	public void .ctor() { }

	// RVA: 0x48E52B8 Offset: 0x48E52B8 VA: 0x48E52B8
	internal void <RequestSmartAssistantMessagesData>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass139_0 // TypeDefIndex: 26052
{

	// Fields
	public UIModelGameAssistantIntroduction <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x48E5B24 Offset: 0x48E5B24 VA: 0x48E5B24
	public void .ctor() { }

	// RVA: 0x48E5B2C Offset: 0x48E5B2C VA: 0x48E5B2C
	internal void <UpdateSmartAssistantReadMessagesData>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass155_0 // TypeDefIndex: 26053
{

	// Fields
	public AssistExpiredTeamUpInfo teamupInfo; // 0x10

	// Methods

	// RVA: 0x48E5EE8 Offset: 0x48E5EE8 VA: 0x48E5EE8
	public void .ctor() { }

	// RVA: 0x48E5EF0 Offset: 0x48E5EF0 VA: 0x48E5EF0
	internal bool <RequestExpiredTeamUpPresence>b__1(ulong temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass155_1 // TypeDefIndex: 26054
{

	// Fields
	public AssistExpiredTeamUpInfo teamupInfo; // 0x10

	// Methods

	// RVA: 0x48E5F38 Offset: 0x48E5F38 VA: 0x48E5F38
	public void .ctor() { }

	// RVA: 0x48E5F40 Offset: 0x48E5F40 VA: 0x48E5F40
	internal bool <RequestExpiredTeamUpPresence>b__2(ulong temp) { }
}
