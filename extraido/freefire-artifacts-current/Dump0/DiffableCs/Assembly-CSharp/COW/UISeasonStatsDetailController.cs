// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UISeasonStatsDetailController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 23450
{

	// Fields
	private UISeasonStatsDetailView m_View; // 0x128
	private JAOINJHFCPM m_MatchMode; // 0x130
	private UIModelPeriodicLadderMatch m_ModelLadderMatchPeriodic; // 0x138
	private List<SeasonStatsData> m_StatsDataList; // 0x140
	private UIModelLadderMatch m_ModelBRLadderMatch; // 0x148
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0x150
	private UIModelPeriodicLadderMatch m_ModelLadderPeriodic; // 0x158
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournamentLadderMatch; // 0x160
	private UIModelSeasonYear m_ModelSeasonYear; // 0x168
	private EShareLadderIconType m_ShareLadderIconType; // 0x170
	private UISeasonStatsDetailItemController m_ItemCtrl; // 0x178
	private UISeasonStatsDetailInfoItemController m_InfoItemCtrl; // 0x180
	private UIStandardTabRemakeController m_LeftTabCtrl; // 0x188
	private List<StandardTabItemViewData> m_LeftTabDataList; // 0x190
	private UIStandardTopTabController m_TopTabCtrl; // 0x198
	private List<StandardTopTabItemViewData> m_TopTabDataList; // 0x1A0
	private uint m_BRSeasonYearId; // 0x1A8
	private uint m_CSSeasonYearId; // 0x1AC
	private bool m_CSPeakInfoNotified; // 0x1B0
	private bool m_CSPeakStatsNotified; // 0x1B1
	private bool m_CSPeakHistoryNotified; // 0x1B2
	private Vector3 m_HistorySeasonDataNoticeOriPos; // 0x1B4
	private int m_Index; // 0x1C0

	// Methods

	// RVA: 0x3F91A08 Offset: 0x3F91A08 VA: 0x3F91A08
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F91AB4 Offset: 0x3F91AB4 VA: 0x3F91AB4 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3F91EC8 Offset: 0x3F91EC8 VA: 0x3F91EC8 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3F91F84 Offset: 0x3F91F84 VA: 0x3F91F84 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F93120 Offset: 0x3F93120 VA: 0x3F93120 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x3F934CC Offset: 0x3F934CC VA: 0x3F934CC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3F923B0 Offset: 0x3F923B0 VA: 0x3F923B0
	private void InitTopTab() { }

	// RVA: 0x3F928FC Offset: 0x3F928FC VA: 0x3F928FC
	private void InitLeftTab() { }

	// RVA: 0x3F9359C Offset: 0x3F9359C VA: 0x3F9359C
	private void OnTopTabClick(int index) { }

	// RVA: 0x3F93E4C Offset: 0x3F93E4C VA: 0x3F93E4C
	private void OnLeftTabClick(int index) { }

	// RVA: 0x3F94044 Offset: 0x3F94044 VA: 0x3F94044
	private void SetStatsData() { }

	// RVA: 0x3F92E5C Offset: 0x3F92E5C VA: 0x3F92E5C
	private void InitSeasonStatsItemTemplate() { }

	// RVA: 0x3F94D30 Offset: 0x3F94D30 VA: 0x3F94D30
	private void SetStatsItems() { }

	// RVA: 0x3F91D98 Offset: 0x3F91D98 VA: 0x3F91D98
	private void RefreshUI() { }

	// RVA: 0x3F950A4 Offset: 0x3F950A4 VA: 0x3F950A4
	private void OnDetailInfoOpen(int index) { }

	// RVA: 0x3F954D4 Offset: 0x3F954D4 VA: 0x3F954D4
	private void PlayItemAnim() { }

	// RVA: 0x3F958AC Offset: 0x3F958AC VA: 0x3F958AC
	private void OnDetailInfoScreenShot(int index) { }

	// RVA: 0x3F95D84 Offset: 0x3F95D84 VA: 0x3F95D84 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x3F961B0 Offset: 0x3F961B0 VA: 0x3F961B0 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x3F96368 Offset: 0x3F96368 VA: 0x3F96368
	private void OnClickBtnClose() { }

	// RVA: 0x3F93434 Offset: 0x3F93434 VA: 0x3F93434
	private bool CanShowPeriodicRank() { }

	// RVA: 0x3F92F90 Offset: 0x3F92F90 VA: 0x3F92F90
	private void RefreshScrollPos() { }

	// RVA: 0x3F96428 Offset: 0x3F96428 VA: 0x3F96428
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3F9659C Offset: 0x3F9659C VA: 0x3F9659C
	private UITable2.IUITable2Item <InitSeasonStatsItemTemplate>b__33_0() { }

	[CompilerGenerated]
	// RVA: 0x3F96650 Offset: 0x3F96650 VA: 0x3F96650
	private UITable2.IUITable2Item <InitSeasonStatsItemTemplate>b__33_1() { }

	// RVA: 0x3F96704 Offset: 0x3F96704 VA: 0x3F96704
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F9670C Offset: 0x3F9670C VA: 0x3F9670C
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x3F96714 Offset: 0x3F96714 VA: 0x3F96714
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3F9671C Offset: 0x3F9671C VA: 0x3F9671C
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x3F96724 Offset: 0x3F96724 VA: 0x3F96724
	public void <>iFixBaseProxy_AfterScreenshot() { }
}
