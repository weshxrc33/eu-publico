// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSceneEditPaintPanelController : UIBaseController // TypeDefIndex: 21980
{

	// Fields
	private UIHudSceneEditPaintPanelView m_View; // 0xB0
	private SceneEditAgent mAgent; // 0xB8
	private SceneEditPaintTool mPaintTool; // 0xC0
	private UIToggleButton m_CurSelectedShapeBtn; // 0xC8
	private UIHudSceneEditCameraViewportController m_CameraViewportCtrl; // 0xD0
	private UISceneEditPaintStepAreaDrawController m_AreaDrawCtrl; // 0xD8
	private UISceneEditPaintStepIntervalAdjustController m_IntervalAdjustCtrl; // 0xE0
	private UISceneEditPaintStepItemPickController m_ItemPickCtrl; // 0xE8
	private Vector3 m_RaceStartPoint; // 0xF0
	private Vector3 m_RaceEndPoint; // 0xFC
	private UICommonGuideController m_ShapeSelectGuideCtrl; // 0x108

	// Properties
	private SceneEditAgent Agent { get; }
	private SceneEditPaintTool PaintTool { get; }

	// Methods

	// RVA: 0x38ABDC0 Offset: 0x38ABDC0 VA: 0x38ABDC0
	private SceneEditAgent get_Agent() { }

	// RVA: 0x38ABED0 Offset: 0x38ABED0 VA: 0x38ABED0
	private SceneEditPaintTool get_PaintTool() { }

	// RVA: 0x38ABFDC Offset: 0x38ABFDC VA: 0x38ABFDC
	public static ResourceID GetResourceID() { }

	// RVA: 0x38AC088 Offset: 0x38AC088 VA: 0x38AC088 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38ACF78 Offset: 0x38ACF78 VA: 0x38ACF78 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x38ACFDC Offset: 0x38ACFDC VA: 0x38ACFDC
	private bool DownloadOptionResIfNecessary() { }

	// RVA: 0x38AD08C Offset: 0x38AD08C VA: 0x38AD08C
	private void OnSolidOrHollowToggleClick(bool isSolid) { }

	// RVA: 0x38AD104 Offset: 0x38AD104 VA: 0x38AD104
	private void OnExitPaintModeClick() { }

	// RVA: 0x38AD374 Offset: 0x38AD374 VA: 0x38AD374
	private void OnPaintModeToggleSelected(UIToggleButton button) { }

	// RVA: 0x38AD5E8 Offset: 0x38AD5E8 VA: 0x38AD5E8
	private void OnRacePaintBtnClick() { }

	// RVA: 0x38AD670 Offset: 0x38AD670 VA: 0x38AD670
	private void OnPreviewTabSelect(SceneEditPaintTool.JIHPGEOENLD index) { }

	// RVA: 0x38AD710 Offset: 0x38AD710 VA: 0x38AD710
	private void OnPlanBtnClick() { }

	// RVA: 0x38AD8C0 Offset: 0x38AD8C0 VA: 0x38AD8C0
	private void OnQuitPaintBtnClick() { }

	// RVA: 0x38AD948 Offset: 0x38AD948 VA: 0x38AD948
	private void OnGenerateBtnClick() { }

	// RVA: 0x38ADBB0 Offset: 0x38ADBB0 VA: 0x38ADBB0
	private void OnEditBtnClick() { }

	// RVA: 0x38ADC20 Offset: 0x38ADC20 VA: 0x38ADC20
	private void OnFinishBtnClick() { }

	// RVA: 0x38ADE74 Offset: 0x38ADE74 VA: 0x38ADE74
	public void OnHidePaintPanel() { }

	// RVA: 0x38ADEE8 Offset: 0x38ADEE8 VA: 0x38ADEE8
	public void RefreshCtrlByPaintStyle() { }

	// RVA: 0x38AE484 Offset: 0x38AE484 VA: 0x38AE484
	public void RefreshCtrlByPaintState() { }

	// RVA: 0x38AEE78 Offset: 0x38AEE78 VA: 0x38AEE78
	private void ShowShapeSelectTutorial() { }

	// RVA: 0x38AEBF0 Offset: 0x38AEBF0 VA: 0x38AEBF0
	private void RefreshChildControllers() { }

	// RVA: 0x38AF378 Offset: 0x38AF378 VA: 0x38AF378
	public void RefreshCtrlByShape() { }

	// RVA: 0x38AF538 Offset: 0x38AF538 VA: 0x38AF538
	public void RefreshCtrlBySolidOrHollow() { }

	// RVA: 0x38AF8C8 Offset: 0x38AF8C8 VA: 0x38AF8C8
	public void RefreshCtrlByInterval() { }

	// RVA: 0x38AF9A0 Offset: 0x38AF9A0 VA: 0x38AF9A0
	public void SetStartAndEndPoint(Vector3 startPoint, Vector3 endPoint) { }

	// RVA: 0x38ACED8 Offset: 0x38ACED8 VA: 0x38ACED8
	public void ShowStartAndEndPoint(bool show) { }

	// RVA: 0x38AFA60 Offset: 0x38AFA60 VA: 0x38AFA60
	public void RefreshCtrlIndicators() { }

	// RVA: 0x38AFB38 Offset: 0x38AFB38 VA: 0x38AFB38
	public void RefreshCtrlByCloudMode() { }

	// RVA: 0x38AFECC Offset: 0x38AFECC VA: 0x38AFECC
	public void RefreshCtrlByBasicMode() { }

	// RVA: 0x38B00AC Offset: 0x38B00AC VA: 0x38B00AC
	public void RefreshCtrlByRaceMode() { }

	// RVA: 0x38B0428 Offset: 0x38B0428 VA: 0x38B0428
	public void RefreshCtrlByPrevieIndex() { }

	// RVA: 0x38AED30 Offset: 0x38AED30 VA: 0x38AED30
	private void RefreshGenerateBtnStatus() { }

	// RVA: 0x38AF5F8 Offset: 0x38AF5F8 VA: 0x38AF5F8
	private void RefreshIconSolidOrHollow() { }

	// RVA: 0x38AF1E0 Offset: 0x38AF1E0 VA: 0x38AF1E0
	private void RefreshThemePanel() { }

	// RVA: 0x38AE954 Offset: 0x38AE954 VA: 0x38AE954
	private void RefreshTips() { }

	// RVA: 0x38B0604 Offset: 0x38B0604 VA: 0x38B0604
	public void RefreshAearWarning(bool active) { }

	// RVA: 0x38B06C8 Offset: 0x38B06C8 VA: 0x38B06C8
	public void RefreshGenerateRemind(bool remind, bool confirm) { }

	// RVA: 0x38B07B0 Offset: 0x38B07B0 VA: 0x38B07B0
	private void OnAreaPaintStepSelect(bool isselected) { }

	// RVA: 0x38B08B8 Offset: 0x38B08B8 VA: 0x38B08B8
	private void OnItemPickStepSelect(bool isselected) { }

	// RVA: 0x38B0A28 Offset: 0x38B0A28 VA: 0x38B0A28
	private void OnIntervalAdjustStepSelect(bool isselected) { }

	// RVA: 0x38AE404 Offset: 0x38AE404 VA: 0x38AE404
	private void UpdateStepGrid() { }

	// RVA: 0x38B0ABC Offset: 0x38B0ABC VA: 0x38B0ABC
	public void LateUpdate() { }

	// RVA: 0x38B0C04 Offset: 0x38B0C04 VA: 0x38B0C04
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x38B0C8C Offset: 0x38B0C8C VA: 0x38B0C8C
	private void <OnUIInit>b__15_0() { }

	[CompilerGenerated]
	// RVA: 0x38B0C94 Offset: 0x38B0C94 VA: 0x38B0C94
	private void <OnUIInit>b__15_1() { }

	[CompilerGenerated]
	// RVA: 0x38B0C9C Offset: 0x38B0C9C VA: 0x38B0C9C
	private void <OnUIInit>b__15_2() { }

	[CompilerGenerated]
	// RVA: 0x38B0CA4 Offset: 0x38B0CA4 VA: 0x38B0CA4
	private void <OnUIInit>b__15_3() { }

	[CompilerGenerated]
	// RVA: 0x38B0CAC Offset: 0x38B0CAC VA: 0x38B0CAC
	private void <OnExitPaintModeClick>b__19_0() { }

	[CompilerGenerated]
	// RVA: 0x38B0EF0 Offset: 0x38B0EF0 VA: 0x38B0EF0
	private void <ShowShapeSelectTutorial>b__32_0() { }

	[CompilerGenerated]
	// RVA: 0x38B0F78 Offset: 0x38B0F78 VA: 0x38B0F78
	private void <RefreshCtrlByCloudMode>b__40_0() { }

	[CompilerGenerated]
	// RVA: 0x38B106C Offset: 0x38B106C VA: 0x38B106C
	private void <RefreshCtrlByRaceMode>b__42_0() { }

	// RVA: 0x38B1160 Offset: 0x38B1160 VA: 0x38B1160
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38B1168 Offset: 0x38B1168 VA: 0x38B1168
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
