// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITrainingCenterController : UINavigationController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 23619
{

	// Fields
	private const string TRAINING_CENTER_BG_FALLBACK_URL = "OB53/CSH/Background/0a9dc78597f3ca54c9f9580862627043.png";
	public const string CLICK_LOG_ENTER_TRAIN_MAPS_BTN = "Entrance/UILobbyV2SubSystem/TrainMapsBtn";
	public const string CLICK_LOG_ENTER_NEW_PLAYER_BTN = "Entrance/UINewPlayerV3/BtnNewBieTrain";
	public const string CLICK_LOG_ENTER_BANNER = "Entrance/UILobbyV2StartGame/TrainingIslandBanner";
	public const string CLICK_LOG_TAB = "TabClick";
	public const string CLICK_LOG_COURSE = "CourseClick";
	public const string CLICK_LOG_SMALL_THUNDER = "Download/SmallThunderClick";
	public const string CLICK_LOG_SMALL_THUNDER_CONFIRM = "Download/SmallThunderConfirmClick";
	public const string CLICK_LOG_SMALL_THUNDER_CANCEL = "Download/SmallThunderCancelClick";
	public const string CLICK_LOG_SMALL_THUNDER_CLOSE = "Download/SmallThunderCloseClick";
	private UITrainingCenterView m_View; // 0x128
	private List<UINewPlayerV3TrainingCenterTabController> m_TabCtrlList; // 0x130
	private List<StandardTabItemViewData> m_TabDataList; // 0x138
	private UIModelSceneEdit m_ModelSceneEdit; // 0x140
	private UIModelMapOpeningInfo m_ModelMapInfo; // 0x148
	private UIModelGroup m_ModelGroup; // 0x150
	private UIModelCustomRoom m_ModelCustomRoom; // 0x158
	private UIModelActivity m_ModelActivity; // 0x160
	private UITrainingCenterTuturiolController m_TuturiolController; // 0x168
	private UITrainingCenterController.TabType m_CurrentTab; // 0x170
	private List<UITrainingCenterController.TrainingCourseData> m_AllCourses; // 0x178
	private List<UITrainingCenterController.TrainingCourseData> m_FilteredCourses; // 0x180
	private int m_SelectedIndex; // 0x188
	private int m_GoposTargetId; // 0x18C
	private bool m_NeedCheckDismiss; // 0x190
	private string m_TabPageName; // 0x198
	private Dictionary<string, int> m_TabViewTimeCache; // 0x1A0
	private bool m_HasSetNaviBar; // 0x1A8

	// Methods

	// RVA: 0x405A9AC Offset: 0x405A9AC VA: 0x405A9AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x405AA60 Offset: 0x405AA60 VA: 0x405AA60
	public static bool CanShowTrainingCenter(bool checkLevelMaxLimit = true) { }

	// RVA: 0x405ABDC Offset: 0x405ABDC VA: 0x405ABDC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x405B440 Offset: 0x405B440 VA: 0x405B440 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x405BB20 Offset: 0x405BB20 VA: 0x405BB20 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x405BBA0 Offset: 0x405BBA0 VA: 0x405BBA0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x405C188 Offset: 0x405C188 VA: 0x405C188 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x405C2B8 Offset: 0x405C2B8 VA: 0x405C2B8
	private void SetNaviBar() { }

	// RVA: 0x405B308 Offset: 0x405B308 VA: 0x405B308
	private void UpdateCdnBG() { }

	// RVA: 0x405C520 Offset: 0x405C520 VA: 0x405C520 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x405C584 Offset: 0x405C584 VA: 0x405C584 Slot: 79
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x405C810 Offset: 0x405C810 VA: 0x405C810
	private bool IsTrainingCenterDescChanged(object[] param) { }

	// RVA: 0x405CD28 Offset: 0x405CD28 VA: 0x405CD28 Slot: 80
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x405C738 Offset: 0x405C738 VA: 0x405C738
	private void RefreshCompletionStates() { }

	// RVA: 0x405B4AC Offset: 0x405B4AC VA: 0x405B4AC
	private void CreateTabs() { }

	// RVA: 0x405CDE8 Offset: 0x405CDE8 VA: 0x405CDE8
	private void AddTabIfHasData(NewbieTrainingCenterTab config) { }

	// RVA: 0x405D298 Offset: 0x405D298 VA: 0x405D298
	private void SelectMainTabByIndex(int index) { }

	// RVA: 0x405D110 Offset: 0x405D110 VA: 0x405D110
	private void RepositionTabs() { }

	// RVA: 0x405D440 Offset: 0x405D440 VA: 0x405D440
	private void SelectDefault() { }

	// RVA: 0x405D7AC Offset: 0x405D7AC VA: 0x405D7AC
	private void OnTabSelected(UITrainingCenterController.TabType tabType) { }

	// RVA: 0x405DCF8 Offset: 0x405DCF8 VA: 0x405DCF8
	private void RefreshTabDescription() { }

	// RVA: 0x405E134 Offset: 0x405E134 VA: 0x405E134
	private string GetBottomDescription() { }

	// RVA: 0x405E1BC Offset: 0x405E1BC VA: 0x405E1BC
	private string GetSelectedMapDescription() { }

	// RVA: 0x405E2A4 Offset: 0x405E2A4 VA: 0x405E2A4
	private string GetCurrentTabDescription() { }

	// RVA: 0x405E3F4 Offset: 0x405E3F4 VA: 0x405E3F4
	private string GetMapDescription(UITrainingCenterController.TrainingCourseData courseData) { }

	// RVA: 0x405C920 Offset: 0x405C920 VA: 0x405C920
	private void LoadCourseData(List<NewbieTrainingCenterDesc> descs) { }

	// RVA: 0x405D228 Offset: 0x405D228 VA: 0x405D228
	private bool IsValidTabType(uint tabType) { }

	// RVA: 0x405E630 Offset: 0x405E630 VA: 0x405E630
	private string NormalizeWorkshopCode(string code) { }

	// RVA: 0x405E6A8 Offset: 0x405E6A8 VA: 0x405E6A8
	private int ParseDifficulty(string tag) { }

	// RVA: 0x405CC58 Offset: 0x405CC58 VA: 0x405CC58
	private void OnCourseDataReady() { }

	// RVA: 0x405C464 Offset: 0x405C464 VA: 0x405C464
	private void SelectInitialCourse() { }

	// RVA: 0x405E730 Offset: 0x405E730 VA: 0x405E730
	private void RequestAllSlotInfo() { }

	// RVA: 0x405CCC8 Offset: 0x405CCC8 VA: 0x405CCC8
	private void OnWaterfallSlotInfoChanged() { }

	// RVA: 0x405EC68 Offset: 0x405EC68 VA: 0x405EC68
	private void FillSlotInfoFromCacheAndRefresh() { }

	// RVA: 0x405DD78 Offset: 0x405DD78 VA: 0x405DD78
	private void RefreshList() { }

	// RVA: 0x405EA20 Offset: 0x405EA20 VA: 0x405EA20
	private void ScrollToCourse(int courseId) { }

	// RVA: 0x405D634 Offset: 0x405D634 VA: 0x405D634
	private void SelectCourseByIndex(int index) { }

	// RVA: 0x405EF40 Offset: 0x405EF40 VA: 0x405EF40
	public void OnCourseSelected(int index) { }

	// RVA: 0x405F164 Offset: 0x405F164 VA: 0x405F164 Slot: 77
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x405F244 Offset: 0x405F244 VA: 0x405F244 Slot: 78
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x405EFB4 Offset: 0x405EFB4 VA: 0x405EFB4
	private void UpdateBtnPlayState() { }

	// RVA: 0x405F2B4 Offset: 0x405F2B4 VA: 0x405F2B4
	private bool IsSelectedMapDownloaded() { }

	// RVA: 0x405F404 Offset: 0x405F404 VA: 0x405F404
	private void OnBtnPlayClick() { }

	// RVA: 0x405F88C Offset: 0x405F88C VA: 0x405F88C
	private void StartMapDownload() { }

	// RVA: 0x405F9A8 Offset: 0x405F9A8 VA: 0x405F9A8
	public void OnDownloadStateChanged() { }

	// RVA: 0x405F550 Offset: 0x405F550 VA: 0x405F550
	private void EnterTrainingCourse(UITrainingCenterController.TrainingCourseData courseData) { }

	// RVA: 0x405FA10 Offset: 0x405FA10 VA: 0x405FA10
	private void DoEnterTrainingCourse(UITrainingCenterController.TrainingCourseData courseData, bool autoLeaveGroup = false) { }

	// RVA: 0x40600DC Offset: 0x40600DC VA: 0x40600DC
	private int GetCompletedCourseCount(UITrainingCenterController.TabType tabType) { }

	// RVA: 0x40601EC Offset: 0x40601EC VA: 0x40601EC
	private bool IsCourseCompleted(UITrainingCenterController.TrainingCourseData courseData) { }

	// RVA: 0x4060290 Offset: 0x4060290 VA: 0x4060290
	private void OnGroupDismissNtf(GroupDismissNtfContext ctx) { }

	// RVA: 0x4060390 Offset: 0x4060390 VA: 0x4060390
	private void OnBtnGotoTrainingLandClick() { }

	// RVA: 0x405DACC Offset: 0x405DACC VA: 0x405DACC
	private void SwitchTabViewTime(UITrainingCenterController.TabType nextTab) { }

	// RVA: 0x405BC54 Offset: 0x405BC54 VA: 0x405BC54
	private void FlushCurrentTabViewTime() { }

	// RVA: 0x405BE0C Offset: 0x405BE0C VA: 0x405BE0C
	private void FlushAllTabViewTime() { }

	// RVA: 0x40608E4 Offset: 0x40608E4 VA: 0x40608E4
	private string GetTrainingCenterPageName(UITrainingCenterController.TabType tabType) { }

	// RVA: 0x40609F8 Offset: 0x40609F8 VA: 0x40609F8
	public void .ctor() { }

	// RVA: 0x4060C04 Offset: 0x4060C04 VA: 0x4060C04
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4060C0C Offset: 0x4060C0C VA: 0x4060C0C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x4060C14 Offset: 0x4060C14 VA: 0x4060C14
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x4060C1C Offset: 0x4060C1C VA: 0x4060C1C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x4060C24 Offset: 0x4060C24 VA: 0x4060C24
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x4060C2C Offset: 0x4060C2C VA: 0x4060C2C
	public void <>iFixBaseProxy_OnNavigationClosed() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TabType // TypeDefIndex: 23614
{

	// Fields
	public int value__; // 0x0
	public const UITrainingCenterController.TabType Technique = 1;
	public const UITrainingCenterController.TabType Skill = 2;
	public const UITrainingCenterController.TabType Prop = 3;
	public const UITrainingCenterController.TabType Wiki = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TrainingCourseData // TypeDefIndex: 23615
{

	// Fields
	public int Id; // 0x10
	public string ShareCode; // 0x18
	public UITrainingCenterController.TabType Tab; // 0x20
	public string TabDescLocKey; // 0x28
	public int Difficulty; // 0x30
	public double SortOrder; // 0x38
	public uint ActivityId; // 0x40
	public SceneEditSlotInfo SlotInfo; // 0x48
	public UGCSimpleDownloadTask DownloadTask; // 0x50

	// Methods

	// RVA: 0x405E6A0 Offset: 0x405E6A0 VA: 0x405E6A0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23616
{

	// Fields
	public static readonly UITrainingCenterController.<>c <>9; // 0x0
	public static Comparison<NewbieTrainingCenterTab> <>9__44_0; // 0x8
	public static Comparison<UITrainingCenterController.TrainingCourseData> <>9__64_0; // 0x10

	// Methods

	// RVA: 0x4060C34 Offset: 0x4060C34 VA: 0x4060C34
	private static void .cctor() { }

	// RVA: 0x4060C98 Offset: 0x4060C98 VA: 0x4060C98
	public void .ctor() { }

	// RVA: 0x4060CA0 Offset: 0x4060CA0 VA: 0x4060CA0
	internal int <CreateTabs>b__44_0(NewbieTrainingCenterTab left, NewbieTrainingCenterTab right) { }

	// RVA: 0x4060CF0 Offset: 0x4060CF0 VA: 0x4060CF0
	internal int <RefreshList>b__64_0(UITrainingCenterController.TrainingCourseData a, UITrainingCenterController.TrainingCourseData b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass45_0 // TypeDefIndex: 23617
{

	// Fields
	public UITrainingCenterController.TabType tabType; // 0x10
	public UITrainingCenterController <>4__this; // 0x18

	// Methods

	// RVA: 0x405D220 Offset: 0x405D220 VA: 0x405D220
	public void .ctor() { }

	// RVA: 0x4060D18 Offset: 0x4060D18 VA: 0x4060D18
	internal bool <AddTabIfHasData>b__0(UITrainingCenterController.TrainingCourseData l) { }

	// RVA: 0x4060D3C Offset: 0x4060D3C VA: 0x4060D3C
	internal void <AddTabIfHasData>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass75_0 // TypeDefIndex: 23618
{

	// Fields
	public UITrainingCenterController.TrainingCourseData courseData; // 0x10
	public UITrainingCenterController <>4__this; // 0x18

	// Methods

	// RVA: 0x405FA08 Offset: 0x405FA08 VA: 0x405FA08
	public void .ctor() { }

	// RVA: 0x4060D5C Offset: 0x4060D5C VA: 0x4060D5C
	internal void <EnterTrainingCourse>b__0(bool success) { }
}
