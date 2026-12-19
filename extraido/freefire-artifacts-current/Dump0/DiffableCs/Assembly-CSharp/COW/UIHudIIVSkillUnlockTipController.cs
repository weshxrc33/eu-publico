// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudIIVSkillUnlockTipController : UIBaseController // TypeDefIndex: 17158
{

	// Fields
	private Coroutine m_AnimCor; // 0xB0
	private UIHudIIVSkillUnlockTipView m_View; // 0xB8

	// Methods

	// RVA: 0x210FC48 Offset: 0x210FC48 VA: 0x210FC48
	public static ResourceID GetResourceID() { }

	// RVA: 0x210FCF4 Offset: 0x210FCF4 VA: 0x210FCF4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x210FE70 Offset: 0x210FE70 VA: 0x210FE70 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x210FF68 Offset: 0x210FF68 VA: 0x210FF68
	private void ShowTip(uint id) { }

	[IteratorStateMachine]
	// RVA: 0x2110314 Offset: 0x2110314 VA: 0x2110314
	private IEnumerator PlayAnim() { }

	// RVA: 0x21103F0 Offset: 0x21103F0 VA: 0x21103F0
	public void .ctor() { }

	// RVA: 0x2110478 Offset: 0x2110478 VA: 0x2110478
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2110480 Offset: 0x2110480 VA: 0x2110480
	public void <>iFixBaseProxy_OnUIReInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayAnim>d__6 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17157
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudIIVSkillUnlockTipController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x21103C4 Offset: 0x21103C4 VA: 0x21103C4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2110488 Offset: 0x2110488 VA: 0x2110488 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x211048C Offset: 0x211048C VA: 0x211048C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x21105AC Offset: 0x21105AC VA: 0x21105AC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x21105B4 Offset: 0x21105B4 VA: 0x21105B4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x21105F4 Offset: 0x21105F4 VA: 0x21105F4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
