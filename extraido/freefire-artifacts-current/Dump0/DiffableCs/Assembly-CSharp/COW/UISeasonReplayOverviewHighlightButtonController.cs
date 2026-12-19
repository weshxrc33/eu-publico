// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISeasonReplayOverviewHighlightButtonController : UIBaseController // TypeDefIndex: 23425
{

	// Fields
	private uint m_SeasonID; // 0xAC
	private bool m_IsBR; // 0xB0
	private int m_LastSelectedIndex; // 0xB4
	[CompilerGenerated]
	private float <Ratio>k__BackingField; // 0xB8
	private UISeasonReplayOverviewHighlightButtonView m_View; // 0xC0
	private UIModelSeasonReplay m_ModelReplay; // 0xC8
	private List<RankingSeasonReplayEvent> m_DataList; // 0xD0
	private List<UISeasonReplayOverviewHighlightButtonItem> m_ItemList; // 0xD8
	private float m_Timer; // 0xE0
	private const float Interval = 2.5;

	// Properties
	public float Ratio { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x3F7EB98 Offset: 0x3F7EB98 VA: 0x3F7EB98
	public float get_Ratio() { }

	[CompilerGenerated]
	// RVA: 0x3F7EBA0 Offset: 0x3F7EBA0 VA: 0x3F7EBA0
	private void set_Ratio(float value) { }

	// RVA: 0x3F7EBA8 Offset: 0x3F7EBA8 VA: 0x3F7EBA8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F7EC54 Offset: 0x3F7EC54 VA: 0x3F7EC54 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F7CA44 Offset: 0x3F7CA44 VA: 0x3F7CA44
	public void SetViewData(List<RankingSeasonReplayEvent> dataList, float ratio, uint seasonID, bool isBR) { }

	// RVA: 0x3F7E2F8 Offset: 0x3F7E2F8 VA: 0x3F7E2F8
	public void ShowOriginal() { }

	// RVA: 0x3F7E3E4 Offset: 0x3F7E3E4 VA: 0x3F7E3E4
	public void ShowSimplified() { }

	// RVA: 0x3F7EFA0 Offset: 0x3F7EFA0 VA: 0x3F7EFA0
	private void OnCenter(GameObject centerGo) { }

	// RVA: 0x3F7C6B0 Offset: 0x3F7C6B0 VA: 0x3F7C6B0
	public void CarouselImmediately() { }

	// RVA: 0x3F7F0E4 Offset: 0x3F7F0E4 VA: 0x3F7F0E4
	private void CenterOnChild() { }

	[IteratorStateMachine]
	// RVA: 0x3F7EEF0 Offset: 0x3F7EEF0 VA: 0x3F7EEF0
	private IEnumerator CoCenterOnChild() { }

	// RVA: 0x3F7F1F0 Offset: 0x3F7F1F0 VA: 0x3F7F1F0
	public void .ctor() { }

	// RVA: 0x3F7F2A8 Offset: 0x3F7F2A8 VA: 0x3F7F2A8
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoCenterOnChild>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23424
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UISeasonReplayOverviewHighlightButtonController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3F7F1C4 Offset: 0x3F7F1C4 VA: 0x3F7F1C4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3F7F2B0 Offset: 0x3F7F2B0 VA: 0x3F7F2B0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3F7F2B4 Offset: 0x3F7F2B4 VA: 0x3F7F2B4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3F7F348 Offset: 0x3F7F348 VA: 0x3F7F348 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3F7F350 Offset: 0x3F7F350 VA: 0x3F7F350 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3F7F390 Offset: 0x3F7F390 VA: 0x3F7F390 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
