// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCQuitFeedbackController : UIPopupWindowController // TypeDefIndex: 18925
{

	// Fields
	private UIUGCQuitFeedbackView m_View; // 0xF0
	private const int MaxItemCount = 4;
	private int m_CountDownSecond; // 0xF8
	private List<uint> m_SelectedIdList; // 0x100
	private UGCMidGameExitConfigRepItem m_ViewData; // 0x108

	// Methods

	// RVA: 0x295726C Offset: 0x295726C VA: 0x295726C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2957318 Offset: 0x2957318 VA: 0x2957318 Slot: 26
	protected override void OnUIInit() { }

	[IteratorStateMachine]
	// RVA: 0x2957D18 Offset: 0x2957D18 VA: 0x2957D18
	private IEnumerator ShowOKBtnDelay() { }

	// RVA: 0x2957DF4 Offset: 0x2957DF4 VA: 0x2957DF4
	private void OnCancelClick() { }

	// RVA: 0x2957E58 Offset: 0x2957E58 VA: 0x2957E58
	private void OnConfirmClick() { }

	// RVA: 0x2957FF4 Offset: 0x2957FF4 VA: 0x2957FF4
	private void SendSelectedToGS() { }

	// RVA: 0x29576DC Offset: 0x29576DC VA: 0x29576DC
	private void RefreshUI() { }

	// RVA: 0x29584C4 Offset: 0x29584C4 VA: 0x29584C4
	private void OnItemClick(uint id, bool selected) { }

	// RVA: 0x295865C Offset: 0x295865C VA: 0x295865C Slot: 60
	public override int MinGroupDepth() { }

	// RVA: 0x29586C0 Offset: 0x29586C0 VA: 0x29586C0
	public void .ctor() { }

	// RVA: 0x29586C8 Offset: 0x29586C8 VA: 0x29586C8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x29586D0 Offset: 0x29586D0 VA: 0x29586D0
	public int <>iFixBaseProxy_MinGroupDepth() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowOKBtnDelay>d__7 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18924
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIUGCQuitFeedbackController <>4__this; // 0x20
	private int <i>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2957DC8 Offset: 0x2957DC8 VA: 0x2957DC8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x29586D8 Offset: 0x29586D8 VA: 0x29586D8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x29586DC Offset: 0x29586DC VA: 0x29586DC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x295886C Offset: 0x295886C VA: 0x295886C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2958874 Offset: 0x2958874 VA: 0x2958874 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x29588B4 Offset: 0x29588B4 VA: 0x29588B4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
