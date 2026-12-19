// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCDebuggerConsole : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 19428
{

	// Fields
	private UIUGCDebuggerConsoleView m_View; // 0xF0
	private UIModelUGCDebugger m_Debugger; // 0xF8
	private List<UIModelUGCDebugger.LogData> m_showingLogData; // 0x100
	private List<WorkshopWordFilter> m_DirtyWordList; // 0x108
	private bool m_isScrollToEnd; // 0x110
	private UIModelSceneEdit m_ModelSceneEdit; // 0x118
	private float m_CheckCountDownTime; // 0x120
	private uint m_LogErrorCount; // 0x124
	private uint m_LogWarningCount; // 0x128
	private uint m_LogInfoCount; // 0x12C
	private bool m_exportingData; // 0x130
	private List<string> m_LogSourceOptions; // 0x138
	private int m_contentItemCount; // 0x140
	private Coroutine m_delay_Cor; // 0x148
	private int ShowingMaxIndex; // 0x150
	private List<UIEasyListItemController> m_allItems; // 0x158
	[AutoBindVariable]
	private UIVariable var_HalfContentHeight; // 0x160
	[AutoBindVariable]
	private UIVariable var_HalfLogItemUIHeight; // 0x168

	// Properties
	private bool IsToggleInfo { get; set; }
	private bool IsToggleWarnning { get; set; }
	private bool IsToggleError { get; set; }
	private UIUGCDebuggerConsole.ELogSource CurrentLogSource { get; set; }

	// Methods

	// RVA: 0x2BA658C Offset: 0x2BA658C VA: 0x2BA658C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2BA6638 Offset: 0x2BA6638 VA: 0x2BA6638 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2BA80B8 Offset: 0x2BA80B8 VA: 0x2BA80B8 Slot: 68
	protected override void OnInitDepth() { }

	// RVA: 0x2BA81E8 Offset: 0x2BA81E8 VA: 0x2BA81E8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2BA83B0 Offset: 0x2BA83B0 VA: 0x2BA83B0
	private bool get_IsToggleInfo() { }

	// RVA: 0x2BA8420 Offset: 0x2BA8420 VA: 0x2BA8420
	private void set_IsToggleInfo(bool value) { }

	// RVA: 0x2BA849C Offset: 0x2BA849C VA: 0x2BA849C
	private bool get_IsToggleWarnning() { }

	// RVA: 0x2BA850C Offset: 0x2BA850C VA: 0x2BA850C
	private void set_IsToggleWarnning(bool value) { }

	// RVA: 0x2BA8588 Offset: 0x2BA8588 VA: 0x2BA8588
	private bool get_IsToggleError() { }

	// RVA: 0x2BA85F8 Offset: 0x2BA85F8 VA: 0x2BA85F8
	private void set_IsToggleError(bool value) { }

	// RVA: 0x2BA8674 Offset: 0x2BA8674 VA: 0x2BA8674
	private UIUGCDebuggerConsole.ELogSource get_CurrentLogSource() { }

	// RVA: 0x2BA86E4 Offset: 0x2BA86E4 VA: 0x2BA86E4
	private void set_CurrentLogSource(UIUGCDebuggerConsole.ELogSource value) { }

	// RVA: 0x2BA8760 Offset: 0x2BA8760 VA: 0x2BA8760
	private void SaveToggleUserInfo() { }

	// RVA: 0x2BA6E04 Offset: 0x2BA6E04 VA: 0x2BA6E04
	private void LoadToggleUserInfo() { }

	// RVA: 0x2BA88E8 Offset: 0x2BA88E8 VA: 0x2BA88E8
	private void OnTestAddLog() { }

	// RVA: 0x2BA8B28 Offset: 0x2BA8B28 VA: 0x2BA8B28
	private void OnClearLog() { }

	// RVA: 0x2BA8E60 Offset: 0x2BA8E60 VA: 0x2BA8E60
	public void Update() { }

	// RVA: 0x2BA8F24 Offset: 0x2BA8F24 VA: 0x2BA8F24
	private void OnCheckClick() { }

	// RVA: 0x2BA9250 Offset: 0x2BA9250 VA: 0x2BA9250
	private void OnLogAdded(UIModelUGCDebugger.LogData ctx) { }

	// RVA: 0x2BA95D0 Offset: 0x2BA95D0 VA: 0x2BA95D0
	private void OnLogShowChanged() { }

	// RVA: 0x2BA96C4 Offset: 0x2BA96C4 VA: 0x2BA96C4
	private void OnErrorRefresh() { }

	// RVA: 0x2BA9630 Offset: 0x2BA9630 VA: 0x2BA9630
	private void Delay_ShowNotifyDown() { }

	[IteratorStateMachine]
	// RVA: 0x2BA9724 Offset: 0x2BA9724 VA: 0x2BA9724
	private IEnumerator Cor_ShowNotifyDown() { }

	// RVA: 0x2BA97D8 Offset: 0x2BA97D8 VA: 0x2BA97D8
	private void RefreshShowingMaxIndex() { }

	// RVA: 0x2BA99FC Offset: 0x2BA99FC VA: 0x2BA99FC
	private void OnToggleInfo() { }

	// RVA: 0x2BA9C44 Offset: 0x2BA9C44 VA: 0x2BA9C44
	private void OnToggleWarnning() { }

	// RVA: 0x2BA9CC8 Offset: 0x2BA9CC8 VA: 0x2BA9CC8
	private void OnToggleError() { }

	// RVA: 0x2BA9D4C Offset: 0x2BA9D4C VA: 0x2BA9D4C
	private void OnDropdownValueChanged(int value) { }

	// RVA: 0x2BA6F38 Offset: 0x2BA6F38 VA: 0x2BA6F38
	private void RefreshAllLog() { }

	// RVA: 0x2BA9A80 Offset: 0x2BA9A80 VA: 0x2BA9A80
	private bool TryChangeToggleState(UIModelUGCDebugger.LogDataType logType) { }

	// RVA: 0x2BA9E3C Offset: 0x2BA9E3C VA: 0x2BA9E3C
	private bool CheckLogSource(UIModelUGCDebugger.LogData d) { }

	// RVA: 0x2BA9FA0 Offset: 0x2BA9FA0 VA: 0x2BA9FA0
	private bool CheckLogType(UIModelUGCDebugger.LogData d) { }

	// RVA: 0x2BAA084 Offset: 0x2BAA084 VA: 0x2BAA084
	private void CountLogType(UIModelUGCDebugger.LogData d) { }

	// RVA: 0x2BA9484 Offset: 0x2BA9484 VA: 0x2BA9484
	private void AddShowingLog(UIModelUGCDebugger.LogData d) { }

	// RVA: 0x2BAA398 Offset: 0x2BAA398 VA: 0x2BAA398
	private void OnSelectItem(int index) { }

	// RVA: 0x2BAA3FC Offset: 0x2BAA3FC VA: 0x2BAA3FC
	public void ShowDetailLog(UIUGCDebuggerConsoleItemController item, UIModelUGCDebugger.LogData logData) { }

	// RVA: 0x2BAA99C Offset: 0x2BAA99C VA: 0x2BAA99C Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2BAAA68 Offset: 0x2BAAA68 VA: 0x2BAAA68 Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2BAAAF4 Offset: 0x2BAAAF4 VA: 0x2BAAAF4
	private void OnLongPressItem(int index, Vector3 position) { }

	// RVA: 0x2BAAB88 Offset: 0x2BAAB88 VA: 0x2BAAB88 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2BAAE28 Offset: 0x2BAAE28 VA: 0x2BAAE28 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	[AutoBindEvent]
	// RVA: 0x2BAAEE0 Offset: 0x2BAAEE0 VA: 0x2BAAEE0
	private void event_OnCloseDetail(object[] args) { }

	// RVA: 0x2BAAF94 Offset: 0x2BAAF94 VA: 0x2BAAF94
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2BAB338 Offset: 0x2BAB338 VA: 0x2BAB338
	private void <OnClearLog>b__33_0() { }

	[CompilerGenerated]
	// RVA: 0x2BAB484 Offset: 0x2BAB484 VA: 0x2BAB484
	private void <RefreshAllLog>b__48_0(string index) { }

	// RVA: 0x2BAB5E8 Offset: 0x2BAB5E8 VA: 0x2BAB5E8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2BAB5F0 Offset: 0x2BAB5F0 VA: 0x2BAB5F0
	public void <>iFixBaseProxy_OnInitDepth() { }

	// RVA: 0x2BAB5F8 Offset: 0x2BAB5F8 VA: 0x2BAB5F8
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ELogSource // TypeDefIndex: 19423
{

	// Fields
	public int value__; // 0x0
	public const UIUGCDebuggerConsole.ELogSource All = 0;
	public const UIUGCDebuggerConsole.ELogSource System = 1;
	public const UIUGCDebuggerConsole.ELogSource Log = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19424
{

	// Fields
	public static readonly UIUGCDebuggerConsole.<>c <>9; // 0x0
	public static Action <>9__33_1; // 0x8
	public static Converter<CustomString, WorkshopWordFilter> <>9__35_1; // 0x10

	// Methods

	// RVA: 0x2BAB600 Offset: 0x2BAB600 VA: 0x2BAB600
	private static void .cctor() { }

	// RVA: 0x2BAB664 Offset: 0x2BAB664 VA: 0x2BAB664
	public void .ctor() { }

	// RVA: 0x2BAB66C Offset: 0x2BAB66C VA: 0x2BAB66C
	internal void <OnClearLog>b__33_1() { }

	// RVA: 0x2BAB670 Offset: 0x2BAB670 VA: 0x2BAB670
	internal WorkshopWordFilter <OnCheckClick>b__35_1(CustomString input) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_0 // TypeDefIndex: 19425
{

	// Fields
	public UIUGCDebuggerConsole <>4__this; // 0x10
	public BNOIPMIBMLF editGame; // 0x18

	// Methods

	// RVA: 0x2BAB718 Offset: 0x2BAB718 VA: 0x2BAB718
	public void .ctor() { }

	// RVA: 0x2BAB720 Offset: 0x2BAB720 VA: 0x2BAB720
	internal void <OnCheckClick>b__0(bool result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass48_0 // TypeDefIndex: 19426
{

	// Fields
	public string entityType; // 0x10
	public UIUGCDebuggerConsole <>4__this; // 0x18

	// Methods

	// RVA: 0x2BABB98 Offset: 0x2BABB98 VA: 0x2BABB98
	public void .ctor() { }

	// RVA: 0x2BABBA0 Offset: 0x2BABBA0 VA: 0x2BABBA0
	internal void <RefreshAllLog>b__1(string attributeID) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Cor_ShowNotifyDown>d__41 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19427
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIUGCDebuggerConsole <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2BABD60 Offset: 0x2BABD60 VA: 0x2BABD60
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2BABD8C Offset: 0x2BABD8C VA: 0x2BABD8C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2BABD90 Offset: 0x2BABD90 VA: 0x2BABD90 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2BABE7C Offset: 0x2BABE7C VA: 0x2BABE7C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2BABE84 Offset: 0x2BABE84 VA: 0x2BABE84 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2BABEC4 Offset: 0x2BABEC4 VA: 0x2BABEC4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
