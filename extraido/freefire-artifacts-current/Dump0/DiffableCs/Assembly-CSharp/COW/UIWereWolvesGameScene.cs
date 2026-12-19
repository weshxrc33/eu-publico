// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIWereWolvesGameScene : UIInGameScene // TypeDefIndex: 27763
{

	// Fields
	private UIHudWereWolvesTaskController m_HudTask; // 0x1160
	private UIHudWereWolvesVoteController m_HudVote; // 0x1168
	private UIHUDWolfKillActionController m_WolfKill; // 0x1170
	private UIHUDSelfInfoController m_SelfInfo; // 0x1178
	private UIHudWereWolvesInteractController m_Interact; // 0x1180
	private UIHUDReadyVote m_ReadyVote; // 0x1188
	private UIHUDUseTrapController m_UseTrapController; // 0x1190
	private Dictionary<uint, List<UIBaseController>> m_PhaseShowControllerMap; // 0x1198
	private BJBFCMJECML m_CurPhase; // 0x11A0
	private Dictionary<UIHudTaskNameIconController, bool> m_ActiveTaskNameIconMap; // 0x11A8
	private UIHudWereWolvesVoiceEngineController m_VoiceController; // 0x11B0
	private UIHudMovingJoystickController m_MoveBtn; // 0x11B8
	private UIHudWereWolvesInfoController m_GameInfoHUD; // 0x11C0
	private UIBigMapController m_BigMap; // 0x11C8
	private UIHudWolfTaskController m_WolfTask; // 0x11D0
	private UIHUDWereWolvesPrepareInfoController m_PrepareInfoController; // 0x11D8
	private UIHudModeIntroInfoController m_IntroController; // 0x11E0
	private UIHUDWereWolvesCampInfoController m_CampInfoController; // 0x11E8
	private UIHUDWereWolvesEndShowTime m_EndShowTime; // 0x11F0
	private UIHudJumpController m_JumpCtrl; // 0x11F8
	private UIHUDTrapActionController m_TrapRescureAction; // 0x1200
	private UIHUDTrapActionController m_InTrapAction; // 0x1208
	private UIHUDWereWolvesUsePredictTool m_UsePredict; // 0x1210
	private UIHUDWereWolvesPredictToolCountDown m_PredictCountDown; // 0x1218

	// Methods

	[IteratorStateMachine]
	// RVA: 0x4F53D54 Offset: 0x4F53D54 VA: 0x4F53D54 Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4F53E30 Offset: 0x4F53E30 VA: 0x4F53E30 Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4F545AC Offset: 0x4F545AC VA: 0x4F545AC Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4F54D28 Offset: 0x4F54D28 VA: 0x4F54D28 Slot: 32
	public override UIBigMapController GetBigMap() { }

	// RVA: 0x4F54D88 Offset: 0x4F54D88 VA: 0x4F54D88
	private void OnPlayerRoleChange(UiWerewolvesPlayerroleChangeContext ctx) { }

	// RVA: 0x4F54E10 Offset: 0x4F54E10 VA: 0x4F54E10
	private void ProcessLocalPlayerRoleChange(PIMLMPFHFNI role) { }

	// RVA: 0x4F55948 Offset: 0x4F55948 VA: 0x4F55948
	private void OnShowTaskPanel(UiShowTaskpanelContext ctx) { }

	// RVA: 0x4F55C54 Offset: 0x4F55C54 VA: 0x4F55C54
	private void OnShowVotePanel(bool isShow) { }

	// RVA: 0x4F55D24 Offset: 0x4F55D24 VA: 0x4F55D24
	private void OnPlayerReadyVote(int value) { }

	// RVA: 0x4F55DB0 Offset: 0x4F55DB0 VA: 0x4F55DB0
	private void OnPlayerExitReadyVote(UiWerewolvesExitReadyVoteContext ctx) { }

	// RVA: 0x4F55EE4 Offset: 0x4F55EE4 VA: 0x4F55EE4
	private void OnBuffNoMap(bool noMap) { }

	// RVA: 0x4F56100 Offset: 0x4F56100 VA: 0x4F56100
	private void ShowOrHideTaskName(bool isShow) { }

	// RVA: 0x4F563D8 Offset: 0x4F563D8 VA: 0x4F563D8
	public void OpenMiniMap() { }

	// RVA: 0x4F56640 Offset: 0x4F56640 VA: 0x4F56640
	public void OpenBigMap() { }

	// RVA: 0x4F56A5C Offset: 0x4F56A5C VA: 0x4F56A5C
	public void OpenMoveBtn() { }

	// RVA: 0x4F56BE4 Offset: 0x4F56BE4 VA: 0x4F56BE4
	public void OpenInteract() { }

	// RVA: 0x4F56DB8 Offset: 0x4F56DB8 VA: 0x4F56DB8
	public void OpenReadyVote() { }

	// RVA: 0x4F57004 Offset: 0x4F57004 VA: 0x4F57004
	public void OpenVoteResult() { }

	// RVA: 0x4F572AC Offset: 0x4F572AC VA: 0x4F572AC
	public void OpenTaskHUD() { }

	// RVA: 0x4F57480 Offset: 0x4F57480 VA: 0x4F57480
	public void OpenVoteHUD() { }

	// RVA: 0x4F576C8 Offset: 0x4F576C8 VA: 0x4F576C8
	private void OpenGameInfoHUD() { }

	// RVA: 0x4F551BC Offset: 0x4F551BC VA: 0x4F551BC
	private void OpenTaskList() { }

	// RVA: 0x4F55788 Offset: 0x4F55788 VA: 0x4F55788
	private void OpenTaskWolfList() { }

	// RVA: 0x4F555B4 Offset: 0x4F555B4 VA: 0x4F555B4
	private void OpenWolfTask() { }

	// RVA: 0x4F57910 Offset: 0x4F57910 VA: 0x4F57910
	private void OpenWolfCount() { }

	// RVA: 0x4F57BB8 Offset: 0x4F57BB8 VA: 0x4F57BB8
	private void OpenVoiceEngine() { }

	// RVA: 0x4F57CBC Offset: 0x4F57CBC VA: 0x4F57CBC
	private void CloseVoiceEngine() { }

	// RVA: 0x4F57DA0 Offset: 0x4F57DA0 VA: 0x4F57DA0
	private void OpenPrepareHUD() { }

	// RVA: 0x4F57F74 Offset: 0x4F57F74 VA: 0x4F57F74
	private void OpenSpeedUpHUD() { }

	// RVA: 0x4F5537C Offset: 0x4F5537C VA: 0x4F5537C
	private void OpenWolfKillHUD() { }

	// RVA: 0x4F580F8 Offset: 0x4F580F8 VA: 0x4F580F8
	private void OpenIntroInfoHUD() { }

	// RVA: 0x4F58208 Offset: 0x4F58208 VA: 0x4F58208
	public void OpenCampInfo(bool isWolf, int wolfCount, List<byte> wolfsColorIndex, bool isPredictToolOwner) { }

	// RVA: 0x4F58494 Offset: 0x4F58494 VA: 0x4F58494
	public void OpenHumanKilledHUD(HMGPJFPFGNN humanPlayerID, HMGPJFPFGNN wolfPlayerID, bool isFinalKill) { }

	// RVA: 0x4F58734 Offset: 0x4F58734 VA: 0x4F58734
	public void OnNewPhaseCome(uint id) { }

	// RVA: 0x4F58E68 Offset: 0x4F58E68 VA: 0x4F58E68
	public void OpenEndShowTime() { }

	// RVA: 0x4F58F6C Offset: 0x4F58F6C VA: 0x4F58F6C
	public void OpenMatchResult() { }

	// RVA: 0x4F590D4 Offset: 0x4F590D4 VA: 0x4F590D4
	public void OpenJumpBtn() { }

	// RVA: 0x4F5925C Offset: 0x4F5925C VA: 0x4F5925C
	private void OnLocalPlayerBunkerStateCome(bool isInBunker) { }

	// RVA: -1 Offset: -1
	public T OpenUIByGamePhase<T>(Transform parent, Vector3 localPosition, EUIAnchor anchor, List<uint> gamePhases) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EAB10 Offset: 0x79EAB10 VA: 0x79EAB10
	|-UIWereWolvesGameScene.OpenUIByGamePhase<object>
	*/

	// RVA: 0x4F59708 Offset: 0x4F59708 VA: 0x4F59708
	public void OnAddTaskNameController(UIHudTaskNameIconController controller) { }

	// RVA: 0x4F59808 Offset: 0x4F59808 VA: 0x4F59808
	public void OnRemoveTaskNameController(UIHudTaskNameIconController controller) { }

	// RVA: 0x4F59904 Offset: 0x4F59904 VA: 0x4F59904
	private UIHudTaskNameIconController FindNearestTaskNameIcon() { }

	// RVA: 0x4F59CF0 Offset: 0x4F59CF0 VA: 0x4F59CF0
	public void BeginTutorial(bool isWolf) { }

	// RVA: 0x4F59D6C Offset: 0x4F59D6C VA: 0x4F59D6C
	private void ShowTaskIconTurorial(bool isWolf) { }

	// RVA: 0x4F59E68 Offset: 0x4F59E68 VA: 0x4F59E68
	private void ShowKillTutorial() { }

	// RVA: 0x4F5A01C Offset: 0x4F5A01C VA: 0x4F5A01C
	private void OnShowWolfDestroyTutorial() { }

	// RVA: 0x4F5A194 Offset: 0x4F5A194 VA: 0x4F5A194
	private void OnShowWolfFakeTaskTutorial() { }

	// RVA: 0x4F5A1F8 Offset: 0x4F5A1F8 VA: 0x4F5A1F8
	public void ShowFinalTaskComplete(string nickName) { }

	// RVA: 0x4F5A2E4 Offset: 0x4F5A2E4 VA: 0x4F5A2E4
	private void OnTrapCountUpdate(int count) { }

	// RVA: 0x4F5A5AC Offset: 0x4F5A5AC VA: 0x4F5A5AC
	private void OnRefreshTrapRescureShow(UiWerewolvesRrefreshTrapRescureShowContext ctx) { }

	// RVA: 0x4F5A7C0 Offset: 0x4F5A7C0 VA: 0x4F5A7C0
	private void OnRefreshInTrapState(int inTrapEndTimeMS) { }

	// RVA: 0x4F5AA98 Offset: 0x4F5AA98 VA: 0x4F5AA98
	private void InTrapDisableOperationUI(bool isDisable) { }

	// RVA: 0x4F5AE3C Offset: 0x4F5AE3C VA: 0x4F5AE3C
	private void OnPredictToolEndTimeCome(int value) { }

	// RVA: 0x4F5B308 Offset: 0x4F5B308 VA: 0x4F5B308
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4F5B41C Offset: 0x4F5B41C VA: 0x4F5B41C
	private void <OpenIntroInfoHUD>b__47_0() { }

	// RVA: 0x4F5B5C0 Offset: 0x4F5B5C0 VA: 0x4F5B5C0
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4F5B5C8 Offset: 0x4F5B5C8 VA: 0x4F5B5C8
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4F5B5D0 Offset: 0x4F5B5D0 VA: 0x4F5B5D0
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4F5B5D8 Offset: 0x4F5B5D8 VA: 0x4F5B5D8
	public UIBigMapController <>iFixBaseProxy_GetBigMap() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27762
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIWereWolvesGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4F53E04 Offset: 0x4F53E04 VA: 0x4F53E04
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4F5B5E0 Offset: 0x4F5B5E0 VA: 0x4F5B5E0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4F5B5E4 Offset: 0x4F5B5E4 VA: 0x4F5B5E4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4F5B830 Offset: 0x4F5B830 VA: 0x4F5B830 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4F5B838 Offset: 0x4F5B838 VA: 0x4F5B838 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4F5B878 Offset: 0x4F5B878 VA: 0x4F5B878 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
