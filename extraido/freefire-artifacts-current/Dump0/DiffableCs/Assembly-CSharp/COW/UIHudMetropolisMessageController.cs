// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMetropolisMessageController : UIBaseController // TypeDefIndex: 17970
{

	// Fields
	private UIHudMetropolisMessageView m_View; // 0xB0
	private Coroutine m_AnimCor; // 0xB8

	// Methods

	// RVA: 0x25303E0 Offset: 0x25303E0 VA: 0x25303E0
	public static ResourceID GetResourceID() { }

	// RVA: 0x253048C Offset: 0x253048C VA: 0x253048C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2530728 Offset: 0x2530728 VA: 0x2530728 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x25308AC Offset: 0x25308AC VA: 0x25308AC
	public void ShowMessage(FMetropolisMessageData msg) { }

	// RVA: 0x2530AA8 Offset: 0x2530AA8 VA: 0x2530AA8
	private void OnClickExpandBtn() { }

	[IteratorStateMachine]
	// RVA: 0x25309F8 Offset: 0x25309F8 VA: 0x25309F8
	private IEnumerator PlayCollapseMessageAnim() { }

	// RVA: 0x25307C0 Offset: 0x25307C0 VA: 0x25307C0
	private void HideMessage() { }

	// RVA: 0x2530BDC Offset: 0x2530BDC VA: 0x2530BDC
	public void .ctor() { }

	// RVA: 0x2530C64 Offset: 0x2530C64 VA: 0x2530C64
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2530C6C Offset: 0x2530C6C VA: 0x2530C6C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayCollapseMessageAnim>d__7 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17969
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudMetropolisMessageController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2530BB0 Offset: 0x2530BB0 VA: 0x2530BB0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2530C74 Offset: 0x2530C74 VA: 0x2530C74 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2530C78 Offset: 0x2530C78 VA: 0x2530C78 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2530D64 Offset: 0x2530D64 VA: 0x2530D64 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2530D6C Offset: 0x2530D6C VA: 0x2530D6C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2530DAC Offset: 0x2530DAC VA: 0x2530DAC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
