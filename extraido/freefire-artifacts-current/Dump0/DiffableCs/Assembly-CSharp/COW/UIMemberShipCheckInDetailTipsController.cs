// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMemberShipCheckInDetailTipsController : UIPopupWindowController // TypeDefIndex: 22750
{

	// Fields
	private UIMemberShipCheckInDetailTipsView m_View; // 0xF0
	private UIRoot m_UIRoot; // 0xF8
	private UIModelMemberShip m_Model; // 0x100
	private const float m_HeightSpace = 40;

	// Methods

	// RVA: 0x3C42F5C Offset: 0x3C42F5C VA: 0x3C42F5C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C43008 Offset: 0x3C43008 VA: 0x3C43008 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C432EC Offset: 0x3C432EC VA: 0x3C432EC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3C43350 Offset: 0x3C43350 VA: 0x3C43350
	public void SetViewData(Vector3 itemPos, uint mini, uint weekly, uint monthly, List<EVipCard.VipCardType> types) { }

	[IteratorStateMachine]
	// RVA: 0x3C4377C Offset: 0x3C4377C VA: 0x3C4377C
	private IEnumerator SetPosition(Vector3 itemPos) { }

	// RVA: 0x3C43890 Offset: 0x3C43890 VA: 0x3C43890
	public void .ctor() { }

	// RVA: 0x3C43898 Offset: 0x3C43898 VA: 0x3C43898
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C438A0 Offset: 0x3C438A0 VA: 0x3C438A0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetPosition>d__8 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22749
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIMemberShipCheckInDetailTipsController <>4__this; // 0x20
	public Vector3 itemPos; // 0x28
	private Transform <contentTr>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3C43864 Offset: 0x3C43864 VA: 0x3C43864
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3C438A8 Offset: 0x3C438A8 VA: 0x3C438A8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3C438AC Offset: 0x3C438AC VA: 0x3C438AC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3C43AE0 Offset: 0x3C43AE0 VA: 0x3C43AE0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3C43AE8 Offset: 0x3C43AE8 VA: 0x3C43AE8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3C43B28 Offset: 0x3C43B28 VA: 0x3C43B28 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
