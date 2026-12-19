// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMetropolisTokenFly : MonoBehaviour // TypeDefIndex: 17993
{

	// Fields
	public Animation Anim; // 0x20
	public TweenPosition TWPosition; // 0x28
	private Action<UIHudMetropolisTokenFly> m_EndCall; // 0x30
	private Coroutine m_PlayCoroutine; // 0x38

	// Methods

	// RVA: 0x2542970 Offset: 0x2542970 VA: 0x2542970
	public void Play(Vector3 startPos, Vector3 endPos) { }

	// RVA: 0x2542B3C Offset: 0x2542B3C VA: 0x2542B3C
	private void Stop() { }

	// RVA: 0x2542BE4 Offset: 0x2542BE4 VA: 0x2542BE4
	public void SetEndCallBack(Action<UIHudMetropolisTokenFly> endCall) { }

	[IteratorStateMachine]
	// RVA: 0x2542C54 Offset: 0x2542C54 VA: 0x2542C54
	private IEnumerator PlayAndWaitingForAnimationOver() { }

	// RVA: 0x2542D30 Offset: 0x2542D30 VA: 0x2542D30
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayAndWaitingForAnimationOver>d__7 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17992
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudMetropolisTokenFly <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2542D04 Offset: 0x2542D04 VA: 0x2542D04
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2542D38 Offset: 0x2542D38 VA: 0x2542D38 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2542D3C Offset: 0x2542D3C VA: 0x2542D3C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2542E1C Offset: 0x2542E1C VA: 0x2542E1C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2542E24 Offset: 0x2542E24 VA: 0x2542E24 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2542E64 Offset: 0x2542E64 VA: 0x2542E64 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
