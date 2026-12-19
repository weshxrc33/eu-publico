// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILadderLeaderBoardController : UIBaseController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 17276
{

	// Fields
	private UILadderLeaderBoardView m_View; // 0xB0
	private GameObject m_Loading; // 0xB8
	private GameObject m_Share; // 0xC0
	private GameObject m_Profile; // 0xC8
	private UIModelLeaderBoard m_ModelLeaderBoard; // 0xD0
	private UIModelWeaponPower m_ModelWeaponPower; // 0xD8
	private UIModelAreaLeaderBoard m_ModelAreaLeaderBoard; // 0xE0
	private UIModelCSLadderMatch m_ModelLadderCS; // 0xE8
	private UIModelPeriodicLadderMatch m_ModelLadderPeriodic; // 0xF0
	private UIModelLeaderBoardTitle m_ModelLeaderBoardTitle; // 0xF8
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournamentLadderMatch; // 0x100
	private List<TabInfo> m_TabList; // 0x108
	private List<StandardTabItemViewData> m_MainTabDataList; // 0x110
	private List<List<StandardSubTabItemViewData>> m_SubTabDataList; // 0x118
	private readonly Dictionary<string, List<FilterData>> m_DicFilterData; // 0x120
	private FilterData m_FriendDailyFilterData; // 0x128
	private readonly Dictionary<uint, string[]> m_DicFiltersCached; // 0x130
	private string[] m_Filters; // 0x138
	private LadderType m_LadderType; // 0x140
	private LeaderBoardInfo m_SelectedInfo; // 0x148
	private uint m_SelectedWeaponID; // 0x150
	private ELeaderBoardTitleRegionType m_LeaderBoardRegionType; // 0x154
	private ulong m_LeaderBoardID; // 0x158
	private int m_LeaderBoardType; // 0x160
	private uint m_RequestPropIDs; // 0x164
	private UILadderLeaderBoardController.WeaponPowerNavigationData m_WeaponPowerNavData; // 0x168
	private ulong m_SelectedAccountID; // 0x170
	private bool m_HideProfile; // 0x178
	private bool m_ChooseDefaultWeaponID; // 0x179
	private bool m_IsBRWPOpen; // 0x17A
	private bool m_IsCSWPOpen; // 0x17B
	private bool m_IsRankingAreaLeaderBoardOpen; // 0x17C
	private bool m_IsCsPeakAreaLeaderBoardOpen; // 0x17D
	private bool m_NeedResetWPLeaderBoardRequestCD; // 0x17E
	private bool m_NeedResetRankLeaderBoardRequestCD; // 0x17F
	private int m_lastSelectIndex; // 0x180
	private UIEasyList m_EasyList; // 0x188
	private AutoPopup m_AutoPopup; // 0x190
	private List<UIPopMenuLeaderBoardControler> m_PopMenusList; // 0x198
	private UIPopWndStandardDrawerTabRemakeController m_DrawerTabCtrl; // 0x1A0
	private UILadderLeaderBoardItemController m_SelfRankUI; // 0x1A8
	private UILeaderBoardNewController m_LeaderBoardCtrl; // 0x1B0
	private LeaderBoardIDV2 m_LimitedTimeRankFriendLeaderboardID; // 0x1B8
	private LeaderBoardIDV2 m_LimitedTimeRankRegionLeaderboardID; // 0x1C0
	public string DL_BRRank; // 0x1C8
	public string DL_CSRank; // 0x1D0
	public string DL_PeriodicRank; // 0x1D8
	public string DL_BRWeapon; // 0x1E0
	public string DL_CSWeapon; // 0x1E8
	public string DL_LimitedTimeRank; // 0x1F0
	public string DL_CsPeak; // 0x1F8
	public const string DL_Friend = "Friend";
	public const string DL_Region = "Region";
	public const string DL_Location = "Location";
	public const string DL_Country = "Country";
	public const string DL_Province = "Province";
	public const string DL_City = "City";
	public const string DL_AllTime = "AllTime";
	public const string DL_Daily = "Daily";
	public const string PLAYERPREF_BRMATCH_TAB = "LeaderBoard_BrMatch_TAB";
	public const string PLAYERPREF_CSMATCH_TAB = "LeaderBoard_CsMatch_TAB";
	public const string PLAYERPREF_CSPeak_TAB = "LeaderBoard_CsPeak_TAB";
	private const uint FILTER_NUM = 4;
	private float m_RankEasyListLocationPosY; // 0x200
	private float m_RankEasyListFriendRegionPosY; // 0x204
	private float m_RankScrollViewDefaultPosY; // 0x208
	private float m_RankScrollViewDefaultSizeY; // 0x20C
	private float m_ReigionToggleDefaultPosY; // 0x210
	private float m_RankTitlePosOffsetY; // 0x214
	private const float RANK_TITLEPOS_X = -249;
	private const float RANK_TITLENAME_X = 40;
	private const float RANK_TITLEPOS_X_FRIEND = -296;
	private const float RANK_TITLENAME_X_FRIEND = -7;
	private const float SCROLL_BUTTON_OFFSET_Y = 40;
	private const float COUNTDOWN_ENDTIME_LABEL_STARTPOS_X = 58;
	private const float COUNTDOWN_ENDTIME_ICON_WIDTH = 16;
	private const int RANK_TOGGLE_TWO_WIDTH = 274;
	private const int RANK_TOGGLE_THREE_WIDTH = 406;

	// Properties
	public int LastSelectIndex { get; set; }
	public LadderType LadderType { get; }
	public bool IsFriendDailyLeaderBoard { get; }
	private LeaderBoardIDV2 LimitedTimeRankFriendLeaderboardID { get; }
	private LeaderBoardIDV2 LimitedTimeRankRegionLeaderboardID { get; }

	// Methods

	// RVA: 0x216F8B0 Offset: 0x216F8B0 VA: 0x216F8B0
	public int get_LastSelectIndex() { }

	// RVA: 0x216F910 Offset: 0x216F910 VA: 0x216F910
	public void set_LastSelectIndex(int value) { }

	// RVA: 0x216F978 Offset: 0x216F978 VA: 0x216F978
	public LadderType get_LadderType() { }

	// RVA: 0x216F9D8 Offset: 0x216F9D8 VA: 0x216F9D8
	public bool get_IsFriendDailyLeaderBoard() { }

	// RVA: 0x216FB84 Offset: 0x216FB84 VA: 0x216FB84
	private LeaderBoardIDV2 get_LimitedTimeRankFriendLeaderboardID() { }

	// RVA: 0x216FC54 Offset: 0x216FC54 VA: 0x216FC54
	private LeaderBoardIDV2 get_LimitedTimeRankRegionLeaderboardID() { }

	// RVA: 0x216FD24 Offset: 0x216FD24 VA: 0x216FD24 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x21715D8 Offset: 0x21715D8 VA: 0x21715D8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x217163C Offset: 0x217163C VA: 0x217163C
	public static ResourceID GetResourceID() { }

	// RVA: 0x21716E8 Offset: 0x21716E8 VA: 0x21716E8
	public void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x2171F30 Offset: 0x2171F30 VA: 0x2171F30 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x2171FD4 Offset: 0x2171FD4 VA: 0x2171FD4 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x2172104 Offset: 0x2172104 VA: 0x2172104
	private void Update() { }

	// RVA: 0x217249C Offset: 0x217249C VA: 0x217249C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x217255C Offset: 0x217255C VA: 0x217255C
	public void SetLeaderBoardController(UILeaderBoardNewController ctrl) { }

	// RVA: 0x21725CC Offset: 0x21725CC VA: 0x21725CC
	public void SetTabList(List<TabInfo> list) { }

	// RVA: 0x217263C Offset: 0x217263C VA: 0x217263C
	public void SetDrawerTabController(UIPopWndStandardDrawerTabRemakeController ctrl) { }

	// RVA: 0x21726AC Offset: 0x21726AC VA: 0x21726AC
	public void SetMainTabDataList(List<StandardTabItemViewData> list) { }

	// RVA: 0x217271C Offset: 0x217271C VA: 0x217271C
	public void SetSubTabDataList(List<List<StandardSubTabItemViewData>> list) { }

	// RVA: 0x217278C Offset: 0x217278C VA: 0x217278C
	public void SetShare(GameObject share) { }

	// RVA: 0x217287C Offset: 0x217287C VA: 0x217287C
	public void SetProfile(GameObject profile) { }

	// RVA: 0x21728EC Offset: 0x21728EC VA: 0x21728EC
	public void OnTabClick(string deepLink, LadderType ladderType) { }

	[IDTag(1)]
	// RVA: 0x2175A80 Offset: 0x2175A80 VA: 0x2175A80
	private void SetRegionToggleIcon() { }

	[IDTag(0)]
	// RVA: 0x2176550 Offset: 0x2176550 VA: 0x2176550
	private void SetRegionToggleIcon(ResourceID countryRes, ResourceID provinceRes, ResourceID cityRes) { }

	// RVA: 0x21766F8 Offset: 0x21766F8 VA: 0x21766F8
	private void OnRankLocationTopClick(object data) { }

	// RVA: 0x21770A4 Offset: 0x21770A4 VA: 0x21770A4
	private void OnRankLocationSubClick(object data) { }

	// RVA: 0x2177778 Offset: 0x2177778 VA: 0x2177778
	private void OnRankFriendClick(object data) { }

	// RVA: 0x2177DF8 Offset: 0x2177DF8 VA: 0x2177DF8
	private void OnRankRegionClick(object data) { }

	// RVA: 0x2178420 Offset: 0x2178420 VA: 0x2178420
	private void OnWeaponRegionClick(object data) { }

	// RVA: 0x21785EC Offset: 0x21785EC VA: 0x21785EC
	private void OnWeaponTypeFilterClick(object data) { }

	// RVA: 0x2178FEC Offset: 0x2178FEC VA: 0x2178FEC
	private void OnWeaponModelFilterClick(object data) { }

	// RVA: 0x2179108 Offset: 0x2179108 VA: 0x2179108
	private void OnLocateIconClick() { }

	// RVA: 0x217926C Offset: 0x217926C VA: 0x217926C
	public void OnShareClick() { }

	// RVA: 0x21793D0 Offset: 0x21793D0 VA: 0x21793D0
	public void OnProfileClick() { }

	// RVA: 0x2179504 Offset: 0x2179504 VA: 0x2179504
	private void OnSeasonTipsBtnClick() { }

	// RVA: 0x217998C Offset: 0x217998C VA: 0x217998C
	private void OnCSSeasonTipsBtnClick() { }

	// RVA: 0x2179DE8 Offset: 0x2179DE8 VA: 0x2179DE8
	private void OnPeakSeasonTipsBtnClick() { }

	// RVA: 0x217A120 Offset: 0x217A120 VA: 0x217A120
	private void OnGoToPeakBtnClick() { }

	// RVA: 0x217A288 Offset: 0x217A288 VA: 0x217A288
	private void OnScrollBtnClick() { }

	// RVA: 0x217A358 Offset: 0x217A358 VA: 0x217A358
	public void ScrollToIndex(int index) { }

	// RVA: 0x217A440 Offset: 0x217A440 VA: 0x217A440
	public bool IsSelfRankUIInCurrentPage(int index) { }

	// RVA: 0x21723C4 Offset: 0x21723C4 VA: 0x21723C4
	public void SetSelfLocationBtnShow() { }

	// RVA: 0x217A7C0 Offset: 0x217A7C0 VA: 0x217A7C0
	public int GetEasylistMaxCount() { }

	// RVA: 0x21704CC Offset: 0x21704CC VA: 0x21704CC
	private void SetupDefaultStateOnInit() { }

	// RVA: 0x2170660 Offset: 0x2170660 VA: 0x2170660
	private void SetRankPanelDefaultSize() { }

	// RVA: 0x21751E4 Offset: 0x21751E4 VA: 0x21751E4
	private void SetNoDataTipsState(bool show, bool isRankLocation = false, bool isCsPeakFriend = false) { }

	// RVA: 0x21757BC Offset: 0x21757BC VA: 0x21757BC
	private void SetRankTitleLabel() { }

	// RVA: 0x217515C Offset: 0x217515C VA: 0x217515C
	private void SetLocateIconState(bool show) { }

	// RVA: 0x217507C Offset: 0x217507C VA: 0x217507C
	private void SetProfileBtnState(bool show) { }

	// RVA: 0x2173F4C Offset: 0x2173F4C VA: 0x2173F4C
	private void SetNewTabTagState() { }

	// RVA: 0x2174854 Offset: 0x2174854 VA: 0x2174854
	private void SetNoLocationState() { }

	// RVA: 0x217A9D4 Offset: 0x217A9D4 VA: 0x217A9D4
	private void SetSelfInfoActive(bool show) { }

	// RVA: 0x2175950 Offset: 0x2175950 VA: 0x2175950
	private void SetFilterAndCallBackPopMenuClick(string deepLink) { }

	// RVA: 0x217B6AC Offset: 0x217B6AC VA: 0x217B6AC
	private void ShowSelfNoDataTips() { }

	// RVA: 0x2178574 Offset: 0x2178574 VA: 0x2178574
	private void RefreshWeaponLeaboard(FilterItemData itemData) { }

	// RVA: 0x2171E18 Offset: 0x2171E18 VA: 0x2171E18
	public void NewRefreshUI() { }

	// RVA: 0x2170780 Offset: 0x2170780 VA: 0x2170780
	private void InitFilterDic() { }

	// RVA: 0x217C9A8 Offset: 0x217C9A8 VA: 0x217C9A8
	private void InitFriendDailyFilter() { }

	// RVA: 0x217CD94 Offset: 0x217CD94 VA: 0x217CD94
	private void InitRankFilter(string deepLink) { }

	// RVA: 0x21730E0 Offset: 0x21730E0 VA: 0x21730E0
	private void InitLimitedTimeRankFilter(string deepLink) { }

	// RVA: 0x217DB40 Offset: 0x217DB40 VA: 0x217DB40
	private void InitPeriodicRankFilter(string deepLink) { }

	// RVA: 0x217E014 Offset: 0x217E014 VA: 0x217E014
	private void InitWeaponFilter(string tabDeepLink) { }

	// RVA: 0x217E62C Offset: 0x217E62C VA: 0x217E62C
	private void AddWeaponFilter(string tabDeepLink) { }

	// RVA: 0x217E198 Offset: 0x217E198 VA: 0x217E198
	private FilterData ProcessWeaponTypeFilterData() { }

	// RVA: 0x2170A14 Offset: 0x2170A14 VA: 0x2170A14
	private void InitToggleBtnGroup() { }

	// RVA: 0x2170830 Offset: 0x2170830 VA: 0x2170830
	private void SetToggleGroupUI() { }

	// RVA: 0x217EDC0 Offset: 0x217EDC0 VA: 0x217EDC0
	private void OnLocationToggleClick(int index) { }

	// RVA: 0x217EFEC Offset: 0x217EFEC VA: 0x217EFEC
	private FilterItemData GetCurLocationFilterItemDatas(int index) { }

	// RVA: 0x217F240 Offset: 0x217F240 VA: 0x217F240
	private FilterItemData GetCurRankFilterItemDatas(int index) { }

	// RVA: 0x2173AAC Offset: 0x2173AAC VA: 0x2173AAC
	private void RefreshLocationToggleFilter() { }

	// RVA: 0x2170CBC Offset: 0x2170CBC VA: 0x2170CBC
	private void InitPopMenu() { }

	// RVA: 0x2174CDC Offset: 0x2174CDC VA: 0x2174CDC
	private void InitPopMenuData(Func<FilterData, List<PopMenuData>> func, string tabFilter) { }

	// RVA: 0x2176AEC Offset: 0x2176AEC VA: 0x2176AEC
	private void RefreshFriendDailyFilter(bool show) { }

	// RVA: 0x217F69C Offset: 0x217F69C VA: 0x217F69C
	private List<PopMenuData> GenerateFilterData(FilterData filterData) { }

	// RVA: 0x217FA80 Offset: 0x217FA80 VA: 0x217FA80
	private void SetFilter(string filter1 = "", string filter2 = "", string filter3 = "", string filter4 = "", bool hasLadderTypeSet = true) { }

	// RVA: 0x2178E5C Offset: 0x2178E5C VA: 0x2178E5C
	private void SetFilterByClick(FilterItemData itemData) { }

	// RVA: 0x2171C44 Offset: 0x2171C44 VA: 0x2171C44
	private static UILadderLeaderBoardController.WeaponPowerNavigationData GetNavigationData(List<object> rawData) { }

	// RVA: 0x217B378 Offset: 0x217B378 VA: 0x217B378
	private void SetDefaultNavi(string tabDeepLink) { }

	// RVA: 0x217BCAC Offset: 0x217BCAC VA: 0x217BCAC
	private void NavigationToLeaderBoard(UILadderLeaderBoardController.WeaponPowerNavigationData navData) { }

	// RVA: 0x2180490 Offset: 0x2180490 VA: 0x2180490
	private void MatchAreaNavParamToAreaData() { }

	// RVA: 0x217FD7C Offset: 0x217FD7C VA: 0x217FD7C
	private bool NavigationToDefaultWeaponPower(bool isBrWeaponPower) { }

	// RVA: 0x217AB18 Offset: 0x217AB18 VA: 0x217AB18
	private void RefreshUIByClickCallBack() { }

	// RVA: 0x2180048 Offset: 0x2180048 VA: 0x2180048
	private void GotoDefaultWeaponPowerTab(string tabDeepLink) { }

	// RVA: 0x2178338 Offset: 0x2178338 VA: 0x2178338
	private LeaderBoardIDV2 GetLimitedTimeRankRegionLeaderboardID(uint gameMode) { }

	// RVA: 0x21701D8 Offset: 0x21701D8 VA: 0x21701D8
	private void AddEventDelegate() { }

	// RVA: 0x2173960 Offset: 0x2173960 VA: 0x2173960
	private void ResetUIOnTabClick() { }

	// RVA: 0x2173A3C Offset: 0x2173A3C VA: 0x2173A3C
	private void ResetCacheData(LadderType ladderType) { }

	// RVA: 0x2175EC4 Offset: 0x2175EC4 VA: 0x2175EC4
	private void SetSeasonBtnState() { }

	// RVA: 0x2180614 Offset: 0x2180614 VA: 0x2180614
	private void SetCountDownEndTimePos() { }

	// RVA: 0x218077C Offset: 0x218077C VA: 0x218077C
	private void SetRankLocationFilterPos() { }

	// RVA: 0x21809E8 Offset: 0x21809E8 VA: 0x21809E8
	private void ResetRankFilterPos() { }

	// RVA: 0x2180938 Offset: 0x2180938 VA: 0x2180938
	private void ChanePosUtil(Transform transForm, float value, bool isX) { }

	// RVA: 0x21749B0 Offset: 0x21749B0 VA: 0x21749B0
	private void SetLine(bool isdefault) { }

	// RVA: 0x2174630 Offset: 0x2174630 VA: 0x2174630
	private void ShowLine(bool isShow) { }

	// RVA: 0x2174AF8 Offset: 0x2174AF8 VA: 0x2174AF8
	private void SetRegionTogglePos(float regionToggleSizeY) { }

	// RVA: 0x2176E7C Offset: 0x2176E7C VA: 0x2176E7C
	private void SetRankLocationUIStyle() { }

	// RVA: 0x2177AD4 Offset: 0x2177AD4 VA: 0x2177AD4
	private void ReSetRankLocationUIStyle() { }

	// RVA: 0x2174BCC Offset: 0x2174BCC VA: 0x2174BCC
	private void UpdateStyle(LadderType ladderType) { }

	// RVA: 0x2180B7C Offset: 0x2180B7C VA: 0x2180B7C
	private void SetRequestBoardType(uint propID) { }

	// RVA: 0x2174F78 Offset: 0x2174F78 VA: 0x2174F78
	private void SetTitleList() { }

	// RVA: 0x21710F8 Offset: 0x21710F8 VA: 0x21710F8
	private void InitSelfItem() { }

	// RVA: 0x2171210 Offset: 0x2171210 VA: 0x2171210
	private void InitSeasonInfo() { }

	// RVA: 0x2180BE4 Offset: 0x2180BE4 VA: 0x2180BE4
	private void RefreshList(List<LeaderBoardInfo> dataList) { }

	// RVA: 0x2180F50 Offset: 0x2180F50 VA: 0x2180F50
	private LeaderBoardInfo GetFriendDailySelfInfo(List<LeaderBoardInfo> dataList) { }

	// RVA: 0x21810B0 Offset: 0x21810B0 VA: 0x21810B0
	private void RefreshSelfInfo(LeaderBoardInfo selfInfo, uint maxSize, bool showClosedUI = false) { }

	// RVA: 0x217B754 Offset: 0x217B754 VA: 0x217B754
	private void RequestWeaponPowerLeaderBoard() { }

	// RVA: 0x2177318 Offset: 0x2177318 VA: 0x2177318
	private void RequestAreaRankLeaderBoard() { }

	// RVA: 0x2178F70 Offset: 0x2178F70 VA: 0x2178F70
	private JAOINJHFCPM GetWPLeaderBoardMatchModeByLadderType(LadderType ladderType) { }

	// RVA: 0x217F49C Offset: 0x217F49C VA: 0x217F49C
	private void SetPopMenuData(UILeaderBoardNewController.DeepLinkLayer layer, string filter) { }

	// RVA: 0x2177B74 Offset: 0x2177B74 VA: 0x2177B74
	private void RefreshNoLocationUI(bool isShowNoLocationUI) { }

	// RVA: 0x2176F34 Offset: 0x2176F34 VA: 0x2176F34
	private void ResetRankTitlePos() { }

	// RVA: 0x2177CD8 Offset: 0x2177CD8 VA: 0x2177CD8
	private void SetRankFriendTitlePos() { }

	// RVA: 0x21812F4 Offset: 0x21812F4 VA: 0x21812F4
	private void ResetLimitedTimeRankTitlePos() { }

	// RVA: 0x21806D0 Offset: 0x21806D0 VA: 0x21806D0
	private bool IsPeriodicSeasonTipsBtnVisible() { }

	// RVA: 0x216FB18 Offset: 0x216FB18 VA: 0x216FB18
	private bool IsCurTabLadderMatch() { }

	// RVA: 0x217A898 Offset: 0x217A898 VA: 0x217A898
	private bool IsCurTabPeak() { }

	// RVA: 0x21750F0 Offset: 0x21750F0 VA: 0x21750F0
	private bool IsCurTabWeaponPower() { }

	// RVA: 0x217A900 Offset: 0x217A900 VA: 0x217A900
	private bool IsCurTabRankInLocation() { }

	// RVA: 0x217A96C Offset: 0x217A96C VA: 0x217A96C
	private bool IsCurTabPeakInLocation() { }

	// RVA: 0x217AA84 Offset: 0x217AA84 VA: 0x217AA84
	private bool IsCachedFilterAvailable() { }

	// RVA: 0x217FF74 Offset: 0x217FF74 VA: 0x217FF74
	private bool IsGotoDefaultWPTab(UILadderLeaderBoardController.WeaponPowerNavigationData navData) { }

	// RVA: 0x2181354 Offset: 0x2181354 VA: 0x2181354
	private void RefreshEasyList() { }

	// RVA: 0x21771D0 Offset: 0x21771D0 VA: 0x21771D0
	private void BeforeRequestLeaderBoard(FilterItemData filterItemData, uint PropID) { }

	// RVA: 0x217BC38 Offset: 0x217BC38 VA: 0x217BC38
	private void NewGotoDefaultTab() { }

	// RVA: 0x2174778 Offset: 0x2174778 VA: 0x2174778
	private bool IsSelectWeaponPowerTab(LadderType ladderType) { }

	// RVA: 0x2171D68 Offset: 0x2171D68 VA: 0x2171D68
	private bool IsSelectRankTab(LadderType ladderType) { }

	// RVA: 0x21747E8 Offset: 0x21747E8 VA: 0x21747E8
	private bool IsSelectPeakTab(LadderType ladderType) { }

	// RVA: 0x21814BC Offset: 0x21814BC VA: 0x21814BC
	private void SortLimitedTimeRankLeaderboardInfo(uint modeID, List<LeaderBoardInfo> infos) { }

	// RVA: 0x218163C Offset: 0x218163C VA: 0x218163C
	public void SelectLeaderBoardItem(ulong accountID, uint rank, bool hideProfile) { }

	// RVA: 0x21816F4 Offset: 0x21816F4 VA: 0x21816F4
	public void SetSelectInfo(LeaderBoardInfo info) { }

	// RVA: 0x2181764 Offset: 0x2181764 VA: 0x2181764
	private bool ShowAvatar(ulong accountID) { }

	[IDTag(1)]
	// RVA: 0x2181E00 Offset: 0x2181E00 VA: 0x2181E00
	public void TryShowPreviewAvatar() { }

	[IDTag(0)]
	// RVA: 0x2171A3C Offset: 0x2171A3C VA: 0x2171A3C
	private void TryShowPreviewAvatar(ulong accountID) { }

	// RVA: 0x2181E64 Offset: 0x2181E64 VA: 0x2181E64 Slot: 58
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2184240 Offset: 0x2184240 VA: 0x2184240
	public LeaderBoardInfo GetAreaLeaderBoardSelfInfo(bool isBR, ulong leaderBoardID, List<LeaderBoardInfo> leaderBoardList) { }

	// RVA: 0x2184310 Offset: 0x2184310 VA: 0x2184310 Slot: 59
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x21844F0 Offset: 0x21844F0 VA: 0x21844F0 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2184560 Offset: 0x2184560 VA: 0x2184560 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2184738 Offset: 0x2184738 VA: 0x2184738
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2184BD8 Offset: 0x2184BD8 VA: 0x2184BD8
	private bool <SetNewTabTagState>b__134_1(TabInfo x) { }

	[CompilerGenerated]
	// RVA: 0x2184C6C Offset: 0x2184C6C VA: 0x2184C6C
	private bool <SetNewTabTagState>b__134_3(TabInfo x) { }

	[CompilerGenerated]
	// RVA: 0x2184D00 Offset: 0x2184D00 VA: 0x2184D00
	private void <InitToggleBtnGroup>b__149_0() { }

	[CompilerGenerated]
	// RVA: 0x2184D08 Offset: 0x2184D08 VA: 0x2184D08
	private void <InitToggleBtnGroup>b__149_1() { }

	[CompilerGenerated]
	// RVA: 0x2184D10 Offset: 0x2184D10 VA: 0x2184D10
	private void <InitToggleBtnGroup>b__149_2() { }

	[CompilerGenerated]
	// RVA: 0x2184D18 Offset: 0x2184D18 VA: 0x2184D18
	private void <InitToggleBtnGroup>b__149_3() { }

	[CompilerGenerated]
	// RVA: 0x2184DF4 Offset: 0x2184DF4 VA: 0x2184DF4
	private void <InitToggleBtnGroup>b__149_4() { }

	[CompilerGenerated]
	// RVA: 0x2184ED0 Offset: 0x2184ED0 VA: 0x2184ED0
	private void <InitToggleBtnGroup>b__149_5() { }

	[CompilerGenerated]
	// RVA: 0x2185008 Offset: 0x2185008 VA: 0x2185008
	private bool <RefreshUIByClickCallBack>b__166_2(FilterItemData x) { }

	[CompilerGenerated]
	// RVA: 0x2185044 Offset: 0x2185044 VA: 0x2185044
	private bool <RefreshUIByClickCallBack>b__166_0(FilterItemData x) { }

	[CompilerGenerated]
	// RVA: 0x2185080 Offset: 0x2185080 VA: 0x2185080
	private bool <RefreshUIByClickCallBack>b__166_1(FilterItemData x) { }

	// RVA: 0x21850BC Offset: 0x21850BC VA: 0x21850BC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x21850C4 Offset: 0x21850C4 VA: 0x21850C4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x21850CC Offset: 0x21850CC VA: 0x21850CC
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x21850D4 Offset: 0x21850D4 VA: 0x21850D4
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x21850DC Offset: 0x21850DC VA: 0x21850DC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum NavigationType // TypeDefIndex: 17265
{

	// Fields
	public int value__; // 0x0
	public const UILadderLeaderBoardController.NavigationType NotSpecific = 0;
	public const UILadderLeaderBoardController.NavigationType ToMatch = 1;
	public const UILadderLeaderBoardController.NavigationType ToWeaponPower = 2;
	public const UILadderLeaderBoardController.NavigationType ToPeak = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class WeaponPowerNavigationData // TypeDefIndex: 17266
{

	// Fields
	public UILadderLeaderBoardController.NavigationType NavType; // 0x10
	public string TabDeepLink; // 0x18
	public string FirstFilterDeepLink; // 0x20
	public string SecondFilterDeepLink; // 0x28
	public string ThirdFilterDeepLink; // 0x30

	// Methods

	// RVA: 0x21952BC Offset: 0x21952BC VA: 0x21952BC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17267
{

	// Fields
	public static readonly UILadderLeaderBoardController.<>c <>9; // 0x0
	public static Predicate<TabInfo> <>9__134_0; // 0x8
	public static Predicate<TabInfo> <>9__134_2; // 0x10
	public static Predicate<TabInfo> <>9__163_0; // 0x18
	public static Predicate<TabInfo> <>9__163_1; // 0x20
	public static Predicate<TabInfo> <>9__163_2; // 0x28
	public static Predicate<TabInfo> <>9__167_0; // 0x30
	public static Predicate<TabInfo> <>9__167_1; // 0x38
	public static Predicate<TabInfo> <>9__218_1; // 0x40
	public static Predicate<TabInfo> <>9__218_3; // 0x48
	public static Predicate<TabInfo> <>9__218_0; // 0x50

	// Methods

	// RVA: 0x2195358 Offset: 0x2195358 VA: 0x2195358
	private static void .cctor() { }

	// RVA: 0x21953BC Offset: 0x21953BC VA: 0x21953BC
	public void .ctor() { }

	// RVA: 0x21953C4 Offset: 0x21953C4 VA: 0x21953C4
	internal bool <SetNewTabTagState>b__134_0(TabInfo tab) { }

	// RVA: 0x219541C Offset: 0x219541C VA: 0x219541C
	internal bool <SetNewTabTagState>b__134_2(TabInfo tab) { }

	// RVA: 0x2195474 Offset: 0x2195474 VA: 0x2195474
	internal bool <NavigationToLeaderBoard>b__163_0(TabInfo tab) { }

	// RVA: 0x21954CC Offset: 0x21954CC VA: 0x21954CC
	internal bool <NavigationToLeaderBoard>b__163_1(TabInfo tab) { }

	// RVA: 0x2195524 Offset: 0x2195524 VA: 0x2195524
	internal bool <NavigationToLeaderBoard>b__163_2(TabInfo tab) { }

	// RVA: 0x219557C Offset: 0x219557C VA: 0x219557C
	internal bool <GotoDefaultWeaponPowerTab>b__167_0(TabInfo tab) { }

	// RVA: 0x21955D4 Offset: 0x21955D4 VA: 0x21955D4
	internal bool <GotoDefaultWeaponPowerTab>b__167_1(TabInfo tab) { }

	// RVA: 0x219562C Offset: 0x219562C VA: 0x219562C
	internal bool <OnDataChanged>b__218_1(TabInfo tab) { }

	// RVA: 0x2195684 Offset: 0x2195684 VA: 0x2195684
	internal bool <OnDataChanged>b__218_3(TabInfo tab) { }

	// RVA: 0x21956DC Offset: 0x21956DC VA: 0x21956DC
	internal bool <OnDataChanged>b__218_0(TabInfo tab) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass144_0 // TypeDefIndex: 17268
{

	// Fields
	public string deepLink; // 0x10

	// Methods

	// RVA: 0x2195734 Offset: 0x2195734 VA: 0x2195734
	public void .ctor() { }

	// RVA: 0x219573C Offset: 0x219573C VA: 0x219573C
	internal bool <InitLimitedTimeRankFilter>b__0(FilterItemData data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass163_0 // TypeDefIndex: 17269
{

	// Fields
	public UILadderLeaderBoardController.WeaponPowerNavigationData navData; // 0x10

	// Methods

	// RVA: 0x2195760 Offset: 0x2195760 VA: 0x2195760
	public void .ctor() { }

	// RVA: 0x2195768 Offset: 0x2195768 VA: 0x2195768
	internal bool <NavigationToLeaderBoard>b__3(TabInfo tabinfo) { }

	// RVA: 0x2195794 Offset: 0x2195794 VA: 0x2195794
	internal bool <NavigationToLeaderBoard>b__4(TabInfo tabinfo) { }

	// RVA: 0x21957C0 Offset: 0x21957C0 VA: 0x21957C0
	internal bool <NavigationToLeaderBoard>b__5(TabInfo tabinfo) { }

	// RVA: 0x21957EC Offset: 0x21957EC VA: 0x21957EC
	internal bool <NavigationToLeaderBoard>b__6(TabInfo tabinfo) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass167_0 // TypeDefIndex: 17270
{

	// Fields
	public string tabDeepLink; // 0x10
	public UILadderLeaderBoardController <>4__this; // 0x18

	// Methods

	// RVA: 0x2195818 Offset: 0x2195818 VA: 0x2195818
	public void .ctor() { }

	// RVA: 0x2195820 Offset: 0x2195820 VA: 0x2195820
	internal bool <GotoDefaultWeaponPowerTab>b__2(TabInfo tabinfo) { }

	// RVA: 0x2195844 Offset: 0x2195844 VA: 0x2195844
	internal bool <GotoDefaultWeaponPowerTab>b__3(TabInfo tabinfo) { }

	// RVA: 0x2195870 Offset: 0x2195870 VA: 0x2195870
	internal bool <GotoDefaultWeaponPowerTab>b__4(TabInfo tabinfo) { }

	// RVA: 0x219589C Offset: 0x219589C VA: 0x219589C
	internal bool <GotoDefaultWeaponPowerTab>b__5(TabInfo tabinfo) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass188_0 // TypeDefIndex: 17271
{

	// Fields
	public ulong accountID; // 0x10

	// Methods

	// RVA: 0x21958C8 Offset: 0x21958C8 VA: 0x21958C8
	public void .ctor() { }

	// RVA: 0x21958D0 Offset: 0x21958D0 VA: 0x21958D0
	internal bool <GetFriendDailySelfInfo>b__0(LeaderBoardInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass212_0 // TypeDefIndex: 17272
{

	// Fields
	public uint modeID; // 0x10

	// Methods

	// RVA: 0x21958F4 Offset: 0x21958F4 VA: 0x21958F4
	public void .ctor() { }

	// RVA: 0x21958FC Offset: 0x21958FC VA: 0x21958FC
	internal int <SortLimitedTimeRankLeaderboardInfo>b__0(LeaderBoardInfo data1, LeaderBoardInfo data2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass218_0 // TypeDefIndex: 17273
{

	// Fields
	public string deepLink; // 0x10

	// Methods

	// RVA: 0x21959E4 Offset: 0x21959E4 VA: 0x21959E4
	public void .ctor() { }

	// RVA: 0x21959EC Offset: 0x21959EC VA: 0x21959EC
	internal bool <OnDataChanged>b__2(TabInfo tabinfo) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass218_1 // TypeDefIndex: 17274
{

	// Fields
	public string deepLink; // 0x10

	// Methods

	// RVA: 0x2195A10 Offset: 0x2195A10 VA: 0x2195A10
	public void .ctor() { }

	// RVA: 0x2195A18 Offset: 0x2195A18 VA: 0x2195A18
	internal bool <OnDataChanged>b__4(TabInfo tabinfo) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass218_2 // TypeDefIndex: 17275
{

	// Fields
	public string selectDeepLink; // 0x10
	public string deepLink; // 0x18

	// Methods

	// RVA: 0x2195A3C Offset: 0x2195A3C VA: 0x2195A3C
	public void .ctor() { }

	// RVA: 0x2195A44 Offset: 0x2195A44 VA: 0x2195A44
	internal bool <OnDataChanged>b__5(TabInfo tabinfo) { }

	// RVA: 0x2195A68 Offset: 0x2195A68 VA: 0x2195A68
	internal bool <OnDataChanged>b__6(TabInfo tabinfo) { }
}
