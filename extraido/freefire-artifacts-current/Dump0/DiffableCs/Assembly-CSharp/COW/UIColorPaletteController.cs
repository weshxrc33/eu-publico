// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIColorPaletteController : UIBaseController // TypeDefIndex: 20165
{

	// Fields
	private UIColorPaletteView m_View; // 0xB0
	private List<UIColorPaletteItemController> m_Colors; // 0xB8
	private AvatarWardrobeData m_Cloth; // 0xC0
	private uint m_SeriesId; // 0xC8
	private bool m_IsColorPanelShow; // 0xCC
	private Coroutine m_CoroutineMovePanelShowColor; // 0xD0
	private static Vector3 m_ScrollPosition; // 0x0
	private const int SCROLL_LIMIT = 4;
	private int m_DestScrollDistance; // 0xD8
	private const int SCROLL_OFFSET = 50;
	private bool m_IsSameSeries; // 0xDC

	// Methods

	// RVA: 0x2F773D0 Offset: 0x2F773D0 VA: 0x2F773D0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F7747C Offset: 0x2F7747C VA: 0x2F7747C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F776B0 Offset: 0x2F776B0 VA: 0x2F776B0
	public void RefreshView(InventoryClothSeriesInfo seriesInfo) { }

	// RVA: 0x2F779FC Offset: 0x2F779FC VA: 0x2F779FC
	private void RefreshColorItem(AvatarWardrobeData cloth, uint seriesId) { }

	// RVA: 0x2F78070 Offset: 0x2F78070 VA: 0x2F78070
	public void AutoShowPanel() { }

	// RVA: 0x2F781CC Offset: 0x2F781CC VA: 0x2F781CC
	private void ResetPanel() { }

	// RVA: 0x2F782E8 Offset: 0x2F782E8 VA: 0x2F782E8
	public uint GetTailorId() { }

	// RVA: 0x2F78158 Offset: 0x2F78158 VA: 0x2F78158
	private void OnBtnSwitchClick() { }

	// RVA: 0x2F78348 Offset: 0x2F78348 VA: 0x2F78348
	private void ScrollColorPanel() { }

	// RVA: 0x2F783F4 Offset: 0x2F783F4 VA: 0x2F783F4
	private void SetPanelColorShow(int posY) { }

	[IteratorStateMachine]
	// RVA: 0x2F784A4 Offset: 0x2F784A4 VA: 0x2F784A4
	private IEnumerator MovePanelShowColor(int posY) { }

	// RVA: 0x2F78598 Offset: 0x2F78598 VA: 0x2F78598
	public void .ctor() { }

	// RVA: 0x2F7865C Offset: 0x2F7865C VA: 0x2F7865C
	private static void .cctor() { }

	// RVA: 0x2F786B4 Offset: 0x2F786B4 VA: 0x2F786B4
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <MovePanelShowColor>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20164
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIColorPaletteController <>4__this; // 0x20
	public int posY; // 0x28
	private int <moveSpeed>5__2; // 0x2C
	private UIPanel <panel>5__3; // 0x30
	private int <add>5__4; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2F7856C Offset: 0x2F7856C VA: 0x2F7856C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2F786BC Offset: 0x2F786BC VA: 0x2F786BC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2F786C0 Offset: 0x2F786C0 VA: 0x2F786C0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2F78804 Offset: 0x2F78804 VA: 0x2F78804 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2F7880C Offset: 0x2F7880C VA: 0x2F7880C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2F7884C Offset: 0x2F7884C VA: 0x2F7884C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
