// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudVerticleViewCommonTipController : UIBaseController // TypeDefIndex: 23950
{

	// Fields
	private UIHudVerticleViewCommonTipView m_View; // 0xB0
	private Coroutine m_Cor; // 0xB8

	// Methods

	// RVA: 0x41FCCB8 Offset: 0x41FCCB8 VA: 0x41FCCB8
	public static ResourceID GetResourceID() { }

	// RVA: 0x41FCD6C Offset: 0x41FCD6C VA: 0x41FCD6C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41FCF08 Offset: 0x41FCF08 VA: 0x41FCF08
	public void ShowTips(string iconName, string text, float time) { }

	[IteratorStateMachine]
	// RVA: 0x41FD03C Offset: 0x41FD03C VA: 0x41FD03C
	private IEnumerator DelayHide(float time) { }

	// RVA: 0x41FD128 Offset: 0x41FD128 VA: 0x41FD128
	public void .ctor() { }

	// RVA: 0x41FD1B0 Offset: 0x41FD1B0 VA: 0x41FD1B0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayHide>d__5 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23949
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float time; // 0x20
	public UIHudVerticleViewCommonTipController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x41FD0FC Offset: 0x41FD0FC VA: 0x41FD0FC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x41FD1B8 Offset: 0x41FD1B8 VA: 0x41FD1B8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x41FD1BC Offset: 0x41FD1BC VA: 0x41FD1BC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x41FD298 Offset: 0x41FD298 VA: 0x41FD298 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x41FD2A0 Offset: 0x41FD2A0 VA: 0x41FD2A0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x41FD2E0 Offset: 0x41FD2E0 VA: 0x41FD2E0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
