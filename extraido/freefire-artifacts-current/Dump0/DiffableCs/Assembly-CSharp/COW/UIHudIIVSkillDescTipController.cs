// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudIIVSkillDescTipController : UIBaseController // TypeDefIndex: 17156
{

	// Fields
	private Coroutine m_AnimCor; // 0xB0
	private UIHudIIVSkillDescTipView m_View; // 0xB8

	// Methods

	// RVA: 0x210F294 Offset: 0x210F294 VA: 0x210F294
	public static ResourceID GetResourceID() { }

	// RVA: 0x210F340 Offset: 0x210F340 VA: 0x210F340 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x210F4BC Offset: 0x210F4BC VA: 0x210F4BC Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x210F5E4 Offset: 0x210F5E4 VA: 0x210F5E4
	private void ShowTip(uint id) { }

	[IteratorStateMachine]
	// RVA: 0x210F960 Offset: 0x210F960 VA: 0x210F960
	private IEnumerator PlayAnim() { }

	// RVA: 0x210FA3C Offset: 0x210FA3C VA: 0x210FA3C
	public void .ctor() { }

	// RVA: 0x210FAC4 Offset: 0x210FAC4 VA: 0x210FAC4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x210FACC Offset: 0x210FACC VA: 0x210FACC
	public void <>iFixBaseProxy_OnUIReInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayAnim>d__6 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17155
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudIIVSkillDescTipController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x210FA10 Offset: 0x210FA10 VA: 0x210FA10
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x210FAD4 Offset: 0x210FAD4 VA: 0x210FAD4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x210FAD8 Offset: 0x210FAD8 VA: 0x210FAD8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x210FBF8 Offset: 0x210FBF8 VA: 0x210FBF8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x210FC00 Offset: 0x210FC00 VA: 0x210FC00 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x210FC40 Offset: 0x210FC40 VA: 0x210FC40 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
