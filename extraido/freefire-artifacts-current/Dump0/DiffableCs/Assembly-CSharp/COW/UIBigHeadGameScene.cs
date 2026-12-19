// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIBigHeadGameScene : UIInGameScene // TypeDefIndex: 27610
{

	// Fields
	private bool m_isStartFight; // 0x1160
	private bool m_HasShowTips; // 0x1161
	private UIHudPopupController m_waitTip; // 0x1168
	private uint m_DelayCallId; // 0x1170
	private UIHudBigHeadProgressBarController m_UIHudBigHeadProgressBarController; // 0x1178
	private UIHudBigHeadScoreInfoController m_UIHudBigHeadScoreInfoController; // 0x1180

	// Methods

	[IteratorStateMachine]
	// RVA: 0x4E761B0 Offset: 0x4E761B0 VA: 0x4E761B0 Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4E7628C Offset: 0x4E7628C VA: 0x4E7628C
	public void SetBigHeadScoreInfoCtrl(UIHudBigHeadScoreInfoController ctrl) { }

	// RVA: 0x4E76300 Offset: 0x4E76300 VA: 0x4E76300 Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4E76534 Offset: 0x4E76534 VA: 0x4E76534 Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4E76784 Offset: 0x4E76784 VA: 0x4E76784
	private void CloseTip() { }

	// RVA: 0x4E7687C Offset: 0x4E7687C VA: 0x4E7687C
	private void ShowBigHeadRandomTeamZone(UiFaterandomShowTeamBornPointsContext ctx) { }

	// RVA: 0x4E768E4 Offset: 0x4E768E4 VA: 0x4E768E4
	private void OnBigHeadStartFight() { }

	// RVA: 0x4E76A70 Offset: 0x4E76A70 VA: 0x4E76A70
	private void OnGameLoadingOver() { }

	// RVA: 0x4E76CEC Offset: 0x4E76CEC VA: 0x4E76CEC
	private void OnIntroClose() { }

	// RVA: 0x4E76EB0 Offset: 0x4E76EB0 VA: 0x4E76EB0 Slot: 82
	public override void OnAddPlayer(Player p) { }

	// RVA: 0x4E76FA4 Offset: 0x4E76FA4 VA: 0x4E76FA4
	public uint GetLeadingTeamID() { }

	// RVA: 0x4E7707C Offset: 0x4E7707C VA: 0x4E7707C
	public void .ctor() { }

	[DebuggerHidden]
	[CompilerGenerated]
	// RVA: 0x4E77104 Offset: 0x4E77104 VA: 0x4E77104
	private IEnumerator <>n__0() { }

	// RVA: 0x4E7710C Offset: 0x4E7710C VA: 0x4E7710C
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4E77114 Offset: 0x4E77114 VA: 0x4E77114
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4E7711C Offset: 0x4E7711C VA: 0x4E7711C
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4E77124 Offset: 0x4E77124 VA: 0x4E77124
	public void <>iFixBaseProxy_OnAddPlayer(Player P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__6 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27609
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBigHeadGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4E76260 Offset: 0x4E76260 VA: 0x4E76260
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4E7712C Offset: 0x4E7712C VA: 0x4E7712C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4E77130 Offset: 0x4E77130 VA: 0x4E77130 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4E77380 Offset: 0x4E77380 VA: 0x4E77380 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4E77388 Offset: 0x4E77388 VA: 0x4E77388 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4E773C8 Offset: 0x4E773C8 VA: 0x4E773C8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
