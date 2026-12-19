// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudCameraTemplatePanelController : UIBaseController // TypeDefIndex: 16120
{

	// Fields
	public const uint VISIBILITY_STATE_CAMERAZOOMING = 268435456;
	public const uint VISIBILITY_STATE_VEDIO_REC = 268435456;
	protected UIHudCameraTemplatePanelView m_View; // 0xB0
	protected UIHudCameraInGameController m_CameraInGameController; // 0xB8
	protected List<UIHudCameraTemplateItemController> m_AllTemplateItemControllerList; // 0xC0
	protected List<UIHudCameraTemplateItemController> m_CameraTemplateItemControllerList; // 0xC8
	protected List<UIHudCameraTemplateItemController> m_VedioTemplateItemControllerList; // 0xD0
	private UIHudCameraTemplateItemController m_CurSelectTemplateItem; // 0xD8
	private bool m_IsSelectPhotoTab; // 0xE0
	protected bool m_isPlayingVideoTemplate; // 0xE1
	private float m_VideoTemplateAlreadyPastTime; // 0xE4
	private float m_VideoTemplateStartTime; // 0xE8
	private float m_VideoTemplateDuration; // 0xEC

	// Methods

	// RVA: 0x1C49CF0 Offset: 0x1C49CF0 VA: 0x1C49CF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C49D94 Offset: 0x1C49D94 VA: 0x1C49D94 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C4A470 Offset: 0x1C4A470 VA: 0x1C4A470 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x1C4A5A8 Offset: 0x1C4A5A8 VA: 0x1C4A5A8 Slot: 39
	public override void Show() { }

	// RVA: 0x1C4A620 Offset: 0x1C4A620 VA: 0x1C4A620 Slot: 40
	public override void Hide() { }

	// RVA: 0x1C4A698 Offset: 0x1C4A698 VA: 0x1C4A698 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1C4A710 Offset: 0x1C4A710 VA: 0x1C4A710 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1C4A88C Offset: 0x1C4A88C VA: 0x1C4A88C Slot: 56
	public virtual void ResetAll() { }

	// RVA: 0x1C4AB5C Offset: 0x1C4AB5C VA: 0x1C4AB5C
	private void Update() { }

	// RVA: 0x1C4ADB8 Offset: 0x1C4ADB8 VA: 0x1C4ADB8 Slot: 57
	public virtual void SetDefaultTab() { }

	// RVA: 0x1C4AE68 Offset: 0x1C4AE68 VA: 0x1C4AE68 Slot: 58
	protected virtual void InitTemplateItems() { }

	// RVA: 0x1C4B5E0 Offset: 0x1C4B5E0 VA: 0x1C4B5E0 Slot: 59
	protected virtual UIHudCameraTemplateItemController GetItemCtrl(Transform transform) { }

	// RVA: 0x1C4B6B8 Offset: 0x1C4B6B8 VA: 0x1C4B6B8
	private int SortTemplateItemGrid(Transform trA, Transform trB) { }

	// RVA: 0x1C4A998 Offset: 0x1C4A998 VA: 0x1C4A998
	public void SetCurSelectTemplateItem(UIHudCameraTemplateItemController chooseItem) { }

	// RVA: 0x1C4969C Offset: 0x1C4969C VA: 0x1C4969C
	public void OnChooseItem(UIHudCameraTemplateItemController chooseItem) { }

	// RVA: 0x1C4B904 Offset: 0x1C4B904 VA: 0x1C4B904
	private void OnTabSelectCallback(UIToggleButton btn) { }

	// RVA: 0x1C4B9E0 Offset: 0x1C4B9E0 VA: 0x1C4B9E0
	private void OnCameraStateChanged(int eCameraState) { }

	// RVA: 0x1C4BAE4 Offset: 0x1C4BAE4 VA: 0x1C4BAE4
	private void OnCameraModeZooming(bool isZooming) { }

	// RVA: 0x1C4BB50 Offset: 0x1C4BB50 VA: 0x1C4BB50
	private void OnVedioRecordBeforeStart(int sec) { }

	// RVA: 0x1C4BC28 Offset: 0x1C4BC28 VA: 0x1C4BC28
	private void OnVedioRecordBeforeStartEnd(bool isSuccessStart) { }

	// RVA: 0x1C4BD3C Offset: 0x1C4BD3C VA: 0x1C4BD3C
	private void OnVideoTemplateStartPlay(float duration) { }

	// RVA: 0x1C4BF60 Offset: 0x1C4BF60 VA: 0x1C4BF60
	private void OnVideoTemplatePaused(float pausedTime) { }

	// RVA: 0x1C4BFF8 Offset: 0x1C4BFF8 VA: 0x1C4BFF8
	private void OnVideoTemplateContinuePlay(float continueTime) { }

	// RVA: 0x1C4C06C Offset: 0x1C4C06C VA: 0x1C4C06C
	private void OnVideoTemplateFinished(float finishedTime) { }

	// RVA: 0x1C4C0D8 Offset: 0x1C4C0D8 VA: 0x1C4C0D8
	private void OnChoosePhotoTemplate(uint templateID) { }

	// RVA: 0x1C4A7A0 Offset: 0x1C4A7A0 VA: 0x1C4A7A0
	private void RefreshVideoTemplateProgress() { }

	// RVA: 0x1C4BE38 Offset: 0x1C4BE38 VA: 0x1C4BE38
	private void SetVideoTemplateProgress(float pastTime) { }

	// RVA: 0x1C4C214 Offset: 0x1C4C214 VA: 0x1C4C214 Slot: 60
	protected virtual void SwitchTab(bool isPhoto) { }

	// RVA: 0x1C4C4F8 Offset: 0x1C4C4F8 VA: 0x1C4C4F8 Slot: 61
	protected virtual void OnCloseBtnClick() { }

	// RVA: 0x1C4C624 Offset: 0x1C4C624 VA: 0x1C4C624
	public void .ctor() { }

	// RVA: 0x1C4C6AC Offset: 0x1C4C6AC VA: 0x1C4C6AC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C4C6B4 Offset: 0x1C4C6B4 VA: 0x1C4C6B4
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x1C4C6BC Offset: 0x1C4C6BC VA: 0x1C4C6BC
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x1C4C6C4 Offset: 0x1C4C6C4 VA: 0x1C4C6C4
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x1C4C6CC Offset: 0x1C4C6CC VA: 0x1C4C6CC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1C4C6D4 Offset: 0x1C4C6D4 VA: 0x1C4C6D4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 16119
{

	// Fields
	public int curLevelCameraZoneId; // 0x10
	public Predicate<int> <>9__0; // 0x18

	// Methods

	// RVA: 0x1C4B5D8 Offset: 0x1C4B5D8 VA: 0x1C4B5D8
	public void .ctor() { }

	// RVA: 0x1C4C6DC Offset: 0x1C4C6DC VA: 0x1C4C6DC
	internal bool <InitTemplateItems>b__0(int x) { }
}
