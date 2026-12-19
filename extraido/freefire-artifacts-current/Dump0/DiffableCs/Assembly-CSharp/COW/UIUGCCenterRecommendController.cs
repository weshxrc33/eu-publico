// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCCenterRecommendController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18913
{

	// Fields
	public Action OnSwipeToNext; // 0xB0
	private UIUGCCenterRecommendView m_View; // 0xB8
	private UIModelSceneEdit m_Model; // 0xC0
	private UIModelNewPlayerRecommendation m_ModelNewPlayer; // 0xC8
	private List<WorkshopRecommendSeriesDesc> m_Serieslist; // 0xD0
	private Dictionary<uint, int> m_ModularDict; // 0xD8
	private int m_HistoryIndex; // 0xE0
	private int m_HistoryTable2Index; // 0xE4
	private int m_SubscriptionIndex; // 0xE8
	private int m_SubscriptionTable2Index; // 0xEC
	private int m_NewPlayerIndex; // 0xF0
	private bool m_NeedReposition; // 0xF4
	private bool m_WorkShopFeedBack; // 0xF5
	private bool m_ResourceShopFeedBack; // 0xF6
	private bool m_IsPreferencePopupOpen; // 0xF7
	private bool m_PreferenceShownThisSession; // 0xF8
	private Dictionary<int, UIUGCRecommendationItemV2Data> m_ViewDataDict; // 0x100
	private List<int> m_ViewDataIndices; // 0x108
	private HashSet<string> m_MissingSeriesCodes; // 0x110
	private UITable2VirtualBoundsHelper m_Table2VirtualBoundsHelper; // 0x118
	private bool m_SwipeTriggered; // 0x120
	private int m_NeedMoveToSeriesID; // 0x124

	// Methods

	// RVA: 0x294C720 Offset: 0x294C720 VA: 0x294C720
	public static ResourceID GetResourceID() { }

	// RVA: 0x294C7D4 Offset: 0x294C7D4 VA: 0x294C7D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x294E094 Offset: 0x294E094 VA: 0x294E094 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x294D338 Offset: 0x294D338 VA: 0x294D338
	private void InitRecommendSeries() { }

	// RVA: 0x294D774 Offset: 0x294D774 VA: 0x294D774
	private void RequestData() { }

	// RVA: 0x294CC38 Offset: 0x294CC38 VA: 0x294CC38
	private void InitTable2Templates() { }

	// RVA: 0x294CDC0 Offset: 0x294CDC0 VA: 0x294CDC0
	private void InitVirtualBoundsHelper() { }

	// RVA: 0x294D944 Offset: 0x294D944 VA: 0x294D944
	private void RefreshTable2Data(bool keepScrollPosition = false) { }

	// RVA: 0x294E59C Offset: 0x294E59C VA: 0x294E59C
	private void RefreshTable2ItemData(int index) { }

	[IteratorStateMachine]
	// RVA: 0x294E2EC Offset: 0x294E2EC VA: 0x294E2EC
	private IEnumerator Reposition() { }

	// RVA: 0x294E80C Offset: 0x294E80C VA: 0x294E80C
	private void RebuildModularSeriesData() { }

	// RVA: 0x294EE08 Offset: 0x294EE08 VA: 0x294EE08 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x294F77C Offset: 0x294F77C VA: 0x294F77C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x294CE48 Offset: 0x294CE48 VA: 0x294CE48
	private void BindScrollView() { }

	// RVA: 0x294F83C Offset: 0x294F83C VA: 0x294F83C
	private float GetScrollViewBottomDelta(UIScrollView scrollView) { }

	// RVA: 0x294E168 Offset: 0x294E168 VA: 0x294E168
	private void ResetScrollViewMotion() { }

	// RVA: 0x294D0F0 Offset: 0x294D0F0 VA: 0x294D0F0
	private void ShowPlayPreference() { }

	// RVA: 0x294F964 Offset: 0x294F964 VA: 0x294F964
	private void CheckOpenCreatorFeedbackWnd() { }

	// RVA: 0x293AD98 Offset: 0x293AD98 VA: 0x293AD98
	public void TryOpenCreatorFeedbackWnd() { }

	// RVA: 0x294FB54 Offset: 0x294FB54 VA: 0x294FB54
	private void OnWorkShopFeedBack() { }

	// RVA: 0x294FBBC Offset: 0x294FBBC VA: 0x294FBBC
	private void OnResourceShopFeedBack() { }

	// RVA: 0x294FC24 Offset: 0x294FC24 VA: 0x294FC24
	private void OnRefreshNewPlayerRecommendationState() { }

	// RVA: 0x293FF90 Offset: 0x293FF90 VA: 0x293FF90
	public void ScrollToSeriesID(int seriesID) { }

	// RVA: 0x294E3E0 Offset: 0x294E3E0 VA: 0x294E3E0
	private void DoScrollToSeriesID() { }

	// RVA: 0x294FC8C Offset: 0x294FC8C VA: 0x294FC8C
	private void OnUserDragStarted() { }

	// RVA: 0x293D9A4 Offset: 0x293D9A4 VA: 0x293D9A4
	public void StoreBeforeClose() { }

	// RVA: 0x293FD50 Offset: 0x293FD50 VA: 0x293FD50
	public void RestoreWhenOpen() { }

	// RVA: 0x294FCF0 Offset: 0x294FCF0 VA: 0x294FCF0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x294FF08 Offset: 0x294FF08 VA: 0x294FF08
	private UITable2.IUITable2Item <InitTable2Templates>b__27_0() { }

	[CompilerGenerated]
	// RVA: 0x294FFBC Offset: 0x294FFBC VA: 0x294FFBC
	private UITable2.IUITable2Item <InitTable2Templates>b__27_1() { }

	[CompilerGenerated]
	// RVA: 0x2950070 Offset: 0x2950070 VA: 0x2950070
	private UITable2.IUITable2Item <InitTable2Templates>b__27_2() { }

	[CompilerGenerated]
	// RVA: 0x2950124 Offset: 0x2950124 VA: 0x2950124
	private void <BindScrollView>b__35_0() { }

	[CompilerGenerated]
	// RVA: 0x295026C Offset: 0x295026C VA: 0x295026C
	private void <BindScrollView>b__35_1() { }

	[CompilerGenerated]
	// RVA: 0x29503C4 Offset: 0x29503C4 VA: 0x29503C4
	private void <BindScrollView>b__35_2() { }

	[CompilerGenerated]
	// RVA: 0x2950448 Offset: 0x2950448 VA: 0x2950448
	private bool <DoScrollToSeriesID>b__46_0(WorkshopRecommendSeriesDesc e) { }

	// RVA: 0x2950468 Offset: 0x2950468 VA: 0x2950468
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2950470 Offset: 0x2950470 VA: 0x2950470
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TemplateType // TypeDefIndex: 18910
{

	// Fields
	public int value__; // 0x0
	public const UIUGCCenterRecommendController.TemplateType EditorRecommendation = 0;
	public const UIUGCCenterRecommendController.TemplateType RecommendedItem = 1;
	public const UIUGCCenterRecommendController.TemplateType NewPlayerRecommendation = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18911
{

	// Fields
	public static readonly UIUGCCenterRecommendController.<>c <>9; // 0x0
	public static Comparison<WorkshopRecommendSeriesDesc> <>9__24_0; // 0x8
	public static Predicate<WorkshopEditorChoiceDesc> <>9__29_0; // 0x10
	public static Predicate<WorkshopEditorChoiceDesc> <>9__29_1; // 0x18
	public static Comparison<WorkshopLatestInfo> <>9__33_0; // 0x20
	public static Converter<WorkshopLatestInfo, SceneEditSlotInfo> <>9__33_1; // 0x28
	public static Predicate<SceneEditSlotInfo> <>9__33_2; // 0x30

	// Methods

	// RVA: 0x2950478 Offset: 0x2950478 VA: 0x2950478
	private static void .cctor() { }

	// RVA: 0x29504DC Offset: 0x29504DC VA: 0x29504DC
	public void .ctor() { }

	// RVA: 0x29504E4 Offset: 0x29504E4 VA: 0x29504E4
	internal int <InitRecommendSeries>b__24_0(WorkshopRecommendSeriesDesc x, WorkshopRecommendSeriesDesc y) { }

	// RVA: 0x2950510 Offset: 0x2950510 VA: 0x2950510
	internal bool <RefreshTable2Data>b__29_0(WorkshopEditorChoiceDesc e) { }

	// RVA: 0x295052C Offset: 0x295052C VA: 0x295052C
	internal bool <RefreshTable2Data>b__29_1(WorkshopEditorChoiceDesc e) { }

	// RVA: 0x2950548 Offset: 0x2950548 VA: 0x2950548
	internal int <OnDataChanged>b__33_0(WorkshopLatestInfo a, WorkshopLatestInfo b) { }

	// RVA: 0x295057C Offset: 0x295057C VA: 0x295057C
	internal SceneEditSlotInfo <OnDataChanged>b__33_1(WorkshopLatestInfo temp) { }

	// RVA: 0x2950588 Offset: 0x2950588 VA: 0x2950588
	internal bool <OnDataChanged>b__33_2(SceneEditSlotInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Reposition>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18912
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIUGCCenterRecommendController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x29505B8 Offset: 0x29505B8 VA: 0x29505B8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x29505E4 Offset: 0x29505E4 VA: 0x29505E4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x29505E8 Offset: 0x29505E8 VA: 0x29505E8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2950864 Offset: 0x2950864 VA: 0x2950864 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x295086C Offset: 0x295086C VA: 0x295086C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x29508AC Offset: 0x29508AC VA: 0x29508AC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
