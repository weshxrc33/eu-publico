// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LabelTextScrollHelper : MonoBehaviour // TypeDefIndex: 24521
{

	// Fields
	public UILabel TargetLabel; // 0x20
	private LabelTextScrollHelper.ScrollParam m_ScrollParam; // 0x28
	private Coroutine m_CoroutineScroll; // 0x30
	private float m_ElapsedTime; // 0x38

	// Methods

	// RVA: 0x442B900 Offset: 0x442B900 VA: 0x442B900
	public void SetScrollParam(LabelTextScrollHelper.ScrollParam scrollParam) { }

	// RVA: 0x442B970 Offset: 0x442B970 VA: 0x442B970
	public void SetToStartCnt() { }

	[SkipRename]
	// RVA: 0x442BB10 Offset: 0x442BB10 VA: 0x442BB10
	public void AnimEvtStartScroll() { }

	[IteratorStateMachine]
	// RVA: 0x442BBD4 Offset: 0x442BBD4 VA: 0x442BBD4
	private IEnumerator Scroll() { }

	// RVA: 0x442BA1C Offset: 0x442BA1C VA: 0x442BA1C
	private bool IsValid() { }

	// RVA: 0x442BCB0 Offset: 0x442BCB0 VA: 0x442BCB0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ScrollParam // TypeDefIndex: 24519
{

	// Fields
	public uint StartCnt; // 0x10
	public uint TargetCnt; // 0x14
	public float ScrollTime; // 0x18
	public Func<uint, string> FuncFormat; // 0x20

	// Methods

	// RVA: 0x442BCB8 Offset: 0x442BCB8 VA: 0x442BCB8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Scroll>d__8 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 24520
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LabelTextScrollHelper <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x442BC84 Offset: 0x442BC84 VA: 0x442BC84
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x442BCC0 Offset: 0x442BCC0 VA: 0x442BCC0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x442BCC4 Offset: 0x442BCC4 VA: 0x442BCC4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x442BE34 Offset: 0x442BE34 VA: 0x442BE34 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x442BE3C Offset: 0x442BE3C VA: 0x442BE3C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x442BE7C Offset: 0x442BE7C VA: 0x442BE7C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
