// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2GameAssistTodayBattleReportItemController : UIBaseController, UITable2.IUITable2Item, IUIModelDataChangeObserver // TypeDefIndex: 22599
{

	// Fields
	private UILobbyV2GameAssistTodayBattleReportItemView m_View; // 0xB0
	private AssistTodayBattleReportInfo m_Info; // 0xB8
	private UILobbyV2GameAssistTodayBattleReportItemController.RankTypeTab m_RankTypeTab; // 0xC0
	private UILobbyV2GameAssistTodayBattleReportRankChartController m_RankChartCtrl; // 0xC8
	private UIModelGameAssistantIntroduction m_ModelGameAssistantIntroduction; // 0xD0
	private UIModelLeaderBoard m_ModelLeaderBoard; // 0xD8
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0xE0
	private UITable2 m_Table2; // 0xE8
	private UITable2.Item m_TableItem; // 0xF0
	private bool m_NeedRefreshDailyReviewOnNextUpdate; // 0xF8
	private Vector3 m_ContainerOriginLocalPosition; // 0xFC
	private Vector3 m_RankChartOriginLocalPosition; // 0x108
	private Vector3 m_DailyRankRootOriginLocalPosition; // 0x114
	private const int TODAY_BATTLE_REPORT_HEIGHT = 220;
	private const int TODAY_BATTLE_REPORT_EMPTY_HEIGHT = 166;
	private const int DAILY_RANK_HEIGHT = 86;

	// Methods

	// RVA: 0x3B88AF0 Offset: 0x3B88AF0 VA: 0x3B88AF0
	public static int GetItemHeight(bool hasData, bool showDailyRank) { }

	// RVA: 0x3B88B68 Offset: 0x3B88B68 VA: 0x3B88B68
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B88C1C Offset: 0x3B88C1C VA: 0x3B88C1C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B88FAC Offset: 0x3B88FAC VA: 0x3B88FAC
	private void InitRankChart() { }

	// RVA: 0x3B890CC Offset: 0x3B890CC VA: 0x3B890CC
	private void InitRankTypeTab() { }

	// RVA: 0x3B89380 Offset: 0x3B89380 VA: 0x3B89380 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3B89538 Offset: 0x3B89538 VA: 0x3B89538
	private void OnBRTabClick() { }

	// RVA: 0x3B897E8 Offset: 0x3B897E8 VA: 0x3B897E8
	private void OnCSTabClick() { }

	// RVA: 0x3B89230 Offset: 0x3B89230 VA: 0x3B89230
	private void SelectRankTypeTab(UILobbyV2GameAssistTodayBattleReportItemController.RankTypeTab rankTypeTab) { }

	// RVA: 0x3B898C4 Offset: 0x3B898C4 VA: 0x3B898C4
	private void SetViewData(object data, int index) { }

	// RVA: 0x3B89CA0 Offset: 0x3B89CA0 VA: 0x3B89CA0 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x3B89D34 Offset: 0x3B89D34 VA: 0x3B89D34 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x3B89DCC Offset: 0x3B89DCC VA: 0x3B89DCC Slot: 61
	public virtual void SetTable2Visible(bool visible) { }

	// RVA: 0x3B89640 Offset: 0x3B89640 VA: 0x3B89640
	private void RefreshDailyReviewViewState() { }

	// RVA: 0x3B895AC Offset: 0x3B895AC VA: 0x3B895AC
	private void RequestDailyRank() { }

	// RVA: 0x3B8A980 Offset: 0x3B8A980 VA: 0x3B8A980
	private bool IsDailyRankClosed() { }

	[IDTag(1)]
	// RVA: 0x3B8AA0C Offset: 0x3B8AA0C VA: 0x3B8AA0C
	private void RefreshDailyRank() { }

	[IDTag(0)]
	// RVA: 0x3B89F04 Offset: 0x3B89F04 VA: 0x3B89F04
	private void RefreshDailyRank(bool hasData) { }

	// RVA: 0x3B8AE40 Offset: 0x3B8AE40 VA: 0x3B8AE40
	private void OnDailyRankClick() { }

	// RVA: 0x3B8B2B4 Offset: 0x3B8B2B4 VA: 0x3B8B2B4 Slot: 59
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3B8B434 Offset: 0x3B8B434 VA: 0x3B8B434 Slot: 60
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3B8AA84 Offset: 0x3B8AA84 VA: 0x3B8AA84
	private void UpdateTableItemHeight(bool hasData) { }

	// RVA: 0x3B89E48 Offset: 0x3B89E48 VA: 0x3B89E48
	private bool HasDailyReviewData(UILobbyV2GameAssistTodayBattleReportItemController.RankTypeTab rankTypeTab) { }

	// RVA: 0x3B89C30 Offset: 0x3B89C30 VA: 0x3B89C30
	private UILobbyV2GameAssistTodayBattleReportItemController.RankTypeTab GetDefaultRankTypeTab() { }

	// RVA: 0x3B8A39C Offset: 0x3B8A39C VA: 0x3B8A39C
	private UIModelGameAssistantIntroduction.DailyReportRankChartAdapterResult GetChartAdapterResult() { }

	// RVA: 0x3B8B4F0 Offset: 0x3B8B4F0 VA: 0x3B8B4F0
	public void .ctor() { }

	// RVA: 0x3B8B578 Offset: 0x3B8B578 VA: 0x3B8B578
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B8B580 Offset: 0x3B8B580 VA: 0x3B8B580
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum RankTypeTab // TypeDefIndex: 22597
{

	// Fields
	public int value__; // 0x0
	public const UILobbyV2GameAssistTodayBattleReportItemController.RankTypeTab BR = 0;
	public const UILobbyV2GameAssistTodayBattleReportItemController.RankTypeTab CS = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_0 // TypeDefIndex: 22598
{

	// Fields
	public ulong accountID; // 0x10

	// Methods

	// RVA: 0x3B8AA7C Offset: 0x3B8AA7C VA: 0x3B8AA7C
	public void .ctor() { }

	// RVA: 0x3B8B588 Offset: 0x3B8B588 VA: 0x3B8B588
	internal bool <RefreshDailyRank>b__0(LeaderBoardInfo info) { }
}
