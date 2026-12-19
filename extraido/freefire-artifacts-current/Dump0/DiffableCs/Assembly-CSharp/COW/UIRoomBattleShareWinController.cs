// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRoomBattleShareWinController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23294
{

	// Fields
	private const int SmallTeamThreshold = 4;
	private const int ScoreDiffThreshold = 2;
	private const string FriendBigDiffTitleKey = "T_54_D_SHAREWIN_TEXT1";
	private const string NoFriendBigDiffTitleKey = "T_54_D_SHAREWIN_TEXT2";
	private const string FriendSmallDiffTitleKey = "T_54_D_SHAREWIN_TEXT3";
	private const string NoFriendSmallDiffTitleKey = "T_54_D_SHAREWIN_TEXT4";
	private const string FriendRecordLabelKey = "T_54_D_SHAREWIN_TEXT5";
	private const int ChangeFriendContainerExtraHeight = 30;
	private const int ChangeLabelTableGap = 0;
	private const float ResultIconDesignWidth = 3000;
	private const float ResultIconDesignHeight = 1500;
	private UIRoomBattleShareWinView m_View; // 0xB0
	private readonly List<GameObject> m_LeftTeamItems; // 0xB8
	private readonly List<GameObject> m_RightTeamItems; // 0xC0
	private readonly List<UIRoomBattleShareWinFriendItemView> m_FriendItemViews; // 0xC8
	private UIModelCustomRoom m_ModelCustomRoom; // 0xD0
	private MatchStats m_MatchStats; // 0xD8
	private MatchStats m_RenderedTeamMatchStats; // 0xE0
	private List<TeammateStats> m_SortedOpponentFriends; // 0xE8
	private TeammateStats m_SelectedFriendStats; // 0xF0
	private Action m_OnFriendItemSelected; // 0xF8
	private bool m_HasInitTeamItems; // 0x100
	private bool m_HasInitFriendItems; // 0x101
	private bool m_HasManuallySelectedFriend; // 0x102
	private int m_SharePreviewWidth; // 0x104
	private int m_SharePreviewHeight; // 0x108
	private const string FriendNamePlaceholder = "";

	// Methods

	// RVA: 0x3EF8D20 Offset: 0x3EF8D20 VA: 0x3EF8D20
	public static ResourceID GetResourceID() { }

	// RVA: 0x3EF8DD4 Offset: 0x3EF8DD4 VA: 0x3EF8DD4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3EF9290 Offset: 0x3EF9290 VA: 0x3EF9290 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3EF9308 Offset: 0x3EF9308 VA: 0x3EF9308
	public void SetMatchStats(MatchStats matchStats) { }

	// RVA: 0x3EF9904 Offset: 0x3EF9904 VA: 0x3EF9904
	public void SetFriendItemSelectedCallback(Action callback) { }

	// RVA: 0x3EF9974 Offset: 0x3EF9974 VA: 0x3EF9974
	public void SetSharePreviewSize(int width, int height) { }

	// RVA: 0x3EF9138 Offset: 0x3EF9138 VA: 0x3EF9138
	private void InitStaticNodes() { }

	// RVA: 0x3EFA178 Offset: 0x3EFA178 VA: 0x3EFA178
	public void UpdateMaskDepth(int depth) { }

	// RVA: 0x3EF964C Offset: 0x3EF964C VA: 0x3EF964C
	private void RefreshTeamView() { }

	// RVA: 0x3EFA2BC Offset: 0x3EFA2BC VA: 0x3EFA2BC
	private void RefreshSingleTeam(List<UIRoomBattleShareWinPlayerData> validMembers, bool isLeftTeam, int backgroundPlayerCount) { }

	// RVA: 0x3EFA1F4 Offset: 0x3EFA1F4 VA: 0x3EFA1F4
	private List<UIRoomBattleShareWinPlayerData> BuildValidTeamPlayerDataList(List<TeammateStats> players, bool isLeftTeam) { }

	// RVA: 0x3EFAA48 Offset: 0x3EFAA48 VA: 0x3EFAA48
	private GameObject CreatePlayerItem(Transform parent, bool useSmallItem, bool isLeftTeam, UIRoomBattleShareWinPlayerData playerInfo) { }

	// RVA: 0x3EF9794 Offset: 0x3EF9794 VA: 0x3EF9794
	private void RefreshFriendBattleRecordView() { }

	// RVA: 0x3EFBAD0 Offset: 0x3EFBAD0 VA: 0x3EFBAD0
	private bool ShouldShowFriendBattleRecord(List<TeammateStats> sortedOpponentFriends) { }

	// RVA: 0x3EFC2E0 Offset: 0x3EFC2E0 VA: 0x3EFC2E0
	private bool IsNormalMatchResultShare() { }

	// RVA: 0x3EFC410 Offset: 0x3EFC410 VA: 0x3EFC410
	private bool IsScoreDiffGreaterOrEqualTwo() { }

	// RVA: 0x3EF93D8 Offset: 0x3EF93D8 VA: 0x3EF93D8
	private void RefreshResultIcon() { }

	// RVA: 0x3EF99F8 Offset: 0x3EF99F8 VA: 0x3EF99F8
	private void RefreshResultIconLayout() { }

	// RVA: 0x3EFC4F8 Offset: 0x3EFC4F8 VA: 0x3EFC4F8
	private void RefreshResultIconMask(int maskWidth, int maskHeight) { }

	// RVA: 0x3EFB8C4 Offset: 0x3EFB8C4 VA: 0x3EFB8C4
	public List<TeammateStats> GetSortedOpponentFriendStatsList() { }

	// RVA: 0x3EFC678 Offset: 0x3EFC678 VA: 0x3EFC678
	private bool IsOpponentFriend(TeammateStats opponent) { }

	// RVA: 0x3EFBCAC Offset: 0x3EFBCAC VA: 0x3EFBCAC
	private void RefreshTitleLabel(bool needShowFriendRecord, TeammateStats friendStats) { }

	// RVA: 0x3EFCBA0 Offset: 0x3EFCBA0 VA: 0x3EFCBA0
	private static string ToUpperText(string text) { }

	// RVA: 0x3EFC8E8 Offset: 0x3EFC8E8 VA: 0x3EFC8E8
	private string GetLocalPlayerName() { }

	// RVA: 0x3EFCA90 Offset: 0x3EFCA90 VA: 0x3EFCA90
	private string GetGameModeName() { }

	// RVA: 0x3EFC7C0 Offset: 0x3EFC7C0 VA: 0x3EFC7C0
	private string GetTitleLocKey(bool needShowFriendRecord) { }

	// RVA: 0x3EFC204 Offset: 0x3EFC204 VA: 0x3EFC204
	private void RequestPlayerRoomStatsOnce() { }

	// RVA: 0x3EFCC8C Offset: 0x3EFCC8C VA: 0x3EFCC8C
	private ulong GetCurrentMatchId() { }

	// RVA: 0x3EFCDA4 Offset: 0x3EFCDA4 VA: 0x3EFCDA4
	private void RefreshFriendBattleRecordAfterStatsLoaded() { }

	// RVA: 0x3EFD610 Offset: 0x3EFD610 VA: 0x3EFD610
	public void BeforeShareScreenshot() { }

	// RVA: 0x3EFD724 Offset: 0x3EFD724 VA: 0x3EFD724
	public void AfterShareScreenshot() { }

	// RVA: 0x3EFD244 Offset: 0x3EFD244 VA: 0x3EFD244
	private bool ShouldShowChangeFriendBtnAfterStatsLoaded() { }

	// RVA: 0x3EFCF68 Offset: 0x3EFCF68 VA: 0x3EFCF68
	private void RefreshFriendLabel() { }

	// RVA: 0x3EFD844 Offset: 0x3EFD844 VA: 0x3EFD844
	private uint GetFriendWinCount(ulong friendId) { }

	// RVA: 0x3EFBFF0 Offset: 0x3EFBFF0 VA: 0x3EFBFF0
	private void HideFriendBattleRecordNodes() { }

	// RVA: 0x3EFD8D4 Offset: 0x3EFD8D4 VA: 0x3EFD8D4
	private void SelectFriendWithMostWins() { }

	// RVA: 0x3EFBB84 Offset: 0x3EFBB84 VA: 0x3EFBB84
	private void EnsureSelectedFriendStats() { }

	// RVA: 0x3EFDA94 Offset: 0x3EFDA94 VA: 0x3EFDA94
	private void OnClickChangeFriendBtn() { }

	// RVA: 0x3EFDB6C Offset: 0x3EFDB6C VA: 0x3EFDB6C
	private void InitFriendItems() { }

	// RVA: 0x3EFE014 Offset: 0x3EFE014 VA: 0x3EFE014
	private void RefreshChangeFriendContainerLayout() { }

	// RVA: 0x3EFE70C Offset: 0x3EFE70C VA: 0x3EFE70C
	private float GetWidgetLocalHeight(UIWidget widget) { }

	// RVA: 0x3EFE894 Offset: 0x3EFE894 VA: 0x3EFE894
	private float GetWidgetLocalMinY(UIWidget widget) { }

	// RVA: 0x3EFE9EC Offset: 0x3EFE9EC VA: 0x3EFE9EC
	private void OnFriendItemSelected(TeammateStats friendStats) { }

	// RVA: 0x3EFEAD8 Offset: 0x3EFEAD8 VA: 0x3EFEAD8
	private void OnSelectedFriendDisChoose() { }

	// RVA: 0x3EFD40C Offset: 0x3EFD40C VA: 0x3EFD40C
	private void RefreshFriendItemSelectState() { }

	// RVA: 0x3EFE3A4 Offset: 0x3EFE3A4 VA: 0x3EFE3A4
	private bool IsSelectedFriend(TeammateStats friendStats) { }

	// RVA: 0x3EFAF54 Offset: 0x3EFAF54 VA: 0x3EFAF54
	private List<UIRoomBattleShareWinPlayerData> BuildPlayerDataList(List<TeammateStats> players) { }

	// RVA: 0x3EFB1E0 Offset: 0x3EFB1E0 VA: 0x3EFB1E0
	private List<UIRoomBattleShareWinPlayerData> BuildCurrentMatchPlayerDataList(bool isLeftTeam) { }

	[IDTag(1)]
	// RVA: 0x3EFEDF8 Offset: 0x3EFEDF8 VA: 0x3EFEDF8
	private void AddCurrentMatchPlayerData(List<UIRoomBattleShareWinPlayerData> members, UIModelMatch modelMatch, List<HMGPJFPFGNN> playerIds) { }

	[IDTag(0)]
	// RVA: 0x3EFF098 Offset: 0x3EFF098 VA: 0x3EFF098
	private void AddCurrentMatchPlayerData(List<UIRoomBattleShareWinPlayerData> members, UIModelMatch modelMatch, HMGPJFPFGNN playerId) { }

	// RVA: 0x3EFEF28 Offset: 0x3EFEF28 VA: 0x3EFEF28
	private byte GetLocalTeamId(UIModelMatch modelMatch) { }

	// RVA: 0x3EFA820 Offset: 0x3EFA820 VA: 0x3EFA820
	private Transform GetTeamItemParent(bool isLeftTeam, bool useSmallItem) { }

	// RVA: 0x3EFF26C Offset: 0x3EFF26C VA: 0x3EFF26C
	private UIGrid GetSmallTeamGrid(bool isLeftTeam) { }

	// RVA: 0x3EFF2F4 Offset: 0x3EFF2F4 VA: 0x3EFF2F4
	private UITable GetBigTeamTable(bool isLeftTeam) { }

	// RVA: 0x3EFB83C Offset: 0x3EFB83C VA: 0x3EFB83C
	private UIRoomBattleShareWinBigItemView GetBigPlayerTemplate(bool isLeftTeam) { }

	// RVA: 0x3EFA5D8 Offset: 0x3EFA5D8 VA: 0x3EFA5D8
	private void SetTeamContainerActive(bool isLeftTeam, bool useSmallItem, bool active) { }

	// RVA: 0x3EF9E0C Offset: 0x3EF9E0C VA: 0x3EF9E0C
	private void HideTeamContainers() { }

	// RVA: 0x3EFAD24 Offset: 0x3EFAD24 VA: 0x3EFAD24
	private void RepositionTeamContainer(bool isLeftTeam, bool useSmallItem) { }

	// RVA: 0x3EF9EC4 Offset: 0x3EF9EC4 VA: 0x3EF9EC4
	private void RefreshTeamBackground(bool isLeftTeam, int playerCount) { }

	// RVA: 0x3EFF37C Offset: 0x3EFF37C VA: 0x3EFF37C
	private int GetTeamBackgroundType(int playerCount) { }

	// RVA: 0x3EFF404 Offset: 0x3EFF404 VA: 0x3EFF404
	private GameObject GetTeamBackground(bool isLeftTeam, int backgroundType) { }

	// RVA: 0x3EFF57C Offset: 0x3EFF57C VA: 0x3EFF57C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3EFF65C Offset: 0x3EFF65C VA: 0x3EFF65C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3EF9D14 Offset: 0x3EF9D14 VA: 0x3EF9D14
	private void SetNodeActive(GameObject node, bool active) { }

	// RVA: 0x3EF9C10 Offset: 0x3EF9C10 VA: 0x3EF9C10
	private void SetComponentNodeActive(Component component, bool active) { }

	// RVA: 0x3EFF760 Offset: 0x3EFF760 VA: 0x3EFF760
	public void .ctor() { }

	// RVA: 0x3EFF8E4 Offset: 0x3EFF8E4 VA: 0x3EFF8E4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3EFF8EC Offset: 0x3EFF8EC VA: 0x3EFF8EC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
