// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAutoFireSwitchController : UIBaseController // TypeDefIndex: 21118
{

	// Fields
	private UIHudAutoFireSwitchView m_View; // 0xB0

	// Methods

	// RVA: 0x33F3E84 Offset: 0x33F3E84 VA: 0x33F3E84
	public static ResourceID GetResourceID() { }

	// RVA: 0x33F3F30 Offset: 0x33F3F30 VA: 0x33F3F30 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33F418C Offset: 0x33F418C VA: 0x33F418C Slot: 32
	protected override void OnUIDestory() { }

	[IteratorStateMachine]
	// RVA: 0x33F41F0 Offset: 0x33F41F0 VA: 0x33F41F0
	private IEnumerator ShowTutorialForAutoFire() { }

	// RVA: 0x33F42CC Offset: 0x33F42CC VA: 0x33F42CC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x33F4554 Offset: 0x33F4554 VA: 0x33F4554
	private void OnBtnFireModeSwitch() { }

	// RVA: 0x33F4338 Offset: 0x33F4338 VA: 0x33F4338
	private void OnFireModeChanged() { }

	// RVA: 0x33F46B8 Offset: 0x33F46B8 VA: 0x33F46B8
	private void ShowTutorialAutoFire(object[] param) { }

	// RVA: 0x33F4600 Offset: 0x33F4600 VA: 0x33F4600
	private void UpdateIcon() { }

	// RVA: 0x33F47B4 Offset: 0x33F47B4 VA: 0x33F47B4
	public void .ctor() { }

	// RVA: 0x33F483C Offset: 0x33F483C VA: 0x33F483C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33F4844 Offset: 0x33F4844 VA: 0x33F4844
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x33F484C Offset: 0x33F484C VA: 0x33F484C
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowTutorialForAutoFire>d__4 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21117
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudAutoFireSwitchController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x33F42A0 Offset: 0x33F42A0 VA: 0x33F42A0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x33F4854 Offset: 0x33F4854 VA: 0x33F4854 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x33F4858 Offset: 0x33F4858 VA: 0x33F4858 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x33F4980 Offset: 0x33F4980 VA: 0x33F4980 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x33F4988 Offset: 0x33F4988 VA: 0x33F4988 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x33F49C8 Offset: 0x33F49C8 VA: 0x33F49C8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
