// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudReaperDashController : UIHudButtonBaseController // TypeDefIndex: 18387
{

	// Fields
	private UIHudReaperDashBtnView m_View; // 0xB8
	private float m_CoolDownLeft; // 0xC0

	// Methods

	// RVA: 0x274CE34 Offset: 0x274CE34 VA: 0x274CE34 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x274CEBC Offset: 0x274CEBC VA: 0x274CEBC
	public static ResourceID GetResourceID() { }

	// RVA: 0x274CF68 Offset: 0x274CF68 VA: 0x274CF68 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x274D2A0 Offset: 0x274D2A0 VA: 0x274D2A0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x274D348 Offset: 0x274D348 VA: 0x274D348
	private void OnCastReaperDash(float cd) { }

	[IteratorStateMachine]
	// RVA: 0x274D46C Offset: 0x274D46C VA: 0x274D46C
	private IEnumerator CoolDown() { }

	// RVA: 0x274D548 Offset: 0x274D548 VA: 0x274D548
	private void OnCoolFinished() { }

	// RVA: 0x274D5F0 Offset: 0x274D5F0 VA: 0x274D5F0
	public void .ctor() { }

	// RVA: 0x274D5F8 Offset: 0x274D5F8 VA: 0x274D5F8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x274D600 Offset: 0x274D600 VA: 0x274D600
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoolDown>d__7 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18386
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudReaperDashController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x274D51C Offset: 0x274D51C VA: 0x274D51C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x274D608 Offset: 0x274D608 VA: 0x274D608 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x274D60C Offset: 0x274D60C VA: 0x274D60C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x274D73C Offset: 0x274D73C VA: 0x274D73C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x274D744 Offset: 0x274D744 VA: 0x274D744 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x274D784 Offset: 0x274D784 VA: 0x274D784 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
