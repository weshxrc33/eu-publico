// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudCameraOperationBtnInGameController : UIHudCameraOperationBtnController // TypeDefIndex: 16113
{

	// Fields
	private const float VEDIO_REC_BTN_OFFEST_POS_Y = -0.29;
	private const string VIDEO_RECORD_UNSUPPORTED_TIP = "T_56_ZCS_PHOTOTEMPLATE_CANTRECORD";
	[CompilerGenerated]
	private uint <StartVedioDelayCallID>k__BackingField; // 0x104
	private bool m_IsForbidZoom; // 0x108
	private UIHudCameraInGameController m_CameraInGameController; // 0x110
	private bool m_IsStartRecordWithVideoTemplate; // 0x118
	private bool m_IsSyncingZoom; // 0x119
	private Camera m_UIRootMatchScreenshotCamera; // 0x120
	private bool m_UIRootMatchScreenshotCameraEnabledState; // 0x128
	private bool m_HasUIRootMatchScreenshotCameraState; // 0x129

	// Properties
	public uint StartVedioDelayCallID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1C40C0C Offset: 0x1C40C0C VA: 0x1C40C0C
	public uint get_StartVedioDelayCallID() { }

	[CompilerGenerated]
	// RVA: 0x1C40C14 Offset: 0x1C40C14 VA: 0x1C40C14
	private void set_StartVedioDelayCallID(uint value) { }

	// RVA: 0x1C40C1C Offset: 0x1C40C1C VA: 0x1C40C1C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C40CC0 Offset: 0x1C40CC0 VA: 0x1C40CC0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C411D4 Offset: 0x1C411D4 VA: 0x1C411D4 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x1C41300 Offset: 0x1C41300 VA: 0x1C41300 Slot: 76
	protected override void OnAdjustingStateChanged(bool isAdjusting) { }

	// RVA: 0x1C41460 Offset: 0x1C41460 VA: 0x1C41460 Slot: 39
	public override void Show() { }

	// RVA: 0x1C41774 Offset: 0x1C41774 VA: 0x1C41774 Slot: 40
	public override void Hide() { }

	// RVA: 0x1C3B8D8 Offset: 0x1C3B8D8 VA: 0x1C3B8D8
	public void ResetWhenVerticalCameraModeChanged() { }

	// RVA: 0x1C41C58 Offset: 0x1C41C58 VA: 0x1C41C58 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1C41D64 Offset: 0x1C41D64 VA: 0x1C41D64
	protected void OnTakePhoto() { }

	// RVA: 0x1C4239C Offset: 0x1C4239C VA: 0x1C4239C Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x1C42614 Offset: 0x1C42614 VA: 0x1C42614 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x1C42404 Offset: 0x1C42404 VA: 0x1C42404
	private void SetUIRootMatchVisibleForScreenshot(bool visible) { }

	// RVA: 0x1C4267C Offset: 0x1C4267C VA: 0x1C4267C
	protected void OnVedioStart() { }

	// RVA: 0x1C41930 Offset: 0x1C41930 VA: 0x1C41930
	protected void OnVedioEnd() { }

	// RVA: 0x1C41840 Offset: 0x1C41840 VA: 0x1C41840
	private void CancelVedioStartDelayCall() { }

	// RVA: 0x1C42938 Offset: 0x1C42938 VA: 0x1C42938
	private void RealVedioStart() { }

	// RVA: 0x1C42BBC Offset: 0x1C42BBC VA: 0x1C42BBC Slot: 70
	protected override void OnZoomChanged(float newVal) { }

	// RVA: 0x1C42CDC Offset: 0x1C42CDC VA: 0x1C42CDC
	private void OnZoomOffsetConstrained(float constrainedZoomCoefficient) { }

	// RVA: 0x1C42DC4 Offset: 0x1C42DC4 VA: 0x1C42DC4
	private void OnCameraTypeChanged(int oldType, int newType) { }

	// RVA: 0x1C42E88 Offset: 0x1C42E88 VA: 0x1C42E88
	private void OnPhotoTemplateParamReset() { }

	// RVA: 0x1C42EF4 Offset: 0x1C42EF4 VA: 0x1C42EF4
	private void OnTemplateTabChanged(bool isPhoto) { }

	// RVA: 0x1C42FD0 Offset: 0x1C42FD0 VA: 0x1C42FD0
	private void OnChooseTemplate(bool isChoose) { }

	// RVA: 0x1C41530 Offset: 0x1C41530 VA: 0x1C41530
	public void RefreshScrollContainerVisible(int newCameraCtrlType = -1) { }

	// RVA: 0x1C43034 Offset: 0x1C43034 VA: 0x1C43034
	private void OnVideoTemplateFinished(float finishedTime) { }

	// RVA: 0x1C430BC Offset: 0x1C430BC VA: 0x1C430BC Slot: 61
	protected override void RefreshMainBtn(UIHudCameraOperationBtnController.ECameraState state) { }

	// RVA: 0x1C432C8 Offset: 0x1C432C8 VA: 0x1C432C8 Slot: 58
	protected override void OnMainBtnClick() { }

	// RVA: 0x1C43564 Offset: 0x1C43564 VA: 0x1C43564 Slot: 62
	protected override void OnSideBtnClick() { }

	// RVA: 0x1C4369C Offset: 0x1C4369C VA: 0x1C4369C Slot: 57
	public override void ResetAll() { }

	// RVA: 0x1C43774 Offset: 0x1C43774 VA: 0x1C43774 Slot: 60
	protected override void OnScrollContainerPress(GameObject go, bool isPressed) { }

	// RVA: 0x1C43A2C Offset: 0x1C43A2C VA: 0x1C43A2C Slot: 65
	protected override bool IsRecordVideoAvailable() { }

	// RVA: 0x1C43AD8 Offset: 0x1C43AD8 VA: 0x1C43AD8 Slot: 66
	protected override bool ShouldShowVideoSwitch() { }

	// RVA: 0x1C43B30 Offset: 0x1C43B30 VA: 0x1C43B30 Slot: 64
	protected override void OnSaveRecordCallback(bool result, string message) { }

	// RVA: 0x1C42AC8 Offset: 0x1C42AC8 VA: 0x1C42AC8
	private void ShowCameraModePopupMessage(string message) { }

	// RVA: 0x1C3BBC0 Offset: 0x1C3BBC0 VA: 0x1C3BBC0
	public void SetPortraitView(bool isPortrait) { }

	// RVA: 0x1C40FA0 Offset: 0x1C40FA0 VA: 0x1C40FA0
	private void RegisterHeightSliderEvents() { }

	// RVA: 0x1C43C88 Offset: 0x1C43C88 VA: 0x1C43C88
	private void OnHeightSliderDragStart() { }

	// RVA: 0x1C43E44 Offset: 0x1C43E44 VA: 0x1C43E44
	private void OnHeightSliderDragEnd() { }

	// RVA: 0x1C3CEF4 Offset: 0x1C3CEF4 VA: 0x1C3CEF4
	public void ShowCameraHeightGuide(Action onComplete) { }

	// RVA: 0x1C43F0C Offset: 0x1C43F0C VA: 0x1C43F0C
	public void .ctor() { }

	// RVA: 0x1C43FA4 Offset: 0x1C43FA4 VA: 0x1C43FA4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C43FA8 Offset: 0x1C43FA8 VA: 0x1C43FA8
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x1C43FB0 Offset: 0x1C43FB0 VA: 0x1C43FB0
	public void <>iFixBaseProxy_OnAdjustingStateChanged(bool P0) { }

	// RVA: 0x1C4400C Offset: 0x1C4400C VA: 0x1C4400C
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x1C44084 Offset: 0x1C44084 VA: 0x1C44084
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x1C440FC Offset: 0x1C440FC VA: 0x1C440FC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1C44104 Offset: 0x1C44104 VA: 0x1C44104
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x1C4410C Offset: 0x1C4410C VA: 0x1C4410C
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x1C44114 Offset: 0x1C44114 VA: 0x1C44114
	public void <>iFixBaseProxy_OnZoomChanged(float P0) { }

	// RVA: 0x1C4417C Offset: 0x1C4417C VA: 0x1C4417C
	public void <>iFixBaseProxy_RefreshMainBtn(UIHudCameraOperationBtnController.ECameraState P0) { }

	// RVA: 0x1C44180 Offset: 0x1C44180 VA: 0x1C44180
	public void <>iFixBaseProxy_OnMainBtnClick() { }

	// RVA: 0x1C441D4 Offset: 0x1C441D4 VA: 0x1C441D4
	public void <>iFixBaseProxy_OnSideBtnClick() { }

	// RVA: 0x1C441D8 Offset: 0x1C441D8 VA: 0x1C441D8
	public void <>iFixBaseProxy_ResetAll() { }

	// RVA: 0x1C44244 Offset: 0x1C44244 VA: 0x1C44244
	public void <>iFixBaseProxy_OnScrollContainerPress(GameObject P0, bool P1) { }

	// RVA: 0x1C44248 Offset: 0x1C44248 VA: 0x1C44248
	public bool <>iFixBaseProxy_IsRecordVideoAvailable() { }

	// RVA: 0x1C4424C Offset: 0x1C4424C VA: 0x1C4424C
	public bool <>iFixBaseProxy_ShouldShowVideoSwitch() { }

	// RVA: 0x1C442B8 Offset: 0x1C442B8 VA: 0x1C442B8
	public void <>iFixBaseProxy_OnSaveRecordCallback(bool P0, string P1) { }
}
