// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILeaderBoardNewController : UIPreviewNavigationController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 22469
{

	// Fields
	private UILeaderBoardNewView m_View; // 0x150
	private UINavigationData m_NavData; // 0x158
	public bool m_LeaderBoardMenuCreated; // 0x160
	private int m_RequestPropIDs; // 0x164
	private Action m_RefreshList; // 0x168
	private List<PVELeaderboardRewardDesc> m_CurPVELeaderboardRewards; // 0x170
	private UILeaderBoardItemNewController m_SelfRankUI; // 0x178
	private UILeaderBoardItemNewController.DisplayType m_ListItemDisplayType; // 0x180
	private string m_DeepLink; // 0x188
	private bool m_IsInitPveInfo; // 0x190
	private PVEDifficultyAttributeRuleDesc m_PVE2DifficultyAttributeRule; // 0x198
	private PVEDifficultyAttributeRuleDesc m_PVEInfiniteDifficultyAttributeRule; // 0x1A0
	private PVEDifficultyAttributeRuleDesc m_CurSelectedPVEDifficultyAttributeRule; // 0x1A8
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0x1B0
	private UIModelLeaderBoard m_ModelLeaderBoard; // 0x1B8
	private UIModelHuntingGround m_ModelHuntingGround; // 0x1C0
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0x1C8
	private UIModelLadderMatch m_ModelLadderMatch; // 0x1D0
	private UIModelWeaponPower m_ModelWeaponPower; // 0x1D8
	private UIModelAreaLeaderBoard m_ModelAreaLeaderBoard; // 0x1E0
	private UIModelClanWarV2 m_ModelClanWar; // 0x1E8
	private UIModelClanWarChampionship m_ModelClanWarChampionship; // 0x1F0
	private UIModelClan m_ModelClan; // 0x1F8
	private UIModelCollectionCustom m_ModelCollectionCustom; // 0x200
	private UIModelWishList m_ModelWishList; // 0x208
	private UIModelInventory m_ModelInventory; // 0x210
	private uint m_CSRankLeaderBoardMinRank; // 0x218
	private uint m_BRRankLeaderBoardMinRank; // 0x21C
	private List<StandardTabItemViewData> m_MainTabDataList; // 0x220
	private List<List<StandardSubTabItemViewData>> m_SubTabDataList; // 0x228
	private List<UILeaderBoardNewController.UIActiveState> m_DelayShowUIs; // 0x230
	private UIPopWndStandardDrawerTabRemakeController m_DrawerTabCtrl; // 0x238
	private List<FilterItemData> m_ToggleDataList; // 0x240
	private List<UIPopMenuLeaderBoardControler> m_PopMenusList; // 0x248
	private Dictionary<string, Action> m_DicCallBack; // 0x250
	private List<string> m_Filters; // 0x258
	private Dictionary<string, List<FilterData>> m_DicFilterData; // 0x260
	private List<TabInfo> m_TabList; // 0x268
	private int m_BGWidth1; // 0x270
	private int m_BGWidth2; // 0x274
	private int m_BGWidth3; // 0x278
	private UILeaderBoardNewController.EStyle m_CurrStyle; // 0x27C
	private ulong m_SelectedAccountID; // 0x280
	private bool m_SelectedIsAnonymous; // 0x288
	private bool m_InitedBGWidth; // 0x289
	private bool m_IsLadderLeaderBoard; // 0x28A
	private WishListLeaderboardPeriod m_CurrentWishListLeaderboardPeriod; // 0x28C
	private WishListLeaderboardItem m_SelectedWishListLeaderboardItem; // 0x290
	private UIRoot uiRoot; // 0x298
	private UILaunchTagFrameController m_LaunchTag; // 0x2A0
	private uint m_RequestBoardID; // 0x2A8
	private int m_LeaderBoardType; // 0x2AC
	private Dictionary<int, Action> m_GuildWarIndivdual_RoundSelect_Action; // 0x2B0
	private Dictionary<int, Action> m_GuildWarGuild_Country_RoundSelect_Action; // 0x2B8
	private Dictionary<int, Action> m_GuildWarGuild_Province_RoundSelect_Action; // 0x2C0
	private Dictionary<int, Action> m_GuildWarGuild_City_RoundSelect_Action; // 0x2C8
	private Dictionary<int, Action> m_GuildWarGuild_Region_RoundSelect_Action; // 0x2D0
	private const int ROUND_INVALID = -1;
	private const int SelfBGPadding = 6;
	private const uint GuildTypeRegion = 99;
	private int m_GuildWarRound; // 0x2D8
	public static string GUILD_ACTIVE_LOCATED; // 0x0
	private UILadderLeaderBoardController m_LadderLeaderCtrl; // 0x2E0
	public const string DL_Rank = "RANK";
	public const string DL_CSRank = "CSRANK";
	public const string DL_Guild = "GUILD";
	public const string DL_GuildHonor = "GUILDHONOR";
	public const string DL_WarInfoIndividual = "WARINDIVIDUAL";
	public const string DL_WarInfoGuild = "WARGUILD";
	public const string DL_GuildActive = "GUILDACTIVE";
	public const string DL_WarChampionshipInfoGuild = "WARCHAMPIONSHIP";
	public const string DL_Badges = "BADGES";
	public const string DL_HuntingGround = "HUNTINGGROUND";
	public const string DL_Friend = "FRIEND";
	public const string DL_Region = "REGION";
	public const string DL_Global = "GLOBAL";
	public const string DL_Country = "COUNTRY";
	public const string DL_Province = "PROVINCE";
	public const string DL_City = "CITY";
	public const string DL_LadderMatch = "LadderMatch";
	public const string DL_WeaponPower = "WeaponPower";
	public const string DL_Peak = "Peak";
	public const string DL_CsPeak = "CsPeak";
	public const string DL_LimitedTimeRank = "LimitedTimeRank";
	public const string DL_Kill = "KILL";
	public const string DL_Win = "WIN";
	public const string DL_KD = "KD";
	public const string DL_Score = "SCORE";
	public const string DL_GuildWeek = "GUILDWEEK";
	public const string DL_GuildTotal = "GUILDTOTAL";
	public const string DL_SOLO = "SOLO";
	public const string DL_DUO = "DUO";
	public const string DL_SQUA = "SQUA";
	public const string DL_PVETimeLimit = "PVETimeLimit";
	public const string DL_PVEInfinite = "Infinite";
	public const string DL_ROUND = "ROUND";
	public const string DL_HIPPOCRISIS = "HIPPOCRISIS";
	public const string DL_WORTH = "WORTH";
	public const string DL_PROFIT = "PROFIT";
	public const string DL_PRIME = "PRIME";
	public const string DL_WISHLIST = "WISHLIST";
	public const string DL_WEEK = "WEEK";
	public const string DL_TOTAL = "TOTAL";
	public const string DL_MONTH = "MONTH";
	public const string DL_YEAR = "YEAR";
	public static readonly string DL_RankFriendKillSOLO; // 0x8
	public static readonly string DL_RankFriendKillDUO; // 0x10
	public static readonly string DL_RankFriendKillSQUA; // 0x18
	public static readonly string DL_RankFriendWinSOLO; // 0x20
	public static readonly string DL_RankFriendWinDUO; // 0x28
	public static readonly string DL_RankFriendWinSQUA; // 0x30
	public static readonly string DL_RankFriendKDSOLO; // 0x38
	public static readonly string DL_RankFriendKDDUO; // 0x40
	public static readonly string DL_RankFriendKDSQUA; // 0x48
	public static readonly string DL_RankRegionKillSOLO; // 0x50
	public static readonly string DL_RankRegionKillDUO; // 0x58
	public static readonly string DL_RankRegionKillSQUA; // 0x60
	public static readonly string DL_RankRegionWinSOLO; // 0x68
	public static readonly string DL_RankRegionWinDUO; // 0x70
	public static readonly string DL_RankRegionWinSQUA; // 0x78
	public static readonly string DL_RankRegionKDSOLO; // 0x80
	public static readonly string DL_RankRegionKDDUO; // 0x88
	public static readonly string DL_RankRegionKDSQUA; // 0x90
	public static readonly string DL_CSRankFriendKill; // 0x98
	public static readonly string DL_CSRankFriendWin; // 0xA0
	public static readonly string DL_CSRankFriendKD; // 0xA8
	public static readonly string DL_CSRankRegionKill; // 0xB0
	public static readonly string DL_CSRankRegionWin; // 0xB8
	public static readonly string DL_CSRankRegionKD; // 0xC0
	public static readonly string DL_GuildHonorRegionWeek; // 0xC8
	public static readonly string DL_GuildHonorRegionTotal; // 0xD0
	public static readonly string DL_GuildHonorGlobal; // 0xD8
	public static readonly string DL_GuildGlobalActive; // 0xE0
	public static readonly string DL_GuildCountryActive; // 0xE8
	public static readonly string DL_GuildProvinceActive; // 0xF0
	public static readonly string DL_GuildCityActive; // 0xF8
	public static readonly string DL_GuildWarIndivdual; // 0x100
	public static readonly string DL_GuildWarGuild; // 0x108
	public static readonly string DL_GuildWarGuildChampionship; // 0x110
	public static readonly string DL_GuildWarGuildChampionshipCountry; // 0x118
	public static readonly string DL_EPBadgesFriend; // 0x120
	public static readonly string DL_EPBadgesRegion; // 0x128
	public static readonly string DL_EPBadgesGlobal; // 0x130
	public static readonly string DL_FriendPVETimeLimit; // 0x138
	public static readonly string DL_RegionPVETimeLimit; // 0x140
	public static readonly string DL_FriendPVEInfinite; // 0x148
	public static readonly string DL_RegionPVEInfinite; // 0x150
	public static readonly string DL_FriendHippoCrisisRank; // 0x158
	public static readonly string DL_RegionHippoCrisisRank; // 0x160
	public static readonly string DL_FriendHippoCrisisWorth; // 0x168
	public static readonly string DL_RegionHippoCrisisWorth; // 0x170
	public static readonly string DL_FriendHippoCrisisProfit; // 0x178
	public static readonly string DL_RegionHippoCrisisProfit; // 0x180
	public static readonly string DL_PrimeFriendMonthly; // 0x188
	public static readonly string DL_PrimeFriendYearly; // 0x190
	public static readonly string DL_PrimeFriendTotal; // 0x198
	public static readonly string DL_PrimeRegionMonthly; // 0x1A0
	public static readonly string DL_PrimeRegionYearly; // 0x1A8
	public static readonly string DL_PrimeRegionTotal; // 0x1B0
	public static readonly string DL_WishListWeek; // 0x1B8
	public static readonly string DL_WishListMonth; // 0x1C0
	public LeaderBoardInfo m_SelectedInfo; // 0x2E8
	private bool m_ClanLocalWeekSelected; // 0x2F0
	private bool m_ClanActiveSelected; // 0x2F1
	private bool m_NeedToRefreshClanLeaderBoard; // 0x2F2
	private Vector3 m_RankTitlePosition; // 0x2F4
	public const int RANK_POS_FIX = 20;
	private const float BG_LINE_DEFAULT_POSY = 282;
	private const float BG_LINE_RANK_POSY = 232;
	private const int WISH_RANK_SCROLLVIEW_FIX = 580;
	private float m_ScrollViewOriSize; // 0x300
	private Vector4 m_ScrollViewOriClipRegion; // 0x304
	private const int WISH_RANK_PREVIEWBORDER_FIX = 20;
	private const string LOG_WISH_LIST_RANKING_TAB = "WishListRankingTab";
	private const string LOG_WISH_LIST_RANKING_WEEK = "WishListRankingWeek";
	private const string LOG_WISH_LIST_RANKING_MONTH = "WishListRankingMonth";
	private const string LOG_WISH_LIST_RANKING_GO_TO_GET = "WishListRankingGoToGet";
	private bool m_CurrentShowRuleBtn; // 0x314

	// Properties
	public int CurRequestPropIDs { get; }
	private int GuildWarRound { get; }
	private UILadderLeaderBoardController LadderLeaderCtrl { get; }

	// Methods

	// RVA: 0x3AE0158 Offset: 0x3AE0158 VA: 0x3AE0158
	public int get_CurRequestPropIDs() { }

	// RVA: 0x3AE01B8 Offset: 0x3AE01B8 VA: 0x3AE01B8
	private int get_GuildWarRound() { }

	// RVA: 0x3AE0240 Offset: 0x3AE0240 VA: 0x3AE0240
	private UILadderLeaderBoardController get_LadderLeaderCtrl() { }

	// RVA: 0x3AE05F0 Offset: 0x3AE05F0 VA: 0x3AE05F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3AE069C Offset: 0x3AE069C VA: 0x3AE069C Slot: 94
	public override bool IsAutoCalculatePreviewPanelSize() { }

	// RVA: 0x3AE06FC Offset: 0x3AE06FC VA: 0x3AE06FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3AE72A4 Offset: 0x3AE72A4 VA: 0x3AE72A4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3AE7318 Offset: 0x3AE7318 VA: 0x3AE7318
	private void Update() { }

	// RVA: 0x3AE6A14 Offset: 0x3AE6A14 VA: 0x3AE6A14
	private void InitDelayShowUIs() { }

	// RVA: 0x3AE1990 Offset: 0x3AE1990 VA: 0x3AE1990
	private void InitGuildWarSelectAction() { }

	// RVA: 0x3AE1CA4 Offset: 0x3AE1CA4 VA: 0x3AE1CA4
	private void InitSeasonInfo() { }

	// RVA: 0x3AE7508 Offset: 0x3AE7508 VA: 0x3AE7508
	private void InitPVEBoardInfo() { }

	// RVA: 0x3AE846C Offset: 0x3AE846C VA: 0x3AE846C
	private void InitBGWidth() { }

	// RVA: 0x3AE20DC Offset: 0x3AE20DC VA: 0x3AE20DC
	private void InitTabInfoList() { }

	// RVA: 0x3AE8730 Offset: 0x3AE8730 VA: 0x3AE8730
	private List<TabInfo> InitGuildSubTabs() { }

	// RVA: 0x3AE4AAC Offset: 0x3AE4AAC VA: 0x3AE4AAC
	private void InitCallBackDic() { }

	// RVA: 0x3AE5FCC Offset: 0x3AE5FCC VA: 0x3AE5FCC
	private void InitToggleButton() { }

	// RVA: 0x3AE693C Offset: 0x3AE693C VA: 0x3AE693C
	private void InitFilterDic() { }

	// RVA: 0x3AEF140 Offset: 0x3AEF140 VA: 0x3AEF140
	private void SetBPTitleLabel() { }

	// RVA: 0x3AE8DAC Offset: 0x3AE8DAC VA: 0x3AE8DAC
	private void AddRankKillFilter() { }

	// RVA: 0x3AE957C Offset: 0x3AE957C VA: 0x3AE957C
	private void AddCSRankKillFilter() { }

	// RVA: 0x3AE9968 Offset: 0x3AE9968 VA: 0x3AE9968
	private void AddRankWinFilter() { }

	// RVA: 0x3AEA138 Offset: 0x3AEA138 VA: 0x3AEA138
	private void AddCSRankWinFilter() { }

	// RVA: 0x3AEA524 Offset: 0x3AEA524 VA: 0x3AEA524
	private void AddRankKDFilter() { }

	// RVA: 0x3AEACF4 Offset: 0x3AEACF4 VA: 0x3AEACF4
	private void AddCSRankKDFilter() { }

	// RVA: 0x3AEB7D4 Offset: 0x3AEB7D4 VA: 0x3AEB7D4
	private void AddGuildActivityFilter() { }

	// RVA: 0x3AEB0E0 Offset: 0x3AEB0E0 VA: 0x3AEB0E0
	private void AddGuildHonorFilter() { }

	// RVA: 0x3AEBC7C Offset: 0x3AEBC7C VA: 0x3AEBC7C
	private void AddGuildWarIndividualFilter() { }

	// RVA: 0x3AECC5C Offset: 0x3AECC5C VA: 0x3AECC5C
	private void AddGuildWarChampionshipGuildFilter() { }

	// RVA: 0x3AEC250 Offset: 0x3AEC250 VA: 0x3AEC250
	private void AddGuildWarGuildFilter() { }

	// RVA: 0x3AED0C8 Offset: 0x3AED0C8 VA: 0x3AED0C8
	private void AddBadgesFilter() { }

	// RVA: 0x3AED4EC Offset: 0x3AED4EC VA: 0x3AED4EC
	private void AddPVEFilter() { }

	// RVA: 0x3AEDB70 Offset: 0x3AEDB70 VA: 0x3AEDB70
	private void AddHCFilter() { }

	// RVA: 0x3AEE494 Offset: 0x3AEE494 VA: 0x3AEE494
	private void AddPrimeFilter() { }

	// RVA: 0x3AEECD0 Offset: 0x3AEECD0 VA: 0x3AEECD0
	private void AddWishListRankingFilter() { }

	// RVA: 0x3AEF224 Offset: 0x3AEF224 VA: 0x3AEF224
	private void CreateTabs() { }

	// RVA: 0x3AEFCAC Offset: 0x3AEFCAC VA: 0x3AEFCAC
	private void SwitchLadderLeaderBoard(bool ladderleaderboard) { }

	// RVA: 0x3AF0218 Offset: 0x3AF0218 VA: 0x3AF0218
	private void OnRankLadderMatch() { }

	// RVA: 0x3AF0F40 Offset: 0x3AF0F40 VA: 0x3AF0F40
	private void OnCsRankLadderMatch() { }

	// RVA: 0x3AF116C Offset: 0x3AF116C VA: 0x3AF116C
	private void OnPeakTabClick() { }

	// RVA: 0x3AF127C Offset: 0x3AF127C VA: 0x3AF127C
	private void OnCsPeakTabClick() { }

	// RVA: 0x3AF14A8 Offset: 0x3AF14A8 VA: 0x3AF14A8
	private void OnLimitedTimeRankLadderMatch(uint gameMode) { }

	// RVA: 0x3AF1670 Offset: 0x3AF1670 VA: 0x3AF1670
	private void OnPeriodicLadderMatch() { }

	// RVA: 0x3AF189C Offset: 0x3AF189C VA: 0x3AF189C
	private void OnRankWeaponPowerClick() { }

	// RVA: 0x3AF1AC8 Offset: 0x3AF1AC8 VA: 0x3AF1AC8
	private void OnCSRankWeaponPowerClick() { }

	// RVA: 0x3AF1CF4 Offset: 0x3AF1CF4 VA: 0x3AF1CF4
	private void OnRankKillTabClick() { }

	// RVA: 0x3AF33A4 Offset: 0x3AF33A4 VA: 0x3AF33A4
	private void OnRankWinTabClick() { }

	// RVA: 0x3AF36FC Offset: 0x3AF36FC VA: 0x3AF36FC
	private void OnRankKDTabClick() { }

	// RVA: 0x3AF3A48 Offset: 0x3AF3A48 VA: 0x3AF3A48
	private void OnCSRankKillTabClick() { }

	// RVA: 0x3AF3D8C Offset: 0x3AF3D8C VA: 0x3AF3D8C
	private void OnCSRankWinTabClick() { }

	// RVA: 0x3AF40D0 Offset: 0x3AF40D0 VA: 0x3AF40D0
	private void OnCSRankKDTabClick() { }

	// RVA: 0x3AF4414 Offset: 0x3AF4414 VA: 0x3AF4414
	private void OnHCRankTabClick() { }

	// RVA: 0x3AF4758 Offset: 0x3AF4758 VA: 0x3AF4758
	private void OnHCWorthTabClick() { }

	// RVA: 0x3AF4A9C Offset: 0x3AF4A9C VA: 0x3AF4A9C
	private void OnHCProfitTabClick() { }

	// RVA: 0x3AF4DE0 Offset: 0x3AF4DE0 VA: 0x3AF4DE0
	private void OnPrimeTabClick() { }

	// RVA: 0x3AF52B4 Offset: 0x3AF52B4 VA: 0x3AF52B4
	private void OnWishListRankingTabClick() { }

	// RVA: 0x3AF54AC Offset: 0x3AF54AC VA: 0x3AF54AC
	private void OnWishListWeekRankingTabClick() { }

	// RVA: 0x3AF5640 Offset: 0x3AF5640 VA: 0x3AF5640
	private void OnWishListMonthRankingTabClick() { }

	// RVA: 0x3AEFEA4 Offset: 0x3AEFEA4 VA: 0x3AEFEA4
	private bool IsWishListRankingFilter() { }

	// RVA: 0x3AF5448 Offset: 0x3AF5448 VA: 0x3AF5448
	private void OnWishListWeekRankingSelected() { }

	// RVA: 0x3AF57D4 Offset: 0x3AF57D4 VA: 0x3AF57D4
	private void OnWishListMonthRankingSelected() { }

	// RVA: 0x3AF5838 Offset: 0x3AF5838 VA: 0x3AF5838
	private void OnWishListRankingSelected(WishListLeaderboardPeriod period) { }

	// RVA: 0x3AF5EB8 Offset: 0x3AF5EB8 VA: 0x3AF5EB8
	private void OnGuildTabClick() { }

	// RVA: 0x3AF6098 Offset: 0x3AF6098 VA: 0x3AF6098
	private void OnGuildActiveTabClick() { }

	// RVA: 0x3AF6E48 Offset: 0x3AF6E48 VA: 0x3AF6E48
	private void InitGuildActiveToggleAndWeekTips() { }

	// RVA: 0x3AF773C Offset: 0x3AF773C VA: 0x3AF773C
	private void OnPlayerClanStateChanged(bool flag) { }

	// RVA: 0x3AF7864 Offset: 0x3AF7864 VA: 0x3AF7864
	private void InitGuildWarGuildToggle() { }

	// RVA: 0x3AF7BB8 Offset: 0x3AF7BB8 VA: 0x3AF7BB8
	private void InitGuildWarChampionshipToggle() { }

	// RVA: 0x3AF6508 Offset: 0x3AF6508 VA: 0x3AF6508
	private void OnGuildHonorTabClick() { }

	// RVA: 0x3AF7DF4 Offset: 0x3AF7DF4 VA: 0x3AF7DF4
	private void OnGuildWarIndividualTabClick() { }

	// RVA: 0x3AF81E8 Offset: 0x3AF81E8 VA: 0x3AF81E8
	private void OnGuildWarGuildTabClick() { }

	// RVA: 0x3AF86F8 Offset: 0x3AF86F8 VA: 0x3AF86F8
	private void OnGuildWarChampionshipTabClick() { }

	// RVA: 0x3AF8A90 Offset: 0x3AF8A90 VA: 0x3AF8A90
	private void OnElitePassTabClick() { }

	// RVA: 0x3AF8DDC Offset: 0x3AF8DDC VA: 0x3AF8DDC
	private void OnPVETimeLimitTabClick() { }

	// RVA: 0x3AF9228 Offset: 0x3AF9228 VA: 0x3AF9228
	private void OnPVEInfiniteTabClick() { }

	// RVA: 0x3AF9180 Offset: 0x3AF9180 VA: 0x3AF9180
	private void RefreshPveAwardBtn() { }

	// RVA: 0x3AF229C Offset: 0x3AF229C VA: 0x3AF229C
	private void InitFilterByConfig(Func<FilterData, List<PopMenuData>> func, string tabFilter, string defaultToggleDL = "") { }

	[IDTag(1)]
	// RVA: 0x3AF95CC Offset: 0x3AF95CC VA: 0x3AF95CC
	private void SetWishListToggleLabel(string locKey) { }

	[IDTag(0)]
	// RVA: 0x3AF96AC Offset: 0x3AF96AC VA: 0x3AF96AC
	private void SetWishListToggleLabel(GameObject labelRoot, string locKey) { }

	// RVA: 0x3AF0DF0 Offset: 0x3AF0DF0 VA: 0x3AF0DF0
	private void SetRuleBtnView(bool show) { }

	// RVA: 0x3AF9824 Offset: 0x3AF9824 VA: 0x3AF9824
	private List<PopMenuData> GenerateFilterData(FilterData filterData) { }

	// RVA: 0x3AF9BCC Offset: 0x3AF9BCC VA: 0x3AF9BCC
	private void OnFilterSelected(object data) { }

	// RVA: 0x3AF9D28 Offset: 0x3AF9D28 VA: 0x3AF9D28
	private void OnGuildHonorRegionFilterSelected(object data) { }

	// RVA: 0x3AF9EEC Offset: 0x3AF9EEC VA: 0x3AF9EEC
	private void OnGuildHonorGlobalFilterSelected(object data) { }

	// RVA: 0x3AF9FFC Offset: 0x3AF9FFC VA: 0x3AF9FFC
	private void OnGuildWeekTotalFilterSelected(object data) { }

	// RVA: 0x3AF32A8 Offset: 0x3AF32A8 VA: 0x3AF32A8
	private void RefreshUI() { }

	// RVA: 0x3AFA070 Offset: 0x3AFA070 VA: 0x3AFA070
	private string BuildDeepLink() { }

	// RVA: 0x3AFA1E8 Offset: 0x3AFA1E8 VA: 0x3AFA1E8
	private string GetDeepLink(UILeaderBoardNewController.DeepLinkLayer layer) { }

	// RVA: 0x3AF3108 Offset: 0x3AF3108 VA: 0x3AF3108
	private void SetFilter(string filter1, string filter2, string filter3, string filter4) { }

	// RVA: 0x3AF0444 Offset: 0x3AF0444 VA: 0x3AF0444
	private void UpdateStyle() { }

	// RVA: 0x3AEFF80 Offset: 0x3AEFF80 VA: 0x3AEFF80
	private void SetScrollViewPanelSize(float size) { }

	// RVA: 0x3AFA2F8 Offset: 0x3AFA2F8 VA: 0x3AFA2F8
	private int GetListBGWidth(UILeaderBoardNewController.EStyle style) { }

	// RVA: 0x3AFA534 Offset: 0x3AFA534 VA: 0x3AFA534 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x3AFB23C Offset: 0x3AFB23C VA: 0x3AFB23C
	private void SelectDefaultTab() { }

	[IteratorStateMachine]
	// RVA: 0x3AFB164 Offset: 0x3AFB164 VA: 0x3AFB164
	private IEnumerator DelayCreateUI(Action action) { }

	// RVA: 0x3AFB2B0 Offset: 0x3AFB2B0 VA: 0x3AFB2B0 Slot: 96
	protected override bool NeedRecoverPreviewOnNavigationShowed() { }

	// RVA: 0x3AFB30C Offset: 0x3AFB30C VA: 0x3AFB30C Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x3AE7FC8 Offset: 0x3AE7FC8 VA: 0x3AE7FC8
	private void NavigationToLeaderBoard() { }

	// RVA: 0x3AFB3C4 Offset: 0x3AFB3C4 VA: 0x3AFB3C4
	private void SetPopMenuData(UILeaderBoardNewController.DeepLinkLayer layer, string filter) { }

	// RVA: 0x3AFB5D0 Offset: 0x3AFB5D0 VA: 0x3AFB5D0
	private void OnPlayerFriendKillsSoloSelected() { }

	// RVA: 0x3AFB79C Offset: 0x3AFB79C VA: 0x3AFB79C
	private void OnPlayerFriendKillsDuoSelected() { }

	// RVA: 0x3AFB87C Offset: 0x3AFB87C VA: 0x3AFB87C
	private void OnPlayerFriendKillsTeamSelected() { }

	// RVA: 0x3AFB95C Offset: 0x3AFB95C VA: 0x3AFB95C
	private void OnPlayerFriendWinsSoloSelected() { }

	// RVA: 0x3AFBA40 Offset: 0x3AFBA40 VA: 0x3AFBA40
	private void OnPlayerFriendWinsDuoSelected() { }

	// RVA: 0x3AFBB24 Offset: 0x3AFBB24 VA: 0x3AFBB24
	private void OnPlayerFriendWinsTeamSelected() { }

	// RVA: 0x3AFBC08 Offset: 0x3AFBC08 VA: 0x3AFBC08
	private void OnPlayerFriendKDSoloSelected() { }

	// RVA: 0x3AFBCEC Offset: 0x3AFBCEC VA: 0x3AFBCEC
	private void OnPlayerFriendKDDuoSelected() { }

	// RVA: 0x3AFBDD0 Offset: 0x3AFBDD0 VA: 0x3AFBDD0
	private void OnPlayerFriendKDTeamSelected() { }

	// RVA: 0x3AFBEB4 Offset: 0x3AFBEB4 VA: 0x3AFBEB4
	private void OnPlayerRegionKillsSoloSelected() { }

	// RVA: 0x3AFC1DC Offset: 0x3AFC1DC VA: 0x3AFC1DC
	private void OnPlayerRegionKillsDuaSelected() { }

	// RVA: 0x3AFC37C Offset: 0x3AFC37C VA: 0x3AFC37C
	private void OnPlayerRegionKillsTeamSelected() { }

	// RVA: 0x3AFC51C Offset: 0x3AFC51C VA: 0x3AFC51C
	private void OnPlayerRegionWinsSoloSelected() { }

	// RVA: 0x3AFC6C0 Offset: 0x3AFC6C0 VA: 0x3AFC6C0
	private void OnPlayerRegionWinsDuoSelected() { }

	// RVA: 0x3AFC864 Offset: 0x3AFC864 VA: 0x3AFC864
	private void OnPlayerRegionWinsTeamSelected() { }

	// RVA: 0x3AFCA08 Offset: 0x3AFCA08 VA: 0x3AFCA08
	private void OnPlayerRegionKDSoloSelected() { }

	// RVA: 0x3AFCBAC Offset: 0x3AFCBAC VA: 0x3AFCBAC
	private void OnPlayerRegionKDDuoSelected() { }

	// RVA: 0x3AFCD50 Offset: 0x3AFCD50 VA: 0x3AFCD50
	private void OnPlayerRegionKDTeamSelected() { }

	// RVA: 0x3AFCEF4 Offset: 0x3AFCEF4 VA: 0x3AFCEF4
	private void OnPlayerFriendCSKillsSelected() { }

	// RVA: 0x3AFCFDC Offset: 0x3AFCFDC VA: 0x3AFCFDC
	private void OnPlayerFriendCSWinsSelected() { }

	// RVA: 0x3AFD0C0 Offset: 0x3AFD0C0 VA: 0x3AFD0C0
	private void OnPlayerFriendCSKDSelected() { }

	// RVA: 0x3AFD1A8 Offset: 0x3AFD1A8 VA: 0x3AFD1A8
	private void OnPlayerRegionCSKillsSelected() { }

	// RVA: 0x3AFD350 Offset: 0x3AFD350 VA: 0x3AFD350
	private void OnPlayerRegionCSWinsSelected() { }

	// RVA: 0x3AFD4F8 Offset: 0x3AFD4F8 VA: 0x3AFD4F8
	private void OnPlayerRegionCSKDSelected() { }

	// RVA: 0x3AFD69C Offset: 0x3AFD69C VA: 0x3AFD69C
	private void RequestClanActiveLeaderBoard() { }

	// RVA: 0x3AFDA30 Offset: 0x3AFDA30 VA: 0x3AFDA30
	private void OnGuildActiveRankSelectedBase() { }

	// RVA: 0x3AFDC90 Offset: 0x3AFDC90 VA: 0x3AFDC90
	private void OnGuildActiveGlobalRankSelected() { }

	// RVA: 0x3AFDCF8 Offset: 0x3AFDCF8 VA: 0x3AFDCF8
	private void OnGuildActiveCountryRankSelected() { }

	// RVA: 0x3AFDD60 Offset: 0x3AFDD60 VA: 0x3AFDD60
	private void OnGuildActiveCityRankSelected() { }

	// RVA: 0x3AFDDC8 Offset: 0x3AFDDC8 VA: 0x3AFDDC8
	private void OnGuildActiveProvinceRankSelected() { }

	// RVA: 0x3AFDE30 Offset: 0x3AFDE30 VA: 0x3AFDE30
	private void OnGuildRegionWeekHonorSelected() { }

	// RVA: 0x3AFE014 Offset: 0x3AFE014 VA: 0x3AFE014
	private void OnGuildRegionTotalHonorSelected() { }

	// RVA: 0x3AFE144 Offset: 0x3AFE144 VA: 0x3AFE144
	private void OnGuildGlobalHonorSelected() { }

	// RVA: 0x3AFE278 Offset: 0x3AFE278 VA: 0x3AFE278
	private void OnGuildWarIndividual_RoundSelect(int round) { }

	// RVA: 0x3AFE4F4 Offset: 0x3AFE4F4 VA: 0x3AFE4F4
	private void OnGuildWarGuild_RoundSelect(ELeaderBoardTitleRegionType type, int round) { }

	// RVA: 0x3AFE700 Offset: 0x3AFE700 VA: 0x3AFE700
	private void OnGuildWarGuild_RegionSelect(int round) { }

	// RVA: 0x3AFE890 Offset: 0x3AFE890 VA: 0x3AFE890
	private void OnGuildWarChampionshipGuildCountrySelect() { }

	// RVA: 0x3AFEA90 Offset: 0x3AFEA90 VA: 0x3AFEA90
	private void OnPlayerFriendBadgesSelected() { }

	// RVA: 0x3AFEB74 Offset: 0x3AFEB74 VA: 0x3AFEB74
	private void OnPlayerRegionBadgesSelected() { }

	// RVA: 0x3AFECE8 Offset: 0x3AFECE8 VA: 0x3AFECE8
	private void OnPlayerGlobalBadgesSelected() { }

	// RVA: 0x3AFEE24 Offset: 0x3AFEE24 VA: 0x3AFEE24
	private void OnFriendPVEInfiniteDataSelected() { }

	// RVA: 0x3AFEF0C Offset: 0x3AFEF0C VA: 0x3AFEF0C
	private void OnRegionPVEInfiniteDataSelected() { }

	// RVA: 0x3AFF080 Offset: 0x3AFF080 VA: 0x3AFF080
	private void SetPVEItemDisplayType(uint leaderBoardMainType) { }

	// RVA: 0x3AFF12C Offset: 0x3AFF12C VA: 0x3AFF12C
	private void OnFriendPVETimeLimitSelected() { }

	// RVA: 0x3AFF2B0 Offset: 0x3AFF2B0 VA: 0x3AFF2B0
	private void OnRegionPVETimeLimitSelected() { }

	// RVA: 0x3AFF4F8 Offset: 0x3AFF4F8 VA: 0x3AFF4F8
	private void OnRegionHCRankSelected() { }

	// RVA: 0x3AFF6E8 Offset: 0x3AFF6E8 VA: 0x3AFF6E8
	private void OnFriendHCRankSelectd() { }

	// RVA: 0x3AFF808 Offset: 0x3AFF808 VA: 0x3AFF808
	private void OnRegionHCWorthSelected() { }

	// RVA: 0x3AFF9F8 Offset: 0x3AFF9F8 VA: 0x3AFF9F8
	private void OnFriendHCWorthSelectd() { }

	// RVA: 0x3AFFB18 Offset: 0x3AFFB18 VA: 0x3AFFB18
	private void OnRegionHCProfitSelected() { }

	// RVA: 0x3AFFD08 Offset: 0x3AFFD08 VA: 0x3AFFD08
	private void OnFriendHCProfitSelectd() { }

	// RVA: 0x3AFFE28 Offset: 0x3AFFE28 VA: 0x3AFFE28
	private void OnPrimeFriendMonthlySelected() { }

	// RVA: 0x3AFFFA8 Offset: 0x3AFFFA8 VA: 0x3AFFFA8
	private void OnPrimeFriendYearlySelected() { }

	// RVA: 0x3B00128 Offset: 0x3B00128 VA: 0x3B00128
	private void OnPrimeFriendTotalSelected() { }

	// RVA: 0x3B002A8 Offset: 0x3B002A8 VA: 0x3B002A8
	private void OnPrimeRegionMonthlySelected() { }

	// RVA: 0x3B004B0 Offset: 0x3B004B0 VA: 0x3B004B0
	private void OnPrimeRegionYearlySelected() { }

	// RVA: 0x3B006B8 Offset: 0x3B006B8 VA: 0x3B006B8
	private void OnPrimeRegionTotalSelected() { }

	// RVA: 0x3AFE3C0 Offset: 0x3AFE3C0 VA: 0x3AFE3C0
	private void BeforeRequestData(int propID, uint boardV2ID = 0) { }

	// RVA: 0x3AF5D6C Offset: 0x3AF5D6C VA: 0x3AF5D6C
	private void BeforeRequestWishListRanking() { }

	// RVA: 0x3AFB6B0 Offset: 0x3AFB6B0 VA: 0x3AFB6B0
	private void RequestFriendData(int propID, uint boardV2ID = 0) { }

	// RVA: 0x3AFC054 Offset: 0x3AFC054 VA: 0x3AFC054
	private void RequestData(int propID, int mainType = 0, int subType = 0, ulong mainKey = 0, ulong subKey = 0, string region = "", uint httpOp = 0, bool force = false, uint pageIndex = 0, uint pageSize = 100, bool getSelf = true, uint boardV2ID = 0) { }

	// RVA: 0x3AF6964 Offset: 0x3AF6964 VA: 0x3AF6964
	private void SwitchListTitle() { }

	// RVA: 0x3B00A04 Offset: 0x3B00A04 VA: 0x3B00A04
	private void SetWishListListTitle() { }

	// RVA: 0x3B00AC8 Offset: 0x3B00AC8 VA: 0x3B00AC8
	private void SetListTitleLabel(UILabel label, string locKey) { }

	// RVA: 0x3AE1724 Offset: 0x3AE1724 VA: 0x3AE1724
	private void HideAllListTitle() { }

	// RVA: 0x3B00C18 Offset: 0x3B00C18 VA: 0x3B00C18
	private void RefreshListFriendPlayer() { }

	// RVA: 0x3B01364 Offset: 0x3B01364 VA: 0x3B01364
	private void RefreshListGuildWarPlayer() { }

	// RVA: 0x3B01714 Offset: 0x3B01714 VA: 0x3B01714
	private void RefreshListPlayer() { }

	// RVA: 0x3AFADA4 Offset: 0x3AFADA4 VA: 0x3AFADA4
	private void RefreshListWishListRanking() { }

	// RVA: 0x3B01DA8 Offset: 0x3B01DA8 VA: 0x3B01DA8
	private void RefreshListGuildActive() { }

	// RVA: 0x3B02204 Offset: 0x3B02204 VA: 0x3B02204
	private void RefreshListGuild() { }

	// RVA: 0x3B02470 Offset: 0x3B02470 VA: 0x3B02470
	private void RefreshListGuildWithInfo() { }

	// RVA: 0x3B008C0 Offset: 0x3B008C0 VA: 0x3B008C0
	private void SetSelfTipsInfoActive(bool show) { }

	// RVA: 0x3B027D4 Offset: 0x3B027D4 VA: 0x3B027D4
	public void OnWishListRankingItemSelected(WishListLeaderboardItem item) { }

	// RVA: 0x3B0292C Offset: 0x3B0292C VA: 0x3B0292C
	private void OnWishListGotoBtnClick() { }

	// RVA: 0x3AE14D4 Offset: 0x3AE14D4 VA: 0x3AE14D4
	private void SetWishListGotoBtnState(bool show) { }

	// RVA: 0x3B02990 Offset: 0x3B02990 VA: 0x3B02990
	public void OnWishListRankingGoToGet(WishListLeaderboardItem item) { }

	// RVA: 0x3AF5C24 Offset: 0x3AF5C24 VA: 0x3AF5C24
	private void SetWishListRankingPreviewSource() { }

	// RVA: 0x3AFB034 Offset: 0x3AFB034 VA: 0x3AFB034
	private void RefreshWishListRankingPreview() { }

	// RVA: 0x3B02A80 Offset: 0x3B02A80 VA: 0x3B02A80 Slot: 119
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3B012E4 Offset: 0x3B012E4 VA: 0x3B012E4
	private void SetItemBGInfo(UILeaderBoardItemNewController ctrl) { }

	// RVA: 0x3B02D20 Offset: 0x3B02D20 VA: 0x3B02D20 Slot: 120
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3AFA4D4 Offset: 0x3AFA4D4 VA: 0x3AFA4D4
	public int GetBGWidth1() { }

	// RVA: 0x3AFA414 Offset: 0x3AFA414 VA: 0x3AFA414
	public int GetBGWidth2() { }

	// RVA: 0x3AFA474 Offset: 0x3AFA474 VA: 0x3AFA474
	public int GetBGWidth3() { }

	// RVA: 0x3AF0098 Offset: 0x3AF0098 VA: 0x3AF0098
	public void SetBGLinePosY(bool isDefault) { }

	// RVA: 0x3AF0140 Offset: 0x3AF0140 VA: 0x3AF0140
	public void ShowLine(bool isShow) { }

	// RVA: 0x3AF095C Offset: 0x3AF095C VA: 0x3AF095C
	private void SetSeasonBtnState(bool show) { }

	// RVA: 0x3AF09E4 Offset: 0x3AF09E4 VA: 0x3AF09E4
	private void SetCSSeasonBtnState(bool show) { }

	// RVA: 0x3AF0A6C Offset: 0x3AF0A6C VA: 0x3AF0A6C
	private void SetHCSeasonBtnState(bool show = false) { }

	// RVA: 0x3AE15E4 Offset: 0x3AE15E4 VA: 0x3AE15E4
	private void SetPrimeBtnState(bool show = false) { }

	// RVA: 0x3AE155C Offset: 0x3AE155C VA: 0x3AE155C
	private void SetGuildWarGuildTips(bool show) { }

	// RVA: 0x3AF0D68 Offset: 0x3AF0D68 VA: 0x3AF0D68
	private void SetGuildWarIndividualTips(bool show) { }

	// RVA: 0x3AF08D4 Offset: 0x3AF08D4 VA: 0x3AF08D4
	private void SetAwardBtnState(bool show) { }

	// RVA: 0x3AF0AF4 Offset: 0x3AF0AF4 VA: 0x3AF0AF4
	private void SetShareBtnState(bool share1Show, bool share2Show) { }

	// RVA: 0x3AF3220 Offset: 0x3AF3220 VA: 0x3AF3220
	private void SetProfileBtnState(bool show) { }

	// RVA: 0x3B02D90 Offset: 0x3B02D90 VA: 0x3B02D90
	private void OnSeasonTipsBtnClick() { }

	// RVA: 0x3B03218 Offset: 0x3B03218 VA: 0x3B03218
	private void OnAwardBtnClick() { }

	// RVA: 0x3B03E1C Offset: 0x3B03E1C VA: 0x3B03E1C
	private void OnCSSeasonTipsBtnClick() { }

	// RVA: 0x3B042AC Offset: 0x3B042AC VA: 0x3B042AC
	private void OnHCSeasonTipsBtnClick() { }

	// RVA: 0x3AF7448 Offset: 0x3AF7448 VA: 0x3AF7448
	private void RefreshGuildWeekTips(uint refresh_time) { }

	// RVA: 0x3AFDF38 Offset: 0x3AFDF38 VA: 0x3AFDF38
	private void RefreshGuildWeekTipsAndContentList() { }

	// RVA: 0x3AF0C38 Offset: 0x3AF0C38 VA: 0x3AF0C38
	private void HideGuildWeekTipsInfo() { }

	// RVA: 0x3B04734 Offset: 0x3B04734 VA: 0x3B04734
	private void AddPVETab() { }

	// RVA: 0x3AF6024 Offset: 0x3AF6024 VA: 0x3AF6024
	private bool TryRefreshClanLeaderBoardData() { }

	// RVA: 0x3AFAB8C Offset: 0x3AFAB8C VA: 0x3AFAB8C
	private void RefreshClanLeaderBoard() { }

	// RVA: 0x3B047A8 Offset: 0x3B047A8 VA: 0x3B047A8 Slot: 121
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3B05494 Offset: 0x3B05494 VA: 0x3B05494 Slot: 122
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3B0564C Offset: 0x3B0564C VA: 0x3B0564C
	private void OnShareClick() { }

	// RVA: 0x3B05B0C Offset: 0x3B05B0C VA: 0x3B05B0C
	private void OnProfileClick() { }

	// RVA: 0x3B05CF8 Offset: 0x3B05CF8 VA: 0x3B05CF8 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x3B05DCC Offset: 0x3B05DCC VA: 0x3B05DCC Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x3B05EDC Offset: 0x3B05EDC VA: 0x3B05EDC
	private void OnLeaderBoardItemSelected(ulong accountID, bool show) { }

	// RVA: 0x3B05F8C Offset: 0x3B05F8C VA: 0x3B05F8C Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x3AF204C Offset: 0x3AF204C VA: 0x3AF204C
	private void TryShowPreviewAvatar(ulong accountID, bool isAnonymous = false) { }

	// RVA: 0x3B0689C Offset: 0x3B0689C VA: 0x3B0689C
	public void ShowAvatarLadderLeaderBoard(uint avatarID, List<uint> clothList, uint weaponID = 0, bool needShowAnim = true, bool needOptionalDownload = false, bool clearUI = true, List<uint> checkOptionalIds, bool needCheckClothEffectUnlock = true, uint clothEffectItemID = 0, HashSet<uint> unlockClothEffectItemIds, bool isForceShowDefaultSkin = false, bool needRefreshUI = true, bool needAddLobbyCloth = false, bool needKeepHairWhenSameAvatarId = false, uint selectedClothID = 0, PreviewBackpackParams backpackParams, Nullable<uint> skinColor, ulong accountID = 0) { }

	// RVA: 0x3B04D90 Offset: 0x3B04D90 VA: 0x3B04D90
	private bool ShowAvatar(ulong accountID, bool isAnonymous = false) { }

	// RVA: 0x3AF5BC4 Offset: 0x3AF5BC4 VA: 0x3AF5BC4
	private void ClearSelectedAccountID() { }

	// RVA: 0x3AF0CBC Offset: 0x3AF0CBC VA: 0x3AF0CBC
	public void ShowLoading(bool show) { }

	// RVA: 0x3B06FEC Offset: 0x3B06FEC VA: 0x3B06FEC Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x3B07054 Offset: 0x3B07054 VA: 0x3B07054 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x3B070B4 Offset: 0x3B070B4 VA: 0x3B070B4
	public void ShowClanBriefBox(ClanInfo info) { }

	// RVA: 0x3B07280 Offset: 0x3B07280 VA: 0x3B07280
	private void OnSlefQuickBtnClick() { }

	// RVA: 0x3AF76BC Offset: 0x3AF76BC VA: 0x3AF76BC
	private void OnLocationBtnClick() { }

	// RVA: 0x3B073D8 Offset: 0x3B073D8 VA: 0x3B073D8
	private void ShowLocationWind() { }

	// RVA: 0x3B07550 Offset: 0x3B07550 VA: 0x3B07550
	private void OnGuildWarGuildTipsClick() { }

	// RVA: 0x3B076B0 Offset: 0x3B076B0 VA: 0x3B076B0
	private void OnGuildWarIndividualTipsClick() { }

	// RVA: 0x3B067D8 Offset: 0x3B067D8 VA: 0x3B067D8
	public void ShowLaunchTag(bool show) { }

	// RVA: 0x3B06A28 Offset: 0x3B06A28 VA: 0x3B06A28
	public void TryShowLaunchTagData(List<ItemTagInfo> launchTagList) { }

	// RVA: 0x3B078D8 Offset: 0x3B078D8 VA: 0x3B078D8
	public void ScrollToIndex(int index) { }

	// RVA: 0x3B079E4 Offset: 0x3B079E4 VA: 0x3B079E4
	public bool IsSelfRankUIInCurrentPage(int index) { }

	// RVA: 0x3AE73F0 Offset: 0x3AE73F0 VA: 0x3AE73F0
	public void SetSelfLocationBtnShow() { }

	// RVA: 0x3B07DA8 Offset: 0x3B07DA8 VA: 0x3B07DA8
	public void SetScrollToSelfBtnShow(bool show) { }

	// RVA: 0x3B07E6C Offset: 0x3B07E6C VA: 0x3B07E6C
	private void OnScrollToSelfBtnClick() { }

	// RVA: 0x3B07EF0 Offset: 0x3B07EF0 VA: 0x3B07EF0
	public int GetEasylistMaxCount() { }

	// RVA: 0x3B06D38 Offset: 0x3B06D38 VA: 0x3B06D38
	private void ChangeAvatarMaterial(UIMaleAvatar MaleAvatar) { }

	// RVA: 0x3B07FD8 Offset: 0x3B07FD8 VA: 0x3B07FD8
	private void ApplyFresnelMaterial(UMAData umaData) { }

	// RVA: 0x3B0835C Offset: 0x3B0835C VA: 0x3B0835C
	public void .ctor() { }

	// RVA: 0x3B0889C Offset: 0x3B0889C VA: 0x3B0889C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x3B0ADAC Offset: 0x3B0ADAC VA: 0x3B0ADAC
	private void <InitToggleButton>b__200_0() { }

	[CompilerGenerated]
	// RVA: 0x3B0AEB4 Offset: 0x3B0AEB4 VA: 0x3B0AEB4
	private void <InitToggleButton>b__200_1() { }

	[CompilerGenerated]
	// RVA: 0x3B0AFCC Offset: 0x3B0AFCC VA: 0x3B0AFCC
	private void <InitToggleButton>b__200_2() { }

	[CompilerGenerated]
	// RVA: 0x3B0B210 Offset: 0x3B0B210 VA: 0x3B0B210
	private void <InitToggleButton>b__200_3() { }

	[CompilerGenerated]
	// RVA: 0x3B0B3B0 Offset: 0x3B0B3B0 VA: 0x3B0B3B0
	private void <InitToggleButton>b__200_4() { }

	[CompilerGenerated]
	// RVA: 0x3B0B414 Offset: 0x3B0B414 VA: 0x3B0B414
	private void <InitToggleButton>b__200_5() { }

	[CompilerGenerated]
	// RVA: 0x3B0B478 Offset: 0x3B0B478 VA: 0x3B0B478
	private void <InitToggleButton>b__200_6() { }

	// RVA: 0x3B0B4DC Offset: 0x3B0B4DC VA: 0x3B0B4DC
	public bool <>iFixBaseProxy_IsAutoCalculatePreviewPanelSize() { }

	// RVA: 0x3B0B4E4 Offset: 0x3B0B4E4 VA: 0x3B0B4E4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B0B4EC Offset: 0x3B0B4EC VA: 0x3B0B4EC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3B0B4F4 Offset: 0x3B0B4F4 VA: 0x3B0B4F4
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x3B0B4FC Offset: 0x3B0B4FC VA: 0x3B0B4FC
	public bool <>iFixBaseProxy_NeedRecoverPreviewOnNavigationShowed() { }

	// RVA: 0x3B0B504 Offset: 0x3B0B504 VA: 0x3B0B504
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x3B0B50C Offset: 0x3B0B50C VA: 0x3B0B50C
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x3B0B514 Offset: 0x3B0B514 VA: 0x3B0B514
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x3B0B51C Offset: 0x3B0B51C VA: 0x3B0B51C
	public void <>iFixBaseProxy_OnHelpButtonClick() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EStyle // TypeDefIndex: 22460
{

	// Fields
	public int value__; // 0x0
	public const UILeaderBoardNewController.EStyle Short = 0;
	public const UILeaderBoardNewController.EStyle Shorter = 1;
	public const UILeaderBoardNewController.EStyle Long = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class UIActiveState // TypeDefIndex: 22461
{

	// Fields
	public GameObject UI; // 0x10
	public bool Active; // 0x18

	// Methods

	// RVA: 0x3B0B544 Offset: 0x3B0B544 VA: 0x3B0B544
	public void .ctor(GameObject ui, bool active) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum DeepLinkLayer // TypeDefIndex: 22462
{

	// Fields
	public int value__; // 0x0
	public const UILeaderBoardNewController.DeepLinkLayer L0 = 0;
	public const UILeaderBoardNewController.DeepLinkLayer L1 = 1;
	public const UILeaderBoardNewController.DeepLinkLayer L2 = 2;
	public const UILeaderBoardNewController.DeepLinkLayer L3 = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass193_0 // TypeDefIndex: 22463
{

	// Fields
	public int index; // 0x10
	public UILeaderBoardNewController <>4__this; // 0x18

	// Methods

	// RVA: 0x3B0B58C Offset: 0x3B0B58C VA: 0x3B0B58C
	public void .ctor() { }

	// RVA: 0x3B0B594 Offset: 0x3B0B594 VA: 0x3B0B594
	internal void <InitGuildWarSelectAction>b__0() { }

	// RVA: 0x3B0B5B8 Offset: 0x3B0B5B8 VA: 0x3B0B5B8
	internal void <InitGuildWarSelectAction>b__1() { }

	// RVA: 0x3B0B5E0 Offset: 0x3B0B5E0 VA: 0x3B0B5E0
	internal void <InitGuildWarSelectAction>b__2() { }

	// RVA: 0x3B0B608 Offset: 0x3B0B608 VA: 0x3B0B608
	internal void <InitGuildWarSelectAction>b__3() { }

	// RVA: 0x3B0B630 Offset: 0x3B0B630 VA: 0x3B0B630
	internal void <InitGuildWarSelectAction>b__4() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass197_0 // TypeDefIndex: 22464
{

	// Fields
	public uint copyGameMode; // 0x10
	public UILeaderBoardNewController <>4__this; // 0x18

	// Methods

	// RVA: 0x3B0B654 Offset: 0x3B0B654 VA: 0x3B0B654
	public void .ctor() { }

	// RVA: 0x3B0B65C Offset: 0x3B0B65C VA: 0x3B0B65C
	internal void <InitTabInfoList>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass276_0 // TypeDefIndex: 22465
{

	// Fields
	public bool navigationToLadderBoard; // 0x10
	public UILeaderBoardNewController <>4__this; // 0x18
	public UINavigationData navigationData; // 0x20
	public bool isRoot; // 0x28

	// Methods

	// RVA: 0x3B0B680 Offset: 0x3B0B680 VA: 0x3B0B680
	public void .ctor() { }

	// RVA: 0x3B0B688 Offset: 0x3B0B688 VA: 0x3B0B688
	internal void <OnNavigationShowed>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass281_0 // TypeDefIndex: 22466
{

	// Fields
	public string filter1; // 0x10
	public string filter2; // 0x18

	// Methods

	// RVA: 0x3B0B73C Offset: 0x3B0B73C VA: 0x3B0B73C
	public void .ctor() { }

	// RVA: 0x3B0B744 Offset: 0x3B0B744 VA: 0x3B0B744
	internal bool <NavigationToLeaderBoard>b__0(TabInfo tabinfo) { }

	// RVA: 0x3B0B798 Offset: 0x3B0B798 VA: 0x3B0B798
	internal bool <NavigationToLeaderBoard>b__1(TabInfo tabinfo) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass418_0 // TypeDefIndex: 22467
{

	// Fields
	public UILeaderBoardNewController <>4__this; // 0x10
	public UMAData umaData; // 0x18
	public UnityAction<UMAData> characterUpdatedCallback; // 0x20

	// Methods

	// RVA: 0x3B0B7EC Offset: 0x3B0B7EC VA: 0x3B0B7EC
	public void .ctor() { }

	// RVA: 0x3B0B7F4 Offset: 0x3B0B7F4 VA: 0x3B0B7F4
	internal void <ChangeAvatarMaterial>b__0(UMAData data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayCreateUI>d__278 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22468
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILeaderBoardNewController <>4__this; // 0x20
	public Action action; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3B0B874 Offset: 0x3B0B874 VA: 0x3B0B874
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3B0B8A0 Offset: 0x3B0B8A0 VA: 0x3B0B8A0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3B0B8A4 Offset: 0x3B0B8A4 VA: 0x3B0B8A4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3B0BE70 Offset: 0x3B0BE70 VA: 0x3B0BE70 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3B0BE78 Offset: 0x3B0BE78 VA: 0x3B0BE78 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3B0BEB8 Offset: 0x3B0BEB8 VA: 0x3B0BEB8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
