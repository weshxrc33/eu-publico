// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudCameraInGameController : UIBaseController // TypeDefIndex: 16109
{

	// Fields
	private bool m_HasFreeViewInteraction; // 0xAA
	private bool m_IsHudHidden; // 0xAB
	private const float HUD_HIDDEN_ALPHA = 0.01;
	private const float HUD_VISIBLE_ALPHA = 1;
	private const float PARENT_ALPHA_NORMAL = 1;
	private const float PARENT_GRID_ALPHA_ADJUSTING = 0.01;
	private const float PARENT_FIXED_ALPHA_ADJUSTING = 0.5;
	private UIHudCameraInGameView m_View; // 0xB0
	private UIHudFireView m_FireView; // 0xB8
	private UIHudCameraOperationBtnInGameController m_OperateBtnController; // 0xC0
	private UIHudCameraEmotePanelController m_EmotePanelController; // 0xC8
	private UIHudCameraTemplatePanelController m_TemplatePanelController; // 0xD0
	private UIHudCameraTemplatePortraitPanelController m_TemplatePortraitPanelController; // 0xD8
	private UIHudCameraSettingPanelController m_SettingPanelController; // 0xE0
	private UIHudCameraVedioCountDownController m_VedioCountDownController; // 0xE8
	private UITakePhotoFilterController m_FilterCtrl; // 0xF0
	private TutorialEventEnum m_WaitingForInputGuideType; // 0xF8
	private bool m_IsCheckingJoystickInput; // 0xFC

	// Properties
	public ABNNJLBIPDI CurrentFixedMode { get; }

	// Methods

	// RVA: 0x1C339A8 Offset: 0x1C339A8 VA: 0x1C339A8
	public ABNNJLBIPDI get_CurrentFixedMode() { }

	// RVA: 0x1C33A5C Offset: 0x1C33A5C VA: 0x1C33A5C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C33B00 Offset: 0x1C33B00 VA: 0x1C33B00 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C34D9C Offset: 0x1C34D9C VA: 0x1C34D9C
	public int GetCurFilterId() { }

	// RVA: 0x1C34E68 Offset: 0x1C34E68 VA: 0x1C34E68
	public int GetCurFilterPrimaryId() { }

	// RVA: 0x1C34F34 Offset: 0x1C34F34 VA: 0x1C34F34
	public int GetCurFxPrimaryId() { }

	// RVA: 0x1C34FFC Offset: 0x1C34FFC VA: 0x1C34FFC
	public static uint GetCurLevelCameraZoneId() { }

	// RVA: 0x1C35228 Offset: 0x1C35228 VA: 0x1C35228
	private void OnFilterBtnClick() { }

	// RVA: 0x1C357EC Offset: 0x1C357EC VA: 0x1C357EC Slot: 39
	public override void Show() { }

	// RVA: 0x1C35E30 Offset: 0x1C35E30 VA: 0x1C35E30
	private void HandleFreeViewCameraExit() { }

	// RVA: 0x1C362FC Offset: 0x1C362FC VA: 0x1C362FC
	private void ChangeToFreeViewCamera(bool enable) { }

	// RVA: 0x1C3682C Offset: 0x1C3682C VA: 0x1C3682C
	private void MarkFollowEmoteCameraResetOnFreeViewExit(CameraControllerManager cameraManager) { }

	// RVA: 0x1C36A28 Offset: 0x1C36A28 VA: 0x1C36A28 Slot: 40
	public override void Hide() { }

	// RVA: 0x1C36C84 Offset: 0x1C36C84 VA: 0x1C36C84 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1C36ECC Offset: 0x1C36ECC VA: 0x1C36ECC
	private void RefreshBtnsVisible(bool isStartREC = false) { }

	// RVA: 0x1C37654 Offset: 0x1C37654 VA: 0x1C37654
	private bool ShouldForceHideVerticalBtn() { }

	// RVA: 0x1C34BB8 Offset: 0x1C34BB8 VA: 0x1C34BB8
	private void ForceHideVerticalBtnIfNeeded() { }

	// RVA: 0x1C37E9C Offset: 0x1C37E9C VA: 0x1C37E9C
	private void RepositionButtonLayout() { }

	// RVA: 0x1C38010 Offset: 0x1C38010 VA: 0x1C38010
	public void SetUIButtonsAlphaWhenAdjusting(bool isAdjusting) { }

	// RVA: 0x1C38094 Offset: 0x1C38094 VA: 0x1C38094
	private void SetUIButtonsAlpha(float alpha) { }

	// RVA: 0x1C382A4 Offset: 0x1C382A4 VA: 0x1C382A4
	private void SetCameraModeBtnsInteractable(bool interactable) { }

	// RVA: 0x1C383E0 Offset: 0x1C383E0 VA: 0x1C383E0
	private void SwitchUIGroupByFixedMode() { }

	// RVA: 0x1C384DC Offset: 0x1C384DC VA: 0x1C384DC
	private void SetMovingJoystickMainPhotoVisible(bool isVisible) { }

	// RVA: 0x1C37410 Offset: 0x1C37410 VA: 0x1C37410
	private bool IsPlayerInSkyDiving() { }

	// RVA: 0x1C37540 Offset: 0x1C37540 VA: 0x1C37540
	private bool IsPlayerInSitting() { }

	// RVA: 0x1C3864C Offset: 0x1C3864C VA: 0x1C3864C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1C36DAC Offset: 0x1C36DAC VA: 0x1C36DAC
	private void StopAllCameraTutorials() { }

	// RVA: 0x1C38784 Offset: 0x1C38784 VA: 0x1C38784
	private void OnBtnEmoteClick() { }

	// RVA: 0x1C38940 Offset: 0x1C38940 VA: 0x1C38940
	private void DoShowEmotePanel() { }

	// RVA: 0x1C35778 Offset: 0x1C35778 VA: 0x1C35778
	private void DoShowFilterPanel() { }

	// RVA: 0x1C38A5C Offset: 0x1C38A5C VA: 0x1C38A5C
	private void OnBtnTemplateClick() { }

	// RVA: 0x1C35D20 Offset: 0x1C35D20 VA: 0x1C35D20
	private void DoShowTemplatePanel() { }

	// RVA: 0x1C38C18 Offset: 0x1C38C18 VA: 0x1C38C18
	private void OnBtnSettingClick() { }

	// RVA: 0x1C38DD4 Offset: 0x1C38DD4 VA: 0x1C38DD4
	private void DoShowSettingPanel() { }

	// RVA: 0x1C38EF8 Offset: 0x1C38EF8 VA: 0x1C38EF8
	private void OnBtnQuitClick() { }

	// RVA: 0x1C38F9C Offset: 0x1C38F9C VA: 0x1C38F9C
	private void OnBtnFixedCameraClick() { }

	// RVA: 0x1C39498 Offset: 0x1C39498 VA: 0x1C39498
	private void OnBtnFixedCharacterClick() { }

	// RVA: 0x1C398FC Offset: 0x1C398FC VA: 0x1C398FC
	private void OnBtnDefaultCameraClick() { }

	// RVA: 0x1C399C8 Offset: 0x1C399C8 VA: 0x1C399C8
	private void OnBtnHideHudClick() { }

	// RVA: 0x1C36040 Offset: 0x1C36040 VA: 0x1C36040
	private void SetHudHidden(bool isHidden) { }

	// RVA: 0x1C39B0C Offset: 0x1C39B0C VA: 0x1C39B0C
	private void UpdateHideHudBtnIcon() { }

	// RVA: 0x1C39B74 Offset: 0x1C39B74 VA: 0x1C39B74
	private void SetUIButtonsInteractable(bool interactable) { }

	// RVA: 0x1C364FC Offset: 0x1C364FC VA: 0x1C364FC
	private void SetFixedModeView(ABNNJLBIPDI mode) { }

	// RVA: 0x1C3A590 Offset: 0x1C3A590 VA: 0x1C3A590
	private void OnFreeViewModeChanged(bool isInFreeViewMode) { }

	// RVA: 0x1C3A668 Offset: 0x1C3A668 VA: 0x1C3A668
	private void SetFreeCameraView(bool isInFreeViewMode) { }

	// RVA: 0x1C328A4 Offset: 0x1C328A4 VA: 0x1C328A4
	public void SetVisibleEmotePanel(bool isShow) { }

	// RVA: 0x1C3773C Offset: 0x1C3773C VA: 0x1C3773C
	public void SetVisibleTemplatePanel(bool isShow) { }

	// RVA: 0x1C35A40 Offset: 0x1C35A40 VA: 0x1C35A40
	public void SetVisibleSettingPanel(bool isShow) { }

	// RVA: 0x1C3A750 Offset: 0x1C3A750 VA: 0x1C3A750
	private void OnCameraModeZooming(bool isZooming) { }

	// RVA: 0x1C3A7B4 Offset: 0x1C3A7B4 VA: 0x1C3A7B4
	private void OnVedioRecordBeforeStart(int sec) { }

	// RVA: 0x1C3A818 Offset: 0x1C3A818 VA: 0x1C3A818
	private void OnVedioRecordBeforeStartEnd(bool isStartSuccess) { }

	// RVA: 0x1C3A87C Offset: 0x1C3A87C VA: 0x1C3A87C
	private void OnCameraStateChanged(int state) { }

	// RVA: 0x1C3A8E0 Offset: 0x1C3A8E0 VA: 0x1C3A8E0
	private void OnPlayerPhysXStateChange(uint playerId) { }

	// RVA: 0x1C3AF00 Offset: 0x1C3AF00 VA: 0x1C3AF00
	private void OnVideoTemplateStart(float duration) { }

	// RVA: 0x1C3B034 Offset: 0x1C3B034 VA: 0x1C3B034
	public UIHudCameraOperationBtnController.ECameraState GetCurCameraState() { }

	// RVA: 0x1C3B108 Offset: 0x1C3B108 VA: 0x1C3B108
	public List<int> GetCurPlaylistIDs() { }

	// RVA: 0x1C3B214 Offset: 0x1C3B214 VA: 0x1C3B214
	public Vector3 GetQuitBtnPos() { }

	// RVA: 0x1C3B288 Offset: 0x1C3B288 VA: 0x1C3B288
	private void OnQuitBtnVerticalClick() { }

	// RVA: 0x1C3AC28 Offset: 0x1C3AC28 VA: 0x1C3AC28
	private void OnBtnVerticalClick(bool showVertical) { }

	// RVA: 0x1C3B2E0 Offset: 0x1C3B2E0 VA: 0x1C3B2E0
	public void OnVerticalCameraModeChanged(bool showVertical) { }

	// RVA: 0x1C3B600 Offset: 0x1C3B600 VA: 0x1C3B600
	public void ChangeToVerticalDefaultTemplate() { }

	// RVA: 0x1C3B79C Offset: 0x1C3B79C VA: 0x1C3B79C
	private void ClearCurrentAxisData() { }

	// RVA: 0x1C3AAFC Offset: 0x1C3AAFC VA: 0x1C3AAFC
	private bool CheckCurCanEnterVerticalCameraMode() { }

	// RVA: 0x1C34830 Offset: 0x1C34830 VA: 0x1C34830
	private void SetPortraitView(bool showVertical) { }

	// RVA: 0x1C3BF4C Offset: 0x1C3BF4C VA: 0x1C3BF4C
	private void OnBtnEmotePortraitClick() { }

	// RVA: 0x1C3C10C Offset: 0x1C3C10C VA: 0x1C3C10C
	private void OnBtnFilterPortraitClick() { }

	// RVA: 0x1C3C2F0 Offset: 0x1C3C2F0 VA: 0x1C3C2F0
	public void SetVisibleFilterPanelPortrait(bool isShow) { }

	// RVA: 0x1C353C8 Offset: 0x1C353C8 VA: 0x1C353C8
	public void SetVisibleFilterPanel(bool isShow) { }

	// RVA: 0x1C32B84 Offset: 0x1C32B84 VA: 0x1C32B84
	public void SetVisibleEmotePanelPortrait(bool isShow) { }

	// RVA: 0x1C3C690 Offset: 0x1C3C690 VA: 0x1C3C690
	private void OnBtnSettingPortraitClick() { }

	// RVA: 0x1C37BE4 Offset: 0x1C37BE4 VA: 0x1C37BE4
	private void SetVisibleSettingPanelPortrait(bool isShow) { }

	// RVA: 0x1C3C850 Offset: 0x1C3C850 VA: 0x1C3C850
	private void OnBtnTemplatePortraitClick() { }

	// RVA: 0x1C37954 Offset: 0x1C37954 VA: 0x1C37954
	public void SetVisibleTemplatePanelPortrait(bool isShow) { }

	// RVA: 0x1C3B980 Offset: 0x1C3B980 VA: 0x1C3B980
	private void DoShowPortraitPanel(UIHudCameraInGameController.ECameraInGamePortraitPanelType panelType) { }

	// RVA: 0x1C3CA10 Offset: 0x1C3CA10 VA: 0x1C3CA10
	private void OnFixedModeDistanceWarning(bool show) { }

	// RVA: 0x1C3CDE0 Offset: 0x1C3CDE0 VA: 0x1C3CDE0
	private void OnFixedModeExceedLimit(bool exceed) { }

	// RVA: 0x1C3CB00 Offset: 0x1C3CB00 VA: 0x1C3CB00
	private void ShowCameraWarningTips(string message, float duration, Color color) { }

	// RVA: 0x1C36778 Offset: 0x1C36778 VA: 0x1C36778
	private void HideCameraWarningTips() { }

	// RVA: 0x1C39278 Offset: 0x1C39278 VA: 0x1C39278
	private void ShowFixedCameraModeGuide() { }

	// RVA: 0x1C39774 Offset: 0x1C39774 VA: 0x1C39774
	private void ShowFixedCharacterModeGuide() { }

	// RVA: 0x1C3D0D4 Offset: 0x1C3D0D4 VA: 0x1C3D0D4
	private void ShowFixedCharacterJoystickGuide() { }

	// RVA: 0x1C3CE60 Offset: 0x1C3CE60 VA: 0x1C3CE60
	private void StartWaitingForJoystickInput(TutorialEventEnum guideType) { }

	// RVA: 0x1C38728 Offset: 0x1C38728 VA: 0x1C38728
	private void StopWaitingForJoystickInput() { }

	// RVA: 0x1C3D2E0 Offset: 0x1C3D2E0 VA: 0x1C3D2E0
	private void Update() { }

	// RVA: 0x1C3D338 Offset: 0x1C3D338 VA: 0x1C3D338
	private void CheckJoystickInputForGuide() { }

	// RVA: 0x1C34C44 Offset: 0x1C34C44 VA: 0x1C34C44
	private void ShowFilterGuide() { }

	// RVA: 0x1C3D4AC Offset: 0x1C3D4AC VA: 0x1C3D4AC
	private void OnFreeModeLeftJoystickTouched() { }

	// RVA: 0x1C2D04C Offset: 0x1C2D04C VA: 0x1C2D04C
	public void MarkFreeViewInteraction() { }

	// RVA: 0x1C3D69C Offset: 0x1C3D69C VA: 0x1C3D69C
	public bool HasUsedFreeViewCamera() { }

	// RVA: 0x1C35FE8 Offset: 0x1C35FE8 VA: 0x1C35FE8
	private void ResetFreeViewInteraction() { }

	// RVA: 0x1C3D718 Offset: 0x1C3D718 VA: 0x1C3D718
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1C3D7A0 Offset: 0x1C3D7A0 VA: 0x1C3D7A0
	private void <OnUIInit>b__20_0() { }

	[CompilerGenerated]
	// RVA: 0x1C3D7A8 Offset: 0x1C3D7A8 VA: 0x1C3D7A8
	private void <OnUIInit>b__20_1() { }

	[CompilerGenerated]
	// RVA: 0x1C3D7B0 Offset: 0x1C3D7B0 VA: 0x1C3D7B0
	private void <ShowFixedCharacterModeGuide>b__98_0() { }

	// RVA: 0x1C3D7B4 Offset: 0x1C3D7B4 VA: 0x1C3D7B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C3D7BC Offset: 0x1C3D7BC VA: 0x1C3D7BC
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x1C3D7C4 Offset: 0x1C3D7C4 VA: 0x1C3D7C4
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x1C3D7CC Offset: 0x1C3D7CC VA: 0x1C3D7CC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x1C3D7D4 Offset: 0x1C3D7D4 VA: 0x1C3D7D4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ECameraInGamePortraitPanelType // TypeDefIndex: 16108
{

	// Fields
	public int value__; // 0x0
	public const UIHudCameraInGameController.ECameraInGamePortraitPanelType None = 0;
	public const UIHudCameraInGameController.ECameraInGamePortraitPanelType Emote = 1;
	public const UIHudCameraInGameController.ECameraInGamePortraitPanelType Template = 2;
	public const UIHudCameraInGameController.ECameraInGamePortraitPanelType Setting = 3;
	public const UIHudCameraInGameController.ECameraInGamePortraitPanelType Filter = 4;
}
