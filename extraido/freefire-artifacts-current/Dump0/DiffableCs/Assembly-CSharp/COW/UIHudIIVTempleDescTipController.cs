// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudIIVTempleDescTipController : UIBaseController // TypeDefIndex: 17165
{

	// Fields
	private Coroutine m_AnimCor; // 0xB0
	private UIHudIIVTempleDescTipView m_View; // 0xB8

	// Methods

	// RVA: 0x2112330 Offset: 0x2112330 VA: 0x2112330
	public static ResourceID GetResourceID() { }

	// RVA: 0x21123DC Offset: 0x21123DC VA: 0x21123DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2112608 Offset: 0x2112608 VA: 0x2112608
	public void ShowTip(uint id = 0) { }

	[IteratorStateMachine]
	// RVA: 0x2112984 Offset: 0x2112984 VA: 0x2112984
	private IEnumerator PlayAnim() { }

	// RVA: 0x2112A58 Offset: 0x2112A58 VA: 0x2112A58
	public void .ctor() { }

	// RVA: 0x2112AE0 Offset: 0x2112AE0 VA: 0x2112AE0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayAnim>d__5 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17164
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudIIVTempleDescTipController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2112A2C Offset: 0x2112A2C VA: 0x2112A2C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2112AE8 Offset: 0x2112AE8 VA: 0x2112AE8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2112AEC Offset: 0x2112AEC VA: 0x2112AEC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2112C0C Offset: 0x2112C0C VA: 0x2112C0C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2112C14 Offset: 0x2112C14 VA: 0x2112C14 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2112C54 Offset: 0x2112C54 VA: 0x2112C54 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
