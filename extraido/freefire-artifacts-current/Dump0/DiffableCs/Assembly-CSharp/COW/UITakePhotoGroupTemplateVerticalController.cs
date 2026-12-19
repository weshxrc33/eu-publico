// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UITakePhotoGroupTemplateVerticalController : UITakePhotoGroupTemplateBaseController // TypeDefIndex: 23559
{

	// Fields
	private UITakePhotoGroupTemplateVerticalView m_View; // 0x118

	// Methods

	// RVA: 0x402C3B8 Offset: 0x402C3B8 VA: 0x402C3B8
	public static ResourceID GetResourceID() { }

	// RVA: 0x402C464 Offset: 0x402C464 VA: 0x402C464 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x402C604 Offset: 0x402C604 VA: 0x402C604 Slot: 58
	protected override UIEasyListItemController OpenItemControllerInteral(Transform parent) { }

	// RVA: 0x402C810 Offset: 0x402C810 VA: 0x402C810 Slot: 59
	protected override void InitView() { }

	// RVA: 0x402C940 Offset: 0x402C940 VA: 0x402C940 Slot: 62
	protected override string GetExpandAnimStr(bool isExpand) { }

	// RVA: 0x402CA08 Offset: 0x402CA08 VA: 0x402CA08 Slot: 60
	public override void SetData(List<GroupPhotoTemplateData> list, uint templateId = 0, uint templateType = 0) { }

	[IteratorStateMachine]
	// RVA: 0x402CB68 Offset: 0x402CB68 VA: 0x402CB68
	private IEnumerator RefreshTemplateList(List<GroupPhotoTemplateData> list, uint templateId) { }

	// RVA: 0x402CC74 Offset: 0x402CC74 VA: 0x402CC74
	public void SetPanelDepth(int depth) { }

	// RVA: 0x402CD0C Offset: 0x402CD0C VA: 0x402CD0C
	public void .ctor() { }

	// RVA: 0x402CD10 Offset: 0x402CD10 VA: 0x402CD10
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x402CD14 Offset: 0x402CD14 VA: 0x402CD14
	public void <>iFixBaseProxy_SetData(List<GroupPhotoTemplateData> P0, uint P1, uint P2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 23557
{

	// Fields
	public uint templateId; // 0x10

	// Methods

	// RVA: 0x402CD98 Offset: 0x402CD98 VA: 0x402CD98
	public void .ctor() { }

	// RVA: 0x402CDA0 Offset: 0x402CDA0 VA: 0x402CDA0
	internal bool <RefreshTemplateList>b__0(GroupPhotoTemplateData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshTemplateList>d__7 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23558
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public uint templateId; // 0x20
	public UITakePhotoGroupTemplateVerticalController <>4__this; // 0x28
	public List<GroupPhotoTemplateData> list; // 0x30
	private UITakePhotoGroupTemplateVerticalController.<>c__DisplayClass7_0 <>8__1; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x402CC48 Offset: 0x402CC48 VA: 0x402CC48
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x402CDC4 Offset: 0x402CDC4 VA: 0x402CDC4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x402CDC8 Offset: 0x402CDC8 VA: 0x402CDC8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x402D300 Offset: 0x402D300 VA: 0x402D300 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x402D308 Offset: 0x402D308 VA: 0x402D308 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x402D348 Offset: 0x402D348 VA: 0x402D348 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
