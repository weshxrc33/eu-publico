// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_PersonalProgressHelpTipController : UIBaseController // TypeDefIndex: 14775
{

	// Fields
	private UIBigEvent_PersonalProgressHelpTipView m_View; // 0xB0
	private Vector3 m_BasePos; // 0xB8
	private Vector3 m_CurrentPos; // 0xC4
	private Vector3 m_Offset; // 0xD0
	private TweenPosition m_ParentTP; // 0xE0
	private TweenAlpha m_ParentTA; // 0xE8
	private Coroutine m_ResetTip; // 0xF0
	private float m_HoldShowTime; // 0xF8
	private float m_MoveUpOffsetY; // 0xFC
	private float m_MoveUpTime; // 0x100
	private float m_AlphaChangeTime; // 0x104

	// Methods

	// RVA: 0x171D01C Offset: 0x171D01C VA: 0x171D01C
	public static ResourceID GetResourceID() { }

	// RVA: 0x171D0C0 Offset: 0x171D0C0 VA: 0x171D0C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x171D2C8 Offset: 0x171D2C8 VA: 0x171D2C8
	public void MoveUp() { }

	// RVA: 0x171CEB0 Offset: 0x171CEB0 VA: 0x171CEB0
	public void ShowHelpTip(string helpTip) { }

	[IteratorStateMachine]
	// RVA: 0x171D39C Offset: 0x171D39C VA: 0x171D39C
	public IEnumerator ResetTip() { }

	// RVA: 0x171D470 Offset: 0x171D470 VA: 0x171D470 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x171D4F4 Offset: 0x171D4F4 VA: 0x171D4F4
	public void .ctor() { }

	// RVA: 0x171D594 Offset: 0x171D594 VA: 0x171D594
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x171D59C Offset: 0x171D59C VA: 0x171D59C
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ResetTip>d__15 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14774
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBigEvent_PersonalProgressHelpTipController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x171D444 Offset: 0x171D444 VA: 0x171D444
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x171D5A4 Offset: 0x171D5A4 VA: 0x171D5A4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x171D5A8 Offset: 0x171D5A8 VA: 0x171D5A8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x171D714 Offset: 0x171D714 VA: 0x171D714 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x171D71C Offset: 0x171D71C VA: 0x171D71C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x171D75C Offset: 0x171D75C VA: 0x171D75C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
