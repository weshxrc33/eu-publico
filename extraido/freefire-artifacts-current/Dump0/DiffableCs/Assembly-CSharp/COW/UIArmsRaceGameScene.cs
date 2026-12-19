// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIArmsRaceGameScene : UIInGameScene // TypeDefIndex: 27606
{

	// Fields
	private UIHudArmsListController m_ArmsListWndCtrl; // 0x1160
	private UIHUDArmsRaceMatchInfoController m_UIHUDArmsRaceMatchInfoController; // 0x1168
	private UIHUDArmsRaceKillPointsController m_UIHUDArmsRaceKillPointsController; // 0x1170
	private UIHUDArmsRaceTeamMatchInfoController m_UIHUDArmsRaceTeamMatchInfoController; // 0x1178
	private UIHUDTeamArmsRaceScoreBoardController m_UIHUDTeamArmsRaceScoreBoardController; // 0x1180
	private UIHUDArmsRaceBonusCardController m_BonusCardController; // 0x1188
	private bool m_IntroInfoDone; // 0x1190

	// Methods

	[IteratorStateMachine]
	// RVA: 0x4E732D0 Offset: 0x4E732D0 VA: 0x4E732D0 Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4E733AC Offset: 0x4E733AC VA: 0x4E733AC Slot: 52
	protected override UIHudWeaponInfoController OpenCommonWeaponPanel() { }

	// RVA: 0x4E73440 Offset: 0x4E73440 VA: 0x4E73440 Slot: 53
	protected override UIHudWeaponSwitchController OpenCommonWeaponSwitchPanel() { }

	// RVA: 0x4E734D4 Offset: 0x4E734D4 VA: 0x4E734D4 Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4E7372C Offset: 0x4E7372C VA: 0x4E7372C Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4E73984 Offset: 0x4E73984 VA: 0x4E73984 Slot: 36
	protected override void CloseAllUIs() { }

	// RVA: 0x4E739FC Offset: 0x4E739FC VA: 0x4E739FC
	public void OnArmsListDataReady() { }

	// RVA: 0x4E73D24 Offset: 0x4E73D24 VA: 0x4E73D24
	public void OnIntroInfoDone() { }

	// RVA: 0x4E73A5C Offset: 0x4E73A5C VA: 0x4E73A5C
	private void TryShowArmsList() { }

	// RVA: 0x4E73D90 Offset: 0x4E73D90 VA: 0x4E73D90 Slot: 55
	protected override bool IsNeedDirectionRuler() { }

	// RVA: 0x4E73DEC Offset: 0x4E73DEC VA: 0x4E73DEC Slot: 56
	protected override bool IsNeedQuickSwitchHUD() { }

	// RVA: 0x4E73E48 Offset: 0x4E73E48 VA: 0x4E73E48 Slot: 57
	protected override bool IsNeedMedkitController() { }

	// RVA: 0x4E73EA4 Offset: 0x4E73EA4 VA: 0x4E73EA4 Slot: 60
	protected override bool IsNeedSafeZoneInfoController() { }

	// RVA: 0x4E73F00 Offset: 0x4E73F00 VA: 0x4E73F00 Slot: 66
	protected override void OnOpenHudInPregame() { }

	// RVA: 0x4E741C8 Offset: 0x4E741C8 VA: 0x4E741C8 Slot: 68
	protected override void OnOpenHudBeginFight() { }

	// RVA: 0x4E743B0 Offset: 0x4E743B0 VA: 0x4E743B0
	public void OpenScoreBoard() { }

	// RVA: 0x4E74494 Offset: 0x4E74494 VA: 0x4E74494 Slot: 35
	protected override Type GetMatchResultType() { }

	// RVA: 0x4E745C8 Offset: 0x4E745C8 VA: 0x4E745C8
	private void OnBonusCardCome() { }

	// RVA: 0x4E74748 Offset: 0x4E74748 VA: 0x4E74748
	private void OnStartMatchEndShow() { }

	// RVA: 0x4E7488C Offset: 0x4E7488C VA: 0x4E7488C
	public void .ctor() { }

	[CompilerGenerated]
	[DebuggerHidden]
	// RVA: 0x4E74914 Offset: 0x4E74914 VA: 0x4E74914
	private IEnumerator <>n__0() { }

	[CompilerGenerated]
	// RVA: 0x4E7491C Offset: 0x4E7491C VA: 0x4E7491C
	private void <OnOpenHudInPregame>b__20_0() { }

	// RVA: 0x4E749F8 Offset: 0x4E749F8 VA: 0x4E749F8
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4E74A00 Offset: 0x4E74A00 VA: 0x4E74A00
	public UIHudWeaponInfoController <>iFixBaseProxy_OpenCommonWeaponPanel() { }

	// RVA: 0x4E74A08 Offset: 0x4E74A08 VA: 0x4E74A08
	public UIHudWeaponSwitchController <>iFixBaseProxy_OpenCommonWeaponSwitchPanel() { }

	// RVA: 0x4E74A10 Offset: 0x4E74A10 VA: 0x4E74A10
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4E74A18 Offset: 0x4E74A18 VA: 0x4E74A18
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4E74A20 Offset: 0x4E74A20 VA: 0x4E74A20
	public void <>iFixBaseProxy_CloseAllUIs() { }

	// RVA: 0x4E74A28 Offset: 0x4E74A28 VA: 0x4E74A28
	public bool <>iFixBaseProxy_IsNeedDirectionRuler() { }

	// RVA: 0x4E74A30 Offset: 0x4E74A30 VA: 0x4E74A30
	public bool <>iFixBaseProxy_IsNeedQuickSwitchHUD() { }

	// RVA: 0x4E74A38 Offset: 0x4E74A38 VA: 0x4E74A38
	public bool <>iFixBaseProxy_IsNeedMedkitController() { }

	// RVA: 0x4E74A40 Offset: 0x4E74A40 VA: 0x4E74A40
	public bool <>iFixBaseProxy_IsNeedSafeZoneInfoController() { }

	// RVA: 0x4E74A48 Offset: 0x4E74A48 VA: 0x4E74A48
	public void <>iFixBaseProxy_OnOpenHudInPregame() { }

	// RVA: 0x4E74A50 Offset: 0x4E74A50 VA: 0x4E74A50
	public void <>iFixBaseProxy_OnOpenHudBeginFight() { }

	// RVA: 0x4E74A58 Offset: 0x4E74A58 VA: 0x4E74A58
	public Type <>iFixBaseProxy_GetMatchResultType() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__7 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27605
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIArmsRaceGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4E73380 Offset: 0x4E73380 VA: 0x4E73380
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4E74A60 Offset: 0x4E74A60 VA: 0x4E74A60 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4E74A64 Offset: 0x4E74A64 VA: 0x4E74A64 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4E74FF4 Offset: 0x4E74FF4 VA: 0x4E74FF4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4E74FFC Offset: 0x4E74FFC VA: 0x4E74FFC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4E7503C Offset: 0x4E7503C VA: 0x4E7503C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
