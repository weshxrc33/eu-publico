// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2GameAssistTodayBattleReportRankChartController : UIBaseController // TypeDefIndex: 22604
{

	// Fields
	private UILobbyV2GameAssistTodayBattleReportRankChartView m_View; // 0xB0
	private readonly List<UILobbyV2GameAssistTodayBattleReportRankChartController.RankChartRecord> m_RankData; // 0xB8
	private readonly List<Vector2> m_BasePoints; // 0xC0
	private readonly List<Vector2> m_Points; // 0xC8
	private readonly List<GameObject> m_DynamicNodes; // 0xD0
	private readonly List<UILabel> m_TimeLabels; // 0xD8
	private readonly List<UILobbyV2GameAssistTodayBattleReportRankChartAxisItemController> m_AxisItemCtrls; // 0xE0
	private readonly List<UILobbyV2GameAssistTodayBattleReportRankChartPointItemController> m_PointItemCtrls; // 0xE8
	private readonly List<UIWidget> m_GridLineWidgets; // 0xF0
	private Mesh m_ShadowMesh; // 0xF8
	private bool m_IsBR; // 0x100
	private float m_ContentWidth; // 0x104
	private float m_AxisMinChartValue; // 0x108
	private float m_AxisMaxChartValue; // 0x10C
	private float m_AxisBaseChartValue; // 0x110
	private float m_AxisStepChartValue; // 0x114
	private UIModelLadderMatch m_ModelLadderMatch; // 0x118
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0x120
	private int m_MinAxisStepScore; // 0x128
	private int m_MinCSAxisStepScore; // 0x12C
	private const int YAxisMaxNum = 4;
	private const int MaxPointCount = 20;
	private const int DefaultVisiblePointCount = 9;
	private const int DefaultMinAxisStepScore = 50;
	private const int DefaultMinCSAxisStepScore = 1;
	private const int MaxCSAxisStarValue = 999;
	private const int BRRankMinAxisScore = 1000;
	private const float LineWidth = 0.005;
	private static readonly Color ChartBgColor; // 0x0
	private static readonly Color LineColor; // 0x10

	// Methods

	// RVA: 0x3B8C75C Offset: 0x3B8C75C VA: 0x3B8C75C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B8C810 Offset: 0x3B8C810 VA: 0x3B8C810 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B8CEC8 Offset: 0x3B8CEC8 VA: 0x3B8CEC8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3B8985C Offset: 0x3B8985C VA: 0x3B8985C
	public void SetMode(bool isBR) { }

	// RVA: 0x3B8A468 Offset: 0x3B8A468 VA: 0x3B8A468
	public void SetViewData(List<UILobbyV2GameAssistTodayBattleReportRankChartController.RankChartRecord> dataList, bool isBR, uint brMinCalibration, uint csMinCalibration) { }

	// RVA: 0x3B8D1C8 Offset: 0x3B8D1C8 VA: 0x3B8D1C8
	private int GetMinAxisStepScore(uint calibration, int defaultValue) { }

	// RVA: 0x3B8D248 Offset: 0x3B8D248 VA: 0x3B8D248
	private void Draw() { }

	// RVA: 0x3B8CAB0 Offset: 0x3B8CAB0 VA: 0x3B8CAB0
	private void PrepareTemplates() { }

	// RVA: 0x3B8CBD0 Offset: 0x3B8CBD0 VA: 0x3B8CBD0
	private void SetupChartVisualStyle() { }

	// RVA: 0x3B8E10C Offset: 0x3B8E10C VA: 0x3B8E10C
	private void InitGridLines() { }

	// RVA: 0x3B8D384 Offset: 0x3B8D384 VA: 0x3B8D384
	private void DrawAxis() { }

	// RVA: 0x3B8E5FC Offset: 0x3B8E5FC VA: 0x3B8E5FC
	private void RefreshAxisRange(int minChartValue, int maxChartValue) { }

	// RVA: 0x3B8E81C Offset: 0x3B8E81C VA: 0x3B8E81C
	private void DrawYAxis(float topY, float stepY) { }

	// RVA: 0x3B8ED84 Offset: 0x3B8ED84 VA: 0x3B8ED84
	private void RefreshGridLines(float topY, float stepY) { }

	// RVA: 0x3B8F380 Offset: 0x3B8F380 VA: 0x3B8F380
	private string FormatAxisValue(int axisChartValue) { }

	// RVA: 0x3B8D774 Offset: 0x3B8D774 VA: 0x3B8D774
	private void DrawLine() { }

	// RVA: 0x3B8F4B0 Offset: 0x3B8F4B0 VA: 0x3B8F4B0
	private void RefreshLine() { }

	// RVA: 0x3B8F724 Offset: 0x3B8F724 VA: 0x3B8F724
	private void DrawShadow() { }

	// RVA: 0x3B8F888 Offset: 0x3B8F888 VA: 0x3B8F888
	private void RefreshShadow() { }

	// RVA: 0x3B8D7D4 Offset: 0x3B8D7D4 VA: 0x3B8D7D4
	private void DrawChartPointItems() { }

	// RVA: 0x3B8FEB8 Offset: 0x3B8FEB8 VA: 0x3B8FEB8
	private bool ShouldShowPointRankIcon(int index) { }

	// RVA: 0x3B8E574 Offset: 0x3B8E574 VA: 0x3B8E574
	private int GetChartValue(UILobbyV2GameAssistTodayBattleReportRankChartController.RankChartRecord rankData) { }

	// RVA: 0x3B90888 Offset: 0x3B90888 VA: 0x3B90888
	private int GetRankIconChartValue(UILobbyV2GameAssistTodayBattleReportRankChartController.RankChartRecord rankData) { }

	// RVA: 0x3B8FE48 Offset: 0x3B8FE48 VA: 0x3B8FE48
	private int GetCSRank(UILobbyV2GameAssistTodayBattleReportRankChartController.RankChartRecord rankData) { }

	// RVA: 0x3B8F0EC Offset: 0x3B8F0EC VA: 0x3B8F0EC
	private int GetCSRankByRankPoint(int csRankPoint) { }

	// RVA: 0x3B8F214 Offset: 0x3B8F214 VA: 0x3B8F214
	private int GetCSAxisMaxChartValue(int csRankPoint, int csRank = 0) { }

	// RVA: 0x3B909A8 Offset: 0x3B909A8 VA: 0x3B909A8
	private int GetCSAxisStarValue(int csRankPoint, int csRank) { }

	// RVA: 0x3B8F2DC Offset: 0x3B8F2DC VA: 0x3B8F2DC
	private int GetCSAxisChartValueByStarValue(int csRankStar, int csRank) { }

	// RVA: 0x3B90A60 Offset: 0x3B90A60 VA: 0x3B90A60
	private int GetCSAxisChartValueBase(int csRank) { }

	// RVA: 0x3B901C4 Offset: 0x3B901C4 VA: 0x3B901C4
	private EHighLightPlayType GetPointHighlightType(int index) { }

	// RVA: 0x3B8DB38 Offset: 0x3B8DB38 VA: 0x3B8DB38
	private void DrawXAxis() { }

	// RVA: 0x3B90B74 Offset: 0x3B90B74 VA: 0x3B90B74
	private void RefreshDisplayedPoints() { }

	// RVA: 0x3B8F028 Offset: 0x3B8F028 VA: 0x3B8F028
	private void RefreshChartContent() { }

	// RVA: 0x3B8DEF0 Offset: 0x3B8DEF0 VA: 0x3B8DEF0
	private void RefreshScrollView() { }

	// RVA: 0x3B90D10 Offset: 0x3B90D10 VA: 0x3B90D10
	private bool CanScrollToTail() { }

	// RVA: 0x3B8A7EC Offset: 0x3B8A7EC VA: 0x3B8A7EC
	public float GetLeftAlignOffset(Transform chartLeftAnchor) { }

	// RVA: 0x3B90910 Offset: 0x3B90910 VA: 0x3B90910
	private ResourceID GetAxisRankIconRes(int value) { }

	// RVA: 0x3B8CFF0 Offset: 0x3B8CFF0 VA: 0x3B8CFF0
	private void ClearDynamicNodes() { }

	// RVA: 0x3B8CD00 Offset: 0x3B8CD00 VA: 0x3B8CD00
	private void ClearChartVisualState() { }

	// RVA: -1 Offset: -1
	private void ClearItemControllers<T>(List<T> controllers) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DD3E4 Offset: 0x79DD3E4 VA: 0x79DD3E4
	|-UILobbyV2GameAssistTodayBattleReportRankChartController.ClearItemControllers<object>
	*/

	// RVA: 0x3B90DA0 Offset: 0x3B90DA0 VA: 0x3B90DA0
	public void .ctor() { }

	// RVA: 0x3B91060 Offset: 0x3B91060 VA: 0x3B91060
	private static void .cctor() { }

	// RVA: 0x3B910D4 Offset: 0x3B910D4 VA: 0x3B910D4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B910DC Offset: 0x3B910DC VA: 0x3B910DC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class RankChartRecord // TypeDefIndex: 22601
{

	// Fields
	[CompilerGenerated]
	private int <BRScore>k__BackingField; // 0x10
	[CompilerGenerated]
	private int <Change>k__BackingField; // 0x14
	[CompilerGenerated]
	private int <CSRankPoint>k__BackingField; // 0x18
	[CompilerGenerated]
	private int <CSRank>k__BackingField; // 0x1C
	[CompilerGenerated]
	private int <CSRankStar>k__BackingField; // 0x20
	[CompilerGenerated]
	private bool <HasCSRankData>k__BackingField; // 0x24
	[CompilerGenerated]
	private string <TimeText>k__BackingField; // 0x28
	[CompilerGenerated]
	private bool <HasHighlight>k__BackingField; // 0x30
	[CompilerGenerated]
	private bool <IsInitial>k__BackingField; // 0x31
	[CompilerGenerated]
	private EHighLightPlayType <HighlightType>k__BackingField; // 0x34

	// Properties
	public int BRScore { get; set; }
	public int Change { get; set; }
	public int CSRankPoint { get; set; }
	public int CSRank { get; set; }
	public int CSRankStar { get; set; }
	public bool HasCSRankData { get; set; }
	public string TimeText { get; set; }
	public bool HasHighlight { get; set; }
	public bool IsInitial { get; set; }
	public EHighLightPlayType HighlightType { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x3B910E4 Offset: 0x3B910E4 VA: 0x3B910E4
	public int get_BRScore() { }

	[CompilerGenerated]
	// RVA: 0x3B910EC Offset: 0x3B910EC VA: 0x3B910EC
	private void set_BRScore(int value) { }

	[CompilerGenerated]
	// RVA: 0x3B910F4 Offset: 0x3B910F4 VA: 0x3B910F4
	public int get_Change() { }

	[CompilerGenerated]
	// RVA: 0x3B910FC Offset: 0x3B910FC VA: 0x3B910FC
	private void set_Change(int value) { }

	[CompilerGenerated]
	// RVA: 0x3B91104 Offset: 0x3B91104 VA: 0x3B91104
	public int get_CSRankPoint() { }

	[CompilerGenerated]
	// RVA: 0x3B9110C Offset: 0x3B9110C VA: 0x3B9110C
	private void set_CSRankPoint(int value) { }

	[CompilerGenerated]
	// RVA: 0x3B91114 Offset: 0x3B91114 VA: 0x3B91114
	public int get_CSRank() { }

	[CompilerGenerated]
	// RVA: 0x3B9111C Offset: 0x3B9111C VA: 0x3B9111C
	private void set_CSRank(int value) { }

	[CompilerGenerated]
	// RVA: 0x3B91124 Offset: 0x3B91124 VA: 0x3B91124
	public int get_CSRankStar() { }

	[CompilerGenerated]
	// RVA: 0x3B9112C Offset: 0x3B9112C VA: 0x3B9112C
	private void set_CSRankStar(int value) { }

	[CompilerGenerated]
	// RVA: 0x3B91134 Offset: 0x3B91134 VA: 0x3B91134
	public bool get_HasCSRankData() { }

	[CompilerGenerated]
	// RVA: 0x3B9113C Offset: 0x3B9113C VA: 0x3B9113C
	private void set_HasCSRankData(bool value) { }

	[CompilerGenerated]
	// RVA: 0x3B91144 Offset: 0x3B91144 VA: 0x3B91144
	public string get_TimeText() { }

	[CompilerGenerated]
	// RVA: 0x3B9114C Offset: 0x3B9114C VA: 0x3B9114C
	private void set_TimeText(string value) { }

	[CompilerGenerated]
	// RVA: 0x3B91154 Offset: 0x3B91154 VA: 0x3B91154
	public bool get_HasHighlight() { }

	[CompilerGenerated]
	// RVA: 0x3B9115C Offset: 0x3B9115C VA: 0x3B9115C
	private void set_HasHighlight(bool value) { }

	[CompilerGenerated]
	// RVA: 0x3B91164 Offset: 0x3B91164 VA: 0x3B91164
	public bool get_IsInitial() { }

	[CompilerGenerated]
	// RVA: 0x3B9116C Offset: 0x3B9116C VA: 0x3B9116C
	private void set_IsInitial(bool value) { }

	[CompilerGenerated]
	// RVA: 0x3B91174 Offset: 0x3B91174 VA: 0x3B91174
	public EHighLightPlayType get_HighlightType() { }

	[CompilerGenerated]
	// RVA: 0x3B9117C Offset: 0x3B9117C VA: 0x3B9117C
	private void set_HighlightType(EHighLightPlayType value) { }

	// RVA: 0x3B91184 Offset: 0x3B91184 VA: 0x3B91184
	private void .ctor(int brScore, int change, int csRankPoint, int csRank, int csRankStar, string timeText, bool isInitial, EHighLightPlayType highlightType) { }

	// RVA: 0x3B91224 Offset: 0x3B91224 VA: 0x3B91224
	public static UILobbyV2GameAssistTodayBattleReportRankChartController.RankChartRecord CreateBR(int brScore, int change, string timeText, EHighLightPlayType highlightType = 0) { }

	// RVA: 0x3B91318 Offset: 0x3B91318 VA: 0x3B91318
	public static UILobbyV2GameAssistTodayBattleReportRankChartController.RankChartRecord CreateCS(int csRankPoint, int csRank, int csRankStar, int change, string timeText, EHighLightPlayType highlightType = 0) { }

	// RVA: 0x3B91434 Offset: 0x3B91434 VA: 0x3B91434
	public static UILobbyV2GameAssistTodayBattleReportRankChartController.RankChartRecord CreateBRInitial(int brScore, string timeText) { }

	// RVA: 0x3B91508 Offset: 0x3B91508 VA: 0x3B91508
	public static UILobbyV2GameAssistTodayBattleReportRankChartController.RankChartRecord CreateCSInitial(int csRankPoint, string timeText) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Linear // TypeDefIndex: 22602
{

	// Fields
	private float m_K; // 0x10
	private float m_B; // 0x14

	// Methods

	// RVA: 0x3B915DC Offset: 0x3B915DC VA: 0x3B915DC
	public void .ctor(float x1, float y1, float x2, float y2) { }

	// RVA: 0x3B9164C Offset: 0x3B9164C VA: 0x3B9164C
	public float GetY(float x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22603
{

	// Fields
	public static readonly UILobbyV2GameAssistTodayBattleReportRankChartController.<>c <>9; // 0x0
	public static Converter<Vector2, Vector3> <>9__48_0; // 0x8

	// Methods

	// RVA: 0x3B916C8 Offset: 0x3B916C8 VA: 0x3B916C8
	private static void .cctor() { }

	// RVA: 0x3B9172C Offset: 0x3B9172C VA: 0x3B9172C
	public void .ctor() { }

	// RVA: 0x3B91734 Offset: 0x3B91734 VA: 0x3B91734
	internal Vector3 <RefreshLine>b__48_0(Vector2 vector2) { }
}
