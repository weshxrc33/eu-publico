// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILadderMatchSeasonCertificationRulePopupController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 22431
{

	// Fields
	private const float AxisMinRating = 0;
	private const float AxisMaxRating = 15;
	private Color m_CountedColor; // 0xF0
	private Color m_ExcludedColor; // 0x100
	private readonly Color m_NoMedalColor; // 0x110
	private UILadderMatchSeasonCertificationRulePopupView m_View; // 0x120
	private UIModelLadderMatch m_ModelLadderMatch; // 0x128
	private JAOINJHFCPM m_MatchMode; // 0x130
	private List<GameObject> m_DynamicNodes; // 0x138
	private List<Vector2> m_ChartPoints; // 0x140
	private List<bool> m_IsExcluded; // 0x148
	private int m_MatchCount; // 0x150
	private List<UILadderMatchSeasonCertificationMedalController> m_RankMedalCtrls; // 0x158
	private UILadderMatchSeasonCertificationPointsController m_AvgPointsCtrl; // 0x160
	private UILadderMatchSeasonCertificationPointsController m_BestPointsCtrl; // 0x168
	private const float ScreenshotPosX = 313;
	private const float ScreenshotPosY = 0;
	private Vector3 m_OriginalLocalPos; // 0x170
	private bool m_IsInGame; // 0x17C

	// Methods

	// RVA: 0x3ABBBA0 Offset: 0x3ABBBA0 VA: 0x3ABBBA0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3ABBC54 Offset: 0x3ABBC54 VA: 0x3ABBC54 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3ABC3A8 Offset: 0x3ABC3A8 VA: 0x3ABC3A8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3ABADF0 Offset: 0x3ABADF0 VA: 0x3ABADF0
	public void SetViewData(JAOINJHFCPM matchMode) { }

	// RVA: 0x3ABC238 Offset: 0x3ABC238 VA: 0x3ABC238
	private void HideStaticXAxisLabels() { }

	// RVA: 0x3ABC420 Offset: 0x3ABC420 VA: 0x3ABC420
	private void RefreshAll() { }

	// RVA: 0x3ABC5AC Offset: 0x3ABC5AC VA: 0x3ABC5AC
	private void RefreshStaticTexts() { }

	// RVA: 0x3ABE36C Offset: 0x3ABE36C VA: 0x3ABE36C
	private Vector2 GetChartPointPosition(int index, float rating) { }

	// RVA: 0x3ABCA40 Offset: 0x3ABCA40 VA: 0x3ABCA40
	private void BuildChartPoints() { }

	// RVA: 0x3ABE4B4 Offset: 0x3ABE4B4 VA: 0x3ABE4B4
	private int GetAxisSlotCount() { }

	// RVA: 0x3ABCD44 Offset: 0x3ABCD44 VA: 0x3ABCD44
	private void DrawXAxis() { }

	// RVA: 0x3ABCF38 Offset: 0x3ABCF38 VA: 0x3ABCF38
	private void DrawChartLines() { }

	// RVA: 0x3ABD2A0 Offset: 0x3ABD2A0 VA: 0x3ABD2A0
	private void DrawChartPoints() { }

	// RVA: 0x3ABD68C Offset: 0x3ABD68C VA: 0x3ABD68C
	private void RefreshScoreLabels() { }

	// RVA: 0x3ABDA68 Offset: 0x3ABDA68 VA: 0x3ABDA68
	private void RefreshMedalRequirements() { }

	// RVA: 0x3ABDD90 Offset: 0x3ABDD90 VA: 0x3ABDD90
	private void RefreshRankCells() { }

	// RVA: 0x3ABE1B8 Offset: 0x3ABE1B8 VA: 0x3ABE1B8
	private void RefreshShowMedalToggle() { }

	// RVA: 0x3ABE7DC Offset: 0x3ABE7DC VA: 0x3ABE7DC Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3ABE8B8 Offset: 0x3ABE8B8 VA: 0x3ABE8B8 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3ABE764 Offset: 0x3ABE764 VA: 0x3ABE764
	private string FormatRating(float rating) { }

	// RVA: 0x3ABE528 Offset: 0x3ABE528 VA: 0x3ABE528
	private GameObject CloneTemplate(GameObject template, Transform parent) { }

	// RVA: 0x3ABE944 Offset: 0x3ABE944 VA: 0x3ABE944
	private void OnMaskBtnClick() { }

	// RVA: 0x3ABE9A8 Offset: 0x3ABE9A8 VA: 0x3ABE9A8
	private void OnShowMedalBtnClick() { }

	// RVA: 0x3ABEB34 Offset: 0x3ABEB34 VA: 0x3ABEB34
	private void OnShareBtnClick() { }

	// RVA: 0x3ABECA4 Offset: 0x3ABECA4 VA: 0x3ABECA4 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x3ABEDF0 Offset: 0x3ABEDF0 VA: 0x3ABEDF0
	private float GetScreenshotPosX() { }

	// RVA: 0x3ABEFF0 Offset: 0x3ABEFF0 VA: 0x3ABEFF0 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x3ABF1CC Offset: 0x3ABF1CC VA: 0x3ABF1CC
	public void .ctor() { }

	// RVA: 0x3ABF37C Offset: 0x3ABF37C VA: 0x3ABF37C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3ABF384 Offset: 0x3ABF384 VA: 0x3ABF384
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3ABF38C Offset: 0x3ABF38C VA: 0x3ABF38C
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x3ABF394 Offset: 0x3ABF394 VA: 0x3ABF394
	public void <>iFixBaseProxy_AfterScreenshot() { }
}
