// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRecommendLoadoutWindowController : UIPopupWindowController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 27837
{

	// Fields
	private const uint ALL_ROLES_ID = 520749066;
	private const int SEARCH_COOLDOWN_SEC = 5;
	private UIRecommendLoadoutWindowView m_View; // 0xF0
	private List<UIRecommendLoadoutWindowModeTabController> m_OfficialModeTabList; // 0xF8
	private List<UIRecommendLoadoutWindowModeTabController> m_KolModeTabList; // 0x100
	private List<UIRecommendLoadoutWindowRecommenderTabController> m_RecommenderTabList; // 0x108
	private Dictionary<uint, List<RecommendPlanItem>> m_Role2PlanList; // 0x110
	private Dictionary<uint, Dictionary<uint, List<RecommendPlanItem>>> m_KOLRole2Tab2PlanList; // 0x118
	private List<RecommendPlanItem> m_CurDataList; // 0x120
	private UIPopMenuSmallControler m_OfficialRoleFilterDropdown; // 0x128
	private UIPopMenuSmallControler m_KolRoleFilterDropdown; // 0x130
	private UIConfirmPlanItemController m_PlayerEditPlanContainerCtrl; // 0x138
	private UIPopMenuSmallControler m_PlayerEditPlanModeDropdownCtrl; // 0x140
	private UIPopMenuSmallControler m_PlayerEditPlanRoleDropdownCtrl; // 0x148
	private List<PopMenuData> m_OfficialRoleFilterMenuData; // 0x150
	private List<PopMenuData> m_KolRoleFilterMenuData; // 0x158
	private List<PopMenuData> m_ModeEditMenuData; // 0x160
	private List<PopMenuData> m_RoleEditMenuData; // 0x168
	private int m_SelectedPlayerPlanIndex; // 0x170
	private UIModelLoadout m_ModelLoadout; // 0x178
	private UIModelCheckNameValid m_ModelCheckNameValid; // 0x180
	private UIBuildNavigationController m_BuildCtrl; // 0x188
	private UIRecSelectTagPopupController m_RecSelectTagPopupCtrl; // 0x190
	private List<UILoadoutTagController> m_PlayerEditTagControllerList; // 0x198
	private uint m_OfficialModeTabId; // 0x1A0
	private uint m_KOLModeTabId; // 0x1A4
	private uint m_Role; // 0x1A8
	private bool m_HasNewRole; // 0x1AC
	private uint m_GoEntry; // 0x1B0
	private bool m_GoPosUsed; // 0x1B4
	private bool m_HasDescEverGotFocus; // 0x1B5
	private bool m_IsCheckingDirtyWord; // 0x1B6
	private bool m_IsSearchEnable; // 0x1B7
	private bool m_IsSearchResult; // 0x1B8
	private ulong m_SearchEndTime; // 0x1C0
	private uint m_SearchCountDownCallID; // 0x1C8
	private ERecommenderTabType m_RecommenderTabType; // 0x1CC
	private Coroutine m_DescLostFocusActionCoroutine; // 0x1D0
	private float m_DescLostFocusActionCoroutineTime; // 0x1D8
	private List<string> m_InfoLackedStr; // 0x1E0
	private bool m_IsEditingPublishedPlan; // 0x1E8
	private PlayerEditRecPlanItem m_PublishedPlanSnapshot; // 0x1F0

	// Methods

	// RVA: 0x4F9A6C0 Offset: 0x4F9A6C0 VA: 0x4F9A6C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x4F9A76C Offset: 0x4F9A76C VA: 0x4F9A76C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4F9B8FC Offset: 0x4F9B8FC VA: 0x4F9B8FC Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x4F9BB1C Offset: 0x4F9BB1C VA: 0x4F9BB1C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x4F9BD80 Offset: 0x4F9BD80 VA: 0x4F9BD80 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x4F9B7A8 Offset: 0x4F9B7A8 VA: 0x4F9B7A8
	private void InitData() { }

	// RVA: 0x4F9C1F4 Offset: 0x4F9C1F4 VA: 0x4F9C1F4
	private void InitKOLPlanListData() { }

	// RVA: 0x4F9F0A8 Offset: 0x4F9F0A8 VA: 0x4F9F0A8
	public bool IsCurOfficialRecommendedPlan(RecommendPlanItem plan) { }

	// RVA: 0x4F9BDDC Offset: 0x4F9BDDC VA: 0x4F9BDDC
	private void InitOfficialPlanListData() { }

	// RVA: 0x4F9F264 Offset: 0x4F9F264 VA: 0x4F9F264
	private void SetSearchResult(bool isSearchResult) { }

	// RVA: 0x4F9E9BC Offset: 0x4F9E9BC VA: 0x4F9E9BC
	private void RefreshRecommendPanelView(bool isClearSearchInput = false) { }

	// RVA: 0x4F9D800 Offset: 0x4F9D800 VA: 0x4F9D800
	private void InitTopRecommenderTab() { }

	// RVA: 0x4F9D054 Offset: 0x4F9D054 VA: 0x4F9D054
	private void InitModeTopTab() { }

	// RVA: 0x4F9DFE8 Offset: 0x4F9DFE8 VA: 0x4F9DFE8
	private void InitRoleFilterDropdown() { }

	// RVA: 0x4FA0E60 Offset: 0x4FA0E60 VA: 0x4FA0E60
	private bool CheckRequiredFields() { }

	// RVA: 0x4FA16A0 Offset: 0x4FA16A0 VA: 0x4FA16A0
	private void RefreshPlanPublishState(PlayerEditRecPlanItem plan) { }

	// RVA: 0x4F9F2CC Offset: 0x4F9F2CC VA: 0x4F9F2CC
	private void RefreshPlayerEditPanelData() { }

	// RVA: 0x4FA2EC0 Offset: 0x4FA2EC0 VA: 0x4FA2EC0
	private void CloseAllEditPanelUI() { }

	// RVA: 0x4FA25F4 Offset: 0x4FA25F4 VA: 0x4FA25F4
	private void RefreshPlayerEditPlanContainer(PlayerEditRecPlanItem planData) { }

	// RVA: 0x4FA31C8 Offset: 0x4FA31C8 VA: 0x4FA31C8
	private void RefreshPostButtonState() { }

	// RVA: 0x4FA1830 Offset: 0x4FA1830 VA: 0x4FA1830
	private void RefreshPlayerEditPlanModeDropdown(PlayerEditRecPlanItem planData) { }

	// RVA: 0x4FA1BB8 Offset: 0x4FA1BB8 VA: 0x4FA1BB8
	private void RefreshPlayerEditPlanRoleDropdown(PlayerEditRecPlanItem planData) { }

	// RVA: 0x4FA1F64 Offset: 0x4FA1F64 VA: 0x4FA1F64
	private void RefreshPlayerEditPlanNameInput(PlayerEditRecPlanItem planData) { }

	// RVA: 0x4FA2048 Offset: 0x4FA2048 VA: 0x4FA2048
	private void RefreshPlayerEditPlanDescriptionInput(PlayerEditRecPlanItem planData) { }

	// RVA: 0x4FA2264 Offset: 0x4FA2264 VA: 0x4FA2264
	private void RefreshPlayerEditPlanTagList(PlayerEditRecPlanItem planData) { }

	// RVA: 0x4FA4120 Offset: 0x4FA4120 VA: 0x4FA4120
	private void ClearPlayerEditTagControllers() { }

	// RVA: 0x4FA0740 Offset: 0x4FA0740 VA: 0x4FA0740
	private void GenerateRoleFilterMenuData(ERecommenderTabType recommenderTabType) { }

	// RVA: 0x4FA4360 Offset: 0x4FA4360 VA: 0x4FA4360
	private PopMenuData GetRoleFilterDataById(uint roleId) { }

	// RVA: 0x4FA3AF0 Offset: 0x4FA3AF0 VA: 0x4FA3AF0
	private void GenerateRoleEditMenuData() { }

	// RVA: 0x4F9F674 Offset: 0x4F9F674 VA: 0x4F9F674
	private void BuildRecommendPlanData() { }

	// RVA: 0x4F9F520 Offset: 0x4F9F520 VA: 0x4F9F520
	private void SortRecommendPlanList(List<RecommendPlanItem> planList) { }

	// RVA: 0x4FA45A0 Offset: 0x4FA45A0 VA: 0x4FA45A0
	private void SelectPlanItem() { }

	// RVA: 0x4FA479C Offset: 0x4FA479C VA: 0x4FA479C
	private void OnRoleFilterItemSelected(object obj) { }

	// RVA: 0x4FA493C Offset: 0x4FA493C VA: 0x4FA493C
	private void OnPlayerEditPlanRoleItemSelected(object obj) { }

	// RVA: 0x4FA4868 Offset: 0x4FA4868 VA: 0x4FA4868
	private void OnRoleItemClick(uint data) { }

	// RVA: 0x4FA4A44 Offset: 0x4FA4A44 VA: 0x4FA4A44
	private void OnClickBackButton() { }

	// RVA: 0x4FA4B30 Offset: 0x4FA4B30 VA: 0x4FA4B30
	private void OnClickSearchEntrence() { }

	// RVA: 0x4FA4C78 Offset: 0x4FA4C78 VA: 0x4FA4C78
	private void OnClickClearButton() { }

	// RVA: 0x4FA4DA0 Offset: 0x4FA4DA0 VA: 0x4FA4DA0
	private void OnClickSearchButton() { }

	// RVA: 0x4FA5580 Offset: 0x4FA5580 VA: 0x4FA5580
	private void OnSearchInputChanged() { }

	// RVA: 0x4FA53A0 Offset: 0x4FA53A0 VA: 0x4FA53A0
	private void OnSearchCountDownStarted() { }

	// RVA: 0x4FA565C Offset: 0x4FA565C VA: 0x4FA565C
	private void OnSearchCountDownFinished() { }

	// RVA: 0x4FA544C Offset: 0x4FA544C VA: 0x4FA544C
	private void SearchCountDown() { }

	// RVA: 0x4FA5768 Offset: 0x4FA5768 VA: 0x4FA5768
	private void OnClickNameInputBtn() { }

	// RVA: 0x4FA58D0 Offset: 0x4FA58D0 VA: 0x4FA58D0
	private void OnPlayerEditPlanDescriptionInputChanged(string description) { }

	// RVA: 0x4FA46E0 Offset: 0x4FA46E0 VA: 0x4FA46E0
	private void OnClickModeTab(uint tab, bool isFromClick = false) { }

	// RVA: 0x4FA02C8 Offset: 0x4FA02C8 VA: 0x4FA02C8
	private void OnClickOfficialModeTab(uint tab, bool isFromClick = false) { }

	// RVA: 0x4FA04C4 Offset: 0x4FA04C4 VA: 0x4FA04C4
	private void OnClickKOLModeTab(uint tab, bool isFromClick = false) { }

	// RVA: 0x4F9FF0C Offset: 0x4F9FF0C VA: 0x4F9FF0C
	private void OnClickRecommenderTab(uint recommenderType, bool isFromClick = false) { }

	// RVA: 0x4FA5A1C Offset: 0x4FA5A1C VA: 0x4FA5A1C
	private void OnClickAddTag() { }

	// RVA: 0x4FA5C3C Offset: 0x4FA5C3C VA: 0x4FA5C3C
	private void OnClickDisabledPostBtn() { }

	// RVA: 0x4FA5F94 Offset: 0x4FA5F94 VA: 0x4FA5F94
	private void OnClickEnabledPostBtn() { }

	// RVA: 0x4FA6378 Offset: 0x4FA6378 VA: 0x4FA6378
	private void OnClickDeletePlanBtn() { }

	// RVA: 0x4FA672C Offset: 0x4FA672C VA: 0x4FA672C
	private void OnClickCloseBtn() { }

	// RVA: 0x4FA6B14 Offset: 0x4FA6B14 VA: 0x4FA6B14
	private void OnClickEditPlanBtn() { }

	// RVA: 0x4FA6C18 Offset: 0x4FA6C18 VA: 0x4FA6C18
	private void ExitEditingPublishedPlan(bool restoreSnapshot) { }

	// RVA: 0x4FA6D74 Offset: 0x4FA6D74 VA: 0x4FA6D74
	private void onClickSelectPlan() { }

	// RVA: 0x4F9E808 Offset: 0x4F9E808 VA: 0x4F9E808
	private void InitPlayerEditPanel() { }

	// RVA: 0x4FA1784 Offset: 0x4FA1784 VA: 0x4FA1784
	private bool IsSeletedIndexValid() { }

	// RVA: 0x4FA2CA4 Offset: 0x4FA2CA4 VA: 0x4FA2CA4
	private void SetSelectedPlayerPlan(int index) { }

	// RVA: 0x4FA38B4 Offset: 0x4FA38B4 VA: 0x4FA38B4
	private PopMenuData FindPlayerEditPlanModeDataByGameMode(NDBAPALGBFN gameMode) { }

	// RVA: 0x4FA6EDC Offset: 0x4FA6EDC VA: 0x4FA6EDC
	private PopMenuData GetNoSelectionModeData() { }

	// RVA: 0x4FA700C Offset: 0x4FA700C VA: 0x4FA700C
	private PopMenuData GetNoSelectionRoleData() { }

	// RVA: 0x4FA3318 Offset: 0x4FA3318 VA: 0x4FA3318
	private void GeneratePlayerEditPlanModeMenuData() { }

	// RVA: 0x4FA7140 Offset: 0x4FA7140 VA: 0x4FA7140
	private void OnPlayerEditPlanModeFilterItemSelected(object obj) { }

	// RVA: 0x4FA3EE4 Offset: 0x4FA3EE4 VA: 0x4FA3EE4
	private PopMenuData FindPlayerEditPlanRoleDataByRoleID(uint roleID) { }

	// RVA: 0x4FA7248 Offset: 0x4FA7248 VA: 0x4FA7248
	private void OnDescriptionGetFocus() { }

	// RVA: 0x4FA7310 Offset: 0x4FA7310 VA: 0x4FA7310
	private void OnDescriptionLostFocus() { }

	[IteratorStateMachine]
	// RVA: 0x4FA7468 Offset: 0x4FA7468 VA: 0x4FA7468
	private IEnumerator OnDescriptionLostFocusCoroutine() { }

	// RVA: 0x4FA7544 Offset: 0x4FA7544 VA: 0x4FA7544 Slot: 80
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x4FA7694 Offset: 0x4FA7694 VA: 0x4FA7694 Slot: 81
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x4FA7704 Offset: 0x4FA7704 VA: 0x4FA7704
	public void GoposWithEntryID(uint planId) { }

	// RVA: 0x4FA776C Offset: 0x4FA776C VA: 0x4FA776C
	public void SetBuildCtrl(UIBuildNavigationController buildCtrl) { }

	// RVA: 0x4FA7800 Offset: 0x4FA7800 VA: 0x4FA7800
	private void OnPlayerPlanItemClickedEvent(int index) { }

	// RVA: 0x4FA7C38 Offset: 0x4FA7C38 VA: 0x4FA7C38 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4F9BA74 Offset: 0x4F9BA74 VA: 0x4F9BA74
	private void SaveEditPlanData() { }

	// RVA: 0x4FA7CF4 Offset: 0x4FA7CF4 VA: 0x4FA7CF4 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4FA8080 Offset: 0x4FA8080 VA: 0x4FA8080
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4FA83A0 Offset: 0x4FA83A0 VA: 0x4FA83A0
	private void <OnUIInit>b__43_0() { }

	[CompilerGenerated]
	// RVA: 0x4FA83A4 Offset: 0x4FA83A4 VA: 0x4FA83A4
	private void <OnUIInit>b__43_1() { }

	[CompilerGenerated]
	// RVA: 0x4FA83E4 Offset: 0x4FA83E4 VA: 0x4FA83E4
	private void <OnUIInit>b__43_2(uint tab) { }

	[CompilerGenerated]
	// RVA: 0x4FA83EC Offset: 0x4FA83EC VA: 0x4FA83EC
	private void <OnUIInit>b__43_3(uint recommenderType) { }

	[CompilerGenerated]
	// RVA: 0x4FA83F4 Offset: 0x4FA83F4 VA: 0x4FA83F4
	private bool <RefreshRecommendPanelView>b__52_0(RecommendPlanItem p) { }

	[CompilerGenerated]
	// RVA: 0x4FA8418 Offset: 0x4FA8418 VA: 0x4FA8418
	private void <InitRoleFilterDropdown>b__55_0() { }

	[CompilerGenerated]
	// RVA: 0x4FA8420 Offset: 0x4FA8420 VA: 0x4FA8420
	private void <InitRoleFilterDropdown>b__55_1() { }

	[CompilerGenerated]
	// RVA: 0x4FA8428 Offset: 0x4FA8428 VA: 0x4FA8428
	private bool <InitRoleFilterDropdown>b__55_4(PopMenuData item) { }

	[CompilerGenerated]
	// RVA: 0x4FA84B8 Offset: 0x4FA84B8 VA: 0x4FA84B8
	private bool <InitRoleFilterDropdown>b__55_5(PopMenuData item) { }

	[CompilerGenerated]
	// RVA: 0x4FA8548 Offset: 0x4FA8548 VA: 0x4FA8548
	private void <RefreshPlayerEditPlanRoleDropdown>b__63_0() { }

	[CompilerGenerated]
	// RVA: 0x4FA854C Offset: 0x4FA854C VA: 0x4FA854C
	private void <OnClickEnabledPostBtn>b__93_1(uint schemeId) { }

	// RVA: 0x4FA8574 Offset: 0x4FA8574 VA: 0x4FA8574
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4FA857C Offset: 0x4FA857C VA: 0x4FA857C
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x4FA8584 Offset: 0x4FA8584 VA: 0x4FA8584
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x4FA858C Offset: 0x4FA858C VA: 0x4FA858C
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27831
{

	// Fields
	public static readonly UIRecommendLoadoutWindowController.<>c <>9; // 0x0
	public static Predicate<RecommendPlanItem> <>9__48_0; // 0x8
	public static Predicate<RecommendPlanItem> <>9__48_1; // 0x10
	public static Func<RecommenderTabDesc, bool> <>9__53_0; // 0x18
	public static Func<RecommenderTabDesc, int> <>9__53_1; // 0x20
	public static Action <>9__55_2; // 0x28
	public static Action <>9__55_3; // 0x30
	public static Comparison<RecommendPlanItem> <>9__72_0; // 0x38

	// Methods

	// RVA: 0x4FA8594 Offset: 0x4FA8594 VA: 0x4FA8594
	private static void .cctor() { }

	// RVA: 0x4FA85F8 Offset: 0x4FA85F8 VA: 0x4FA85F8
	public void .ctor() { }

	// RVA: 0x4FA8600 Offset: 0x4FA8600 VA: 0x4FA8600
	internal bool <InitKOLPlanListData>b__48_0(RecommendPlanItem p) { }

	// RVA: 0x4FA8620 Offset: 0x4FA8620 VA: 0x4FA8620
	internal bool <InitKOLPlanListData>b__48_1(RecommendPlanItem p) { }

	// RVA: 0x4FA8640 Offset: 0x4FA8640 VA: 0x4FA8640
	internal bool <InitTopRecommenderTab>b__53_0(RecommenderTabDesc t) { }

	// RVA: 0x4FA8658 Offset: 0x4FA8658 VA: 0x4FA8658
	internal int <InitTopRecommenderTab>b__53_1(RecommenderTabDesc t) { }

	// RVA: 0x4FA8670 Offset: 0x4FA8670 VA: 0x4FA8670
	internal void <InitRoleFilterDropdown>b__55_2() { }

	// RVA: 0x4FA8740 Offset: 0x4FA8740 VA: 0x4FA8740
	internal void <InitRoleFilterDropdown>b__55_3() { }

	// RVA: 0x4FA8810 Offset: 0x4FA8810 VA: 0x4FA8810
	internal int <SortRecommendPlanList>b__72_0(RecommendPlanItem a, RecommendPlanItem b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass115_0 // TypeDefIndex: 27832
{

	// Fields
	public UIRecommendLoadoutWindowController <>4__this; // 0x10
	public int index; // 0x18
	public UISecondConfirmContoller confirmWnd; // 0x20

	// Methods

	// RVA: 0x4FA7C30 Offset: 0x4FA7C30 VA: 0x4FA7C30
	public void .ctor() { }

	// RVA: 0x4FA8838 Offset: 0x4FA8838 VA: 0x4FA8838
	internal void <OnPlayerPlanItemClickedEvent>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass93_0 // TypeDefIndex: 27833
{

	// Fields
	public UISecondConfirmContoller confirmWnd; // 0x10
	public UIRecommendLoadoutWindowController <>4__this; // 0x18

	// Methods

	// RVA: 0x4FA6370 Offset: 0x4FA6370 VA: 0x4FA6370
	public void .ctor() { }

	// RVA: 0x4FA8888 Offset: 0x4FA8888 VA: 0x4FA8888
	internal void <OnClickEnabledPostBtn>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass94_0 // TypeDefIndex: 27834
{

	// Fields
	public UISecondConfirmContoller confirmWnd; // 0x10
	public UIRecommendLoadoutWindowController <>4__this; // 0x18

	// Methods

	// RVA: 0x4FA6724 Offset: 0x4FA6724 VA: 0x4FA6724
	public void .ctor() { }

	// RVA: 0x4FA8968 Offset: 0x4FA8968 VA: 0x4FA8968
	internal void <OnClickDeletePlanBtn>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass95_0 // TypeDefIndex: 27835
{

	// Fields
	public UIRecommendLoadoutWindowController <>4__this; // 0x10
	public UISecondConfirmContoller confirmWnd; // 0x18

	// Methods

	// RVA: 0x4FA6B0C Offset: 0x4FA6B0C VA: 0x4FA6B0C
	public void .ctor() { }

	// RVA: 0x4FA89B0 Offset: 0x4FA89B0 VA: 0x4FA89B0
	internal void <OnClickCloseBtn>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnDescriptionLostFocusCoroutine>d__110 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27836
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIRecommendLoadoutWindowController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4FA7518 Offset: 0x4FA7518 VA: 0x4FA7518
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4FA89EC Offset: 0x4FA89EC VA: 0x4FA89EC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4FA89F0 Offset: 0x4FA89F0 VA: 0x4FA89F0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4FA8E54 Offset: 0x4FA8E54 VA: 0x4FA8E54 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4FA8E5C Offset: 0x4FA8E5C VA: 0x4FA8E5C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4FA8E9C Offset: 0x4FA8E9C VA: 0x4FA8E9C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
