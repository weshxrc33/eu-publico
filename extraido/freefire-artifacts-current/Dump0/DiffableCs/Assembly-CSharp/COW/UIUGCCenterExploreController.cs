// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCCenterExploreController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18895
{

	// Fields
	private UIUGCCenterExploreView m_View; // 0xB0
	private UIModelSceneEdit m_Model; // 0xB8
	private WaterfallPoolData m_WaterfallPoolData; // 0xC0
	private uint m_WaterfallPoolType; // 0xC8
	private uint m_WaterfallGenreID; // 0xCC
	private bool m_Table2Init; // 0xD0
	private UIUGCCenterExploreFilterController m_FilterCtrl; // 0xD8
	private List<ExploreFilterTabData> m_TabDataList; // 0xE0
	private List<WorkshopMapPoolSortOptionDesc> m_GenreDataList; // 0xE8
	private ExploreFilterTabData m_CurrentTab; // 0xF0
	private Coroutine m_CheckExposureCoroutine; // 0xF8
	private int m_LastCleanExposureIndex; // 0x100
	private bool m_PendingResetCleanExposureIndex; // 0x104
	private bool m_NeedClearCDN; // 0x105
	private Dictionary<int, List<UISceneEditTemplateMapInfo>> m_CategoryMapInfos; // 0x108
	private const uint UGC_PREMIUN_BENEFIT_MAP_PAGE = 99;
	private int m_NeedSelectSeriesId; // 0x110

	// Methods

	// RVA: 0x29317A0 Offset: 0x29317A0 VA: 0x29317A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2931854 Offset: 0x2931854 VA: 0x2931854 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2932800 Offset: 0x2932800 VA: 0x2932800 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2932B80 Offset: 0x2932B80 VA: 0x2932B80 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x29328D4 Offset: 0x29328D4 VA: 0x29328D4
	private void ResetScrollViewMotion() { }

	// RVA: 0x2931F04 Offset: 0x2931F04 VA: 0x2931F04
	private void BuildFilterData() { }

	// RVA: 0x2932C3C Offset: 0x2932C3C VA: 0x2932C3C
	private void BuildExploreTabDataList() { }

	// RVA: 0x29335AC Offset: 0x29335AC VA: 0x29335AC
	private static bool IsLeaderboardPool(uint poolType) { }

	// RVA: 0x29332D4 Offset: 0x29332D4 VA: 0x29332D4
	private void BuildGenreDataList() { }

	// RVA: 0x2931F6C Offset: 0x2931F6C VA: 0x2931F6C
	private void OpenFilterController() { }

	// RVA: 0x29321A4 Offset: 0x29321A4 VA: 0x29321A4
	private void InitDefaultTab() { }

	// RVA: 0x2933614 Offset: 0x2933614 VA: 0x2933614
	private void InitWaterfall() { }

	// RVA: 0x2933948 Offset: 0x2933948 VA: 0x2933948
	private void OnTabSelected(ExploreFilterTabData tabData) { }

	// RVA: 0x2933AA8 Offset: 0x2933AA8 VA: 0x2933AA8
	private void OnGenreSelected(uint genreId) { }

	// RVA: 0x2933B14 Offset: 0x2933B14 VA: 0x2933B14
	public void FilterWaterfallByGenreID(uint genreID) { }

	// RVA: 0x29336FC Offset: 0x29336FC VA: 0x29336FC
	private void RequestCategoryData(ExploreFilterTabData tabData) { }

	// RVA: 0x2933BC8 Offset: 0x2933BC8 VA: 0x2933BC8
	private void BuildSubscriptionMapInfos(int tabIndex) { }

	// RVA: 0x2931DD0 Offset: 0x2931DD0 VA: 0x2931DD0
	private void InitTable2Templates() { }

	// RVA: 0x2933F38 Offset: 0x2933F38 VA: 0x2933F38
	private bool IsCurrentWaterfallTab() { }

	// RVA: 0x293385C Offset: 0x293385C VA: 0x293385C
	private void RefreshTable2Data() { }

	// RVA: 0x2933FB8 Offset: 0x2933FB8 VA: 0x2933FB8
	private void RefreshTable2WaterfallMode() { }

	// RVA: 0x2934224 Offset: 0x2934224 VA: 0x2934224
	private void RefreshTable2CategoryMode() { }

	// RVA: 0x2933E48 Offset: 0x2933E48 VA: 0x2933E48
	private uint GetCategoryPageId(int tabIndex) { }

	// RVA: 0x2934AD0 Offset: 0x2934AD0 VA: 0x2934AD0
	private void RefreshTable2WaterfallData(List<WaterfallValidData> data) { }

	// RVA: 0x2934874 Offset: 0x2934874 VA: 0x2934874
	private int AddWaterfallPlaceholder(int index) { }

	// RVA: 0x2934680 Offset: 0x2934680 VA: 0x2934680
	private string GetWaterfallLogInfo(int index, string type) { }

	// RVA: 0x2932A58 Offset: 0x2932A58 VA: 0x2932A58
	private void CheckExposureAtEndOfFrame() { }

	[IteratorStateMachine]
	// RVA: 0x2934E10 Offset: 0x2934E10 VA: 0x2934E10
	private IEnumerator CoCheckExposureAtEndOfFrame() { }

	// RVA: 0x2932B18 Offset: 0x2932B18 VA: 0x2932B18
	private void CancelCheckExposureCoroutine() { }

	// RVA: 0x2934EC4 Offset: 0x2934EC4 VA: 0x2934EC4
	private void CheckExposure() { }

	// RVA: 0x2935610 Offset: 0x2935610 VA: 0x2935610
	private void CheckCategoryVisibleRetry() { }

	// RVA: 0x29359A8 Offset: 0x29359A8 VA: 0x29359A8
	private void OnScrollStoppedReleaseCDN() { }

	// RVA: 0x2934500 Offset: 0x2934500 VA: 0x2934500
	private void TryReleaseUnusedCDNTextures(bool ignoreThreshold) { }

	// RVA: 0x2935A24 Offset: 0x2935A24 VA: 0x2935A24
	private int GetMaxVisibleWaterfallItemIndex() { }

	// RVA: 0x293501C Offset: 0x293501C VA: 0x293501C
	private void CheckWaterfallExposure() { }

	// RVA: 0x2935C04 Offset: 0x2935C04 VA: 0x2935C04 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x29367E0 Offset: 0x29367E0 VA: 0x29367E0 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x293242C Offset: 0x293242C VA: 0x293242C
	private void CheckPremiumTutorial() { }

	// RVA: 0x2936870 Offset: 0x2936870 VA: 0x2936870
	public void SelectTabBySeriesId(int seriesId) { }

	// RVA: 0x29365C4 Offset: 0x29365C4 VA: 0x29365C4
	private bool DoSelectTabBySeriesId() { }

	// RVA: 0x29368DC Offset: 0x29368DC VA: 0x29368DC
	private void OnUserDragStarted() { }

	// RVA: 0x2936940 Offset: 0x2936940 VA: 0x2936940
	public void StoreBeforeClose() { }

	// RVA: 0x2936C14 Offset: 0x2936C14 VA: 0x2936C14
	public void RestoreWhenOpen() { }

	// RVA: 0x2936EB0 Offset: 0x2936EB0 VA: 0x2936EB0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x293701C Offset: 0x293701C VA: 0x293701C
	private UITable2.IUITable2Item <InitTable2Templates>b__35_0() { }

	[CompilerGenerated]
	// RVA: 0x29370D0 Offset: 0x29370D0 VA: 0x29370D0
	private UITable2.IUITable2Item <InitTable2Templates>b__35_1() { }

	[CompilerGenerated]
	// RVA: 0x2937184 Offset: 0x2937184 VA: 0x2937184
	private bool <DoSelectTabBySeriesId>b__58_0(ExploreFilterTabData t) { }

	// RVA: 0x29371A8 Offset: 0x29371A8 VA: 0x29371A8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x29371B0 Offset: 0x29371B0 VA: 0x29371B0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x29371B8 Offset: 0x29371B8 VA: 0x29371B8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TemplateType // TypeDefIndex: 18886
{

	// Fields
	public int value__; // 0x0
	public const UIUGCCenterExploreController.TemplateType WaterfallItem = 0;
	public const UIUGCCenterExploreController.TemplateType WaterfallPlaceholder = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EFliterType // TypeDefIndex: 18887
{

	// Fields
	public int value__; // 0x0
	public const UIUGCCenterExploreController.EFliterType EFliterType_Genre = 1;
	public const UIUGCCenterExploreController.EFliterType EFliterType_Pool = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18888
{

	// Fields
	public static readonly UIUGCCenterExploreController.<>c <>9; // 0x0
	public static Comparison<WorkshopMapPoolSortOptionDesc> <>9__24_0; // 0x8
	public static Comparison<WorkshopMapPoolSortOptionDesc> <>9__26_0; // 0x10
	public static Predicate<ExploreFilterTabData> <>9__28_0; // 0x18
	public static Predicate<SceneEditSlotInfo> <>9__34_0; // 0x20
	public static Predicate<ExploreFilterTabData> <>9__53_3; // 0x28

	// Methods

	// RVA: 0x29371C0 Offset: 0x29371C0 VA: 0x29371C0
	private static void .cctor() { }

	// RVA: 0x2937224 Offset: 0x2937224 VA: 0x2937224
	public void .ctor() { }

	// RVA: 0x293722C Offset: 0x293722C VA: 0x293722C
	internal int <BuildExploreTabDataList>b__24_0(WorkshopMapPoolSortOptionDesc a, WorkshopMapPoolSortOptionDesc b) { }

	// RVA: 0x2937284 Offset: 0x2937284 VA: 0x2937284
	internal int <BuildGenreDataList>b__26_0(WorkshopMapPoolSortOptionDesc a, WorkshopMapPoolSortOptionDesc b) { }

	// RVA: 0x29372DC Offset: 0x29372DC VA: 0x29372DC
	internal bool <InitDefaultTab>b__28_0(ExploreFilterTabData t) { }

	// RVA: 0x29372FC Offset: 0x29372FC VA: 0x29372FC
	internal bool <BuildSubscriptionMapInfos>b__34_0(SceneEditSlotInfo e) { }

	// RVA: 0x293731C Offset: 0x293731C VA: 0x293731C
	internal bool <OnDataChanged>b__53_3(ExploreFilterTabData t) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_0 // TypeDefIndex: 18889
{

	// Fields
	public uint pageId; // 0x10

	// Methods

	// RVA: 0x293733C Offset: 0x293733C VA: 0x293733C
	public void .ctor() { }

	// RVA: 0x2937344 Offset: 0x2937344 VA: 0x2937344
	internal UISceneEditTemplateMapInfo <BuildSubscriptionMapInfos>b__1(SceneEditSlotInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_0 // TypeDefIndex: 18890
{

	// Fields
	public uint pageId; // 0x10
	public UIUGCCenterExploreController <>4__this; // 0x18

	// Methods

	// RVA: 0x2937388 Offset: 0x2937388 VA: 0x2937388
	public void .ctor() { }

	// RVA: 0x2937390 Offset: 0x2937390 VA: 0x2937390
	internal UISceneEditTemplateMapInfo <OnDataChanged>b__0(string code) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_1 // TypeDefIndex: 18891
{

	// Fields
	public uint pageId; // 0x10

	// Methods

	// RVA: 0x293744C Offset: 0x293744C VA: 0x293744C
	public void .ctor() { }

	// RVA: 0x2937454 Offset: 0x2937454 VA: 0x2937454
	internal UISceneEditTemplateMapInfo <OnDataChanged>b__1(WorkshopHotInfo data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_2 // TypeDefIndex: 18892
{

	// Fields
	public uint pageId; // 0x10
	public UIUGCCenterExploreController <>4__this; // 0x18

	// Methods

	// RVA: 0x2937498 Offset: 0x2937498 VA: 0x2937498
	public void .ctor() { }

	// RVA: 0x29374A0 Offset: 0x29374A0 VA: 0x29374A0
	internal UISceneEditTemplateMapInfo <OnDataChanged>b__2(string code) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass55_0 // TypeDefIndex: 18893
{

	// Fields
	public string prefsKey; // 0x10

	// Methods

	// RVA: 0x293755C Offset: 0x293755C VA: 0x293755C
	public void .ctor() { }

	// RVA: 0x2937564 Offset: 0x2937564 VA: 0x2937564
	internal void <CheckPremiumTutorial>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoCheckExposureAtEndOfFrame>d__45 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18894
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIUGCCenterExploreController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x29375EC Offset: 0x29375EC VA: 0x29375EC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2937618 Offset: 0x2937618 VA: 0x2937618 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x293761C Offset: 0x293761C VA: 0x293761C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2937758 Offset: 0x2937758 VA: 0x2937758 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2937760 Offset: 0x2937760 VA: 0x2937760 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x29377A0 Offset: 0x29377A0 VA: 0x29377A0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
