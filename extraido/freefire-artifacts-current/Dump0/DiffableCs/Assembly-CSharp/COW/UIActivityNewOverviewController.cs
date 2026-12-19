// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityNewOverviewController : UIActivityContentController // TypeDefIndex: 15375
{

	// Fields
	private UIActivityNewOverviewView m_View; // 0xB0
	private UIModelActivity m_ModelActivity; // 0xB8
	private List<IOverViewController> m_ItemControllers; // 0xC0
	private List<ClientActivityDesc> m_ActivityList; // 0xC8
	private string m_CategoryTitle; // 0xD0

	// Methods

	// RVA: 0x196C49C Offset: 0x196C49C VA: 0x196C49C
	public static ResourceID GetResourceID() { }

	// RVA: 0x196C540 Offset: 0x196C540 VA: 0x196C540 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x196C730 Offset: 0x196C730 VA: 0x196C730
	public void SetCategoryTitle(string title) { }

	// RVA: 0x196C7D8 Offset: 0x196C7D8 VA: 0x196C7D8 Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x196D118 Offset: 0x196D118 VA: 0x196D118
	private int OverviewSort(ClientActivityDesc x, ClientActivityDesc y) { }

	[IteratorStateMachine]
	// RVA: 0x196D070 Offset: 0x196D070 VA: 0x196D070
	private IEnumerator ResetScrollView() { }

	// RVA: 0x196D1F0 Offset: 0x196D1F0 VA: 0x196D1F0 Slot: 69
	public override void OnVisibilityChange(bool isVisible, bool needRefresh) { }

	// RVA: 0x196D28C Offset: 0x196D28C VA: 0x196D28C Slot: 65
	public override void Reload() { }

	// RVA: 0x196CEF4 Offset: 0x196CEF4 VA: 0x196CEF4
	private UIActivityPopWindowBase GetParentPopWindow() { }

	// RVA: 0x196D4A0 Offset: 0x196D4A0 VA: 0x196D4A0
	public void .ctor() { }

	// RVA: 0x196D5AC Offset: 0x196D5AC VA: 0x196D5AC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x196D5B4 Offset: 0x196D5B4 VA: 0x196D5B4
	public void <>iFixBaseProxy_SetData(object P0) { }

	// RVA: 0x196D5BC Offset: 0x196D5BC VA: 0x196D5BC
	public void <>iFixBaseProxy_OnVisibilityChange(bool P0, bool P1) { }

	// RVA: 0x196D5C4 Offset: 0x196D5C4 VA: 0x196D5C4
	public void <>iFixBaseProxy_Reload() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ResetScrollView>d__10 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15374
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIActivityNewOverviewController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x196D1C4 Offset: 0x196D1C4 VA: 0x196D1C4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x196D5CC Offset: 0x196D5CC VA: 0x196D5CC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x196D5D0 Offset: 0x196D5D0 VA: 0x196D5D0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x196D660 Offset: 0x196D660 VA: 0x196D660 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x196D668 Offset: 0x196D668 VA: 0x196D668 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x196D6A8 Offset: 0x196D6A8 VA: 0x196D6A8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
