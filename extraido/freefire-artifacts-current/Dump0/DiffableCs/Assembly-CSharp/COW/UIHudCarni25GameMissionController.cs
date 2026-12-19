// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCarni25GameMissionController : UIBaseController, IGameMissionTopEventUI, IGameMissionCountdownUI // TypeDefIndex: 21209
{

	// Fields
	private UIHudCarni25GameMissionView m_View; // 0xB0
	private UITimeLabelHelper m_TimeLabelHelper; // 0xB8
	private float m_ActivityProgress; // 0xC0
	private float m_EventProgress; // 0xC4
	private uint m_ActivityState; // 0xC8
	private float m_UpdateIntervalElapsedTime; // 0xCC

	// Properties
	public bool HasCountdown { get; }

	// Methods

	// RVA: 0x3461C38 Offset: 0x3461C38 VA: 0x3461C38 Slot: 58
	public bool get_HasCountdown() { }

	// RVA: 0x3461D24 Offset: 0x3461D24 VA: 0x3461D24
	public static ResourceID GetResourceID() { }

	// RVA: 0x3461DD8 Offset: 0x3461DD8 VA: 0x3461DD8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x346209C Offset: 0x346209C VA: 0x346209C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x34622C8 Offset: 0x34622C8 VA: 0x34622C8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3462334 Offset: 0x3462334 VA: 0x3462334
	public void SetViewData() { }

	// RVA: 0x3462390 Offset: 0x3462390 VA: 0x3462390 Slot: 56
	public float NeedHeight() { }

	// RVA: 0x3462404 Offset: 0x3462404 VA: 0x3462404
	private void OnCarniModuleReady() { }

	// RVA: 0x34626C0 Offset: 0x34626C0 VA: 0x34626C0 Slot: 57
	public void InitDataOnOpenFromGameMissionUI(object data) { }

	// RVA: 0x34624DC Offset: 0x34624DC VA: 0x34624DC
	private void UpdateLayoutContentAfterTimelineSetup(DIAHCIBDPMA activityInfo) { }

	// RVA: 0x3462728 Offset: 0x3462728 VA: 0x3462728
	private void RefreshAllChildAnchors(UIWidget parent) { }

	// RVA: 0x3462108 Offset: 0x3462108 VA: 0x3462108
	private void UpdateUIView() { }

	// RVA: 0x3462B2C Offset: 0x3462B2C VA: 0x3462B2C
	private void SetActivityState(int gameTimeMilliSec, DIAHCIBDPMA activityTimeInfo) { }

	// RVA: 0x3463074 Offset: 0x3463074 VA: 0x3463074
	private bool IsInActivity(MFPHEGABKKA state) { }

	// RVA: 0x346281C Offset: 0x346281C VA: 0x346281C
	private float CalActivityProgress(int gameTimeMilliSec, DIAHCIBDPMA activityInfo) { }

	// RVA: 0x34628F8 Offset: 0x34628F8 VA: 0x34628F8
	private void SetActivityProgress(float value) { }

	// RVA: 0x3462A80 Offset: 0x3462A80 VA: 0x3462A80
	private void SetEventProgress(float value) { }

	// RVA: 0x34629A4 Offset: 0x34629A4 VA: 0x34629A4
	private float CallEventProgress(int gameTimeMilliSec, DIAHCIBDPMA activityInfo) { }

	// RVA: 0x34630E4 Offset: 0x34630E4 VA: 0x34630E4
	private void Update() { }

	// RVA: 0x34631D4 Offset: 0x34631D4 VA: 0x34631D4
	private void UpdateByInterval(float deltaTime) { }

	// RVA: 0x346327C Offset: 0x346327C VA: 0x346327C
	public void .ctor() { }

	// RVA: 0x3463304 Offset: 0x3463304 VA: 0x3463304
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x346330C Offset: 0x346330C VA: 0x346330C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3463314 Offset: 0x3463314 VA: 0x3463314
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
