// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelAchievement : UIBaseModel // TypeDefIndex: 25230
{

	// Fields
	public const uint EGG_ACHIEVEMENT_SUB_TYPE = 29;
	public const uint BIG_EVENT_ACHIEVEMENT_SUB_TYPE_ALL = 60;
	public const uint BIG_EVENT_ACHIEVEMENT_SUB_TYPE_IP = 69;
	private bool m_HasDesc; // 0x1C
	private bool m_HasInfo; // 0x1D
	private Dictionary<uint, AchievementEntryInfo> m_EntryInfoDict; // 0x20
	private Dictionary<uint, AchievementStats> m_StatsInfoDict; // 0x28
	private Dictionary<uint, List<AchievementEntryDesc>> m_EntryDescListDict; // 0x30
	private Dictionary<uint, List<AchievementConfigDesc>> m_ConfigDescDict; // 0x38
	private Dictionary<uint, AchievementSeasonYearDesc> m_PastSeasonYearDescDict; // 0x40
	private AchievementSeasonYearDesc m_CurSeasonYearDesc; // 0x48
	private List<AchievementSpecialPageDesc> m_SpecialPageConfigList; // 0x50
	private Dictionary<uint, List<AchStatistics>> m_AchStatisticsInfoDict; // 0x58
	private Dictionary<uint, uint> m_AllRarityCompletedCount; // 0x60
	private Dictionary<uint, AchievementTypeData> m_AchievementStateConfigDict; // 0x68
	private List<uint> m_CompletedAndUnpopedEntryIDList; // 0x70
	private List<uint> m_CacheSortAchievementIdList; // 0x78
	private Dictionary<uint, uint> m_NewCompletedEntryLevelFlagDict; // 0x80
	private HashSet<uint> m_NewCompletedEntrySet; // 0x88
	private ulong m_LastRequestInfoTimeStamp; // 0x90
	private const ulong REQUEST_INFO_CD = 3600;
	private bool m_IsRequestingDesc; // 0x98
	private bool m_IsRequestingInfo; // 0x99
	private bool m_IsRequestingClaimAchievementTypeAward; // 0x9A
	private bool m_IsRequestingClaimAchievementEntryAward; // 0x9B
	private int m_TipsNum; // 0x9C
	private List<AchievementUpdateNtf> m_AchievementUpdateNtfList; // 0xA0
	private List<int> m_CanClaimCategoryAwardList; // 0xA8
	private Dictionary<uint, AchievementEntryDesc> m_CanClaimAchievementAwardDict; // 0xB0
	private List<AchievementUpdateNtf> m_CacheSyncHistoryTcpInfoList; // 0xB8
	private Dictionary<uint, ResourceID> m_AchievementUIFXTypeDict; // 0xC0
	private Dictionary<uint, AchievementsRankConfig> m_AchievementsRankConfigDict; // 0xC8
	private List<uint> m_AchievementsRankConfigPercentageList; // 0xD0
	public const uint PropID_Desc_Update = 2;
	public const uint PropID_Info_Update = 4;
	public const uint PropID_Claime_Entry_Award = 8;
	public const uint PropID_Claime_Stats_Award = 16;
	public const uint PropID_Update_AchStatisticsInfo = 32;

	// Properties
	public AchievementSeasonYearDesc CurSeasonYearDesc { get; }
	public List<uint> CompletedAndUnpopedEntryIDList { get; set; }
	public List<int> CanClaimCategoryAwardList { get; }
	public Dictionary<uint, AchievementEntryDesc> CanClaimAchievementAwardDict { get; }
	public Dictionary<uint, ResourceID> AchievementUIFXTypeDict { get; }

	// Methods

	// RVA: 0x45E32D0 Offset: 0x45E32D0 VA: 0x45E32D0
	public AchievementSeasonYearDesc get_CurSeasonYearDesc() { }

	// RVA: 0x45E3328 Offset: 0x45E3328 VA: 0x45E3328
	public List<uint> get_CompletedAndUnpopedEntryIDList() { }

	// RVA: 0x45E3380 Offset: 0x45E3380 VA: 0x45E3380
	public void set_CompletedAndUnpopedEntryIDList(List<uint> value) { }

	// RVA: 0x45E33F0 Offset: 0x45E33F0 VA: 0x45E33F0
	public List<int> get_CanClaimCategoryAwardList() { }

	// RVA: 0x45E3448 Offset: 0x45E3448 VA: 0x45E3448
	public Dictionary<uint, AchievementEntryDesc> get_CanClaimAchievementAwardDict() { }

	// RVA: 0x45E34A0 Offset: 0x45E34A0 VA: 0x45E34A0
	public Dictionary<uint, ResourceID> get_AchievementUIFXTypeDict() { }

	// RVA: 0x45E34F8 Offset: 0x45E34F8 VA: 0x45E34F8 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x45E3558 Offset: 0x45E3558 VA: 0x45E3558 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x45E3AF0 Offset: 0x45E3AF0 VA: 0x45E3AF0 Slot: 4
	public override void Init() { }

	// RVA: 0x45E35F8 Offset: 0x45E35F8 VA: 0x45E35F8
	private void ClearDescData() { }

	// RVA: 0x45E371C Offset: 0x45E371C VA: 0x45E371C
	private void ClearInfoData() { }

	// RVA: 0x45E3A60 Offset: 0x45E3A60 VA: 0x45E3A60
	private void ClearAchStatisticsInfoData() { }

	// RVA: 0x45E3908 Offset: 0x45E3908 VA: 0x45E3908
	public void ClearTipBoxData() { }

	// RVA: 0x45E3DCC Offset: 0x45E3DCC VA: 0x45E3DCC
	private void InitDesc(CSGetAllAchievementDescRes desc) { }

	// RVA: 0x45E4558 Offset: 0x45E4558 VA: 0x45E4558
	private void InitSeasonYearDesc(List<AchievementSeasonYearDesc> desc) { }

	// RVA: 0x45E4728 Offset: 0x45E4728 VA: 0x45E4728
	private void InitSpecialPageDesc(List<AchievementSpecialPageDesc> desc) { }

	// RVA: 0x45E49C0 Offset: 0x45E49C0 VA: 0x45E49C0
	private void InitInfo(CSGetAccountAchievementInfoRes info) { }

	// RVA: 0x45E5558 Offset: 0x45E5558 VA: 0x45E5558
	private void RefreshFriendsAchStatisticsInfo(CSGetFriendsAchStatisticsRes info, uint achId) { }

	// RVA: 0x45E60B0 Offset: 0x45E60B0 VA: 0x45E60B0
	private EAchievement.Type GetAchievementType(uint achievementId) { }

	// RVA: 0x45E6260 Offset: 0x45E6260 VA: 0x45E6260
	private int CompareEntryIdByDesc(AchievementEntryDesc curDesc, AchievementEntryDesc nextDesc) { }

	// RVA: 0x45E62E4 Offset: 0x45E62E4 VA: 0x45E62E4
	private int CompareEntryLevel(AchievementEntryDesc curEntryDesc, AchievementEntryDesc nextEntryDesc) { }

	// RVA: 0x45E6368 Offset: 0x45E6368 VA: 0x45E6368
	private int CompareAllEntryId(uint curID, uint nextID) { }

	// RVA: 0x45E6710 Offset: 0x45E6710 VA: 0x45E6710
	private int CompareCompletedEntryId(uint curID, uint nextID) { }

	// RVA: 0x45E68B0 Offset: 0x45E68B0 VA: 0x45E68B0
	private int CompareCompleteSoonEntryId(uint curId, uint nextId) { }

	// RVA: 0x45E692C Offset: 0x45E692C VA: 0x45E692C
	private int CompareIncompletedEntryId(uint curID, uint nextID) { }

	// RVA: 0x45E6C20 Offset: 0x45E6C20 VA: 0x45E6C20
	private int CompareCompletedAndUnpopedEntryID(uint curID, uint nextID) { }

	// RVA: 0x45E6D6C Offset: 0x45E6D6C VA: 0x45E6D6C
	private int CompareStatsConfig(AchievementConfigDesc curConfigDesc, AchievementConfigDesc nextConfigDesc) { }

	// RVA: 0x45E5130 Offset: 0x45E5130 VA: 0x45E5130
	private bool IsAchievementValid(uint achievementId) { }

	// RVA: 0x45E6E18 Offset: 0x45E6E18 VA: 0x45E6E18
	private void AddNewCompletedEntryFlag(uint entryId, uint level) { }

	// RVA: 0x45E6F6C Offset: 0x45E6F6C VA: 0x45E6F6C
	private void UpdateEntryInfo(List<AchievementEntryUpdateInfo> entryInfoList) { }

	// RVA: 0x45E7AF4 Offset: 0x45E7AF4 VA: 0x45E7AF4
	private void UpdateStatsInfo(List<AchievementStatsUpdateInfo> statsInfoList) { }

	// RVA: 0x45E7EE0 Offset: 0x45E7EE0 VA: 0x45E7EE0
	private bool IsAchievementCompleteSoon(uint achievementId) { }

	// RVA: 0x45E813C Offset: 0x45E813C VA: 0x45E813C
	public AchievementTypeData GetAchievementTypeData(EAchievement.Type type) { }

	// RVA: 0x45E81F8 Offset: 0x45E81F8 VA: 0x45E81F8
	public bool IsEggAchievement(uint achievementId) { }

	// RVA: 0x45E8274 Offset: 0x45E8274 VA: 0x45E8274
	public bool IsSpecialPageEggAchievement(uint achievementId) { }

	// RVA: 0x45E79B4 Offset: 0x45E79B4 VA: 0x45E79B4
	public bool IsAchievementCompleted(uint achievementId) { }

	// RVA: 0x45E662C Offset: 0x45E662C VA: 0x45E662C
	public uint GetAchievementLevel(uint achievementId) { }

	// RVA: 0x45E83E0 Offset: 0x45E83E0 VA: 0x45E83E0
	public uint GetBigEventAchievementSubTypeId(uint bigEventAchievementId) { }

	// RVA: 0x45E6124 Offset: 0x45E6124 VA: 0x45E6124
	public AchievementEntryDesc GetEntryDescByIdAndLevel(uint id, uint level) { }

	// RVA: 0x45E5FF4 Offset: 0x45E5FF4 VA: 0x45E5FF4
	public List<AchievementEntryDesc> GetEntryDescListById(uint id) { }

	// RVA: 0x45E6B64 Offset: 0x45E6B64 VA: 0x45E6B64
	public AchievementEntryInfo GetEntryInfoById(uint id) { }

	// RVA: 0x45E8454 Offset: 0x45E8454 VA: 0x45E8454
	public AchievementStats GetStatsInfoByType(EAchievement.Type type) { }

	// RVA: 0x45E8510 Offset: 0x45E8510 VA: 0x45E8510
	public List<uint> GetAchievementPastSeasonYear() { }

	// RVA: 0x45E85F0 Offset: 0x45E85F0 VA: 0x45E85F0
	public AchievementSeasonYearDesc GetAchievementPastSeasonYearDesc(uint seasonYear) { }

	// RVA: 0x45E86D0 Offset: 0x45E86D0 VA: 0x45E86D0
	public uint GetCanClaimCategoryId() { }

	// RVA: 0x45E8854 Offset: 0x45E8854 VA: 0x45E8854
	public uint GetCanClaimAchievementId() { }

	// RVA: 0x45E64E0 Offset: 0x45E64E0 VA: 0x45E64E0
	public bool IsActiveEvent(uint achievementId) { }

	// RVA: 0x45E8B38 Offset: 0x45E8B38 VA: 0x45E8B38
	public bool IsAchievementInOpenTime(uint achievementId) { }

	// RVA: 0x45E8C24 Offset: 0x45E8C24 VA: 0x45E8C24
	public AchievementSpecialPageDesc GetSpecialPageDescByPageId(uint pageId) { }

	// RVA: 0x45E8D50 Offset: 0x45E8D50 VA: 0x45E8D50
	public uint GetSpecialPageActivityId(uint pageId) { }

	// RVA: 0x45E8DC0 Offset: 0x45E8DC0 VA: 0x45E8DC0
	public ClientActivityDesc GetSpecialPageActivityDesc(uint pageId) { }

	// RVA: 0x45E8EEC Offset: 0x45E8EEC VA: 0x45E8EEC
	public List<AwardDesc> GetSpecialPageActivityAwards(uint pageId) { }

	// RVA: 0x45E914C Offset: 0x45E914C VA: 0x45E914C
	public ActivityClientInfo GetSpecialPageActivityInfo(uint pageId) { }

	// RVA: 0x45E9278 Offset: 0x45E9278 VA: 0x45E9278
	public bool IsSpecialPageActivityClaimable(uint pageId) { }

	// RVA: 0x45E92F0 Offset: 0x45E92F0 VA: 0x45E92F0
	public bool IsSpecialPageActivityClaimed(uint pageId) { }

	// RVA: 0x45E9368 Offset: 0x45E9368 VA: 0x45E9368
	public List<uint> GetSeasonYearAchievementIdsByPageId(uint pageId) { }

	// RVA: 0x45E97B8 Offset: 0x45E97B8 VA: 0x45E97B8
	public List<uint> GetSortedEntryIds(EAchievement.Type type, UIModelAchievement.EAchievementState state, UIModelAchievement.EAchievementSeasonYearState seasonYearState = 0, uint seasonYear = 0, uint bigEventSubTypeId = 60) { }

	// RVA: 0x45EA30C Offset: 0x45EA30C VA: 0x45EA30C
	public List<uint> GetSortedCompletedEntryIdsForProfileCustom() { }

	// RVA: 0x45EA748 Offset: 0x45EA748 VA: 0x45EA748
	public List<AchievementConfigDesc> GetConfigDescList(EAchievement.Type type) { }

	// RVA: 0x45EA804 Offset: 0x45EA804 VA: 0x45EA804
	public uint GetTotalAchievementPointsByType(EAchievement.Type type) { }

	// RVA: 0x45EA874 Offset: 0x45EA874 VA: 0x45EA874
	public void GetTotalAchievementRankingByRankInfoAndPoints(string rankInfo, uint points, out uint rank, out string color) { }

	// RVA: 0x45EABA0 Offset: 0x45EABA0 VA: 0x45EABA0
	public void GetTotalAchievementRankingByType(EAchievement.Type type, out uint rank, out string color) { }

	// RVA: 0x45EAEE0 Offset: 0x45EAEE0 VA: 0x45EAEE0
	public string GetFriendAchievenmentLabelByAchievementId(uint achievementId) { }

	// RVA: 0x45EB1AC Offset: 0x45EB1AC VA: 0x45EB1AC
	public bool CheckFriendAchievenmentInfo(uint achievementId) { }

	// RVA: 0x45E51A0 Offset: 0x45E51A0 VA: 0x45E51A0
	public void UpdateCompletedAchievementRarityCount(AchievementEntryInfo entryInfo, bool isAdd) { }

	// RVA: 0x45EB26C Offset: 0x45EB26C VA: 0x45EB26C
	public uint GetCompletedAchievementRarityCount(uint rarity) { }

	// RVA: 0x45EB328 Offset: 0x45EB328 VA: 0x45EB328
	public uint GetAchievementIdByAwardId(uint awardId) { }

	// RVA: 0x45EB71C Offset: 0x45EB71C VA: 0x45EB71C
	public bool CheckHasLockedEntryAward(uint achievementId) { }

	// RVA: 0x45E7944 Offset: 0x45E7944 VA: 0x45E7944
	public bool CheckCanClaimeEntryAward(uint achievementId) { }

	// RVA: 0x45E53C8 Offset: 0x45E53C8 VA: 0x45E53C8
	public AchievementEntryDesc GetHighestClaimableEntryAwardDesc(uint achievementId) { }

	// RVA: 0x45EB900 Offset: 0x45EB900 VA: 0x45EB900
	public void GetAchievementEntryAwardState(AchievementEntryDesc entryDesc, AchievementEntryInfo entryInfo, out bool isCompleted, out bool isClaimable) { }

	// RVA: 0x45E4E84 Offset: 0x45E4E84 VA: 0x45E4E84
	public bool CheckCanClaimeStatsAward(EAchievement.Type achType) { }

	// RVA: 0x45EBB3C Offset: 0x45EBB3C VA: 0x45EBB3C
	public void GetAchievementStatsAwardState(AchievementConfigDesc configDesc, out bool isCompleted, out bool isClaimable) { }

	// RVA: 0x45EBD3C Offset: 0x45EBD3C VA: 0x45EBD3C
	public bool HasAchievementEntryDescInited() { }

	// RVA: 0x45EBDD0 Offset: 0x45EBDD0 VA: 0x45EBDD0
	public bool CheckIsEntryLevelNewCompleted(uint entryId, uint level) { }

	// RVA: 0x45EBEC0 Offset: 0x45EBEC0 VA: 0x45EBEC0
	public void RemoveNewCompletedEntryLevelFlag(uint entryId) { }

	// RVA: 0x45EBF60 Offset: 0x45EBF60 VA: 0x45EBF60
	public bool CheckIsEntryNewCompleted(uint entryId) { }

	// RVA: 0x45EC000 Offset: 0x45EC000 VA: 0x45EC000
	public void RemoveNewCompletedEntry(uint entryId) { }

	// RVA: 0x45E39B4 Offset: 0x45E39B4 VA: 0x45E39B4
	public void ClearNewCompletedDict() { }

	// RVA: 0x45EC0A0 Offset: 0x45EC0A0 VA: 0x45EC0A0
	public bool CheckIsIPBigEvent(uint id) { }

	// RVA: 0x45E503C Offset: 0x45E503C VA: 0x45E503C
	public void UpdateAchievementRedPoint(int changedNum) { }

	// RVA: 0x45EC13C Offset: 0x45EC13C VA: 0x45EC13C
	public void RequestAchievementDesc(bool sendImmediately = false) { }

	// RVA: 0x45EC38C Offset: 0x45EC38C VA: 0x45EC38C
	public void RequestAchievementInfo(uint gotoAchievementId = 0, bool sendImmediately = false, bool isAnniversary = false) { }

	// RVA: 0x45EC768 Offset: 0x45EC768 VA: 0x45EC768
	public void RequestClaimAchievementEntryAward(uint id, uint level) { }

	// RVA: 0x45EC9B0 Offset: 0x45EC9B0 VA: 0x45EC9B0
	public void RequestClaimStatsAchievementAward(EAchievement.Type type, uint level) { }

	// RVA: 0x45ECBF8 Offset: 0x45ECBF8 VA: 0x45ECBF8
	public void OnAchievementUpdateNotification(AchievementUpdateNtf updatedInfo) { }

	// RVA: 0x45ECE88 Offset: 0x45ECE88 VA: 0x45ECE88
	public void EquipAchievement(List<EquipAchInfo> achInfo) { }

	// RVA: 0x45ECEEC Offset: 0x45ECEEC VA: 0x45ECEEC
	public void RequestFriendsAchStatisticsInfo(uint achId) { }

	// RVA: 0x45ED214 Offset: 0x45ED214 VA: 0x45ED214
	public static bool NeedShowAnniversaryRemind() { }

	// RVA: 0x45EDC10 Offset: 0x45EDC10 VA: 0x45EDC10
	public void RequestUpdateAccountAnniversaryTips() { }

	// RVA: 0x45EDF70 Offset: 0x45EDF70 VA: 0x45EDF70
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x45EE634 Offset: 0x45EE634 VA: 0x45EE634
	private void <RequestAchievementDesc>b__128_0(HttpErrorCode err, object res) { }

	// RVA: 0x45EE8B8 Offset: 0x45EE8B8 VA: 0x45EE8B8
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x45EE8C0 Offset: 0x45EE8C0 VA: 0x45EE8C0
	public void <>iFixBaseProxy_Init() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EAchievementState // TypeDefIndex: 25213
{

	// Fields
	public int value__; // 0x0
	public const UIModelAchievement.EAchievementState All = 0;
	public const UIModelAchievement.EAchievementState Completed = 1;
	public const UIModelAchievement.EAchievementState InCompleted = 2;
	public const UIModelAchievement.EAchievementState CompleteSoon = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EAchievementSeasonYearState // TypeDefIndex: 25214
{

	// Fields
	public int value__; // 0x0
	public const UIModelAchievement.EAchievementSeasonYearState CurSeasonYear = 0;
	public const UIModelAchievement.EAchievementSeasonYearState PastSeasonYear = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESpecEggAchimentPageType // TypeDefIndex: 25215
{

	// Fields
	public int value__; // 0x0
	public const UIModelAchievement.ESpecEggAchimentPageType Tenth = 2701;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESeasonYearEggSubType // TypeDefIndex: 25216
{

	// Fields
	public int value__; // 0x0
	public const UIModelAchievement.ESeasonYearEggSubType Tenth = 39;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25217
{

	// Fields
	public static readonly UIModelAchievement.<>c <>9; // 0x0
	public static Comparison<AchStatistics> <>9__64_0; // 0x8
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__130_1; // 0x10
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__131_1; // 0x18
	public static Action<HttpErrorCode, object> <>9__136_0; // 0x20

	// Methods

	// RVA: 0x460ECE8 Offset: 0x460ECE8 VA: 0x460ECE8
	private static void .cctor() { }

	// RVA: 0x460ED4C Offset: 0x460ED4C VA: 0x460ED4C
	public void .ctor() { }

	// RVA: 0x460ED54 Offset: 0x460ED54 VA: 0x460ED54
	internal int <RefreshFriendsAchStatisticsInfo>b__64_0(AchStatistics a, AchStatistics b) { }

	// RVA: 0x460ED80 Offset: 0x460ED80 VA: 0x460ED80
	internal CommonRewardItemInfo <RequestClaimAchievementEntryAward>b__130_1(BaseItemInfo item) { }

	// RVA: 0x460ED8C Offset: 0x460ED8C VA: 0x460ED8C
	internal CommonRewardItemInfo <RequestClaimStatsAchievementAward>b__131_1(BaseItemInfo item) { }

	// RVA: 0x460ED98 Offset: 0x460ED98 VA: 0x460ED98
	internal void <RequestUpdateAccountAnniversaryTips>b__136_0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass113_0 // TypeDefIndex: 25218
{

	// Fields
	public uint awardId; // 0x10
	public Predicate<AwardDesc> <>9__0; // 0x18

	// Methods

	// RVA: 0x460EEB4 Offset: 0x460EEB4 VA: 0x460EEB4
	public void .ctor() { }

	// RVA: 0x460EEBC Offset: 0x460EEBC VA: 0x460EEBC
	internal bool <GetAchievementIdByAwardId>b__0(AwardDesc a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass117_0 // TypeDefIndex: 25219
{

	// Fields
	public AchievementEntryDesc entryDesc; // 0x10

	// Methods

	// RVA: 0x460EEDC Offset: 0x460EEDC VA: 0x460EEDC
	public void .ctor() { }

	// RVA: 0x460EEE4 Offset: 0x460EEE4 VA: 0x460EEE4
	internal bool <GetAchievementEntryAwardState>b__0(AchievementLevelInfo levelInfo) { }

	// RVA: 0x460EF14 Offset: 0x460EF14 VA: 0x460EF14
	internal bool <GetAchievementEntryAwardState>b__1(uint level) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass119_0 // TypeDefIndex: 25220
{

	// Fields
	public AchievementConfigDesc configDesc; // 0x10

	// Methods

	// RVA: 0x460EF38 Offset: 0x460EF38 VA: 0x460EF38
	public void .ctor() { }

	// RVA: 0x460EF40 Offset: 0x460EF40 VA: 0x460EF40
	internal bool <GetAchievementStatsAwardState>b__0(uint level) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass129_0 // TypeDefIndex: 25221
{

	// Fields
	public UIModelAchievement <>4__this; // 0x10
	public ulong curTimeStamp; // 0x18
	public uint gotoAchievementId; // 0x20
	public bool isAnniversary; // 0x24

	// Methods

	// RVA: 0x460EF64 Offset: 0x460EF64 VA: 0x460EF64
	public void .ctor() { }

	// RVA: 0x460EF6C Offset: 0x460EF6C VA: 0x460EF6C
	internal void <RequestAchievementInfo>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass130_0 // TypeDefIndex: 25222
{

	// Fields
	public UIModelAchievement <>4__this; // 0x10
	public uint id; // 0x18
	public uint level; // 0x1C

	// Methods

	// RVA: 0x460F2CC Offset: 0x460F2CC VA: 0x460F2CC
	public void .ctor() { }

	// RVA: 0x460F2D4 Offset: 0x460F2D4 VA: 0x460F2D4
	internal void <RequestClaimAchievementEntryAward>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass131_0 // TypeDefIndex: 25223
{

	// Fields
	public UIModelAchievement <>4__this; // 0x10
	public EAchievement.Type type; // 0x18
	public uint level; // 0x1C

	// Methods

	// RVA: 0x460F754 Offset: 0x460F754 VA: 0x460F754
	public void .ctor() { }

	// RVA: 0x460F75C Offset: 0x460F75C VA: 0x460F75C
	internal void <RequestClaimStatsAchievementAward>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass134_0 // TypeDefIndex: 25224
{

	// Fields
	public UIModelAchievement <>4__this; // 0x10
	public uint achId; // 0x18

	// Methods

	// RVA: 0x460FBE8 Offset: 0x460FBE8 VA: 0x460FBE8
	public void .ctor() { }

	// RVA: 0x460FBF0 Offset: 0x460FBF0 VA: 0x460FBF0
	internal void <RequestFriendsAchStatisticsInfo>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass64_0 // TypeDefIndex: 25225
{

	// Fields
	public AchStatistics statistic; // 0x10

	// Methods

	// RVA: 0x460FCA0 Offset: 0x460FCA0 VA: 0x460FCA0
	public void .ctor() { }

	// RVA: 0x460FCA8 Offset: 0x460FCA8 VA: 0x460FCA8
	internal bool <RefreshFriendsAchStatisticsInfo>b__1(AchStatistics temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass64_1 // TypeDefIndex: 25226
{

	// Fields
	public AchievementEntryDesc desc; // 0x10

	// Methods

	// RVA: 0x460FCD8 Offset: 0x460FCD8 VA: 0x460FCD8
	public void .ctor() { }

	// RVA: 0x460FCE0 Offset: 0x460FCE0 VA: 0x460FCE0
	internal bool <RefreshFriendsAchStatisticsInfo>b__2(AchStatistics temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass81_0 // TypeDefIndex: 25227
{

	// Fields
	public uint subType; // 0x10

	// Methods

	// RVA: 0x460FD10 Offset: 0x460FD10 VA: 0x460FD10
	public void .ctor() { }

	// RVA: 0x460FD18 Offset: 0x460FD18 VA: 0x460FD18
	internal bool <IsSpecialPageEggAchievement>b__0(AchievementSpecialPageDesc page) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass85_0 // TypeDefIndex: 25228
{

	// Fields
	public uint level; // 0x10

	// Methods

	// RVA: 0x460FD38 Offset: 0x460FD38 VA: 0x460FD38
	public void .ctor() { }

	// RVA: 0x460FD40 Offset: 0x460FD40 VA: 0x460FD40
	internal bool <GetEntryDescByIdAndLevel>b__0(AchievementEntryDesc entryDesc) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass95_0 // TypeDefIndex: 25229
{

	// Fields
	public uint pageId; // 0x10

	// Methods

	// RVA: 0x460FD64 Offset: 0x460FD64 VA: 0x460FD64
	public void .ctor() { }

	// RVA: 0x460FD6C Offset: 0x460FD6C VA: 0x460FD6C
	internal bool <GetSpecialPageDescByPageId>b__0(AchievementSpecialPageDesc page) { }
}
