// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCHudWidgetAttributeTextAreaController : UIUGCHudWidgetAttributeController<string> // TypeDefIndex: 19458
{

	// Fields
	private UIUGCHudWidgetAttributeTextAreaView m_View; // 0xC8
	private int m_CharLimit; // 0xD0

	// Properties
	public override string AttributeData { get; set; }

	// Methods

	// RVA: 0x2BBCAE4 Offset: 0x2BBCAE4 VA: 0x2BBCAE4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2BBCB90 Offset: 0x2BBCB90 VA: 0x2BBCB90 Slot: 56
	protected override UIUGCHudWidgetAttributeEnum GetAttributeEnum() { }

	// RVA: 0x2BBCBF0 Offset: 0x2BBCBF0 VA: 0x2BBCBF0 Slot: 61
	public override string get_AttributeData() { }

	// RVA: 0x2BBCC50 Offset: 0x2BBCC50 VA: 0x2BBCC50 Slot: 62
	public override void set_AttributeData(string value) { }

	// RVA: 0x2BBCD18 Offset: 0x2BBCD18 VA: 0x2BBCD18 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2BBCFB0 Offset: 0x2BBCFB0 VA: 0x2BBCFB0 Slot: 63
	public override void InitAttribute(string data) { }

	[IteratorStateMachine]
	// RVA: 0x2BBD064 Offset: 0x2BBD064 VA: 0x2BBD064
	private IEnumerator ResetText() { }

	// RVA: 0x2BBD140 Offset: 0x2BBD140 VA: 0x2BBD140
	public void SetViewData(string title, int charLimit, string defaultValue = "") { }

	// RVA: 0x2BBD2CC Offset: 0x2BBD2CC VA: 0x2BBD2CC
	private void OnInputChanged() { }

	// RVA: 0x2BBD428 Offset: 0x2BBD428 VA: 0x2BBD428
	private void OnInputLostFocus() { }

	// RVA: 0x2BBD488 Offset: 0x2BBD488 VA: 0x2BBD488
	public void .ctor() { }

	// RVA: 0x2BBD4E0 Offset: 0x2BBD4E0 VA: 0x2BBD4E0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ResetText>d__9 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19457
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIUGCHudWidgetAttributeTextAreaController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2BBD114 Offset: 0x2BBD114 VA: 0x2BBD114
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2BBD4E8 Offset: 0x2BBD4E8 VA: 0x2BBD4E8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2BBD4EC Offset: 0x2BBD4EC VA: 0x2BBD4EC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2BBD580 Offset: 0x2BBD580 VA: 0x2BBD580 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2BBD588 Offset: 0x2BBD588 VA: 0x2BBD588 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2BBD5C8 Offset: 0x2BBD5C8 VA: 0x2BBD5C8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
