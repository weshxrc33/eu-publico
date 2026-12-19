// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelBigEvent : UIBaseModel, IUIModelDataChangeObserver // TypeDefIndex: 25396
{

	// Fields
	private Dictionary<int, List<BigEventEntryDesc>> m_EventAutoEntryDesc; // 0x20
	private Dictionary<int, IBigEventModel> m_BigEventModelDict; // 0x28
	private Dictionary<int, List<BigEventOpenInfoDesc>> m_BigEventOpenInfoDict; // 0x30
	private BigEventOpenInfoDesc lobbyIconOpenInfo; // 0x38
	private Dictionary<int, List<BigEventCDNDesc>> m_BigEventCDNSettingDict; // 0x40
	private Dictionary<int, List<LimitedEventStore>> m_BigEventExchangeStoreDict; // 0x48
	private Dictionary<int, BigEventMovieDesc> m_BigEventMovieDict; // 0x50
	private Dictionary<uint, List<BigEventEntranceSettingDesc>> m_BigEventEntrancesSettingDict; // 0x58
	private Dictionary<uint, Dictionary<uint, BigEventBadgeDesc>> m_BigEventBadgeDescDic; // 0x60
	private Dictionary<uint, List<LimitedEventBadge>> m_BigEventBadgeInfoDic; // 0x68
	private Dictionary<uint, BigEventLocalMailDesc> m_BigEventLocalMailDic; // 0x70
	private Dictionary<uint, List<BigEventShowAwardDesc>> m_BigEventWarmUpShowAwardSettingDic; // 0x78
	private Dictionary<uint, List<BigEventTokenTipsDesc>> m_BigEventTokenTipsDescDict; // 0x80
	private Dictionary<uint, List<BigEventActivityTipsDesc>> m_BigEventActivityTipsDescDict; // 0x88
	private Dictionary<uint, HashSet<ExchangeCurrencyLocalDesc>> m_ExchangeCurrencyLocalEdscDict; // 0x90
	private Dictionary<uint, ExchangeCurrencyLocalUseDesc> m_ExchangeCurrencyLocalDescUseDict; // 0x98
	private HashSet<uint> m_BigEventTokenTipsRequestedEventId; // 0xA0
	private Dictionary<uint, UIModelBigEvent.BigEventTokenInfo> m_BigEventTokenInfoDict; // 0xA8
	private bool m_HasTokenComplementNtf; // 0xB0
	private HashSet<uint> m_TokenComplementResolvedEventIds; // 0xB8
	private Dictionary<uint, int> m_PendingTokenComplementDict; // 0xC0
	private HashSet<uint> m_TokenComplementClaimingEventIds; // 0xC8
	private HashSet<uint> m_TokenComplementClaimFailedEventIds; // 0xD0
	private Dictionary<uint, uint> m_BigEventEventIDToTokenDict; // 0xD8
	public const string NOTIFY_ANNIVERSARY_ACTIVITY_START = "NOTIFY_ANNIVERSARY_ACTIVITY_START_";
	public const string PREF_BIGEVENT_LOCAL_MAIL = "BigEvent_LocalMail_{0}";
	public const string DEFAULT = "default";
	private ELimitedEvent.EventID m_EventAutoEntryId; // 0xE0
	public Queue<LocalNotificationManager.NotifyType> m_CanUseNotifyTypes; // 0xE8
	public Dictionary<uint, uint> m_UsingNotifyTypes; // 0xF0
	private Dictionary<ulong, GoliathAFKGroupInfo> m_AFKGroupInfoDict; // 0xF8
	private Dictionary<ulong, uint> m_GroupMemberCnt; // 0x100
	private Dictionary<ulong, ulong> m_FuzzyStartTimeInAdvance; // 0x108
	private Dictionary<ulong, ulong> m_AFKFriendNextInviteableTimestamp; // 0x110
	private const ulong AFK_INVITE_FRIEND_CD = 4;
	public const int AFK_MAX_GROUP_NUM = 3;
	public const uint AFK_GROUP_MAX_MEMBER_NUM = 4;
	public bool IsAFKGroupInfoChanged; // 0x118
	private CSGetLimitedEventOpenInfoRes m_EventOpenInfo; // 0x120
	private Dictionary<uint, List<BigEventDailyCheckInSettingDesc>> m_BigEventSignInSettingDict; // 0x128
	private Dictionary<uint, uint> m_BigEventSignInDayCntDict; // 0x130
	private Dictionary<uint, bool> m_BigEventIsTodaySignedDict; // 0x138
	private Dictionary<uint, uint> m_BigEventCurrentSignInDict; // 0x140
	private Dictionary<uint, uint> m_BigEventClaimableSignInDict; // 0x148
	private List<BigEventMatchResultTaskDesc> m_MatchResultTaskInfoList; // 0x150
	private List<BigEventGameplayTipsSettingDesc> m_GamePlayTipsInfoList; // 0x158
	public const int PropID_RefreshAllBigEventEntrance = 2;
	public const int PropID_ExchangeStoreDataUpdate = 4;
	public const int PropID_AFKGroupInfoUpdate = 16;
	public const int PropID_AFKGroupActivityUpdate = 32;
	public const int PropID_SearchAFKGroupInfoReceived = 64;
	public const int PropID_AFKGroupStateChanged = 128;
	public const int PropID_AFKJoinGroupSucceed = 256;
	public const int PropID_AFKJoinGroupFailed = 512;
	public const int PropID_AFKCreateGroupSucceed = 1024;
	public const int PropID_RefreshAllLimitedEventEntrances = 2048;
	public const int PropID_SignInSettingReady = 4096;
	public const int PropID_SignInInfoUpdate = 8192;
	public const int PropID_SignInSuccess = 16384;
	public const int PropID_TokenDescReady = 32768;
	public const int PropID_WarmUpShowAwardSetting = 65536;
	public const int PropID_TokenInfoChanged = 131072;
	public const int PropID_TokenInfoInGame = 262144;
	public const int PropID_TokenComplementChanged = 524288;
	public const uint TipType_PeakDay = 2;
	public const uint TipType_DailyTask = 4;
	public const uint TipType_SignIn = 8;
	public const uint TipType_ExchangeStoreOpen = 16;
	public const uint TipType_ExchangeStoreCanPurchase = 32;
	public const uint TipType_MainEntrances = 64;
	private Dictionary<uint, uint> m_StoreRedPointThresholdDict; // 0x160
	private const string ExchangeStoreRedPointSwitchKey = "ExchangeStoreRedPointSwitch";
	public bool HasShowedForcedRedDot; // 0x168
	public const string FORCED_REDDOT_DAY = "FORCEDREDDOT_DAY_{0}";
	public const string FORCED_REDDOT_TIMES = "FORCEDREDDOT_TIMES_{0}";
	public const uint GMAEMODE_BR = 1;
	public const uint GMAEMODE_CS = 15;
	public const uint GMAEMODE_LW = 43;
	public const string BRDROPNUM = "T_46_LXW_GLOOWORLDSYS_BRDROPNUM";
	public const string CSDROPNUM = "T_46_LXW_GLOOWORLDSYS_CSDROPNUM";
	public const string LWDROPNUM = "T_46_LXW_GLOOWORLDSYS_LWDROPNUM";
	public const string DEFAULT_LAN = "default";
	public bool m_HasRequestTokenInGame; // 0x169
	private bool m_IsNeedProcessDeepLinkBigEvent; // 0x16A
	public const string HasBigEventReunionOpened = "HasBigEventReunionOpened_";

	// Methods

	// RVA: 0x4697800 Offset: 0x4697800 VA: 0x4697800 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4697860 Offset: 0x4697860 VA: 0x4697860
	public List<BigEventEntryDesc> GetEventAutoEntryDesc() { }

	// RVA: 0x4697978 Offset: 0x4697978 VA: 0x4697978
	public void ProcessExchangeTipsDesc(CSGetExchangeCurrencyLocalRes res) { }

	// RVA: 0x4697E48 Offset: 0x4697E48 VA: 0x4697E48 Slot: 4
	public override void Init() { }

	// RVA: 0x469809C Offset: 0x469809C VA: 0x469809C Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x46981E8 Offset: 0x46981E8 VA: 0x46981E8 Slot: 10
	public override void SceneChange(object[] data) { }

	// RVA: 0x46982A8 Offset: 0x46982A8 VA: 0x46982A8 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4698804 Offset: 0x4698804 VA: 0x4698804
	public void ProcessDeepLinkBigEvent() { }

	// RVA: 0x469907C Offset: 0x469907C VA: 0x469907C
	public void RequestEventWarmUpShowAwardSetting(uint eventId) { }

	// RVA: 0x4699384 Offset: 0x4699384 VA: 0x4699384
	public void RequestGetBigEventOpenInfo(LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x469958C Offset: 0x469958C VA: 0x469958C
	public void ProcessEventOpenInfo() { }

	// RVA: 0x46997A0 Offset: 0x46997A0 VA: 0x46997A0
	public List<int> GetAllValidBigEventId() { }

	// RVA: 0x4699974 Offset: 0x4699974 VA: 0x4699974
	private void ProcessAllEventOpenInfo() { }

	// RVA: 0x469AF30 Offset: 0x469AF30 VA: 0x469AF30
	public void PrecessAllEventCDNSetting() { }

	// RVA: 0x469B32C Offset: 0x469B32C VA: 0x469B32C
	private void ProcessPreLoadCDNImageInfo() { }

	// RVA: 0x469BD6C Offset: 0x469BD6C VA: 0x469BD6C
	private void ProcessMatchResultTaskInfo() { }

	// RVA: 0x469C010 Offset: 0x469C010 VA: 0x469C010
	private void ProcessGameplayTipsSetting() { }

	// RVA: 0x469C2A4 Offset: 0x469C2A4 VA: 0x469C2A4
	private void ProcessAllEventMovies() { }

	// RVA: 0x469A6D4 Offset: 0x469A6D4 VA: 0x469A6D4
	private void ProcessAllEventEntrances(List<BigEventEntranceSettingDesc> eventEntrances) { }

	// RVA: 0x469AAF8 Offset: 0x469AAF8 VA: 0x469AAF8
	private void ProcessAllLocalMailEntrances(List<BigEventLocalMailDesc> eventLocalMails) { }

	// RVA: 0x469C8B4 Offset: 0x469C8B4 VA: 0x469C8B4
	private void ProcessTokenTipsSetting() { }

	// RVA: 0x469CC44 Offset: 0x469CC44 VA: 0x469CC44
	private void ProcessActivityTokenTipsSetting() { }

	// RVA: 0x469CF5C Offset: 0x469CF5C VA: 0x469CF5C
	public uint GetTokenCompensationLimitedCount(ELimitedEvent.EventID eventID, uint tokenId) { }

	// RVA: 0x469D198 Offset: 0x469D198 VA: 0x469D198
	public List<BigEventActivityTipsDesc> GetActivityTipsDescList(uint eventId) { }

	// RVA: 0x469D25C Offset: 0x469D25C VA: 0x469D25C
	public BigEventLocalMailDesc GetLocalMailDesc(uint emailId) { }

	// RVA: 0x469C724 Offset: 0x469C724 VA: 0x469C724
	private MailInfo CreateBigEventLocalMailInfo(BigEventLocalMailDesc mailDesc, EMail.Status state) { }

	// RVA: 0x46998B8 Offset: 0x46998B8 VA: 0x46998B8
	public IBigEventModel GetBigEventModelById(int eventId) { }

	// RVA: 0x469D320 Offset: 0x469D320 VA: 0x469D320
	public void TraveseOpenInfoDic() { }

	// RVA: 0x469D718 Offset: 0x469D718 VA: 0x469D718
	public void RequestClaimLimitedEventSettleReward(uint eventID, string key) { }

	[IDTag(0)]
	// RVA: 0x469D9D0 Offset: 0x469D9D0 VA: 0x469D9D0
	public UIModelBigEvent.EBigEventEntranceState GetBigEventEntranceStateByTwoType(ELimitedEvent.EventID event_id, UIModelBigEvent.EBigEventEntranceID entrance_id) { }

	[IDTag(1)]
	// RVA: 0x469DC70 Offset: 0x469DC70 VA: 0x469DC70
	public UIModelBigEvent.EBigEventEntranceState GetBigEventEntranceStateByTwoType(ELimitedEvent.EventID event_id, UIModelBigEvent.EBigEventEntranceID entrance_id, out BigEventEntranceSettingDesc desc) { }

	// RVA: 0x469DF50 Offset: 0x469DF50 VA: 0x469DF50
	public BigEventEntranceSettingDesc GetBigEventEntranceDescByTwoType(ELimitedEvent.EventID event_id, UIModelBigEvent.EBigEventEntranceID entrance_id) { }

	// RVA: 0x469E0E0 Offset: 0x469E0E0 VA: 0x469E0E0
	public List<int> GetCurrentProcessEventId() { }

	// RVA: 0x469E524 Offset: 0x469E524 VA: 0x469E524
	public List<uint> GetBigEventEntranceIDs(ELimitedEvent.EventID event_id) { }

	// RVA: 0x469E80C Offset: 0x469E80C VA: 0x469E80C
	public List<BigEventMatchResultTaskDesc> GetBigEventDailyActivitySubType(ELimitedEvent.EventID eventID) { }

	// RVA: 0x469EAC8 Offset: 0x469EAC8 VA: 0x469EAC8
	public List<BigEventGameplayTipsSettingDesc> GetGameplayTipsSettingList(ELimitedEvent.EventID eventID) { }

	// RVA: 0x469ED7C Offset: 0x469ED7C VA: 0x469ED7C
	public List<BigEventOpenInfoDesc> GetEventOpenInfoListById(ELimitedEvent.EventID eventID) { }

	// RVA: 0x469EE38 Offset: 0x469EE38 VA: 0x469EE38
	public List<BigEventCDNDesc> GetCDNSettingListById(ELimitedEvent.EventID eventID) { }

	// RVA: 0x46978BC Offset: 0x46978BC VA: 0x46978BC
	public List<BigEventEntryDesc> GetBigEventEntryDescsById(ELimitedEvent.EventID eventID) { }

	// RVA: 0x469EEF4 Offset: 0x469EEF4 VA: 0x469EEF4
	public BigEventMovieDesc GetBigEventMovieUrlById(ELimitedEvent.EventID eventID) { }

	// RVA: 0x469EFB0 Offset: 0x469EFB0 VA: 0x469EFB0
	public string GetEventCDNUrlByEventIDAndType(ELimitedEvent.EventID id, int type) { }

	// RVA: 0x469C4B4 Offset: 0x469C4B4 VA: 0x469C4B4
	public ELimitedEvent.EventState GetBigEventStateById(ELimitedEvent.EventID eventID) { }

	// RVA: 0x4698F40 Offset: 0x4698F40 VA: 0x4698F40
	public BigEventOpenInfoDesc GetEventOpenInfoByIdAndState(ELimitedEvent.EventID eventID, ELimitedEvent.EventState state) { }

	// RVA: 0x469F15C Offset: 0x469F15C VA: 0x469F15C
	public UIModelBigEvent.EBigEventStatus GetEventStatusByIdAndState(ELimitedEvent.EventID eventID, ELimitedEvent.EventState state) { }

	// RVA: 0x469F270 Offset: 0x469F270 VA: 0x469F270
	public string GetBigEventEntryDataTitle(BigEventEntryDesc DescData) { }

	// RVA: 0x469F498 Offset: 0x469F498 VA: 0x469F498
	public string GetBigEventLocalMailTitle(string localMailTitles) { }

	// RVA: 0x469F6BC Offset: 0x469F6BC VA: 0x469F6BC
	public BigEventOpenInfoDesc GetEventAutoEntryOpenInfo() { }

	// RVA: 0x469F71C Offset: 0x469F71C VA: 0x469F71C
	public BigEventOpenInfoDesc GetEventProcessOpenInfo() { }

	// RVA: 0x469F77C Offset: 0x469F77C VA: 0x469F77C
	public ELimitedEvent.EventID GetEntryIdByEventState(ELimitedEvent.EventState eventState) { }

	// RVA: 0x469FB14 Offset: 0x469FB14 VA: 0x469FB14
	public ELimitedEvent.EventID GetEventAutoEntryId() { }

	// RVA: 0x469FB6C Offset: 0x469FB6C VA: 0x469FB6C
	public string GetBigEventEntrancePeriod(ELimitedEvent.EventID eventID, UIModelBigEvent.EBigEventEntranceID entranceID) { }

	// RVA: 0x469FCB4 Offset: 0x469FCB4 VA: 0x469FCB4
	public string GetBigEventOpenPeriod(ELimitedEvent.EventID eventID, DateFormatByDiffRegionDataManager.DateFormataType dateFormat = 1) { }

	// RVA: 0x469FF20 Offset: 0x469FF20 VA: 0x469FF20
	public uint GetOpenInfoEndTime(ELimitedEvent.EventID eventID) { }

	// RVA: 0x46A00D8 Offset: 0x46A00D8 VA: 0x46A00D8
	public void ChangeNotify(BigEventEntryDesc entryDesc, bool state) { }

	// RVA: 0x46A04D0 Offset: 0x46A04D0 VA: 0x46A04D0
	private LocalNotificationManager.NotifyInfo GetNotifyInfo(LocalNotificationManager.NotifyType type, BigEventEntryDesc entryDesc) { }

	// RVA: 0x46A09A4 Offset: 0x46A09A4 VA: 0x46A09A4
	public UIModelBigEvent.BigEventTokenInfo GetTokenInfo(uint tokenId, bool needCreate = false) { }

	// RVA: 0x46A0BD0 Offset: 0x46A0BD0 VA: 0x46A0BD0
	public UIModelBigEvent.BigEventModeToken GetModeTokenInfo(uint tokenId, uint gameMode) { }

	// RVA: 0x46A0CF8 Offset: 0x46A0CF8 VA: 0x46A0CF8
	public void SetTokenInfo(uint tokenId, uint gameMode, uint dailyNum, uint dailyTotal) { }

	// RVA: 0x46A0FA0 Offset: 0x46A0FA0 VA: 0x46A0FA0
	private void SetTokenInfoInitialized(uint tokenId) { }

	// RVA: 0x46A0AA8 Offset: 0x46A0AA8 VA: 0x46A0AA8
	protected UIModelBigEvent.BigEventTokenInfo AddTokenInfo(uint tokenId) { }

	// RVA: 0x46A0EB8 Offset: 0x46A0EB8 VA: 0x46A0EB8
	protected UIModelBigEvent.BigEventModeToken AddModeTokenInfo(UIModelBigEvent.BigEventTokenInfo tokenInfo, uint gameMode) { }

	// RVA: 0x46A106C Offset: 0x46A106C VA: 0x46A106C
	public void OnTcpTokenChangeCallback(uint tokenId, int count) { }

	// RVA: 0x46A1220 Offset: 0x46A1220 VA: 0x46A1220
	public int GetPendingTokenComplement(uint tokenId) { }

	// RVA: 0x46A12E4 Offset: 0x46A12E4 VA: 0x46A12E4
	public void OnTcpTokenComplementNtf() { }

	// RVA: 0x46A13B4 Offset: 0x46A13B4 VA: 0x46A13B4
	public bool HasTokenComplementRedPoint(ELimitedEvent.EventID eventId) { }

	// RVA: 0x46A1628 Offset: 0x46A1628 VA: 0x46A1628
	public void ResolveTokenComplementRedPoint(ELimitedEvent.EventID eventId) { }

	// RVA: 0x46A16E4 Offset: 0x46A16E4 VA: 0x46A16E4
	public uint GetTokenCount(uint tokenId) { }

	// RVA: 0x46A1770 Offset: 0x46A1770 VA: 0x46A1770
	public bool TryGetTokenID(ELimitedEvent.EventID eventID, ref uint tokenID) { }

	// RVA: 0x46A1918 Offset: 0x46A1918 VA: 0x46A1918
	public ResourceID GetTokenIconRes(uint tokenId) { }

	// RVA: 0x46A1A20 Offset: 0x46A1A20 VA: 0x46A1A20
	public void RequestTokenInfo(ELimitedEvent.EventID eventID, uint http_option = 0) { }

	// RVA: 0x46A1C58 Offset: 0x46A1C58 VA: 0x46A1C58
	public bool IsClaimingTokenComplement(ELimitedEvent.EventID eventID) { }

	// RVA: 0x46A1CF8 Offset: 0x46A1CF8 VA: 0x46A1CF8
	public void RequestClaimTokenComplement(ELimitedEvent.EventID eventID, uint tokenId, uint http_option = 0) { }

	// RVA: 0x46A1F8C Offset: 0x46A1F8C VA: 0x46A1F8C
	public bool IsTokenComplementAutoPopupSuppressed(ELimitedEvent.EventID eventID) { }

	// RVA: 0x46A202C Offset: 0x46A202C VA: 0x46A202C
	public void ResetTokenComplement(ELimitedEvent.EventID eventID, uint tokenId) { }

	// RVA: 0x46A21A0 Offset: 0x46A21A0 VA: 0x46A21A0
	public void RequestTokenTipsDesc(ELimitedEvent.EventID eventID, uint http_option = 0) { }

	[IDTag(1)]
	// RVA: 0x46A269C Offset: 0x46A269C VA: 0x46A269C
	public void RequestTokenLimitedInGame() { }

	// RVA: 0x46A24E0 Offset: 0x46A24E0 VA: 0x46A24E0
	public void RequestTokenLimitedByTokenInfo() { }

	[IDTag(0)]
	// RVA: 0x46A2850 Offset: 0x46A2850 VA: 0x46A2850
	public void RequestTokenLimitedInGame(uint tokenId) { }

	// RVA: 0x46A2C0C Offset: 0x46A2C0C VA: 0x46A2C0C
	public List<BigEventTokenTipsDesc> GetTokenTipsDescs(uint tokenId) { }

	// RVA: 0x46A2CC8 Offset: 0x46A2CC8 VA: 0x46A2CC8
	public List<UIModelBigEvent.TokenTipsData> GetTokenUseChannel(uint tokenId, bool needItemConsumeSummary = true) { }

	// RVA: 0x46A3270 Offset: 0x46A3270 VA: 0x46A3270
	public List<UIModelBigEvent.TokenTipsData> GetTokenUseChannels(uint tokenId, bool needItemConsumeSummary = true) { }

	[IDTag(0)]
	// RVA: 0x46A3940 Offset: 0x46A3940 VA: 0x46A3940
	public List<UIModelBigEvent.TokenTipsData> GetTokenSourceChannel(uint tokenId, bool needItemChannelInfo = false) { }

	[IDTag(1)]
	// RVA: 0x46A4300 Offset: 0x46A4300 VA: 0x46A4300
	public List<UIModelBigEvent.TokenTipsData> GetTokenSourceChannel(List<uint> tokenIdList, ref bool requested, bool needItemChannelInfo = false) { }

	// RVA: 0x46A5048 Offset: 0x46A5048 VA: 0x46A5048
	public List<UIModelBigEvent.TokenTipsData> GetTokenTipsDataList(uint tokenId) { }

	// RVA: 0x46A57C4 Offset: 0x46A57C4 VA: 0x46A57C4
	public BigEventTokenTipsDesc GetTokenTipsDesc(uint tokenId, uint gameMode) { }

	// RVA: 0x46A31AC Offset: 0x46A31AC VA: 0x46A31AC
	public ExchangeCurrencyLocalUseDesc GetTokenTipsUseData(uint Id) { }

	// RVA: 0x46A593C Offset: 0x46A593C VA: 0x46A593C
	public void RequestExchangeStoreData(ELimitedEvent.EventID eventID, ELimitedEvent.StoreType storeType) { }

	// RVA: 0x46A5D6C Offset: 0x46A5D6C VA: 0x46A5D6C
	public void SetExchangeStoreMinPrince(LimitedEventStore storeDesc) { }

	// RVA: 0x46A60A8 Offset: 0x46A60A8 VA: 0x46A60A8
	public void SortExchangeStoreItemList(List<BigEventStoreCommodityDesc> storeItemList) { }

	[IDTag(1)]
	// RVA: 0x46A61FC Offset: 0x46A61FC VA: 0x46A61FC
	public bool IsExchangeStoreHasRedPoint(ELimitedEvent.EventID eventID) { }

	[IDTag(0)]
	// RVA: 0x46A63D4 Offset: 0x46A63D4 VA: 0x46A63D4
	public bool IsExchangeStoreHasRedPoint(ELimitedEvent.EventID eventID, uint storeId) { }

	// RVA: 0x46A67F0 Offset: 0x46A67F0 VA: 0x46A67F0
	public bool IsNeedShowEntrancesRedPoint(ELimitedEvent.EventID eventID, Func<uint, bool> isCaredEntranceID) { }

	// RVA: 0x46A6C18 Offset: 0x46A6C18 VA: 0x46A6C18
	private bool IsCaredEntranceID_Default(uint entrance_id) { }

	// RVA: 0x46A6C94 Offset: 0x46A6C94 VA: 0x46A6C94
	public void SetExchangeStoreRedPointSwitch(ELimitedEvent.EventID eventID, int value) { }

	// RVA: 0x46A6DB8 Offset: 0x46A6DB8 VA: 0x46A6DB8
	public bool IsExchangeStoreRedPointSwitchOpen(ELimitedEvent.EventID eventID) { }

	// RVA: 0x46A6EDC Offset: 0x46A6EDC VA: 0x46A6EDC
	public bool IsExchangeStoreNewOpen(ELimitedEvent.EventID eventID) { }

	// RVA: 0x46A5CB0 Offset: 0x46A5CB0 VA: 0x46A5CB0
	public List<LimitedEventStore> GetExchangeStoreDataListById(ELimitedEvent.EventID eventID) { }

	// RVA: 0x46A6678 Offset: 0x46A6678 VA: 0x46A6678
	public LimitedEventStore GetExchangeStoreDataById(ELimitedEvent.EventID eventID, uint storeId) { }

	// RVA: 0x46A71EC Offset: 0x46A71EC VA: 0x46A71EC
	public void RequestExchangeStorePurchase(ELimitedEvent.EventID eventID, ELimitedEvent.StoreType storeType, BigEventStoreCommodityDesc desc, bool useCommonReward = true, uint cnt = 1) { }

	// RVA: 0x46A7600 Offset: 0x46A7600 VA: 0x46A7600
	public void RequestJoinAFKGroup(ulong groupID, ELimitedEvent.GoliathGroupJoinSource source, bool isInvitedByShare = false) { }

	// RVA: 0x46A7848 Offset: 0x46A7848 VA: 0x46A7848
	public Dictionary<ulong, GoliathAFKGroupInfo> GetAllAFKGroupInfo() { }

	// RVA: 0x46A78A0 Offset: 0x46A78A0 VA: 0x46A78A0
	public void NotifyAFKGroupInfoUpdate(ulong groupID) { }

	// RVA: 0x46A7AE0 Offset: 0x46A7AE0 VA: 0x46A7AE0
	public void SetAFKFriendInviteCD(ulong friendId) { }

	// RVA: 0x46A7BBC Offset: 0x46A7BBC VA: 0x46A7BBC
	public string GetBigEventPeakDayPeriod(EActivity.SubType subType) { }

	// RVA: 0x46A8360 Offset: 0x46A8360 VA: 0x46A8360
	public string GetPeakDayMonthString(int month) { }

	[IDTag(1)]
	// RVA: 0x46A8794 Offset: 0x46A8794 VA: 0x46A8794
	public UIModelBigEvent.EPeakDayState GetBigEventPeakDayState(EActivity.SubType subType) { }

	[IDTag(0)]
	// RVA: 0x46A8868 Offset: 0x46A8868 VA: 0x46A8868
	public UIModelBigEvent.EPeakDayState GetBigEventPeakDayState(ClientActivityDesc desc) { }

	// RVA: 0x46A8A9C Offset: 0x46A8A9C VA: 0x46A8A9C
	public bool IsBigEventActivityFinished(EEventType activityType, EActivity.SubType subType) { }

	// RVA: 0x46A8D3C Offset: 0x46A8D3C VA: 0x46A8D3C
	public string GetBigEventMailIcon(ELimitedEvent.EventID eventId) { }

	// RVA: 0x46A8DE0 Offset: 0x46A8DE0 VA: 0x46A8DE0
	public bool HasBigEventReunionOpenedThisVersion() { }

	// RVA: 0x46A8F38 Offset: 0x46A8F38 VA: 0x46A8F38
	public void OpenBigEventReunionThisVersion() { }

	// RVA: 0x469870C Offset: 0x469870C VA: 0x469870C
	private void LogoutSignInData() { }

	// RVA: 0x46A9094 Offset: 0x46A9094 VA: 0x46A9094 Slot: 14
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x46A925C Offset: 0x46A925C VA: 0x46A925C Slot: 15
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x46A92E8 Offset: 0x46A92E8 VA: 0x46A92E8
	public string GetBigEventParamStrByLangeFormat(string paramStr) { }

	// RVA: 0x46A9548 Offset: 0x46A9548 VA: 0x46A9548
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x46A9E9C Offset: 0x46A9E9C VA: 0x46A9E9C
	private void <RequestGetBigEventOpenInfo>b__102_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x46A9FC0 Offset: 0x46A9FC0 VA: 0x46A9FC0
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x46A9FC8 Offset: 0x46A9FC8 VA: 0x46A9FC8
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x46A9FD0 Offset: 0x46A9FD0 VA: 0x46A9FD0
	public void <>iFixBaseProxy_SceneChange(object[] P0) { }

	// RVA: 0x46A9FD8 Offset: 0x46A9FD8 VA: 0x46A9FD8
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TokenTipsData // TypeDefIndex: 25369
{

	// Fields
	public uint id; // 0x10
	public uint go_pos; // 0x14
	public string sub_go_pos; // 0x18
	public string way; // 0x20
	public uint takenId; // 0x28
	public uint dataSource; // 0x2C
	public UIModelBigEvent.TokenGoposTipWayType waytype; // 0x30
	public string icon; // 0x38

	// Methods

	// RVA: 0x46A9FE0 Offset: 0x46A9FE0 VA: 0x46A9FE0
	public void .ctor(uint id, uint takenId, uint go_pos, string sub_go_pos, string way, UIModelBigEvent.TokenGoposTipWayType waytype, uint dataSource = 0, string icon = "") { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BigEventModeToken // TypeDefIndex: 25370
{

	// Fields
	public uint tokenTodayGetNum; // 0x10
	public uint tokenTodayLimitNum; // 0x14
	public uint gameMode; // 0x18

	// Methods

	// RVA: 0x46AA07C Offset: 0x46AA07C VA: 0x46AA07C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BigEventTokenInfo // TypeDefIndex: 25371
{

	// Fields
	public uint tokenID; // 0x10
	public int tokenCount; // 0x14
	public Dictionary<uint, UIModelBigEvent.BigEventModeToken> modeTokenList; // 0x18
	public bool IsInitialized; // 0x20

	// Methods

	// RVA: 0x46AA084 Offset: 0x46AA084 VA: 0x46AA084
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TokenGoposTipWayType // TypeDefIndex: 25372
{

	// Fields
	public int value__; // 0x0
	public const UIModelBigEvent.TokenGoposTipWayType None = 0;
	public const UIModelBigEvent.TokenGoposTipWayType Obtain = 1;
	public const UIModelBigEvent.TokenGoposTipWayType Use = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EBigEventEntranceState // TypeDefIndex: 25373
{

	// Fields
	public int value__; // 0x0
	public const UIModelBigEvent.EBigEventEntranceState Hide = 1;
	public const UIModelBigEvent.EBigEventEntranceState GrayPre = 2;
	public const UIModelBigEvent.EBigEventEntranceState GrayOnGoing = 3;
	public const UIModelBigEvent.EBigEventEntranceState GrayOverDue = 4;
	public const UIModelBigEvent.EBigEventEntranceState Open = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EBigEventStatus // TypeDefIndex: 25374
{

	// Fields
	public int value__; // 0x0
	public const UIModelBigEvent.EBigEventStatus EBigEventStatus_NotStart = 0;
	public const UIModelBigEvent.EBigEventStatus EBigEventStatus_Progress = 1;
	public const UIModelBigEvent.EBigEventStatus EBigEventStatus_End = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EBigEventEntranceID // TypeDefIndex: 25375
{

	// Fields
	public int value__; // 0x0
	public const UIModelBigEvent.EBigEventEntranceID Main = 0;
	public const UIModelBigEvent.EBigEventEntranceID Puzzle = 101;
	public const UIModelBigEvent.EBigEventEntranceID DailyMission = 102;
	public const UIModelBigEvent.EBigEventEntranceID Gacha = 103;
	public const UIModelBigEvent.EBigEventEntranceID Album = 104;
	public const UIModelBigEvent.EBigEventEntranceID Revenue = 105;
	public const UIModelBigEvent.EBigEventEntranceID WebActivity = 106;
	public const UIModelBigEvent.EBigEventEntranceID Revenue2 = 107;
	public const UIModelBigEvent.EBigEventEntranceID InGameGoPos = 108;
	public const UIModelBigEvent.EBigEventEntranceID SubBigEvent = 109;
	public const UIModelBigEvent.EBigEventEntranceID SignIn = 110;
	public const UIModelBigEvent.EBigEventEntranceID DiceGame = 111;
	public const UIModelBigEvent.EBigEventEntranceID ExchangeStore = 112;
	public const UIModelBigEvent.EBigEventEntranceID GameFFManager = 113;
	public const UIModelBigEvent.EBigEventEntranceID GameLive = 114;
	public const UIModelBigEvent.EBigEventEntranceID TeamShow = 115;
	public const UIModelBigEvent.EBigEventEntranceID GameGuess = 116;
	public const UIModelBigEvent.EBigEventEntranceID InviteFriend = 117;
	public const UIModelBigEvent.EBigEventEntranceID HelpFriend = 118;
	public const UIModelBigEvent.EBigEventEntranceID WebActivity2 = 119;
	public const UIModelBigEvent.EBigEventEntranceID WebActivity3 = 120;
	public const UIModelBigEvent.EBigEventEntranceID LeaderBoard = 121;
	public const UIModelBigEvent.EBigEventEntranceID ElitePass = 122;
	public const UIModelBigEvent.EBigEventEntranceID TeamPlay = 123;
	public const UIModelBigEvent.EBigEventEntranceID LudoGame = 124;
	public const UIModelBigEvent.EBigEventEntranceID MiniGame = 125;
	public const UIModelBigEvent.EBigEventEntranceID ExchangeCloth = 126;
	public const UIModelBigEvent.EBigEventEntranceID UseSupport = 127;
	public const UIModelBigEvent.EBigEventEntranceID TokenGain1 = 128;
	public const UIModelBigEvent.EBigEventEntranceID TokenGain2 = 129;
	public const UIModelBigEvent.EBigEventEntranceID TokenGain3 = 130;
	public const UIModelBigEvent.EBigEventEntranceID TokenGain4 = 131;
	public const UIModelBigEvent.EBigEventEntranceID TokenGain5 = 132;
	public const UIModelBigEvent.EBigEventEntranceID TokenGain6 = 133;
	public const UIModelBigEvent.EBigEventEntranceID ExchangeCard = 134;
	public const UIModelBigEvent.EBigEventEntranceID Revenue3 = 135;
	public const UIModelBigEvent.EBigEventEntranceID Revenue4 = 136;
	public const UIModelBigEvent.EBigEventEntranceID RoleDoor = 137;
	public const UIModelBigEvent.EBigEventEntranceID RolrDoorDialog = 138;
	public const UIModelBigEvent.EBigEventEntranceID ClothesDoor = 139;
	public const UIModelBigEvent.EBigEventEntranceID GunDoor = 140;
	public const UIModelBigEvent.EBigEventEntranceID MapDoor = 141;
	public const UIModelBigEvent.EBigEventEntranceID ActivityDoor = 142;
	public const UIModelBigEvent.EBigEventEntranceID Revenue5 = 143;
	public const UIModelBigEvent.EBigEventEntranceID Revenue6 = 144;
	public const UIModelBigEvent.EBigEventEntranceID StarMap = 145;
	public const UIModelBigEvent.EBigEventEntranceID BPWarmUp = 146;
	public const UIModelBigEvent.EBigEventEntranceID BPReady = 147;
	public const UIModelBigEvent.EBigEventEntranceID DressSelection = 148;
	public const UIModelBigEvent.EBigEventEntranceID UGC = 149;
	public const UIModelBigEvent.EBigEventEntranceID Gameplay = 150;
	public const UIModelBigEvent.EBigEventEntranceID Transfer = 151;
	public const UIModelBigEvent.EBigEventEntranceID SignBoard = 152;
	public const UIModelBigEvent.EBigEventEntranceID CG = 153;
	public const UIModelBigEvent.EBigEventEntranceID Signet = 154;
	public const UIModelBigEvent.EBigEventEntranceID Linkage = 155;
	public const UIModelBigEvent.EBigEventEntranceID DecorationEdit = 156;
	public const UIModelBigEvent.EBigEventEntranceID Keepsake = 157;
	public const UIModelBigEvent.EBigEventEntranceID RangoliEdit = 158;
	public const UIModelBigEvent.EBigEventEntranceID UGC2 = 159;
	public const UIModelBigEvent.EBigEventEntranceID Report = 160;
	public const UIModelBigEvent.EBigEventEntranceID Anniversary = 161;
	public const UIModelBigEvent.EBigEventEntranceID CommonStartEntranceID = 1001;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESignInDay // TypeDefIndex: 25376
{

	// Fields
	public int value__; // 0x0
	public const UIModelBigEvent.ESignInDay NONE = 0;
	public const UIModelBigEvent.ESignInDay DAY1 = 1;
	public const UIModelBigEvent.ESignInDay DAY2 = 2;
	public const UIModelBigEvent.ESignInDay DAY3 = 3;
	public const UIModelBigEvent.ESignInDay DAY4 = 4;
	public const UIModelBigEvent.ESignInDay DAY5 = 5;
	public const UIModelBigEvent.ESignInDay DAY6 = 6;
	public const UIModelBigEvent.ESignInDay DAY7 = 7;
	public const UIModelBigEvent.ESignInDay DAILY = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EPeakDayState // TypeDefIndex: 25377
{

	// Fields
	public int value__; // 0x0
	public const UIModelBigEvent.EPeakDayState Invalid = 0;
	public const UIModelBigEvent.EPeakDayState UnClaimable = 1;
	public const UIModelBigEvent.EPeakDayState Claimable = 2;
	public const UIModelBigEvent.EPeakDayState Claimed = 3;
	public const UIModelBigEvent.EPeakDayState Expired = 4;
	public const UIModelBigEvent.EPeakDayState ClaimedAndExpired = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25378
{

	// Fields
	public static readonly UIModelBigEvent.<>c <>9; // 0x0
	public static Comparison<BigEventEntryDesc> <>9__105_0; // 0x8
	public static Predicate<BigEventOpenInfoDesc> <>9__144_0; // 0x10
	public static Predicate<BigEventOpenInfoDesc> <>9__145_0; // 0x18
	public static Func<string> <>9__147_1; // 0x20
	public static Func<int> <>9__147_3; // 0x28
	public static Func<string> <>9__147_4; // 0x30
	public static Comparison<UIModelBigEvent.TokenTipsData> <>9__176_0; // 0x38
	public static Comparison<LimitedEventStore> <>9__179_1; // 0x40
	public static Comparison<BigEventStoreCommodityDesc> <>9__181_0; // 0x48

	// Methods

	// RVA: 0x46AA08C Offset: 0x46AA08C VA: 0x46AA08C
	private static void .cctor() { }

	// RVA: 0x46AA0F0 Offset: 0x46AA0F0 VA: 0x46AA0F0
	public void .ctor() { }

	// RVA: 0x46AA0F8 Offset: 0x46AA0F8 VA: 0x46AA0F8
	internal int <ProcessAllEventOpenInfo>b__105_0(BigEventEntryDesc a, BigEventEntryDesc b) { }

	// RVA: 0x46AA15C Offset: 0x46AA15C VA: 0x46AA15C
	internal bool <GetBigEventOpenPeriod>b__144_0(BigEventOpenInfoDesc item) { }

	// RVA: 0x46AA17C Offset: 0x46AA17C VA: 0x46AA17C
	internal bool <GetOpenInfoEndTime>b__145_0(BigEventOpenInfoDesc item) { }

	// RVA: 0x46AA19C Offset: 0x46AA19C VA: 0x46AA19C
	internal string <GetNotifyInfo>b__147_1() { }

	// RVA: 0x46AA208 Offset: 0x46AA208 VA: 0x46AA208
	internal int <GetNotifyInfo>b__147_3() { }

	// RVA: 0x46AA26C Offset: 0x46AA26C VA: 0x46AA26C
	internal string <GetNotifyInfo>b__147_4() { }

	// RVA: 0x46AA2E8 Offset: 0x46AA2E8 VA: 0x46AA2E8
	internal int <GetTokenTipsDataList>b__176_0(UIModelBigEvent.TokenTipsData a, UIModelBigEvent.TokenTipsData b) { }

	// RVA: 0x46AA3B0 Offset: 0x46AA3B0 VA: 0x46AA3B0
	internal int <RequestExchangeStoreData>b__179_1(LimitedEventStore a, LimitedEventStore b) { }

	// RVA: 0x46AA3FC Offset: 0x46AA3FC VA: 0x46AA3FC
	internal int <SortExchangeStoreItemList>b__181_0(BigEventStoreCommodityDesc x, BigEventStoreCommodityDesc y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass101_0 // TypeDefIndex: 25379
{

	// Fields
	public UIModelBigEvent <>4__this; // 0x10
	public uint eventId; // 0x18

	// Methods

	// RVA: 0x46AA5B8 Offset: 0x46AA5B8 VA: 0x46AA5B8
	public void .ctor() { }

	// RVA: 0x46AA5C0 Offset: 0x46AA5C0 VA: 0x46AA5C0
	internal void <RequestEventWarmUpShowAwardSetting>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass121_0 // TypeDefIndex: 25380
{

	// Fields
	public string key; // 0x10

	// Methods

	// RVA: 0x46AA728 Offset: 0x46AA728 VA: 0x46AA728
	public void .ctor() { }

	// RVA: 0x46AA730 Offset: 0x46AA730 VA: 0x46AA730
	internal void <RequestClaimLimitedEventSettleReward>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass122_0 // TypeDefIndex: 25381
{

	// Fields
	public UIModelBigEvent.EBigEventEntranceID entrance_id; // 0x10

	// Methods

	// RVA: 0x46AA864 Offset: 0x46AA864 VA: 0x46AA864
	public void .ctor() { }

	// RVA: 0x46AA86C Offset: 0x46AA86C VA: 0x46AA86C
	internal bool <GetBigEventEntranceStateByTwoType>b__0(BigEventEntranceSettingDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass123_0 // TypeDefIndex: 25382
{

	// Fields
	public UIModelBigEvent.EBigEventEntranceID entrance_id; // 0x10

	// Methods

	// RVA: 0x46AA890 Offset: 0x46AA890 VA: 0x46AA890
	public void .ctor() { }

	// RVA: 0x46AA898 Offset: 0x46AA898 VA: 0x46AA898
	internal bool <GetBigEventEntranceStateByTwoType>b__0(BigEventEntranceSettingDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass124_0 // TypeDefIndex: 25383
{

	// Fields
	public UIModelBigEvent.EBigEventEntranceID entrance_id; // 0x10

	// Methods

	// RVA: 0x46AA8BC Offset: 0x46AA8BC VA: 0x46AA8BC
	public void .ctor() { }

	// RVA: 0x46AA8C4 Offset: 0x46AA8C4 VA: 0x46AA8C4
	internal bool <GetBigEventEntranceDescByTwoType>b__0(BigEventEntranceSettingDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass133_0 // TypeDefIndex: 25384
{

	// Fields
	public int type; // 0x10

	// Methods

	// RVA: 0x46AA8E8 Offset: 0x46AA8E8 VA: 0x46AA8E8
	public void .ctor() { }

	// RVA: 0x46AA8F0 Offset: 0x46AA8F0 VA: 0x46AA8F0
	internal bool <GetEventCDNUrlByEventIDAndType>b__0(BigEventCDNDesc info) { }

	// RVA: 0x46AA9D4 Offset: 0x46AA9D4 VA: 0x46AA9D4
	internal bool <GetEventCDNUrlByEventIDAndType>b__1(BigEventCDNDesc info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass135_0 // TypeDefIndex: 25385
{

	// Fields
	public ELimitedEvent.EventState state; // 0x10

	// Methods

	// RVA: 0x46AAA5C Offset: 0x46AAA5C VA: 0x46AAA5C
	public void .ctor() { }

	// RVA: 0x46AAA64 Offset: 0x46AAA64 VA: 0x46AAA64
	internal bool <GetEventOpenInfoByIdAndState>b__0(BigEventOpenInfoDesc info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass147_0 // TypeDefIndex: 25386
{

	// Fields
	public BigEventEntryDesc entryDesc; // 0x10
	public uint GoPos; // 0x18
	public string content; // 0x20

	// Methods

	// RVA: 0x46AAA88 Offset: 0x46AAA88 VA: 0x46AAA88
	public void .ctor() { }

	// RVA: 0x46AAA90 Offset: 0x46AAA90 VA: 0x46AAA90
	internal string <GetNotifyInfo>b__0(object[] parameters) { }

	// RVA: 0x46AAB5C Offset: 0x46AAB5C VA: 0x46AAB5C
	internal string <GetNotifyInfo>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass162_0 // TypeDefIndex: 25387
{

	// Fields
	public UIModelBigEvent <>4__this; // 0x10
	public ELimitedEvent.EventID eventID; // 0x18

	// Methods

	// RVA: 0x46AABC0 Offset: 0x46AABC0 VA: 0x46AABC0
	public void .ctor() { }

	// RVA: 0x46AABC8 Offset: 0x46AABC8 VA: 0x46AABC8
	internal void <RequestTokenInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass164_0 // TypeDefIndex: 25388
{

	// Fields
	public UIModelBigEvent <>4__this; // 0x10
	public ELimitedEvent.EventID eventID; // 0x18
	public uint tokenId; // 0x1C

	// Methods

	// RVA: 0x46AB00C Offset: 0x46AB00C VA: 0x46AB00C
	public void .ctor() { }

	// RVA: 0x46AB014 Offset: 0x46AB014 VA: 0x46AB014
	internal void <RequestClaimTokenComplement>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass167_0 // TypeDefIndex: 25389
{

	// Fields
	public UIModelBigEvent <>4__this; // 0x10
	public ELimitedEvent.EventID eventID; // 0x18

	// Methods

	// RVA: 0x46AB428 Offset: 0x46AB428 VA: 0x46AB428
	public void .ctor() { }

	// RVA: 0x46AB430 Offset: 0x46AB430 VA: 0x46AB430
	internal void <RequestTokenTipsDesc>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass170_0 // TypeDefIndex: 25390
{

	// Fields
	public UIModelBigEvent <>4__this; // 0x10
	public uint tokenId; // 0x18

	// Methods

	// RVA: 0x46AB948 Offset: 0x46AB948 VA: 0x46AB948
	public void .ctor() { }

	// RVA: 0x46AB950 Offset: 0x46AB950 VA: 0x46AB950
	internal void <RequestTokenLimitedInGame>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass177_0 // TypeDefIndex: 25391
{

	// Fields
	public uint gameMode; // 0x10

	// Methods

	// RVA: 0x46ABC0C Offset: 0x46ABC0C VA: 0x46ABC0C
	public void .ctor() { }

	// RVA: 0x46ABC14 Offset: 0x46ABC14 VA: 0x46ABC14
	internal bool <GetTokenTipsDesc>b__0(BigEventTokenTipsDesc desc) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass179_0 // TypeDefIndex: 25392
{

	// Fields
	public UIModelBigEvent <>4__this; // 0x10
	public ELimitedEvent.EventID eventID; // 0x18
	public ELimitedEvent.StoreType storeType; // 0x1C

	// Methods

	// RVA: 0x46ABC38 Offset: 0x46ABC38 VA: 0x46ABC38
	public void .ctor() { }

	// RVA: 0x46ABC40 Offset: 0x46ABC40 VA: 0x46ABC40
	internal void <RequestExchangeStoreData>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass190_0 // TypeDefIndex: 25393
{

	// Fields
	public uint storeId; // 0x10

	// Methods

	// RVA: 0x46AC098 Offset: 0x46AC098 VA: 0x46AC098
	public void .ctor() { }

	// RVA: 0x46AC0A0 Offset: 0x46AC0A0 VA: 0x46AC0A0
	internal bool <GetExchangeStoreDataById>b__0(LimitedEventStore item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass191_0 // TypeDefIndex: 25394
{

	// Fields
	public BigEventStoreCommodityDesc desc; // 0x10
	public uint cnt; // 0x18
	public UIModelBigEvent <>4__this; // 0x20
	public ELimitedEvent.EventID eventID; // 0x28
	public bool useCommonReward; // 0x2C
	public ELimitedEvent.StoreType storeType; // 0x30
	public Action <>9__1; // 0x38

	// Methods

	// RVA: 0x46AC0D4 Offset: 0x46AC0D4 VA: 0x46AC0D4
	public void .ctor() { }

	// RVA: 0x46AC0DC Offset: 0x46AC0DC VA: 0x46AC0DC
	internal void <RequestExchangeStorePurchase>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x46AC934 Offset: 0x46AC934 VA: 0x46AC934
	internal void <RequestExchangeStorePurchase>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass192_0 // TypeDefIndex: 25395
{

	// Fields
	public UIModelBigEvent <>4__this; // 0x10
	public bool isInvitedByShare; // 0x18
	public ulong groupID; // 0x20

	// Methods

	// RVA: 0x46AC95C Offset: 0x46AC95C VA: 0x46AC95C
	public void .ctor() { }

	// RVA: 0x46AC964 Offset: 0x46AC964 VA: 0x46AC964
	internal void <RequestJoinAFKGroup>b__0(HttpErrorCode errorCode, object res) { }
}
