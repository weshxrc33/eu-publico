// Dll : Assembly-CSharp.dll
// Namespace: COW
internal abstract class UIHudKillNotificationBaseController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21589
{

	// Fields
	protected UIModelMatch m_Model; // 0xB0
	protected uint m_DelayCallID; // 0xB8
	protected IEnumerator m_KillEnr; // 0xC0
	protected IEnumerator m_TargetPlayerKillEnr; // 0xC8
	protected IEnumerator m_KnockOtherDownEnr; // 0xD0
	protected Queue<MatchModelKillData> m_KillParams; // 0xD8
	protected Queue<MatchModelKillData> m_TargetPlayerParams; // 0xE0
	protected Queue<MatchModelKillData> m_KnockOtherDownParams; // 0xE8

	// Methods

	// RVA: 0x369E2D4 Offset: 0x369E2D4 VA: 0x369E2D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x369E3A0 Offset: 0x369E3A0 VA: 0x369E3A0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x369E5EC Offset: 0x369E5EC VA: 0x369E5EC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x369E66C Offset: 0x369E66C VA: 0x369E66C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x369E6FC Offset: 0x369E6FC VA: 0x369E6FC Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param1) { }

	[IteratorStateMachine]
	// RVA: 0x369EFD8 Offset: 0x369EFD8 VA: 0x369EFD8
	protected IEnumerator OnKill() { }

	//  Slot: 58
	protected abstract void OnKill(Player killer, Player beKiller, MatchModelKillData data);

	[IDTag(1)]
	[IteratorStateMachine]
	// RVA: 0x369F088 Offset: 0x369F088 VA: 0x369F088
	protected IEnumerator OnTargetPlayerKill() { }

	[IDTag(0)]
	// RVA: 0x369F240 Offset: 0x369F240 VA: 0x369F240 Slot: 59
	protected virtual void OnTargetPlayerKill(MatchModelKillData data) { }

	[IteratorStateMachine]
	[IDTag]
	// RVA: 0x369F138 Offset: 0x369F138 VA: 0x369F138
	protected IEnumerator OnKnockOtherDown() { }

	[IDTag(0)]
	// RVA: 0x369F2D0 Offset: 0x369F2D0 VA: 0x369F2D0 Slot: 60
	protected virtual void OnKnockOtherDown(MatchModelKillData param) { }

	// RVA: 0x369F334 Offset: 0x369F334 VA: 0x369F334
	protected void Show(float secs) { }

	// RVA: 0x369F4BC Offset: 0x369F4BC VA: 0x369F4BC
	protected void CancelHide() { }

	// RVA: 0x369F578 Offset: 0x369F578 VA: 0x369F578 Slot: 61
	protected virtual void WaitAndHide() { }

	// RVA: 0x369F5F0 Offset: 0x369F5F0 VA: 0x369F5F0
	protected void .ctor() { }

	// RVA: 0x369F678 Offset: 0x369F678 VA: 0x369F678
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x369F680 Offset: 0x369F680 VA: 0x369F680
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x369F688 Offset: 0x369F688 VA: 0x369F688
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnKill>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21586
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudKillNotificationBaseController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x369F1E8 Offset: 0x369F1E8 VA: 0x369F1E8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x369F690 Offset: 0x369F690 VA: 0x369F690 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x369F694 Offset: 0x369F694 VA: 0x369F694 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x369F924 Offset: 0x369F924 VA: 0x369F924 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x369F92C Offset: 0x369F92C VA: 0x369F92C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x369F96C Offset: 0x369F96C VA: 0x369F96C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnKnockOtherDown>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21587
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudKillNotificationBaseController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x369F2A4 Offset: 0x369F2A4 VA: 0x369F2A4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x369F974 Offset: 0x369F974 VA: 0x369F974 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x369F978 Offset: 0x369F978 VA: 0x369F978 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x369FA74 Offset: 0x369FA74 VA: 0x369FA74 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x369FA7C Offset: 0x369FA7C VA: 0x369FA7C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x369FABC Offset: 0x369FABC VA: 0x369FABC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnTargetPlayerKill>d__15 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21588
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudKillNotificationBaseController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x369F214 Offset: 0x369F214 VA: 0x369F214
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x369FAC4 Offset: 0x369FAC4 VA: 0x369FAC4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x369FAC8 Offset: 0x369FAC8 VA: 0x369FAC8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x369FBC4 Offset: 0x369FBC4 VA: 0x369FBC4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x369FBCC Offset: 0x369FBCC VA: 0x369FBCC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x369FC0C Offset: 0x369FC0C VA: 0x369FC0C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
