// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudHackerDetectedController : UIBaseController // TypeDefIndex: 21451
{

	// Fields
	private UIHudHackerDetectedView m_View; // 0xB0
	private Action m_CallBack; // 0xB8
	private int m_ShowTime; // 0xC0
	private float m_CountDownSetTimer; // 0xC4
	private float m_AnimationTime; // 0xC8
	private const string CountDownFormat = "{0}s";
	private const int m_CountDownSetInterval = 1;
	private const int CountDownTime = 5;

	// Methods

	// RVA: 0x35A4C50 Offset: 0x35A4C50 VA: 0x35A4C50
	public static ResourceID GetResourceID() { }

	// RVA: 0x35A4CFC Offset: 0x35A4CFC VA: 0x35A4CFC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35A4F48 Offset: 0x35A4F48 VA: 0x35A4F48
	public void SetDelayCloseAction(Action callback, bool isHackerTeam) { }

	[IteratorStateMachine]
	// RVA: 0x35A5100 Offset: 0x35A5100 VA: 0x35A5100
	private IEnumerator DelayedUpdate() { }

	[IteratorStateMachine]
	// RVA: 0x35A51D4 Offset: 0x35A51D4 VA: 0x35A51D4
	private IEnumerator ProcessUpdateCloseTime() { }

	// RVA: 0x35A52A8 Offset: 0x35A52A8 VA: 0x35A52A8
	private void SendGameEnd() { }

	// RVA: 0x35A53AC Offset: 0x35A53AC VA: 0x35A53AC
	public void .ctor() { }

	// RVA: 0x35A543C Offset: 0x35A543C VA: 0x35A543C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayedUpdate>d__11 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21449
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudHackerDetectedController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x35A51A8 Offset: 0x35A51A8 VA: 0x35A51A8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x35A5444 Offset: 0x35A5444 VA: 0x35A5444 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x35A5448 Offset: 0x35A5448 VA: 0x35A5448 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x35A5524 Offset: 0x35A5524 VA: 0x35A5524 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x35A552C Offset: 0x35A552C VA: 0x35A552C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x35A556C Offset: 0x35A556C VA: 0x35A556C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ProcessUpdateCloseTime>d__12 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21450
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudHackerDetectedController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x35A527C Offset: 0x35A527C VA: 0x35A527C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x35A5574 Offset: 0x35A5574 VA: 0x35A5574 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x35A5578 Offset: 0x35A5578 VA: 0x35A5578 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x35A5874 Offset: 0x35A5874 VA: 0x35A5874 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x35A587C Offset: 0x35A587C VA: 0x35A587C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x35A58BC Offset: 0x35A58BC VA: 0x35A58BC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
