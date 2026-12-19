// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UILoneWolfMultiGameScene : UIInGameScene // TypeDefIndex: 27711
{

	// Fields
	private UIHudLWFactionController m_FactionCtrl; // 0x1160
	private UIHudTakeTurnsShopController m_TakeTurnsShopCtrl; // 0x1168
	private UIHudLWMultiMatchInfoController m_MatchInfoInfoCtrl; // 0x1170
	private UIHudLWMultiRoundTransitionController m_RoundTransitionCtrl; // 0x1178
	private UIHudGameShowInfoController m_ShowInfoStyle; // 0x1180
	private UIHudBuffIntroController m_BuffIntroCtrl; // 0x1188
	private UIVFXBuffTrackController m_BuffCtrl; // 0x1190
	private MMEEJCMLFJD m_TakeTurnsShopState; // 0x1198
	private BNIFGNGDPKL m_ShopFlow; // 0x11A0
	private uint m_HideCSShopDelayCallID; // 0x11A4
	private bool m_WaitingForTakeTurnsShopState; // 0x11A8
	private bool m_ShowTips; // 0x11A9
	private UIHudLWMultiDestroyerController m_TeamDestroyCtrl; // 0x11B0

	// Methods

	// RVA: 0x4EFDD54 Offset: 0x4EFDD54 VA: 0x4EFDD54 Slot: 35
	protected override Type GetMatchResultType() { }

	[IteratorStateMachine]
	// RVA: 0x4EFDE1C Offset: 0x4EFDE1C VA: 0x4EFDE1C Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4EFDEF8 Offset: 0x4EFDEF8 VA: 0x4EFDEF8 Slot: 83
	protected override Type BRScoreBoardType() { }

	// RVA: 0x4EFDFC0 Offset: 0x4EFDFC0 VA: 0x4EFDFC0 Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4EFE3E0 Offset: 0x4EFE3E0 VA: 0x4EFE3E0 Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4EFE800 Offset: 0x4EFE800 VA: 0x4EFE800
	public void TryShowShop() { }

	// RVA: 0x4EFE948 Offset: 0x4EFE948 VA: 0x4EFE948
	private void OnCSNewPhaseStarted(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x4EFF1A0 Offset: 0x4EFF1A0 VA: 0x4EFF1A0
	private void ShowRoundResult(UiHudShowCsroundresultContext ctx) { }

	// RVA: 0x4EFF344 Offset: 0x4EFF344 VA: 0x4EFF344
	private void ShowShop(UiHudShowCsshopContext data) { }

	// RVA: 0x4EFF4B8 Offset: 0x4EFF4B8 VA: 0x4EFF4B8
	private void ShowDefaultShop() { }

	// RVA: 0x4EFF020 Offset: 0x4EFF020 VA: 0x4EFF020
	private void OnShowInfoStyle() { }

	// RVA: 0x4EFF778 Offset: 0x4EFF778 VA: 0x4EFF778
	private void ShowTakeTurnsShop(MMEEJCMLFJD shopState, int curRound, int maxRound) { }

	// RVA: 0x4EFFABC Offset: 0x4EFFABC VA: 0x4EFFABC
	public bool WaitingForTakeTurnsShopState() { }

	// RVA: 0x4EFFB20 Offset: 0x4EFFB20 VA: 0x4EFFB20 Slot: 50
	public override void HideCSShop() { }

	// RVA: 0x4EFFC90 Offset: 0x4EFFC90 VA: 0x4EFFC90
	public void OnShowBuffIntro(UiHudShowBuffIntroContext ctx) { }

	// RVA: 0x4EFFF10 Offset: 0x4EFFF10 VA: 0x4EFFF10
	public void OnShowBuffVFX() { }

	// RVA: 0x4F00218 Offset: 0x4F00218 VA: 0x4F00218 Slot: 76
	public override string GetDefeatEndShowKey() { }

	// RVA: 0x4F002A0 Offset: 0x4F002A0 VA: 0x4F002A0 Slot: 63
	public override void ShowTeamKill(float showTime) { }

	// RVA: 0x4F004E8 Offset: 0x4F004E8 VA: 0x4F004E8 Slot: 28
	protected override void OpenObserverHud(ObserverSwitchContext ctx) { }

	// RVA: 0x4F00580 Offset: 0x4F00580 VA: 0x4F00580 Slot: 64
	public override float GetMatchEndDelay() { }

	// RVA: 0x4F0066C Offset: 0x4F0066C VA: 0x4F0066C
	public void .ctor() { }

	[DebuggerHidden]
	[CompilerGenerated]
	// RVA: 0x4F0070C Offset: 0x4F0070C VA: 0x4F0070C
	private IEnumerator <>n__0() { }

	// RVA: 0x4F00714 Offset: 0x4F00714 VA: 0x4F00714
	public Type <>iFixBaseProxy_GetMatchResultType() { }

	// RVA: 0x4F0071C Offset: 0x4F0071C VA: 0x4F0071C
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4F00724 Offset: 0x4F00724 VA: 0x4F00724
	public Type <>iFixBaseProxy_BRScoreBoardType() { }

	// RVA: 0x4F0072C Offset: 0x4F0072C VA: 0x4F0072C
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4F00734 Offset: 0x4F00734 VA: 0x4F00734
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4F0073C Offset: 0x4F0073C VA: 0x4F0073C
	public void <>iFixBaseProxy_HideCSShop() { }

	// RVA: 0x4F00744 Offset: 0x4F00744 VA: 0x4F00744
	public string <>iFixBaseProxy_GetDefeatEndShowKey() { }

	// RVA: 0x4F0074C Offset: 0x4F0074C VA: 0x4F0074C
	public void <>iFixBaseProxy_ShowTeamKill(float P0) { }

	// RVA: 0x4F00754 Offset: 0x4F00754 VA: 0x4F00754
	public void <>iFixBaseProxy_OpenObserverHud(ObserverSwitchContext P0) { }

	// RVA: 0x4F0075C Offset: 0x4F0075C VA: 0x4F0075C
	public float <>iFixBaseProxy_GetMatchEndDelay() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27710
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILoneWolfMultiGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4EFDECC Offset: 0x4EFDECC VA: 0x4EFDECC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4F00764 Offset: 0x4F00764 VA: 0x4F00764 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4F00768 Offset: 0x4F00768 VA: 0x4F00768 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4F00F24 Offset: 0x4F00F24 VA: 0x4F00F24 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4F00F2C Offset: 0x4F00F2C VA: 0x4F00F2C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4F00F6C Offset: 0x4F00F6C VA: 0x4F00F6C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
