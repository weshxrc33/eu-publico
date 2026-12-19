// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UICollectionTrialScene : UIInGameScene // TypeDefIndex: 27614
{

	// Fields
	private UIHudResetBotController UIHudResetBotCtrl; // 0x1160
	private UIHudCollectionTrialPrivilegeShowController UIHudCollectionTrialPrivilegeShowCtrl; // 0x1168
	private UIHudToxicBehaviorWarningWndController UIHudToxicBehaviorWarningWndCtrl; // 0x1170

	// Methods

	// RVA: 0x4E79ED8 Offset: 0x4E79ED8 VA: 0x4E79ED8 Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4E79F3C Offset: 0x4E79F3C VA: 0x4E79F3C Slot: 12
	protected override void OnInit() { }

	[IteratorStateMachine]
	// RVA: 0x4E79FA0 Offset: 0x4E79FA0 VA: 0x4E79FA0 Slot: 25
	public override IEnumerator OpenHud() { }

	// RVA: 0x4E7A07C Offset: 0x4E7A07C VA: 0x4E7A07C
	public void ShowTipsWnd(string title, string content) { }

	// RVA: 0x4E7A2C8 Offset: 0x4E7A2C8 VA: 0x4E7A2C8 Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4E7A32C Offset: 0x4E7A32C VA: 0x4E7A32C
	public void .ctor() { }

	[DebuggerHidden]
	[CompilerGenerated]
	// RVA: 0x4E7A3B4 Offset: 0x4E7A3B4 VA: 0x4E7A3B4
	private IEnumerator <>n__0() { }

	// RVA: 0x4E7A3BC Offset: 0x4E7A3BC VA: 0x4E7A3BC
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4E7A3C4 Offset: 0x4E7A3C4 VA: 0x4E7A3C4
	public void <>iFixBaseProxy_OnInit() { }

	// RVA: 0x4E7A3CC Offset: 0x4E7A3CC VA: 0x4E7A3CC
	public IEnumerator <>iFixBaseProxy_OpenHud() { }

	// RVA: 0x4E7A3D4 Offset: 0x4E7A3D4 VA: 0x4E7A3D4
	public void <>iFixBaseProxy_OnDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenHud>d__5 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27613
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UICollectionTrialScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4E7A050 Offset: 0x4E7A050 VA: 0x4E7A050
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4E7A3DC Offset: 0x4E7A3DC VA: 0x4E7A3DC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4E7A3E0 Offset: 0x4E7A3E0 VA: 0x4E7A3E0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4E7AB7C Offset: 0x4E7AB7C VA: 0x4E7AB7C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4E7AB84 Offset: 0x4E7AB84 VA: 0x4E7AB84 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4E7ABC4 Offset: 0x4E7ABC4 VA: 0x4E7ABC4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
