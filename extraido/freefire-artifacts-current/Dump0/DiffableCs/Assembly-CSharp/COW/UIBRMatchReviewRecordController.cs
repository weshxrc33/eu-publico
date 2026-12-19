// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBRMatchReviewRecordController : UIBaseController // TypeDefIndex: 16077
{

	// Fields
	private const float AutoStopAfterPlaybackEndSeconds = 10;
	private const float MinRecordSecondsBeforeStop = 1;
	private UIBRMatchReviewRecordView m_View; // 0xB0
	private UIBRMatchReviewController m_Owner; // 0xB8
	private bool m_IsRecordingForReview; // 0xC0
	private bool m_WaitingPreview; // 0xC1
	private bool m_IsClosingReview; // 0xC2
	private bool m_IsRecordStateVisible; // 0xC3
	private bool m_IsCancelingRecordOnClose; // 0xC4
	private bool m_KeepReplayKitCallbacksAfterDestroy; // 0xC5
	private bool m_RefreshRecordUiOnNextUpdate; // 0xC6
	private bool m_IsReviewReplayKitOwner; // 0xC7
	private bool m_HasHiddenExternalReplayKitCtrl; // 0xC8
	private bool m_PendingStopRecord; // 0xC9
	private bool m_LogPendingStopRecord; // 0xCA
	private float m_PlaybackEndRealtime; // 0xCC
	private float m_LastReviewOperationRealtime; // 0xD0
	private float m_RecordStartRealtime; // 0xD4

	// Methods

	// RVA: 0x1C150B0 Offset: 0x1C150B0 VA: 0x1C150B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C1515C Offset: 0x1C1515C VA: 0x1C1515C
	public void SetOwner(UIBRMatchReviewController owner) { }

	// RVA: 0x1C151CC Offset: 0x1C151CC VA: 0x1C151CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C15E84 Offset: 0x1C15E84 VA: 0x1C15E84 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1C163F8 Offset: 0x1C163F8 VA: 0x1C163F8
	public void OnReviewClosed() { }

	// RVA: 0x1C16750 Offset: 0x1C16750 VA: 0x1C16750
	private void FinishReviewReplayKitOwnership() { }

	// RVA: 0x1C16860 Offset: 0x1C16860 VA: 0x1C16860
	private void HideExternalReplayKitCtrl() { }

	// RVA: 0x1C167B4 Offset: 0x1C167B4 VA: 0x1C167B4
	private void RestoreExternalReplayKitCtrl() { }

	// RVA: 0x1C16494 Offset: 0x1C16494 VA: 0x1C16494
	private void CancelReviewReplayKitOnClose() { }

	// RVA: 0x1C1691C Offset: 0x1C1691C VA: 0x1C1691C
	private void DeleteCurrentRecordAndFinishCancel(bool resetRecordState) { }

	// RVA: 0x1C161EC Offset: 0x1C161EC VA: 0x1C161EC
	private void UnregisterReplayKitCallbacks() { }

	// RVA: 0x1C16A48 Offset: 0x1C16A48 VA: 0x1C16A48
	private bool IsReviewRecordAvailable() { }

	// RVA: 0x1C16AD4 Offset: 0x1C16AD4 VA: 0x1C16AD4
	private static bool IsReplayKitBusy() { }

	// RVA: 0x1C16B68 Offset: 0x1C16B68 VA: 0x1C16B68
	private void NotifyReviewOperated(GameObject go) { }

	// RVA: 0x1C16BEC Offset: 0x1C16BEC VA: 0x1C16BEC
	private bool IsGameObjectInReview(GameObject go) { }

	// RVA: 0x1C16D8C Offset: 0x1C16D8C VA: 0x1C16D8C
	private void OnReviewUIPress(GameObject go, bool pressed) { }

	// RVA: 0x1C16E64 Offset: 0x1C16E64 VA: 0x1C16E64
	private void OnReviewUIClick(GameObject go) { }

	// RVA: 0x1C16F08 Offset: 0x1C16F08 VA: 0x1C16F08
	private void OnReviewUIDragStart(GameObject go) { }

	// RVA: 0x1C16FAC Offset: 0x1C16FAC VA: 0x1C16FAC
	private void OnReviewUIScroll(GameObject go, float delta) { }

	// RVA: 0x1C17080 Offset: 0x1C17080 VA: 0x1C17080
	private void OnShareClick() { }

	// RVA: 0x1C17300 Offset: 0x1C17300 VA: 0x1C17300
	private void StartReviewRecord() { }

	// RVA: 0x1C1781C Offset: 0x1C1781C VA: 0x1C1781C
	private void OnRecordStateBtnClick() { }

	// RVA: 0x1C171F0 Offset: 0x1C171F0 VA: 0x1C171F0
	private void OnRecordStateClick(bool log = false) { }

	// RVA: 0x1C17878 Offset: 0x1C17878 VA: 0x1C17878
	private void RequestStopReviewRecord(bool log = false) { }

	// RVA: 0x1C17A78 Offset: 0x1C17A78 VA: 0x1C17A78
	private void StopReviewRecord(bool log = false) { }

	// RVA: 0x1C17980 Offset: 0x1C17980 VA: 0x1C17980
	private float GetCurrentRecordSeconds() { }

	// RVA: 0x1C17BB8 Offset: 0x1C17BB8 VA: 0x1C17BB8
	private void TryAutoStopAfterPlaybackEnd() { }

	// RVA: 0x1C17D60 Offset: 0x1C17D60 VA: 0x1C17D60
	private void TryStopPendingRecord() { }

	// RVA: 0x1C17E44 Offset: 0x1C17E44 VA: 0x1C17E44
	private void OnStartRecordCallback(bool result, string message) { }

	// RVA: 0x1C1804C Offset: 0x1C1804C VA: 0x1C1804C
	private void OnInitialiseCallback(ReplayKitInitialisationState state, string message) { }

	// RVA: 0x1C180C0 Offset: 0x1C180C0 VA: 0x1C180C0
	private void OnReplayKitSwitchCallback(bool flag, bool flag1) { }

	// RVA: 0x1C18134 Offset: 0x1C18134 VA: 0x1C18134
	private void OnRecordAvailableCallback(bool result, string message) { }

	// RVA: 0x1C181CC Offset: 0x1C181CC VA: 0x1C181CC
	private void OnStopRecordCallback(bool result, string message) { }

	// RVA: 0x1C182F0 Offset: 0x1C182F0 VA: 0x1C182F0
	private void OnSaveRecordCallback(bool result, string message) { }

	// RVA: 0x1C18428 Offset: 0x1C18428 VA: 0x1C18428
	private void OnVideoRecordStopCallback(ReplayKitVideoInfo ctx) { }

	// RVA: 0x1C186C8 Offset: 0x1C186C8 VA: 0x1C186C8
	private bool IsValidPreviewVideo(ReplayKitVideoInfo info) { }

	// RVA: 0x1C18758 Offset: 0x1C18758 VA: 0x1C18758
	private void FinishInvalidRecordPreview() { }

	// RVA: 0x1C159FC Offset: 0x1C159FC VA: 0x1C159FC
	private void RefreshRecordUI() { }

	// RVA: 0x1C1888C Offset: 0x1C1888C VA: 0x1C1888C
	private void SetRecordStateVisible(bool visible) { }

	// RVA: 0x1C18AAC Offset: 0x1C18AAC VA: 0x1C18AAC
	private void Update() { }

	// RVA: 0x1C175DC Offset: 0x1C175DC VA: 0x1C175DC
	private static void ShowTips(string locKey) { }

	// RVA: 0x1C1772C Offset: 0x1C1772C VA: 0x1C1772C
	private static void HideWaitingControllersForRecord() { }

	// RVA: 0x1C16660 Offset: 0x1C16660 VA: 0x1C16660
	private static void RestoreWaitingControllersAfterRecord() { }

	// RVA: 0x1C18B54 Offset: 0x1C18B54 VA: 0x1C18B54
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1C18BE0 Offset: 0x1C18BE0 VA: 0x1C18BE0
	private void <OnShareClick>b__37_0(bool permission) { }

	// RVA: 0x1C18BFC Offset: 0x1C18BFC VA: 0x1C18BFC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C18C04 Offset: 0x1C18C04 VA: 0x1C18C04
	public void <>iFixBaseProxy_OnUIDestory() { }
}
