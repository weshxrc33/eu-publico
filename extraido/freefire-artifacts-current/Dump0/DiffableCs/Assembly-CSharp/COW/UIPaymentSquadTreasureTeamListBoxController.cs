// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPaymentSquadTreasureTeamListBoxController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 16831
{

	// Fields
	private UIPaymentSquadTreasureTeamListBoxView m_View; // 0xB0
	private ESquadTreasureTeamListType m_TeamListType; // 0xB8
	private UIModelSquadTreasure m_ModelSquadTreasure; // 0xC0
	private UIModelQRCode m_ModelQRCode; // 0xC8
	private UIPaymentSuqadTreasureCodeInputWindowController m_CodeInputWindow; // 0xD0
	private List<UIPaymentSquadTreasureInviteItemController> m_InviteItemList; // 0xD8
	private ulong m_LastRefreshTime; // 0xE0
	private const int QUICK_JOIN_GUIDE_DEPTH = 30;
	private const ulong QUICK_JOIN_CD = 10;
	private uint m_CurrentHistoryPageIndex; // 0xE8
	private const float HISTORY_BOTTOM_HEIGHT = 50;
	private bool m_IsHistoryScrollViewAdjusted; // 0xEC
	private Vector3 m_OriginalHistoryLocalPosition; // 0xF0
	private bool m_IsShowingThreeTabs; // 0xFC
	private const float THREE_TABS_GRID_CELL_WIDTH = 190;
	private const float THREE_TABS_GRID_CELL_HEIGHT = 50;
	private const int THREE_TABS_WIDGET_WIDTH = 185;
	private const int THREE_TABS_WIDGET_HEIGHT = 42;
	private const int THREE_TABS_BG_WIDTH = 188;
	private const int THREE_TABS_BG_HEIGHT = 42;
	private const float THREE_TABS_GRID_POS_X = -165;
	private const float THREE_TABS_GRID_POS_Y = -26;
	private const float TWO_TABS_GRID_CELL_WIDTH = 288;
	private const float TWO_TABS_GRID_CELL_HEIGHT = 50;
	private const int TWO_TABS_WIDGET_WIDTH = 280;
	private const int TWO_TABS_WIDGET_HEIGHT = 42;
	private const int TWO_TABS_BG_WIDTH = 282;
	private const int TWO_TABS_BG_HEIGHT = 42;
	private const float TWO_TABS_GRID_POS_X = -117;
	private const float TWO_TABS_GRID_POS_Y = -26;

	// Methods

	// RVA: 0x1F57ACC Offset: 0x1F57ACC VA: 0x1F57ACC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F57B80 Offset: 0x1F57B80 VA: 0x1F57B80 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F58FB4 Offset: 0x1F58FB4 VA: 0x1F58FB4 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1F5A230 Offset: 0x1F5A230 VA: 0x1F5A230 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1F5A2BC Offset: 0x1F5A2BC VA: 0x1F5A2BC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1F5A33C Offset: 0x1F5A33C VA: 0x1F5A33C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1F5A65C Offset: 0x1F5A65C VA: 0x1F5A65C Slot: 39
	public override void Show() { }

	// RVA: 0x1F5A8FC Offset: 0x1F5A8FC VA: 0x1F5A8FC
	public void SetViewData(ESquadTreasureTeamListType teamListType) { }

	// RVA: 0x1F57E20 Offset: 0x1F57E20 VA: 0x1F57E20
	private void InitEvent() { }

	// RVA: 0x1F582CC Offset: 0x1F582CC VA: 0x1F582CC
	private void InitTemplate() { }

	// RVA: 0x1F5AE8C Offset: 0x1F5AE8C VA: 0x1F5AE8C
	private void OnBtnMaskClick() { }

	// RVA: 0x1F5AA50 Offset: 0x1F5AA50 VA: 0x1F5AA50
	private void OnBtnTeamTabClick() { }

	// RVA: 0x1F5ABD4 Offset: 0x1F5ABD4 VA: 0x1F5ABD4
	private void OnBtnInviteTabClick() { }

	// RVA: 0x1F5AD30 Offset: 0x1F5AD30 VA: 0x1F5AD30
	private void OnBtnHistoryTabClick() { }

	// RVA: 0x1F5B0BC Offset: 0x1F5B0BC VA: 0x1F5B0BC
	private void OnBtnShowMoreClick() { }

	// RVA: 0x1F5B1E8 Offset: 0x1F5B1E8 VA: 0x1F5B1E8
	private void OnHistoryScrollViewMomentumMove() { }

	// RVA: 0x1F5B378 Offset: 0x1F5B378 VA: 0x1F5B378
	private void OnBtnRefreshClick() { }

	// RVA: 0x1F5B684 Offset: 0x1F5B684 VA: 0x1F5B684
	private void OnBntQRCodeClick() { }

	// RVA: 0x1F5B7DC Offset: 0x1F5B7DC VA: 0x1F5B7DC
	private void OnBtnTeamCodeClick() { }

	// RVA: 0x1F5BB74 Offset: 0x1F5BB74 VA: 0x1F5BB74
	private void OnGroupCodeEnter(object data) { }

	// RVA: 0x1F5BCD8 Offset: 0x1F5BCD8 VA: 0x1F5BCD8
	private void OnBtnQuickJoinClick() { }

	// RVA: 0x1F5854C Offset: 0x1F5854C VA: 0x1F5854C
	private void UpdateQuickJoinState() { }

	// RVA: 0x1F5AF00 Offset: 0x1F5AF00 VA: 0x1F5AF00
	private void RefreshView() { }

	// RVA: 0x1F5B00C Offset: 0x1F5B00C VA: 0x1F5B00C
	private void RefreshList() { }

	// RVA: 0x1F591E0 Offset: 0x1F591E0 VA: 0x1F591E0
	private void RefreshTeamList() { }

	// RVA: 0x1F5BEDC Offset: 0x1F5BEDC VA: 0x1F5BEDC
	private List<RecommendTopUpTeam> MergeAndDeduplicateTeamListsWithPriority(List<RecommendTopUpTeam> friendList, List<RecommendTopUpTeam> clanList) { }

	// RVA: 0x1F5C57C Offset: 0x1F5C57C VA: 0x1F5C57C
	private void SortTeamListByProgressAndId(List<RecommendTopUpTeam> list) { }

	// RVA: 0x1F5981C Offset: 0x1F5981C VA: 0x1F5981C
	private void RefreshFriendList() { }

	// RVA: 0x1F584A8 Offset: 0x1F584A8 VA: 0x1F584A8
	private void UpdateRefreshState(bool inCD = false) { }

	// RVA: 0x1F5A6D8 Offset: 0x1F5A6D8 VA: 0x1F5A6D8
	private void RefreshCountDownState() { }

	// RVA: 0x1F5A3D4 Offset: 0x1F5A3D4 VA: 0x1F5A3D4
	private void TryShowQuickJoinGuide() { }

	// RVA: 0x1F5C678 Offset: 0x1F5C678 VA: 0x1F5C678
	private void SetWidgetSize(UIWidget widget, int width, int height) { }

	// RVA: 0x1F587D0 Offset: 0x1F587D0 VA: 0x1F587D0
	private void RefreshTabLayout() { }

	// RVA: 0x1F5BE00 Offset: 0x1F5BE00 VA: 0x1F5BE00
	private void TryShowHistoryListFromCache() { }

	// RVA: 0x1F59D5C Offset: 0x1F59D5C VA: 0x1F59D5C
	private void RefreshHistoryList(bool newPage) { }

	// RVA: 0x1F5B170 Offset: 0x1F5B170 VA: 0x1F5B170
	private void RequestHistoryTeamsByIndex(uint pageIndex) { }

	// RVA: 0x1F5B260 Offset: 0x1F5B260 VA: 0x1F5B260
	private void UpdateShowMoreButton() { }

	// RVA: 0x1F5C7B4 Offset: 0x1F5C7B4 VA: 0x1F5C7B4
	private void RefreshHistoryScrollViewForBottom() { }

	// RVA: 0x1F5C92C Offset: 0x1F5C92C VA: 0x1F5C92C
	private bool IsHistoryScrollViewAtBottom() { }

	// RVA: 0x1F5CA7C Offset: 0x1F5CA7C VA: 0x1F5CA7C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1F5CB40 Offset: 0x1F5CB40 VA: 0x1F5CB40
	private UITable2.IUITable2Item <InitTemplate>b__39_0() { }

	[CompilerGenerated]
	// RVA: 0x1F5CC3C Offset: 0x1F5CC3C VA: 0x1F5CC3C
	private UITable2.IUITable2Item <InitTemplate>b__39_1() { }

	[CompilerGenerated]
	// RVA: 0x1F5CD38 Offset: 0x1F5CD38 VA: 0x1F5CD38
	private UITable2.IUITable2Item <InitTemplate>b__39_2() { }

	[CompilerGenerated]
	// RVA: 0x1F5CDEC Offset: 0x1F5CDEC VA: 0x1F5CDEC
	private UITable2.IUITable2Item <InitTemplate>b__39_3() { }

	[CompilerGenerated]
	// RVA: 0x1F5CEA0 Offset: 0x1F5CEA0 VA: 0x1F5CEA0
	private void <OnBtnRefreshClick>b__46_0() { }

	[CompilerGenerated]
	// RVA: 0x1F5CEA8 Offset: 0x1F5CEA8 VA: 0x1F5CEA8
	private void <UpdateQuickJoinState>b__51_0() { }

	[CompilerGenerated]
	// RVA: 0x1F5CEAC Offset: 0x1F5CEAC VA: 0x1F5CEAC
	private int <SortTeamListByProgressAndId>b__56_0(RecommendTopUpTeam a, RecommendTopUpTeam b) { }

	[CompilerGenerated]
	// RVA: 0x1F5CF94 Offset: 0x1F5CF94 VA: 0x1F5CF94
	private void <RefreshCountDownState>b__59_0() { }

	// RVA: 0x1F5CF9C Offset: 0x1F5CF9C VA: 0x1F5CF9C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F5CFA4 Offset: 0x1F5CFA4 VA: 0x1F5CFA4
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1F5CFAC Offset: 0x1F5CFAC VA: 0x1F5CFAC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x1F5CFB4 Offset: 0x1F5CFB4 VA: 0x1F5CFB4
	public void <>iFixBaseProxy_Show() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16830
{

	// Fields
	public static readonly UIPaymentSquadTreasureTeamListBoxController.<>c <>9; // 0x0
	public static Comparison<TopUpTeamInvitation> <>9__57_0; // 0x8
	public static Action <>9__60_0; // 0x10

	// Methods

	// RVA: 0x1F5CFBC Offset: 0x1F5CFBC VA: 0x1F5CFBC
	private static void .cctor() { }

	// RVA: 0x1F5D020 Offset: 0x1F5D020 VA: 0x1F5D020
	public void .ctor() { }

	// RVA: 0x1F5D028 Offset: 0x1F5D028 VA: 0x1F5D028
	internal int <RefreshFriendList>b__57_0(TopUpTeamInvitation a, TopUpTeamInvitation b) { }

	// RVA: 0x1F5D05C Offset: 0x1F5D05C VA: 0x1F5D05C
	internal void <TryShowQuickJoinGuide>b__60_0() { }
}
