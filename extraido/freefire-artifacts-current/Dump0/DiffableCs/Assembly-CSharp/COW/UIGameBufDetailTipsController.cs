// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGameBufDetailTipsController : UIPopupWindowController // TypeDefIndex: 16473
{

	// Fields
	private UIGameBufDetailTipsView m_View; // 0xF0
	private UICountDownController m_CountDownCtrl; // 0xF8
	private const float m_HeightSpace = 40;
	private UIRoot m_UIRoot; // 0x100

	// Methods

	// RVA: 0x1DB1D08 Offset: 0x1DB1D08 VA: 0x1DB1D08
	public static ResourceID GetResourceID() { }

	// RVA: 0x1DB1DAC Offset: 0x1DB1DAC VA: 0x1DB1DAC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1DB2194 Offset: 0x1DB2194 VA: 0x1DB2194
	public void SetData(Vector3 itemPos, bool isShow, ulong timeStamp = 0) { }

	// RVA: 0x1DB2468 Offset: 0x1DB2468 VA: 0x1DB2468
	public void SetGroupData(List<string> playerNames) { }

	// RVA: 0x1DB2690 Offset: 0x1DB2690 VA: 0x1DB2690
	private void GotoFriendTokenMall() { }

	[IteratorStateMachine]
	// RVA: 0x1DB2388 Offset: 0x1DB2388 VA: 0x1DB2388
	private IEnumerator SetPosition(Vector3 itemPos) { }

	// RVA: 0x1DB27EC Offset: 0x1DB27EC VA: 0x1DB27EC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1DB27F4 Offset: 0x1DB27F4 VA: 0x1DB27F4
	private void <SetData>b__6_0() { }

	// RVA: 0x1DB282C Offset: 0x1DB282C VA: 0x1DB282C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetPosition>d__9 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16472
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGameBufDetailTipsController <>4__this; // 0x20
	public Vector3 itemPos; // 0x28
	private Transform <contentTr>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1DB27C0 Offset: 0x1DB27C0 VA: 0x1DB27C0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1DB2834 Offset: 0x1DB2834 VA: 0x1DB2834 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1DB2838 Offset: 0x1DB2838 VA: 0x1DB2838 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1DB2ACC Offset: 0x1DB2ACC VA: 0x1DB2ACC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1DB2AD4 Offset: 0x1DB2AD4 VA: 0x1DB2AD4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1DB2B14 Offset: 0x1DB2B14 VA: 0x1DB2B14 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
