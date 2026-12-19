// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudVerticleViewShowTimeController : UIHudMatchEndShowTimeControllerBase // TypeDefIndex: 23955
{

	// Fields
	protected UIHudMatchEndShowTimeView m_View; // 0xD8

	// Methods

	// RVA: 0x41FF8E4 Offset: 0x41FF8E4 VA: 0x41FF8E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x41FF990 Offset: 0x41FF990 VA: 0x41FF990 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41FFCB0 Offset: 0x41FFCB0 VA: 0x41FFCB0 Slot: 57
	protected override void ShowUI(bool showLoserAudio = false, int rank = 0) { }

	[IteratorStateMachine]
	// RVA: 0x41FFDE8 Offset: 0x41FFDE8 VA: 0x41FFDE8
	private IEnumerator ProcessCloseTimer() { }

	// RVA: 0x41FFEC4 Offset: 0x41FFEC4 VA: 0x41FFEC4 Slot: 60
	protected virtual void FillMatchResultInfo(bool win) { }

	// RVA: 0x42002A4 Offset: 0x42002A4 VA: 0x42002A4
	private void OnBtnClick() { }

	// RVA: 0x4200320 Offset: 0x4200320 VA: 0x4200320
	public void .ctor() { }

	// RVA: 0x4200328 Offset: 0x4200328 VA: 0x4200328
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4200330 Offset: 0x4200330 VA: 0x4200330
	public void <>iFixBaseProxy_ShowUI(bool P0, int P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ProcessCloseTimer>d__4 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23954
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudVerticleViewShowTimeController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x41FFE98 Offset: 0x41FFE98 VA: 0x41FFE98
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4200338 Offset: 0x4200338 VA: 0x4200338 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x420033C Offset: 0x420033C VA: 0x420033C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x42004F8 Offset: 0x42004F8 VA: 0x42004F8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4200500 Offset: 0x4200500 VA: 0x4200500 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4200540 Offset: 0x4200540 VA: 0x4200540 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
