// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITaskController : UIPreviewNavigationController, IUIModelDataChangeObserver // TypeDefIndex: 23575
{

	// Fields
	private UIModelActivity m_ModelActivity; // 0x150
	private UIModelAnnouncement m_ModelAnnouncement; // 0x158
	private UIModelBooyahPass m_ModelBP; // 0x160
	private UIModelMapOpeningInfo m_ModelMapOpeningInfo; // 0x168
	private UIModelUser m_ModelUser; // 0x170
	private UITaskView m_View; // 0x178
	private List<UITaskController.TaskData> m_TaskDatas; // 0x180
	private List<StandardTopTabItemViewData> m_TabDataList; // 0x188
	private UIStandardTopTabController m_TabCtrl; // 0x190
	private FrontendPreviewType m_LastPreviewUIType; // 0x198
	private const float m_DrawerTabBottomShrink = 190;
	private UIElitePassChallengeController m_EPChallengeCtrl; // 0x1A0
	private UILadderRankTaskController m_LadderRankTaskCtrl; // 0x1A8
	private UIActivitySignInController m_SignInCtrl; // 0x1B0
	private UIStandardDrawerTabRemakeController m_EPTabCtrl; // 0x1B8
	private UIStandardDrawerTabRemakeController m_LadderRankTabCtrl; // 0x1C0
	private bool m_IsBPAvailable; // 0x1C8
	private bool m_IsBPDataReady; // 0x1C9
	private bool m_IsEPTaskTabShown; // 0x1CA
	private bool m_HasSetIgnoreSubTabRedPointBounds; // 0x1CB
	private List<EPTaskTabData> m_EPTaskTabDatas; // 0x1D0
	private List<StandardTabItemViewData> m_EPMainTabDataList; // 0x1D8
	private List<StandardSubTabItemViewData> m_EPWeeklySubTabDataList; // 0x1E0
	private List<StandardSubTabItemViewData> m_WinPassSubTabDataList; // 0x1E8
	private List<StandardSubTabItemViewData> m_RankRewardSubTabDataList; // 0x1F0
	private int m_WinPassMainTabIndex; // 0x1F8
	private int m_RankRewardMainTabIndex; // 0x1FC
	private EEPTaskTab m_CurEPTaskTab; // 0x200
	private ELadderRankTaskSubTab m_CurEPRankSubTab; // 0x204
	private EEPTaskTab m_PendingEPTaskTab; // 0x208
	private ELadderRankTaskSubTab m_PendingRankSubTab; // 0x20C
	private UICommonGuideController m_EPWeeklyTabUnlockGuideCtrl; // 0x210
	private uint m_EPWeeklyGuideDelayID; // 0x218
	[CompilerGenerated]
	private ELadderRankTaskSubTab <LadderRankTaskSubTab>k__BackingField; // 0x21C
	public uint SelectedRewardPoints; // 0x220
	public uint SelectedRankCallsignItemId; // 0x224
	private int m_CurShowEPMaxRewardIndex; // 0x228
	private int m_CurShowFPMaxRewardIndex; // 0x22C
	private bool m_IsForbid; // 0x230
	[CompilerGenerated]
	private UITaskController.TaskTab <CurTab>k__BackingField; // 0x234

	// Properties
	public ELadderRankTaskSubTab LadderRankTaskSubTab { get; set; }
	public int CurShowMaxRewardIndex { get; }
	public UITaskController.TaskTab CurTab { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x402EF68 Offset: 0x402EF68 VA: 0x402EF68
	public ELadderRankTaskSubTab get_LadderRankTaskSubTab() { }

	[CompilerGenerated]
	// RVA: 0x402EF70 Offset: 0x402EF70 VA: 0x402EF70
	private void set_LadderRankTaskSubTab(ELadderRankTaskSubTab value) { }

	// RVA: 0x402EF78 Offset: 0x402EF78 VA: 0x402EF78
	public int get_CurShowMaxRewardIndex() { }

	[CompilerGenerated]
	// RVA: 0x402EFFC Offset: 0x402EFFC VA: 0x402EFFC
	public UITaskController.TaskTab get_CurTab() { }

	[CompilerGenerated]
	// RVA: 0x402F004 Offset: 0x402F004 VA: 0x402F004
	public void set_CurTab(UITaskController.TaskTab value) { }

	// RVA: 0x402F00C Offset: 0x402F00C VA: 0x402F00C
	internal static bool IsCSPeakGoalAvailable() { }

	// RVA: 0x402F0E8 Offset: 0x402F0E8 VA: 0x402F0E8
	internal static ELadderRankTaskSubTab GetDefaultLadderRankSubTab() { }

	// RVA: 0x402F268 Offset: 0x402F268 VA: 0x402F268
	private UILadderRankTaskController GetActiveLadderRankTaskController() { }

	// RVA: 0x402F344 Offset: 0x402F344 VA: 0x402F344
	private bool IsShowingEPRankTab() { }

	// RVA: 0x402F3C8 Offset: 0x402F3C8 VA: 0x402F3C8
	private bool IsBPEntranceUnlocked() { }

	// RVA: 0x402F440 Offset: 0x402F440 VA: 0x402F440
	private bool IsBPAvailable() { }

	// RVA: 0x402F528 Offset: 0x402F528 VA: 0x402F528
	public static ResourceID GetResourceID() { }

	// RVA: 0x402F5D4 Offset: 0x402F5D4 VA: 0x402F5D4 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x402F7B4 Offset: 0x402F7B4 VA: 0x402F7B4 Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x402F81C Offset: 0x402F81C VA: 0x402F81C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4030930 Offset: 0x4030930 VA: 0x4030930 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x4030AE0 Offset: 0x4030AE0 VA: 0x4030AE0
	public void ChangeForbidEscState(bool isForbid) { }

	// RVA: 0x4030B48 Offset: 0x4030B48 VA: 0x4030B48 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x4030C18 Offset: 0x4030C18 VA: 0x4030C18 Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x4030D60 Offset: 0x4030D60 VA: 0x4030D60 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x4030E08 Offset: 0x4030E08 VA: 0x4030E08 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4030ED0 Offset: 0x4030ED0 VA: 0x4030ED0
	private void OnClickClose() { }

	// RVA: 0x40303A4 Offset: 0x40303A4 VA: 0x40303A4
	private void CreateTabs(UITaskController.TaskData data) { }

	// RVA: 0x4030F90 Offset: 0x4030F90 VA: 0x4030F90
	public void GotoTab(UITaskController.TaskTab tab) { }

	// RVA: 0x4031160 Offset: 0x4031160 VA: 0x4031160
	public void SetPendingTab(EEPTaskTab epTab, ELadderRankTaskSubTab rankSubTab) { }

	// RVA: 0x40311D8 Offset: 0x40311D8 VA: 0x40311D8
	private bool HasPendingEPTab() { }

	// RVA: 0x4031240 Offset: 0x4031240 VA: 0x4031240
	public void ClearPendingTab() { }

	// RVA: 0x40312A0 Offset: 0x40312A0 VA: 0x40312A0
	private void OnSelectTab(UITaskController.TaskTab tab) { }

	// RVA: 0x4031AA8 Offset: 0x4031AA8 VA: 0x4031AA8
	private void HideContentsExcept(UITaskController.TaskTab contentTab) { }

	// RVA: 0x40323F8 Offset: 0x40323F8 VA: 0x40323F8
	private void ShowDrawerTab(UITaskController.TaskTab tab) { }

	// RVA: 0x4031F8C Offset: 0x4031F8C VA: 0x4031F8C
	private void SelectDailySigninTab() { }

	// RVA: 0x4032134 Offset: 0x4032134 VA: 0x4032134
	private void SelectLadderRankTab() { }

	// RVA: 0x4031C9C Offset: 0x4031C9C VA: 0x4031C9C
	private void SelectEPTab() { }

	// RVA: 0x40309D0 Offset: 0x40309D0 VA: 0x40309D0
	private void TryRequestBPMainInfoForEPTab() { }

	// RVA: 0x4032BFC Offset: 0x4032BFC VA: 0x4032BFC
	private void OnBPMainInfoReady() { }

	// RVA: 0x40325D4 Offset: 0x40325D4 VA: 0x40325D4
	private void CreateEPTab() { }

	// RVA: 0x40340B4 Offset: 0x40340B4 VA: 0x40340B4
	private void SetEPTaskTabVisible(bool visible) { }

	[IteratorStateMachine]
	// RVA: 0x4034E8C Offset: 0x4034E8C VA: 0x4034E8C
	private IEnumerator DelayReposEPTab() { }

	// RVA: 0x4033138 Offset: 0x4033138 VA: 0x4033138
	private void ShowEPTaskTab() { }

	// RVA: 0x40332B0 Offset: 0x40332B0 VA: 0x40332B0
	private void InitEPTaskTabData() { }

	// RVA: 0x4033AE4 Offset: 0x4033AE4 VA: 0x4033AE4
	private void CreateEPTaskTab() { }

	// RVA: 0x4034174 Offset: 0x4034174 VA: 0x4034174
	private void CreateWinPassTab() { }

	// RVA: 0x40346FC Offset: 0x40346FC VA: 0x40346FC
	private void CreateRankRewardTab() { }

	// RVA: 0x40350A4 Offset: 0x40350A4 VA: 0x40350A4
	private ELadderRankTaskSubTab ResolveRankGoalsSubTab(ELadderRankTaskSubTab requestedSubTab) { }

	// RVA: 0x4032718 Offset: 0x4032718 VA: 0x4032718
	private void SelectEPTabAfterCreated() { }

	// RVA: 0x40327FC Offset: 0x40327FC VA: 0x40327FC
	private bool TrySelectPendingEPTab() { }

	// RVA: 0x40352D0 Offset: 0x40352D0 VA: 0x40352D0
	private EEPTaskTab SelectEPDefaultTab(ref bool needShowGuide) { }

	// RVA: 0x4035994 Offset: 0x4035994 VA: 0x4035994
	private void SelectEPDailyOrWeekTab(EEPTaskTab tab) { }

	// RVA: 0x40357CC Offset: 0x40357CC VA: 0x40357CC
	private void SelectEPRankTab(ELadderRankTaskSubTab requestedSubTab) { }

	// RVA: 0x4035AAC Offset: 0x4035AAC VA: 0x4035AAC
	private bool IsWeeklyTaskTab(EEPTaskTab tab) { }

	// RVA: 0x4032914 Offset: 0x4032914 VA: 0x4032914
	private void OnEPSubTabSelected(EEPTaskTab tab, ELadderRankTaskSubTab rankSubTab) { }

	// RVA: 0x4036274 Offset: 0x4036274 VA: 0x4036274
	private void ShowLadderRankTaskContent(ELadderRankTaskSubTab subTab) { }

	// RVA: 0x4032DB8 Offset: 0x4032DB8 VA: 0x4032DB8
	private void UpdateTabRedDot() { }

	// RVA: 0x4035B1C Offset: 0x4035B1C VA: 0x4035B1C
	private void SetSubTabIgnoreRedPointBounds() { }

	// RVA: 0x4034F40 Offset: 0x4034F40 VA: 0x4034F40
	private void UpdateWeeklySubTabLockState() { }

	// RVA: 0x4036150 Offset: 0x4036150 VA: 0x4036150
	public void CanCelEpWeeklyGuideDelayCall() { }

	// RVA: 0x40353A4 Offset: 0x40353A4 VA: 0x40353A4
	private void SetWeeklyTabUnlockGuide(EEPTaskTab tab) { }

	// RVA: 0x40363F8 Offset: 0x40363F8 VA: 0x40363F8
	public void ShowTaskGuide2() { }

	// RVA: 0x40367D0 Offset: 0x40367D0 VA: 0x40367D0
	private void OnUpdateEPTabRedDot() { }

	// RVA: 0x4036830 Offset: 0x4036830 VA: 0x4036830
	private void OnEPRefreshTask() { }

	// RVA: 0x4036914 Offset: 0x4036914 VA: 0x4036914 Slot: 119
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4036A8C Offset: 0x4036A8C VA: 0x4036A8C Slot: 120
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4031530 Offset: 0x4031530 VA: 0x4031530
	public void SetBgBySelectLadderRankTask(bool showTips = false) { }

	// RVA: 0x4036B90 Offset: 0x4036B90 VA: 0x4036B90
	public void SetBgEffectBySelectCSPeak() { }

	// RVA: 0x40314CC Offset: 0x40314CC VA: 0x40314CC
	public void HideBgEffect() { }

	// RVA: 0x4036B18 Offset: 0x4036B18 VA: 0x4036B18
	private void SetLadderRankTaskSubTab() { }

	// RVA: 0x4036C78 Offset: 0x4036C78 VA: 0x4036C78 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x40370D0 Offset: 0x40370D0 VA: 0x40370D0 Slot: 108
	protected override bool DelayPreview() { }

	// RVA: 0x4037130 Offset: 0x4037130 VA: 0x4037130 Slot: 109
	protected override float DelayPreviewTime() { }

	// RVA: 0x4035D30 Offset: 0x4035D30 VA: 0x4035D30
	public void ShowChallengeMaxRewardView(bool isShow, bool isFP = false, bool showDesc = true, BaseItemInfo dailyFPInfo) { }

	// RVA: 0x402F724 Offset: 0x402F724 VA: 0x402F724
	private FrontendPreviewType GetPreviewType(EEPTaskTab tabType, bool isFreePass) { }

	// RVA: 0x40371D8 Offset: 0x40371D8 VA: 0x40371D8
	public void ChangePreviewType(EEPTaskTab tabType, bool isFreePass) { }

	// RVA: 0x4035FE8 Offset: 0x4035FE8 VA: 0x4035FE8
	public void HideWPProgressBarAndProperty() { }

	// RVA: 0x4037318 Offset: 0x4037318 VA: 0x4037318
	public void ShowWPProgressBarAndProperty() { }

	// RVA: 0x4037480 Offset: 0x4037480 VA: 0x4037480
	private void HandleDebugConsoleKeyCode() { }

	// RVA: 0x4035C94 Offset: 0x4035C94 VA: 0x4035C94
	public void OnEPTaskTabSelect(EEPTaskTab tab) { }

	// RVA: 0x4037544 Offset: 0x4037544 VA: 0x4037544
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4037778 Offset: 0x4037778 VA: 0x4037778
	private void <SelectLadderRankTab>b__76_0() { }

	[CompilerGenerated]
	// RVA: 0x4037780 Offset: 0x4037780 VA: 0x4037780
	private void <CreateWinPassTab>b__86_0() { }

	[CompilerGenerated]
	// RVA: 0x403778C Offset: 0x403778C VA: 0x403778C
	private void <CreateWinPassTab>b__86_1() { }

	[CompilerGenerated]
	// RVA: 0x4037798 Offset: 0x4037798 VA: 0x4037798
	private void <CreateRankRewardTab>b__87_0() { }

	[CompilerGenerated]
	// RVA: 0x40377A4 Offset: 0x40377A4 VA: 0x40377A4
	private void <CreateRankRewardTab>b__87_1() { }

	[CompilerGenerated]
	// RVA: 0x40377B0 Offset: 0x40377B0 VA: 0x40377B0
	private void <CreateRankRewardTab>b__87_2() { }

	[CompilerGenerated]
	// RVA: 0x40377BC Offset: 0x40377BC VA: 0x40377BC
	private void <CreateRankRewardTab>b__87_3() { }

	[CompilerGenerated]
	// RVA: 0x40377C8 Offset: 0x40377C8 VA: 0x40377C8
	private void <SetWeeklyTabUnlockGuide>b__101_0() { }

	[CompilerGenerated]
	// RVA: 0x4037880 Offset: 0x4037880 VA: 0x4037880
	private void <HideWPProgressBarAndProperty>b__117_0(object[] _) { }

	[CompilerGenerated]
	// RVA: 0x40378AC Offset: 0x40378AC VA: 0x40378AC
	private void <HideWPProgressBarAndProperty>b__117_1(object[] _) { }

	[CompilerGenerated]
	// RVA: 0x40378D8 Offset: 0x40378D8 VA: 0x40378D8
	private void <ShowWPProgressBarAndProperty>b__118_0(object[] _) { }

	[CompilerGenerated]
	// RVA: 0x4037904 Offset: 0x4037904 VA: 0x4037904
	private void <ShowWPProgressBarAndProperty>b__118_1(object[] _) { }

	// RVA: 0x4037930 Offset: 0x4037930 VA: 0x4037930
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4037938 Offset: 0x4037938 VA: 0x4037938
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x4037940 Offset: 0x4037940 VA: 0x4037940
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }

	// RVA: 0x4037948 Offset: 0x4037948 VA: 0x4037948
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }

	// RVA: 0x4037950 Offset: 0x4037950 VA: 0x4037950
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x4037958 Offset: 0x4037958 VA: 0x4037958
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x4037960 Offset: 0x4037960 VA: 0x4037960
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x4037968 Offset: 0x4037968 VA: 0x4037968
	public bool <>iFixBaseProxy_DelayPreview() { }

	// RVA: 0x4037970 Offset: 0x4037970 VA: 0x4037970
	public float <>iFixBaseProxy_DelayPreviewTime() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TaskTab // TypeDefIndex: 23564
{

	// Fields
	public int value__; // 0x0
	public const UITaskController.TaskTab None = 0;
	public const UITaskController.TaskTab ElitePass = 1;
	public const UITaskController.TaskTab DailySignin = 2;
	public const UITaskController.TaskTab LadderRank = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TaskData // TypeDefIndex: 23565
{

	// Fields
	public UITaskController.TaskTab m_TaskTab; // 0x10
	public string m_Title; // 0x18
	public ETipsType m_RedDot; // 0x20
	public bool hasRedDot; // 0x24

	// Methods

	// RVA: 0x4037978 Offset: 0x4037978 VA: 0x4037978
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23566
{

	// Fields
	public static readonly UITaskController.<>c <>9; // 0x0
	public static Action <>9__59_0; // 0x8
	public static Predicate<UITaskController.TaskData> <>9__59_1; // 0x10

	// Methods

	// RVA: 0x4037980 Offset: 0x4037980 VA: 0x4037980
	private static void .cctor() { }

	// RVA: 0x40379E4 Offset: 0x40379E4 VA: 0x40379E4
	public void .ctor() { }

	// RVA: 0x40379EC Offset: 0x40379EC VA: 0x40379EC
	internal void <OnUIInit>b__59_0() { }

	// RVA: 0x4037AC0 Offset: 0x4037AC0 VA: 0x4037AC0
	internal bool <OnUIInit>b__59_1(UITaskController.TaskData e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass102_0 // TypeDefIndex: 23567
{

	// Fields
	public UITaskController <>4__this; // 0x10
	public UIStandardTabItemRemakeController itemCtrl; // 0x18

	// Methods

	// RVA: 0x4037AD8 Offset: 0x4037AD8 VA: 0x4037AD8
	public void .ctor() { }

	// RVA: 0x4037AE0 Offset: 0x4037AE0 VA: 0x4037AE0
	internal void <ShowTaskGuide2>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass67_0 // TypeDefIndex: 23568
{

	// Fields
	public UITaskController <>4__this; // 0x10
	public UITaskController.TaskData data; // 0x18

	// Methods

	// RVA: 0x4037B9C Offset: 0x4037B9C VA: 0x4037B9C
	public void .ctor() { }

	// RVA: 0x4037BA4 Offset: 0x4037BA4 VA: 0x4037BA4
	internal void <CreateTabs>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass68_0 // TypeDefIndex: 23569
{

	// Fields
	public UITaskController.TaskTab tab; // 0x10
	public UITaskController.TaskData data; // 0x18

	// Methods

	// RVA: 0x4037BD0 Offset: 0x4037BD0 VA: 0x4037BD0
	public void .ctor() { }

	// RVA: 0x4037BD8 Offset: 0x4037BD8 VA: 0x4037BD8
	internal bool <GotoTab>b__0(UITaskController.TaskData x) { }

	// RVA: 0x4037BFC Offset: 0x4037BFC VA: 0x4037BFC
	internal bool <GotoTab>b__1(StandardTopTabItemViewData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass85_0 // TypeDefIndex: 23570
{

	// Fields
	public StandardTabItemViewData mainTabData; // 0x10
	public UITaskController <>4__this; // 0x18

	// Methods

	// RVA: 0x4037C28 Offset: 0x4037C28 VA: 0x4037C28
	public void .ctor() { }

	// RVA: 0x4037C30 Offset: 0x4037C30 VA: 0x4037C30
	internal void <CreateEPTaskTab>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass85_1 // TypeDefIndex: 23571
{

	// Fields
	public StandardSubTabItemViewData subTabData; // 0x10
	public UITaskController.<>c__DisplayClass85_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x4037CC0 Offset: 0x4037CC0 VA: 0x4037CC0
	public void .ctor() { }

	// RVA: 0x4037CC8 Offset: 0x4037CC8 VA: 0x4037CC8
	internal void <CreateEPTaskTab>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass88_0 // TypeDefIndex: 23572
{

	// Fields
	public ELadderRankTaskSubTab requestedSubTab; // 0x10

	// Methods

	// RVA: 0x4037D60 Offset: 0x4037D60 VA: 0x4037D60
	public void .ctor() { }

	// RVA: 0x4037D68 Offset: 0x4037D68 VA: 0x4037D68
	internal bool <ResolveRankGoalsSubTab>b__0(StandardSubTabItemViewData x) { }

	// RVA: 0x4037DF8 Offset: 0x4037DF8 VA: 0x4037DF8
	internal bool <ResolveRankGoalsSubTab>b__1(StandardSubTabItemViewData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass93_0 // TypeDefIndex: 23573
{

	// Fields
	public ELadderRankTaskSubTab subTab; // 0x10

	// Methods

	// RVA: 0x4037E88 Offset: 0x4037E88 VA: 0x4037E88
	public void .ctor() { }

	// RVA: 0x4037E90 Offset: 0x4037E90 VA: 0x4037E90
	internal bool <SelectEPRankTab>b__0(StandardSubTabItemViewData x) { }

	// RVA: 0x4037F20 Offset: 0x4037F20 VA: 0x4037F20
	internal bool <SelectEPRankTab>b__1(StandardSubTabItemViewData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayReposEPTab>d__82 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23574
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UITaskController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4037FB0 Offset: 0x4037FB0 VA: 0x4037FB0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4037FDC Offset: 0x4037FDC VA: 0x4037FDC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4037FE0 Offset: 0x4037FE0 VA: 0x4037FE0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x40380F4 Offset: 0x40380F4 VA: 0x40380F4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x40380FC Offset: 0x40380FC VA: 0x40380FC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x403813C Offset: 0x403813C VA: 0x403813C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
