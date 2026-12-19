// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIFightClubGameScene : UIInGameScene // TypeDefIndex: 27647
{

	// Fields
	private uint m_HideCSShopDelayCallID; // 0x1160
	private UIHudTakeTurnsShopController m_TakeTurnsShopCtrl; // 0x1168
	private UIHudFightClubMatchInfoController m_MatchInfoInfoCtrl; // 0x1170
	private UIHudFightClubRoundTransitionController m_RoundTransitionCtrl; // 0x1178
	private UIHudCSChooseSkillConfirmController m_CSChooseSkillConfirmCtrl; // 0x1180
	private UIHudBuffIntroController m_BuffIntroCtrl; // 0x1188
	private UIVFXBuffTrackController m_BuffCtrl; // 0x1190
	private MMEEJCMLFJD m_TakeTurnsShopState; // 0x1198
	private BNIFGNGDPKL m_ShopFlow; // 0x11A0
	private bool m_WaitingForTakeTurnsShopState; // 0x11A4

	// Methods

	// RVA: 0x4EBE6F8 Offset: 0x4EBE6F8 VA: 0x4EBE6F8 Slot: 35
	protected override Type GetMatchResultType() { }

	[IteratorStateMachine]
	// RVA: 0x4EBE7C0 Offset: 0x4EBE7C0 VA: 0x4EBE7C0 Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4EBE89C Offset: 0x4EBE89C VA: 0x4EBE89C Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4EBECBC Offset: 0x4EBECBC VA: 0x4EBECBC Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4EBF0DC Offset: 0x4EBF0DC VA: 0x4EBF0DC
	private void OnCSNewPhaseStarted(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x4EBF848 Offset: 0x4EBF848 VA: 0x4EBF848
	private void ShowRoundResult(UiHudShowCsroundresultContext ctx) { }

	// RVA: 0x4EBF9D8 Offset: 0x4EBF9D8 VA: 0x4EBF9D8
	private void ShowShop(UiHudShowCsshopContext data) { }

	// RVA: 0x4EBFB4C Offset: 0x4EBFB4C VA: 0x4EBFB4C
	private void ShowDefaultShop() { }

	// RVA: 0x4EBFE0C Offset: 0x4EBFE0C VA: 0x4EBFE0C
	private void ShowTakeTurnsShop(MMEEJCMLFJD shopState, int curRound, int maxRound) { }

	// RVA: 0x4EC0150 Offset: 0x4EC0150 VA: 0x4EC0150
	public bool WaitingForTakeTurnsShopState() { }

	// RVA: 0x4EC01AC Offset: 0x4EC01AC VA: 0x4EC01AC Slot: 50
	public override void HideCSShop() { }

	// RVA: 0x4EC031C Offset: 0x4EC031C VA: 0x4EC031C
	public void OnShowBuffIntro(UiHudShowBuffIntroContext ctx) { }

	// RVA: 0x4EC059C Offset: 0x4EC059C VA: 0x4EC059C
	public void OnShowBuffVFX() { }

	// RVA: 0x4EC08A4 Offset: 0x4EC08A4 VA: 0x4EC08A4
	public void .ctor() { }

	[DebuggerHidden]
	[CompilerGenerated]
	// RVA: 0x4EC092C Offset: 0x4EC092C VA: 0x4EC092C
	private IEnumerator <>n__0() { }

	// RVA: 0x4EC0934 Offset: 0x4EC0934 VA: 0x4EC0934
	public Type <>iFixBaseProxy_GetMatchResultType() { }

	// RVA: 0x4EC093C Offset: 0x4EC093C VA: 0x4EC093C
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4EC0944 Offset: 0x4EC0944 VA: 0x4EC0944
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4EC094C Offset: 0x4EC094C VA: 0x4EC094C
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4EC0954 Offset: 0x4EC0954 VA: 0x4EC0954
	public void <>iFixBaseProxy_HideCSShop() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__11 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27646
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIFightClubGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4EBE870 Offset: 0x4EBE870 VA: 0x4EBE870
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4EC095C Offset: 0x4EC095C VA: 0x4EC095C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4EC0960 Offset: 0x4EC0960 VA: 0x4EC0960 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4EC0F60 Offset: 0x4EC0F60 VA: 0x4EC0F60 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4EC0F68 Offset: 0x4EC0F68 VA: 0x4EC0F68 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4EC0FA8 Offset: 0x4EC0FA8 VA: 0x4EC0FA8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
