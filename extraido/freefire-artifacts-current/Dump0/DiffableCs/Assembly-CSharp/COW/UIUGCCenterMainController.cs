// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCCenterMainController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 18902
{

	// Fields
	public static readonly string Key_GuideUserTab_Lobby_Format; // 0x0
	public static readonly string Key_Guide_UGCCenter_FirstEnter; // 0x8
	[CompilerGenerated]
	private static bool <IsFirstEnterGuideSession>k__BackingField; // 0x10
	[CompilerGenerated]
	private static bool <IsAutoPopupSession>k__BackingField; // 0x11
	[CompilerGenerated]
	private static UIUGCCenterMainController.ETabIndex <CurrentSelectedTab>k__BackingField; // 0x14
	private AutoPopup m_AutoPopup; // 0x128
	private UIUGCCenterMainView m_View; // 0x130
	private UIModelSceneEdit m_ModelSceneEdit; // 0x138
	private UIModelUGCPremium m_UGCPremiumModel; // 0x140
	private UIUGCCenterRecommendController m_RecommendCtrl; // 0x148
	private UIUGCCenterRankController m_RankCtrl; // 0x150
	private UIUGCCenterExploreController m_ExploreCtrl; // 0x158
	private UIUGCMyWorksV2Controller m_MyWorksCtrl; // 0x160
	protected UIRoomCardListController m_RoomCardCtrl; // 0x168
	private UIUGCCenterMainController.ETabIndex m_SelectedTab; // 0x170
	private List<WorkShopCollaborationResources> m_CollaborateResList; // 0x178
	private UGCSimpleDownloadTask m_NecessaryResDownloadTask; // 0x180
	private uint m_HideVFXDelayCall; // 0x188
	private int m_NewVersionGuideStep; // 0x18C
	private uint m_GuideDelayCallId; // 0x190
	private UICommonGuideController m_GuideCtrl1; // 0x198
	private UICommonGuideController m_GuideCtrl2; // 0x1A0
	private UICommonGuideController m_GuideCtrl3; // 0x1A8
	private UICommonGuideController m_ViperGuideCtrl; // 0x1B0
	private UIHudUGCTutorialMaskController m_GuideMaskCtrl; // 0x1B8
	private bool m_PendingPopUpTask; // 0x1C0
	private bool m_PendingCollaborateActivityCheck; // 0x1C1
	private List<WorkShopCollaborationResources> m_PendingCollaborateResList; // 0x1C8

	// Properties
	public static bool IsFirstEnterGuideSession { get; set; }
	public static bool IsAutoPopupSession { get; set; }
	public static UIUGCCenterMainController.ETabIndex CurrentSelectedTab { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x293A280 Offset: 0x293A280 VA: 0x293A280
	public static bool get_IsFirstEnterGuideSession() { }

	[CompilerGenerated]
	// RVA: 0x293A2FC Offset: 0x293A2FC VA: 0x293A2FC
	private static void set_IsFirstEnterGuideSession(bool value) { }

	[CompilerGenerated]
	// RVA: 0x293A388 Offset: 0x293A388 VA: 0x293A388
	public static bool get_IsAutoPopupSession() { }

	[CompilerGenerated]
	// RVA: 0x293A404 Offset: 0x293A404 VA: 0x293A404
	private static void set_IsAutoPopupSession(bool value) { }

	[CompilerGenerated]
	// RVA: 0x293A490 Offset: 0x293A490 VA: 0x293A490
	public static UIUGCCenterMainController.ETabIndex get_CurrentSelectedTab() { }

	[CompilerGenerated]
	// RVA: 0x293A50C Offset: 0x293A50C VA: 0x293A50C
	private static void set_CurrentSelectedTab(UIUGCCenterMainController.ETabIndex value) { }

	// RVA: 0x293A598 Offset: 0x293A598 VA: 0x293A598
	public static ResourceID GetResourceID() { }

	// RVA: 0x293A64C Offset: 0x293A64C VA: 0x293A64C
	public static UINavigationUtil.UINavigationFrom GetTabTargetNavigationFrom(UIUGCCenterMainController.ETabIndex tabIndex) { }

	// RVA: 0x293A6CC Offset: 0x293A6CC VA: 0x293A6CC
	private void Update() { }

	// RVA: 0x293A884 Offset: 0x293A884 VA: 0x293A884
	private void TryFinishAutoPopupSession() { }

	// RVA: 0x293ADF8 Offset: 0x293ADF8 VA: 0x293ADF8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x293C820 Offset: 0x293C820 VA: 0x293C820 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x293D608 Offset: 0x293D608 VA: 0x293D608 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x293DE50 Offset: 0x293DE50 VA: 0x293DE50 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x293DF50 Offset: 0x293DF50 VA: 0x293DF50 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x293E114 Offset: 0x293E114 VA: 0x293E114 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x293D180 Offset: 0x293D180 VA: 0x293D180
	private void InitUGCCratorLv() { }

	// RVA: 0x293E1B4 Offset: 0x293E1B4 VA: 0x293E1B4
	private void TryOpenCratorLevelUpPopupIfNeeded() { }

	// RVA: 0x293E560 Offset: 0x293E560 VA: 0x293E560
	private void OnCreatorLevelBtnClick() { }

	// RVA: 0x293E7E8 Offset: 0x293E7E8 VA: 0x293E7E8 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x29402C8 Offset: 0x29402C8 VA: 0x29402C8 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x29400E0 Offset: 0x29400E0 VA: 0x29400E0
	private void TryRestoreUGCUserCenterWhenOpen(UINavigationData navigationData, bool restore) { }

	// RVA: 0x293BDD0 Offset: 0x293BDD0 VA: 0x293BDD0
	private void InitTabs() { }

	// RVA: 0x293FB78 Offset: 0x293FB78 VA: 0x293FB78
	private bool SelectTab(UIUGCCenterMainController.ETabIndex tabIndex) { }

	// RVA: 0x2940364 Offset: 0x2940364 VA: 0x2940364
	private UINavigationUtil.UINavigationFrom GetCurrentTabNavigationFrom() { }

	// RVA: 0x29406C4 Offset: 0x29406C4 VA: 0x29406C4
	private void OnSelectTab(UIToggleButton button) { }

	// RVA: 0x2940D98 Offset: 0x2940D98 VA: 0x2940D98
	private void ShowTab(UIUGCCenterMainController.ETabIndex index) { }

	// RVA: 0x294106C Offset: 0x294106C VA: 0x294106C
	private void ShowEditorTab() { }

	// RVA: 0x29411D8 Offset: 0x29411D8 VA: 0x29411D8
	private void SwitchEntrance(UIUGCCenterMainController.ETabIndex index) { }

	// RVA: 0x293F2B0 Offset: 0x293F2B0 VA: 0x293F2B0
	public static bool CanOpenEditorTab(bool showTips = true, UIUGCCenterMainController.ETabIndex tabType = 999) { }

	// RVA: 0x294046C Offset: 0x294046C VA: 0x294046C
	private bool CanClickEditorTab() { }

	// RVA: 0x2940514 Offset: 0x2940514 VA: 0x2940514
	private bool CanClickNonEditorTab() { }

	// RVA: 0x293E46C Offset: 0x293E46C VA: 0x293E46C
	public bool IsShowEditor() { }

	// RVA: 0x29412C4 Offset: 0x29412C4 VA: 0x29412C4
	public void SelectEditorTab() { }

	// RVA: 0x2941320 Offset: 0x2941320 VA: 0x2941320
	private void OnShowRecommendView() { }

	// RVA: 0x293BEAC Offset: 0x293BEAC VA: 0x293BEAC
	private void InitEntranceButtons() { }

	// RVA: 0x2941394 Offset: 0x2941394 VA: 0x2941394
	private void OnSearchBtnClick() { }

	// RVA: 0x29414C0 Offset: 0x29414C0 VA: 0x29414C0
	private void OnEventBtnClick() { }

	// RVA: 0x29416FC Offset: 0x29416FC VA: 0x29416FC
	private void OnMissionBtnClick() { }

	// RVA: 0x29418A4 Offset: 0x29418A4 VA: 0x29418A4
	private void OnUserBtnClick() { }

	// RVA: 0x2941980 Offset: 0x2941980 VA: 0x2941980
	private void OnUpdatePersonServer() { }

	// RVA: 0x293D070 Offset: 0x293D070 VA: 0x293D070
	private void RefreshUserCenterRedPoint() { }

	// RVA: 0x29419E0 Offset: 0x29419E0 VA: 0x29419E0
	private void OnCreatorCenterBtnClick() { }

	// RVA: 0x2941AE8 Offset: 0x2941AE8 VA: 0x2941AE8
	private void OnRoomBtnClick() { }

	// RVA: 0x2941DEC Offset: 0x2941DEC VA: 0x2941DEC
	private void OnUpdateBtnClick() { }

	// RVA: 0x293C4B4 Offset: 0x293C4B4 VA: 0x293C4B4
	private void RefreshMissionBtn() { }

	// RVA: 0x2941F04 Offset: 0x2941F04 VA: 0x2941F04
	private void OnUnActiveSceneEditBtnClick() { }

	// RVA: 0x293C5B8 Offset: 0x293C5B8 VA: 0x293C5B8
	private void UpdateSceneEditInfo() { }

	// RVA: 0x293BB68 Offset: 0x293BB68 VA: 0x293BB68
	private void RefreshRoomCard() { }

	// RVA: 0x2941FEC Offset: 0x2941FEC VA: 0x2941FEC
	private void ShowGetFreeRoomCardMsgBox(uint reward_creator_times, uint remain_reward_count) { }

	// RVA: 0x2942584 Offset: 0x2942584 VA: 0x2942584
	private void ShowAuthorFreeVFX() { }

	// RVA: 0x293CFB4 Offset: 0x293CFB4 VA: 0x293CFB4
	private void ScheduleCollobrateActivityCheck() { }

	// RVA: 0x293AA04 Offset: 0x293AA04 VA: 0x293AA04
	private void TryCheckCollobrateActivity() { }

	// RVA: 0x2942928 Offset: 0x2942928 VA: 0x2942928
	private void CheckCollobrateActivity() { }

	// RVA: 0x2942EE0 Offset: 0x2942EE0 VA: 0x2942EE0
	private void OnGetActivityAwardFinished(uint id) { }

	// RVA: 0x293AA8C Offset: 0x293AA8C VA: 0x293AA8C
	private void TryShowCollaborateRewardWnd() { }

	// RVA: 0x2942774 Offset: 0x2942774 VA: 0x2942774
	private bool CanPopupCollaborateReward() { }

	// RVA: 0x2942FE4 Offset: 0x2942FE4 VA: 0x2942FE4
	private bool IsInNewVersionGuide() { }

	// RVA: 0x293CEE4 Offset: 0x293CEE4 VA: 0x293CEE4
	private void CheckGuides() { }

	// RVA: 0x293CB70 Offset: 0x293CB70 VA: 0x293CB70
	private void CheckFirstEnterGuide() { }

	// RVA: 0x294351C Offset: 0x294351C VA: 0x294351C
	private void ShowNewVersionGuideEffect() { }

	// RVA: 0x2943664 Offset: 0x2943664 VA: 0x2943664
	private void OnNewVersionGuideEffectClick() { }

	// RVA: 0x29436F4 Offset: 0x29436F4 VA: 0x29436F4
	private void ShowNewVersionGuide1() { }

	// RVA: 0x29437EC Offset: 0x29437EC VA: 0x29437EC
	private void OnNewVersionGuide1Click() { }

	// RVA: 0x294387C Offset: 0x294387C VA: 0x294387C
	private void ShowNewVersionGuide2() { }

	// RVA: 0x294397C Offset: 0x294397C VA: 0x294397C
	private void ShowGuideSubStep1() { }

	// RVA: 0x29440F0 Offset: 0x29440F0 VA: 0x29440F0
	private void ShowGuideSubStep2() { }

	// RVA: 0x2944494 Offset: 0x2944494 VA: 0x2944494
	private void ShowGuideSubStep3() { }

	// RVA: 0x29447C4 Offset: 0x29447C4 VA: 0x29447C4
	private void OnNewVersionGuide2Click() { }

	// RVA: 0x294483C Offset: 0x294483C VA: 0x294483C
	private void AdvanceGuideSubStep() { }

	// RVA: 0x2943DF0 Offset: 0x2943DF0 VA: 0x2943DF0
	private void SetGuideTargetFromBounds(UIWidget guideTarget, Transform sourceTransform) { }

	// RVA: 0x29448EC Offset: 0x29448EC VA: 0x29448EC
	private void CloseAllNewVersionGuides() { }

	// RVA: 0x293E058 Offset: 0x293E058 VA: 0x293E058
	private void CancelGuideDelayCall() { }

	// RVA: 0x29431BC Offset: 0x29431BC VA: 0x29431BC
	private void CheckFirstViperGuide(Action onComplete) { }

	// RVA: 0x2944C78 Offset: 0x2944C78 VA: 0x2944C78
	private void ShowGuideUGCPremiumCard() { }

	// RVA: 0x2944EEC Offset: 0x2944EEC VA: 0x2944EEC
	private void OnUGCPremiumRewardWndClosed(int data) { }

	// RVA: 0x294503C Offset: 0x294503C VA: 0x294503C
	private void OnUGCPlayerPremiumChanged(int data) { }

	// RVA: 0x293CCCC Offset: 0x293CCCC VA: 0x293CCCC
	private void DoAddPopUpTask() { }

	// RVA: 0x29450D4 Offset: 0x29450D4 VA: 0x29450D4
	private void OnPlayPreferenceClosedForPopUp() { }

	// RVA: 0x2945150 Offset: 0x2945150 VA: 0x2945150 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2945B58 Offset: 0x2945B58 VA: 0x2945B58 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2945CD8 Offset: 0x2945CD8 VA: 0x2945CD8
	private void OnUGCMapPickWndConfirm() { }

	// RVA: 0x2946078 Offset: 0x2946078 VA: 0x2946078
	private void RefreshOptionalResDownload() { }

	// RVA: 0x293C324 Offset: 0x293C324 VA: 0x293C324
	private bool RefreshOptionalMapResDownloader() { }

	// RVA: 0x29460D8 Offset: 0x29460D8 VA: 0x29460D8
	public void .ctor() { }

	// RVA: 0x29461D0 Offset: 0x29461D0 VA: 0x29461D0
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x2946274 Offset: 0x2946274 VA: 0x2946274
	private void <OnSelectTab>b__57_0() { }

	[CompilerGenerated]
	// RVA: 0x29462A0 Offset: 0x29462A0 VA: 0x29462A0
	private void <OnSelectTab>b__57_1() { }

	[CompilerGenerated]
	// RVA: 0x29462CC Offset: 0x29462CC VA: 0x29462CC
	private void <ShowAuthorFreeVFX>b__82_0() { }

	[CompilerGenerated]
	// RVA: 0x294630C Offset: 0x294630C VA: 0x294630C
	private void <CheckGuides>b__90_0() { }

	[CompilerGenerated]
	// RVA: 0x2946428 Offset: 0x2946428 VA: 0x2946428
	private void <CloseAllNewVersionGuides>b__103_0() { }

	// RVA: 0x2946560 Offset: 0x2946560 VA: 0x2946560
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2946568 Offset: 0x2946568 VA: 0x2946568
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2946570 Offset: 0x2946570 VA: 0x2946570
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2946578 Offset: 0x2946578 VA: 0x2946578
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x2946580 Offset: 0x2946580 VA: 0x2946580
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2946588 Offset: 0x2946588 VA: 0x2946588
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2946590 Offset: 0x2946590 VA: 0x2946590
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x2946598 Offset: 0x2946598 VA: 0x2946598
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ETabIndex // TypeDefIndex: 18899
{

	// Fields
	public int value__; // 0x0
	public const UIUGCCenterMainController.ETabIndex Recommend = 0;
	public const UIUGCCenterMainController.ETabIndex Rank = 1;
	public const UIUGCCenterMainController.ETabIndex Explore = 2;
	public const UIUGCCenterMainController.ETabIndex Activity = 3;
	public const UIUGCCenterMainController.ETabIndex Editor = 99;
	public const UIUGCCenterMainController.ETabIndex None = 999;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18900
{

	// Fields
	public static readonly UIUGCCenterMainController.<>c <>9; // 0x0
	public static Action <>9__42_0; // 0x8
	public static Action <>9__61_0; // 0x10

	// Methods

	// RVA: 0x29465A0 Offset: 0x29465A0 VA: 0x29465A0
	private static void .cctor() { }

	// RVA: 0x2946604 Offset: 0x2946604 VA: 0x2946604
	public void .ctor() { }

	// RVA: 0x294660C Offset: 0x294660C VA: 0x294660C
	internal void <OnUIInit>b__42_0() { }

	// RVA: 0x29466F8 Offset: 0x29466F8 VA: 0x29466F8
	internal void <CanOpenEditorTab>b__61_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass105_0 // TypeDefIndex: 18901
{

	// Fields
	public UIUGCCenterMainController <>4__this; // 0x10
	public int value; // 0x18
	public Action onComplete; // 0x20

	// Methods

	// RVA: 0x2944C70 Offset: 0x2944C70 VA: 0x2944C70
	public void .ctor() { }

	// RVA: 0x294675C Offset: 0x294675C VA: 0x294675C
	internal void <CheckFirstViperGuide>b__0() { }
}
