// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2GameAssistTodayBattleReportRankChartAxisItemController : UIBaseController // TypeDefIndex: 22600
{

	// Fields
	private UILobbyV2GameAssistTodayBattleReportRankChartAxisItemView m_View; // 0xB0
	private UIModelLadderMatch m_ModelLadderMatch; // 0xB8
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0xC0
	private UIBRRankIconController m_BRRankIconCtrl; // 0xC8
	private UICSRankIconController m_CSRankIconCtrl; // 0xD0
	private float m_ContentLeftBoundaryX; // 0xD8
	private const float LabelRightX = 56.5;
	private const float ItemGap = 2;
	private const float RankIconWidth = 18;
	private const float RankIconScale = 0.18;
	private const string CSStarIconName = "FF_UI_Rank_CS_star1";

	// Methods

	// RVA: 0x3B8B5AC Offset: 0x3B8B5AC VA: 0x3B8B5AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B8B660 Offset: 0x3B8B660 VA: 0x3B8B660 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B8B894 Offset: 0x3B8B894 VA: 0x3B8B894 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3B8B8F8 Offset: 0x3B8B8F8 VA: 0x3B8B8F8
	public void SetViewData(bool isBR, string valueText, int brScore, int csRankPoint, int csRank) { }

	// RVA: 0x3B8BF38 Offset: 0x3B8BF38 VA: 0x3B8BF38
	public float GetValueLabelPrintedWidth() { }

	// RVA: 0x3B8BFB0 Offset: 0x3B8BFB0 VA: 0x3B8BFB0
	public void RefreshLayoutByMaxLabelPrintedWidth(bool isBR, float maxLabelPrintedWidth) { }

	// RVA: 0x3B8C29C Offset: 0x3B8C29C VA: 0x3B8C29C
	public float GetLeftOverflow(float chartLeftAnchorLocalX) { }

	// RVA: 0x3B8BACC Offset: 0x3B8BACC VA: 0x3B8BACC
	private void RefreshRankIcon(bool isBR, int brScore, int csRankPoint, int csRank) { }

	// RVA: 0x3B8C650 Offset: 0x3B8C650 VA: 0x3B8C650
	private int GetCSRankByRankPoint(int csRankPoint) { }

	// RVA: 0x3B8C424 Offset: 0x3B8C424 VA: 0x3B8C424
	private int GetBRRankByRankPoint(int score) { }

	// RVA: 0x3B8C034 Offset: 0x3B8C034 VA: 0x3B8C034
	private void RefreshLayout(bool isBR, float maxLabelPrintedWidth) { }

	// RVA: 0x3B8C568 Offset: 0x3B8C568 VA: 0x3B8C568
	private void CloseBRRankIcon() { }

	// RVA: 0x3B8C33C Offset: 0x3B8C33C VA: 0x3B8C33C
	private void CloseCSRankIcon() { }

	// RVA: 0x3B8C6C4 Offset: 0x3B8C6C4 VA: 0x3B8C6C4
	public void .ctor() { }

	// RVA: 0x3B8C74C Offset: 0x3B8C74C VA: 0x3B8C74C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B8C754 Offset: 0x3B8C754 VA: 0x3B8C754
	public void <>iFixBaseProxy_OnUIDestory() { }
}
