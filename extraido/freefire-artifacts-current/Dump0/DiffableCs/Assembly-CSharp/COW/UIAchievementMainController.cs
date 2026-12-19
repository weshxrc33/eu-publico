// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIAchievementMainController : UINavigationController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 14732
{

	// Fields
	private UIAchievementMainView m_View; // 0x128
	private UIAchievementDetailController m_DetailCtrl; // 0x130
	private UIPopMenuSmallControler m_StatePopMenuCtrl; // 0x138
	private UIPopMenuSmallControler m_SeasonYearStatePopMenuCtrl; // 0x140
	private UIPopMenuSmallControler m_BigEventPopMenuCtrl; // 0x148
	private UIModelAchievement m_Model; // 0x150
	private bool m_IsShowDetail; // 0x158
	private UIModelAchievement.EAchievementState m_CurState; // 0x15C
	private UIModelAchievement.EAchievementState m_CurEventState; // 0x160
	private EAchievement.Type m_CurType; // 0x164
	private UIModelAchievement.EAchievementSeasonYearState m_CurSeasonYearState; // 0x168
	private uint m_CurSeasonYear; // 0x16C
	private uint m_CurAchievementId; // 0x170
	private uint m_CurCategoryId; // 0x174
	private uint m_CurBigEventSubTypeId; // 0x178
	private const string TENTH_BG_IN_ANIM_NAME = "UIFX_Tenth_UIAchievementMain_In";
	private bool m_TenthBgInAnimPlayed; // 0x17C
	private readonly Dictionary<uint, string> m_AchievementStateKeyDict; // 0x180
	public static readonly Dictionary<uint, string> AchievementTypeKeyDict; // 0x0
	public const uint SHARE_NUM = 8;
	private const int SEASON_YEAR_TAB_BG_WIDTH_BOTH = 396;
	private const int SEASON_YEAR_TAB_BG_WIDTH_SINGLE = 198;
	private const int SEASON_YEAR_STATE_MENU_NORMAL_X_POSITION = 130;
	private const uint EASTER_EGG_PAGE_ID = 2701;
	private GameObject m_CupEffect; // 0x188
	private Coroutine m_ItemsAnimCor; // 0x190
	private List<uint> m_SortedIds; // 0x198
	private bool m_IsInfoUpdated; // 0x1A0
	private UIAchievementMainAchievementNumController m_AchievementNumCtrl; // 0x1A8
	private UIAchievementMainBigEventShareWndController m_AchievementBigEventShareCtrl; // 0x1B0
	private bool m_SeasonYearListInited; // 0x1B8
	private bool m_EasterEggSlotsInited; // 0x1B9
	private List<UIAchievementMainItemController> m_EasterEggItemCtrls; // 0x1C0
	private List<uint> m_EasterEggIds; // 0x1C8
	private UIStandardItemMiniController m_EasterEggRewardItemCtrl; // 0x1D0
	private bool m_BigEventTabInit; // 0x1D8
	private bool m_BigEventCheckBoxInit; // 0x1D9
	private bool m_IsBigEventCompletedChecked; // 0x1DA
	private uint m_CompletedNum; // 0x1DC
	private Vector2 m_ShareOffset; // 0x1E0
	private UIAchievementMainController.ESeasonYearSubPage m_SeasonYearSubPage; // 0x1E8

	// Properties
	public bool IsShowDetail { get; }
	public EAchievement.Type CurType { get; }

	// Methods

	// RVA: 0x16EE604 Offset: 0x16EE604 VA: 0x16EE604
	public bool get_IsShowDetail() { }

	// RVA: 0x16EE65C Offset: 0x16EE65C VA: 0x16EE65C
	public EAchievement.Type get_CurType() { }

	// RVA: 0x16EE6B4 Offset: 0x16EE6B4 VA: 0x16EE6B4
	public static ResourceID GetResourceID() { }

	// RVA: 0x16EE758 Offset: 0x16EE758 VA: 0x16EE758 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x16EF8F8 Offset: 0x16EF8F8 VA: 0x16EF8F8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x16EF404 Offset: 0x16EF404 VA: 0x16EF404
	private void InitTab() { }

	// RVA: 0x16EFD84 Offset: 0x16EFD84 VA: 0x16EFD84
	private void InitSeasonYearListTab() { }

	// RVA: 0x16EF9E4 Offset: 0x16EF9E4 VA: 0x16EF9E4
	private void InitBigEventTab() { }

	// RVA: 0x16F09C8 Offset: 0x16F09C8 VA: 0x16F09C8 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x16F10FC Offset: 0x16F10FC VA: 0x16F10FC Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x16F1340 Offset: 0x16F1340 VA: 0x16F1340 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x16F14F8 Offset: 0x16F14F8 VA: 0x16F14F8 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x16F1564 Offset: 0x16F1564 VA: 0x16F1564
	private void GenerateStateMenuData() { }

	// RVA: 0x16F019C Offset: 0x16F019C VA: 0x16F019C
	private List<uint> GetSeasonYearDropdownIds() { }

	// RVA: 0x16F0454 Offset: 0x16F0454 VA: 0x16F0454
	private uint GetDefaultPastTabSeasonYear(List<uint> dropdownYears) { }

	// RVA: 0x16F19D0 Offset: 0x16F19D0 VA: 0x16F19D0
	private UIModelAchievement.EAchievementSeasonYearState GetListSeasonYearState() { }

	// RVA: 0x16F1A7C Offset: 0x16F1A7C VA: 0x16F1A7C
	private bool IsCurrentSeasonYearList() { }

	// RVA: 0x16F1BD8 Offset: 0x16F1BD8 VA: 0x16F1BD8
	private bool IsInSeasonLast90Days() { }

	// RVA: 0x16F1CEC Offset: 0x16F1CEC VA: 0x16F1CEC
	private void RefreshLabelTypeVisible() { }

	// RVA: 0x16F0F48 Offset: 0x16F0F48 VA: 0x16F0F48
	private void RefreshAchievementMainBg() { }

	// RVA: 0x16E5AD4 Offset: 0x16E5AD4 VA: 0x16E5AD4
	public void RefreshTenYearSeasonYearBgEffect(bool show) { }

	// RVA: 0x16F1E34 Offset: 0x16F1E34 VA: 0x16F1E34
	private void GenerateSeasonYearMenuData() { }

	// RVA: 0x16F2244 Offset: 0x16F2244 VA: 0x16F2244
	private void GenerateBigEventMenuData() { }

	// RVA: 0x16F0578 Offset: 0x16F0578 VA: 0x16F0578
	private void SelectAchievementTypeAndState(EAchievement.Type type, UIModelAchievement.EAchievementState state, UIModelAchievement.EAchievementSeasonYearState seasonYearState, uint seasonYear, uint bigEventSubTypeId, UIModelAchievement.EAchievementState eventState) { }

	// RVA: 0x16F2BD0 Offset: 0x16F2BD0 VA: 0x16F2BD0 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x16F3290 Offset: 0x16F3290 VA: 0x16F3290 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x16F26B4 Offset: 0x16F26B4 VA: 0x16F26B4
	public void RefreshMainUI() { }

	// RVA: 0x16F49D0 Offset: 0x16F49D0 VA: 0x16F49D0
	private void PlayTenthBgInAnimOnce() { }

	// RVA: 0x16F4B40 Offset: 0x16F4B40 VA: 0x16F4B40
	private void StopTenthBgInAnim() { }

	// RVA: 0x16F34AC Offset: 0x16F34AC VA: 0x16F34AC
	private void RestoreCommonAchievementLayout() { }

	// RVA: 0x16F330C Offset: 0x16F330C VA: 0x16F330C
	private void InitAchievementMainView() { }

	// RVA: 0x16F35A8 Offset: 0x16F35A8 VA: 0x16F35A8
	private void RefreshAchievementInfo() { }

	// RVA: 0x16F43E8 Offset: 0x16F43E8 VA: 0x16F43E8
	private void RefreshBigEventAchievementInfo() { }

	// RVA: 0x16F36B0 Offset: 0x16F36B0 VA: 0x16F36B0
	private void RefreshAchievementContainer(bool isCommon) { }

	// RVA: 0x16F3740 Offset: 0x16F3740 VA: 0x16F3740
	private void RefreshAchievementEasyList() { }

	// RVA: 0x16F44F0 Offset: 0x16F44F0 VA: 0x16F44F0
	private void RefreshBigEventEasyList() { }

	// RVA: 0x16F396C Offset: 0x16F396C VA: 0x16F396C
	private void RefreshAchievementView() { }

	// RVA: 0x16F404C Offset: 0x16F404C VA: 0x16F404C
	private void RefreshSeasonYearListView() { }

	// RVA: 0x16F4910 Offset: 0x16F4910 VA: 0x16F4910
	private void RefreshBigEventView() { }

	// RVA: 0x16F51E0 Offset: 0x16F51E0 VA: 0x16F51E0
	private void RefreshBigEventCheckBox() { }

	// RVA: 0x16F52C4 Offset: 0x16F52C4 VA: 0x16F52C4
	private void RefreshCurType() { }

	// RVA: 0x16F2A28 Offset: 0x16F2A28 VA: 0x16F2A28
	private void RefreshAwardTips() { }

	// RVA: 0x16F57B4 Offset: 0x16F57B4 VA: 0x16F57B4
	private bool IsCommonAchievementBarVisible() { }

	// RVA: 0x16F2C38 Offset: 0x16F2C38 VA: 0x16F2C38
	private void SetScreenshotObjActive(bool isBefore) { }

	// RVA: 0x16F1B5C Offset: 0x16F1B5C VA: 0x16F1B5C
	private bool IsEasterEggSubPage() { }

	// RVA: 0x16F5898 Offset: 0x16F5898 VA: 0x16F5898
	private bool IsSeasonYearTimeContainerVisible() { }

	// RVA: 0x16F59D8 Offset: 0x16F59D8 VA: 0x16F59D8
	private bool IsSeasonYearGoToBtnVisible() { }

	// RVA: 0x16F5B3C Offset: 0x16F5B3C VA: 0x16F5B3C
	private List<uint> GetDetailSortedIds() { }

	// RVA: 0x16F0ADC Offset: 0x16F0ADC VA: 0x16F0ADC
	private void SetDetailObjActive() { }

	// RVA: 0x16F62E8 Offset: 0x16F62E8 VA: 0x16F62E8
	private List<AchievementEntryInfo> GetShareAchievementEntryInfos() { }

	// RVA: 0x16F65AC Offset: 0x16F65AC VA: 0x16F65AC
	private void ShowSelectedAchievementDetail() { }

	// RVA: 0x16F67CC Offset: 0x16F67CC VA: 0x16F67CC
	private void ShowSelectedCategoryDetail() { }

	// RVA: 0x16F6944 Offset: 0x16F6944 VA: 0x16F6944
	private void GetCanClaimRewardInfo() { }

	[IteratorStateMachine]
	// RVA: 0x16F4C3C Offset: 0x16F4C3C VA: 0x16F4C3C
	private IEnumerator PlayItemsAnim() { }

	// RVA: 0x16F5E00 Offset: 0x16F5E00 VA: 0x16F5E00
	private void SkipItemsAnim() { }

	// RVA: 0x16EF780 Offset: 0x16EF780 VA: 0x16EF780
	private void PreLoadShareCDN() { }

	// RVA: 0x16F6A90 Offset: 0x16F6A90 VA: 0x16F6A90 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x16F6B44 Offset: 0x16F6B44 VA: 0x16F6B44 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x16F70A8 Offset: 0x16F70A8 VA: 0x16F70A8
	private UIModelAchievement.EAchievementState GetAchievementStateForBigEvent() { }

	// RVA: 0x16F7100 Offset: 0x16F7100 VA: 0x16F7100
	public void OnShareHelpBtnClick(Vector2 pos) { }

	// RVA: 0x16F7218 Offset: 0x16F7218 VA: 0x16F7218 Slot: 79
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x16F7314 Offset: 0x16F7314 VA: 0x16F7314 Slot: 80
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x16F737C Offset: 0x16F737C VA: 0x16F737C
	private void OnTypeSelected(EAchievement.Type curType) { }

	// RVA: 0x16F75DC Offset: 0x16F75DC VA: 0x16F75DC
	private void OnStateSelect(object obj) { }

	// RVA: 0x16F7768 Offset: 0x16F7768 VA: 0x16F7768
	private void OnSeasonYearSelect(object obj) { }

	// RVA: 0x16F78E8 Offset: 0x16F78E8 VA: 0x16F78E8
	private void OnBigEventSelect(object obj) { }

	// RVA: 0x16F7A8C Offset: 0x16F7A8C VA: 0x16F7A8C
	private void OnBtnShareClick() { }

	// RVA: 0x16F81F4 Offset: 0x16F81F4 VA: 0x16F81F4
	private void OnBigEventShareReady() { }

	// RVA: 0x16F8348 Offset: 0x16F8348 VA: 0x16F8348
	private void OnBtnAwardClick() { }

	// RVA: 0x16F8458 Offset: 0x16F8458 VA: 0x16F8458
	private void OnAchievementMainItemClick(uint id) { }

	// RVA: 0x16F84BC Offset: 0x16F84BC VA: 0x16F84BC
	private void OnGoToBtnClick() { }

	// RVA: 0x16F86A8 Offset: 0x16F86A8 VA: 0x16F86A8
	private bool IsEasterEggPageOpen() { }

	// RVA: 0x16EF254 Offset: 0x16EF254 VA: 0x16EF254
	private void RefreshEasterEggToggleVisible() { }

	// RVA: 0x16F3CCC Offset: 0x16F3CCC VA: 0x16F3CCC
	private void ShowSeasonYearEasterEggView() { }

	// RVA: 0x16F8E7C Offset: 0x16F8E7C VA: 0x16F8E7C
	private Transform[] GetEasterEggSlotTransforms() { }

	// RVA: 0x16F8A8C Offset: 0x16F8A8C VA: 0x16F8A8C
	private void InitEasterEggSlots() { }

	// RVA: 0x16F88C0 Offset: 0x16F88C0 VA: 0x16F88C0
	private void RefreshEasterEggCountDown() { }

	// RVA: 0x16F6EE8 Offset: 0x16F6EE8 VA: 0x16F6EE8
	private void RefreshEasterEggProgress() { }

	// RVA: 0x16F91A8 Offset: 0x16F91A8 VA: 0x16F91A8
	private bool AreAllEasterEggAchievementsCompleted() { }

	// RVA: 0x16EF0E8 Offset: 0x16EF0E8 VA: 0x16EF0E8
	private void RefreshEasterEggClaimButton(bool show) { }

	// RVA: 0x16F5F04 Offset: 0x16F5F04 VA: 0x16F5F04
	private void RefreshEasterEggRewardItems() { }

	// RVA: 0x16F92B4 Offset: 0x16F92B4 VA: 0x16F92B4
	private void OnEasterEggRewardClick() { }

	// RVA: 0x16F876C Offset: 0x16F876C VA: 0x16F876C
	private void ShowSeasonYearRankListView() { }

	// RVA: 0x16F74DC Offset: 0x16F74DC VA: 0x16F74DC
	private void SyncSeasonYearSubPageFromToggle() { }

	// RVA: 0x16F4FBC Offset: 0x16F4FBC VA: 0x16F4FBC
	private void PlaceTimeContainer(GameObject anchor) { }

	// RVA: 0x16F93D0 Offset: 0x16F93D0 VA: 0x16F93D0
	private void OnSeasonYearTabToggleSelect(UIToggleButton button) { }

	// RVA: 0x16F9550 Offset: 0x16F9550 VA: 0x16F9550
	private void OnBigEventCompletedCheckBoxClick() { }

	// RVA: 0x16F4CE8 Offset: 0x16F4CE8 VA: 0x16F4CE8
	private void RefreshPopMenuCtrlVisible() { }

	// RVA: 0x16F964C Offset: 0x16F964C VA: 0x16F964C
	private void OnAllBtnClick() { }

	// RVA: 0x16F96A8 Offset: 0x16F96A8 VA: 0x16F96A8
	private void OnBattleBtnClick() { }

	// RVA: 0x16F9704 Offset: 0x16F9704 VA: 0x16F9704
	private void OnCollectionBtnClick() { }

	// RVA: 0x16F9760 Offset: 0x16F9760 VA: 0x16F9760
	private void OnCareerBtnClick() { }

	// RVA: 0x16EFD28 Offset: 0x16EFD28 VA: 0x16EFD28
	private void OnYearBtnClick() { }

	// RVA: 0x16F97BC Offset: 0x16F97BC VA: 0x16F97BC
	private void OnEventBtnClick() { }

	// RVA: 0x16F5350 Offset: 0x16F5350 VA: 0x16F5350
	private void RefreshTopButtonView(EAchievement.Type type) { }

	// RVA: 0x16F9818 Offset: 0x16F9818 VA: 0x16F9818
	public void .ctor() { }

	// RVA: 0x16F9ABC Offset: 0x16F9ABC VA: 0x16F9ABC
	private static void .cctor() { }

	// RVA: 0x16F9D00 Offset: 0x16F9D00 VA: 0x16F9D00
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x16F9D08 Offset: 0x16F9D08 VA: 0x16F9D08
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x16F9D10 Offset: 0x16F9D10 VA: 0x16F9D10
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }

	// RVA: 0x16F9D18 Offset: 0x16F9D18 VA: 0x16F9D18
	public void <>iFixBaseProxy_OnHelpButtonClick() { }

	// RVA: 0x16F9D20 Offset: 0x16F9D20 VA: 0x16F9D20
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x16F9D28 Offset: 0x16F9D28 VA: 0x16F9D28
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x16F9D30 Offset: 0x16F9D30 VA: 0x16F9D30
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x16F9D38 Offset: 0x16F9D38 VA: 0x16F9D38
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ESeasonYearSubPage // TypeDefIndex: 14729
{

	// Fields
	public int value__; // 0x0
	public const UIAchievementMainController.ESeasonYearSubPage RankYearList = 0;
	public const UIAchievementMainController.ESeasonYearSubPage EasterEgg = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14730
{

	// Fields
	public static readonly UIAchievementMainController.<>c <>9; // 0x0
	public static Comparison<uint> <>9__57_0; // 0x8

	// Methods

	// RVA: 0x16F9D40 Offset: 0x16F9D40 VA: 0x16F9D40
	private static void .cctor() { }

	// RVA: 0x16F9DA4 Offset: 0x16F9DA4 VA: 0x16F9DA4
	public void .ctor() { }

	// RVA: 0x16F9DAC Offset: 0x16F9DAC VA: 0x16F9DAC
	internal int <GetSeasonYearDropdownIds>b__57_0(uint a, uint b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayItemsAnim>d__97 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14731
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAchievementMainController <>4__this; // 0x20
	private WaitForSeconds <seconds>5__2; // 0x28
	private UIEasyListItemController[] <>7__wrap2; // 0x30
	private int <>7__wrap3; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x16F9DDC Offset: 0x16F9DDC VA: 0x16F9DDC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x16F9E08 Offset: 0x16F9E08 VA: 0x16F9E08 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x16F9E0C Offset: 0x16F9E0C VA: 0x16F9E0C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x16FA1A0 Offset: 0x16FA1A0 VA: 0x16FA1A0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x16FA1A8 Offset: 0x16FA1A8 VA: 0x16FA1A8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x16FA1E8 Offset: 0x16FA1E8 VA: 0x16FA1E8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
