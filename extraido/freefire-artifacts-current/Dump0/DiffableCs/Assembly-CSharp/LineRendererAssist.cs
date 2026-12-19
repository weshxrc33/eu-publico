// Dll : Assembly-CSharp.dll
// Namespace: 
public class LineRendererAssist : MonoBehaviour // TypeDefIndex: 516
{

	// Fields
	public int BaseScale; // 0x20
	public LineRenderer LineRenderer; // 0x28
	public TrailRenderer TrailRenderer; // 0x30
	private float m_LineScaleMultiplyer; // 0x38
	private float m_TrailScaleMultiplyer; // 0x3C
	private float m_CurrentScale; // 0x40
	private bool Inited; // 0x44

	// Methods

	// RVA: 0x3FA5D9C Offset: 0x3FA5D9C VA: 0x3FA5D9C
	private void Awake() { }

	// RVA: 0x3FA5EBC Offset: 0x3FA5EBC VA: 0x3FA5EBC
	private void Start() { }

	// RVA: 0x3FA5FB4 Offset: 0x3FA5FB4 VA: 0x3FA5FB4
	private void Update() { }

	[IteratorStateMachine]
	// RVA: 0x3FA5F3C Offset: 0x3FA5F3C VA: 0x3FA5F3C
	private IEnumerator IECalculateLineRendererWidthMultiplier() { }

	// RVA: 0x3FA6048 Offset: 0x3FA6048 VA: 0x3FA6048
	private void CalculateLineRendererWidthMultiplier() { }

	// RVA: 0x3FA61B4 Offset: 0x3FA61B4 VA: 0x3FA61B4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <IECalculateLineRendererWidthMultiplier>d__10 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 515
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LineRendererAssist <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3FA6188 Offset: 0x3FA6188 VA: 0x3FA6188
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3FA61C4 Offset: 0x3FA61C4 VA: 0x3FA61C4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3FA61C8 Offset: 0x3FA61C8 VA: 0x3FA61C8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3FA62B8 Offset: 0x3FA62B8 VA: 0x3FA62B8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3FA62C0 Offset: 0x3FA62C0 VA: 0x3FA62C0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3FA6300 Offset: 0x3FA6300 VA: 0x3FA6300 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
