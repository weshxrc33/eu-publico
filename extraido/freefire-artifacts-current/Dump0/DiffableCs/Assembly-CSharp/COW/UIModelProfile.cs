// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelProfile : UIBaseModel // TypeDefIndex: 26829
{

	// Fields
	private List<MatchRecordPersonal> m_HistoryRecordList; // 0x20
	private Dictionary<uint, Dictionary<uint, PersonalRecordData>> m_MatchModeDict; // 0x28
	private Dictionary<ulong, PersonalLiveTvData> m_ShowLiveTvInfoDic; // 0x30
	private Dictionary<ulong, CDTimeData> m_RequestLiveInfoCDDict; // 0x38
	private Dictionary<int, ulong> m_CDDic; // 0x40
	private Dictionary<ulong, ulong> m_PlayerBriefInfoCDDict; // 0x48
	private Dictionary<ulong, AccountBriefInfo> m_PlayerBriefInfoDict; // 0x50
	private Dictionary<ulong, ulong> m_AccoutDic; // 0x58
	private Dictionary<ulong, AccountPersonalShowInfo> m_PersonShowinfoDic; // 0x60
	private Dictionary<ulong, BlacklistInfo> m_PlayerBlacklistInfoDict; // 0x68
	private Dictionary<ulong, List<IntimacyState>> m_PersonalIntimacyDic; // 0x70
	private Dictionary<ulong, ulong> m_RequestIntimcyCDDict; // 0x78
	private Dictionary<ulong, ulong> m_PlayerHeroicMarkInfoCDDict; // 0x80
	private Dictionary<ulong, CSGetHeroicInfoRes> m_PlayerHeroicMarkInfoDict; // 0x88
	private Dictionary<ulong, bool> m_PlayerHeroicMarkInfoMasterRequestedDict; // 0x90
	private bool m_HeroicMarkHistoryEnabled; // 0x98
	private Dictionary<uint, List<uint>> m_DicBattleTypeToLoadingPregameInfo; // 0xA0
	private Dictionary<ulong, List<WeaponPowerTitleRecordInfo>> m_DictWeaponPowerTitleRecordInfo; // 0xA8
	private Dictionary<ulong, List<WeaponExpInfo>> m_DictWeaponExpInfo; // 0xB0
	private Dictionary<ulong, SelectedItems> m_DictWeaponSelectedItems; // 0xB8
	private Dictionary<ulong, List<WeaponAwardInfo>> m_DictWeaponAwardInfo; // 0xC0
	private Dictionary<ulong, Dictionary<uint, uint>> m_DictSelectedWeaponSkinIDFromWeaponID; // 0xC8
	private Dictionary<ulong, ulong> m_DictWeaponTitleRecordRequestColdTime; // 0xD0
	private UIModelProfile.SortWeaponPowerTitleRecordInfo m_SortWeaponPowerTitleRecordInfo; // 0xD8
	private Dictionary<ulong, CSGetVisitorsRes.VisitorRecord> m_RecentVisitorInfoDict; // 0xE0
	private Dictionary<uint, LevelRewardsDisplaysDesc> m_DictLevelToRewardDisplayDesc; // 0xE8
	private Dictionary<uint, List<uint>> m_DicCSPeakPregameInfoSubRelation; // 0xF0
	private Dictionary<uint, uint> m_DicCSPeakPregameInfoParentRelation; // 0xF8
	private uint m_RecentVisitorTotalNum; // 0x100
	private uint m_RecentVisitorTadayNum; // 0x104
	private uint m_NewAddRecentVisitorNum; // 0x108
	private int m_LastRecentVistorNum; // 0x10C
	private uint m_RequestShowBoardDataOrder; // 0x110
	private bool m_IsBanStateDisabledForCurrentRegion; // 0x114
	private bool m_IsBanStateDisabledInitialized; // 0x115
	private bool m_DisableCreatorNameColor; // 0x116
	private const int MAX_RECENTVISITORSHOW = 10;
	private ulong m_LastVisitorRequestStamp; // 0x118
	private const uint VisitorReuqestDetal = 3600;
	private uint m_ProfileBriefBoxIndex; // 0x120
	public const int MaxCountOfLoadingPlayerInfo = 3;
	private const int m_CDSecond = 300;
	private const int m_PersonSecond = 4;
	private const int m_BriefInfoSecond = 1800;
	private const uint PROFILE_WEAPON_REQUEST_CLOD_TIME = 180;
	private uint m_diamond; // 0x124
	public const int PropID_GetProfileSuccess = 1;
	public const int PropID_GetProfileFail = 2;
	public const int PropID_GetHistorystats = 4;
	public const int PropID_GetShowBoardDataSuccess = 8;
	public const int PropID_GetLiveTvDataSuccess = 16;
	public const int PropID_GetShowBoardAvatarDataSuccess = 32;
	public const int PropID_GetPersonalSettingSuccess = 64;
	public const int PropID_GetPlayerBriefInfoSuccess = 256;
	public const int PropID_GetPlayerRelationShipSuccess = 512;
	public const int PropID_GetPlayerHeroicMarkInfoSuccess = 2048;
	public const int PropID_SetLoadingShowPlayerInfoChoice = 4096;
	public const int PropID_GetProfileWeaponTitle = 8192;
	public const int PropID_RecentVisitorInfoRefresh = 16384;
	public const int PropID_PlayerModeStatsGet = 32768;
	public const int PropID_OccputationInfoGet = 65536;
	public const int PropID_OccputationInfoSet = 131072;
	public const int PropID_GetLevelRewardsDisplayDesc = 262144;
	public const int PropID_GetVisitorInteractionRecord = 524288;
	public const int PropID_GetLikedRecord = 1048576;
	public const int PropID_UpdateMMR = 1048576;
	public const int PropID_CreatorPrivilegeSwitchChanged = 2097152;
	public const int PropID_GrandmasterAwardReady = 4194304;
	public string DefaultSex; // 0x128
	public string DefaultShow; // 0x130
	public string DefaultOnLineTime; // 0x138
	public string DefaultActiveTime; // 0x140
	public string DefaultModePrefer; // 0x148
	public string DefaultSignature; // 0x150
	private bool m_IsUserSelf; // 0x158
	private CSGetInteractionRecordRes m_VisitorInteractionInfo; // 0x160
	private ulong m_LastGetVisitorInteractionInfoStamp; // 0x168
	private List<ulong> m_LikedAccountList; // 0x170
	private bool m_IsFirstGetLikeList; // 0x178
	private string IS_LIKE_UPDATE; // 0x180
	private const string PROFILERECENTVISITORUPDATE = "ProfileRecentVisitorUpdate_";
	private bool m_HasRequestLevelRewardsDisplayConfig; // 0x188
	private WaitingResponseHandler m_WaitingResponseHandle; // 0x190
	private const string KEY_ENTERED_PROFILE_SETTING_TAB_LOADINGINFO = "ENTERED_PROFILE_SETTING_TAB_LOADINGINFO";
	private Dictionary<ulong, OccpuationData> m_OccupationAccountDict; // 0x198
	private Dictionary<uint, List<OccupationProficiencyLevelDesc>> m_OccupationProficiencyDict; // 0x1A0
	private Dictionary<uint, OccupationDesc> m_OccupationDescDict; // 0x1A8
	private List<OccupationUpdateInfo> m_OccupationProficientUpdateInfoList; // 0x1B0
	private List<OccupationUpdateInfo> m_OccupationScoreUpdateInfoList; // 0x1B8
	private OccupationSettingDesc m_OccupationSettingDesc; // 0x1C0
	private const uint OCCUPATION_DETAILINFO_CD = 900;
	public const uint OCCUPATION_MAX_BOUND = 523390057;
	private bool m_IsOccupationRequesting; // 0x1C8
	private bool m_IsOccupationSelectRequesting; // 0x1C9
	[CompilerGenerated]
	private bool <IsJumpFromOccupationLobbyGuide>k__BackingField; // 0x1CA
	private uint m_CSSelectedOccputationId; // 0x1CC
	private uint m_BRSelectedOccputationId; // 0x1D0
	private uint m_CSPeakSelectedOccputationId; // 0x1D4
	private bool m_BRShowNewOccupation; // 0x1D8
	private bool m_CSShowNewOccupation; // 0x1D9
	private bool m_CSPeakShowNewOccupation; // 0x1DA
	private Dictionary<uint, CSGetPlayerModeStatsRes> m_PlayerModeStatsDic; // 0x1E0
	public ModeStatsScoreUpdateNtf CurModeStatsScoreUpdateNtf; // 0x1E8
	public const string LimitedTimeRankSeasonKey = "LimitedTimeRankSeasonKey_";

	// Properties
	public uint RecentVisitorTotalNum { get; }
	public uint RecentVisitorTodayNum { get; }
	public uint NewAddRecentVisitorNum { get; }
	public uint ProfileBriefBoxIndex { get; }
	public bool IsUserSelf { get; set; }
	public CSGetInteractionRecordRes VisitorInteractionInfo { get; set; }
	public List<ulong> LikedAccountList { get; }
	public bool IsFirstGetLikeList { get; set; }
	public List<MatchRecordPersonal> HistoryRecordList { get; }
	private WaitingResponseHandler WaitingResponseHandle { get; }
	public bool IsOccupationSelectRequesting { get; }
	public bool IsJumpFromOccupationLobbyGuide { get; set; }
	public bool OccupationShowEnable { get; }
	public bool EliteOccupationShowEnable { get; }
	public uint OccupationGameLimit { get; }
	public uint OccupationShowPercentLimit { get; }
	public uint CSSelectedOccputationId { get; }
	public uint BRSelectedOccputationId { get; }
	public uint CSPeakSelectedOccputationId { get; }
	public bool BRShowOccupationNew { get; }
	public bool CSShowOccupationNew { get; }
	public bool CSPeakShowOccupationNew { get; }

	// Methods

	// RVA: 0x4BDBCE8 Offset: 0x4BDBCE8 VA: 0x4BDBCE8
	public uint get_RecentVisitorTotalNum() { }

	// RVA: 0x4BDBD48 Offset: 0x4BDBD48 VA: 0x4BDBD48
	public uint get_RecentVisitorTodayNum() { }

	// RVA: 0x4BDBDA8 Offset: 0x4BDBDA8 VA: 0x4BDBDA8
	public uint get_NewAddRecentVisitorNum() { }

	// RVA: 0x4BDBE08 Offset: 0x4BDBE08 VA: 0x4BDBE08
	public uint get_ProfileBriefBoxIndex() { }

	// RVA: 0x4BDBE70 Offset: 0x4BDBE70 VA: 0x4BDBE70
	public List<uint> GetListLoadingPregameInfo(ELoadingBattleType loadingBattleType) { }

	// RVA: 0x4BDBF9C Offset: 0x4BDBF9C VA: 0x4BDBF9C
	public bool get_IsUserSelf() { }

	// RVA: 0x4BDBFF4 Offset: 0x4BDBFF4 VA: 0x4BDBFF4
	public void set_IsUserSelf(bool value) { }

	// RVA: 0x4BDC05C Offset: 0x4BDC05C VA: 0x4BDC05C
	public bool IsProfileDataPunished(ulong accountId) { }

	// RVA: 0x4BDC284 Offset: 0x4BDC284 VA: 0x4BDC284
	public CSGetInteractionRecordRes get_VisitorInteractionInfo() { }

	// RVA: 0x4BDC2DC Offset: 0x4BDC2DC VA: 0x4BDC2DC
	private void set_VisitorInteractionInfo(CSGetInteractionRecordRes value) { }

	// RVA: 0x4BDC344 Offset: 0x4BDC344 VA: 0x4BDC344
	public List<ulong> get_LikedAccountList() { }

	// RVA: 0x4BDC3A4 Offset: 0x4BDC3A4 VA: 0x4BDC3A4
	public bool get_IsFirstGetLikeList() { }

	// RVA: 0x4BDC404 Offset: 0x4BDC404 VA: 0x4BDC404
	public void set_IsFirstGetLikeList(bool value) { }

	// RVA: 0x4BDC46C Offset: 0x4BDC46C VA: 0x4BDC46C Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4BDC4CC Offset: 0x4BDC4CC VA: 0x4BDC4CC Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4BDC5C4 Offset: 0x4BDC5C4 VA: 0x4BDC5C4 Slot: 4
	public override void Init() { }

	// RVA: 0x4BDC81C Offset: 0x4BDC81C VA: 0x4BDC81C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4BDCD2C Offset: 0x4BDCD2C VA: 0x4BDCD2C
	public void OnStartMatch() { }

	// RVA: 0x4BDCE18 Offset: 0x4BDCE18 VA: 0x4BDCE18
	public List<MatchRecordPersonal> get_HistoryRecordList() { }

	// RVA: 0x4BDCE78 Offset: 0x4BDCE78 VA: 0x4BDCE78
	public void ProcessDiamondCost(DiamondCostRes res) { }

	// RVA: 0x4BDCEE0 Offset: 0x4BDCEE0 VA: 0x4BDCEE0
	public ECupTypeForHistoryRecord GetCupTypeForBR(uint rank, MHDHIJFMCHE groupMode) { }

	// RVA: 0x4BDCFAC Offset: 0x4BDCFAC VA: 0x4BDCFAC
	public uint GetDiamondCost() { }

	// RVA: 0x4BDD004 Offset: 0x4BDD004 VA: 0x4BDD004
	public Dictionary<uint, PersonalRecordData> GetPersonalRecordDict(uint matchMode) { }

	// RVA: 0x4BDD0C8 Offset: 0x4BDD0C8 VA: 0x4BDD0C8
	public void RequestVisitorInteractionRecord(bool force = false, uint httpOption = 0, HttpManager.EHttpChannel channel = 0, bool sendImmediately = false) { }

	// RVA: 0x4BDD408 Offset: 0x4BDD408 VA: 0x4BDD408
	private WaitingResponseHandler get_WaitingResponseHandle() { }

	// RVA: 0x4BDD4C0 Offset: 0x4BDD4C0 VA: 0x4BDD4C0
	public void RequestShowBoardData(EAccount.CallSignSrc callSignSrc, out uint requestShowBoardDataOrder, ulong account_id = 0, bool refreshavatar = false, bool forceRefreshAvatar = false, bool forceRequest = false, bool silence = false, LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 0, HttpManager.Priority priority = 0, bool sendImmediately = false) { }

	// RVA: 0x4BDE024 Offset: 0x4BDE024 VA: 0x4BDE024
	public void RequestPlayerBriefInfo(ulong account_id, Action callBackAfterBriefInfoRequestSuccess, bool isFriendRequestAdder = false) { }

	// RVA: 0x4BDC1C8 Offset: 0x4BDC1C8 VA: 0x4BDC1C8
	public AccountBriefInfo GetPlayerBriefInfo(ulong id) { }

	// RVA: 0x4BDE500 Offset: 0x4BDE500 VA: 0x4BDE500
	public void InvalidatePlayerBriefInfoCache(ulong accountId) { }

	// RVA: 0x4BDE5DC Offset: 0x4BDE5DC VA: 0x4BDE5DC
	public void RequestPersonalInfo(ulong account_id = 0, Action<ulong> callback, EAccount.CallSignSrc callSignSrc = 9) { }

	// RVA: 0x4BDEA88 Offset: 0x4BDEA88 VA: 0x4BDEA88
	private BadgeInfo GetSelfProfileBadgeInfo() { }

	// RVA: 0x4BDEB94 Offset: 0x4BDEB94 VA: 0x4BDEB94
	private void CompleteSelfRoleInfoResponse(AccountPersonalShowInfo info, uint previousRoles, BadgeInfo previousBadgeInfo, bool canAutoSetKOLBadge) { }

	// RVA: 0x4BDEE24 Offset: 0x4BDEE24 VA: 0x4BDEE24
	public static HeroicMarkSummarySnapshot BuildHeroicMarkSummary(Nullable<uint> heroic, Nullable<uint> master, Nullable<uint> grandmaster) { }

	// RVA: 0x4BDEF7C Offset: 0x4BDEF7C VA: 0x4BDEF7C
	public HeroicMarkSummarySnapshot GetHeroicMarkSummary(ulong accountId, bool isBR) { }

	// RVA: 0x4BDF1D8 Offset: 0x4BDF1D8 VA: 0x4BDF1D8
	public List<HeroicMarkHistoryEntry> GetHeroicMarkHistory(ulong accountId, bool isBR) { }

	// RVA: 0x4BDF260 Offset: 0x4BDF260 VA: 0x4BDF260
	public static List<HeroicMarkHistoryEntry> BuildHeroicMarkHistory(CSGetHeroicInfoRes data, bool isBR) { }

	// RVA: 0x4BDF97C Offset: 0x4BDF97C VA: 0x4BDF97C
	private static bool TryFillHeroicMarkHistoryCounts(List<HeroicMarkHistoryEntry> history, uint heroic, uint master, uint grandmaster) { }

	// RVA: 0x4BDF6C0 Offset: 0x4BDF6C0 VA: 0x4BDF6C0
	private static void SetHeroicMarkSeasonPeriod(HeroicMarkHistoryEntry entry, bool isBR) { }

	// RVA: 0x4BDFD88 Offset: 0x4BDFD88 VA: 0x4BDFD88
	public static uint GetHeroicMarkDisplaySeason(uint season, bool isBR) { }

	// RVA: 0x4BDFDFC Offset: 0x4BDFDFC VA: 0x4BDFDFC
	public void RequestGrandmasterAward(EHeroicMarkType mode, object receiver) { }

	// RVA: 0x4BE0090 Offset: 0x4BE0090 VA: 0x4BE0090
	public void RequestPlayerHeroicMarkInfo(ulong account_id, bool needMasterSeasons = false) { }

	// RVA: 0x4BDF0E0 Offset: 0x4BDF0E0 VA: 0x4BDF0E0
	public CSGetHeroicInfoRes GetPlayerHeroicMarkInfo(ulong account_id) { }

	// RVA: 0x4BE0668 Offset: 0x4BE0668 VA: 0x4BE0668
	public void RequestAllRelationshipStateInfo(ulong accid, bool force = false) { }

	// RVA: 0x4BE09BC Offset: 0x4BE09BC VA: 0x4BE09BC
	public List<IntimacyState> GetRelationShipInfo(ulong accid) { }

	// RVA: 0x4BDC10C Offset: 0x4BDC10C VA: 0x4BDC10C
	public AccountPersonalShowInfo GetPersonalShowData(ulong id) { }

	// RVA: 0x4BE0A80 Offset: 0x4BE0A80 VA: 0x4BE0A80
	public bool TryGetKOLRoleExpireTime(ulong accountID, ProfileCustomPrivilegeIconData badge, out ulong expireTime) { }

	// RVA: 0x4BE0DAC Offset: 0x4BE0DAC VA: 0x4BE0DAC
	public bool IsCreatorNameColorDisabled() { }

	// RVA: 0x4BE0E0C Offset: 0x4BE0E0C VA: 0x4BE0E0C
	public bool TrySyncCreatorPrivilegeSwitchesFromSummaryInfo(ulong accountId = 0) { }

	// RVA: 0x4BE106C Offset: 0x4BE106C VA: 0x4BE106C
	public void UpdateCreatorPrivilegeSwitches(bool disableNameColor) { }

	// RVA: 0x4BDDF90 Offset: 0x4BDDF90 VA: 0x4BDDF90
	private void TrySyncSelfCreatorPrivilegeSwitches(ulong accountId, ulong selfAccountId) { }

	// RVA: 0x4BE0F24 Offset: 0x4BE0F24 VA: 0x4BE0F24
	private void ApplyCreatorPrivilegeSwitches(bool disableNameColor) { }

	// RVA: 0x4BDDD80 Offset: 0x4BDDD80 VA: 0x4BDDD80
	private bool IsBanStateDisabledForCurrentRegion() { }

	// RVA: 0x4BE10D8 Offset: 0x4BE10D8 VA: 0x4BE10D8
	public bool IsAccountBannedState(ulong accountId) { }

	// RVA: 0x4BE1248 Offset: 0x4BE1248 VA: 0x4BE1248
	public BlacklistInfo GetBlacklistInfo(ulong accountId) { }

	// RVA: 0x4BE130C Offset: 0x4BE130C VA: 0x4BE130C
	private void UpdateBlacklistInfo(ulong accountId, BlacklistRes blacklistRes) { }

	// RVA: 0x4BE1468 Offset: 0x4BE1468 VA: 0x4BE1468
	public void OnPlayerClanChanged(ulong accountId) { }

	// RVA: 0x4BE1534 Offset: 0x4BE1534 VA: 0x4BE1534
	public AccountPrefers GetPersonalAccountPrefers(ulong id) { }

	// RVA: 0x4BE15BC Offset: 0x4BE15BC VA: 0x4BE15BC
	public void RequestPersonalData(uint type, ulong account_id = 0) { }

	// RVA: 0x4BE1850 Offset: 0x4BE1850 VA: 0x4BE1850
	public void RequestSetPesonalSetting(CSUpdateSocialBasicInfoReq req, bool refreshbattle = false) { }

	// RVA: 0x4BE1A1C Offset: 0x4BE1A1C VA: 0x4BE1A1C
	public void RequestRecentVisitorInfo(bool forceRequest = false, bool sendImmediately = false) { }

	// RVA: 0x4BE1D18 Offset: 0x4BE1D18 VA: 0x4BE1D18
	private void InitRecentVisitorDict(List<CSGetVisitorsRes.VisitorRecord> visitorRecords) { }

	// RVA: 0x4BE1F80 Offset: 0x4BE1F80 VA: 0x4BE1F80
	public void SetRecentVisitorVisitorNum() { }

	// RVA: 0x4BE2130 Offset: 0x4BE2130 VA: 0x4BE2130
	public void ClearNewAddVisitorNum() { }

	// RVA: 0x4BE2198 Offset: 0x4BE2198 VA: 0x4BE2198
	public List<CSGetVisitorsRes.VisitorRecord> GetRecentVisitorList() { }

	// RVA: 0x4BE25D4 Offset: 0x4BE25D4 VA: 0x4BE25D4
	public void RequestLoadingPlayerInfoSetting(List<uint> battleType) { }

	// RVA: 0x4BE2C10 Offset: 0x4BE2C10 VA: 0x4BE2C10
	public void RequestHistoryRecord(ulong account_id = 0) { }

	// RVA: 0x4BE2F24 Offset: 0x4BE2F24 VA: 0x4BE2F24
	public void ClearMatchModeCache() { }

	// RVA: 0x4BE2FB4 Offset: 0x4BE2FB4 VA: 0x4BE2FB4
	private PersonalRecordData AccountInfo2PersonalRecord(AccountInfoWithStatsToClient acInfo, uint type) { }

	// RVA: 0x4BE34FC Offset: 0x4BE34FC VA: 0x4BE34FC
	public void RefreshSelfShows(uint[] shows) { }

	// RVA: 0x4BE363C Offset: 0x4BE363C VA: 0x4BE363C
	public void RefreshPlayerTitleEqiuppedInfo(uint titleId) { }

	// RVA: 0x4BE373C Offset: 0x4BE373C VA: 0x4BE373C
	public void SetPlayerInfoTypeOnLoading(ELoadingBattleType loadingBattleType, uint[] listDataType) { }

	// RVA: 0x4BE38E8 Offset: 0x4BE38E8 VA: 0x4BE38E8
	public List<uint> GetDefaultChoices(ELoadingBattleType loadingBattleType) { }

	// RVA: 0x4BE3CAC Offset: 0x4BE3CAC VA: 0x4BE3CAC
	public bool IsShowPlayerInfoTypeOnLoading(ELoadingBattleType loadingBattleType, EAccount.Choices eDataType) { }

	// RVA: 0x4BE3D6C Offset: 0x4BE3D6C VA: 0x4BE3D6C
	public bool SetShowPlayerInfoTypeOnLoading(ELoadingBattleType loadingBattleType, EAccount.Choices eDataType, bool show) { }

	// RVA: 0x4BE3FE8 Offset: 0x4BE3FE8 VA: 0x4BE3FE8
	public bool SetCSPeakShowPlayerInfoTypeOnLoading(EAccount.Choices eDataType, bool show, List<uint> list) { }

	// RVA: 0x4BE44A0 Offset: 0x4BE44A0 VA: 0x4BE44A0
	public void SetDicPregameInfoRelationDesc() { }

	// RVA: 0x4BE49B0 Offset: 0x4BE49B0 VA: 0x4BE49B0
	public Dictionary<uint, List<uint>> GetDicCSPeakPregameInfoSubRelation() { }

	[IDTag(1)]
	// RVA: 0x4BE4A2C Offset: 0x4BE4A2C VA: 0x4BE4A2C
	public void GetRankLoadingPlayerInfoByType(ELoadingBattleType loadingBattleType, uint choiceType, BattleStatsInfo statsInfo, out string strTitle, out string strVal) { }

	[IDTag(0)]
	// RVA: 0x4BE4ADC Offset: 0x4BE4ADC VA: 0x4BE4ADC
	public void GetRankLoadingPlayerInfoByType(ELoadingBattleType loadingBattleType, uint choiceType, BattleStatsInfo statsInfo, ProfileDataPunishSwitchConfig punishConfig, out string strTitle, out string strVal) { }

	// RVA: 0x4BE5624 Offset: 0x4BE5624 VA: 0x4BE5624
	private string ModifyThousandData(uint data) { }

	// RVA: 0x4BE5758 Offset: 0x4BE5758 VA: 0x4BE5758
	public bool HaveEnteredProfileSettingTabLoadingInfo() { }

	// RVA: 0x4BE588C Offset: 0x4BE588C VA: 0x4BE588C
	public void EnterProfileSettingTabLoadingInfo() { }

	// RVA: 0x4BE5A0C Offset: 0x4BE5A0C VA: 0x4BE5A0C
	public bool HasHistoryRecord(ulong matchId) { }

	// RVA: 0x4BE5A84 Offset: 0x4BE5A84 VA: 0x4BE5A84
	public MatchRecordPersonal GetHistoryRecord(ulong matchId) { }

	[IDTag(1)]
	// RVA: 0x4BE5C74 Offset: 0x4BE5C74 VA: 0x4BE5C74
	public void ShowHistoryDetail(ulong matchId) { }

	[IDTag(0)]
	// RVA: 0x4BE5E14 Offset: 0x4BE5E14 VA: 0x4BE5E14
	public void ShowHistoryDetail(MatchRecordPersonal matchRecord) { }

	// RVA: 0x4BE6D4C Offset: 0x4BE6D4C VA: 0x4BE6D4C
	public bool HasGameBuff(ulong accountID) { }

	// RVA: 0x4BE6EB4 Offset: 0x4BE6EB4 VA: 0x4BE6EB4
	public uint GetMMr(ulong accoutnID, uint gameModeID) { }

	// RVA: 0x4BE711C Offset: 0x4BE711C VA: 0x4BE711C
	public void UpdateMMrInfo(UpdateMMRRes updateMmrRes) { }

	// RVA: 0x4BE7448 Offset: 0x4BE7448 VA: 0x4BE7448
	public string GetDefaultPersonalSignature() { }

	// RVA: 0x4BE74A8 Offset: 0x4BE74A8 VA: 0x4BE74A8
	public void ResetRequestLockAfterMatch() { }

	// RVA: 0x4BE75E4 Offset: 0x4BE75E4 VA: 0x4BE75E4
	public void RequestProfileWeaponData(bool isForce, ulong accountID) { }

	// RVA: 0x4BE79A0 Offset: 0x4BE79A0 VA: 0x4BE79A0
	public void RequestGiveLike(ulong id, string region, uint likes = 0, bool needSendEvent = true) { }

	// RVA: 0x4BE7C88 Offset: 0x4BE7C88 VA: 0x4BE7C88
	public void GetLikedRecord() { }

	// RVA: 0x4BE7E88 Offset: 0x4BE7E88 VA: 0x4BE7E88
	public void RequestLevelRewardsDisplayDesc() { }

	// RVA: 0x4BE80E4 Offset: 0x4BE80E4 VA: 0x4BE80E4
	public LevelRewardsDisplaysDesc GetNextStageLevelUpRewardInfo() { }

	// RVA: 0x4BE8350 Offset: 0x4BE8350 VA: 0x4BE8350
	public uint GetCurrentRewardStageLevel() { }

	// RVA: 0x4BE853C Offset: 0x4BE853C VA: 0x4BE853C
	public List<LevelRewardsDisplaysDesc> GetLevelRewardsDisplaysDescList() { }

	// RVA: 0x4BE85E8 Offset: 0x4BE85E8 VA: 0x4BE85E8
	public bool HasDictLevelToRewardDisplayDescProcessed() { }

	// RVA: 0x4BE8684 Offset: 0x4BE8684 VA: 0x4BE8684
	public void RefreshLikeButtonDaily() { }

	// RVA: 0x4BE87CC Offset: 0x4BE87CC VA: 0x4BE87CC
	public void UpdateLikeInfoNtf() { }

	// RVA: 0x4BE788C Offset: 0x4BE788C VA: 0x4BE788C
	private bool CheckInProfileWeaponDataColdTime(ulong accountID) { }

	// RVA: 0x4BE8820 Offset: 0x4BE8820 VA: 0x4BE8820
	private void SetProfileWeaponDataColdTime(ulong accountID) { }

	// RVA: 0x4BE88FC Offset: 0x4BE88FC VA: 0x4BE88FC
	private void ProcessWeaponPowerTitleRecordInfo(ulong accountID, List<WeaponPowerTitleRecordInfo> listTitleInfo) { }

	// RVA: 0x4BE8DA8 Offset: 0x4BE8DA8 VA: 0x4BE8DA8
	public List<WeaponPowerTitleRecordInfo> GetProfileWeaponTitleDataFromFilter(uint leaderboardMainType, uint season, uint weaponType, ulong accountID) { }

	// RVA: 0x4BE91A4 Offset: 0x4BE91A4 VA: 0x4BE91A4
	public uint GetFirstInProfileWeaponNodeMatchMode(ulong accountID, bool limitedCurrentSeason = true) { }

	// RVA: 0x4BE95A8 Offset: 0x4BE95A8 VA: 0x4BE95A8
	public static uint GetWeaponTitleRarityNum(uint titleCfgID) { }

	// RVA: 0x4BE962C Offset: 0x4BE962C VA: 0x4BE962C
	public uint GetSelectWeaponSkinIDFromAccoundIDAndWeaponID(ulong accountID, uint weaponID) { }

	// RVA: 0x4BE9728 Offset: 0x4BE9728 VA: 0x4BE9728
	private void ProcessSelectedWeaponSkinID(ulong accountID) { }

	// RVA: 0x4BE8BBC Offset: 0x4BE8BBC VA: 0x4BE8BBC
	public WeaponExpInfo GetWeaponProficiencyDataList(ulong accoundID, uint weaponID) { }

	// RVA: 0x4BE99A0 Offset: 0x4BE99A0 VA: 0x4BE99A0
	public bool IsWeaponProficiencyV2ByAccoundID(ulong accoundID, uint weaponID) { }

	// RVA: 0x4BE9C90 Offset: 0x4BE9C90 VA: 0x4BE9C90
	public bool get_IsOccupationSelectRequesting() { }

	[CompilerGenerated]
	// RVA: 0x4BE9CF0 Offset: 0x4BE9CF0 VA: 0x4BE9CF0
	public bool get_IsJumpFromOccupationLobbyGuide() { }

	[CompilerGenerated]
	// RVA: 0x4BE9CF8 Offset: 0x4BE9CF8 VA: 0x4BE9CF8
	public void set_IsJumpFromOccupationLobbyGuide(bool value) { }

	// RVA: 0x4BE9D00 Offset: 0x4BE9D00 VA: 0x4BE9D00
	public bool get_OccupationShowEnable() { }

	// RVA: 0x4BE9D84 Offset: 0x4BE9D84 VA: 0x4BE9D84
	public bool get_EliteOccupationShowEnable() { }

	// RVA: 0x4BE9DE8 Offset: 0x4BE9DE8 VA: 0x4BE9DE8
	public uint get_OccupationGameLimit() { }

	// RVA: 0x4BE9E60 Offset: 0x4BE9E60 VA: 0x4BE9E60
	public uint get_OccupationShowPercentLimit() { }

	// RVA: 0x4BE9ED8 Offset: 0x4BE9ED8 VA: 0x4BE9ED8
	public List<OccupationUpdateInfo> GetOccupationProficientUpdateInfoList() { }

	// RVA: 0x4BE9F38 Offset: 0x4BE9F38 VA: 0x4BE9F38
	public void SetOccupationUpdateInfoList(List<OccupationUpdateInfo> data, List<OccupationUpdateInfo> data2, uint gameMode) { }

	// RVA: 0x4BEA0D0 Offset: 0x4BEA0D0 VA: 0x4BEA0D0
	private void SetOccupationUpgradePrefs(uint gameMode) { }

	// RVA: 0x4BEA3EC Offset: 0x4BEA3EC VA: 0x4BEA3EC
	public uint get_CSSelectedOccputationId() { }

	// RVA: 0x4BEA444 Offset: 0x4BEA444 VA: 0x4BEA444
	public uint get_BRSelectedOccputationId() { }

	// RVA: 0x4BEA49C Offset: 0x4BEA49C VA: 0x4BEA49C
	public uint get_CSPeakSelectedOccputationId() { }

	// RVA: 0x4BEA4FC Offset: 0x4BEA4FC VA: 0x4BEA4FC
	public bool get_BRShowOccupationNew() { }

	// RVA: 0x4BEA554 Offset: 0x4BEA554 VA: 0x4BEA554
	public bool get_CSShowOccupationNew() { }

	// RVA: 0x4BEA5AC Offset: 0x4BEA5AC VA: 0x4BEA5AC
	public bool get_CSPeakShowOccupationNew() { }

	// RVA: 0x4BEA60C Offset: 0x4BEA60C VA: 0x4BEA60C
	public uint GetCSPeakOccupationShow(ulong accountID) { }

	// RVA: 0x4BDCC30 Offset: 0x4BDCC30 VA: 0x4BDCC30
	private void ResetOccpuationData() { }

	// RVA: 0x4BEA69C Offset: 0x4BEA69C VA: 0x4BEA69C
	public OccpuationData GetOccpationDetailInfo(ulong accountId) { }

	// RVA: 0x4BEA77C Offset: 0x4BEA77C VA: 0x4BEA77C
	public bool TryGetSelectedOccupationInfo(ulong accountId, uint matchMode, out OccupationSeasonInfo selected) { }

	// RVA: 0x4BEAB68 Offset: 0x4BEAB68 VA: 0x4BEAB68
	private void UpdateSelectedOccupationCache(uint occupationId, uint matchMode) { }

	// RVA: 0x4BEAEA8 Offset: 0x4BEAEA8 VA: 0x4BEAEA8
	public bool IsOccupationAccountInCache(ulong accountID) { }

	// RVA: 0x4BEA030 Offset: 0x4BEA030 VA: 0x4BEA030
	public void ResetOccupationAccountCacheTime(ulong accountID) { }

	// RVA: 0x4BEB188 Offset: 0x4BEB188 VA: 0x4BEB188
	public void RequestOccupationDataByID(ulong accountId) { }

	// RVA: 0x4BEB5C4 Offset: 0x4BEB5C4 VA: 0x4BEB5C4
	public void RequestOthersOccupationData(ulong accountId) { }

	// RVA: 0x4BEB26C Offset: 0x4BEB26C VA: 0x4BEB26C
	public void RequestLocalUserOccupationData(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4BEB934 Offset: 0x4BEB934 VA: 0x4BEB934
	public void ProcessLocalUserOccuaptionInfo(CSGetOccupationInfoRes res) { }

	// RVA: 0x4BEBEB0 Offset: 0x4BEBEB0 VA: 0x4BEBEB0
	private void UpdateOccupationTips() { }

	// RVA: 0x4BEBB8C Offset: 0x4BEBB8C VA: 0x4BEBB8C
	private void UpdateOccputationInfo(ulong accountId, OccupationDetailInfo info) { }

	// RVA: 0x4BEC660 Offset: 0x4BEC660 VA: 0x4BEC660
	private void TryProcessOccupationInitData(OccupationDetailInfo detailInfo) { }

	// RVA: 0x4BEC91C Offset: 0x4BEC91C VA: 0x4BEC91C
	public void RequestSetOccupationSelect(uint occupationId, uint matchMode, uint gameMode, uint externVal = 0) { }

	// RVA: 0x4BECDF8 Offset: 0x4BECDF8 VA: 0x4BECDF8
	public void ProcessOccupationConfig(CSGetOccupationDescRes res) { }

	// RVA: 0x4BED590 Offset: 0x4BED590 VA: 0x4BED590
	public uint GetProficientLevelPoint(uint id, uint level) { }

	// RVA: 0x4BED77C Offset: 0x4BED77C VA: 0x4BED77C
	public OccupationProficiencyLevelDesc GetOccupationLevelDesc(uint id, ulong proficients) { }

	// RVA: 0x4BED964 Offset: 0x4BED964 VA: 0x4BED964
	public OccupationDesc GetOccupationDescByID(uint occupationId) { }

	// RVA: 0x4BEDA28 Offset: 0x4BEDA28 VA: 0x4BEDA28
	public void RequestShowProfileOccupation(bool show) { }

	// RVA: 0x4BEDC64 Offset: 0x4BEDC64 VA: 0x4BEDC64
	public void RequestSetShowProfileOccupation(uint matchMode, uint gameMode) { }

	// RVA: 0x4BEDEA4 Offset: 0x4BEDEA4 VA: 0x4BEDEA4
	public string GetOccupationSprite(uint id, uint level) { }

	// RVA: 0x4BEE018 Offset: 0x4BEE018 VA: 0x4BEE018
	public bool IsEliteOccupation(uint id, uint level) { }

	// RVA: 0x4BEE17C Offset: 0x4BEE17C VA: 0x4BEE17C
	public ResourceID GetOccupationEliteVFXRes(uint id) { }

	// RVA: 0x4BEE394 Offset: 0x4BEE394 VA: 0x4BEE394
	public uint[] GetRecuritAvalibleOccupationID(uint gameMode) { }

	// RVA: 0x4BEE888 Offset: 0x4BEE888 VA: 0x4BEE888
	public void RequestPlayerGameModeStatsByMode(MapModeData mapModeData, bool forceRequest = false) { }

	// RVA: 0x4BEEC78 Offset: 0x4BEEC78 VA: 0x4BEEC78
	public void OnModeStatsScoreUpdateNtf(ModeStatsScoreUpdateNtf ntfData) { }

	// RVA: 0x4BEECE0 Offset: 0x4BEECE0 VA: 0x4BEECE0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4BEF5C8 Offset: 0x4BEF5C8 VA: 0x4BEF5C8
	private void <RequestVisitorInteractionRecord>b__114_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4BEFB2C Offset: 0x4BEFB2C VA: 0x4BEFB2C
	private void <RequestSetPesonalSetting>b__151_0(HttpErrorCode errorCode, object obj) { }

	[CompilerGenerated]
	// RVA: 0x4BEFD10 Offset: 0x4BEFD10 VA: 0x4BEFD10
	private void <RequestRecentVisitorInfo>b__152_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4BEFF64 Offset: 0x4BEFF64 VA: 0x4BEFF64
	private void <RequestHistoryRecord>b__158_0(HttpErrorCode errorCode, object obj) { }

	[CompilerGenerated]
	// RVA: 0x4BF025C Offset: 0x4BF025C VA: 0x4BF025C
	private void <GetLikedRecord>b__187_0(HttpErrorCode errorCode, object obj) { }

	[CompilerGenerated]
	// RVA: 0x4BF03F8 Offset: 0x4BF03F8 VA: 0x4BF03F8
	private void <RequestLevelRewardsDisplayDesc>b__188_0(HttpErrorCode errorCode, object obj) { }

	[CompilerGenerated]
	// RVA: 0x4BF0658 Offset: 0x4BF0658 VA: 0x4BF0658
	private void <RequestLocalUserOccupationData>b__261_0(HttpErrorCode errorCode, object obj) { }

	// RVA: 0x4BF08BC Offset: 0x4BF08BC VA: 0x4BF08BC
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4BF08C4 Offset: 0x4BF08C4 VA: 0x4BF08C4
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4BF08CC Offset: 0x4BF08CC VA: 0x4BF08CC
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class SortWeaponPowerTitleRecordInfo : IComparer<WeaponPowerTitleRecordInfo> // TypeDefIndex: 26809
{

	// Methods

	// RVA: 0x4BF08D4 Offset: 0x4BF08D4 VA: 0x4BF08D4 Slot: 4
	public int Compare(WeaponPowerTitleRecordInfo x, WeaponPowerTitleRecordInfo y) { }

	// RVA: 0x4BF0ADC Offset: 0x4BF0ADC VA: 0x4BF0ADC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum OccupationType // TypeDefIndex: 26810
{

	// Fields
	public int value__; // 0x0
	public const UIModelProfile.OccupationType None = 0;
	public const UIModelProfile.OccupationType RifleMan = 1;
	public const UIModelProfile.OccupationType Sniper = 2;
	public const UIModelProfile.OccupationType Rusher = 3;
	public const UIModelProfile.OccupationType Supporter = 4;
	public const UIModelProfile.OccupationType Bomber = 5;
	public const UIModelProfile.OccupationType UpperLimit = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26811
{

	// Fields
	public static readonly UIModelProfile.<>c <>9; // 0x0
	public static Comparison<CSGetInteractionRecordRes.InteractionRecord> <>9__114_1; // 0x8
	public static Comparison<HeroicMarkHistoryEntry> <>9__128_0; // 0x10
	public static Comparison<CSGetVisitorsRes.VisitorRecord> <>9__156_0; // 0x18
	public static Func<uint, uint> <>9__157_1; // 0x20
	public static Comparison<OccupationProficiencyLevelDesc> <>9__267_0; // 0x28

	// Methods

	// RVA: 0x4BF0AE4 Offset: 0x4BF0AE4 VA: 0x4BF0AE4
	private static void .cctor() { }

	// RVA: 0x4BF0B48 Offset: 0x4BF0B48 VA: 0x4BF0B48
	public void .ctor() { }

	// RVA: 0x4BF0B50 Offset: 0x4BF0B50 VA: 0x4BF0B50
	internal int <RequestVisitorInteractionRecord>b__114_1(CSGetInteractionRecordRes.InteractionRecord x, CSGetInteractionRecordRes.InteractionRecord y) { }

	// RVA: 0x4BF0B78 Offset: 0x4BF0B78 VA: 0x4BF0B78
	internal int <BuildHeroicMarkHistory>b__128_0(HeroicMarkHistoryEntry left, HeroicMarkHistoryEntry right) { }

	// RVA: 0x4BF0BA0 Offset: 0x4BF0BA0 VA: 0x4BF0BA0
	internal int <GetRecentVisitorList>b__156_0(CSGetVisitorsRes.VisitorRecord x, CSGetVisitorsRes.VisitorRecord y) { }

	// RVA: 0x4BF0BC8 Offset: 0x4BF0BC8 VA: 0x4BF0BC8
	internal uint <RequestLoadingPlayerInfoSetting>b__157_1(uint e) { }

	// RVA: 0x4BF0BD0 Offset: 0x4BF0BD0 VA: 0x4BF0BD0
	internal int <ProcessOccupationConfig>b__267_0(OccupationProficiencyLevelDesc a, OccupationProficiencyLevelDesc b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass118_0 // TypeDefIndex: 26812
{

	// Fields
	public UIModelProfile <>4__this; // 0x10
	public ulong account_id; // 0x18
	public UIModelUser roleInfoUser; // 0x20
	public bool isSelf; // 0x28
	public HttpRequest roleInfoRequest; // 0x30
	public UIModelRole roleModel; // 0x38
	public uint badgeInfoRevision; // 0x40
	public CSGetPlayerPersonalShowReq req; // 0x48
	public uint roleInfoRevision; // 0x50
	public ulong selfAccountID; // 0x58
	public bool refreshavatar; // 0x60
	public bool forceRefreshAvatar; // 0x61
	public string waitingID; // 0x68

	// Methods

	// RVA: 0x4BF0C00 Offset: 0x4BF0C00 VA: 0x4BF0C00
	public void .ctor() { }

	// RVA: 0x4BF0C08 Offset: 0x4BF0C08 VA: 0x4BF0C08
	internal void <RequestShowBoardData>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass119_0 // TypeDefIndex: 26813
{

	// Fields
	public UIModelProfile <>4__this; // 0x10
	public ulong account_id; // 0x18
	public CSGetPlayerBriefInfoReq req; // 0x20
	public bool isFriendRequestAdder; // 0x28
	public Action callBackAfterBriefInfoRequestSuccess; // 0x30

	// Methods

	// RVA: 0x4BF1440 Offset: 0x4BF1440 VA: 0x4BF1440
	public void .ctor() { }

	// RVA: 0x4BF1448 Offset: 0x4BF1448 VA: 0x4BF1448
	internal void <RequestPlayerBriefInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass122_0 // TypeDefIndex: 26814
{

	// Fields
	public UIModelProfile <>4__this; // 0x10
	public ulong account_id; // 0x18
	public UIModelUser roleInfoUser; // 0x20
	public bool isSelf; // 0x28
	public HttpRequest roleInfoRequest; // 0x30
	public UIModelRole roleModel; // 0x38
	public uint badgeInfoRevision; // 0x40
	public CSGetPlayerPersonalShowReq req; // 0x48
	public uint roleInfoRevision; // 0x50
	public ulong selfAccountID; // 0x58
	public Action<ulong> callback; // 0x60

	// Methods

	// RVA: 0x4BF17D0 Offset: 0x4BF17D0 VA: 0x4BF17D0
	public void .ctor() { }

	// RVA: 0x4BF17D8 Offset: 0x4BF17D8 VA: 0x4BF17D8
	internal void <RequestPersonalInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass132_0 // TypeDefIndex: 26815
{

	// Fields
	public EHeroicMarkType mode; // 0x10
	public UIModelProfile <>4__this; // 0x18
	public object receiver; // 0x20
	public ulong account; // 0x28

	// Methods

	// RVA: 0x4BF1B84 Offset: 0x4BF1B84 VA: 0x4BF1B84
	public void .ctor() { }

	// RVA: 0x4BF1B8C Offset: 0x4BF1B8C VA: 0x4BF1B8C
	internal void <RequestGrandmasterAward>b__0(HttpErrorCode error, object response) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass133_0 // TypeDefIndex: 26816
{

	// Fields
	public bool historyEnabled; // 0x10
	public UIModelProfile <>4__this; // 0x18
	public ulong account_id; // 0x20
	public CSGetHeroicInfoReq req; // 0x28
	public uint cdTime; // 0x30

	// Methods

	// RVA: 0x4BF1D84 Offset: 0x4BF1D84 VA: 0x4BF1D84
	public void .ctor() { }

	// RVA: 0x4BF1D8C Offset: 0x4BF1D8C VA: 0x4BF1D8C
	internal void <RequestPlayerHeroicMarkInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass135_0 // TypeDefIndex: 26817
{

	// Fields
	public UIModelProfile <>4__this; // 0x10
	public ulong accid; // 0x18

	// Methods

	// RVA: 0x4BF201C Offset: 0x4BF201C VA: 0x4BF201C
	public void .ctor() { }

	// RVA: 0x4BF2024 Offset: 0x4BF2024 VA: 0x4BF2024
	internal void <RequestAllRelationshipStateInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass150_0 // TypeDefIndex: 26818
{

	// Fields
	public UIModelProfile <>4__this; // 0x10
	public uint matchMode; // 0x18

	// Methods

	// RVA: 0x4BF224C Offset: 0x4BF224C VA: 0x4BF224C
	public void .ctor() { }

	// RVA: 0x4BF2254 Offset: 0x4BF2254 VA: 0x4BF2254
	internal void <RequestPersonalData>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass157_0 // TypeDefIndex: 26819
{

	// Fields
	public UIModelProfile <>4__this; // 0x10
	public List<uint> battleType; // 0x18
	public CSSetPregameShowChoicesReq req; // 0x20

	// Methods

	// RVA: 0x4BF2634 Offset: 0x4BF2634 VA: 0x4BF2634
	public void .ctor() { }

	// RVA: 0x4BF263C Offset: 0x4BF263C VA: 0x4BF263C
	internal void <RequestLoadingPlayerInfoSetting>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass185_0 // TypeDefIndex: 26820
{

	// Fields
	public UIModelProfile <>4__this; // 0x10
	public ulong accountID; // 0x18

	// Methods

	// RVA: 0x4BF2884 Offset: 0x4BF2884 VA: 0x4BF2884
	public void .ctor() { }

	// RVA: 0x4BF288C Offset: 0x4BF288C VA: 0x4BF288C
	internal void <RequestProfileWeaponData>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass186_0 // TypeDefIndex: 26821
{

	// Fields
	public bool needSendEvent; // 0x10
	public uint likes; // 0x14
	public ulong id; // 0x18

	// Methods

	// RVA: 0x4BF2A50 Offset: 0x4BF2A50 VA: 0x4BF2A50
	public void .ctor() { }

	// RVA: 0x4BF2A58 Offset: 0x4BF2A58 VA: 0x4BF2A58
	internal void <RequestGiveLike>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass255_0 // TypeDefIndex: 26822
{

	// Fields
	public OccupationDetailInfo detail; // 0x10
	public uint matchMode; // 0x18
	public uint seasonId; // 0x1C

	// Methods

	// RVA: 0x4BF2B1C Offset: 0x4BF2B1C VA: 0x4BF2B1C
	public void .ctor() { }

	// RVA: 0x4BF2B24 Offset: 0x4BF2B24 VA: 0x4BF2B24
	internal bool <TryGetSelectedOccupationInfo>b__1(OccupationInfo item) { }

	// RVA: 0x4BF2B54 Offset: 0x4BF2B54 VA: 0x4BF2B54
	internal bool <TryGetSelectedOccupationInfo>b__0(OccupationSeasonInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass256_0 // TypeDefIndex: 26823
{

	// Fields
	public uint matchMode; // 0x10
	public uint occupationId; // 0x14

	// Methods

	// RVA: 0x4BF2B90 Offset: 0x4BF2B90 VA: 0x4BF2B90
	public void .ctor() { }

	// RVA: 0x4BF2B98 Offset: 0x4BF2B98 VA: 0x4BF2B98
	internal bool <UpdateSelectedOccupationCache>b__0(OccupationSeasonInfo item) { }

	// RVA: 0x4BF2BBC Offset: 0x4BF2BBC VA: 0x4BF2BBC
	internal bool <UpdateSelectedOccupationCache>b__1(OccupationInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass260_0 // TypeDefIndex: 26824
{

	// Fields
	public UIModelProfile <>4__this; // 0x10
	public ulong accountId; // 0x18

	// Methods

	// RVA: 0x4BF2BE0 Offset: 0x4BF2BE0 VA: 0x4BF2BE0
	public void .ctor() { }

	// RVA: 0x4BF2BE8 Offset: 0x4BF2BE8 VA: 0x4BF2BE8
	internal void <RequestOthersOccupationData>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass266_0 // TypeDefIndex: 26825
{

	// Fields
	public UIModelProfile <>4__this; // 0x10
	public uint matchMode; // 0x18
	public uint occupationId; // 0x1C
	public uint externVal; // 0x20

	// Methods

	// RVA: 0x4BF2F30 Offset: 0x4BF2F30 VA: 0x4BF2F30
	public void .ctor() { }

	// RVA: 0x4BF2F38 Offset: 0x4BF2F38 VA: 0x4BF2F38
	internal void <RequestSetOccupationSelect>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass271_0 // TypeDefIndex: 26826
{

	// Fields
	public UIModelProfile <>4__this; // 0x10
	public bool show; // 0x18

	// Methods

	// RVA: 0x4BF345C Offset: 0x4BF345C VA: 0x4BF345C
	public void .ctor() { }

	// RVA: 0x4BF3464 Offset: 0x4BF3464 VA: 0x4BF3464
	internal void <RequestShowProfileOccupation>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass272_0 // TypeDefIndex: 26827
{

	// Fields
	public UIModelProfile <>4__this; // 0x10
	public uint matchMode; // 0x18

	// Methods

	// RVA: 0x4BF350C Offset: 0x4BF350C VA: 0x4BF350C
	public void .ctor() { }

	// RVA: 0x4BF3514 Offset: 0x4BF3514 VA: 0x4BF3514
	internal void <RequestSetShowProfileOccupation>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass280_0 // TypeDefIndex: 26828
{

	// Fields
	public UIModelProfile <>4__this; // 0x10
	public uint mode; // 0x18
	public MapModeData mapModeData; // 0x20

	// Methods

	// RVA: 0x4BF3648 Offset: 0x4BF3648 VA: 0x4BF3648
	public void .ctor() { }

	// RVA: 0x4BF3650 Offset: 0x4BF3650 VA: 0x4BF3650
	internal void <RequestPlayerGameModeStatsByMode>b__0(HttpErrorCode errorCode, object res) { }
}
