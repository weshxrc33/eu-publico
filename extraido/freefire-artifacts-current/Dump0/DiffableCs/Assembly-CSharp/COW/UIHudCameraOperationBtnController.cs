// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudCameraOperationBtnController : UIBaseController // TypeDefIndex: 16112
{

	// Fields
	private const int MAX_ZOOM_LABLE_NUM = 9;
	private const float ZOOM_LABLE_VAL_STEP = 0.5;
	private const float DELTA_ZOOM_2_ROTATE_ANGLE_RATIO = 60;
	private const float DELTA_ROTATION_2_ROTATE_ANGLE_RATIO = 1;
	private const float ALPHA_ACTIVE = 1;
	private const float ALPHA_INACTIVE = 0.5;
	private const float ALPHA_Hide = 0.01;
	private const float DEFAULT_FREEVIEW_CLOSE_MAX = 0.5;
	private const float DEFAULT_FREEVIEW_FAR_MAX = 2;
	protected UIHudCameraOperationBtnController.EAdjustingControl m_CurrentAdjustingControl; // 0xAC
	protected bool IsReplayKitInitialise; // 0xB0
	private float m_CurScrollDragInvalidDelta; // 0xB4
	private GameObject m_ZoomAudioGo; // 0xB8
	protected float m_CurZoomVal; // 0xC0
	private List<float> m_NeedVibrationScaleVals; // 0xC8
	private List<GameObject> m_ZoomLabelGos; // 0xD0
	private GameObject m_AdjustAudioGo; // 0xD8
	protected UIHudCameraOperationBtnView m_View; // 0xE0
	protected float m_StartRecordTime; // 0xE8
	protected int m_RecordDuringSec; // 0xEC
	private StringBuilder m_Timer; // 0xF0
	[CompilerGenerated]
	private UIHudCameraOperationBtnController.ECameraState <CameraState>k__BackingField; // 0xF8
	private bool IsReplayKitInit; // 0xFC
	private float m_LastHeightOffset; // 0x100

	// Properties
	public UIHudCameraOperationBtnController.ECameraState CameraState { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1C3D7DC Offset: 0x1C3D7DC VA: 0x1C3D7DC
	public UIHudCameraOperationBtnController.ECameraState get_CameraState() { }

	[CompilerGenerated]
	// RVA: 0x1C3D7E4 Offset: 0x1C3D7E4 VA: 0x1C3D7E4
	public void set_CameraState(UIHudCameraOperationBtnController.ECameraState value) { }

	// RVA: 0x1C3D7EC Offset: 0x1C3D7EC VA: 0x1C3D7EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C3DEE4 Offset: 0x1C3DEE4 VA: 0x1C3DEE4
	protected void InitReplayKit() { }

	// RVA: 0x1C3E0F0 Offset: 0x1C3E0F0 VA: 0x1C3E0F0 Slot: 39
	public override void Show() { }

	// RVA: 0x1C3E168 Offset: 0x1C3E168 VA: 0x1C3E168 Slot: 40
	public override void Hide() { }

	// RVA: 0x1C3E1E0 Offset: 0x1C3E1E0 VA: 0x1C3E1E0 Slot: 56
	public virtual void ResetAdjustingControl() { }

	// RVA: 0x1C3E3A0 Offset: 0x1C3E3A0 VA: 0x1C3E3A0 Slot: 57
	public virtual void ResetAll() { }

	// RVA: 0x1C3E40C Offset: 0x1C3E40C VA: 0x1C3E40C Slot: 58
	protected virtual void OnMainBtnClick() { }

	// RVA: 0x1C3E460 Offset: 0x1C3E460 VA: 0x1C3E460 Slot: 59
	protected virtual int GetVedioRecordSec() { }

	// RVA: 0x1C3E500 Offset: 0x1C3E500 VA: 0x1C3E500 Slot: 60
	protected virtual void OnScrollContainerPress(GameObject go, bool isPressed) { }

	// RVA: 0x1C3E738 Offset: 0x1C3E738 VA: 0x1C3E738
	private void OnBigScrollTweenOutFinished() { }

	// RVA: 0x1C3E7D0 Offset: 0x1C3E7D0 VA: 0x1C3E7D0
	private void Update() { }

	// RVA: 0x1C3EA0C Offset: 0x1C3EA0C VA: 0x1C3EA0C Slot: 61
	protected virtual void RefreshMainBtn(UIHudCameraOperationBtnController.ECameraState state) { }

	// RVA: 0x1C3E860 Offset: 0x1C3E860 VA: 0x1C3E860
	protected void UpdateRecordTimeLable(int seconds) { }

	// RVA: 0x1C3EC28 Offset: 0x1C3EC28 VA: 0x1C3EC28 Slot: 62
	protected virtual void OnSideBtnClick() { }

	// RVA: 0x1C3EB4C Offset: 0x1C3EB4C VA: 0x1C3EB4C
	protected void RefreshSideBtn() { }

	// RVA: 0x1C3ECE0 Offset: 0x1C3ECE0 VA: 0x1C3ECE0 Slot: 63
	protected virtual void RefreshVedioBtnState() { }

	// RVA: 0x1C3EE74 Offset: 0x1C3EE74 VA: 0x1C3EE74
	private void OnInitialiseCallback(ReplayKitInitialisationState state, string message) { }

	// RVA: 0x1C3EF34 Offset: 0x1C3EF34 VA: 0x1C3EF34
	private void OnStartRecordCallback(bool result, string message) { }

	// RVA: 0x1C3EFBC Offset: 0x1C3EFBC VA: 0x1C3EFBC
	private void OnStopRecordCallback(bool result, string message) { }

	// RVA: 0x1C3F044 Offset: 0x1C3F044 VA: 0x1C3F044
	private void OnRecordAvailableCallback(bool result, string message) { }

	// RVA: 0x1C3F0CC Offset: 0x1C3F0CC VA: 0x1C3F0CC Slot: 64
	protected virtual void OnSaveRecordCallback(bool result, string message) { }

	// RVA: 0x1C3F154 Offset: 0x1C3F154 VA: 0x1C3F154 Slot: 65
	protected virtual bool IsRecordVideoAvailable() { }

	// RVA: 0x1C3F1FC Offset: 0x1C3F1FC VA: 0x1C3F1FC Slot: 66
	protected virtual bool ShouldShowVideoSwitch() { }

	// RVA: 0x1C3F268 Offset: 0x1C3F268 VA: 0x1C3F268 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x1C3F474 Offset: 0x1C3F474 VA: 0x1C3F474 Slot: 67
	protected virtual void OnScrollContainerDrag(GameObject go, Vector2 delta) { }

	// RVA: 0x1C3F8EC Offset: 0x1C3F8EC VA: 0x1C3F8EC
	private int GetMiddleVibrationScaleIndex(float oldzoomVal, float newZoomVal) { }

	// RVA: 0x1C3F9F0 Offset: 0x1C3F9F0 VA: 0x1C3F9F0
	public void InitZoomLables() { }

	// RVA: 0x1C3FE18 Offset: 0x1C3FE18 VA: 0x1C3FE18 Slot: 68
	protected virtual void InitZoom() { }

	// RVA: 0x1C3FFA8 Offset: 0x1C3FFA8 VA: 0x1C3FFA8 Slot: 69
	public virtual void RefreshZoom(float newValue) { }

	// RVA: 0x1C40148 Offset: 0x1C40148 VA: 0x1C40148 Slot: 70
	protected virtual void OnZoomChanged(float newVal) { }

	// RVA: 0x1C401B0 Offset: 0x1C401B0 VA: 0x1C401B0 Slot: 71
	protected virtual float GetZoomBase() { }

	// RVA: 0x1C40208 Offset: 0x1C40208 VA: 0x1C40208 Slot: 72
	protected virtual float GetZoomMin() { }

	// RVA: 0x1C40330 Offset: 0x1C40330 VA: 0x1C40330 Slot: 73
	protected virtual float GetZoomMax() { }

	// RVA: 0x1C40458 Offset: 0x1C40458 VA: 0x1C40458 Slot: 74
	protected virtual void InitHeightSlider() { }

	// RVA: 0x1C405F0 Offset: 0x1C405F0 VA: 0x1C405F0
	private void OnHeightSliderChanged() { }

	// RVA: 0x1C4065C Offset: 0x1C4065C VA: 0x1C4065C Slot: 75
	protected virtual void RefreshHeightLabel() { }

	// RVA: 0x1C3A498 Offset: 0x1C3A498 VA: 0x1C3A498
	public void SetHeightSliderVisible(bool isVisible) { }

	// RVA: 0x1C3E314 Offset: 0x1C3E314 VA: 0x1C3E314
	protected void SetAdjustingControl(UIHudCameraOperationBtnController.EAdjustingControl adjustingControl) { }

	// RVA: 0x1C40AF8 Offset: 0x1C40AF8 VA: 0x1C40AF8 Slot: 76
	protected virtual void OnAdjustingStateChanged(bool isAdjusting) { }

	// RVA: 0x1C3A214 Offset: 0x1C3A214 VA: 0x1C3A214
	public void SetOperationPanelAlpha(float alpha) { }

	// RVA: 0x1C408AC Offset: 0x1C408AC VA: 0x1C408AC
	private void UpdateWheelControlsVisualState() { }

	// RVA: 0x1C40B54 Offset: 0x1C40B54 VA: 0x1C40B54
	public void .ctor() { }

	// RVA: 0x1C40BEC Offset: 0x1C40BEC VA: 0x1C40BEC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C40BF4 Offset: 0x1C40BF4 VA: 0x1C40BF4
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x1C40BFC Offset: 0x1C40BFC VA: 0x1C40BFC
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x1C40C04 Offset: 0x1C40C04 VA: 0x1C40C04
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected enum EAdjustingControl // TypeDefIndex: 16110
{

	// Fields
	public int value__; // 0x0
	public const UIHudCameraOperationBtnController.EAdjustingControl None = 0;
	public const UIHudCameraOperationBtnController.EAdjustingControl ZoomWheel = 1;
	public const UIHudCameraOperationBtnController.EAdjustingControl RotationWheel = 2;
	public const UIHudCameraOperationBtnController.EAdjustingControl HeightSlider = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ECameraState // TypeDefIndex: 16111
{

	// Fields
	public int value__; // 0x0
	public const UIHudCameraOperationBtnController.ECameraState None = 0;
	public const UIHudCameraOperationBtnController.ECameraState Photo = 1;
	public const UIHudCameraOperationBtnController.ECameraState Vedio = 2;
	public const UIHudCameraOperationBtnController.ECameraState VedioREC = 3;
}
