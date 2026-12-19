// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILadderLeaderBoardItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 17283
{

	// Fields
	private UIModelWeaponPower m_ModelWeaponPower; // 0xC8
	private UIModelAreaLeaderBoard m_ModelAreaLeaderBoard; // 0xD0
	private UIModelLeaderBoardTitle m_ModelLeaderBoardTitle; // 0xD8
	private UIModelLeaderBoard m_ModelLeaderBoard; // 0xE0
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournamentLadderMatch; // 0xE8
	private UILadderLeaderBoardItemView m_View; // 0xF0
	private LadderType m_LadderType; // 0xF8
	private string m_RankLeaderBoardFilter; // 0x100
	private uint m_SelectedWeaponID; // 0x108
	private uint m_LimitedTimeRankGameMode; // 0x10C
	private LeaderBoardInfo m_Info; // 0x110
	private bool m_IsSelf; // 0x118
	private bool m_SelfShowInLeaderboard; // 0x119
	private bool m_IsTitleShow; // 0x11A
	private bool m_LeaderBoardCheckPass; // 0x11B
	private UIBaseProfileInfoController m_BaseProfileUIRank; // 0x120
	private UIBaseProfileInfoController m_BaseProfileUIWeapon; // 0x128
	private UILeaderBoardTitleCommonController m_LeaderBoardTitleCommonCtrlRank; // 0x130
	private UILeaderBoardTitleCommonController m_LeaderBoardTitleCommonCtrlWeapon; // 0x138
	private UIWidget m_ProfileWidget; // 0x140
	private uint m_MaxSize; // 0x148
	private ulong m_AccountID; // 0x150
	private uint m_Rank; // 0x158
	private ulong m_LeaderBoardID; // 0x160
	private int m_LeaderBoardType; // 0x168
	private bool m_IsShowClosedUI; // 0x16C
	private const float MATCH_BASEPROFILE_REGION_POSX = -84;
	private const float MATCH_BASEPROFILE_FRIEND_POSX = -135;
	private ELeaderBoardTitleRegionType m_RegionType; // 0x170
	private Dictionary<uint, GameObject> m_RankCupIcon; // 0x178
	private Dictionary<uint, string> m_RankBG; // 0x180
	private Dictionary<uint, string> m_RankBG_CSPeak; // 0x188
	private bool m_IsCsPeakRecord; // 0x190

	// Properties
	private bool IsFriendDailyLeaderBoard { get; }

	// Methods

	// RVA: 0x219A2C0 Offset: 0x219A2C0 VA: 0x219A2C0
	private bool get_IsFriendDailyLeaderBoard() { }

	// RVA: 0x219A3EC Offset: 0x219A3EC VA: 0x219A3EC
	public static ResourceID GetResourceID() { }

	// RVA: 0x219A498 Offset: 0x219A498 VA: 0x219A498 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x219AD2C Offset: 0x219AD2C VA: 0x219AD2C Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x219B09C Offset: 0x219B09C VA: 0x219B09C Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x219B2CC Offset: 0x219B2CC VA: 0x219B2CC Slot: 58
	public override void OnItemBtnClick2() { }

	// RVA: 0x219BBBC Offset: 0x219BBBC VA: 0x219BBBC Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x219AA9C Offset: 0x219AA9C VA: 0x219AA9C
	private void SetupDefaultStateOnInit() { }

	// RVA: 0x219AE90 Offset: 0x219AE90 VA: 0x219AE90
	private void SetItemData(LeaderBoardInfo info) { }

	// RVA: 0x219C4AC Offset: 0x219C4AC VA: 0x219C4AC
	private void SetRankUI() { }

	// RVA: 0x219D9EC Offset: 0x219D9EC VA: 0x219D9EC
	private int GetEasylistMaxCount() { }

	// RVA: 0x219E2D4 Offset: 0x219E2D4 VA: 0x219E2D4
	private void SetLimitedTimeRankFilterUI() { }

	// RVA: 0x219E3CC Offset: 0x219E3CC VA: 0x219E3CC
	private void SetCsPeakRecordUI() { }

	// RVA: 0x219E554 Offset: 0x219E554 VA: 0x219E554
	private void SetFriendRankFilterUI(bool isCsPeakRecord = false) { }

	// RVA: 0x219E8B8 Offset: 0x219E8B8 VA: 0x219E8B8
	private void SetNormalFriendRankUI() { }

	// RVA: 0x219EB1C Offset: 0x219EB1C VA: 0x219EB1C
	private void SetWeaponRankUI() { }

	// RVA: 0x219F39C Offset: 0x219F39C VA: 0x219F39C
	private void SetNextTargetButtonView() { }

	// RVA: 0x219F588 Offset: 0x219F588 VA: 0x219F588
	private void SetWeaponPowerValue() { }

	// RVA: 0x219BC48 Offset: 0x219BC48 VA: 0x219BC48
	private void SetMatchUI(JAOINJHFCPM matchMode) { }

	// RVA: 0x219C0A4 Offset: 0x219C0A4 VA: 0x219C0A4
	private void SetLimitedTimeRankUI() { }

	// RVA: 0x219BD9C Offset: 0x219BD9C VA: 0x219BD9C
	private void SetWeaponUI() { }

	// RVA: 0x219F898 Offset: 0x219F898 VA: 0x219F898
	private void SetPersonBaseProfile(Transform attachPoint, bool isHide = false) { }

	// RVA: 0x219F7C4 Offset: 0x219F7C4 VA: 0x219F7C4
	private void ChangeBaseProfileTransform(float posX) { }

	// RVA: 0x219FE98 Offset: 0x219FE98 VA: 0x219FE98
	private void SetLadderRankValue(JAOINJHFCPM ladderMatchType) { }

	// RVA: 0x21A0B40 Offset: 0x21A0B40 VA: 0x21A0B40
	private string FormatDailyDelta(int value) { }

	// RVA: 0x219B9A8 Offset: 0x219B9A8 VA: 0x219B9A8
	private bool isCurItemWeaponPower() { }

	// RVA: 0x21A0C40 Offset: 0x21A0C40 VA: 0x21A0C40
	private void OpenNextTartgetPopup(ulong leaderboardID) { }

	// RVA: 0x219BA14 Offset: 0x219BA14 VA: 0x219BA14
	private EventLogger.BriefBoxClickData GetBriefBoxClickData(ulong accountId) { }

	// RVA: 0x21A0A18 Offset: 0x21A0A18 VA: 0x21A0A18
	private uint GetLimitedRankScore() { }

	// RVA: 0x219DBD4 Offset: 0x219DBD4 VA: 0x219DBD4
	private bool CheckLeaderBoardCdt(UILabel label) { }

	// RVA: 0x21A0EE8 Offset: 0x21A0EE8 VA: 0x21A0EE8
	public void SetShowClosed(bool show) { }

	// RVA: 0x21A0F50 Offset: 0x21A0F50 VA: 0x21A0F50
	public void SetLadderType(LadderType ladderType) { }

	// RVA: 0x21A0FB8 Offset: 0x21A0FB8 VA: 0x21A0FB8
	public void SetRankLeaderBoardFilter(string filterType) { }

	// RVA: 0x21A1028 Offset: 0x21A1028 VA: 0x21A1028
	public void SetLimitedTimeRankGameMode(string gameMode) { }

	// RVA: 0x21A1110 Offset: 0x21A1110 VA: 0x21A1110
	public void SetWeaponID(uint selectedWeaponID) { }

	// RVA: 0x21A1178 Offset: 0x21A1178 VA: 0x21A1178
	public void SetRegionType(ELeaderBoardTitleRegionType regionType) { }

	// RVA: 0x21A11E0 Offset: 0x21A11E0 VA: 0x21A11E0
	public void SetLeaderBoardID(ulong leaderBoardID) { }

	// RVA: 0x21A1248 Offset: 0x21A1248 VA: 0x21A1248
	public void SetLeaderBoardType(int leaderBoardType) { }

	// RVA: 0x21A12B0 Offset: 0x21A12B0 VA: 0x21A12B0
	public void SetRankFormat(uint maxSize) { }

	// RVA: 0x21A1318 Offset: 0x21A1318 VA: 0x21A1318
	public void HideBG() { }

	// RVA: 0x21A1398 Offset: 0x21A1398 VA: 0x21A1398
	public void SetIsSelf(bool isSelf) { }

	// RVA: 0x21A1400 Offset: 0x21A1400 VA: 0x21A1400
	private void OnClickNextTarget() { }

	// RVA: 0x21A1684 Offset: 0x21A1684 VA: 0x21A1684
	private void OnClickGotoMode() { }

	// RVA: 0x21A2294 Offset: 0x21A2294 VA: 0x21A2294
	private void OnSeasonRefreshWeaponPowerValueBtnClick() { }

	// RVA: 0x21A2334 Offset: 0x21A2334 VA: 0x21A2334
	private void OnScrollToSelfBtnClick() { }

	// RVA: 0x219C1A8 Offset: 0x219C1A8 VA: 0x219C1A8
	public void SetSelfLocationBtnShow() { }

	// RVA: 0x21A25E8 Offset: 0x21A25E8 VA: 0x21A25E8 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x21A27EC Offset: 0x21A27EC VA: 0x21A27EC Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x21A28A8 Offset: 0x21A28A8 VA: 0x21A28A8
	public void .ctor() { }

	// RVA: 0x21A2A80 Offset: 0x21A2A80 VA: 0x21A2A80
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x21A2A88 Offset: 0x21A2A88 VA: 0x21A2A88
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x21A2A90 Offset: 0x21A2A90 VA: 0x21A2A90
	public void <>iFixBaseProxy_OnItemBtnClick2() { }

	// RVA: 0x21A2A98 Offset: 0x21A2A98 VA: 0x21A2A98
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EBriefBoxDetail_LeaderBoard // TypeDefIndex: 17282
{

	// Fields
	public int value__; // 0x0
	public const UILadderLeaderBoardItemController.EBriefBoxDetail_LeaderBoard None = 0;
	public const UILadderLeaderBoardItemController.EBriefBoxDetail_LeaderBoard BR = 1;
	public const UILadderLeaderBoardItemController.EBriefBoxDetail_LeaderBoard CS = 2;
	public const UILadderLeaderBoardItemController.EBriefBoxDetail_LeaderBoard Periodic = 3;
	public const UILadderLeaderBoardItemController.EBriefBoxDetail_LeaderBoard CsPeak = 4;
}
