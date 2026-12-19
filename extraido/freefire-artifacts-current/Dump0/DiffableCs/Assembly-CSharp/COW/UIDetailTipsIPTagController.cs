// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDetailTipsIPTagController : UIPopupWindowController // TypeDefIndex: 17197
{

	// Fields
	private UIDetailTipsIPTagView m_View; // 0xF0
	private uint m_ItemID; // 0xF8
	private UIRoot m_UIRoot; // 0x100
	private const float m_HeightSpace = 40;

	// Methods

	// RVA: 0x2133008 Offset: 0x2133008 VA: 0x2133008
	public static ResourceID GetResourceID() { }

	// RVA: 0x21330BC Offset: 0x21330BC VA: 0x21330BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x21333B0 Offset: 0x21333B0 VA: 0x21333B0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2133414 Offset: 0x2133414 VA: 0x2133414
	public void SetData(string text, uint itemid, Vector3 pos) { }

	// RVA: 0x2133600 Offset: 0x2133600 VA: 0x2133600
	private void OnBtnClick() { }

	[IteratorStateMachine]
	// RVA: 0x2133520 Offset: 0x2133520 VA: 0x2133520
	private IEnumerator SetPosition(Vector3 itemPos) { }

	// RVA: 0x2133750 Offset: 0x2133750 VA: 0x2133750
	public void .ctor() { }

	// RVA: 0x2133758 Offset: 0x2133758 VA: 0x2133758
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2133760 Offset: 0x2133760 VA: 0x2133760
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetPosition>d__9 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17196
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIDetailTipsIPTagController <>4__this; // 0x20
	public Vector3 itemPos; // 0x28
	private Transform <contentTr>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2133724 Offset: 0x2133724 VA: 0x2133724
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2133768 Offset: 0x2133768 VA: 0x2133768 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x213376C Offset: 0x213376C VA: 0x213376C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x21339D4 Offset: 0x21339D4 VA: 0x21339D4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x21339DC Offset: 0x21339DC VA: 0x21339DC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2133A1C Offset: 0x2133A1C VA: 0x2133A1C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
