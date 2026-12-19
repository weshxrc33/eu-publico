// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2GameAssistTodayBattleReportRankChartPointItemController : UIBaseController // TypeDefIndex: 22605
{

	// Fields
	private UILobbyV2GameAssistTodayBattleReportRankChartPointItemView m_View; // 0xB0
	private UIModelLadderMatch m_ModelLadderMatch; // 0xB8
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0xC0
	private UIBRRankIconController m_BRRankIconCtrl; // 0xC8
	private UICSRankIconController m_CSRankIconCtrl; // 0xD0
	private bool m_HasHighlightIcon; // 0xD8
	private const int NormalPointSize = 6;
	private const float ItemGap = 2;
	private const float RankIconWidth = 24;
	private const float RankIconScale = 0.24;
	private const string CSStarIconName = "FF_UI_Rank_CS_star1";
	private static readonly Color PointColor; // 0x0
	private static readonly Color NormalChangeColor; // 0x10
	private static readonly Color PositiveHighlightColor; // 0x20
	private static readonly Color NegativeChangeColor; // 0x30

	// Methods

	// RVA: 0x3B9173C Offset: 0x3B9173C VA: 0x3B9173C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B917F0 Offset: 0x3B917F0 VA: 0x3B917F0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B91A24 Offset: 0x3B91A24 VA: 0x3B91A24 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3B902E4 Offset: 0x3B902E4 VA: 0x3B902E4
	public void SetViewData(bool isBR, int change, int brScore, int csRankPoint, bool isInitial, int csRank, bool showRankIcon, EHighLightPlayType highlightType) { }

	// RVA: 0x3B907C8 Offset: 0x3B907C8 VA: 0x3B907C8
	public void SetChartPointPosition(Vector2 point) { }

	// RVA: 0x3B91A88 Offset: 0x3B91A88 VA: 0x3B91A88
	private void RefreshRankIcon(bool isBR, int brScore, int csRankPoint, int csRank) { }

	// RVA: 0x3B92724 Offset: 0x3B92724 VA: 0x3B92724
	private int GetCSRankByRankPoint(int csRankPoint) { }

	// RVA: 0x3B92388 Offset: 0x3B92388 VA: 0x3B92388
	private Transform GetPointAnchorTransform() { }

	// RVA: 0x3B924F8 Offset: 0x3B924F8 VA: 0x3B924F8
	private int GetBRRankByRankPoint(int score) { }

	// RVA: 0x3B91F5C Offset: 0x3B91F5C VA: 0x3B91F5C
	private string FormatChangeValue(int value) { }

	// RVA: 0x3B92060 Offset: 0x3B92060 VA: 0x3B92060
	private Color GetChangeColor(int change, bool hasHighlightIcon) { }

	// RVA: 0x3B9217C Offset: 0x3B9217C VA: 0x3B9217C
	private void RefreshLabelLayout(bool isBR, bool hasRankIcon) { }

	// RVA: 0x3B91EF4 Offset: 0x3B91EF4 VA: 0x3B91EF4
	private void CloseRankIcons() { }

	// RVA: 0x3B9263C Offset: 0x3B9263C VA: 0x3B9263C
	private void CloseBRRankIcon() { }

	// RVA: 0x3B92410 Offset: 0x3B92410 VA: 0x3B92410
	private void CloseCSRankIcon() { }

	// RVA: 0x3B92798 Offset: 0x3B92798 VA: 0x3B92798
	public void .ctor() { }

	// RVA: 0x3B92820 Offset: 0x3B92820 VA: 0x3B92820
	private static void .cctor() { }

	// RVA: 0x3B928A0 Offset: 0x3B928A0 VA: 0x3B928A0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B928A8 Offset: 0x3B928A8 VA: 0x3B928A8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
