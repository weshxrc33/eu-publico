// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaPreviewController : UIBaseController, IEasyList // TypeDefIndex: 20737
{

	// Fields
	private UIGachaPreviewView m_View; // 0xB0
	protected UIModelGacha m_ModelGacha; // 0xB8
	private List<GachaShowItem> m_Infolist; // 0xC0
	private List<GachaShowItem> m_GrandPrizeList; // 0xC8
	private List<GachaShowItem> m_CommonRewardList; // 0xD0
	private List<UIGachaPreviewItemController> m_GrandPrizeCtrls; // 0xD8
	private List<UIGachaPreviewItemController> m_CommmonRewardCtrls; // 0xE0
	private UIGachaPreviewItemController m_LastSelectedCtrl; // 0xE8
	protected uint m_GachaId; // 0xF0

	// Methods

	// RVA: 0x3206B74 Offset: 0x3206B74 VA: 0x3206B74
	public static ResourceID GetResourceID() { }

	// RVA: 0x3206C20 Offset: 0x3206C20 VA: 0x3206C20 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3206F38 Offset: 0x3206F38 VA: 0x3206F38
	private void OnBtnProbabilityClick() { }

	// RVA: 0x3206FF8 Offset: 0x3206FF8 VA: 0x3206FF8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3207190 Offset: 0x3207190 VA: 0x3207190 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3207270 Offset: 0x3207270 VA: 0x3207270 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x32072D4 Offset: 0x32072D4 VA: 0x32072D4
	private void ClosePanel(UiGachaCloseRewardpoolContext ctx) { }

	// RVA: 0x320736C Offset: 0x320736C VA: 0x320736C Slot: 58
	public virtual void RefreshView(uint gachaId) { }

	// RVA: 0x3207B0C Offset: 0x3207B0C VA: 0x3207B0C
	public void SetSelectedCtrl(UIGachaPreviewItemController itemCtrl) { }

	// RVA: 0x3207728 Offset: 0x3207728 VA: 0x3207728
	private void RefreshGrid(List<GachaShowItem> dataList, List<UIGachaPreviewItemController> ctrlList, Transform pos) { }

	// RVA: 0x3207C00 Offset: 0x3207C00 VA: 0x3207C00
	private void ShowRareProbabilityTips(object[] param) { }

	// RVA: 0x3207C64 Offset: 0x3207C64 VA: 0x3207C64 Slot: 59
	public virtual void HighLightItemByIndex(int index, bool needScroll = false) { }

	// RVA: 0x3207FD0 Offset: 0x3207FD0 VA: 0x3207FD0 Slot: 60
	public virtual void HighLightItemByID(uint itemID, bool needScroll = false) { }

	// RVA: 0x3207F54 Offset: 0x3207F54 VA: 0x3207F54
	private void CenterOnTarget(Transform trans) { }

	[IteratorStateMachine]
	// RVA: 0x3208340 Offset: 0x3208340 VA: 0x3208340
	private IEnumerator CoCenterOnTarget(Transform trans) { }

	// RVA: 0x3208440 Offset: 0x3208440 VA: 0x3208440
	public void .ctor() { }

	// RVA: 0x3208594 Offset: 0x3208594 VA: 0x3208594
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x320859C Offset: 0x320859C VA: 0x320859C
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 20735
{

	// Fields
	public uint itemID; // 0x10

	// Methods

	// RVA: 0x3208338 Offset: 0x3208338 VA: 0x3208338
	public void .ctor() { }

	// RVA: 0x32085A4 Offset: 0x32085A4 VA: 0x32085A4
	internal bool <HighLightItemByID>b__0(GachaShowItem item) { }

	// RVA: 0x32085C8 Offset: 0x32085C8 VA: 0x32085C8
	internal bool <HighLightItemByID>b__1(GachaShowItem item) { }

	// RVA: 0x32085EC Offset: 0x32085EC VA: 0x32085EC
	internal bool <HighLightItemByID>b__2(GachaShowItem item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoCenterOnTarget>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20736
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaPreviewController <>4__this; // 0x20
	public Transform trans; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3208414 Offset: 0x3208414 VA: 0x3208414
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3208610 Offset: 0x3208610 VA: 0x3208610 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3208614 Offset: 0x3208614 VA: 0x3208614 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x32086CC Offset: 0x32086CC VA: 0x32086CC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x32086D4 Offset: 0x32086D4 VA: 0x32086D4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3208714 Offset: 0x3208714 VA: 0x3208714 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
