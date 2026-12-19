// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudLuckyDrawBoxItemController : UIBaseController // TypeDefIndex: 21630
{

	// Fields
	private UIHudLuckyDrawBoxItemView m_View; // 0xB0
	private AEKNNDBHFCF m_Item; // 0xB8
	private LevelLuckyDrawBox m_Box; // 0xC0
	private bool m_PressState; // 0xC8
	private float m_PressTime; // 0xCC
	private Coroutine m_PressCheckCoroutine; // 0xD0

	// Methods

	// RVA: 0x36D6C08 Offset: 0x36D6C08 VA: 0x36D6C08
	public static ResourceID GetResourceID() { }

	// RVA: 0x36D6CB4 Offset: 0x36D6CB4 VA: 0x36D6CB4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36D585C Offset: 0x36D585C VA: 0x36D585C
	public void SetViewData(AEKNNDBHFCF levelLuckyDrawGridItem, LevelLuckyDrawBox box) { }

	// RVA: 0x36D717C Offset: 0x36D717C VA: 0x36D717C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x36D7214 Offset: 0x36D7214 VA: 0x36D7214
	private void OnBtnPress(GameObject go, bool state) { }

	// RVA: 0x36D3838 Offset: 0x36D3838 VA: 0x36D3838
	public UIWidget GetTutorialWidget() { }

	// RVA: 0x36D7320 Offset: 0x36D7320 VA: 0x36D7320
	private void ChangePressState(bool state) { }

	[IteratorStateMachine]
	// RVA: 0x36D7408 Offset: 0x36D7408 VA: 0x36D7408
	private IEnumerator PressCheckCoroutine() { }

	// RVA: 0x36D6F80 Offset: 0x36D6F80 VA: 0x36D6F80
	private void RefreshNewTagUI(uint itemID) { }

	// RVA: 0x36D74E4 Offset: 0x36D74E4 VA: 0x36D74E4
	public void .ctor() { }

	// RVA: 0x36D756C Offset: 0x36D756C VA: 0x36D756C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36D7574 Offset: 0x36D7574 VA: 0x36D7574
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PressCheckCoroutine>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21629
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudLuckyDrawBoxItemController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x36D74B8 Offset: 0x36D74B8 VA: 0x36D74B8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x36D757C Offset: 0x36D757C VA: 0x36D757C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x36D7580 Offset: 0x36D7580 VA: 0x36D7580 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x36D7848 Offset: 0x36D7848 VA: 0x36D7848 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x36D7850 Offset: 0x36D7850 VA: 0x36D7850 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x36D7890 Offset: 0x36D7890 VA: 0x36D7890 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
