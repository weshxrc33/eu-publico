// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelHuntingGround : UIBaseModel // TypeDefIndex: 26167
{

	// Fields
	public const uint PropID_TalentUpdate = 2;
	public const uint PropID_TokenUpdate = 4;
	public const uint PropID_AllInfoReceived = 8;
	public const uint PropID_PVELeaderBoardSetting = 16;
	public const uint PropID_TalentAward = 32;
	public const uint PropID_DifficultyAward = 64;
	public const uint PropID_GetPveRankResult = 128;
	private bool m_HasPveInfo; // 0x1C
	private bool m_HasLeaderBoardSetting; // 0x1D
	private bool m_HasPveSetting; // 0x1E
	private bool m_IsRequestingPveSetting; // 0x1F
	public const uint PVE_Infinite_Difficulty = 99;
	[CompilerGenerated]
	private bool <IsShowLobbyRedTips>k__BackingField; // 0x20
	[CompilerGenerated]
	private bool <IsShowTalentRedTips>k__BackingField; // 0x21
	private readonly uint[] PVE_MODE; // 0x28
	private List<PVEDifficultyAttributeRuleDesc> m_PVEDifficultyAttributeRules; // 0x30
	private List<PVELeaderboardRewardDesc> m_PVELeaderboardRewardDescList; // 0x38
	private Dictionary<uint, List<PVELobbyInfoDesc>> m_PVELobbySettingDic; // 0x40
	private Dictionary<uint, PVEChapterInfoDesc> m_PVEChapterSettings; // 0x48
	private Dictionary<uint, UIModelHuntingGround.PVEGameModeInfo> m_PveGameModeInfoDic; // 0x50
	private HashSet<uint> m_UnlockTalentSet; // 0x58
	private HashSet<uint> m_HighestLevelUnlockTalentSet; // 0x60
	private uint m_PVEInfiniteClaimedAwardRound; // 0x68
	private HashSet<uint> m_HGSnowRewardHistorySet; // 0x70
	private Dictionary<uint, uint> m_HGSnowDifficultyMaxRound; // 0x78
	private bool m_HasTalentDailyReward; // 0x80
	private uint m_CurPveTimeLimitDifficulty; // 0x84
	private uint m_CurPveTimeLimitGameMode; // 0x88
	private CSGetPVELeaderboardPositionsRes m_LastSeasonRankData; // 0x90
	private uint m_CurGroupDifficulty; // 0x98
	[CompilerGenerated]
	private MapModeData <SelectedMapMode>k__BackingField; // 0xA0
	private CSGetAccountAllPVEInfoRes m_AllPveInfo; // 0xA8
	public static readonly string PlayerPresKey_MyRank; // 0x0
	public static readonly string PlayerPresKey_HigherRankFriends; // 0x8
	public static readonly string PlayerPresKey_IsPlayUnlockDifficultyAnim; // 0x10
	public static readonly string PlayerPresKey_PVENewbie; // 0x18
	private const uint MapDifficultyStep = 1000;
	public uint SelectedChapterId; // 0xB0
	[CompilerGenerated]
	private EMapDifficulty <UnlockDifficulty>k__BackingField; // 0xB4
	private int m_tokenNum; // 0xB8
	[CompilerGenerated]
	private uint <TokenId>k__BackingField; // 0xBC
	private int m_ShopTokenNum; // 0xC0
	public const uint CurShopTokenId = 271644350;
	public const uint PreShopTokenId = 278520510;
	private ResourceID[] m_HGSnowLobbyUIResourceIds; // 0xC8

	// Properties
	public bool IsShowLobbyRedTips { get; set; }
	public bool IsShowTalentRedTips { get; set; }
	private bool HasAllInfoAndSetting { get; }
	public uint CurPveTimeLimitDifficulty { get; }
	public uint CurPveTimeLimitGameMode { get; }
	public CSGetPVELeaderboardPositionsRes LastSeasonRankData { get; }
	public MapModeData SelectedMapMode { get; set; }
	public EMapDifficulty UnlockDifficulty { get; set; }
	public bool CanChooseDifficulty { get; }
	public uint TokenId { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4908BC0 Offset: 0x4908BC0 VA: 0x4908BC0
	public bool get_IsShowLobbyRedTips() { }

	[CompilerGenerated]
	// RVA: 0x4908BC8 Offset: 0x4908BC8 VA: 0x4908BC8
	private void set_IsShowLobbyRedTips(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4908BD0 Offset: 0x4908BD0 VA: 0x4908BD0
	public bool get_IsShowTalentRedTips() { }

	[CompilerGenerated]
	// RVA: 0x4908BD8 Offset: 0x4908BD8 VA: 0x4908BD8
	private void set_IsShowTalentRedTips(bool value) { }

	// RVA: 0x4908BE0 Offset: 0x4908BE0 VA: 0x4908BE0
	private bool get_HasAllInfoAndSetting() { }

	// RVA: 0x4908C68 Offset: 0x4908C68 VA: 0x4908C68
	public uint get_CurPveTimeLimitDifficulty() { }

	// RVA: 0x4908CC8 Offset: 0x4908CC8 VA: 0x4908CC8
	public uint get_CurPveTimeLimitGameMode() { }

	// RVA: 0x4908D20 Offset: 0x4908D20 VA: 0x4908D20
	public CSGetPVELeaderboardPositionsRes get_LastSeasonRankData() { }

	[CompilerGenerated]
	// RVA: 0x4908D80 Offset: 0x4908D80 VA: 0x4908D80
	public MapModeData get_SelectedMapMode() { }

	[CompilerGenerated]
	// RVA: 0x4908D88 Offset: 0x4908D88 VA: 0x4908D88
	public void set_SelectedMapMode(MapModeData value) { }

	// RVA: 0x4908D90 Offset: 0x4908D90 VA: 0x4908D90 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4908DF0 Offset: 0x4908DF0 VA: 0x4908DF0
	public MapModeData GetChapterDefaultMapModeData(uint chapterId) { }

	// RVA: 0x4908F5C Offset: 0x4908F5C VA: 0x4908F5C
	public MapModeData GetPVEMapModeDataByGameModeAndDifficulty(uint gamemode, uint difficulty = 0) { }

	// RVA: 0x49091A8 Offset: 0x49091A8 VA: 0x49091A8
	public List<UIModelHuntingGround.HuntingGroundMissionData> GetHuntingGroundMissionDatasListByGameMode(uint gameMode) { }

	// RVA: 0x49093E0 Offset: 0x49093E0 VA: 0x49093E0
	public UIModelHuntingGround.HuntingGroundMissionData GetHuntingGroundMissionDataByModeAndDifficuty(uint gameMode, uint difficuty) { }

	// RVA: 0x4909634 Offset: 0x4909634 VA: 0x4909634
	public UIModelHuntingGround.EAwardState GetAwardState(UIModelHuntingGround.HuntingGroundMissionData missionData) { }

	// RVA: 0x4909854 Offset: 0x4909854 VA: 0x4909854
	public List<UIModelHuntingGround.HgSnowLeaderboardBubble> GetRankChangeBubbleAccountList(out bool isContainsLocalPlayer) { }

	// RVA: 0x490A1B0 Offset: 0x490A1B0 VA: 0x490A1B0
	public bool CheckIsPlayUnlockDifficultyAnim(uint gamemode, uint difficulty) { }

	// RVA: 0x490A458 Offset: 0x490A458 VA: 0x490A458
	public void RecordPlayUnlockDifficultyAnim(uint gamemode, uint difficulty) { }

	// RVA: 0x490A594 Offset: 0x490A594 VA: 0x490A594
	private bool HasTalentItemAbleToUnlock() { }

	// RVA: 0x490AA54 Offset: 0x490AA54 VA: 0x490AA54
	public int GetNextUnlockTalentGroupIndex() { }

	// RVA: 0x490A7A8 Offset: 0x490A7A8 VA: 0x490A7A8
	public bool CheckIsTalentGroupAbleToUnlock(uint talentGroup) { }

	// RVA: 0x490AE70 Offset: 0x490AE70 VA: 0x490AE70
	private void RefreshRedTips() { }

	// RVA: 0x490AF88 Offset: 0x490AF88 VA: 0x490AF88
	public void SetPveNewbie() { }

	// RVA: 0x490B098 Offset: 0x490B098 VA: 0x490B098
	public uint GetMapDifficultyByGameMode(uint gameMode) { }

	// RVA: 0x490B10C Offset: 0x490B10C VA: 0x490B10C
	private void CloseMainUI() { }

	// RVA: 0x490B288 Offset: 0x490B288 VA: 0x490B288
	public void ResetCurGroupDifficulty() { }

	// RVA: 0x490B2E0 Offset: 0x490B2E0 VA: 0x490B2E0
	public void SetMapDifficultyByGameModeAndDiff(uint gameMode, uint difficulty, bool isGroupInfoUpdate) { }

	// RVA: 0x490B4C0 Offset: 0x490B4C0 VA: 0x490B4C0
	public int GetTreeNodeCountByIndex(int index) { }

	// RVA: 0x490AD90 Offset: 0x490AD90 VA: 0x490AD90
	public List<uint> GetTalentListByGroup(uint talentGroup) { }

	// RVA: 0x490ACFC Offset: 0x490ACFC VA: 0x490ACFC
	public List<uint> GetTalentGroupList() { }

	// RVA: 0x490B5EC Offset: 0x490B5EC VA: 0x490B5EC
	public uint GetCurUnlockTalentCount() { }

	// RVA: 0x490B7A8 Offset: 0x490B7A8 VA: 0x490B7A8
	public PVETalentConifgData GetTalentConfigById(uint talentId) { }

	// RVA: 0x490B854 Offset: 0x490B854 VA: 0x490B854
	private List<PVELobbyInfoDesc> GetPVELobbyInfoDescListByGameMode(uint gameMode) { }

	// RVA: 0x490B910 Offset: 0x490B910 VA: 0x490B910
	public bool CheckIsPveGameMode(uint gameMode) { }

	// RVA: 0x49097E8 Offset: 0x49097E8 VA: 0x49097E8
	public bool CheckIsPveNormalOrTimeLimitMode(uint gameMode) { }

	// RVA: 0x490B9AC Offset: 0x490B9AC VA: 0x490B9AC
	public void ClearAllPveMapDifficulty() { }

	[CompilerGenerated]
	// RVA: 0x490BB60 Offset: 0x490BB60 VA: 0x490BB60
	public EMapDifficulty get_UnlockDifficulty() { }

	[CompilerGenerated]
	// RVA: 0x490BB68 Offset: 0x490BB68 VA: 0x490BB68
	private void set_UnlockDifficulty(EMapDifficulty value) { }

	// RVA: 0x490BB70 Offset: 0x490BB70 VA: 0x490BB70
	public bool CheckIsGroupDifficultyUnlock(uint difficulty) { }

	// RVA: 0x490C0FC Offset: 0x490C0FC VA: 0x490C0FC
	public uint GetGroupHighestUnlockDifficulty() { }

	// RVA: 0x490C4E0 Offset: 0x490C4E0 VA: 0x490C4E0
	public bool get_CanChooseDifficulty() { }

	// RVA: 0x490A328 Offset: 0x490A328 VA: 0x490A328
	public PVELobbyInfoDesc GetPveLobbyDescByGameModeAndDifficulty(uint gameMode, uint difficulty) { }

	// RVA: 0x490C5AC Offset: 0x490C5AC VA: 0x490C5AC
	public uint GetRealDifficulty(uint difficulty) { }

	// RVA: 0x490C620 Offset: 0x490C620 VA: 0x490C620
	public bool IsPveTimeLimitDifficulty(uint difficulty) { }

	// RVA: 0x4908E98 Offset: 0x4908E98 VA: 0x4908E98
	public PVEChapterInfoDesc GetChapterDescById(uint id) { }

	// RVA: 0x490C6A4 Offset: 0x490C6A4 VA: 0x490C6A4
	public List<uint> GetGetChapterIds() { }

	// RVA: 0x490C9A4 Offset: 0x490C9A4 VA: 0x490C9A4
	public void RefreshHgSnowTimeLimitDifficulty() { }

	// RVA: 0x490CC4C Offset: 0x490CC4C VA: 0x490CC4C Slot: 4
	public override void Init() { }

	// RVA: 0x490CCF4 Offset: 0x490CCF4 VA: 0x490CCF4 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x490A974 Offset: 0x490A974 VA: 0x490A974
	public bool IsTalentUnlock(uint talentId) { }

	// RVA: 0x490CFD4 Offset: 0x490CFD4 VA: 0x490CFD4
	public List<uint> GetHighestLevelUnlockTalentList() { }

	// RVA: 0x490D120 Offset: 0x490D120 VA: 0x490D120
	private void UpdateTalentData(CSGetAccountAllPVEInfoRes data) { }

	// RVA: 0x490D314 Offset: 0x490D314 VA: 0x490D314
	private int CompareHighestLevelUnlockTalent(uint id1, uint id2) { }

	// RVA: 0x490D3F8 Offset: 0x490D3F8 VA: 0x490D3F8
	private List<UIModelHuntingGround.HuntingGroundMissionData> GetPveMissionDataListByHGRecord(List<HuntingGroundLikePVERecords> hgRecords, uint[] unlockedDifficulty, uint gameMode) { }

	// RVA: 0x490DCC0 Offset: 0x490DCC0 VA: 0x490DCC0
	private void InitMissionDataDesc(UIModelHuntingGround.HuntingGroundMissionData missionData, PVELobbyInfoDesc pveLobbyInfoDesc) { }

	// RVA: 0x490DE10 Offset: 0x490DE10 VA: 0x490DE10
	private void UpdatePVEModeInfo() { }

	// RVA: 0x490DFB4 Offset: 0x490DFB4 VA: 0x490DFB4
	private void UpdateAwardHistory(CSGetAccountAllPVEInfoRes data) { }

	// RVA: 0x4909224 Offset: 0x4909224 VA: 0x4909224
	private UIModelHuntingGround.PVEGameModeInfo GetPVEGameModeInfoByMode(uint gameMode, bool needInitIfEmpty = false) { }

	// RVA: 0x490E4B0 Offset: 0x490E4B0 VA: 0x490E4B0
	public void UpdateLocalPlayerMissionData(GroupMemberInfo myInfo) { }

	// RVA: 0x490E7F0 Offset: 0x490E7F0 VA: 0x490E7F0
	public int GetTokenCount() { }

	[CompilerGenerated]
	// RVA: 0x490E850 Offset: 0x490E850 VA: 0x490E850
	public uint get_TokenId() { }

	[CompilerGenerated]
	// RVA: 0x490E858 Offset: 0x490E858 VA: 0x490E858
	private void set_TokenId(uint value) { }

	// RVA: 0x490E860 Offset: 0x490E860 VA: 0x490E860
	public int GetShopTokenCount() { }

	// RVA: 0x490E8C0 Offset: 0x490E8C0 VA: 0x490E8C0
	public void OnBackpackChanged() { }

	// RVA: 0x490EA04 Offset: 0x490EA04 VA: 0x490EA04
	public bool NeedDownloadHGSnowLobbyUIResource() { }

	// RVA: 0x490EAA0 Offset: 0x490EAA0 VA: 0x490EAA0
	public bool CanChangeAutoMatch() { }

	// RVA: 0x490EBC4 Offset: 0x490EBC4 VA: 0x490EBC4
	public PVEDifficultyAttributeConfigData GetTopSpeedBuff() { }

	// RVA: 0x490EC7C Offset: 0x490EC7C VA: 0x490EC7C
	public uint GetLeaderBoardMainType(PVEDifficultyAttributeRuleDesc desc) { }

	// RVA: 0x490D9F4 Offset: 0x490D9F4 VA: 0x490D9F4
	public PVEDifficultyAttributeRuleDesc GetTopSpeedRuleByCurrentTime(NDBAPALGBFN mode, uint difficulty) { }

	// RVA: 0x490ED10 Offset: 0x490ED10 VA: 0x490ED10
	public List<PVELeaderboardRewardDesc> GetPVELeaderboardRewardListById(uint leaderboardId) { }

	// RVA: 0x490F00C Offset: 0x490F00C VA: 0x490F00C
	public PVELeaderboardRewardDesc GetPVELeaderboardRewardByIdAndRank(uint leaderboardId, uint rank) { }

	// RVA: 0x490F1E4 Offset: 0x490F1E4 VA: 0x490F1E4
	private void OnGroupDifficultyUpdated(uint gamemode, uint difficulty) { }

	// RVA: 0x490CF6C Offset: 0x490CF6C VA: 0x490CF6C
	public void ResetLastSeasonRankData() { }

	// RVA: 0x490F270 Offset: 0x490F270 VA: 0x490F270
	public void RequestGetPVESetting() { }

	// RVA: 0x490F460 Offset: 0x490F460 VA: 0x490F460
	public void RequestAllPVEMessage(uint httpOption = 0, bool isGroupChange = false, uint gamemode = 0, uint difficulty = 0) { }

	// RVA: 0x490F514 Offset: 0x490F514 VA: 0x490F514
	public void GetPVELeaderboardSettingRes(uint httpOption = 0) { }

	// RVA: 0x490F778 Offset: 0x490F778 VA: 0x490F778
	private void RequestPVEInfo(uint httpOption, bool isGroupChange = false, uint gamemode = 0, uint difficulty = 0) { }

	// RVA: 0x490FB28 Offset: 0x490FB28 VA: 0x490FB28
	public void RequestLastSeasonPVELeaderboardRank() { }

	// RVA: 0x490FD98 Offset: 0x490FD98 VA: 0x490FD98
	public void RequestGetPVEAward(uint gamemode, uint difficulty, uint round) { }

	// RVA: 0x4910010 Offset: 0x4910010 VA: 0x4910010
	public void RequestUpdateTalent(uint talentId) { }

	// RVA: 0x491029C Offset: 0x491029C VA: 0x491029C
	public void RequestGetPVETalentReward() { }

	// RVA: 0x4910488 Offset: 0x4910488 VA: 0x4910488
	public void .ctor() { }

	// RVA: 0x491081C Offset: 0x491081C VA: 0x491081C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x4910908 Offset: 0x4910908 VA: 0x4910908
	private bool <CanChangeAutoMatch>b__125_0(UIModelHuntingGround.HuntingGroundMissionData value) { }

	[CompilerGenerated]
	// RVA: 0x4910994 Offset: 0x4910994 VA: 0x4910994
	private void <RequestGetPVESetting>b__133_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x49110A8 Offset: 0x49110A8 VA: 0x49110A8
	private void <GetPVELeaderboardSettingRes>b__135_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x49111BC Offset: 0x49111BC VA: 0x49111BC
	private void <RequestLastSeasonPVELeaderboardRank>b__137_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x49112A8 Offset: 0x49112A8 VA: 0x49112A8
	private void <RequestGetPVETalentReward>b__140_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x49114D4 Offset: 0x49114D4 VA: 0x49114D4
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x49114DC Offset: 0x49114DC VA: 0x49114DC
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class HgSnowLeaderboardBubble // TypeDefIndex: 26156
{

	// Fields
	public LeaderBoardInfo Info; // 0x10
	public int deltaRank; // 0x18

	// Methods

	// RVA: 0x490A1A0 Offset: 0x490A1A0 VA: 0x490A1A0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EAwardState // TypeDefIndex: 26157
{

	// Fields
	public int value__; // 0x0
	public const UIModelHuntingGround.EAwardState Lock = 0;
	public const UIModelHuntingGround.EAwardState Claimable = 1;
	public const UIModelHuntingGround.EAwardState Claimed = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PVEGameModeInfo // TypeDefIndex: 26158
{

	// Fields
	public uint SelectedMapDifficulty; // 0x10
	public uint GameMode; // 0x14
	public uint[] UnlockedDifficulty; // 0x18
	public List<UIModelHuntingGround.HuntingGroundMissionData> HgMissionDataList; // 0x20

	// Methods

	// RVA: 0x490E424 Offset: 0x490E424 VA: 0x490E424
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class HuntingGroundMissionData // TypeDefIndex: 26159
{

	// Fields
	public bool IsLimitedTime; // 0x10
	public uint SortId; // 0x14
	public uint PassCount; // 0x18
	public uint GameMode; // 0x1C
	public long Duration; // 0x20
	public uint Damage; // 0x28
	public uint Difficulty; // 0x2C
	public string WorkshopCode; // 0x30
	public bool IsUnlock; // 0x38
	public string DifficultyName; // 0x40
	public string DifficultyCdn; // 0x48
	public string DifficultyLockCdn; // 0x50
	public string[] DifficultyDataType; // 0x58
	public AwardDesc Award; // 0x60

	// Methods

	// RVA: 0x490DC18 Offset: 0x490DC18 VA: 0x490DC18
	public void SetIsUnlockByDifficulty(uint[] UnlockedDifficyltyArray) { }

	// RVA: 0x490DC10 Offset: 0x490DC10 VA: 0x490DC10
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26160
{

	// Fields
	public static readonly UIModelHuntingGround.<>c <>9; // 0x0
	public static Comparison<UIModelHuntingGround.HuntingGroundMissionData> <>9__106_0; // 0x8
	public static Converter<Item, CommonRewardItemInfo> <>9__138_1; // 0x10
	public static Converter<Item, CommonRewardItemInfo> <>9__140_1; // 0x18

	// Methods

	// RVA: 0x49114E4 Offset: 0x49114E4 VA: 0x49114E4
	private static void .cctor() { }

	// RVA: 0x4911548 Offset: 0x4911548 VA: 0x4911548
	public void .ctor() { }

	// RVA: 0x4911550 Offset: 0x4911550 VA: 0x4911550
	internal int <GetPveMissionDataListByHGRecord>b__106_0(UIModelHuntingGround.HuntingGroundMissionData a, UIModelHuntingGround.HuntingGroundMissionData b) { }

	// RVA: 0x491157C Offset: 0x491157C VA: 0x491157C
	internal CommonRewardItemInfo <RequestGetPVEAward>b__138_1(Item item) { }

	// RVA: 0x4911588 Offset: 0x4911588 VA: 0x4911588
	internal CommonRewardItemInfo <RequestGetPVETalentReward>b__140_1(Item item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass136_0 // TypeDefIndex: 26161
{

	// Fields
	public UIModelHuntingGround <>4__this; // 0x10
	public bool isGroupChange; // 0x18
	public uint gamemode; // 0x1C
	public uint difficulty; // 0x20

	// Methods

	// RVA: 0x490FB20 Offset: 0x490FB20 VA: 0x490FB20
	public void .ctor() { }

	// RVA: 0x4911594 Offset: 0x4911594 VA: 0x4911594
	internal void <RequestPVEInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass138_0 // TypeDefIndex: 26162
{

	// Fields
	public UIModelHuntingGround <>4__this; // 0x10
	public uint gamemode; // 0x18
	public uint difficulty; // 0x1C
	public uint round; // 0x20

	// Methods

	// RVA: 0x4910008 Offset: 0x4910008 VA: 0x4910008
	public void .ctor() { }

	// RVA: 0x49117B4 Offset: 0x49117B4 VA: 0x49117B4
	internal void <RequestGetPVEAward>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass139_0 // TypeDefIndex: 26163
{

	// Fields
	public uint talentId; // 0x10
	public UIModelHuntingGround <>4__this; // 0x18

	// Methods

	// RVA: 0x4910294 Offset: 0x4910294 VA: 0x4910294
	public void .ctor() { }

	// RVA: 0x4911B5C Offset: 0x4911B5C VA: 0x4911B5C
	internal void <RequestUpdateTalent>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass65_0 // TypeDefIndex: 26164
{

	// Fields
	public LeaderBoardInfo data; // 0x10

	// Methods

	// RVA: 0x490A1A8 Offset: 0x490A1A8 VA: 0x490A1A8
	public void .ctor() { }

	// RVA: 0x4911E04 Offset: 0x4911E04 VA: 0x4911E04
	internal bool <GetRankChangeBubbleAccountList>b__0(ulong value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass90_0 // TypeDefIndex: 26165
{

	// Fields
	public uint gameMode; // 0x10
	public Predicate<HuntingGroundLikePVEInfo> <>9__0; // 0x18

	// Methods

	// RVA: 0x490C0F4 Offset: 0x490C0F4 VA: 0x490C0F4
	public void .ctor() { }

	// RVA: 0x4911E28 Offset: 0x4911E28 VA: 0x4911E28
	internal bool <CheckIsGroupDifficultyUnlock>b__0(HuntingGroundLikePVEInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass91_0 // TypeDefIndex: 26166
{

	// Fields
	public uint gameMode; // 0x10
	public Predicate<HuntingGroundLikePVEInfo> <>9__0; // 0x18

	// Methods

	// RVA: 0x490C4D8 Offset: 0x490C4D8 VA: 0x490C4D8
	public void .ctor() { }

	// RVA: 0x4911E4C Offset: 0x4911E4C VA: 0x4911E4C
	internal bool <GetGroupHighestUnlockDifficulty>b__0(HuntingGroundLikePVEInfo x) { }
}
