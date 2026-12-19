// Dll : Assembly-CSharp.dll
// Namespace: 
[AddComponentMenu("")]
public class BotAgentUIHighLight : MonoBehaviour // TypeDefIndex: 227
{

	// Fields
	public UIWidget effectWidget; // 0x20
	private UIButton button; // 0x28
	private bool started; // 0x30

	// Methods

	// RVA: 0x155CAD4 Offset: 0x155CAD4 VA: 0x155CAD4
	private void Awake() { }

	// RVA: 0x155CB00 Offset: 0x155CB00 VA: 0x155CB00
	public void BindButton(UIButton btn) { }

	// RVA: 0x155CE7C Offset: 0x155CE7C VA: 0x155CE7C
	public void Update() { }

	[IteratorStateMachine]
	// RVA: 0x155CE04 Offset: 0x155CE04 VA: 0x155CE04
	private IEnumerator DelayHide() { }

	// RVA: 0x155CF1C Offset: 0x155CF1C VA: 0x155CF1C
	public void UnBindButton() { }

	// RVA: 0x155D054 Offset: 0x155D054 VA: 0x155D054
	private void OnButtonClick() { }

	// RVA: 0x155D080 Offset: 0x155D080 VA: 0x155D080
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayHide>d__6 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 226
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public BotAgentUIHighLight <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x155CEF0 Offset: 0x155CEF0 VA: 0x155CEF0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x155D088 Offset: 0x155D088 VA: 0x155D088 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x155D08C Offset: 0x155D08C VA: 0x155D08C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x155D184 Offset: 0x155D184 VA: 0x155D184 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x155D18C Offset: 0x155D18C VA: 0x155D18C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x155D1CC Offset: 0x155D1CC VA: 0x155D1CC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
