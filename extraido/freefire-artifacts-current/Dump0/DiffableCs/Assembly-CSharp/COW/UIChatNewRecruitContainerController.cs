// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChatNewRecruitContainerController : UIChatBaseContainerController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 19989
{

	// Fields
	private UIChatNewRecruitContainerView m_View; // 0xB0
	private UIModelGroup m_ModelGroup; // 0xB8
	private UIModelRecruit m_ModelRecruit; // 0xC0
	private UIModelChat m_ModelChat; // 0xC8
	private UIModelMapOpeningInfo m_ModelMap; // 0xD0
	private UIModelLadderMatch m_ModelLadderMatch; // 0xD8
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0xE0
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournamentLadderMatch; // 0xE8
	private UIModelCustomRoom m_ModelCustomRoom; // 0xF0
	private UIModelProfile m_ModelProfile; // 0xF8
	private float GREY_ALPHA; // 0x100
	private uint m_ArrowOffsetX; // 0x104
	private bool m_DisableItemAnim; // 0x108
	private ulong m_NeedScrollGroupId; // 0x110
	private int m_NeedScrollIndex; // 0x118
	private ulong m_NeedScrollRoomId; // 0x120
	private uint m_FilterFullTeamDelayCall; // 0x128
	private uint m_FilterFullRoomDelayCall; // 0x12C
	private uint m_ProtectRequestCD; // 0x130
	private float m_ManualRefreshCD; // 0x134
	private bool m_IsInManualRefreshCD; // 0x138
	private float m_AutoRefreshCD; // 0x13C
	private bool m_IsInAutoRefreshCD; // 0x140
	private List<GroupRecruitTeamInfo> m_ShowGroupRecruitTeamInfoList; // 0x148
	private List<GroupRecruitTeamInfo> m_FilterFullTeamRecruitTeamInfoList; // 0x150
	private List<ulong> m_RefreshGroupIds; // 0x158
	private List<RecruitRoomInfo> m_ShowRoomRecruitTeamInfoList; // 0x160
	private List<RecruitRoomInfo> m_FilterFullRoomRecruitTeamInfoList; // 0x168
	private List<ulong> m_RefreshRoomIds; // 0x170
	private uint m_MapModeId; // 0x178
	private List<int> m_CSRankListForGroupRecruit; // 0x180
	private List<int> m_BRRankListForGroupRecruit; // 0x188
	private List<int> m_PeakScoreRangeList; // 0x190
	private List<PopMenuData> m_ModeMenuData; // 0x198
	private List<PopMenuData> m_GroupMenuData; // 0x1A0
	private List<PopMenuData> m_BRMinRankMenuData; // 0x1A8
	private List<PopMenuData> m_CSMinRankMenuData; // 0x1B0
	private List<PopMenuData> m_PeakScoreMenuData; // 0x1B8
	private UIRecruitPopMenuController m_GameModePopMenuCtrl; // 0x1C0
	private UIRecruitPopMenuController m_GroupModePopMenuCtrl; // 0x1C8
	private UIRecruitPopMenuController m_MinRankPopMenuCtrl; // 0x1D0
	private float m_LabelAllModePosX; // 0x1D8
	private List<UIGroupRecruitTagItemController> m_TagItems; // 0x1E0
	private List<uint> m_TeamTags; // 0x1E8
	private bool m_HasChangeTag; // 0x1F0
	private bool m_HasReqManualRefresh; // 0x1F1
	private bool m_HasShownUpdateTeamTips; // 0x1F2
	private bool m_FirstOpen; // 0x1F3
	private RecruitRoomInfo m_CurrentQuickJoinRoomInfo; // 0x1F8
	private bool m_IsAllMode; // 0x200
	private bool m_IsCustomRoomMode; // 0x201
	private bool m_HasAdjustPanel; // 0x202
	private bool m_CanChangeMapBonus; // 0x203
	private bool m_isSelectCSSpecialMatch; // 0x204
	private uint m_SpecialModeEventId; // 0x208
	private int m_SelectMinRank; // 0x20C
	private string m_SelectMinRankName; // 0x210
	private string m_SelectMinRankSpriteName; // 0x218
	private int m_DefaultSelectMinRank; // 0x220
	private RecruitRoomInfo m_CurrentJoinProcessRoomInfo; // 0x228
	private string m_DefaultGameModeKey; // 0x230
	private string m_DefaultGroupModeKey; // 0x238
	private string m_CustomRoomModeKey; // 0x240
	private uint m_BRRank; // 0x248
	private uint m_CSRank; // 0x24C
	private uint m_CSPeakRank; // 0x250
	private int m_PeakScoreRankIndex; // 0x254

	// Methods

	// RVA: 0x2E90F58 Offset: 0x2E90F58 VA: 0x2E90F58 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E91D64 Offset: 0x2E91D64 VA: 0x2E91D64
	private bool AutoSelectPeakScoreRange() { }

	// RVA: 0x2E930C8 Offset: 0x2E930C8 VA: 0x2E930C8
	private uint GetPlayerCSPeakMinRecuritScore() { }

	// RVA: 0x2E932AC Offset: 0x2E932AC VA: 0x2E932AC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2E933F8 Offset: 0x2E933F8 VA: 0x2E933F8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E934A4 Offset: 0x2E934A4 VA: 0x2E934A4
	private void AdaptScrollViewPos() { }

	// RVA: 0x2E92670 Offset: 0x2E92670 VA: 0x2E92670
	private void RequestGetRecruitList(EGroup.RecruitListType recruitListType, List<ulong> groupIds) { }

	// RVA: 0x2E921F4 Offset: 0x2E921F4 VA: 0x2E921F4
	private void RequestGetRoomRecruitList(ERoom.RecruitListType recruitListType, List<ulong> roomIds, bool isAllMode) { }

	// RVA: 0x2E923CC Offset: 0x2E923CC VA: 0x2E923CC
	private void RequestGetGroupAndRoomRecruitList(EGroup.RecruitListType groupRecruitListType, ERoom.RecruitListType roomRecruitListType, List<ulong> groupIds, List<ulong> roomIds, bool isAllMode) { }

	// RVA: 0x2E935AC Offset: 0x2E935AC VA: 0x2E935AC
	private void Update() { }

	// RVA: 0x2E939E4 Offset: 0x2E939E4 VA: 0x2E939E4
	private void InitMinRankPopUpData() { }

	// RVA: 0x2E93B3C Offset: 0x2E93B3C VA: 0x2E93B3C
	private void UpdateMinRankPopUpData() { }

	// RVA: 0x2E94724 Offset: 0x2E94724 VA: 0x2E94724
	private void BuildPeakScoreMenuData() { }

	// RVA: 0x2E94A40 Offset: 0x2E94A40 VA: 0x2E94A40
	private void OnPeakScoreSelect(object scoreData) { }

	// RVA: 0x2E94BA0 Offset: 0x2E94BA0 VA: 0x2E94BA0
	private void ConstructLadderPopData() { }

	// RVA: 0x2E95154 Offset: 0x2E95154 VA: 0x2E95154
	private void SelectRankMinCallBack(object obj) { }

	// RVA: 0x2E92D30 Offset: 0x2E92D30 VA: 0x2E92D30
	private void ShowManualRefreshCD(bool show) { }

	// RVA: 0x2E92E10 Offset: 0x2E92E10 VA: 0x2E92E10
	private void SetBtnStateInCD(bool isInCD) { }

	// RVA: 0x2E953A4 Offset: 0x2E953A4 VA: 0x2E953A4
	private void OnCSSpecialToggleChange() { }

	// RVA: 0x2E95668 Offset: 0x2E95668 VA: 0x2E95668
	private void OnMapBonusToggleChange() { }

	// RVA: 0x2E95984 Offset: 0x2E95984 VA: 0x2E95984
	private void SetExtraView() { }

	// RVA: 0x2E95F6C Offset: 0x2E95F6C VA: 0x2E95F6C Slot: 56
	public override GameObject GetContentNode() { }

	// RVA: 0x2E95FD4 Offset: 0x2E95FD4 VA: 0x2E95FD4 Slot: 57
	public override GameObject GetEmptyNode() { }

	// RVA: 0x2E9603C Offset: 0x2E9603C VA: 0x2E9603C Slot: 58
	public override UIScrollView GetMessageList() { }

	// RVA: 0x2E960A4 Offset: 0x2E960A4 VA: 0x2E960A4 Slot: 59
	public override UITable2 GetMessageListTable2() { }

	// RVA: 0x2E9610C Offset: 0x2E9610C VA: 0x2E9610C Slot: 60
	public override void InitWidget(Transform parent) { }

	// RVA: 0x2E961BC Offset: 0x2E961BC VA: 0x2E961BC Slot: 61
	public override void RefreshContentNode() { }

	// RVA: 0x2E967D0 Offset: 0x2E967D0 VA: 0x2E967D0
	private List<object> GetMessageInfoList() { }

	// RVA: 0x2E96224 Offset: 0x2E96224 VA: 0x2E96224
	private void RefreshMessageList(bool resetPosition = true, bool needScrollTo = false) { }

	// RVA: 0x2E96C7C Offset: 0x2E96C7C VA: 0x2E96C7C
	private void RefreshRoomMessageList(bool resetPosition = true, bool needScrollTo = false) { }

	// RVA: 0x2E971E0 Offset: 0x2E971E0 VA: 0x2E971E0
	private void SetTeamTagView() { }

	// RVA: 0x2E97A58 Offset: 0x2E97A58 VA: 0x2E97A58
	private bool IsTagCanChoose(uint tag) { }

	// RVA: 0x2E97C18 Offset: 0x2E97C18 VA: 0x2E97C18
	private void ReinitSelecetedTag() { }

	// RVA: 0x2E95244 Offset: 0x2E95244 VA: 0x2E95244
	private void SetResetBtnView() { }

	// RVA: 0x2E920A0 Offset: 0x2E920A0 VA: 0x2E920A0
	private void SetQuickJoinBtnView() { }

	// RVA: 0x2E92814 Offset: 0x2E92814 VA: 0x2E92814
	private void InitRecruitScreen() { }

	// RVA: 0x2E9804C Offset: 0x2E9804C VA: 0x2E9804C
	private void SetPopMenusView() { }

	// RVA: 0x2E9849C Offset: 0x2E9849C VA: 0x2E9849C
	private void OnRecruitClick() { }

	// RVA: 0x2E98E58 Offset: 0x2E98E58 VA: 0x2E98E58
	private void OnModeBtnClick() { }

	// RVA: 0x2E992A4 Offset: 0x2E992A4 VA: 0x2E992A4
	private void AddRoomRecruitToMenu() { }

	// RVA: 0x2E91F9C Offset: 0x2E91F9C VA: 0x2E91F9C
	private void InitTeamTags() { }

	// RVA: 0x2E91C04 Offset: 0x2E91C04 VA: 0x2E91C04
	private void InitRankData() { }

	// RVA: 0x2E97F2C Offset: 0x2E97F2C VA: 0x2E97F2C
	private void InitGameMode(object modeData) { }

	// RVA: 0x2E97E58 Offset: 0x2E97E58 VA: 0x2E97E58
	private void InitCustomRoomMode() { }

	// RVA: 0x2E99688 Offset: 0x2E99688 VA: 0x2E99688
	private void UpdateGameMode(object modeData) { }

	// RVA: 0x2E99908 Offset: 0x2E99908 VA: 0x2E99908
	private void UpdateCustomRoomMode(object modeData) { }

	// RVA: 0x2E99554 Offset: 0x2E99554 VA: 0x2E99554
	private void RefreshFilter() { }

	// RVA: 0x2E99AD4 Offset: 0x2E99AD4 VA: 0x2E99AD4
	private void ExitCustomRoomMode() { }

	// RVA: 0x2E9943C Offset: 0x2E9943C VA: 0x2E9943C
	private void SetSelectGameMode(uint gameMode, uint matchMode) { }

	// RVA: 0x2E99B9C Offset: 0x2E99B9C VA: 0x2E99B9C
	private void ConstructGroupMenuList() { }

	// RVA: 0x2E99ED8 Offset: 0x2E99ED8 VA: 0x2E99ED8
	private void UpdateGroupMode(object groupData) { }

	// RVA: 0x2E99FCC Offset: 0x2E99FCC VA: 0x2E99FCC
	private bool CanManualRefreshRecruitList() { }

	// RVA: 0x2E9A054 Offset: 0x2E9A054 VA: 0x2E9A054
	private bool CanRequestManualRecruitList() { }

	// RVA: 0x2E938DC Offset: 0x2E938DC VA: 0x2E938DC
	private bool CanAutoRefreshRecruitList() { }

	// RVA: 0x2E9A12C Offset: 0x2E9A12C VA: 0x2E9A12C
	private void OnGroupBtnClick() { }

	// RVA: 0x2E9A220 Offset: 0x2E9A220 VA: 0x2E9A220
	private void OnResetBtnClick() { }

	// RVA: 0x2E9A440 Offset: 0x2E9A440 VA: 0x2E9A440
	private void OnCloseMaskBtnClick() { }

	// RVA: 0x2E9A550 Offset: 0x2E9A550 VA: 0x2E9A550
	private void OnRefreshBtnClick() { }

	// RVA: 0x2E9A738 Offset: 0x2E9A738 VA: 0x2E9A738
	private void OnFilterBtnClick() { }

	// RVA: 0x2E9A9FC Offset: 0x2E9A9FC VA: 0x2E9A9FC
	private void InitGroupModePopMenu() { }

	// RVA: 0x2E94048 Offset: 0x2E94048 VA: 0x2E94048
	private void InitMinRankPopMenu() { }

	// RVA: 0x2E944E4 Offset: 0x2E944E4 VA: 0x2E944E4
	private void SetMinRankSpriteData(int rank) { }

	// RVA: 0x2E9AEB8 Offset: 0x2E9AEB8 VA: 0x2E9AEB8
	private void OnGetRecruitList(int data) { }

	// RVA: 0x2E9B858 Offset: 0x2E9B858 VA: 0x2E9B858
	private void ShowUpdateTeamTipsWithFlag() { }

	// RVA: 0x2E91BA4 Offset: 0x2E91BA4 VA: 0x2E91BA4
	private void ResetUpdateTeamTipsFlag() { }

	// RVA: 0x2E9B95C Offset: 0x2E9B95C VA: 0x2E9B95C
	private void OnGetRoomRecruitList(int listType) { }

	// RVA: 0x2E9BDAC Offset: 0x2E9BDAC VA: 0x2E9BDAC
	private void ProcessShowRoomRecruitList() { }

	// RVA: 0x2E9C14C Offset: 0x2E9C14C VA: 0x2E9C14C
	private void OnPopUpMaskClick() { }

	// RVA: 0x2E9C234 Offset: 0x2E9C234 VA: 0x2E9C234
	private void OnGroupOrMinRankPopUpMaskClick() { }

	// RVA: 0x2E9C350 Offset: 0x2E9C350 VA: 0x2E9C350
	private void OnTeamTagSelected(UiRecruitTagStateChangedContext ctx) { }

	// RVA: 0x2E9B3A8 Offset: 0x2E9B3A8 VA: 0x2E9B3A8
	private void ProcessShowRecruitListByTag() { }

	// RVA: 0x2E9CA3C Offset: 0x2E9CA3C VA: 0x2E9CA3C
	private void OnQuickJoinBtnClick() { }

	// RVA: 0x2E9D13C Offset: 0x2E9D13C VA: 0x2E9D13C
	private void OnGroupQuickJoinClick() { }

	// RVA: 0x2E9CC00 Offset: 0x2E9CC00 VA: 0x2E9CC00
	private void OnRoomQuickJoinClick() { }

	// RVA: 0x2E9D36C Offset: 0x2E9D36C VA: 0x2E9D36C
	private void FastJoinRoom(RecruitRoomInfo recruitRoomInfo) { }

	// RVA: 0x2E9D7B0 Offset: 0x2E9D7B0 VA: 0x2E9D7B0
	private void JoinProcess(RecruitRoomInfo recruitRoomInfo, bool solo = true) { }

	// RVA: 0x2E9DA88 Offset: 0x2E9DA88 VA: 0x2E9DA88
	private void OnRoomQuickJoinClickConfirmSuccess() { }

	// RVA: 0x2E9DC74 Offset: 0x2E9DC74 VA: 0x2E9DC74
	private void RecordJoinFailRoom() { }

	// RVA: 0x2E9DCFC Offset: 0x2E9DCFC VA: 0x2E9DCFC Slot: 62
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2E9DED4 Offset: 0x2E9DED4 VA: 0x2E9DED4 Slot: 63
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2E9DF90 Offset: 0x2E9DF90 VA: 0x2E9DF90 Slot: 64
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2E9E070 Offset: 0x2E9E070 VA: 0x2E9E070 Slot: 65
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2E9E0E0 Offset: 0x2E9E0E0 VA: 0x2E9E0E0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2E9E550 Offset: 0x2E9E550 VA: 0x2E9E550
	private void <JoinProcess>b__142_0() { }

	// RVA: 0x2E9E560 Offset: 0x2E9E560 VA: 0x2E9E560
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E9E568 Offset: 0x2E9E568 VA: 0x2E9E568
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2E9E570 Offset: 0x2E9E570 VA: 0x2E9E570
	public void <>iFixBaseProxy_InitWidget(Transform P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19985
{

	// Fields
	public static readonly UIChatNewRecruitContainerController.<>c <>9; // 0x0
	public static Func<uint, string> <>9__136_0; // 0x8

	// Methods

	// RVA: 0x2E9E578 Offset: 0x2E9E578 VA: 0x2E9E578
	private static void .cctor() { }

	// RVA: 0x2E9E5DC Offset: 0x2E9E5DC VA: 0x2E9E5DC
	public void .ctor() { }

	// RVA: 0x2E9E5E4 Offset: 0x2E9E5E4 VA: 0x2E9E5E4
	internal string <OnTeamTagSelected>b__136_0(uint id) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass95_0 // TypeDefIndex: 19986
{

	// Fields
	public UIChatNewRecruitContainerController <>4__this; // 0x10
	public List<object> list; // 0x18

	// Methods

	// RVA: 0x2E9E60C Offset: 0x2E9E60C VA: 0x2E9E60C
	public void .ctor() { }

	// RVA: 0x2E9E614 Offset: 0x2E9E614 VA: 0x2E9E614
	internal bool <RefreshMessageList>b__1(object teamInfo) { }

	// RVA: 0x2E9E6C4 Offset: 0x2E9E6C4 VA: 0x2E9E6C4
	internal bool <RefreshMessageList>b__2(object roomInfo) { }

	// RVA: 0x2E9E774 Offset: 0x2E9E774 VA: 0x2E9E774
	internal void <RefreshMessageList>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass96_0 // TypeDefIndex: 19987
{

	// Fields
	public UIChatNewRecruitContainerController <>4__this; // 0x10
	public List<RecruitRoomInfo> list; // 0x18

	// Methods

	// RVA: 0x2E9EC64 Offset: 0x2E9EC64 VA: 0x2E9EC64
	public void .ctor() { }

	// RVA: 0x2E9EC6C Offset: 0x2E9EC6C VA: 0x2E9EC6C
	internal bool <RefreshRoomMessageList>b__1(RecruitRoomInfo roomInfo) { }

	// RVA: 0x2E9EC9C Offset: 0x2E9EC9C VA: 0x2E9EC9C
	internal void <RefreshRoomMessageList>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass97_0 // TypeDefIndex: 19988
{

	// Fields
	public UIGroupRecruitTagItemController tagItem; // 0x10

	// Methods

	// RVA: 0x2E9EF00 Offset: 0x2E9EF00 VA: 0x2E9EF00
	public void .ctor() { }

	// RVA: 0x2E9EF08 Offset: 0x2E9EF08 VA: 0x2E9EF08
	internal bool <SetTeamTagView>b__0(uint id) { }
}
