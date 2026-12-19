// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileOverviewController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23141
{

	// Fields
	public const string LOG_PAGE_NAME = "ProfileOverview";
	private const string LOC_SEASON_YEAR_BEFORE = "T_37_JH_WS_TITLE8";
	private const string LOC_CASUAL_BR_SHARE_TITLE = "T_56_ZZ_PROFILE_BR_SHARE_TITLE";
	private const string LOC_CASUAL_CS_SHARE_TITLE = "T_56_ZZ_PROFILE_CS_SHARE_TITLE";
	private const string LOC_SEASON_CERT_TITLE = "T_56_ZZ_PROFILE_CERT_ROW_TITLE_TITLE";
	private const string LOC_SOLO_GAMES = "T_56_ZZ_PROFILE_SOLOGAMES";
	private const string LOC_DUO_GAMES = "T_56_ZZ_PROFILE_DUOGAMES";
	private const string LOC_QUAD_GAMES = "T_56_ZZ_PROFILE_SQUADGAMES";
	private const int SEASON_YEAR_FIRST_YEAR = 2024;
	private const float MetersPerKilometer = 1000;
	private static readonly MHDHIJFMCHE[] CasualGroupModes; // 0x0
	private UIProfileOverviewView m_View; // 0xB0
	private UIModelLadderMatch m_ModelBRLadderMatch; // 0xB8
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0xC0
	private UIModelSeasonYear m_ModelSeasonYear; // 0xC8
	private UIModelProfile m_ModelProfile; // 0xD0
	private ProfileOverviewTab m_Tab; // 0xD8
	private ulong m_AccountId; // 0xE0
	private bool m_IsSelf; // 0xE8
	private uint m_CurSeasonYearId; // 0xEC
	private bool m_CasualIsBR; // 0xF0
	private readonly List<ProfileOverviewCardData> m_CardDataList; // 0xF8
	private readonly List<ProfileOverviewCardData> m_NewCardDataList; // 0x100
	private readonly List<PopMenuData> m_PopMenuDataList; // 0x108
	private UIPopMenuSmallControler m_PopMenu; // 0x110
	private UIProfileOverviewCardInfoBigController m_CasualInfoCtrl; // 0x118
	private int m_OpenIndex; // 0x120
	private uint m_TargetSeasonId; // 0x124
	private Nullable<uint> m_ManualOpenSeasonId; // 0x128
	private bool m_IsDefaultCardExpandLogPending; // 0x130
	private float m_PanelDesignWidth; // 0x134

	// Methods

	// RVA: 0x3E32184 Offset: 0x3E32184 VA: 0x3E32184
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E32238 Offset: 0x3E32238 VA: 0x3E32238 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E32B18 Offset: 0x3E32B18 VA: 0x3E32B18 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3E32C20 Offset: 0x3E32C20 VA: 0x3E32C20 Slot: 40
	public override void Hide() { }

	// RVA: 0x3E32C8C Offset: 0x3E32C8C VA: 0x3E32C8C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3E32DA8 Offset: 0x3E32DA8 VA: 0x3E32DA8 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3E33054 Offset: 0x3E33054 VA: 0x3E33054
	private bool IsRefreshedSeasonYearMatched(object[] param) { }

	// RVA: 0x3E33334 Offset: 0x3E33334 VA: 0x3E33334
	private static bool IsMatchModeMatched(object[] param, JAOINJHFCPM matchMode) { }

	// RVA: 0x3E33428 Offset: 0x3E33428 VA: 0x3E33428
	public void SetTab(ProfileOverviewTab tab, ulong accountId, bool isSelf, uint seasonYearId = 0, uint seasonId = 0) { }

	// RVA: 0x3E328FC Offset: 0x3E328FC VA: 0x3E328FC
	private void InitPopMenu() { }

	// RVA: 0x3E3419C Offset: 0x3E3419C VA: 0x3E3419C
	private void SetPopMenuData() { }

	// RVA: 0x3E33820 Offset: 0x3E33820 VA: 0x3E33820
	private void SetPopMenuDataList() { }

	// RVA: 0x3E34220 Offset: 0x3E34220 VA: 0x3E34220
	private PopMenuData CreatePopMenuData(uint seasonYearId, string text) { }

	// RVA: 0x3E34480 Offset: 0x3E34480 VA: 0x3E34480
	private void OnPopMenuSelected(object obj) { }

	// RVA: 0x3E33B14 Offset: 0x3E33B14 VA: 0x3E33B14
	private void LogSeasonYearSelect() { }

	// RVA: 0x3E34420 Offset: 0x3E34420 VA: 0x3E34420
	private static int GetNaturalYear(uint seasonYearId) { }

	// RVA: 0x3E33754 Offset: 0x3E33754 VA: 0x3E33754
	private void SetSeasonYear(uint seasonYearId) { }

	// RVA: 0x3E346FC Offset: 0x3E346FC VA: 0x3E346FC
	private bool IsSeasonYearSelectable(uint seasonYearId) { }

	// RVA: 0x3E34840 Offset: 0x3E34840 VA: 0x3E34840
	private void OnMatchModeToggleSelect(UIToggleButton selectButton) { }

	// RVA: 0x3E33D98 Offset: 0x3E33D98 VA: 0x3E33D98
	private void LogCasualModeSelect() { }

	// RVA: 0x3E349D8 Offset: 0x3E349D8 VA: 0x3E349D8
	private string GetCasualModeLogName() { }

	// RVA: 0x3E33FD4 Offset: 0x3E33FD4 VA: 0x3E33FD4
	private void RequestModeData() { }

	// RVA: 0x3E34648 Offset: 0x3E34648 VA: 0x3E34648
	private void RequestSeasonYearData() { }

	// RVA: 0x3E34940 Offset: 0x3E34940 VA: 0x3E34940
	private void RequestCasualData() { }

	// RVA: 0x3E34A8C Offset: 0x3E34A8C VA: 0x3E34A8C
	private void RequestPlayerStats(JAOINJHFCPM matchMode) { }

	// RVA: 0x3E32624 Offset: 0x3E32624 VA: 0x3E32624
	private void RefreshPanelWidth() { }

	// RVA: 0x3E327C8 Offset: 0x3E327C8 VA: 0x3E327C8
	private void InitItemTemplate() { }

	// RVA: 0x3E3314C Offset: 0x3E3314C VA: 0x3E3314C
	private void RefreshUI() { }

	// RVA: 0x3E34B28 Offset: 0x3E34B28 VA: 0x3E34B28
	private void RefreshCardList() { }

	// RVA: 0x3E33680 Offset: 0x3E33680 VA: 0x3E33680
	private void ClearCardList() { }

	// RVA: 0x3E3542C Offset: 0x3E3542C VA: 0x3E3542C
	private static bool IsSameCardList(List<ProfileOverviewCardData> a, List<ProfileOverviewCardData> b) { }

	// RVA: 0x3E3559C Offset: 0x3E3559C VA: 0x3E3559C
	private void RefreshCardItemsData() { }

	// RVA: 0x3E34E00 Offset: 0x3E34E00 VA: 0x3E34E00
	private void RefreshCasualInfo() { }

	// RVA: 0x3E340C8 Offset: 0x3E340C8 VA: 0x3E340C8
	private void PlayCasualInfoAnim() { }

	// RVA: 0x3E350E4 Offset: 0x3E350E4 VA: 0x3E350E4
	private void BuildCardDataList(List<ProfileOverviewCardData> cardDataList) { }

	// RVA: 0x3E35A78 Offset: 0x3E35A78 VA: 0x3E35A78
	private void SetCardItems() { }

	// RVA: 0x3E36508 Offset: 0x3E36508 VA: 0x3E36508
	public bool TryGetCurrentSeasonId(out uint seasonId) { }

	// RVA: 0x3E365E8 Offset: 0x3E365E8 VA: 0x3E365E8
	private uint GetModeCurSeasonYearId() { }

	// RVA: 0x3E3673C Offset: 0x3E3673C VA: 0x3E3673C
	private uint[] GetSeasonIdList() { }

	// RVA: 0x3E367F4 Offset: 0x3E367F4 VA: 0x3E367F4
	private bool HasSeasonHistory(uint seasonId) { }

	// RVA: 0x3E36670 Offset: 0x3E36670 VA: 0x3E36670
	private bool HasCurrentSeasonData() { }

	// RVA: 0x3E358F8 Offset: 0x3E358F8 VA: 0x3E358F8
	private void RefreshEmptyNotice() { }

	// RVA: 0x3E3617C Offset: 0x3E3617C VA: 0x3E3617C
	private void PlayFirstCardAnim() { }

	// RVA: 0x3E36A4C Offset: 0x3E36A4C VA: 0x3E36A4C
	private void OnCardExtend(int cardIndex) { }

	// RVA: 0x3E368B0 Offset: 0x3E368B0 VA: 0x3E368B0
	private void LogCardExpand() { }

	// RVA: 0x3E36DFC Offset: 0x3E36DFC VA: 0x3E36DFC
	private void RemoveOpenedCardInfo() { }

	// RVA: 0x3E36F0C Offset: 0x3E36F0C VA: 0x3E36F0C
	private void SyncCardArrows() { }

	// RVA: 0x3E35DD0 Offset: 0x3E35DD0 VA: 0x3E35DD0
	private void PlayCardInfoAnim() { }

	// RVA: 0x3E361F0 Offset: 0x3E361F0 VA: 0x3E361F0
	private ProfileOverviewInfoData BuildInfoData(ProfileOverviewCardData cardData) { }

	// RVA: 0x3E3636C Offset: 0x3E3636C VA: 0x3E3636C
	private ProfileOverviewInfoData BuildCasualInfoData() { }

	// RVA: 0x3E3708C Offset: 0x3E3708C VA: 0x3E3708C
	private void FillBRRows(List<ProfileOverviewRowData> rows, ProfileOverviewCardData cardData) { }

	// RVA: 0x3E37708 Offset: 0x3E37708 VA: 0x3E37708
	private void FillCSRows(List<ProfileOverviewRowData> rows, ProfileOverviewCardData cardData) { }

	// RVA: 0x3E37B5C Offset: 0x3E37B5C VA: 0x3E37B5C
	private void FillCasualBRRows(List<ProfileOverviewRowData> rows) { }

	// RVA: 0x3E3952C Offset: 0x3E3952C VA: 0x3E3952C
	private PersonalRecordData GetCasualBRStats() { }

	// RVA: 0x3E37E24 Offset: 0x3E37E24 VA: 0x3E37E24
	private void FillCasualCSRows(List<ProfileOverviewRowData> rows) { }

	// RVA: 0x3E38058 Offset: 0x3E38058 VA: 0x3E38058
	private void AddSeasonCertRow(List<ProfileOverviewRowData> rows, JAOINJHFCPM matchMode) { }

	// RVA: 0x3E38C60 Offset: 0x3E38C60 VA: 0x3E38C60
	private void AddHistorySeasonCertRow(List<ProfileOverviewRowData> rows, JAOINJHFCPM matchMode, PlayerHistorySeasonRankInfo rankInfo) { }

	// RVA: 0x3E39014 Offset: 0x3E39014 VA: 0x3E39014
	private static void AddSoloDuoQuadGamesRows(List<ProfileOverviewRowData> rows, uint solo, uint duo, uint quad) { }

	// RVA: 0x3E38B44 Offset: 0x3E38B44 VA: 0x3E38B44
	private void AddSoloDuoQuadGamesRowsFromPlayerStats(List<ProfileOverviewRowData> rows, JAOINJHFCPM matchMode) { }

	// RVA: 0x3E39B0C Offset: 0x3E39B0C VA: 0x3E39B0C
	private static uint GetGroupModeGamesPlayed(Dictionary<uint, PersonalRecordData> dict, MHDHIJFMCHE groupMode) { }

	// RVA: 0x3E382BC Offset: 0x3E382BC VA: 0x3E382BC
	private static void AddRow(List<ProfileOverviewRowData> rows, string labelKey, string value) { }

	// RVA: 0x3E392F0 Offset: 0x3E392F0 VA: 0x3E392F0
	private static void AddMultiKillRows(List<ProfileOverviewRowData> rows, uint doubleKills, uint tripleKills, uint fourKills) { }

	// RVA: 0x3E39BF4 Offset: 0x3E39BF4 VA: 0x3E39BF4
	private void OnCardInfoShare() { }

	// RVA: 0x3E39FC4 Offset: 0x3E39FC4 VA: 0x3E39FC4
	public ProfileOverviewCardData GetOpenedCardData() { }

	// RVA: 0x3E3A084 Offset: 0x3E3A084 VA: 0x3E3A084
	public ProfileOverviewInfoData GetOpenedInfoData() { }

	// RVA: 0x3E3A11C Offset: 0x3E3A11C VA: 0x3E3A11C
	public ProfileOverviewTab GetMode() { }

	// RVA: 0x3E3A17C Offset: 0x3E3A17C VA: 0x3E3A17C
	public void SetListVisible(bool visible) { }

	// RVA: 0x3E3841C Offset: 0x3E3841C VA: 0x3E3841C
	private string GetBRRankName(uint rank, uint rankMasterLevel) { }

	// RVA: 0x3E39180 Offset: 0x3E39180 VA: 0x3E39180
	private string GetCSRankName(uint rank, uint rankMasterLevel) { }

	// RVA: 0x3E3A2D0 Offset: 0x3E3A2D0 VA: 0x3E3A2D0
	private static float CalcKDA(uint kills, uint assists, uint deaths) { }

	// RVA: 0x3E38854 Offset: 0x3E38854 VA: 0x3E38854
	private static string FormatPercent(uint numerator, uint denominator) { }

	// RVA: 0x3E3858C Offset: 0x3E3858C VA: 0x3E3858C
	private static string FormatRatio(uint numerator, uint denominator) { }

	// RVA: 0x3E38680 Offset: 0x3E38680 VA: 0x3E38680
	private static string FormatAvg(uint total, uint gamesPlayed) { }

	// RVA: 0x3E38A48 Offset: 0x3E38A48 VA: 0x3E38A48
	private static string FormatAvgDistanceKm(uint totalMeters, uint gamesPlayed) { }

	// RVA: 0x3E39A3C Offset: 0x3E39A3C VA: 0x3E39A3C
	private static string FormatDistanceKm(float km) { }

	// RVA: 0x3E38950 Offset: 0x3E38950 VA: 0x3E38950
	private static string FormatAvgSurvivalTime(uint survivalTime, uint gamesPlayed) { }

	// RVA: 0x3E3A35C Offset: 0x3E3A35C VA: 0x3E3A35C
	public void .ctor() { }

	// RVA: 0x3E3A4A4 Offset: 0x3E3A4A4 VA: 0x3E3A4A4
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x3E3A544 Offset: 0x3E3A544 VA: 0x3E3A544
	private bool <SetTab>b__39_0(PopMenuData x) { }

	[CompilerGenerated]
	// RVA: 0x3E3A5D4 Offset: 0x3E3A5D4 VA: 0x3E3A5D4
	private UITable2.IUITable2Item <InitItemTemplate>b__57_0() { }

	[CompilerGenerated]
	// RVA: 0x3E3A788 Offset: 0x3E3A788 VA: 0x3E3A788
	private UITable2.IUITable2Item <InitItemTemplate>b__57_1() { }

	[CompilerGenerated]
	// RVA: 0x3E3A99C Offset: 0x3E3A99C VA: 0x3E3A99C
	private bool <RefreshCardList>b__59_0(ProfileOverviewCardData x) { }

	[CompilerGenerated]
	// RVA: 0x3E3A9C0 Offset: 0x3E3A9C0 VA: 0x3E3A9C0
	private bool <SetCardItems>b__66_0(ProfileOverviewCardData x) { }

	// RVA: 0x3E3A9E4 Offset: 0x3E3A9E4 VA: 0x3E3A9E4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E3A9EC Offset: 0x3E3A9EC VA: 0x3E3A9EC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3E3A9F4 Offset: 0x3E3A9F4 VA: 0x3E3A9F4
	public void <>iFixBaseProxy_Hide() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass66_0 // TypeDefIndex: 23140
{

	// Fields
	public uint seasonId; // 0x10

	// Methods

	// RVA: 0x3E368A8 Offset: 0x3E368A8 VA: 0x3E368A8
	public void .ctor() { }

	// RVA: 0x3E3A9FC Offset: 0x3E3A9FC VA: 0x3E3A9FC
	internal bool <SetCardItems>b__1(ProfileOverviewCardData x) { }
}
