// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudNewSceneEditItemPanelController : UIHudUGCTutorialRestrictionBaseController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 18695
{

	// Fields
	private UIHudNewSceneEditItemPanelView m_View; // 0xB8
	private UIModelSceneEdit m_ModelSceneEdit; // 0xC0
	private BNOIPMIBMLF m_Game; // 0xC8
	private int m_SelectedTab; // 0xD0
	private int m_RevertSelectTab; // 0xD4
	private uint mSelectOptionID; // 0xD8
	private List<UIHudNewSceneEditTabController> m_TabControllers; // 0xE0
	private UIHudNewScenenEditSubTabController m_GuidSubTypeTab; // 0xE8
	private UIHudNewSceneEditItemTipsPopController m_ItemTipsCtrl; // 0xF0
	private bool m_IsShown; // 0xF8
	private bool m_NeedRefresh; // 0xF9
	private bool m_IsFold; // 0xFA
	private bool m_SwitchedFold; // 0xFB
	private bool m_IsPaintMode; // 0xFC
	private int m_SelectedIndex; // 0x100
	private int m_RevertSelectedIndex; // 0x104
	private UIHudNewSceneEditItemContainerController mSelectedController; // 0x108
	private Dictionary<uint, bool> PrefabsShowTutorial; // 0x110
	private uint m_DelayCallGuide1; // 0x118
	private uint m_DelayCallGuide2; // 0x11C
	private int m_CurUserMaxCost; // 0x120
	private bool m_CostExceedLimit; // 0x124
	private bool m_IsFromFoldSearch; // 0x125
	private bool m_IsFromFoldSearchClear; // 0x126
	private float m_ItemListShrinkScrollViewOffSet; // 0x128
	private bool m_RestrictionSystemReady; // 0x12C
	private SceneEditAgent m_Agent; // 0x130
	private List<UIHudSceneEditItem> m_DataList; // 0x138
	private bool m_NeedWaitDownloadFinish; // 0x140
	private bool mNeedRefreshSubTab; // 0x141
	private bool m_IsAISearchTab; // 0x142
	private string last_ai_input; // 0x148
	private bool is_ai_request_done; // 0x150
	private List<UIHudSceneEditItem> m_AIDataList; // 0x158
	private int searchSelectNum; // 0x160
	private string lastSearchInput; // 0x168
	private List<WorkShopPrefabResourceContentConfigData> m_TmpConfigDatas; // 0x170
	private double LastSearchTime; // 0x178
	private List<WorkShopPrefabResourceContentConfigData> m_SearchResult; // 0x180
	private List<KeyValuePair<uint, string>> m_SearchNameCache; // 0x188
	private List<uint> tmp_itemids; // 0x190

	// Properties
	public UIHudNewSceneEditItemContainerController SelectedController { get; set; }
	public SceneEditAgent Agent { get; }
	public int SelectedIndex { get; set; }
	public int MainTabCount { get; }
	public int SelectedMainTabIndex { get; }
	private List<WorkShopPrefabResourceContentConfigData> TmpConfigDatas { get; }
	private List<WorkShopPrefabResourceContentConfigData> SearchResult { get; }
	private List<KeyValuePair<uint, string>> SearchNameCache { get; }
	private List<uint> TmpItemIDs { get; }

	// Methods

	// RVA: 0x286E154 Offset: 0x286E154 VA: 0x286E154
	public UIHudNewSceneEditItemContainerController get_SelectedController() { }

	// RVA: 0x286E1B4 Offset: 0x286E1B4 VA: 0x286E1B4
	public void set_SelectedController(UIHudNewSceneEditItemContainerController value) { }

	// RVA: 0x286E3B8 Offset: 0x286E3B8 VA: 0x286E3B8
	public SceneEditAgent get_Agent() { }

	// RVA: 0x286E4C8 Offset: 0x286E4C8 VA: 0x286E4C8
	public int get_SelectedIndex() { }

	// RVA: 0x286E528 Offset: 0x286E528 VA: 0x286E528
	public void set_SelectedIndex(int value) { }

	// RVA: 0x286E590 Offset: 0x286E590 VA: 0x286E590
	public static ResourceID GetResourceID() { }

	// RVA: 0x286E63C Offset: 0x286E63C VA: 0x286E63C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2870808 Offset: 0x2870808 VA: 0x2870808 Slot: 60
	public void OnDataChanged(UIBaseModel model, uint propID, object[] data) { }

	// RVA: 0x2870984 Offset: 0x2870984 VA: 0x2870984 Slot: 61
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x28706C0 Offset: 0x28706C0 VA: 0x28706C0
	private void RefreshToggleButtonRestrictions() { }

	// RVA: 0x286FBA0 Offset: 0x286FBA0 VA: 0x286FBA0
	public void UpdatePrefabList() { }

	// RVA: 0x2870AE8 Offset: 0x2870AE8 VA: 0x2870AE8
	private void OnBtnPopUp() { }

	// RVA: 0x2870B74 Offset: 0x2870B74 VA: 0x2870B74
	public void PFoldSelf() { }

	// RVA: 0x2870BEC Offset: 0x2870BEC VA: 0x2870BEC
	private void OnCreatorLvTipClick() { }

	// RVA: 0x287102C Offset: 0x287102C VA: 0x287102C
	private void OnInputGetFocus() { }

	// RVA: 0x28710A0 Offset: 0x28710A0 VA: 0x28710A0
	private void OnInputLostFocus() { }

	// RVA: 0x2871130 Offset: 0x2871130 VA: 0x2871130
	private void OnFoldInputGetFocus() { }

	// RVA: 0x28711A4 Offset: 0x28711A4 VA: 0x28711A4
	private void OnFoldInputLostFocus() { }

	// RVA: 0x2871234 Offset: 0x2871234 VA: 0x2871234
	private void OnBtnFolder() { }

	// RVA: 0x28717BC Offset: 0x28717BC VA: 0x28717BC
	private void ResetShrinkOffset() { }

	// RVA: 0x28719DC Offset: 0x28719DC VA: 0x28719DC
	private void ApplyShrinkOffset(float H) { }

	// RVA: 0x2871B7C Offset: 0x2871B7C VA: 0x2871B7C
	private void RefreshOptionButtons() { }

	// RVA: 0x2872028 Offset: 0x2872028 VA: 0x2872028
	private void ResetItemSelect() { }

	// RVA: 0x28720E4 Offset: 0x28720E4 VA: 0x28720E4
	private void RefreshItemSelect() { }

	// RVA: 0x28721A4 Offset: 0x28721A4 VA: 0x28721A4
	private void OnSelectTab(UIToggleButton button) { }

	// RVA: 0x2872644 Offset: 0x2872644 VA: 0x2872644
	private void OnSubTabRefresh() { }

	// RVA: 0x28734F0 Offset: 0x28734F0 VA: 0x28734F0
	private void OnCameraModeChange() { }

	// RVA: 0x2873580 Offset: 0x2873580 VA: 0x2873580
	private void OnCancelPutDownObj() { }

	// RVA: 0x2872738 Offset: 0x2872738 VA: 0x2872738
	private void OnSubTabSelect(UiHudSceneeditOnsubtabSelectContext ctx) { }

	// RVA: 0x287387C Offset: 0x287387C VA: 0x287387C
	private void OnSelectItem(UiHudSceneeditOnscelectitemContext ctx) { }

	// RVA: 0x2873C4C Offset: 0x2873C4C VA: 0x2873C4C
	private void ApplyNewSelection(UIEasyList easyList, int selectedIndex, bool bForbidden) { }

	// RVA: 0x2870A10 Offset: 0x2870A10 VA: 0x2870A10
	private void RefreshTabNew() { }

	// RVA: 0x2873F64 Offset: 0x2873F64 VA: 0x2873F64
	private void OnTipsClick(UiHudSceneeditOnItemTipsClickContext ctx) { }

	// RVA: 0x2874A38 Offset: 0x2874A38 VA: 0x2874A38
	private void OnEditClick(UiHudSceneeditOnItemEditClickContext ctx) { }

	// RVA: 0x2871464 Offset: 0x2871464 VA: 0x2871464
	public void SelectCurrentItemContainer() { }

	// RVA: 0x287510C Offset: 0x287510C VA: 0x287510C
	private void OnCancelAdd() { }

	// RVA: 0x2875170 Offset: 0x2875170 VA: 0x2875170
	private void UnSelectItem(bool fold) { }

	// RVA: 0x2875494 Offset: 0x2875494 VA: 0x2875494
	private void OnHandleSceneEditRefresh(UiHudSceneeditSceneRefreshContext ctx) { }

	// RVA: 0x2875DCC Offset: 0x2875DCC VA: 0x2875DCC
	private void OnHandleSceneEditAddPrefab(UiHudSceneeditPrefabAddContext ctx) { }

	// RVA: 0x2876014 Offset: 0x2876014 VA: 0x2876014
	private void OnHandleSceneEditRemovePrefab() { }

	// RVA: 0x2876074 Offset: 0x2876074 VA: 0x2876074
	private void OnHandleSceneEditUndoRemovePrefab() { }

	// RVA: 0x28754FC Offset: 0x28754FC VA: 0x28754FC
	private void UpdateCost() { }

	// RVA: 0x2875E3C Offset: 0x2875E3C VA: 0x2875E3C
	private void CheckCostExceedLimit() { }

	// RVA: 0x28760D4 Offset: 0x28760D4 VA: 0x28760D4
	private void OnOtherPanelToggle(bool showToggle) { }

	// RVA: 0x28762D0 Offset: 0x28762D0 VA: 0x28762D0
	private void OnMoreSettingAppear() { }

	// RVA: 0x2876348 Offset: 0x2876348 VA: 0x2876348
	private void OnSkyBoxAppear() { }

	// RVA: 0x28763C0 Offset: 0x28763C0 VA: 0x28763C0
	private void OnPaintModePanelAppear() { }

	// RVA: 0x2876438 Offset: 0x2876438 VA: 0x2876438
	private void OnItemGenPanelAppear() { }

	// RVA: 0x28764B0 Offset: 0x28764B0 VA: 0x28764B0
	private void OnSelectionModeChanged() { }

	// RVA: 0x28766B4 Offset: 0x28766B4 VA: 0x28766B4
	private void OnSelectDesignatedItem(UiUgcSelectDesignatedItemContext ctx) { }

	// RVA: 0x2877080 Offset: 0x2877080 VA: 0x2877080
	private bool CheckShowTutorial(uint prefabID) { }

	// RVA: 0x2877194 Offset: 0x2877194 VA: 0x2877194
	private void OnPaintModeChange(bool value) { }

	// RVA: 0x28772F0 Offset: 0x28772F0 VA: 0x28772F0
	private void OnModeTemplateChanged(UiHudSceneeditModetemplatechangedContext data) { }

	// RVA: 0x2877378 Offset: 0x2877378 VA: 0x2877378
	private void RefreshDataForCurrentSelection() { }

	// RVA: 0x2877440 Offset: 0x2877440 VA: 0x2877440
	private void ShowPointDragTutorial() { }

	// RVA: 0x2877648 Offset: 0x2877648 VA: 0x2877648
	private void Tutorial2() { }

	// RVA: 0x287041C Offset: 0x287041C VA: 0x287041C
	private void HideSelf() { }

	// RVA: 0x2877900 Offset: 0x2877900 VA: 0x2877900
	public void ShowOrHideSearch() { }

	// RVA: 0x287004C Offset: 0x287004C VA: 0x287004C
	private void ShowSelf() { }

	// RVA: 0x287799C Offset: 0x287799C VA: 0x287799C
	private void RefreshCurrentUIState() { }

	// RVA: 0x2872488 Offset: 0x2872488 VA: 0x2872488
	private void RepositionSliderAndMoveToTab(int tabIndex) { }

	// RVA: 0x2877A08 Offset: 0x2877A08 VA: 0x2877A08
	public void EnterPaintMode() { }

	// RVA: 0x2877C70 Offset: 0x2877C70 VA: 0x2877C70
	public void ExitPaintItemMode() { }

	// RVA: 0x286A058 Offset: 0x286A058 VA: 0x286A058
	public Transform GetOutRangeTrans() { }

	// RVA: 0x2877DE8 Offset: 0x2877DE8 VA: 0x2877DE8
	public UISprite GetSpriteBG() { }

	// RVA: 0x2877E50 Offset: 0x2877E50 VA: 0x2877E50
	public void SelectMainTabByIndex(int index) { }

	// RVA: 0x28780C8 Offset: 0x28780C8 VA: 0x28780C8
	public UIScrollView GetSliderScrollView() { }

	// RVA: 0x2878140 Offset: 0x2878140 VA: 0x2878140
	public UIWidget GetMainTabWidget(int tabIndex) { }

	// RVA: 0x2878238 Offset: 0x2878238 VA: 0x2878238
	public int get_MainTabCount() { }

	// RVA: 0x28782D0 Offset: 0x28782D0 VA: 0x28782D0
	public int get_SelectedMainTabIndex() { }

	// RVA: 0x2878330 Offset: 0x2878330 VA: 0x2878330
	public UIWidget FindItemCellWidget(uint prefabId) { }

	// RVA: 0x28786EC Offset: 0x28786EC VA: 0x28786EC Slot: 58
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x28787CC Offset: 0x28787CC VA: 0x28787CC Slot: 59
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2873768 Offset: 0x2873768 VA: 0x2873768
	private List<WorkShopPrefabResourceContentConfigData> get_TmpConfigDatas() { }

	// RVA: 0x2876ADC Offset: 0x2876ADC VA: 0x2876ADC
	private void OnSearchBtnClick(bool from_input) { }

	// RVA: 0x2879474 Offset: 0x2879474 VA: 0x2879474
	private void SaveCurrentSelect() { }

	// RVA: 0x287883C Offset: 0x287883C VA: 0x287883C
	private void RevertPrevSelect() { }

	// RVA: 0x287A548 Offset: 0x287A548 VA: 0x287A548
	public bool CheckSearchDuringCD() { }

	// RVA: 0x287965C Offset: 0x287965C VA: 0x287965C
	private void PostAIRequest(string input) { }

	// RVA: 0x2879588 Offset: 0x2879588 VA: 0x2879588
	private List<WorkShopPrefabResourceContentConfigData> get_SearchResult() { }

	// RVA: 0x287A654 Offset: 0x287A654 VA: 0x287A654
	private List<KeyValuePair<uint, string>> get_SearchNameCache() { }

	// RVA: 0x2878D84 Offset: 0x2878D84 VA: 0x2878D84
	private void SearchItem(string inputName) { }

	// RVA: 0x28798FC Offset: 0x28798FC VA: 0x28798FC
	public void UpdateSearchList() { }

	// RVA: 0x287AEAC Offset: 0x287AEAC VA: 0x287AEAC
	private List<uint> get_TmpItemIDs() { }

	// RVA: 0x287AF80 Offset: 0x287AF80 VA: 0x287AF80
	private void LogSearchSelectItem(uint itemid) { }

	// RVA: 0x2878968 Offset: 0x2878968 VA: 0x2878968
	private void LogSearch() { }

	// RVA: 0x287B274 Offset: 0x287B274 VA: 0x287B274 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x287B2E8 Offset: 0x287B2E8 VA: 0x287B2E8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x287B4A0 Offset: 0x287B4A0 VA: 0x287B4A0
	private void <OnUIInit>b__38_0() { }

	[CompilerGenerated]
	// RVA: 0x287B4A4 Offset: 0x287B4A4 VA: 0x287B4A4
	private void <OnUIInit>b__38_1() { }

	[CompilerGenerated]
	// RVA: 0x287B4AC Offset: 0x287B4AC VA: 0x287B4AC
	private void <OnUIInit>b__38_2() { }

	[CompilerGenerated]
	// RVA: 0x287B4B4 Offset: 0x287B4B4 VA: 0x287B4B4
	private void <OnUIInit>b__38_3() { }

	[CompilerGenerated]
	// RVA: 0x287B5E4 Offset: 0x287B5E4 VA: 0x287B5E4
	private void <OnUIInit>b__38_6() { }

	[CompilerGenerated]
	// RVA: 0x287B5EC Offset: 0x287B5EC VA: 0x287B5EC
	private void <OnUIInit>b__38_7(bool data) { }

	[CompilerGenerated]
	// RVA: 0x287B5F4 Offset: 0x287B5F4 VA: 0x287B5F4
	private void <ShowPointDragTutorial>b__87_0() { }

	[CompilerGenerated]
	// RVA: 0x287B5F8 Offset: 0x287B5F8 VA: 0x287B5F8
	private void <Tutorial2>b__88_0() { }

	[CompilerGenerated]
	// RVA: 0x287B6D4 Offset: 0x287B6D4 VA: 0x287B6D4
	private void <PostAIRequest>b__125_0(NNMNFMPCOIH giError, NDJMBMCHIBL giWarning, byte[] respData) { }

	[CompilerGenerated]
	// RVA: 0x287BD40 Offset: 0x287BD40 VA: 0x287BD40
	private int <get_SearchNameCache>b__131_0(WorkShopPrefabResourceContentConfigData a, WorkShopPrefabResourceContentConfigData b) { }

	// RVA: 0x287C044 Offset: 0x287C044 VA: 0x287C044
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x287C04C Offset: 0x287C04C VA: 0x287C04C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[SkipRename]
private class AIAssistSearchResp // TypeDefIndex: 18689
{

	// Fields
	public UIHudNewSceneEditItemPanelController.AIAssistItemQueryResult response; // 0x10

	// Methods

	// RVA: 0x287C054 Offset: 0x287C054 VA: 0x287C054
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[SkipRename]
private class AIAssistItemQueryResult // TypeDefIndex: 18690
{

	// Fields
	public List<UIHudNewSceneEditItemPanelController.AIAssistItem> query_result; // 0x10

	// Methods

	// RVA: 0x287C05C Offset: 0x287C05C VA: 0x287C05C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[SkipRename]
private class AIAssistItem // TypeDefIndex: 18691
{

	// Fields
	public uint ItemID; // 0x10

	// Methods

	// RVA: 0x287C064 Offset: 0x287C064 VA: 0x287C064
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18692
{

	// Fields
	public static readonly UIHudNewSceneEditItemPanelController.<>c <>9; // 0x0
	public static EventDelegate.Callback <>9__38_4; // 0x8
	public static EventDelegate.Callback <>9__38_5; // 0x10
	public static Func<UIHudNewSceneEditTabController, UIToggleButton> <>9__42_0; // 0x18
	public static Action <>9__45_0; // 0x20
	public static Comparison<KeyValuePair<string, WorkShopPrefabResourceContentConfigData>> <>9__132_0; // 0x28
	public static Func<UIHudNewSceneEditTabController, UIToggleButton> <>9__133_0; // 0x30

	// Methods

	// RVA: 0x287C06C Offset: 0x287C06C VA: 0x287C06C
	private static void .cctor() { }

	// RVA: 0x287C0D0 Offset: 0x287C0D0 VA: 0x287C0D0
	public void .ctor() { }

	// RVA: 0x287C0D8 Offset: 0x287C0D8 VA: 0x287C0D8
	internal void <OnUIInit>b__38_4() { }

	// RVA: 0x287C220 Offset: 0x287C220 VA: 0x287C220
	internal void <OnUIInit>b__38_5() { }

	// RVA: 0x287C3D4 Offset: 0x287C3D4 VA: 0x287C3D4
	internal UIToggleButton <UpdatePrefabList>b__42_0(UIHudNewSceneEditTabController i) { }

	// RVA: 0x287C3F0 Offset: 0x287C3F0 VA: 0x287C3F0
	internal void <OnCreatorLvTipClick>b__45_0() { }

	// RVA: 0x287C618 Offset: 0x287C618 VA: 0x287C618
	internal int <SearchItem>b__132_0(KeyValuePair<string, WorkShopPrefabResourceContentConfigData> a, KeyValuePair<string, WorkShopPrefabResourceContentConfigData> b) { }

	// RVA: 0x287C68C Offset: 0x287C68C VA: 0x287C68C
	internal UIToggleButton <UpdateSearchList>b__133_0(UIHudNewSceneEditTabController i) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass61_0 // TypeDefIndex: 18693
{

	// Fields
	public UIHudNewSceneEditItemPanelController <>4__this; // 0x10
	public uint optionID; // 0x18

	// Methods

	// RVA: 0x2873760 Offset: 0x2873760 VA: 0x2873760
	public void .ctor() { }

	// RVA: 0x287C6A8 Offset: 0x287C6A8 VA: 0x287C6A8
	internal bool <OnSubTabSelect>b__0(UIHudSceneEditItem item) { }

	// RVA: 0x287C7A4 Offset: 0x287C7A4 VA: 0x287C7A4
	internal bool <OnSubTabSelect>b__1(UIHudSceneEditItem e) { }

	// RVA: 0x287C7D4 Offset: 0x287C7D4 VA: 0x287C7D4
	internal bool <OnSubTabSelect>b__2(UIHudSceneEditItem e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass61_1 // TypeDefIndex: 18694
{

	// Fields
	public UIHudSceneEditItem item; // 0x10

	// Methods

	// RVA: 0x287C79C Offset: 0x287C79C VA: 0x287C79C
	public void .ctor() { }

	// RVA: 0x287C804 Offset: 0x287C804 VA: 0x287C804
	internal bool <OnSubTabSelect>b__3(UIHudSceneEditItem e) { }
}
