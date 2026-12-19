// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILootBoxCustomWndController : UIPopupWindowController, IEasyList // TypeDefIndex: 17617
{

	// Fields
	private UILootBoxCustomWndView m_View; // 0xF0
	private UIModelCollectionCustom m_ModelCollectionCustom; // 0xF8
	private uint m_CollectionId; // 0x100
	private ELootBoxCustomWndSource m_Source; // 0x104
	private GameObject m_EnableBg; // 0x108
	private ResourceID m_InfoVfx; // 0x110
	private uint m_CloseDelayCallId; // 0x114
	private const int SelectedWordColumns = 3;
	private const float SelectedWordItemWidth = 200;
	private const float SelectedWordItemHeight = 60;
	private const int OptionalWordColumns = 5;
	private const float OptionalWordItemWidth = 140;
	private const float OptionalWordItemHeight = 80;
	private const float OptionalTableEmoteItemHorizontalGap = 10;
	private bool m_IsSaveBtnEnabled; // 0x118
	private Action m_CloseCallback; // 0x120
	private uint[] m_DefaultSortIdOrders; // 0x128
	private List<UILootBoxCustomSelectedWordSlotData> m_SelectedWordSlotDataList; // 0x130
	private Dictionary<uint, UILootBoxCustomItemData> m_OptionalWordDataDict; // 0x138
	private int m_SelectedWordItemIndex; // 0x140
	private bool m_UseExperimentalOptionalScroll; // 0x144
	private Coroutine m_ResetOptionalMixedScrollCoroutine; // 0x148
	private float m_ExperimentalOptionalEmoteItemWidth; // 0x150
	private float m_ExperimentalOptionalEmoteItemHeight; // 0x154
	private bool m_IsConfirmProcessing; // 0x158

	// Methods

	// RVA: 0x2387418 Offset: 0x2387418 VA: 0x2387418
	public static ResourceID GetResourceID() { }

	// RVA: 0x23874CC Offset: 0x23874CC VA: 0x23874CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23878B0 Offset: 0x23878B0 VA: 0x23878B0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2387914 Offset: 0x2387914 VA: 0x2387914
	private void OnCloseButtonClick() { }

	// RVA: 0x2387990 Offset: 0x2387990 VA: 0x2387990 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2387AFC Offset: 0x2387AFC VA: 0x2387AFC
	private void OnConfirmButtonClick() { }

	// RVA: 0x2388600 Offset: 0x2388600 VA: 0x2388600
	private void ScheduleCloseAfterConfirm() { }

	// RVA: 0x2387A08 Offset: 0x2387A08 VA: 0x2387A08
	private void CancelCloseDelayCall() { }

	// RVA: 0x23887A4 Offset: 0x23887A4 VA: 0x23887A4
	public void SetCollectionID(uint collectionId, ELootBoxCustomWndSource source, Action closeCallback) { }

	// RVA: 0x2388DD4 Offset: 0x2388DD4 VA: 0x2388DD4
	private void ApplyTextColors(CollectionCustomDesc customDesc) { }

	// RVA: 0x2383B00 Offset: 0x2383B00 VA: 0x2383B00
	public void ApplyMessageColors(UISprite defaultBackground, UISprite selectedBackground) { }

	// RVA: 0x2389948 Offset: 0x2389948 VA: 0x2389948
	private static void ApplyLabelColors(UILabel label, string topColor, string bottomColor, string outlineColor) { }

	// RVA: 0x2389A70 Offset: 0x2389A70 VA: 0x2389A70
	private static void ApplyWidgetColor(UIWidget widget, string value) { }

	// RVA: 0x2389B0C Offset: 0x2389B0C VA: 0x2389B0C
	private static bool TryParseColor(string value, out Color color) { }

	// RVA: 0x2388490 Offset: 0x2388490 VA: 0x2388490
	private bool IsCurrentCollectionOwned() { }

	// RVA: 0x2388D68 Offset: 0x2388D68 VA: 0x2388D68
	private string GetLocalCustomData() { }

	// RVA: 0x2388570 Offset: 0x2388570 VA: 0x2388570
	private void SaveLocalCustomData(string customData, List<ItemCollectionCustomLog> customContent) { }

	// RVA: 0x2388368 Offset: 0x2388368 VA: 0x2388368
	private bool IsCurrentSortIdOrderDefault(List<uint> selectedSortIdList) { }

	// RVA: 0x2387848 Offset: 0x2387848 VA: 0x2387848
	public void InitEasyList() { }

	// RVA: 0x2389674 Offset: 0x2389674 VA: 0x2389674
	public void RefreshView() { }

	// RVA: 0x238932C Offset: 0x238932C VA: 0x238932C
	private void BuildSelectedWordData(uint[] sortIdOrders) { }

	// RVA: 0x2388E68 Offset: 0x2388E68 VA: 0x2388E68
	private void BuildOptionalWordData(uint[] sortIdOrders) { }

	// RVA: 0x238A03C Offset: 0x238A03C VA: 0x238A03C
	private void RefreshSelectedWordEasyListView() { }

	// RVA: 0x238A8E4 Offset: 0x238A8E4 VA: 0x238A8E4
	private void CollectOptionalItemDataLists(List<UILootBoxCustomItemData> optionalWordDataList, List<UILootBoxCustomItemData> optionalEmoteDataList) { }

	// RVA: 0x238A4C4 Offset: 0x238A4C4 VA: 0x238A4C4
	private void RefreshSlotsCounter() { }

	// RVA: 0x238AE90 Offset: 0x238AE90 VA: 0x238AE90
	private void OnClearButtonClick() { }

	// RVA: 0x238B210 Offset: 0x238B210 VA: 0x238B210
	private void RefreshSelectedWordItemControllers() { }

	// RVA: 0x238B070 Offset: 0x238B070 VA: 0x238B070
	private void RefreshWordSelectionRelatedViews() { }

	// RVA: 0x238A184 Offset: 0x238A184 VA: 0x238A184
	private void RefreshOptionalTable2View(bool resetScroll) { }

	// RVA: 0x238ADB0 Offset: 0x238ADB0 VA: 0x238ADB0
	private int GetSelectedWordCount() { }

	// RVA: 0x2384484 Offset: 0x2384484 VA: 0x2384484
	public bool IsSelectedWordSlotsFull() { }

	// RVA: 0x238AF24 Offset: 0x238AF24 VA: 0x238AF24
	private void ClearSelectedWordSlotData() { }

	// RVA: 0x238B374 Offset: 0x238B374 VA: 0x238B374
	private bool TryAddSelectedWord(UILootBoxCustomItemData itemData, out int selectedIndex) { }

	// RVA: 0x238B518 Offset: 0x238B518 VA: 0x238B518
	private bool TryReplaceSelectedWord(UILootBoxCustomItemData itemData, out int selectedIndex) { }

	// RVA: 0x238B310 Offset: 0x238B310 VA: 0x238B310
	private bool HasSelectedWordItemForReplacement() { }

	// RVA: 0x238B674 Offset: 0x238B674 VA: 0x238B674
	private bool IsSelectedWordItemSelectable(int index) { }

	// RVA: 0x238901C Offset: 0x238901C VA: 0x238901C
	private void UpdateOptionalWordItemIndexes() { }

	// RVA: 0x238B778 Offset: 0x238B778 VA: 0x238B778
	private List<int> GetOptionalWordIndexsList(uint sortID) { }

	// RVA: 0x2389DC8 Offset: 0x2389DC8 VA: 0x2389DC8
	private void InitExperimentalOptionalEasyList() { }

	// RVA: 0x238B890 Offset: 0x238B890 VA: 0x238B890
	private UITable2.IUITable2Item CreateOptionalTableWordItem() { }

	// RVA: 0x238BA18 Offset: 0x238BA18 VA: 0x238BA18
	private UITable2.IUITable2Item CreateOptionalTableEmoteItem() { }

	// RVA: 0x238A6F8 Offset: 0x238A6F8 VA: 0x238A6F8
	private void DelayResetOptionalMixedScrollPosition() { }

	[IteratorStateMachine]
	// RVA: 0x238BBA0 Offset: 0x238BBA0 VA: 0x238BBA0
	private IEnumerator ResetOptionalMixedScrollNextFrame() { }

	// RVA: 0x2389C18 Offset: 0x2389C18 VA: 0x2389C18
	private void InitSelectedWordEasyList() { }

	// RVA: 0x238BC7C Offset: 0x238BC7C VA: 0x238BC7C Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x238BF20 Offset: 0x238BF20 VA: 0x238BF20 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2384708 Offset: 0x2384708 VA: 0x2384708
	public void OnOptionalWordItemClicked(UILootBoxCustomItemData itemData) { }

	// RVA: 0x2386DD0 Offset: 0x2386DD0 VA: 0x2386DD0
	public void OnSelectedWordItemClicked(int index) { }

	// RVA: 0x238980C Offset: 0x238980C VA: 0x238980C
	private void SelectSelectedWordItem(int index) { }

	// RVA: 0x238B0EC Offset: 0x238B0EC VA: 0x238B0EC
	private void ClearSelectedWordItemSelection() { }

	// RVA: 0x23896F8 Offset: 0x23896F8 VA: 0x23896F8
	private int GetLastSelectedWordItemIndex() { }

	// RVA: 0x2387208 Offset: 0x2387208 VA: 0x2387208
	public void OnSelectedWordItemRemoved(int index) { }

	// RVA: 0x238A810 Offset: 0x238A810 VA: 0x238A810
	private UILootBoxCustomSelectedWordSlotData CreateEmptySelectedWordSlotData() { }

	// RVA: 0x238C044 Offset: 0x238C044 VA: 0x238C044
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x238C140 Offset: 0x238C140 VA: 0x238C140
	private void <ScheduleCloseAfterConfirm>b__31_0() { }

	// RVA: 0x238C1C4 Offset: 0x238C1C4 VA: 0x238C1C4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x238C1CC Offset: 0x238C1CC VA: 0x238C1CC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x238C1D4 Offset: 0x238C1D4 VA: 0x238C1D4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ResetOptionalMixedScrollNextFrame>d__67 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17616
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILootBoxCustomWndController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x238BC50 Offset: 0x238BC50 VA: 0x238BC50
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x238C1DC Offset: 0x238C1DC VA: 0x238C1DC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x238C1E0 Offset: 0x238C1E0 VA: 0x238C1E0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x238C300 Offset: 0x238C300 VA: 0x238C300 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x238C308 Offset: 0x238C308 VA: 0x238C308 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x238C348 Offset: 0x238C348 VA: 0x238C348 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
