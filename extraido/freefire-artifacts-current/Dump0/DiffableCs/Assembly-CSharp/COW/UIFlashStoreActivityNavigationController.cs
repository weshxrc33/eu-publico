// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFlashStoreActivityNavigationController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 16697
{

	// Fields
	public const string LOG_IDENTIFIER = "FlashStoreActivityNavigation";
	private const string TITLE_DESC_KEY = "T_35_LC_FLASHSTORE_HINT1";
	private const string RULE_POPUP_TITLE_KEY = "TXT_CLAN_GENERAL";
	private const string ACTIVITIES_PANEL_DESC_KEY = "T_35_LC_FLASHSTORE_NUMBER";
	private const string GUIDE_STEP1_KEY = "FlashStoreActivity_Step1_Account{0}";
	private const string GUIDE_STEP2_KEY = "FlashStoreActivity_Step2_Account{0}";
	private const string GUIDE_STEP3_KEY = "FlashStoreActivity_Step3_Account{0}";
	private const string FLASH_GEM_SPRITE_NAME = "FF_UI_FlashStore_PurpleDiamond";
	private const string NORMAL_GEM_SPRITE_NAME = "FF_UI_FlashStore_Diamond";
	private uint m_FlashStoreActivityID; // 0x124
	private uint m_SelectedActivityGroupID; // 0x128
	private uint m_DelayExecuteGuidePeek; // 0x12C
	private UIFlashStoreActivityNavigationView m_View; // 0x130
	private Coroutine m_ResetScrollViewShowGuideCoroutine; // 0x138
	private readonly List<int> m_ActivitySubGroupStartIndexList; // 0x140
	private readonly List<UIBaseController> m_ActivityPanelCtrlList; // 0x148
	private readonly List<UIFlashStoreActivityPhaseNodeController> m_PhaseNodeCtrlList; // 0x150
	private readonly Queue<UICommonGuideData> m_GuideDataQueue; // 0x158

	// Methods

	// RVA: 0x1EED2FC Offset: 0x1EED2FC VA: 0x1EED2FC
	public static UIFlashStoreActivityNavigationController.FlashStoreActivityNavigationData GetNavigationDataExposed(List<object> rawData) { }

	// RVA: 0x1EED478 Offset: 0x1EED478 VA: 0x1EED478
	public static ResourceID GetResourceID() { }

	// RVA: 0x1EED524 Offset: 0x1EED524 VA: 0x1EED524 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1EEDA2C Offset: 0x1EEDA2C VA: 0x1EEDA2C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1EEDC40 Offset: 0x1EEDC40 VA: 0x1EEDC40 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1EEF1B8 Offset: 0x1EEF1B8 VA: 0x1EEF1B8 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1EEF924 Offset: 0x1EEF924 VA: 0x1EEF924 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1EED354 Offset: 0x1EED354 VA: 0x1EED354
	private static UIFlashStoreActivityNavigationController.FlashStoreActivityNavigationData GetNavigationData(List<object> rawData) { }

	// RVA: 0x1EEF9DC Offset: 0x1EEF9DC VA: 0x1EEF9DC
	private int GetFlashStoreActivityTypeScore(ClientActivityDesc activityDesc) { }

	// RVA: 0x1EEFB24 Offset: 0x1EEFB24 VA: 0x1EEFB24
	private int GetFlashStoreActivityStateScore(uint activityID) { }

	// RVA: 0x1EEFC58 Offset: 0x1EEFC58 VA: 0x1EEFC58
	private List<ClientActivityDesc> GetSortedActivityDescList() { }

	// RVA: 0x1EEE94C Offset: 0x1EEE94C VA: 0x1EEE94C
	private uint GetPhaseNodeToSelect(uint[] activityGroupIDArray, uint assignedSelectGroupID) { }

	// RVA: 0x1EEFEC0 Offset: 0x1EEFEC0 VA: 0x1EEFEC0
	private int GetSubGroupIdxToSelect(List<ClientActivityDesc> sortedActivityDescList, uint assignedSelectActivityID = 0) { }

	// RVA: 0x1EEEC74 Offset: 0x1EEEC74 VA: 0x1EEEC74
	private void SelectPhaseNode(uint activityGroupID) { }

	// RVA: 0x1EF0918 Offset: 0x1EF0918 VA: 0x1EF0918
	private int FlashStoreActivityComparison(ClientActivityDesc x, ClientActivityDesc y) { }

	// RVA: 0x1EEEFC0 Offset: 0x1EEEFC0 VA: 0x1EEEFC0
	private void AfterPhaseNodeSelected(uint assignedSelectActivityID = 0) { }

	// RVA: 0x1EF1174 Offset: 0x1EF1174 VA: 0x1EF1174
	private void StartResetScrollViewShowGuideCoroutine(int selectedSubGroupIdx) { }

	[IteratorStateMachine]
	// RVA: 0x1EF1224 Offset: 0x1EF1224 VA: 0x1EF1224
	private IEnumerator ResetScrollViewShowGuideCoroutine(int selectedSubGroupIdx) { }

	// RVA: 0x1EED8C8 Offset: 0x1EED8C8 VA: 0x1EED8C8
	private void SetupDefaultState() { }

	// RVA: 0x1EF1318 Offset: 0x1EF1318 VA: 0x1EF1318
	private void OnTitleImageDownloadFinished() { }

	// RVA: 0x1EEDE20 Offset: 0x1EEDE20 VA: 0x1EEDE20
	private void PrepareTopBarTokens() { }

	// RVA: 0x1EEE3E4 Offset: 0x1EEE3E4 VA: 0x1EEE3E4
	private void RefreshAllPhaseNodesAndSliderValue(uint[] activityGroupArray) { }

	// RVA: 0x1EF1460 Offset: 0x1EF1460 VA: 0x1EF1460
	private void AdjustSliderHeightOnReposition() { }

	// RVA: 0x1EEE044 Offset: 0x1EEE044 VA: 0x1EEE044
	private void RefreshTitleImage() { }

	// RVA: 0x1EEE210 Offset: 0x1EEE210 VA: 0x1EEE210
	private void RefreshTitleDescription() { }

	// RVA: 0x1EF0A5C Offset: 0x1EF0A5C VA: 0x1EF0A5C
	private void RefreshActivitiesPanel(List<ClientActivityDesc> shallowCopiedList) { }

	// RVA: 0x1EEF698 Offset: 0x1EEF698 VA: 0x1EEF698
	private void RefreshActivitiesPanelTitle() { }

	// RVA: 0x1EEF290 Offset: 0x1EEF290 VA: 0x1EEF290
	private void RefreshActivitiesPanelContent() { }

	// RVA: 0x1EEF550 Offset: 0x1EEF550 VA: 0x1EEF550
	private void RefreshActivitiesPanelReceiveAllBtn() { }

	// RVA: 0x1EF17C0 Offset: 0x1EF17C0 VA: 0x1EF17C0
	private static void OnTopBarGemsTokenClick() { }

	// RVA: 0x1EED70C Offset: 0x1EED70C VA: 0x1EED70C
	private void AddEventDelegate() { }

	// RVA: 0x1EF1920 Offset: 0x1EF1920 VA: 0x1EF1920
	private void OnReceiveAllBtnClick() { }

	// RVA: 0x1EF1B14 Offset: 0x1EF1B14 VA: 0x1EF1B14
	private void OnRuleBtnClick() { }

	// RVA: 0x1EF1D84 Offset: 0x1EF1D84 VA: 0x1EF1D84
	private void OnPhaseNodeSelect(uint activityGroupID) { }

	// RVA: 0x1EF1EC8 Offset: 0x1EF1EC8 VA: 0x1EF1EC8
	private bool TryGetGuideStep1Widget(out UIWidget widget) { }

	// RVA: 0x1EF23A0 Offset: 0x1EF23A0 VA: 0x1EF23A0
	private bool TryGetGuideStep2Widget(out UIWidget widget) { }

	// RVA: 0x1EF2878 Offset: 0x1EF2878 VA: 0x1EF2878
	private bool TryGetGuideStep3Widget(out UIWidget widget) { }

	// RVA: 0x1EEDB64 Offset: 0x1EEDB64 VA: 0x1EEDB64
	private void StopGuideQueue() { }

	// RVA: 0x1EF2BC0 Offset: 0x1EF2BC0 VA: 0x1EF2BC0
	private void PrepareGuideDataQueue() { }

	// RVA: 0x1EF315C Offset: 0x1EF315C VA: 0x1EF315C
	private void StartDelayExecuteGuidePeek() { }

	// RVA: 0x1EF32BC Offset: 0x1EF32BC VA: 0x1EF32BC
	private void DelayExecuteGuidePeek() { }

	// RVA: 0x1EF3588 Offset: 0x1EF3588 VA: 0x1EF3588
	private void PopAndExecuteNext() { }

	// RVA: 0x1EF3740 Offset: 0x1EF3740 VA: 0x1EF3740
	public void .ctor() { }

	// RVA: 0x1EF38EC Offset: 0x1EF38EC VA: 0x1EF38EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1EF38F4 Offset: 0x1EF38F4 VA: 0x1EF38F4
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1EF38FC Offset: 0x1EF38FC VA: 0x1EF38FC
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FlashStoreActivityNavigationData // TypeDefIndex: 16695
{

	// Fields
	public uint FlashStoreActivityID; // 0x10
	public uint SelectGroupID; // 0x14
	public uint SelectActivityID; // 0x18

	// Methods

	// RVA: 0x1EEF9B0 Offset: 0x1EEF9B0 VA: 0x1EEF9B0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ResetScrollViewShowGuideCoroutine>d__36 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16696
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIFlashStoreActivityNavigationController <>4__this; // 0x20
	public int selectedSubGroupIdx; // 0x28
	private int <startIdx>5__2; // 0x2C
	private UIBaseController <firstController>5__3; // 0x30
	private float <protection>5__4; // 0x38
	private int <waitCount>5__5; // 0x3C
	private WaitForSeconds <waitForSeconds>5__6; // 0x40
	private UIBaseController[] <cacheCtrlList>5__7; // 0x48
	private int <i>5__8; // 0x50

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1EF12EC Offset: 0x1EF12EC VA: 0x1EF12EC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1EF3904 Offset: 0x1EF3904 VA: 0x1EF3904 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1EF3908 Offset: 0x1EF3908 VA: 0x1EF3908 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1EF4248 Offset: 0x1EF4248 VA: 0x1EF4248 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1EF4250 Offset: 0x1EF4250 VA: 0x1EF4250 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1EF4290 Offset: 0x1EF4290 VA: 0x1EF4290 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
