// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudUGCDebuggerController : UIBaseController // TypeDefIndex: 22192
{

	// Fields
	private UIHudUGCDebuggerView m_View; // 0xB0
	private bool isExpand; // 0xB8
	private const string NEWBIE_EXIT_GUIDE_HINT_LOC_KEY = "T_54_XJ_NEWBIE_QUIT_PLAYTEST";
	private uint m_NewbieExitGuideDelayCallId; // 0xBC
	private uint m_NewbieExitGuideAutoHideDelayCallId; // 0xC0
	private bool m_NewbieExitGuideShown; // 0xC4
	private UITutorialIndicatorController m_NewbieExitGuideController; // 0xC8
	private bool m_isPaused; // 0xD0
	private UIUGCDebuggerConsole m_debugConsoleWindow; // 0xD8
	private float m_lastDebugActiveTime; // 0xE0
	private float m_maxDebugIdleTime; // 0xE4
	private float m_enterAutoExitDebugTime; // 0xE8
	private bool m_isHealing; // 0xEC

	// Methods

	// RVA: 0x39A4E98 Offset: 0x39A4E98 VA: 0x39A4E98
	public static ResourceID GetResourceID() { }

	// RVA: 0x39A4F44 Offset: 0x39A4F44 VA: 0x39A4F44 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39A5D04 Offset: 0x39A5D04 VA: 0x39A5D04 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x39A59D0 Offset: 0x39A59D0 VA: 0x39A59D0
	private void RefreshDebugButtons() { }

	// RVA: 0x39A6CC8 Offset: 0x39A6CC8 VA: 0x39A6CC8
	private void OnDebugAttachChanged() { }

	// RVA: 0x39A6D28 Offset: 0x39A6D28 VA: 0x39A6D28
	private void OnGamePauseChanged(int stateValue, byte time) { }

	// RVA: 0x39A6F0C Offset: 0x39A6F0C VA: 0x39A6F0C
	private void OnBtnDrop() { }

	// RVA: 0x39A7224 Offset: 0x39A7224 VA: 0x39A7224
	private void OnPauseGameBtn() { }

	// RVA: 0x39A72D8 Offset: 0x39A72D8 VA: 0x39A72D8
	private void OnClickOpenGMCmdBtn() { }

	// RVA: 0x39A7344 Offset: 0x39A7344 VA: 0x39A7344
	private void OnClickOpenConsoleBtn() { }

	// RVA: 0x39A75BC Offset: 0x39A75BC VA: 0x39A75BC
	private void OnGodStateChanged(PlayerGodStateChangedContext ctx) { }

	// RVA: 0x39A76D0 Offset: 0x39A76D0 VA: 0x39A76D0
	private void Update() { }

	// RVA: 0x39A7A20 Offset: 0x39A7A20 VA: 0x39A7A20
	private bool IsDebugIdle() { }

	// RVA: 0x39A779C Offset: 0x39A779C VA: 0x39A779C
	private void CheckDebugIdleExit() { }

	// RVA: 0x39A7B3C Offset: 0x39A7B3C VA: 0x39A7B3C
	private void OnClickGodBtn() { }

	// RVA: 0x39A7BF4 Offset: 0x39A7BF4 VA: 0x39A7BF4
	private void OnHealBuffBtn() { }

	// RVA: 0x39A7D60 Offset: 0x39A7D60 VA: 0x39A7D60
	private void OnKillSelfBtn() { }

	// RVA: 0x39A7E18 Offset: 0x39A7E18 VA: 0x39A7E18
	private void OnTeleportBornBtn() { }

	// RVA: 0x39A7ED0 Offset: 0x39A7ED0 VA: 0x39A7ED0
	private void OnEndCurrentPhaseBtn() { }

	// RVA: 0x39A5748 Offset: 0x39A5748 VA: 0x39A5748
	private void OnLogAdded(UIModelUGCDebugger.LogData ctx) { }

	// RVA: 0x39A7F88 Offset: 0x39A7F88 VA: 0x39A7F88
	private void RefreshBgSprite(Bounds bounds) { }

	// RVA: 0x39A80A4 Offset: 0x39A80A4 VA: 0x39A80A4
	private void UpdatePosByScreenQuadrant(Bounds oriBound, ref Bounds newBounds) { }

	// RVA: 0x39A8394 Offset: 0x39A8394 VA: 0x39A8394
	private void InitDragDropItemBound(Bounds bounds) { }

	// RVA: 0x39A655C Offset: 0x39A655C VA: 0x39A655C
	private void ExpandOrShrinkDebuggerPanel(bool isToExpand) { }

	// RVA: 0x39A68B0 Offset: 0x39A68B0 VA: 0x39A68B0
	private void InitSpaceBtnColliderSize() { }

	// RVA: 0x39A62B8 Offset: 0x39A62B8 VA: 0x39A62B8
	private void TryScheduleNewbieDebuggerExitGuide() { }

	// RVA: 0x39A5FF4 Offset: 0x39A5FF4 VA: 0x39A5FF4
	private void CancelNewbieDebuggerExitGuideTimer() { }

	// RVA: 0x39A8490 Offset: 0x39A8490 VA: 0x39A8490
	private void OnNewbieDebuggerExitGuideTimeReached() { }

	// RVA: 0x39A8798 Offset: 0x39A8798 VA: 0x39A8798
	private void ShowNewbieDebuggerExitGuide(UIWidget targetWidget) { }

	// RVA: 0x39A60B0 Offset: 0x39A60B0 VA: 0x39A60B0
	private void ResetNewbieDebuggerExitGuideController() { }

	// RVA: 0x39A8E10 Offset: 0x39A8E10 VA: 0x39A8E10
	private void ScheduleNewbieDebuggerExitGuideAutoHide() { }

	// RVA: 0x39A8F70 Offset: 0x39A8F70 VA: 0x39A8F70
	private void CancelNewbieDebuggerExitGuideAutoHideTimer() { }

	// RVA: 0x39A902C Offset: 0x39A902C VA: 0x39A902C
	private void OnNewbieDebuggerExitGuideAutoHide() { }

	// RVA: 0x39A9118 Offset: 0x39A9118 VA: 0x39A9118
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x39A91B8 Offset: 0x39A91B8 VA: 0x39A91B8
	private void <OnUIInit>b__8_0() { }

	[CompilerGenerated]
	// RVA: 0x39A91C0 Offset: 0x39A91C0 VA: 0x39A91C0
	private void <CheckDebugIdleExit>b__25_0() { }

	// RVA: 0x39A91F0 Offset: 0x39A91F0 VA: 0x39A91F0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39A91F8 Offset: 0x39A91F8 VA: 0x39A91F8
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
