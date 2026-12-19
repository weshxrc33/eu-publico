// Dll : Assembly-CSharp.dll
// Namespace: 
public class MobileReplayAgain : MonoBehaviour // TypeDefIndex: 263
{

	// Fields
	private int m_CurrentTimes; // 0x20
	private int m_AllTimes; // 0x24
	private MobileReplayInfo m_MobileReplayInfo; // 0x28
	private Coroutine m_Coroutine; // 0x30

	// Methods

	// RVA: 0x1FD43A0 Offset: 0x1FD43A0 VA: 0x1FD43A0
	public bool TryStartCoroutineOrDestroy() { }

	[IteratorStateMachine]
	// RVA: 0x1FD447C Offset: 0x1FD447C VA: 0x1FD447C
	private IEnumerator ReplayAgain() { }

	// RVA: 0x1FD4520 Offset: 0x1FD4520 VA: 0x1FD4520
	public void SetTimesAndInfo(int replayTimes, MobileReplayInfo info) { }

	// RVA: 0x1FD4554 Offset: 0x1FD4554 VA: 0x1FD4554
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ReplayAgain>d__5 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 262
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MobileReplayAgain <>4__this; // 0x20
	private int <i>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1FD44F4 Offset: 0x1FD44F4 VA: 0x1FD44F4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1FD455C Offset: 0x1FD455C VA: 0x1FD455C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1FD4560 Offset: 0x1FD4560 VA: 0x1FD4560 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1FD4698 Offset: 0x1FD4698 VA: 0x1FD4698 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1FD46A0 Offset: 0x1FD46A0 VA: 0x1FD46A0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1FD46E0 Offset: 0x1FD46E0 VA: 0x1FD46E0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
