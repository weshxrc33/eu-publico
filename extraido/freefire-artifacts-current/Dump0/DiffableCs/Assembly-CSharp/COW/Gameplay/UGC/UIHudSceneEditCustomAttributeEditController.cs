// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UIHudSceneEditCustomAttributeEditController : UIPopupWindowController, IEasyList // TypeDefIndex: 33502
{

	// Fields
	private static readonly long[] RULE_TAB_TYPES; // 0x0
	private Dictionary<long, string> m_EntityEditorKey; // 0xF0
	private static readonly int CUSTOM_TYPE_TAB_ID; // 0x8
	private UIHudSceneEditCustomAttributeEditView m_View; // 0xF8
	private readonly Dictionary<int, UIHudSceneEditCustomAttributeMainTab> m_MainTabDictionary; // 0x100
	private readonly Dictionary<long, UIHudSceneEditCustomAttributeSubTab> m_SubTabDictionary; // 0x108
	private readonly List<UIHudSceneEditCustomAttributeMainTab> m_MainTabList; // 0x110
	private readonly List<UIHudSceneEditCustomAttributeMainTab> m_SearchTabList; // 0x118
	private UIHudSceneEditCustomAttributeMainTab m_SearchMainTab; // 0x120
	private readonly Dictionary<long, UIHudSceneEditCustomAttributeSubTab> m_SearchSubTabDictionary; // 0x128
	private UIHudSceneEditCustomAttributeSubTab m_CurrentSelection; // 0x130
	private HKGAMAIHOJG m_CurrentEntityAttributeData; // 0x138
	private bool m_Redefined; // 0x140
	private bool m_EnableCheckPlayerMatchState; // 0x141
	private bool m_IsSearchTab; // 0x142
	private string m_LastInput; // 0x148
	private long m_RevertSelectTab; // 0x150
	private const int SHOWTYPE_HEIGHT = 65;
	private bool m_NeedRefreshShowType; // 0x158
	private UIHudSceneEditCustomAttributeMainTab m_CurrentShowTypeItem; // 0x160
	private List<long> m_SearchResult; // 0x168
	private bool m_ItemChildrenInit; // 0x170

	// Properties
	private int m_MaxAttributeCount { get; }
	private List<long> SearchResult { get; }

	// Methods

	// RVA: 0x59970AC Offset: 0x59970AC VA: 0x59970AC
	private int get_m_MaxAttributeCount() { }

	// RVA: 0x59971F8 Offset: 0x59971F8 VA: 0x59971F8
	private List<long> get_SearchResult() { }

	// RVA: 0x59972CC Offset: 0x59972CC VA: 0x59972CC
	public static ResourceID GetResourceID() { }

	// RVA: 0x5997380 Offset: 0x5997380 VA: 0x5997380 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x5998238 Offset: 0x5998238 VA: 0x5998238 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x5998298 Offset: 0x5998298 VA: 0x5998298 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x5997458 Offset: 0x5997458 VA: 0x5997458
	private void InitializeView() { }

	// RVA: 0x5997844 Offset: 0x5997844 VA: 0x5997844
	private void InitializeEventHandlers() { }

	// RVA: 0x5998A70 Offset: 0x5998A70 VA: 0x5998A70
	private void SetRefreshShowTypeFlag(bool flag) { }

	// RVA: 0x5998AD8 Offset: 0x5998AD8 VA: 0x5998AD8
	private void Update() { }

	// RVA: 0x5998E1C Offset: 0x5998E1C VA: 0x5998E1C
	private void OnShowTypeBtnClick() { }

	[IDTag(1)]
	// RVA: 0x5998B50 Offset: 0x5998B50 VA: 0x5998B50
	public void RefreshShowType() { }

	[IDTag(0)]
	// RVA: 0x59990CC Offset: 0x59990CC VA: 0x59990CC
	private void RefreshShowType(UIHudSceneEditCustomAttributeMainTab typeController) { }

	// RVA: 0x5998008 Offset: 0x5998008 VA: 0x5998008
	private void InitializeTabs() { }

	// RVA: 0x599924C Offset: 0x599924C VA: 0x599924C
	private void InitializeMainTabs() { }

	// RVA: 0x5999E38 Offset: 0x5999E38 VA: 0x5999E38
	private UIHudSceneEditCustomAttributeMainTab CreateMainTab() { }

	// RVA: 0x59997B4 Offset: 0x59997B4 VA: 0x59997B4
	private void InitializeSubTabs() { }

	// RVA: 0x599A3CC Offset: 0x599A3CC VA: 0x599A3CC
	private void CreateAndConfigureSubTab(long key, Transform parent, UIHudSceneEditCustomAttributeMainTab mainTab, string labelName) { }

	// RVA: 0x599A7C0 Offset: 0x599A7C0 VA: 0x599A7C0
	private UIHudSceneEditCustomAttributeSubTab CreateSubTab(Transform parent) { }

	// RVA: 0x599A740 Offset: 0x599A740 VA: 0x599A740
	private void RefreshTabLayout() { }

	// RVA: 0x599A300 Offset: 0x599A300 VA: 0x599A300
	private UIHudSceneEditCustomAttributeMainTab GetMainTab(int tabType) { }

	// RVA: 0x599AC00 Offset: 0x599AC00 VA: 0x599AC00
	private void DeleteAttribute(UiHudSceneeditDelEntityAttributeContext ctx) { }

	// RVA: 0x599AFB8 Offset: 0x599AFB8 VA: 0x599AFB8
	private void OnInputGetFocus() { }

	// RVA: 0x599B02C Offset: 0x599B02C VA: 0x599B02C
	private void OnInputLostFocus() { }

	// RVA: 0x599B0BC Offset: 0x599B0BC VA: 0x599B0BC
	public void OnItemSelect(UIHudSceneEditCustomAttributeSubTab item) { }

	// RVA: 0x599B1F8 Offset: 0x599B1F8 VA: 0x599B1F8
	private void PerformTabSwitch(UIHudSceneEditCustomAttributeSubTab item) { }

	// RVA: 0x599B478 Offset: 0x599B478 VA: 0x599B478
	private void SetEntityAttributeDate() { }

	// RVA: 0x599AD38 Offset: 0x599AD38 VA: 0x599AD38
	private void RefreshAttributeListView() { }

	// RVA: 0x599B5F8 Offset: 0x599B5F8 VA: 0x599B5F8
	private void UpdateEditBtnState() { }

	// RVA: 0x599778C Offset: 0x599778C VA: 0x599778C
	private void InitCheckPlayerMatchStateValue() { }

	// RVA: 0x599B7D8 Offset: 0x599B7D8 VA: 0x599B7D8
	private void OnBottomToggleClick() { }

	// RVA: 0x599B850 Offset: 0x599B850 VA: 0x599B850
	private void RefreshBottomToggleState() { }

	// RVA: 0x599B934 Offset: 0x599B934 VA: 0x599B934
	private bool HasAutoSaveAttribute() { }

	// RVA: 0x5998070 Offset: 0x5998070 VA: 0x5998070
	private void UpdatePlayerOnlyControlsVisibility() { }

	// RVA: 0x599BA40 Offset: 0x599BA40 VA: 0x599BA40
	public void OnMainTabSelect(UIHudSceneEditCustomAttributeMainTab tab) { }

	// RVA: 0x599BAB0 Offset: 0x599BAB0 VA: 0x599BAB0
	private void OnBtnClose() { }

	// RVA: 0x599BB14 Offset: 0x599BB14 VA: 0x599BB14
	private void OnBtnBlockEdit() { }

	// RVA: 0x599BD80 Offset: 0x599BD80 VA: 0x599BD80
	private void OnAddBtnClick() { }

	// RVA: 0x599C288 Offset: 0x599C288 VA: 0x599C288
	private void OnHelpBtnClick() { }

	// RVA: 0x599C4B4 Offset: 0x599C4B4 VA: 0x599C4B4
	private void OnDatabaseBtnClick() { }

	// RVA: 0x599C18C Offset: 0x599C18C VA: 0x599C18C
	private string GenerateUniqueAttributeName() { }

	// RVA: 0x599C62C Offset: 0x599C62C VA: 0x599C62C
	private bool IsAttributeNameExists(string name) { }

	// RVA: 0x59986E0 Offset: 0x59986E0 VA: 0x59986E0
	private void AutoSave() { }

	// RVA: 0x599C77C Offset: 0x599C77C VA: 0x599C77C
	private bool CheckVaild(out string reason) { }

	// RVA: 0x599CA3C Offset: 0x599CA3C VA: 0x599CA3C
	private void OnSearchBtnClick(bool fromInput) { }

	// RVA: 0x599D10C Offset: 0x599D10C VA: 0x599D10C
	private void SearchItem(string inputName) { }

	// RVA: 0x599D594 Offset: 0x599D594 VA: 0x599D594
	private void UpdateSearchList() { }

	// RVA: 0x599DE74 Offset: 0x599DE74 VA: 0x599DE74
	private void CreateOrReuseSearchSubTab(long resultId) { }

	// RVA: 0x5998450 Offset: 0x5998450 VA: 0x5998450
	private void CleanupSearchTabs() { }

	// RVA: 0x599D4B0 Offset: 0x599D4B0 VA: 0x599D4B0
	private void SaveCurrentSelect() { }

	// RVA: 0x599CE44 Offset: 0x599CE44 VA: 0x599CE44
	private void RevertPrevSelect() { }

	// RVA: 0x599E338 Offset: 0x599E338 VA: 0x599E338
	private void ClearCurrentSelection() { }

	// RVA: 0x599E48C Offset: 0x599E48C VA: 0x599E48C Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x599E720 Offset: 0x599E720 VA: 0x599E720
	private void ConfigureItemController(UIModeSettingAttributeItemController item) { }

	// RVA: 0x599E868 Offset: 0x599E868 VA: 0x599E868
	private void OnEnable() { }

	[IteratorStateMachine]
	// RVA: 0x599E8D8 Offset: 0x599E8D8 VA: 0x599E8D8
	private IEnumerator WaitOneFrameUpdateAnchors() { }

	// RVA: 0x599E9B4 Offset: 0x599E9B4 VA: 0x599E9B4
	private void OnRedefineItem(int index) { }

	// RVA: 0x599EA24 Offset: 0x599EA24 VA: 0x599EA24 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	[IDTag(0)]
	// RVA: 0x599EB10 Offset: 0x599EB10 VA: 0x599EB10
	public void SetViewData(string entityType) { }

	[IDTag(1)]
	// RVA: 0x599EC30 Offset: 0x599EC30 VA: 0x599EC30
	public void SetViewData(string entityType, string attributeID) { }

	[IteratorStateMachine]
	// RVA: 0x599EDC4 Offset: 0x599EDC4 VA: 0x599EDC4
	private IEnumerator ScrollToAttributeCoroutine(int index) { }

	// RVA: 0x599E130 Offset: 0x599E130 VA: 0x599E130
	private void ScrollToTab(MonoBehaviour subTab) { }

	[IteratorStateMachine]
	// RVA: 0x599EEB8 Offset: 0x599EEB8 VA: 0x599EEB8
	private IEnumerator ScrollToTabCoroutine(MonoBehaviour tab) { }

	// RVA: 0x599EFB8 Offset: 0x599EFB8 VA: 0x599EFB8
	private UIScrollView GetTabContainerScrollView() { }

	// RVA: 0x599F0FC Offset: 0x599F0FC VA: 0x599F0FC
	public void .ctor() { }

	// RVA: 0x599F398 Offset: 0x599F398 VA: 0x599F398
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x599F44C Offset: 0x599F44C VA: 0x599F44C
	private void <InitializeEventHandlers>b__30_2() { }

	[CompilerGenerated]
	// RVA: 0x599F454 Offset: 0x599F454 VA: 0x599F454
	private void <InitializeEventHandlers>b__30_3() { }

	[CompilerGenerated]
	// RVA: 0x599F45C Offset: 0x599F45C VA: 0x599F45C
	private void <InitializeEventHandlers>b__30_4() { }

	[CompilerGenerated]
	// RVA: 0x599F4C4 Offset: 0x599F4C4 VA: 0x599F4C4
	private void <InitializeEventHandlers>b__30_5() { }

	// RVA: 0x599F528 Offset: 0x599F528 VA: 0x599F528
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x599F530 Offset: 0x599F530 VA: 0x599F530
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x599F538 Offset: 0x599F538 VA: 0x599F538
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 33494
{

	// Fields
	public static readonly UIHudSceneEditCustomAttributeEditController.<>c <>9; // 0x0
	public static EventDelegate.Callback <>9__30_0; // 0x8
	public static EventDelegate.Callback <>9__30_1; // 0x10
	public static Action<UIHudSceneEditCustomAttributeMainTab> <>9__69_0; // 0x18
	public static Action<UIHudSceneEditCustomAttributeMainTab> <>9__73_0; // 0x20

	// Methods

	// RVA: 0x599F540 Offset: 0x599F540 VA: 0x599F540
	private static void .cctor() { }

	// RVA: 0x599F5A4 Offset: 0x599F5A4 VA: 0x599F5A4
	public void .ctor() { }

	// RVA: 0x599F5AC Offset: 0x599F5AC VA: 0x599F5AC
	internal void <InitializeEventHandlers>b__30_0() { }

	// RVA: 0x599F794 Offset: 0x599F794 VA: 0x599F794
	internal void <InitializeEventHandlers>b__30_1() { }

	// RVA: 0x599F97C Offset: 0x599F97C VA: 0x599F97C
	internal void <UpdateSearchList>b__69_0(UIHudSceneEditCustomAttributeMainTab tab) { }

	// RVA: 0x599F9AC Offset: 0x599F9AC VA: 0x599F9AC
	internal void <RevertPrevSelect>b__73_0(UIHudSceneEditCustomAttributeMainTab tab) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass64_0 // TypeDefIndex: 33495
{

	// Fields
	public string name; // 0x10

	// Methods

	// RVA: 0x599C774 Offset: 0x599C774 VA: 0x599C774
	public void .ctor() { }

	// RVA: 0x599F9DC Offset: 0x599F9DC VA: 0x599F9DC
	internal bool <IsAttributeNameExists>b__0(NEFHMBFIPBK item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass66_0 // TypeDefIndex: 33496
{

	// Fields
	public UIHudSceneEditCustomAttributeEditController <>4__this; // 0x10
	public int i; // 0x18

	// Methods

	// RVA: 0x599CA2C Offset: 0x599CA2C VA: 0x599CA2C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass66_1 // TypeDefIndex: 33497
{

	// Fields
	public string name; // 0x10
	public UIHudSceneEditCustomAttributeEditController.<>c__DisplayClass66_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x599CA34 Offset: 0x599CA34 VA: 0x599CA34
	public void .ctor() { }

	// RVA: 0x599FA04 Offset: 0x599FA04 VA: 0x599FA04
	internal bool <CheckVaild>b__0(NEFHMBFIPBK data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass83_0 // TypeDefIndex: 33498
{

	// Fields
	public long customVarPropID; // 0x10

	// Methods

	// RVA: 0x599EDBC Offset: 0x599EDBC VA: 0x599EDBC
	public void .ctor() { }

	// RVA: 0x599FAA4 Offset: 0x599FAA4 VA: 0x599FAA4
	internal bool <SetViewData>b__0(NEFHMBFIPBK item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ScrollToAttributeCoroutine>d__84 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 33499
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudSceneEditCustomAttributeEditController <>4__this; // 0x20
	public int index; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x599EE8C Offset: 0x599EE8C VA: 0x599EE8C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x599FAC4 Offset: 0x599FAC4 VA: 0x599FAC4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x599FAC8 Offset: 0x599FAC8 VA: 0x599FAC8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x599FC48 Offset: 0x599FC48 VA: 0x599FC48 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x599FC50 Offset: 0x599FC50 VA: 0x599FC50 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x599FC90 Offset: 0x599FC90 VA: 0x599FC90 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ScrollToTabCoroutine>d__86 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 33500
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudSceneEditCustomAttributeEditController <>4__this; // 0x20
	public MonoBehaviour tab; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x599EF8C Offset: 0x599EF8C VA: 0x599EF8C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x599FC98 Offset: 0x599FC98 VA: 0x599FC98 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x599FC9C Offset: 0x599FC9C VA: 0x599FC9C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x599FFC8 Offset: 0x599FFC8 VA: 0x599FFC8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x599FFD0 Offset: 0x599FFD0 VA: 0x599FFD0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x59A0010 Offset: 0x59A0010 VA: 0x59A0010 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitOneFrameUpdateAnchors>d__79 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 33501
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudSceneEditCustomAttributeEditController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x599E988 Offset: 0x599E988 VA: 0x599E988
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x59A0018 Offset: 0x59A0018 VA: 0x59A0018 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x59A001C Offset: 0x59A001C VA: 0x59A001C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x59A01A4 Offset: 0x59A01A4 VA: 0x59A01A4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x59A01AC Offset: 0x59A01AC VA: 0x59A01AC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x59A01EC Offset: 0x59A01EC VA: 0x59A01EC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
