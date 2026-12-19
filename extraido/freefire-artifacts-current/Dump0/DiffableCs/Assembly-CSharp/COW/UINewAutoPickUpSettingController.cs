// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UINewAutoPickUpSettingController : UISettingContentBase, ICommonSettingDragParent // TypeDefIndex: 22803
{

	// Fields
	private const string FAST_AUTO_PICKUP_KEY = "T_21_C_AUTOPICKUP_FAST";
	private const string DEFAULT_AUTO_PICKUP_KEY = "T_21_C_AUTOPICKUP_AVERAGE";
	private const string AUTO_PICKUP_ITEM_CLOSE_LABEL_KEY = "TXT_SETTING_CLOSE";
	private const string AUTO_PICKUP_ITEM_OPEN_LABEL_KEY = "TXT_SETTING_OPEN";
	private static readonly List<string> ShowTipsParam; // 0x0
	private int m_CurrentTypeID; // 0xBC
	private Coroutine m_RefreshScrollViewCoroutine; // 0xC0
	private Coroutine m_RefreshMenuLayoutCoroutine; // 0xC8
	private Coroutine m_ExchangePriorityAndRefreshCoroutine; // 0xD0
	private UINewAutoPickUpSettingView m_View; // 0xD8
	private UICommonSettingContentController m_CommonSettingContentController; // 0xE0
	private UICommonSettingDragableItemController m_DragableItemCtrl; // 0xE8
	private UICommonSettingDragableSliderItemController m_DragableSliderItemCtrl; // 0xF0
	private UICommonSettingItemController m_PickupSpeedCtrl; // 0xF8
	private UITutorialIndicatorHandController m_DragGuide; // 0x100
	private const string DRAG_GUIDE = "DRAGGUIDE_{0}";
	private readonly List<UIBaseController> m_PriorityActiveItemControllers; // 0x108
	private readonly List<UICommonSettingDragableItemController> m_DragItemCtrls; // 0x110
	private readonly List<UIBaseController> m_PriorityFreezeItemControllers; // 0x118
	private UIHudPopupController m_SelfManagedPopupController; // 0x120
	private readonly Dictionary<UIToggleButton, int> m_ToggleTypeIDMap; // 0x128
	private Coroutine m_AutoScrollCo; // 0x130
	private float DragScrollDelta; // 0x138
	private uint m_DragItemId; // 0x13C
	private uint m_SliderItemId; // 0x140
	private uint m_DragingId; // 0x144
	private bool m_InsertUppon; // 0x148
	private SettingDragItemType m_DragingType; // 0x14C

	// Properties
	private bool IsInGame { get; }

	// Methods

	// RVA: 0x3C637F0 Offset: 0x3C637F0 VA: 0x3C637F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C6389C Offset: 0x3C6389C VA: 0x3C6389C
	private bool get_IsInGame() { }

	// RVA: 0x3C639DC Offset: 0x3C639DC VA: 0x3C639DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C64594 Offset: 0x3C64594 VA: 0x3C64594 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3C646D8 Offset: 0x3C646D8 VA: 0x3C646D8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3C647A4 Offset: 0x3C647A4 VA: 0x3C647A4 Slot: 58
	public override void RefreshContent() { }

	// RVA: 0x3C64904 Offset: 0x3C64904 VA: 0x3C64904
	private void TryShowGuide() { }

	// RVA: 0x3C649D0 Offset: 0x3C649D0 VA: 0x3C649D0
	private static CommonSettingItemDataToggleBtns CreateAutoPickupSpeedSetBtnGroup(AutoPickupConfigData configData) { }

	// RVA: 0x3C64D68 Offset: 0x3C64D68 VA: 0x3C64D68
	private CommonSettingItemDataToggleBtns CreateAutoPickupItemToggleBtnGroup(AutoPickupConfigData configData) { }

	// RVA: 0x3C65118 Offset: 0x3C65118 VA: 0x3C65118
	private static CommonSettingDragableSliderItemData CreateAutoPickupSliderItem(AutoPickupConfigData configData) { }

	// RVA: 0x3C6539C Offset: 0x3C6539C VA: 0x3C6539C
	private CommonSettingDragableItemData CreateDragDropItemViewData(AutoPickupConfigData configData) { }

	// RVA: 0x3C64334 Offset: 0x3C64334 VA: 0x3C64334
	private static void TransferPlayerPrefsVersion() { }

	// RVA: 0x3C658F8 Offset: 0x3C658F8 VA: 0x3C658F8
	private static void SetTitleToggleBtnText(UIToggleButton toggleButton, string text) { }

	// RVA: 0x3C659D0 Offset: 0x3C659D0 VA: 0x3C659D0
	private bool BuildInGameSettingGroupTitleGrid() { }

	// RVA: 0x3C65CAC Offset: 0x3C65CAC VA: 0x3C65CAC
	private bool BuildNotInGameSettingGroupTitleGrid() { }

	// RVA: 0x3C63E88 Offset: 0x3C63E88 VA: 0x3C63E88
	private bool BuildSettingGroupTitleGrid() { }

	// RVA: 0x3C66114 Offset: 0x3C66114 VA: 0x3C66114
	private void ResetScrollViewState() { }

	[IteratorStateMachine]
	// RVA: 0x3C661BC Offset: 0x3C661BC VA: 0x3C661BC
	private IEnumerator DelayRefreshScrollView() { }

	// RVA: 0x3C66270 Offset: 0x3C66270 VA: 0x3C66270
	private void OnDisplayContentChanged() { }

	// RVA: 0x3C665D8 Offset: 0x3C665D8 VA: 0x3C665D8
	private void CloseAllContent() { }

	// RVA: 0x3C66A90 Offset: 0x3C66A90 VA: 0x3C66A90
	private int DisplayPriorityActiveSettingContent() { }

	// RVA: 0x3C66DBC Offset: 0x3C66DBC VA: 0x3C66DBC
	private int DisplayPriorityFreezeSettingContent() { }

	// RVA: 0x3C662EC Offset: 0x3C662EC VA: 0x3C662EC
	private void DisplaySettingContent(bool repositionAll = true) { }

	// RVA: 0x3C67084 Offset: 0x3C67084 VA: 0x3C67084
	public void OnMenuItemLayoutChanged() { }

	[IteratorStateMachine]
	// RVA: 0x3C6712C Offset: 0x3C6712C VA: 0x3C6712C
	private IEnumerator RepositionMenuLayout() { }

	// RVA: 0x3C671E0 Offset: 0x3C671E0 VA: 0x3C671E0
	public void OnPrioritySettingItemInsert() { }

	// RVA: 0x3C63D20 Offset: 0x3C63D20 VA: 0x3C63D20
	private void AddEventDelegates() { }

	// RVA: 0x3C67858 Offset: 0x3C67858 VA: 0x3C67858
	private void OnSettingTypeTitleSelect(UIToggleButton button) { }

	// RVA: 0x3C679F4 Offset: 0x3C679F4 VA: 0x3C679F4
	private void OnResetConfirmed() { }

	// RVA: 0x3C67AA0 Offset: 0x3C67AA0 VA: 0x3C67AA0 Slot: 60
	public override void ResetToDefault() { }

	// RVA: 0x3C67B0C Offset: 0x3C67B0C VA: 0x3C67B0C
	private void OnSettingTypeHelpBtn() { }

	// RVA: 0x3C67D80 Offset: 0x3C67D80 VA: 0x3C67D80 Slot: 62
	public void OnItemDragStart(uint itemId, uint itemFromWhere) { }

	// RVA: 0x3C681FC Offset: 0x3C681FC VA: 0x3C681FC
	private void CloseSubItems() { }

	// RVA: 0x3C68384 Offset: 0x3C68384 VA: 0x3C68384 Slot: 63
	public void OnItemDragRelease() { }

	// RVA: 0x3C685CC Offset: 0x3C685CC VA: 0x3C685CC Slot: 61
	public void OnItemDragMove(Vector3 pos) { }

	// RVA: 0x3C68A50 Offset: 0x3C68A50 VA: 0x3C68A50
	private void UpdateInsertUpponValue(UIBaseController ctrl, UIBaseController dragingCtrl) { }

	// RVA: 0x3C640CC Offset: 0x3C640CC VA: 0x3C640CC
	private void ShowDragItem(bool show) { }

	// RVA: 0x3C64200 Offset: 0x3C64200 VA: 0x3C64200
	private void ShowDragSliderItem(bool show) { }

	// RVA: 0x3C68BC0 Offset: 0x3C68BC0 VA: 0x3C68BC0 Slot: 64
	public GameObject GetDragItem(uint itemid) { }

	// RVA: 0x3C68DB4 Offset: 0x3C68DB4 VA: 0x3C68DB4 Slot: 65
	public UIWidget GetDragBounds(uint itemId, uint itemType) { }

	// RVA: 0x3C68FAC Offset: 0x3C68FAC VA: 0x3C68FAC Slot: 66
	public void OnItemDragHover(int index) { }

	// RVA: 0x3C691A0 Offset: 0x3C691A0 VA: 0x3C691A0
	private void TryStartAutoScroll(int index) { }

	[IteratorStateMachine]
	// RVA: 0x3C69260 Offset: 0x3C69260 VA: 0x3C69260
	private IEnumerator AutoScrollCo(int value) { }

	// RVA: 0x3C68190 Offset: 0x3C68190 VA: 0x3C68190
	private void ResetDragingCacheValue() { }

	// RVA: 0x3C69354 Offset: 0x3C69354 VA: 0x3C69354
	public void .ctor() { }

	// RVA: 0x3C694BC Offset: 0x3C694BC VA: 0x3C694BC
	private static void .cctor() { }

	// RVA: 0x3C6961C Offset: 0x3C6961C VA: 0x3C6961C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C69624 Offset: 0x3C69624 VA: 0x3C69624
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3C6962C Offset: 0x3C6962C VA: 0x3C6962C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3C69634 Offset: 0x3C69634 VA: 0x3C69634
	public void <>iFixBaseProxy_RefreshContent() { }

	// RVA: 0x3C6963C Offset: 0x3C6963C VA: 0x3C6963C
	public void <>iFixBaseProxy_ResetToDefault() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22796
{

	// Fields
	public static readonly UINewAutoPickUpSettingController.<>c <>9; // 0x0
	public static Converter<CSVBaseData, AutoPickupMappingConfigData> <>9__36_0; // 0x8

	// Methods

	// RVA: 0x3C69644 Offset: 0x3C69644 VA: 0x3C69644
	private static void .cctor() { }

	// RVA: 0x3C696A8 Offset: 0x3C696A8 VA: 0x3C696A8
	public void .ctor() { }

	// RVA: 0x3C696B0 Offset: 0x3C696B0 VA: 0x3C696B0
	internal AutoPickupMappingConfigData <BuildNotInGameSettingGroupTitleGrid>b__36_0(CSVBaseData data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_0 // TypeDefIndex: 22797
{

	// Fields
	public AutoPickupConfigData configData; // 0x10

	// Methods

	// RVA: 0x3C64D60 Offset: 0x3C64D60 VA: 0x3C64D60
	public void .ctor() { }

	// RVA: 0x3C69734 Offset: 0x3C69734 VA: 0x3C69734
	internal void <CreateAutoPickupSpeedSetBtnGroup>b__1() { }

	// RVA: 0x3C69754 Offset: 0x3C69754 VA: 0x3C69754
	internal void <CreateAutoPickupSpeedSetBtnGroup>b__2() { }

	// RVA: 0x3C69774 Offset: 0x3C69774 VA: 0x3C69774
	internal int <CreateAutoPickupSpeedSetBtnGroup>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 22798
{

	// Fields
	public AutoPickupConfigData configData; // 0x10
	public UINewAutoPickUpSettingController <>4__this; // 0x18

	// Methods

	// RVA: 0x3C65110 Offset: 0x3C65110 VA: 0x3C65110
	public void .ctor() { }

	// RVA: 0x3C69798 Offset: 0x3C69798 VA: 0x3C69798
	internal void <CreateAutoPickupItemToggleBtnGroup>b__1() { }

	// RVA: 0x3C697D8 Offset: 0x3C697D8 VA: 0x3C697D8
	internal void <CreateAutoPickupItemToggleBtnGroup>b__2() { }

	// RVA: 0x3C69818 Offset: 0x3C69818 VA: 0x3C69818
	internal int <CreateAutoPickupItemToggleBtnGroup>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_0 // TypeDefIndex: 22799
{

	// Fields
	public AutoPickupConfigData configData; // 0x10

	// Methods

	// RVA: 0x3C65394 Offset: 0x3C65394 VA: 0x3C65394
	public void .ctor() { }

	// RVA: 0x3C6983C Offset: 0x3C6983C VA: 0x3C6983C
	internal void <CreateAutoPickupSliderItem>b__0(float x) { }

	// RVA: 0x3C69968 Offset: 0x3C69968 VA: 0x3C69968
	internal float <CreateAutoPickupSliderItem>b__1() { }

	// RVA: 0x3C69988 Offset: 0x3C69988 VA: 0x3C69988
	internal float <CreateAutoPickupSliderItem>b__2() { }

	// RVA: 0x3C699AC Offset: 0x3C699AC VA: 0x3C699AC
	internal float <CreateAutoPickupSliderItem>b__3() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AutoScrollCo>d__71 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22800
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UINewAutoPickUpSettingController <>4__this; // 0x20
	public int value; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3C69328 Offset: 0x3C69328 VA: 0x3C69328
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3C699C8 Offset: 0x3C699C8 VA: 0x3C699C8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3C699CC Offset: 0x3C699CC VA: 0x3C699CC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3C69B70 Offset: 0x3C69B70 VA: 0x3C69B70 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3C69B78 Offset: 0x3C69B78 VA: 0x3C69B78 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3C69BB8 Offset: 0x3C69BB8 VA: 0x3C69BB8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayRefreshScrollView>d__39 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22801
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UINewAutoPickUpSettingController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3C69BC0 Offset: 0x3C69BC0 VA: 0x3C69BC0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3C69BEC Offset: 0x3C69BEC VA: 0x3C69BEC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3C69BF0 Offset: 0x3C69BF0 VA: 0x3C69BF0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3C69C98 Offset: 0x3C69C98 VA: 0x3C69C98 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3C69CA0 Offset: 0x3C69CA0 VA: 0x3C69CA0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3C69CE0 Offset: 0x3C69CE0 VA: 0x3C69CE0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RepositionMenuLayout>d__46 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22802
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UINewAutoPickUpSettingController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3C69CE8 Offset: 0x3C69CE8 VA: 0x3C69CE8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3C69D14 Offset: 0x3C69D14 VA: 0x3C69D14 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3C69D18 Offset: 0x3C69D18 VA: 0x3C69D18 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3C69E48 Offset: 0x3C69E48 VA: 0x3C69E48 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3C69E50 Offset: 0x3C69E50 VA: 0x3C69E50 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3C69E90 Offset: 0x3C69E90 VA: 0x3C69E90 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
