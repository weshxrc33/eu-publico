// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWorkshopDetailV2Controller : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 23912
{

	// Fields
	private UIWorkshopDetailV2View m_View; // 0xF0
	private UIModelSceneEdit m_Model; // 0xF8
	private UIModelOptionalDownload m_ModelDownload; // 0x100
	private UIModelGroup m_GroupModel; // 0x108
	private UIModelMapOpeningInfo m_MapModel; // 0x110
	private UIModelCraftlandProfile m_CraftlandProfileModel; // 0x118
	private UIModelRole m_RoleModel; // 0x120
	private UIModelWorkshopAchievement m_AchievementModel; // 0x128
	private string m_AchievementWorkshopCode; // 0x130
	private string m_AchievementLanguage; // 0x138
	private uint m_PrivilegeRole; // 0x140
	private float m_CreatorNameRowDefaultY; // 0x144
	private float m_CreatorNameRowCenteredY; // 0x148
	private const float DescMinVisibleHeight = 80;
	private bool m_DescLayoutCached; // 0x14C
	private float m_DescBoxBottomPadding; // 0x150
	private Vector4 m_DescClipBase; // 0x154
	private SceneEditSlotInfo m_Info; // 0x168
	private string m_Code; // 0x170
	private EUGCScene m_Scene; // 0x178
	private EUGCWndFrom m_WndFrom; // 0x17C
	private EditorConnectionMode m_EditorConnectionMode; // 0x180
	private UIWorkshopDetailV2Controller.ETab m_CurTab; // 0x184
	private bool m_ShowLikeCountInsteadOfRate; // 0x188
	private bool m_UGCCommentOpen; // 0x189
	private bool m_UGCFeedbackOpen; // 0x18A
	private bool m_TurnOnTranslation; // 0x18B
	private bool m_TranslationFailed; // 0x18C
	private bool m_TranslationEventLogSent; // 0x18D
	private UIWorkShopMapInfoDetailController m_MapInfoCtrl; // 0x190
	private UIWorkshopLeaderboardV2Controller m_LeaderboardCtrl; // 0x198
	private UIWorkshopAchievementController m_AchievementCtrl; // 0x1A0
	private UINewDownloadInfoController m_OptionalMapResDownloader; // 0x1A8
	private UGCSimpleDownloadTask m_ResDownloadTask; // 0x1B0
	private bool m_IsSmallSizeResAutoDownloadStarted; // 0x1B8
	private int m_LeaderboardIndex; // 0x1BC
	private bool m_IsBlockRoom; // 0x1C0
	private bool m_NeedCheckDismiss; // 0x1C1
	private string m_SurveyUrl; // 0x1C8
	private uint m_SurveyClickNum; // 0x1D0
	private List<UIWorkshopModeTagV2Controller> m_Tags; // 0x1D8
	private bool m_ForbidCreateRoom; // 0x1E0
	private EOpenWorkshopDetailFrom m_WorkshopDetailWndFrom; // 0x1E4
	private int m_WorkshopDetailWndTab; // 0x1E8
	private bool m_NeedOfflineModeUpdate; // 0x1EC

	// Properties
	private bool ForbidCreateRoom { set; }
	public EOpenWorkshopDetailFrom WorkshopDetailWndFrom { get; set; }
	public int WorkshopDetailWndTab { get; set; }

	// Methods

	// RVA: 0x41A0B78 Offset: 0x41A0B78 VA: 0x41A0B78
	public static ResourceID GetResourceID() { }

	// RVA: 0x41A0C2C Offset: 0x41A0C2C VA: 0x41A0C2C
	private void set_ForbidCreateRoom(bool value) { }

	// RVA: 0x41A0D48 Offset: 0x41A0D48 VA: 0x41A0D48
	public EOpenWorkshopDetailFrom get_WorkshopDetailWndFrom() { }

	// RVA: 0x41A0DA8 Offset: 0x41A0DA8 VA: 0x41A0DA8
	public void set_WorkshopDetailWndFrom(EOpenWorkshopDetailFrom value) { }

	// RVA: 0x41A0E08 Offset: 0x41A0E08 VA: 0x41A0E08
	public int get_WorkshopDetailWndTab() { }

	// RVA: 0x41A0E68 Offset: 0x41A0E68 VA: 0x41A0E68
	public void set_WorkshopDetailWndTab(int value) { }

	// RVA: 0x41A0EC8 Offset: 0x41A0EC8 VA: 0x41A0EC8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41A206C Offset: 0x41A206C VA: 0x41A206C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x41A2280 Offset: 0x41A2280 VA: 0x41A2280 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x41A22F0 Offset: 0x41A22F0 VA: 0x41A22F0 Slot: 59
	public override int GlassDelay() { }

	// RVA: 0x41A2350 Offset: 0x41A2350 VA: 0x41A2350
	public void SetUIDataBySceneEditSlotInfo(SceneEditSlotInfo info, EUGCScene scene, EUGCWndFrom wndFrom, EditorConnectionMode editorConnectionMode) { }

	// RVA: 0x41A6EAC Offset: 0x41A6EAC VA: 0x41A6EAC
	private void SwitchTab(UIWorkshopDetailV2Controller.ETab tab, bool logNavigate = false) { }

	// RVA: 0x41A5BBC Offset: 0x41A5BBC VA: 0x41A5BBC
	private void RefreshSideBar() { }

	// RVA: 0x41A7718 Offset: 0x41A7718 VA: 0x41A7718
	private bool IsAchievementSupported() { }

	// RVA: 0x41A71E4 Offset: 0x41A71E4 VA: 0x41A71E4
	private void RequestAchievements() { }

	// RVA: 0x41A72E8 Offset: 0x41A72E8 VA: 0x41A72E8
	private void RefreshLeaderboardTab() { }

	// RVA: 0x41A74AC Offset: 0x41A74AC VA: 0x41A74AC
	private void RefreshAchievementTab() { }

	// RVA: 0x41A4C34 Offset: 0x41A4C34 VA: 0x41A4C34
	private void RefreshMapInfo() { }

	// RVA: 0x41A4F88 Offset: 0x41A4F88 VA: 0x41A4F88
	private bool RefreshOptionalMapResDownloader(bool showDownloadPop = false) { }

	// RVA: 0x41A7D80 Offset: 0x41A7D80 VA: 0x41A7D80
	private void ShowDownload() { }

	// RVA: 0x41A7F1C Offset: 0x41A7F1C VA: 0x41A7F1C
	private void HideDownload() { }

	// RVA: 0x41A56B0 Offset: 0x41A56B0 VA: 0x41A56B0
	private void RefreshPlayBtns() { }

	// RVA: 0x41A5AE0 Offset: 0x41A5AE0 VA: 0x41A5AE0
	private void RefreshCreateRoomBtn() { }

	// RVA: 0x41A3BD8 Offset: 0x41A3BD8 VA: 0x41A3BD8
	private void RefreshPlayCountAndLikeRate() { }

	// RVA: 0x41A4178 Offset: 0x41A4178 VA: 0x41A4178
	private void RefreshTeamInfo() { }

	[IDTag(1)]
	// RVA: 0x41A63E8 Offset: 0x41A63E8 VA: 0x41A63E8
	private void RefreshMapExtraInfoRow(MonoBehaviour rowHead) { }

	[IDTag(0)]
	// RVA: 0x41A86D4 Offset: 0x41A86D4 VA: 0x41A86D4
	private void RefreshMapExtraInfoRow(GameObject rowHead) { }

	// RVA: 0x41A61E4 Offset: 0x41A61E4 VA: 0x41A61E4
	private void SetTeamInfoActive(bool active) { }

	// RVA: 0x41A62D8 Offset: 0x41A62D8 VA: 0x41A62D8
	private void SetMatchInfoActive(bool active) { }

	// RVA: 0x41A4404 Offset: 0x41A4404 VA: 0x41A4404
	private void RefreshTimeInfo() { }

	// RVA: 0x41A4914 Offset: 0x41A4914 VA: 0x41A4914
	private void RefreshMatchInfo() { }

	// RVA: 0x41A4058 Offset: 0x41A4058 VA: 0x41A4058
	private void RefreshCreatorInfo() { }

	// RVA: 0x41A8CC4 Offset: 0x41A8CC4 VA: 0x41A8CC4
	private void RefreshFollowBtn() { }

	// RVA: 0x41A9494 Offset: 0x41A9494 VA: 0x41A9494
	private bool IsAuthorFromDifferentCenterRegion() { }

	// RVA: 0x41A8F9C Offset: 0x41A8F9C VA: 0x41A8F9C
	private void RefreshFollowerCount() { }

	// RVA: 0x41A1D1C Offset: 0x41A1D1C VA: 0x41A1D1C
	private void CacheCreatorNameRowLayout() { }

	// RVA: 0x41A8884 Offset: 0x41A8884 VA: 0x41A8884
	private void AlignCreatorNameRow() { }

	// RVA: 0x41A973C Offset: 0x41A973C VA: 0x41A973C
	private static void SetLocalPositionY(Transform tr, float y) { }

	// RVA: 0x41A95B0 Offset: 0x41A95B0 VA: 0x41A95B0
	private bool TryGetAuthorFollowerCount(out ulong followerCount) { }

	// RVA: 0x41A6C44 Offset: 0x41A6C44 VA: 0x41A6C44
	private void RequestAuthorFollowerCount() { }

	// RVA: 0x41A9240 Offset: 0x41A9240 VA: 0x41A9240
	private void RefreshKolAuthorIcon() { }

	// RVA: 0x41A6D88 Offset: 0x41A6D88 VA: 0x41A6D88
	private void RequestAuthorAccountInfo() { }

	[IDTag(1)]
	// RVA: 0x41A8AFC Offset: 0x41A8AFC VA: 0x41A8AFC
	private void RefreshCreatorHead() { }

	[IDTag(0)]
	// RVA: 0x41A9930 Offset: 0x41A9930 VA: 0x41A9930
	private void RefreshCreatorHead(AccountInfoBasic basic) { }

	// RVA: 0x41A9830 Offset: 0x41A9830 VA: 0x41A9830
	private void SetCreatorHeadFake() { }

	// RVA: 0x41A2E28 Offset: 0x41A2E28 VA: 0x41A2E28
	private void RefreshModeLabel() { }

	// RVA: 0x41A2B64 Offset: 0x41A2B64 VA: 0x41A2B64
	private void RefreshLabelWorkshopName() { }

	// RVA: 0x41A3734 Offset: 0x41A3734 VA: 0x41A3734
	private void RefreshLabelDesc() { }

	// RVA: 0x41A1EA4 Offset: 0x41A1EA4 VA: 0x41A1EA4
	private void CacheDescLayout() { }

	// RVA: 0x41A6AC8 Offset: 0x41A6AC8 VA: 0x41A6AC8
	private void AlignDescBottomToRef() { }

	// RVA: 0x41A9B54 Offset: 0x41A9B54 VA: 0x41A9B54
	private Transform GetDescBottomRef() { }

	// RVA: 0x41A3A1C Offset: 0x41A3A1C VA: 0x41A3A1C
	private void SendTranslationEventLog() { }

	// RVA: 0x41A3034 Offset: 0x41A3034 VA: 0x41A3034
	private void RefreshTags(uint[] tagsInfo, uint[] limitTagsInfo) { }

	// RVA: 0x41A2914 Offset: 0x41A2914 VA: 0x41A2914
	private void RefreshMapCode() { }

	// RVA: 0x41A60F4 Offset: 0x41A60F4 VA: 0x41A60F4
	private void UpdateFeedbackUI() { }

	// RVA: 0x41A5F64 Offset: 0x41A5F64 VA: 0x41A5F64
	private void UpdateSubscribeState() { }

	// RVA: 0x41A64D8 Offset: 0x41A64D8 VA: 0x41A64D8
	private void ShowShareGuide() { }

	// RVA: 0x41A9D84 Offset: 0x41A9D84 VA: 0x41A9D84
	private void OnDetailTabClick() { }

	// RVA: 0x41A9DEC Offset: 0x41A9DEC VA: 0x41A9DEC
	private void OnLeaderboardTabClick() { }

	// RVA: 0x41A9E54 Offset: 0x41A9E54 VA: 0x41A9E54
	private void OnAchievementBtnClick() { }

	[IDTag(1)]
	// RVA: 0x41A9ECC Offset: 0x41A9ECC VA: 0x41A9ECC
	private void OnGroupChangeNtf(GroupLeaveNtfContext ctx) { }

	[IDTag(0)]
	// RVA: 0x41A9F80 Offset: 0x41A9F80 VA: 0x41A9F80
	private void OnGroupChangeNtf() { }

	// RVA: 0x41A9FE0 Offset: 0x41A9FE0 VA: 0x41A9FE0
	private void OnGroupDismissNtf(GroupDismissNtfContext ctx) { }

	// RVA: 0x41AA92C Offset: 0x41AA92C VA: 0x41AA92C
	private void OnRequestAccountInfoFinish(UiRequestAccountInfoFinishContext ctx) { }

	// RVA: 0x41AAB2C Offset: 0x41AAB2C VA: 0x41AAB2C
	private void OnPrivilegeBtnClick() { }

	// RVA: 0x41AAD84 Offset: 0x41AAD84 VA: 0x41AAD84
	private void OnPlayCountBtnClick() { }

	// RVA: 0x41AB070 Offset: 0x41AB070 VA: 0x41AB070
	private void OnLikeRateBtnClick() { }

	// RVA: 0x41AB340 Offset: 0x41AB340 VA: 0x41AB340
	private void OnMatchInfoBtnClick() { }

	// RVA: 0x41A79D0 Offset: 0x41A79D0 VA: 0x41A79D0
	private void OnUGCResDownloaderClick() { }

	// RVA: 0x41AA070 Offset: 0x41AA070 VA: 0x41AA070
	private void OnBtnSoloPlayClick(bool autoLeaveGroup = false) { }

	// RVA: 0x41ABC6C Offset: 0x41ABC6C VA: 0x41ABC6C
	private void OnBtnTeamPlayClick() { }

	// RVA: 0x41AC504 Offset: 0x41AC504 VA: 0x41AC504
	private void OnCreateRoomClick() { }

	// RVA: 0x41ACA54 Offset: 0x41ACA54 VA: 0x41ACA54
	private void OnFollowBtnClick() { }

	// RVA: 0x41ACCA0 Offset: 0x41ACCA0 VA: 0x41ACCA0
	private void OnHeadBtnClick() { }

	// RVA: 0x41AD0A4 Offset: 0x41AD0A4 VA: 0x41AD0A4
	private void OnBtnMoreClick() { }

	// RVA: 0x41AD798 Offset: 0x41AD798 VA: 0x41AD798
	private void OnScenePreviewSelected() { }

	// RVA: 0x41ADC10 Offset: 0x41ADC10 VA: 0x41ADC10
	private void OnSurveyBtnClick() { }

	// RVA: 0x41ADE18 Offset: 0x41ADE18 VA: 0x41ADE18
	private void OnReportSelected() { }

	// RVA: 0x41AE09C Offset: 0x41AE09C VA: 0x41AE09C
	private void OnCopyWorkshopCodeClick() { }

	// RVA: 0x41AE2A0 Offset: 0x41AE2A0 VA: 0x41AE2A0
	private void OnAddFeedbackClick() { }

	// RVA: 0x41AE62C Offset: 0x41AE62C VA: 0x41AE62C
	private void OnTagCommentSelected() { }

	// RVA: 0x41AEADC Offset: 0x41AEADC VA: 0x41AEADC
	private void OnBtnShareClick() { }

	// RVA: 0x41AEEF4 Offset: 0x41AEEF4 VA: 0x41AEEF4
	private void OnSubscribeClick() { }

	// RVA: 0x41AF4EC Offset: 0x41AF4EC VA: 0x41AF4EC
	private void OnSubscribeConfirmClick() { }

	// RVA: 0x41AF61C Offset: 0x41AF61C VA: 0x41AF61C
	private void OnSubscribeCancelClick() { }

	// RVA: 0x41A0CA0 Offset: 0x41A0CA0 VA: 0x41A0CA0
	private void OnForbidCreateRoom() { }

	// RVA: 0x41AF7B4 Offset: 0x41AF7B4 VA: 0x41AF7B4
	private void OnBtnCloseClick() { }

	// RVA: 0x41AFA8C Offset: 0x41AFA8C VA: 0x41AFA8C
	private void OnMaskClick() { }

	// RVA: 0x41AFBE0 Offset: 0x41AFBE0 VA: 0x41AFBE0
	public void OpenAchievements() { }

	// RVA: 0x41AFC78 Offset: 0x41AFC78 VA: 0x41AFC78
	public bool OpenLeaderboard(int index) { }

	// RVA: 0x41AFE50 Offset: 0x41AFE50 VA: 0x41AFE50
	public void SetIsBlockRoom(bool isBlockRoom) { }

	// RVA: 0x41A760C Offset: 0x41A760C VA: 0x41A760C
	private void LogTabSwitchNavigate(UIWorkshopDetailV2Controller.ETab fromTab, UIWorkshopDetailV2Controller.ETab toTab) { }

	// RVA: 0x41AFF24 Offset: 0x41AFF24 VA: 0x41AFF24
	private string GetNavigateWorkshopCode() { }

	[IDTag(1)]
	// RVA: 0x41B0124 Offset: 0x41B0124 VA: 0x41B0124
	private string GetTabNavigateInfo(UIWorkshopDetailV2Controller.ETab tab) { }

	[IDTag(0)]
	// RVA: 0x41B0018 Offset: 0x41B0018 VA: 0x41B0018
	private static string GetTabNavigateInfo(UIWorkshopDetailV2Controller.ETab tab, string code) { }

	// RVA: 0x41ABBBC Offset: 0x41ABBBC VA: 0x41ABBBC
	private string GetNavigateFromInfo() { }

	// RVA: 0x41A84B4 Offset: 0x41A84B4 VA: 0x41A84B4
	private bool IsInTeam() { }

	// RVA: 0x41A855C Offset: 0x41A855C VA: 0x41A855C
	private bool IsResourceDownloading() { }

	// RVA: 0x41A77E0 Offset: 0x41A77E0 VA: 0x41A77E0
	private bool CheckResourceInfoStateReady(EUGCMapResourceInfoState resInfoState) { }

	// RVA: 0x41A9CA0 Offset: 0x41A9CA0 VA: 0x41A9CA0
	private bool NeedSkipTag(string tagKey) { }

	// RVA: 0x41AC864 Offset: 0x41AC864 VA: 0x41AC864
	private void PopCreateRoomWindow() { }

	// RVA: 0x41AD72C Offset: 0x41AD72C VA: 0x41AD72C
	private bool IsScenePreviewSupported() { }

	// RVA: 0x41A2198 Offset: 0x41A2198 VA: 0x41A2198
	private bool IsSurveySupported() { }

	// RVA: 0x41AF230 Offset: 0x41AF230 VA: 0x41AF230
	private void ShowConfirmWindow() { }

	// RVA: 0x41AF908 Offset: 0x41AF908 VA: 0x41AF908
	private bool ShouldNavigateToUGCCenterFromClipboard() { }

	// RVA: 0x41B0198 Offset: 0x41B0198 VA: 0x41B0198 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x41B054C Offset: 0x41B054C VA: 0x41B054C Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x41A6660 Offset: 0x41A6660 VA: 0x41A6660
	private void SetOfflineUIData() { }

	// RVA: 0x41A8000 Offset: 0x41A8000 VA: 0x41A8000
	private void RefreshOfflineDesc(bool needToDownload = false) { }

	// RVA: 0x41A8224 Offset: 0x41A8224 VA: 0x41A8224
	private void RefreshOfflineBtns() { }

	// RVA: 0x41AB728 Offset: 0x41AB728 VA: 0x41AB728
	private void PlayOffline() { }

	// RVA: 0x41A7E64 Offset: 0x41A7E64 VA: 0x41A7E64
	private void UpdateOfflineDownload() { }

	// RVA: 0x41B0658 Offset: 0x41B0658 VA: 0x41B0658
	private void UpdatePartialOfflineMetaData() { }

	// RVA: 0x41B06FC Offset: 0x41B06FC VA: 0x41B06FC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x41B070C Offset: 0x41B070C VA: 0x41B070C
	private void <OnUIInit>b__54_0() { }

	[CompilerGenerated]
	// RVA: 0x41B0714 Offset: 0x41B0714 VA: 0x41B0714
	private void <OnBtnMoreClick>b__122_0(object _) { }

	[CompilerGenerated]
	// RVA: 0x41B0718 Offset: 0x41B0718 VA: 0x41B0718
	private void <OnBtnMoreClick>b__122_1(object _) { }

	[CompilerGenerated]
	// RVA: 0x41B071C Offset: 0x41B071C VA: 0x41B071C
	private void <OnBtnMoreClick>b__122_2(object _) { }

	// RVA: 0x41B0720 Offset: 0x41B0720 VA: 0x41B0720
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x41B0728 Offset: 0x41B0728 VA: 0x41B0728
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x41B0730 Offset: 0x41B0730 VA: 0x41B0730
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x41B0738 Offset: 0x41B0738 VA: 0x41B0738
	public int <>iFixBaseProxy_GlassDelay() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ETab // TypeDefIndex: 23910
{

	// Fields
	public int value__; // 0x0
	public const UIWorkshopDetailV2Controller.ETab Detail = 0;
	public const UIWorkshopDetailV2Controller.ETab Leaderboard = 1;
	public const UIWorkshopDetailV2Controller.ETab Achievement = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass88_0 // TypeDefIndex: 23911
{

	// Fields
	public UGCCreatorLabelConfig authorLabelConfig; // 0x10

	// Methods

	// RVA: 0x41D4170 Offset: 0x41D4170 VA: 0x41D4170
	public void .ctor() { }

	// RVA: 0x41D4178 Offset: 0x41D4178 VA: 0x41D4178
	internal void <RefreshKolAuthorIcon>b__0() { }
}
