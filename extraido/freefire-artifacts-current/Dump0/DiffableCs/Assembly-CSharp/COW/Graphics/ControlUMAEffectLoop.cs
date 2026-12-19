// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class ControlUMAEffectLoop : MonoBehaviour // TypeDefIndex: 32544
{

	// Fields
	[Range(0.5, 20)]
	public float onTime; // 0x20
	[Range(0.5, 20)]
	public float offTime; // 0x24
	public bool FirstOpenThenClose; // 0x28
	public UVSeqPlayer uvScripts; // 0x30
	[HideInInspector]
	public List<GameObject> EffectsA; // 0x38
	public GameObject EffectsRootA; // 0x40
	private Coroutine m_Coroutine; // 0x48

	// Methods

	// RVA: 0x563519C Offset: 0x563519C VA: 0x563519C
	private void OnEnable() { }

	// RVA: 0x5635724 Offset: 0x5635724 VA: 0x5635724
	private void OnDisable() { }

	[IteratorStateMachine]
	// RVA: 0x56355C4 Offset: 0x56355C4 VA: 0x56355C4
	private IEnumerator ControlCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x5635674 Offset: 0x5635674 VA: 0x5635674
	private IEnumerator ControlCoroutineRevert() { }

	// RVA: 0x5635808 Offset: 0x5635808 VA: 0x5635808
	private void SetEffectActive(bool show = true) { }

	// RVA: 0x56359E4 Offset: 0x56359E4 VA: 0x56359E4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ControlCoroutine>d__9 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32542
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ControlUMAEffectLoop <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x56357B0 Offset: 0x56357B0 VA: 0x56357B0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x5635A00 Offset: 0x5635A00 VA: 0x5635A00 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5635A04 Offset: 0x5635A04 VA: 0x5635A04 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5635B38 Offset: 0x5635B38 VA: 0x5635B38 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5635B40 Offset: 0x5635B40 VA: 0x5635B40 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5635B80 Offset: 0x5635B80 VA: 0x5635B80 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ControlCoroutineRevert>d__10 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32543
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ControlUMAEffectLoop <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x56357DC Offset: 0x56357DC VA: 0x56357DC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x5635B88 Offset: 0x5635B88 VA: 0x5635B88 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5635B8C Offset: 0x5635B8C VA: 0x5635B8C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5635CBC Offset: 0x5635CBC VA: 0x5635CBC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5635CC4 Offset: 0x5635CC4 VA: 0x5635CC4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5635D04 Offset: 0x5635D04 VA: 0x5635D04 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
