// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UILimitedTimeRankProfileTipsController : UIPopupWindowController // TypeDefIndex: 22505
{

	// Fields
	private UILimitedTimeRankProfileTipsView m_View; // 0xF0
	private const float m_HeightSpace = 40;
	private UIRoot m_UIRoot; // 0xF8

	// Methods

	// RVA: 0x3B30CE0 Offset: 0x3B30CE0 VA: 0x3B30CE0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B30D8C Offset: 0x3B30D8C VA: 0x3B30D8C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B3102C Offset: 0x3B3102C VA: 0x3B3102C
	public void SetUIData(uint score, uint heroicNumber, Vector2 clickPosition) { }

	[IteratorStateMachine]
	// RVA: 0x3B31210 Offset: 0x3B31210 VA: 0x3B31210
	private IEnumerator SetPosition(Vector3 itempos) { }

	// RVA: 0x3B31324 Offset: 0x3B31324 VA: 0x3B31324
	public void .ctor() { }

	// RVA: 0x3B3132C Offset: 0x3B3132C VA: 0x3B3132C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetPosition>d__6 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22504
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILimitedTimeRankProfileTipsController <>4__this; // 0x20
	public Vector3 itempos; // 0x28
	private Transform <contentTr>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3B312F8 Offset: 0x3B312F8 VA: 0x3B312F8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3B31334 Offset: 0x3B31334 VA: 0x3B31334 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3B31338 Offset: 0x3B31338 VA: 0x3B31338 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3B3153C Offset: 0x3B3153C VA: 0x3B3153C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3B31544 Offset: 0x3B31544 VA: 0x3B31544 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3B31584 Offset: 0x3B31584 VA: 0x3B31584 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
