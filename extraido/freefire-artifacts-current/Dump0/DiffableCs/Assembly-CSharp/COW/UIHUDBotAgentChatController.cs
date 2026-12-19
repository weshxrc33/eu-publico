// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDBotAgentChatController : UIBaseController // TypeDefIndex: 21173
{

	// Fields
	private UIHUDBotAgentChatView m_View; // 0xB0
	private const int LABEL_MARGIN = 24;
	private float m_StartTime; // 0xB8

	// Methods

	// RVA: 0x343F19C Offset: 0x343F19C VA: 0x343F19C
	public static ResourceID GetResourceID() { }

	// RVA: 0x343F248 Offset: 0x343F248 VA: 0x343F248 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x343F61C Offset: 0x343F61C VA: 0x343F61C
	private void OnLocalPlayerAdd() { }

	// RVA: 0x343F678 Offset: 0x343F678 VA: 0x343F678
	private void OnLocalPlayerDead() { }

	// RVA: 0x343F6EC Offset: 0x343F6EC VA: 0x343F6EC
	private void OnLocalPlayerRevive() { }

	// RVA: 0x343F748 Offset: 0x343F748 VA: 0x343F748
	private void OnSettingChanged() { }

	// RVA: 0x343F85C Offset: 0x343F85C VA: 0x343F85C
	private void OnShowText(string text_) { }

	[IteratorStateMachine]
	// RVA: 0x343FA6C Offset: 0x343FA6C VA: 0x343FA6C
	protected IEnumerator CheckAndHideUI() { }

	// RVA: 0x343FB48 Offset: 0x343FB48 VA: 0x343FB48
	public void .ctor() { }

	// RVA: 0x343FBD0 Offset: 0x343FBD0 VA: 0x343FBD0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CheckAndHideUI>d__10 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21172
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHUDBotAgentChatController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x343FB1C Offset: 0x343FB1C VA: 0x343FB1C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x343FBD8 Offset: 0x343FBD8 VA: 0x343FBD8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x343FBDC Offset: 0x343FBDC VA: 0x343FBDC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x343FCC8 Offset: 0x343FCC8 VA: 0x343FCC8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x343FCD0 Offset: 0x343FCD0 VA: 0x343FCD0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x343FD10 Offset: 0x343FD10 VA: 0x343FD10 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
