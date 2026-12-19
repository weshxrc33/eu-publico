// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWorkshopDetailController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 18968
{

	// Fields
	public const uint BanRoomTagID = 84;
	private UIWorkshopDetailView m_View; // 0xF0
	private UIModelSceneEdit m_Model; // 0xF8
	private UIModelOptionalDownload m_ModelDownload; // 0x100
	private UIModelGroup m_GroupModel; // 0x108
	private UIModelMapOpeningInfo m_MapModel; // 0x110
	private SceneEditSlotInfo m_Info; // 0x118
	private string m_Code; // 0x120
	private Vector3 m_FirstPos; // 0x128
	private Vector3 m_SecondPos; // 0x134
	private List<UIWorkshopModeTagController> m_Tags; // 0x140
	private List<UIWorkshopTagCommentController> m_Comments; // 0x148
	private bool m_CanBeSub; // 0x150
	private bool m_CanQuickJoin; // 0x151
	private bool m_UGCCommentOpen; // 0x152
	private UIUGCHotIndicatorController m_IndicatorController; // 0x158
	private UIUGCLikeIndicatorController m_LikeCtrl; // 0x160
	private UIWorkshopTipBubbleController m_ShareGuideCtrl; // 0x168
	private UIUGCCreatorLevelIconController m_CreatorLevelIconCtrl; // 0x170
	private float m_CountDownTime; // 0x178
	private EUGCScene m_Scene; // 0x17C
	private EUGCWndFrom m_WndFrom; // 0x180
	private UINewDownloadInfoController m_OptionalMapResDownloader; // 0x188
	private bool m_IsSmallSizeResAutoDownloadStarted; // 0x190
	private bool m_TurnOnTranslation; // 0x191
	private bool m_TranslationFailed; // 0x192
	private bool m_TranslationEventLogSent; // 0x193
	private string m_SurveyUrl; // 0x198
	private uint m_SurveyClickNum; // 0x1A0
	private UGCSimpleDownloadTask m_ResDownloadTask; // 0x1A8
	private EDownloadShowState m_PreState; // 0x1B0
	private bool m_ForbidCreateRoom; // 0x1B4
	private bool m_NeedOfflineModeUpdate; // 0x1B5
	private bool m_NeedCheckDismiss; // 0x1B6
	private EOpenWorkshopDetailFrom m_WorkshopDetailWndFrom; // 0x1B8
	private int m_WorkshopDetailWndTab; // 0x1BC
	private EditorConnectionMode m_EditorConnectionMode; // 0x1C0

	// Properties
	private bool ForbidCreateRoom { set; }
	public EOpenWorkshopDetailFrom WorkshopDetailWndFrom { get; set; }
	public int WorkshopDetailWndTab { get; set; }

	// Methods

	// RVA: 0x297ABA8 Offset: 0x297ABA8 VA: 0x297ABA8
	private void set_ForbidCreateRoom(bool value) { }

	// RVA: 0x297ACCC Offset: 0x297ACCC VA: 0x297ACCC
	public static ResourceID GetResourceID() { }

	// RVA: 0x297AD78 Offset: 0x297AD78 VA: 0x297AD78 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x297BC38 Offset: 0x297BC38 VA: 0x297BC38 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x297BCA4 Offset: 0x297BCA4 VA: 0x297BCA4
	public void DelayCallClose() { }

	[IDTag(1)]
	// RVA: 0x297BD08 Offset: 0x297BD08 VA: 0x297BD08
	private void OnGroupChangeNtf(GroupLeaveNtfContext ctx) { }

	[IDTag(0)]
	// RVA: 0x297BD70 Offset: 0x297BD70 VA: 0x297BD70
	private void OnGroupChangeNtf() { }

	// RVA: 0x297C2D8 Offset: 0x297C2D8 VA: 0x297C2D8
	private void OnGroupDismissNtf(GroupDismissNtfContext ctx) { }

	// RVA: 0x297CCB8 Offset: 0x297CCB8 VA: 0x297CCB8
	public void Update() { }

	// RVA: 0x297CE00 Offset: 0x297CE00 VA: 0x297CE00
	private bool CanUpdateCountDown() { }

	// RVA: 0x297CE84 Offset: 0x297CE84 VA: 0x297CE84
	private void UpdateCreateRoomBtn() { }

	// RVA: 0x297CEF8 Offset: 0x297CEF8 VA: 0x297CEF8
	private void UpdateQuickJoinBtn() { }

	// RVA: 0x297CFF0 Offset: 0x297CFF0 VA: 0x297CFF0
	private void UpdatePreviewAndMatchBtn() { }

	// RVA: 0x297D690 Offset: 0x297D690 VA: 0x297D690
	private void UpdateCommentUI() { }

	// RVA: 0x297D9D0 Offset: 0x297D9D0 VA: 0x297D9D0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x297DA68 Offset: 0x297DA68 VA: 0x297DA68 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x297DBA4 Offset: 0x297DBA4 VA: 0x297DBA4 Slot: 59
	public override int GlassDelay() { }

	[IDTag(1)]
	// RVA: 0x297DC04 Offset: 0x297DC04 VA: 0x297DC04
	public void SetUIDataBySceneEditSlotInfo(SceneEditSlotInfo info, EUGCScene scene, EUGCWndFrom wndFrom, EditorConnectionMode editorConnectionMode) { }

	// RVA: 0x297FF08 Offset: 0x297FF08 VA: 0x297FF08
	private void RefreshMapInfo() { }

	[IDTag(0)]
	// RVA: 0x29801D8 Offset: 0x29801D8 VA: 0x29801D8
	public void SetUIDataBySceneEditSlotInfo(SceneEditSlotInfo info, EUGCWndFrom wndFrom) { }

	// RVA: 0x2981408 Offset: 0x2981408 VA: 0x2981408
	private void ShowShareGuide() { }

	// RVA: 0x2981D18 Offset: 0x2981D18 VA: 0x2981D18
	private void SetShowRankButtonVisible(bool visible) { }

	// RVA: 0x2981EBC Offset: 0x2981EBC VA: 0x2981EBC
	private void OnSurveyBtnClick() { }

	// RVA: 0x2981FC4 Offset: 0x2981FC4 VA: 0x2981FC4
	private void PopCreateRoomWindow() { }

	// RVA: 0x29821B0 Offset: 0x29821B0 VA: 0x29821B0
	private void OnCopyWorkshopCodeClick() { }

	// RVA: 0x2982440 Offset: 0x2982440 VA: 0x2982440
	private void OnSubscribeClick() { }

	// RVA: 0x2982728 Offset: 0x2982728 VA: 0x2982728
	private void ShowConfirmWindow() { }

	// RVA: 0x29829E4 Offset: 0x29829E4 VA: 0x29829E4
	private void OnOkBtnClick() { }

	// RVA: 0x2982B14 Offset: 0x2982B14 VA: 0x2982B14
	private void OnCancelBtnClick() { }

	// RVA: 0x2982CAC Offset: 0x2982CAC VA: 0x2982CAC
	private void OnBtnShareClick() { }

	// RVA: 0x2983094 Offset: 0x2983094 VA: 0x2983094
	private void OnReportClick() { }

	// RVA: 0x2983318 Offset: 0x2983318 VA: 0x2983318
	private void OnQuickJoinClick() { }

	// RVA: 0x298395C Offset: 0x298395C VA: 0x298395C
	private void OnCreateRoomClick() { }

	// RVA: 0x2983CEC Offset: 0x2983CEC VA: 0x2983CEC
	public EOpenWorkshopDetailFrom get_WorkshopDetailWndFrom() { }

	// RVA: 0x2983D4C Offset: 0x2983D4C VA: 0x2983D4C
	public void set_WorkshopDetailWndFrom(EOpenWorkshopDetailFrom value) { }

	// RVA: 0x2983DB4 Offset: 0x2983DB4 VA: 0x2983DB4
	public int get_WorkshopDetailWndTab() { }

	// RVA: 0x2983E14 Offset: 0x2983E14 VA: 0x2983E14
	public void set_WorkshopDetailWndTab(int value) { }

	// RVA: 0x2983E7C Offset: 0x2983E7C VA: 0x2983E7C
	private void OnBtnPreviewClick() { }

	// RVA: 0x2984210 Offset: 0x2984210 VA: 0x2984210
	private void OnFullScreenClick() { }

	// RVA: 0x298441C Offset: 0x298441C VA: 0x298441C
	private void OnAuthorNameClick() { }

	// RVA: 0x29845D8 Offset: 0x29845D8 VA: 0x29845D8
	private void OpenAuthorProfile() { }

	// RVA: 0x2984870 Offset: 0x2984870 VA: 0x2984870
	private void OnAddCommentClick() { }

	// RVA: 0x2981C8C Offset: 0x2981C8C VA: 0x2981C8C
	private void SetTranslationState(bool enable) { }

	// RVA: 0x2984BA8 Offset: 0x2984BA8 VA: 0x2984BA8
	private void OnBtnTranslateClick() { }

	// RVA: 0x297C368 Offset: 0x297C368 VA: 0x297C368
	private void OnBtnSoloPlayClick(bool autoLeaveGroup = false) { }

	// RVA: 0x2982270 Offset: 0x2982270 VA: 0x2982270
	private void CopyToClipBoard(string code) { }

	// RVA: 0x2985154 Offset: 0x2985154 VA: 0x2985154
	private void UpdateSubscribeState() { }

	// RVA: 0x2985214 Offset: 0x2985214 VA: 0x2985214 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x29856B0 Offset: 0x29856B0 VA: 0x29856B0
	private void RefreshBottomIcon() { }

	// RVA: 0x2985838 Offset: 0x2985838 VA: 0x2985838 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x29855C4 Offset: 0x29855C4 VA: 0x29855C4
	private void RefreshQuickJoinState() { }

	// RVA: 0x29858F8 Offset: 0x29858F8 VA: 0x29858F8
	public void OnBtnSelectMapClick() { }

	// RVA: 0x298155C Offset: 0x298155C VA: 0x298155C
	private bool RefreshOptionalMapResDownloader(bool showDownloadPop = false) { }

	// RVA: 0x2986104 Offset: 0x2986104 VA: 0x2986104
	public bool CheckResourceInfoStateReady(EUGCMapResourceInfoState resInfoState) { }

	// RVA: 0x297C054 Offset: 0x297C054 VA: 0x297C054
	private void RefreshBtns() { }

	// RVA: 0x29866B4 Offset: 0x29866B4 VA: 0x29866B4
	private void ShowDownload() { }

	// RVA: 0x2986860 Offset: 0x2986860 VA: 0x2986860
	private void HideDownload() { }

	// RVA: 0x29862FC Offset: 0x29862FC VA: 0x29862FC
	private void OnUGCResDownloaderClick() { }

	// RVA: 0x2986C04 Offset: 0x2986C04 VA: 0x2986C04
	private void OnMaskClick() { }

	// RVA: 0x2986EDC Offset: 0x2986EDC VA: 0x2986EDC
	private void OnMaskBtnClick() { }

	// RVA: 0x2987088 Offset: 0x2987088 VA: 0x2987088
	private void OnCrownBtnClick() { }

	// RVA: 0x29872B4 Offset: 0x29872B4 VA: 0x29872B4
	private void OnBtnCloseClick() { }

	// RVA: 0x2986D58 Offset: 0x2986D58 VA: 0x2986D58
	private bool ShouldNavigateToUGCCenterFromClipboard() { }

	// RVA: 0x2987408 Offset: 0x2987408 VA: 0x2987408
	private void OnShowLeaderboardBtnClick() { }

	// RVA: 0x29878E8 Offset: 0x29878E8 VA: 0x29878E8
	public bool OpenLeaderboard(int index) { }

	// RVA: 0x2987BFC Offset: 0x2987BFC VA: 0x2987BFC
	private bool NeedSkipTag(string tagKey) { }

	// RVA: 0x2980C60 Offset: 0x2980C60 VA: 0x2980C60
	private void RefreshTags(uint[] tagsInfo, uint[] limitTagsInfo) { }

	// RVA: 0x297EE28 Offset: 0x297EE28 VA: 0x297EE28
	private void RefreshLabelTag() { }

	// RVA: 0x297EFCC Offset: 0x297EFCC VA: 0x297EFCC
	private void RefreshComments() { }

	// RVA: 0x297FB6C Offset: 0x297FB6C VA: 0x297FB6C
	private void RefreshKolMap() { }

	// RVA: 0x297E674 Offset: 0x297E674 VA: 0x297E674
	private void RefreshCreatorLevelIcon() { }

	// RVA: 0x297AC24 Offset: 0x297AC24 VA: 0x297AC24
	private void OnForbidCreateRoom() { }

	// RVA: 0x2987CE8 Offset: 0x2987CE8 VA: 0x2987CE8
	public static bool ContainRoomBanTag(uint[] taginfo) { }

	// RVA: 0x2987DC4 Offset: 0x2987DC4 VA: 0x2987DC4
	private void ShowTip(string key) { }

	// RVA: 0x297E8EC Offset: 0x297E8EC VA: 0x297E8EC
	private void RefreshLabelWorkshopName() { }

	// RVA: 0x297EB78 Offset: 0x297EB78 VA: 0x297EB78
	private void RefreshLabelDesc() { }

	// RVA: 0x2987FF0 Offset: 0x2987FF0 VA: 0x2987FF0
	private void CheckTranslationFailed() { }

	// RVA: 0x2988194 Offset: 0x2988194 VA: 0x2988194
	private void SendTranslationEventLog() { }

	// RVA: 0x2986B54 Offset: 0x2986B54 VA: 0x2986B54
	private void RefreshBtnTranslate() { }

	// RVA: 0x297D45C Offset: 0x297D45C VA: 0x297D45C
	private void ShowPlayBtns(bool show) { }

	// RVA: 0x298834C Offset: 0x298834C VA: 0x298834C
	public void SetIsBlockRoom(bool isBlockRoom) { }

	// RVA: 0x297E60C Offset: 0x297E60C VA: 0x297E60C
	public void SetEditorConnectionMode(EditorConnectionMode editorConnectionMode) { }

	// RVA: 0x2980830 Offset: 0x2980830 VA: 0x2980830
	public void SetOfflineUIDataBySceneEditSlotInfo(SceneEditSlotInfo info, EUGCWndFrom wndFrom, EditorConnectionMode editorConnectionMode) { }

	// RVA: 0x297BDF4 Offset: 0x297BDF4 VA: 0x297BDF4
	private void RefreshOfflineBtns() { }

	// RVA: 0x2986978 Offset: 0x2986978 VA: 0x2986978
	private void RefreshOfflineDesc(bool needToDownload = false) { }

	// RVA: 0x2984C78 Offset: 0x2984C78 VA: 0x2984C78
	private void PlayOffline() { }

	// RVA: 0x29867A0 Offset: 0x29867A0 VA: 0x29867A0
	private void UpdateOfflineDownload() { }

	// RVA: 0x29883D4 Offset: 0x29883D4 VA: 0x29883D4
	private void UpdatePartialOfflineMetaData() { }

	// RVA: 0x2988480 Offset: 0x2988480 VA: 0x2988480
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2988498 Offset: 0x2988498 VA: 0x2988498
	private void <OnUIInit>b__37_0() { }

	[CompilerGenerated]
	// RVA: 0x29884A0 Offset: 0x29884A0 VA: 0x29884A0
	private void <OnUIInit>b__37_1() { }

	// RVA: 0x29884DC Offset: 0x29884DC VA: 0x29884DC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x29884E4 Offset: 0x29884E4 VA: 0x29884E4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x29884EC Offset: 0x29884EC VA: 0x29884EC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x29884F4 Offset: 0x29884F4 VA: 0x29884F4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x29884FC Offset: 0x29884FC VA: 0x29884FC
	public int <>iFixBaseProxy_GlassDelay() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18966
{

	// Fields
	public static readonly UIWorkshopDetailController.<>c <>9; // 0x0
	public static Comparison<WorkshopCommentTag> <>9__107_0; // 0x8

	// Methods

	// RVA: 0x2988504 Offset: 0x2988504 VA: 0x2988504
	private static void .cctor() { }

	// RVA: 0x2988568 Offset: 0x2988568 VA: 0x2988568
	public void .ctor() { }

	// RVA: 0x2988570 Offset: 0x2988570 VA: 0x2988570
	internal int <RefreshComments>b__107_0(WorkshopCommentTag a, WorkshopCommentTag b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass108_0 // TypeDefIndex: 18967
{

	// Fields
	public UIWorkshopDetailController <>4__this; // 0x10
	public UGCMapLabelConfig mapLabelConfig; // 0x18
	public UGCCreatorLabelConfig authorLabelConfig; // 0x20

	// Methods

	// RVA: 0x2987DBC Offset: 0x2987DBC VA: 0x2987DBC
	public void .ctor() { }

	// RVA: 0x298865C Offset: 0x298865C VA: 0x298865C
	internal void <RefreshKolMap>b__0() { }

	// RVA: 0x2988684 Offset: 0x2988684 VA: 0x2988684
	internal void <RefreshKolMap>b__1() { }
}
