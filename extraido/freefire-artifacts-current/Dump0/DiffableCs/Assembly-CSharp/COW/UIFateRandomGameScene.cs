// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIFateRandomGameScene : UIInGameScene // TypeDefIndex: 27645
{

	// Fields
	private UIFateRandomGameSubmode_Base m_subModeScene; // 0x1160
	private KMCHKHHOPMG m_subMode; // 0x1168
	private bool m_isStartFight; // 0x116C
	private UIHudPopupController m_waitTip; // 0x1170

	// Methods

	// RVA: 0x4EBD9C4 Offset: 0x4EBD9C4 VA: 0x4EBD9C4
	public void OnConfirmSubMode(KMCHKHHOPMG msgModeId, bool isStartFight) { }

	[IteratorStateMachine]
	// RVA: 0x4EBDBF0 Offset: 0x4EBDBF0 VA: 0x4EBDBF0 Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4EBDCCC Offset: 0x4EBDCCC VA: 0x4EBDCCC Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4EBDF20 Offset: 0x4EBDF20 VA: 0x4EBDF20
	private void OnGameLoadingOver() { }

	// RVA: 0x4EBE060 Offset: 0x4EBE060 VA: 0x4EBE060
	private void ShowFateRandomTeamZone(UiFaterandomShowTeamBornPointsContext ctx) { }

	// RVA: 0x4EBE1B4 Offset: 0x4EBE1B4 VA: 0x4EBE1B4
	private void OnFateRandomStartFight() { }

	// RVA: 0x4EBE0C8 Offset: 0x4EBE0C8 VA: 0x4EBE0C8
	private void CloseTip() { }

	// RVA: 0x4EBE22C Offset: 0x4EBE22C VA: 0x4EBE22C Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4EBE480 Offset: 0x4EBE480 VA: 0x4EBE480 Slot: 35
	protected override Type GetMatchResultType() { }

	// RVA: 0x4EBE548 Offset: 0x4EBE548 VA: 0x4EBE548
	public void .ctor() { }

	[DebuggerHidden]
	[CompilerGenerated]
	// RVA: 0x4EBE5D0 Offset: 0x4EBE5D0 VA: 0x4EBE5D0
	private IEnumerator <>n__0() { }

	// RVA: 0x4EBE5D8 Offset: 0x4EBE5D8 VA: 0x4EBE5D8
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4EBE5E0 Offset: 0x4EBE5E0 VA: 0x4EBE5E0
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4EBE5E8 Offset: 0x4EBE5E8 VA: 0x4EBE5E8
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4EBE5F0 Offset: 0x4EBE5F0 VA: 0x4EBE5F0
	public Type <>iFixBaseProxy_GetMatchResultType() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__5 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27644
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIFateRandomGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4EBDCA0 Offset: 0x4EBDCA0 VA: 0x4EBDCA0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4EBE5F8 Offset: 0x4EBE5F8 VA: 0x4EBE5F8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4EBE5FC Offset: 0x4EBE5FC VA: 0x4EBE5FC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4EBE6A8 Offset: 0x4EBE6A8 VA: 0x4EBE6A8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4EBE6B0 Offset: 0x4EBE6B0 VA: 0x4EBE6B0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4EBE6F0 Offset: 0x4EBE6F0 VA: 0x4EBE6F0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
