// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudCameraSettingPanelController : UIBaseController // TypeDefIndex: 16117
{

	// Fields
	public const uint VISIBILITY_STATE_CAMERAZOOMING = 268435456;
	public const uint VISIBILITY_STATE_VEDIO_REC = 268435456;
	private UIHudCameraSettingPanelView m_View; // 0xB0
	private bool m_CanSetEnemyVisibility; // 0xB8

	// Methods

	// RVA: 0x1C479AC Offset: 0x1C479AC VA: 0x1C479AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C47A50 Offset: 0x1C47A50 VA: 0x1C47A50 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C48294 Offset: 0x1C48294 VA: 0x1C48294 Slot: 39
	public override void Show() { }

	// RVA: 0x1C47FE8 Offset: 0x1C47FE8 VA: 0x1C47FE8
	private void RefreshSettingState() { }

	// RVA: 0x1C482F8 Offset: 0x1C482F8 VA: 0x1C482F8 Slot: 40
	public override void Hide() { }

	// RVA: 0x1C483C0 Offset: 0x1C483C0 VA: 0x1C483C0
	private void OnOwnShieldToggleChanged() { }

	// RVA: 0x1C48484 Offset: 0x1C48484 VA: 0x1C48484
	private void OnTeammateShieldToggleChanged() { }

	// RVA: 0x1C48548 Offset: 0x1C48548 VA: 0x1C48548
	private void OnEnemyShieldToggleChanged() { }

	// RVA: 0x1C4860C Offset: 0x1C4860C VA: 0x1C4860C
	private void OnOpacitySliderChanged() { }

	// RVA: 0x1C48824 Offset: 0x1C48824 VA: 0x1C48824
	private void OnSliderPress(GameObject go, bool isPressed) { }

	// RVA: 0x1C48900 Offset: 0x1C48900 VA: 0x1C48900
	private void OnCameraModeZooming(bool isZooming) { }

	// RVA: 0x1C4896C Offset: 0x1C4896C VA: 0x1C4896C
	private void OnVedioRecordBeforeStart(int sec) { }

	// RVA: 0x1C48A44 Offset: 0x1C48A44 VA: 0x1C48A44
	private void OnVedioRecordBeforeStartEnd(bool isSuccessStart) { }

	// RVA: 0x1C48AC0 Offset: 0x1C48AC0 VA: 0x1C48AC0
	private void OnCameraStateChanged(int state) { }

	// RVA: 0x1C48BAC Offset: 0x1C48BAC VA: 0x1C48BAC
	private void OnBtnCloseClick() { }

	// RVA: 0x1C48CD8 Offset: 0x1C48CD8 VA: 0x1C48CD8
	public void .ctor() { }

	// RVA: 0x1C48D60 Offset: 0x1C48D60 VA: 0x1C48D60
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C48D68 Offset: 0x1C48D68 VA: 0x1C48D68
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x1C48D70 Offset: 0x1C48D70 VA: 0x1C48D70
	public void <>iFixBaseProxy_Hide() { }
}
