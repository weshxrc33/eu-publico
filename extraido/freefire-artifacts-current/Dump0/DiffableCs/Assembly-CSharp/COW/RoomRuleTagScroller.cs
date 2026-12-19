// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class RoomRuleTagScroller : MonoBehaviour // TypeDefIndex: 18487
{

	// Fields
	[SerializeField]
	private UIPanel m_Viewport; // 0x20
	[SerializeField]
	private UITable m_Table; // 0x28
	[SerializeField]
	private float m_PauseTime; // 0x30
	[SerializeField]
	private float m_SecondsPerPixel; // 0x34
	[SerializeField]
	private float m_FadeTime; // 0x38
	private Coroutine m_ScrollCoroutine; // 0x40
	private TweenPosition m_PositionTween; // 0x48
	private TweenAlpha m_AlphaTween; // 0x50

	// Methods

	// RVA: 0x27B5278 Offset: 0x27B5278 VA: 0x27B5278
	private void OnEnable() { }

	// RVA: 0x27B537C Offset: 0x27B537C VA: 0x27B537C
	private void OnDisable() { }

	// RVA: 0x27B55C8 Offset: 0x27B55C8 VA: 0x27B55C8
	private void LateUpdate() { }

	// RVA: 0x27B52D8 Offset: 0x27B52D8 VA: 0x27B52D8
	public void Refresh() { }

	// RVA: 0x27B53DC Offset: 0x27B53DC VA: 0x27B53DC
	private void StopScrolling() { }

	[IteratorStateMachine]
	// RVA: 0x27B5640 Offset: 0x27B5640 VA: 0x27B5640
	private IEnumerator Scroll() { }

	// RVA: 0x27B571C Offset: 0x27B571C VA: 0x27B571C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Scroll>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18486
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public RoomRuleTagScroller <>4__this; // 0x20
	private Vector3 <start>5__2; // 0x28
	private float <overflow>5__3; // 0x34
	private float <duration>5__4; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x27B56F0 Offset: 0x27B56F0 VA: 0x27B56F0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x27B5738 Offset: 0x27B5738 VA: 0x27B5738 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x27B573C Offset: 0x27B573C VA: 0x27B573C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x27B5B40 Offset: 0x27B5B40 VA: 0x27B5B40 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x27B5B48 Offset: 0x27B5B48 VA: 0x27B5B48 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x27B5B88 Offset: 0x27B5B88 VA: 0x27B5B88 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
