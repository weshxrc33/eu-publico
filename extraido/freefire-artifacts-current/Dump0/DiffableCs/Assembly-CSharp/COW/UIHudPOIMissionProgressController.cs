// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPOIMissionProgressController : UIBaseController // TypeDefIndex: 18135
{

	// Fields
	private UIHudPOIMissionProgressView m_View; // 0xB0
	private Coroutine m_TipCor; // 0xB8
	private const float TipDuration = 3;

	// Methods

	// RVA: 0x2650E60 Offset: 0x2650E60 VA: 0x2650E60
	public static ResourceID GetResourceID() { }

	// RVA: 0x2650F0C Offset: 0x2650F0C VA: 0x2650F0C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26510A8 Offset: 0x26510A8 VA: 0x26510A8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x26511E4 Offset: 0x26511E4 VA: 0x26511E4
	public void ShowTip(string iconSpriteName, string desc) { }

	[IteratorStateMachine]
	// RVA: 0x265145C Offset: 0x265145C VA: 0x265145C
	private IEnumerator PlayTip() { }

	// RVA: 0x2651160 Offset: 0x2651160 VA: 0x2651160
	private void StopTipCoroutine() { }

	// RVA: 0x2651530 Offset: 0x2651530 VA: 0x2651530
	public void .ctor() { }

	// RVA: 0x26515B8 Offset: 0x26515B8 VA: 0x26515B8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x26515C0 Offset: 0x26515C0 VA: 0x26515C0
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayTip>d__7 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18134
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudPOIMissionProgressController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2651504 Offset: 0x2651504 VA: 0x2651504
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x26515C8 Offset: 0x26515C8 VA: 0x26515C8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x26515CC Offset: 0x26515CC VA: 0x26515CC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x26516C0 Offset: 0x26516C0 VA: 0x26516C0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x26516C8 Offset: 0x26516C8 VA: 0x26516C8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2651708 Offset: 0x2651708 VA: 0x2651708 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
