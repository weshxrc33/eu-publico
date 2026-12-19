// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class SceneEditUploadTask // TypeDefIndex: 32852
{

	// Fields
	private MonoBehaviour m_MonoBehaviour; // 0x10
	private int m_TaskId; // 0x18
	private List<UploadInfo> m_UploadList; // 0x20
	private string m_UploadError; // 0x28
	private Coroutine m_Coroutine; // 0x30
	private Action<int> m_SuccessCallback; // 0x38
	private Action<int> m_FailureCallback; // 0x40

	// Methods

	// RVA: 0x57698CC Offset: 0x57698CC VA: 0x57698CC
	public void .ctor(MonoBehaviour mono, int taskId, List<UploadInfo> data, Action<int> onSuccess, Action<int> onFailure) { }

	// RVA: 0x5769954 Offset: 0x5769954 VA: 0x5769954
	public void StartTask() { }

	// RVA: 0x5769B44 Offset: 0x5769B44 VA: 0x5769B44
	public void StopTask() { }

	[IteratorStateMachine]
	// RVA: 0x5769A9C Offset: 0x5769A9C VA: 0x5769A9C
	private IEnumerator UploadRoutine() { }

	[IteratorStateMachine]
	// RVA: 0x5769C54 Offset: 0x5769C54 VA: 0x5769C54
	private IEnumerator UploadOneFileWithRetry(UploadInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <UploadOneFileWithRetry>d__11 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32850
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UploadInfo info; // 0x20
	public SceneEditUploadTask <>4__this; // 0x28
	private int <retryCount>5__2; // 0x30
	private UnityWebRequest <www>5__3; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5769D20 Offset: 0x5769D20 VA: 0x5769D20
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x5769D4C Offset: 0x5769D4C VA: 0x5769D4C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5769D50 Offset: 0x5769D50 VA: 0x5769D50 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5769FE4 Offset: 0x5769FE4 VA: 0x5769FE4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5769FEC Offset: 0x5769FEC VA: 0x5769FEC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x576A02C Offset: 0x576A02C VA: 0x576A02C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <UploadRoutine>d__10 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32851
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public SceneEditUploadTask <>4__this; // 0x20
	private bool <success>5__2; // 0x28
	private List.Enumerator<UploadInfo> <>7__wrap2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5769C28 Offset: 0x5769C28 VA: 0x5769C28
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x576A034 Offset: 0x576A034 VA: 0x576A034 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x576A0AC Offset: 0x576A0AC VA: 0x576A0AC Slot: 6
	private bool MoveNext() { }

	// RVA: 0x576A3F0 Offset: 0x576A3F0 VA: 0x576A3F0
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x576A480 Offset: 0x576A480 VA: 0x576A480 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x576A488 Offset: 0x576A488 VA: 0x576A488 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x576A4C8 Offset: 0x576A4C8 VA: 0x576A4C8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
