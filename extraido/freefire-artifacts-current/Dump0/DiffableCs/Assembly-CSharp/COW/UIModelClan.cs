// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelClan : UIBaseModel // TypeDefIndex: 25610
{

	// Fields
	private ClanInfo m_MyClanInfo; // 0x20
	private HashSet<ulong> m_ClanMemerSet; // 0x28
	private List<ClanMember> m_ClanMemberList; // 0x30
	private List<ClanMember> m_OnlineClanMemberList; // 0x38
	private List<ClanInfo> m_ClanList; // 0x40
	private List<ClanApplicationAndInvitationInfo> m_ClanApplicationList; // 0x48
	private EClanRole m_MyClanRole; // 0x50
	private Dictionary<ulong, bool> m_ClanApplyStatus; // 0x58
	private WaitingResponseHandler m_WaitingHandlerResponse; // 0x60
	private List<ulong> m_PlayerIdsInvitedToClan; // 0x68
	public List<ClanLuckyBag> m_ClanLuckyBagsList; // 0x70
	public HashSet<ulong> m_LuckyBagDrawSet; // 0x78
	public HashSet<ulong> m_LuckyBagExpireSet; // 0x80
	public Dictionary<ulong, PresenceInfo> m_CachePresence; // 0x88
	private List<ClanBadgeItemInfo> m_ClanTotalBadgeItemList; // 0x90
	private Dictionary<uint, ClanBadgeItemInfo> m_ClanTotalBadgeItemDic; // 0x98
	private Dictionary<uint, ClanBadgeItemInfo> m_ClanOldBadgeItemDic; // 0xA0
	private uint create_gold_cost; // 0xA8
	private uint create_diamond_cost; // 0xAC
	public EClanJoinState ClanJoinState; // 0xB0
	public const int MinClanLevel = 1;
	public QuitReason QuitReason; // 0xB4
	public bool ActivenessPopUpShowed; // 0xB8
	private bool m_HasRequestClanLuckyBagInfo; // 0xB9
	private float m_LastRequestRefreshLuckyBagInfoTime; // 0xBC
	private List<ClanNews> m_MyClanNews; // 0xC0
	private bool m_HasReadApplyDeputyCaptainRedDot; // 0xC8
	public string ClanChanelSecret; // 0xD0
	private List<ClanApplicationReadInfo> m_ReadClanApplicationList; // 0xD8
	private List<ClientClanActivenessAwardDesc> m_ClanActivenessAwardList; // 0xE0
	private List<ClientClanActivenessAwardDesc> m_ClanPersonalActivenessAwardList; // 0xE8
	private uint m_MyClanPersonalActiveness; // 0xF0
	private uint m_PersonalActivenessFromGemsCost; // 0xF4
	private List<ClanActiveShowDesc> m_ClanActiveShowList; // 0xF8
	private bool m_ClanActiveShowListSorted; // 0x100
	private long m_NextClanRefreshTime; // 0x108
	private bool m_HasPromotionRequest; // 0x110
	public static int CLAN_TAG_MAX_SHOW; // 0x0
	private CSClanPrivilegeRecordsRes m_ClanPrivilegeRecords; // 0x118
	private List<ClanInfo> m_FriendClanList; // 0x120
	private Dictionary<ulong, ClanInfo> m_DictClanIdToClanInfo; // 0x128
	private Dictionary<ulong, ClanInfo> m_DictClanIdToAssistClanInfo; // 0x130
	private HashSet<ulong> m_HashClanApplyID; // 0x138
	private int m_FriendClanSelectIdx; // 0x140
	private bool m_CanApplyDeputyCaptain; // 0x144
	private Dictionary<uint, string> newsTypeDict; // 0x148
	public const uint PropID_ClanListUpdate = 2;
	public const uint PropID_GetClanInfo = 4;
	public const uint PropID_MemberListUpdate = 8;
	public const uint PropID_ClanApplicationUpdate = 16;
	public const uint PropID_CreateClanSuccess = 32;
	public const uint PropID_ClanJoinError = 64;
	public const uint PropID_QuitClan = 128;
	public const uint PropID_ClanWarHackerPunishmentUpdate = 256;
	public const uint PropID_AcceptJoinClanSuccess = 512;
	public const uint PropID_ClanInfoUpdate = 1024;
	public const uint PropID_ApplyDeputyCaptainSuccess = 2048;
	public const uint PropID_CanApplyDeputyCaptain = 4096;
	public const uint PropID_DeputyCaptainFailed = 8192;
	public const uint PropID_GetClanActivenessClaimedInfo = 16384;
	public const uint PropID_GetClanPersonalActivenessClaimedInfo = 32768;
	public const uint PropID_ClanAndPersonalActivenessAwardClaimed = 65536;
	public const uint PropID_ClanBadgeUpdate = 262144;
	public const uint PropID_ClanUnlockBadge = 524288;
	public const uint PropID_NotifyErrorMessage = 1048576;
	public const uint PropID_NotifyNormalMessage = 2097152;
	public const uint PropID_ExtendScale = 8388608;
	public const uint PropID_GetPrivilegeRecord = 16777216;
	public const uint PropID_ClaimPrivilegeRecord = 33554432;
	public const uint PropID_GetLuckyBagsInfo = 67108864;
	public const uint PropID_DrawClanLuckyBag = 134217728;
	public const uint PropID_GetClanNews = 268435456;
	public const uint PropID_GetClanRecommendFriends = 268435456;
	public const uint PropID_ClanInfoUpdated = 268435456;
	public static readonly uint INVALUED_CLANID; // 0x4
	public static readonly uint DEFAULT_CLAN_BADGE_ID; // 0x8
	public static readonly uint DEFAULT_CLAN_FRAME_ID; // 0xC
	public static readonly int CLAN_ACTIVE_MEMBER_THRESHOLD; // 0x10
	public static int MAX_CLAN_LEVEL; // 0x14
	private bool m_HasGetMembers; // 0x150
	[CompilerGenerated]
	private ulong <ClanJoiningBoxAccountId>k__BackingField; // 0x158
	private ulong m_GetMembersTimestamp; // 0x160
	private bool m_HasActivityTriggerSinceLogin; // 0x168
	private bool m_DuringRequestMembers; // 0x169
	private bool m_DuringDrawLuckyBag; // 0x16A
	public ulong m_FilterEndTimeStamp; // 0x170
	public ulong m_RefreshEndTimeStamp; // 0x178
	public const string DEFAULT_LABELSTRING = "TXT_BANNER_NAME_DEFAULT";
	public const string CLAN_SETTING_NEW = "CLAN_SETTING_NEW";
	public string CLAN_MALL_GUIDE_KEY; // 0x180
	private const string CLAN_EDIT_REGION_KEY = "CLAN_EDIT_REGION_KEY_{0}";
	private const string CLAN_EIDT_BADGE_KEY = "CLAN_EIDT_BADGE_KEY_{0}";
	private const string CLAN_EDIT_TAG_KEY = "CLAN_EDIT_TAG_KEY_{0}";
	public const string CLAN_MAIN_TAG_KEY = "CLAN_MAIN_TAG_KEY_{0}";
	public const string CLAN_PRIVILEGE_WEEKLY_REMAIN = "CLAN_PRIVILEGE_WEEKLY_REMAIN_{0}";
	public const string CLAN_PRIVILEGE_FIRST_SHOW = "CLAN_PRIVILEGE_FIRST_SHOW_{0}";
	public const string CLAN_PRIVILEGE_BUBBLE_SHOW = "CLAN_PRIVILEGE_BUBBLE_SHOW_{0}_{1}";
	private const string WAIT_MY_CLAN_INFO_KEY = "WAIT_MY_CLAN_INFO_{0}";
	public const uint MAX_HLCANTINAERCONTAIN = 2;
	public const uint CLAN_EMOTESHOWID = 268536966;
	public bool AutoShowedLuckyBag; // 0x188
	private int m_NewLuckyBagCnt; // 0x18C
	private List<ClanInfo> m_FilterList; // 0x190
	private bool m_HasRequestCreateClan; // 0x198
	private bool m_HasModifyClanBadge; // 0x199
	private bool m_HasRequestModifyClanName; // 0x19A
	private const ulong REQUEST_INFO_CD = 180;
	private ulong m_LastRequestFriendClanInfoTimeStamp; // 0x1A0
	private ulong m_LastRequestRecommendFriendTimeStamp; // 0x1A8
	private const ulong REQUST_RECOMMEND_INFO_CD = 5;
	private bool m_HasRequestFriendClanInfo; // 0x1B0
	private bool m_IsAutoGetCountry; // 0x1B1
	private bool m_IsAutoGetProvince; // 0x1B2
	private bool m_IsAutoGetCity; // 0x1B3
	private bool m_IsAutoLoacteOpen; // 0x1B4
	private bool m_NeedSetClanLocationByPlayer; // 0x1B5
	private BaseLeaderBoardAreaData m_ClanAreaData; // 0x1B8
	private List<ClanMember> m_SelfTopClanMemberList; // 0x1C0
	private bool m_HasGetClanMemberInfo; // 0x1C8
	public uint CUSTOM_BADGE_ID; // 0x1CC
	private ClanDiamondAwardSettingDesc m_ClanDiamondAwardSettingDesc; // 0x1D0
	private readonly HashSet<string> m_ClanCrossRegions; // 0x1D8
	public bool IsGettingRandomClanList; // 0x1E0
	private bool m_HasRequestApproveJoinClanInvitation; // 0x1E1
	private uint m_BatchDrawLuckyBagMaxCounts; // 0x1E4
	private bool m_ReachBatchDrawLuckyBagMaxCounts; // 0x1E8
	[CompilerGenerated]
	private bool <ReachSmallLuckBagDrewCountToday>k__BackingField; // 0x1E9
	private List<ClanActivenessRecord> m_WeeklyActivenessRecords; // 0x1F0
	private Dictionary<ulong, List<GuildWarTitleRecordInfo>> m_ClanId2GuildWarTitleDict; // 0x1F8
	private List<ClanLeaderboardItem> m_RegionLeaderBoard; // 0x200
	private List<ClanLeaderboardItem> m_GlobalLeaderBoard; // 0x208
	private bool HasRequestClanHonorLeaderBoard; // 0x210
	private Dictionary<string, string> m_ErrorMsgDic; // 0x218
	public static readonly uint MAX_CLAN_WAR_MEMBER_CNT; // 0x18
	public static readonly ulong LEAVE_JOIN_CLAN_WAR_INTERVAL; // 0x20
	public static readonly float CLAN_WAR_LOBBY_NOTICE_CD; // 0x28
	public static readonly ulong CLAN_WAR_INVITE_INTERVAL; // 0x30
	public static readonly ulong CLAN_WAR_TRANSFER_INTERVAL; // 0x38
	public static readonly ulong CLAN_WAR_KICK_INTERVAL; // 0x40
	public static readonly ulong CLAN_LUCKY_BAG_NOTICE_CD; // 0x48
	private Dictionary<uint, ClanLuckyBagInfoDesc> m_DictClanBigLuckyBagInfo; // 0x220
	private bool m_IsInClanNavigation; // 0x228
	private bool m_IsDuringReadyStatus; // 0x229
	private ulong m_NewMemberId; // 0x230
	private bool m_ShouldSingleRewardTagVfxShow; // 0x238
	private bool m_HasFriendClanInfoRequested; // 0x239
	private Dictionary<ulong, List<FriendAccountInfo>> m_FriendClanIdToFriendInfo; // 0x240
	private List<ulong> m_NeedRequestFriendClanId; // 0x248
	private Dictionary<ulong, ulong> m_DictFriendIdToClanId; // 0x250
	private List<FriendAccountInfo> m_ClanInviteRecommendInfoList; // 0x258
	private Dictionary<ulong, ClanInviteeExtraInfo> m_ClanInviteeExtraInfoMap; // 0x260
	private const string CLAN_RECOMMEND_TARGET_TEAMMATE = "teammate";
	private const string CLAN_RECOMMEND_TARGET_OPPONENT = "opponent";

	// Properties
	private List<ClanBadgeItemInfo> ClanTotalBadgeItemList { get; }
	private Dictionary<uint, ClanBadgeItemInfo> ClanTotalBadgeItemDic { get; }
	private Dictionary<uint, ClanBadgeItemInfo> ClanOldBadgeItemDic { get; }
	public List<ClanNews> MyClanNews { get; }
	public CSClanPrivilegeRecordsRes ClanPrivilegeRecords { get; }
	public bool HasPromotionRequest { get; }
	public Dictionary<ulong, ClanInfo> DictClanIdToClanInfo { get; }
	public int FriendClanSelectIdx { set; }
	public bool HasReadApplyDeputyCaptainRedDot { get; set; }
	public bool CanApplyDeputyCaptain { get; set; }
	public bool HasGetMembers { get; set; }
	public bool GetMembersIsColding { get; }
	public ulong ClanJoiningBoxAccountId { get; set; }
	public List<ClanInfo> FilterList { get; }
	public int NewLuckyBagCnt { get; set; }
	public ulong MyClanID { get; }
	public EClanRole MyClanRole { get; }
	public bool IsAutoGetCountry { get; }
	public bool IsAutoGetProvince { get; }
	public bool IsAutoGetCity { get; }
	public bool IsAutoLoacteOpen { get; }
	public bool NeedSetClanLocationByPlayer { get; }
	public BaseLeaderBoardAreaData ClanAreaData { get; }
	public string ClanName { get; }
	public ClanInfo MyClanInfo { get; }
	public List<ClanMember> ClanMemberList { get; }
	public List<ClanMember> SelfTopClanMemberList { get; }
	public List<ClanMember> OnlineClanMemberList { get; }
	public int ClanMemberNum { get; }
	public List<ClanInfo> ClanList { get; }
	public List<UnlockedClanBadgeInfo> UnLockClanBadgeInfo { get; }
	public uint ClanBadgeID { get; }
	public uint ClanFrameID { get; }
	public List<ClientClanActivenessAwardDesc> ClanActivenessAwardList { get; }
	public List<ClientClanActivenessAwardDesc> ClanPersonalActivenessAwardList { get; }
	public uint MyClanPersonalActiveness { get; set; }
	public uint PersonalActivenessFromGemsCost { get; set; }
	public List<ClanActiveShowDesc> ClanActiveShowList { get; }
	public long NextClanRefreshTime { get; }
	public bool HasGetClanMemberInfo { get; }
	public ClanDiamondAwardSettingDesc ClanDiamondAwardSettingDesc { get; }
	public List<ClanApplicationAndInvitationInfo> ClanApplicationList { get; }
	public Dictionary<ulong, bool> ClanApplyStatus { get; }
	public uint GoldCost { get; }
	public uint DiamondCost { get; }
	public bool ReachSmallLuckBagDrewCountToday { get; set; }
	public List<ClanActivenessRecord> WeeklyActivenessRecords { get; }
	public List<ClanLuckyBagInfoDesc> ClanLuckyBagInfoDescList { get; }
	public bool ShouldSingleRewardTagVfxShow { get; set; }
	public ulong NewMemberId { get; set; }
	public bool IsInClanNavigation { get; set; }
	public bool IsDuringReadyStatus { get; set; }
	public bool HasFriendClanInfoRequested { get; set; }
	public Dictionary<ulong, List<FriendAccountInfo>> FriendClanIdToFriendInfo { get; }
	public Dictionary<ulong, ulong> DictFriendIdToClanId { get; }
	public List<FriendAccountInfo> ClanInviteRecommendInfoList { get; }

	// Methods

	// RVA: 0x471BDA0 Offset: 0x471BDA0 VA: 0x471BDA0
	private List<ClanBadgeItemInfo> get_ClanTotalBadgeItemList() { }

	// RVA: 0x471C138 Offset: 0x471C138 VA: 0x471C138
	private Dictionary<uint, ClanBadgeItemInfo> get_ClanTotalBadgeItemDic() { }

	// RVA: 0x471C510 Offset: 0x471C510 VA: 0x471C510
	private Dictionary<uint, ClanBadgeItemInfo> get_ClanOldBadgeItemDic() { }

	// RVA: 0x471C5C4 Offset: 0x471C5C4 VA: 0x471C5C4
	public List<ClanNews> get_MyClanNews() { }

	// RVA: 0x471C624 Offset: 0x471C624 VA: 0x471C624
	public CSClanPrivilegeRecordsRes get_ClanPrivilegeRecords() { }

	// RVA: 0x471C67C Offset: 0x471C67C VA: 0x471C67C
	public bool get_HasPromotionRequest() { }

	// RVA: 0x471C6DC Offset: 0x471C6DC VA: 0x471C6DC
	public Dictionary<ulong, ClanInfo> get_DictClanIdToClanInfo() { }

	// RVA: 0x471C734 Offset: 0x471C734 VA: 0x471C734
	public ClanInfo GetClanInfoByClanId(ulong clanId) { }

	// RVA: 0x471C7F0 Offset: 0x471C7F0 VA: 0x471C7F0
	public ClanInfo GetAssistClanInfoByClanId(ulong clanId) { }

	// RVA: 0x471C8B4 Offset: 0x471C8B4 VA: 0x471C8B4
	public void set_FriendClanSelectIdx(int value) { }

	// RVA: 0x471C914 Offset: 0x471C914 VA: 0x471C914
	public void set_HasReadApplyDeputyCaptainRedDot(bool value) { }

	// RVA: 0x471C9DC Offset: 0x471C9DC VA: 0x471C9DC
	public bool get_HasReadApplyDeputyCaptainRedDot() { }

	// RVA: 0x471CA34 Offset: 0x471CA34 VA: 0x471CA34
	public bool get_CanApplyDeputyCaptain() { }

	// RVA: 0x471CA94 Offset: 0x471CA94 VA: 0x471CA94
	public void set_CanApplyDeputyCaptain(bool value) { }

	// RVA: 0x471CBC0 Offset: 0x471CBC0 VA: 0x471CBC0
	private void set_HasGetMembers(bool value) { }

	// RVA: 0x471CCD4 Offset: 0x471CCD4 VA: 0x471CCD4
	public bool get_HasGetMembers() { }

	// RVA: 0x471CD2C Offset: 0x471CD2C VA: 0x471CD2C
	public bool get_GetMembersIsColding() { }

	[CompilerGenerated]
	// RVA: 0x471CE10 Offset: 0x471CE10 VA: 0x471CE10
	public ulong get_ClanJoiningBoxAccountId() { }

	[CompilerGenerated]
	// RVA: 0x471CE18 Offset: 0x471CE18 VA: 0x471CE18
	public void set_ClanJoiningBoxAccountId(ulong value) { }

	// RVA: 0x471CE20 Offset: 0x471CE20 VA: 0x471CE20
	public List<ClanInfo> get_FilterList() { }

	// RVA: 0x471CE80 Offset: 0x471CE80 VA: 0x471CE80
	public int get_NewLuckyBagCnt() { }

	// RVA: 0x471CEE0 Offset: 0x471CEE0 VA: 0x471CEE0
	private void set_NewLuckyBagCnt(int value) { }

	// RVA: 0x471D024 Offset: 0x471D024 VA: 0x471D024
	public ulong get_MyClanID() { }

	// RVA: 0x471D084 Offset: 0x471D084 VA: 0x471D084
	public EClanRole get_MyClanRole() { }

	// RVA: 0x471D0DC Offset: 0x471D0DC VA: 0x471D0DC
	public bool get_IsAutoGetCountry() { }

	// RVA: 0x471D13C Offset: 0x471D13C VA: 0x471D13C
	public bool get_IsAutoGetProvince() { }

	// RVA: 0x471D19C Offset: 0x471D19C VA: 0x471D19C
	public bool get_IsAutoGetCity() { }

	// RVA: 0x471D1FC Offset: 0x471D1FC VA: 0x471D1FC
	public bool get_IsAutoLoacteOpen() { }

	// RVA: 0x471D25C Offset: 0x471D25C VA: 0x471D25C
	public bool get_NeedSetClanLocationByPlayer() { }

	// RVA: 0x471D2BC Offset: 0x471D2BC VA: 0x471D2BC
	public BaseLeaderBoardAreaData get_ClanAreaData() { }

	// RVA: 0x471D4AC Offset: 0x471D4AC VA: 0x471D4AC
	public string get_ClanName() { }

	// RVA: 0x471D454 Offset: 0x471D454 VA: 0x471D454
	public ClanInfo get_MyClanInfo() { }

	// RVA: 0x471D50C Offset: 0x471D50C VA: 0x471D50C
	public List<ClanMember> get_ClanMemberList() { }

	// RVA: 0x471D564 Offset: 0x471D564 VA: 0x471D564
	public List<ClanMember> get_SelfTopClanMemberList() { }

	// RVA: 0x471DB00 Offset: 0x471DB00 VA: 0x471DB00
	public List<ClanMember> get_OnlineClanMemberList() { }

	// RVA: 0x471DB60 Offset: 0x471DB60 VA: 0x471DB60
	public int get_ClanMemberNum() { }

	// RVA: 0x471DBF8 Offset: 0x471DBF8 VA: 0x471DBF8
	public List<ClanInfo> get_ClanList() { }

	// RVA: 0x471DC58 Offset: 0x471DC58 VA: 0x471DC58
	public List<UnlockedClanBadgeInfo> get_UnLockClanBadgeInfo() { }

	// RVA: 0x471DCE8 Offset: 0x471DCE8 VA: 0x471DCE8
	public uint get_ClanBadgeID() { }

	// RVA: 0x471DDBC Offset: 0x471DDBC VA: 0x471DDBC
	public uint get_ClanFrameID() { }

	// RVA: 0x471DE90 Offset: 0x471DE90 VA: 0x471DE90
	public List<ClientClanActivenessAwardDesc> get_ClanActivenessAwardList() { }

	// RVA: 0x471DEF0 Offset: 0x471DEF0 VA: 0x471DEF0
	public List<ClientClanActivenessAwardDesc> get_ClanPersonalActivenessAwardList() { }

	// RVA: 0x471DF50 Offset: 0x471DF50 VA: 0x471DF50
	public uint get_MyClanPersonalActiveness() { }

	// RVA: 0x471DFA8 Offset: 0x471DFA8 VA: 0x471DFA8
	public void set_MyClanPersonalActiveness(uint value) { }

	// RVA: 0x471E008 Offset: 0x471E008 VA: 0x471E008
	public uint get_PersonalActivenessFromGemsCost() { }

	// RVA: 0x471E068 Offset: 0x471E068 VA: 0x471E068
	public void set_PersonalActivenessFromGemsCost(uint value) { }

	// RVA: 0x471E0C8 Offset: 0x471E0C8 VA: 0x471E0C8
	public List<ClanActiveShowDesc> get_ClanActiveShowList() { }

	// RVA: 0x471E240 Offset: 0x471E240 VA: 0x471E240
	public long get_NextClanRefreshTime() { }

	// RVA: 0x471E2A0 Offset: 0x471E2A0 VA: 0x471E2A0
	public bool get_HasGetClanMemberInfo() { }

	// RVA: 0x471E300 Offset: 0x471E300 VA: 0x471E300
	public ClanDiamondAwardSettingDesc get_ClanDiamondAwardSettingDesc() { }

	// RVA: 0x471E358 Offset: 0x471E358 VA: 0x471E358 Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x471E3EC Offset: 0x471E3EC VA: 0x471E3EC
	public ClanBadgeItemInfo GetBadgeItemInfoByID(uint id) { }

	// RVA: 0x471E4E0 Offset: 0x471E4E0 VA: 0x471E4E0
	public string GetSpriteNameByBadgeID(uint badgeID, bool isSmall = false) { }

	// RVA: 0x471E61C Offset: 0x471E61C VA: 0x471E61C
	public string GetInGameSpriteNameByBadgeID(uint badgeID, bool isSmall = false) { }

	// RVA: 0x471C1E4 Offset: 0x471C1E4 VA: 0x471C1E4
	public void ProcessClanBadgeItemDic(CSVAsyncDataMap<uint, ClanBadgeInfoData> dict) { }

	// RVA: 0x471BE4C Offset: 0x471BE4C VA: 0x471BE4C
	public void ProcessClanBadgeItemList(CSVAsyncDataMap<uint, ClanBadgeInfoData> dict) { }

	// RVA: 0x471E798 Offset: 0x471E798 VA: 0x471E798
	public Dictionary<uint, ClanBadgeItemInfo> GetClanTotalBadgeItemDic() { }

	// RVA: 0x471ECE4 Offset: 0x471ECE4 VA: 0x471ECE4
	public List<ClanBadgeItemInfo> GetClanTotalBadgeInfoList() { }

	// RVA: 0x471F17C Offset: 0x471F17C VA: 0x471F17C
	private void SortTotalBagdeInfoList() { }

	// RVA: 0x471F2D4 Offset: 0x471F2D4 VA: 0x471F2D4
	public List<ClanApplicationAndInvitationInfo> get_ClanApplicationList() { }

	// RVA: 0x471F32C Offset: 0x471F32C VA: 0x471F32C
	public Dictionary<ulong, bool> get_ClanApplyStatus() { }

	// RVA: 0x471F38C Offset: 0x471F38C VA: 0x471F38C
	public bool IsManager() { }

	// RVA: 0x471F4CC Offset: 0x471F4CC VA: 0x471F4CC
	public bool IsMyClanMemberById(ulong accountId) { }

	// RVA: 0x471F6A0 Offset: 0x471F6A0 VA: 0x471F6A0
	public void ProcessClanCrossRegionsDesc(List<string> configuredRegions) { }

	// RVA: 0x471F930 Offset: 0x471F930 VA: 0x471F930
	public bool IsClanRegionAllowed(string sourceRegion, string targetRegion) { }

	// RVA: 0x471FA3C Offset: 0x471FA3C VA: 0x471FA3C
	public bool CanInvitePlayerByRegion(string playerRegion) { }

	// RVA: 0x471FBD8 Offset: 0x471FBD8 VA: 0x471FBD8
	public bool CanJoinClanByRegion(ClanInfo clanInfo) { }

	// RVA: 0x471FCFC Offset: 0x471FCFC VA: 0x471FCFC Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x471FD5C Offset: 0x471FD5C VA: 0x471FD5C
	public uint get_GoldCost() { }

	// RVA: 0x471FEC0 Offset: 0x471FEC0 VA: 0x471FEC0
	public uint get_DiamondCost() { }

	// RVA: 0x4720024 Offset: 0x4720024 VA: 0x4720024 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x47201E8 Offset: 0x47201E8 VA: 0x47201E8 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x472089C Offset: 0x472089C VA: 0x472089C
	public void ClearLuckyBagData() { }

	// RVA: 0x47209AC Offset: 0x47209AC VA: 0x47209AC
	public void SetClanApplicationDataRead() { }

	// RVA: 0x4720C44 Offset: 0x4720C44 VA: 0x4720C44
	public void RemoveDataFromClanApplicationList(ulong applicantID) { }

	// RVA: 0x4720EB8 Offset: 0x4720EB8 VA: 0x4720EB8
	public void AddDataToReadClanApplicationList(ulong applicantID) { }

	// RVA: 0x4721118 Offset: 0x4721118 VA: 0x4721118
	public void RequestReadClanApplicationList() { }

	// RVA: 0x4721380 Offset: 0x4721380 VA: 0x4721380
	public void RequestExchangeClanBadge(uint exchangeItemID) { }

	// RVA: 0x47215A8 Offset: 0x47215A8 VA: 0x47215A8
	public void RequestApplyDeputyCaptain() { }

	// RVA: 0x4721A4C Offset: 0x4721A4C VA: 0x4721A4C
	public void RequestClanList(EClan.ClanMainType mainType = 1, uint areaId = 0, uint clanLevel = 1, uint[] tags, EClanApproval entry_type = 0, LoadingType loadingType = 0) { }

	[IDTag(0)]
	// RVA: 0x4721DB4 Offset: 0x4721DB4 VA: 0x4721DB4
	public void SearchClanList(ulong clanid) { }

	// RVA: 0x4721FB0 Offset: 0x4721FB0 VA: 0x4721FB0
	public void GetClanInfoByClanIdForQRScan(ulong clanid, Vector3 position) { }

	// RVA: 0x4722210 Offset: 0x4722210 VA: 0x4722210
	public void ProcessClanInfoReq(CSClanInfoBundleRes res) { }

	// RVA: 0x47225E8 Offset: 0x47225E8 VA: 0x47225E8
	public void ProcessClanListRankMapping() { }

	// RVA: 0x47228E4 Offset: 0x47228E4 VA: 0x47228E4
	public void ProcessMyClanRankMapping() { }

	[IDTag(1)]
	// RVA: 0x4722A70 Offset: 0x4722A70 VA: 0x4722A70
	public void SearchClanList(string keyword) { }

	// RVA: 0x4722C74 Offset: 0x4722C74 VA: 0x4722C74
	public void RequestMyClanInfo(uint httpOp = 0, Action suc, LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4722DCC Offset: 0x4722DCC VA: 0x4722DCC
	private void RequestMyClanInfoInternal(ulong clanid, uint httpOp = 0, Action suc, LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x47230DC Offset: 0x47230DC VA: 0x47230DC
	private void RefreshMyRoleOnGetClanInfo() { }

	// RVA: 0x472332C Offset: 0x472332C VA: 0x472332C
	private void OnGetMyClanInfoSuccess(ClanInfo res, Action suc) { }

	// RVA: 0x4723988 Offset: 0x4723988 VA: 0x4723988
	private void RefreshClanEditRedDot() { }

	// RVA: 0x47241D0 Offset: 0x47241D0 VA: 0x47241D0
	private void RefreshPrivilegeRedDot() { }

	// RVA: 0x47244AC Offset: 0x47244AC VA: 0x47244AC
	public void RequestCreateClan(string name, string slogan, EInventory.CurrencyType currency_type, uint entry_type, uint areaId, bool sendRecruitToWorld = false, uint entry_level = 0, uint entry_rank = 0, uint entry_csrank = 0, uint clan_badge_id = 1, List<uint> tags) { }

	// RVA: 0x4724888 Offset: 0x4724888 VA: 0x4724888
	public void OperateClan(EClanOperation operate, ulong playerid) { }

	// RVA: 0x4724F04 Offset: 0x4724F04 VA: 0x4724F04
	public void DismissClan() { }

	// RVA: 0x47251E4 Offset: 0x47251E4 VA: 0x47251E4
	private void CheckSetProtoGetBackpackCacheDirty() { }

	// RVA: 0x47252DC Offset: 0x47252DC VA: 0x47252DC
	public void ClanDismissNtf() { }

	// RVA: 0x472538C Offset: 0x472538C VA: 0x472538C
	public bool ReturnToLobby() { }

	// RVA: 0x4725528 Offset: 0x4725528 VA: 0x4725528
	public void AddMyActiveness(uint activeness) { }

	// RVA: 0x47257D0 Offset: 0x47257D0 VA: 0x47257D0
	public void RequestMemberList(bool forceUpdate = true, object[] inviteData, bool refreshPresent = true, bool forcePresence = false) { }

	// RVA: 0x4725E0C Offset: 0x4725E0C VA: 0x4725E0C
	public void RequestActivityTrigger() { }

	// RVA: 0x4725C58 Offset: 0x4725C58 VA: 0x4725C58
	public void RequesetClanmemberPresence(bool force = false) { }

	// RVA: 0x4726000 Offset: 0x4726000 VA: 0x4726000
	internal void RefreshMemberPresences(PresenceListRes resData) { }

	// RVA: 0x472653C Offset: 0x472653C VA: 0x472653C
	public void ModifyClanInfo(string announcement, string slogan, uint entryType, uint areaId, uint playStyle, uint entry_level = 0, uint entry_rank = 0, uint entry_cs_rank = 0, uint[] tags, bool use_custom_badge = false) { }

	// RVA: 0x4726954 Offset: 0x4726954 VA: 0x4726954
	public void SetClanArea(uint areaId) { }

	// RVA: 0x4726A3C Offset: 0x4726A3C VA: 0x4726A3C
	public void ModifyClanBadge(uint badge_id, ClanIconType type, bool CloseWindow) { }

	// RVA: 0x472712C Offset: 0x472712C VA: 0x472712C
	public void ModifyClanName(string name) { }

	// RVA: 0x47273C4 Offset: 0x47273C4 VA: 0x47273C4
	public void ExtendClanScale() { }

	// RVA: 0x4727714 Offset: 0x4727714 VA: 0x4727714
	public void RequestClanApplication(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4727A74 Offset: 0x4727A74 VA: 0x4727A74
	public bool IsPlayerRecruited(ulong playerid) { }

	// RVA: 0x4727B1C Offset: 0x4727B1C VA: 0x4727B1C
	public void InviteToClan(ulong playerid, EClan.InvitationType inviteType) { }

	// RVA: 0x472806C Offset: 0x472806C VA: 0x472806C
	public void RequestApproveJoinClanApplication(ulong inviterId, ulong inviteeId, bool needRefreshAssist = false) { }

	// RVA: 0x4728530 Offset: 0x4728530 VA: 0x4728530
	private void RemoveInvite(ulong inviteeId, bool needRequest = true, bool needRefreshAssist = false) { }

	// RVA: 0x4728D00 Offset: 0x4728D00 VA: 0x4728D00
	public void RequestDeclineJoinClanInvitation(ulong inviterId, ulong inviteeId, bool needRefreshAssist = false) { }

	// RVA: 0x4728FE0 Offset: 0x4728FE0 VA: 0x4728FE0
	public void RequestAcceptClanInvitation(ulong inviterid, ulong clanid, MailInfo mailInfo, bool needRefreshAssist = false) { }

	// RVA: 0x47292CC Offset: 0x47292CC VA: 0x47292CC
	public void RequestApplyForJoinClan(ulong clanid, EClan.ApplicationType type, uint entryType = 0) { }

	// RVA: 0x47286FC Offset: 0x47286FC VA: 0x47286FC
	private void SetApplyRedDotCount() { }

	// RVA: 0x47295A8 Offset: 0x47295A8 VA: 0x47295A8
	private bool HasNewApplyRequset() { }

	// RVA: 0x47297C4 Offset: 0x47297C4 VA: 0x47297C4
	public void UpdateClanApplyIDs() { }

	// RVA: 0x47299F0 Offset: 0x47299F0 VA: 0x47299F0
	public void OnReceiveJoinClanTcp(ApproveInvitationReq ntf_ApproveInvitationReq) { }

	// RVA: 0x4729B28 Offset: 0x4729B28 VA: 0x4729B28
	public void OnReceiveClanGuildWarHackerPunishmentNtf(GuildWarHackerPunishNtf ntf_ClanGuildWarHackerPunishment) { }

	// RVA: 0x4729F00 Offset: 0x4729F00 VA: 0x4729F00
	public void ExitClan(Action suc, QuitReason reason = 0) { }

	[CompilerGenerated]
	// RVA: 0x472A2D4 Offset: 0x472A2D4 VA: 0x472A2D4
	public bool get_ReachSmallLuckBagDrewCountToday() { }

	[CompilerGenerated]
	// RVA: 0x472A2DC Offset: 0x472A2DC VA: 0x472A2DC
	private void set_ReachSmallLuckBagDrewCountToday(bool value) { }

	// RVA: 0x472A2E4 Offset: 0x472A2E4 VA: 0x472A2E4
	public void RequestClanLuckyBagsInfo(ulong clan_id, bool isRefreshRequest = false) { }

	// RVA: 0x472A5FC Offset: 0x472A5FC VA: 0x472A5FC
	public bool CanRequestClanLuckyBagInfo(bool isRefreshRequest = false) { }

	// RVA: 0x472A734 Offset: 0x472A734 VA: 0x472A734
	public void RequestDrawAllClanLuckyBag(List<ulong> alreadyDisposeSuccessLuckyBag, List<ulong> alreadyDisposeExistLuckyBag, bool needResend = false) { }

	// RVA: 0x472AE48 Offset: 0x472AE48 VA: 0x472AE48
	private RewardWndCfg GetRewardWndCfg_ByBatchDrawLuckyBagResult(CSBatchDrawClanLuckyBagRes data) { }

	// RVA: 0x4728984 Offset: 0x4728984 VA: 0x4728984
	private void InitClanDataToAssist(bool needRefreshAssistView) { }

	// RVA: 0x472B1E0 Offset: 0x472B1E0 VA: 0x472B1E0
	private void ShowBatchBrawLuckyBagTips(List<ulong> curDisposeSuccessLuckyBag) { }

	// RVA: 0x472B7DC Offset: 0x472B7DC VA: 0x472B7DC
	public bool NeedShowClaimAllBtn() { }

	// RVA: 0x472BAE8 Offset: 0x472BAE8 VA: 0x472BAE8
	public void RequestDrawClanLuckyBag(ClanLuckyBag bag) { }

	// RVA: 0x472BE84 Offset: 0x472BE84 VA: 0x472BE84
	private bool IsDrawedLuckyBag(ulong bag_id) { }

	// RVA: 0x472AD84 Offset: 0x472AD84 VA: 0x472AD84
	public UIModelClan.LuckyBagState GetLuckyBagState(ClanLuckyBag bag) { }

	[IDTag(1)]
	// RVA: 0x472C06C Offset: 0x472C06C VA: 0x472C06C
	public void SortLuckyBagList() { }

	[IDTag(0)]
	// RVA: 0x472C154 Offset: 0x472C154 VA: 0x472C154
	private int SortLuckyBagList(ClanLuckyBag x, ClanLuckyBag y) { }

	// RVA: 0x472C260 Offset: 0x472C260 VA: 0x472C260
	public void FilterLuckyBagList() { }

	// RVA: 0x472C430 Offset: 0x472C430 VA: 0x472C430
	public bool HasUnClamiedLucykBag() { }

	// RVA: 0x472C498 Offset: 0x472C498 VA: 0x472C498
	private void AddNewSmallLuckyBag(ClanLuckyBag luckyBag) { }

	// RVA: 0x472C6E4 Offset: 0x472C6E4 VA: 0x472C6E4
	public void AddNewLuckyBag(NewLuckyBagList luckyBagList) { }

	// RVA: 0x471CF4C Offset: 0x471CF4C VA: 0x471CF4C
	public void UpdateLuckyBagTipsNum() { }

	// RVA: 0x472B8C0 Offset: 0x472B8C0 VA: 0x472B8C0
	public bool IsFreezedTime() { }

	// RVA: 0x472C92C Offset: 0x472C92C VA: 0x472C92C
	public bool IsLuckyBagSwitchOn() { }

	// RVA: 0x472BF24 Offset: 0x472BF24 VA: 0x472BF24
	private bool IsExpiredLuckyBag(ClanLuckyBag luckyBag) { }

	// RVA: 0x472C9C8 Offset: 0x472C9C8 VA: 0x472C9C8
	public ulong CalculateLucykBagExpirationTime(ClanLuckyBag lucykBag) { }

	// RVA: 0x472CAB8 Offset: 0x472CAB8 VA: 0x472CAB8
	private void MarkLuckyBagAsClaimed(ulong bag_id) { }

	// RVA: 0x472CC14 Offset: 0x472CC14 VA: 0x472CC14
	public void UpdateClanMallTipsNum() { }

	// RVA: 0x472CCB0 Offset: 0x472CCB0 VA: 0x472CCB0
	public bool IsClanApplied(ulong clanID) { }

	// RVA: 0x472CD6C Offset: 0x472CD6C VA: 0x472CD6C
	public int GetOnlineNum() { }

	// RVA: 0x472CE80 Offset: 0x472CE80 VA: 0x472CE80
	public ClanMember FindClanMemberByID(ulong accountID) { }

	// RVA: 0x472CF98 Offset: 0x472CF98 VA: 0x472CF98
	public bool IsClanMember(ulong accountID) { }

	// RVA: 0x47205E0 Offset: 0x47205E0 VA: 0x47205E0
	public void ClearClanData() { }

	// RVA: 0x472D040 Offset: 0x472D040 VA: 0x472D040
	private void ResetBagdeDataInfo() { }

	// RVA: 0x472D2F8 Offset: 0x472D2F8 VA: 0x472D2F8
	public void ClearAll() { }

	// RVA: 0x472D428 Offset: 0x472D428 VA: 0x472D428
	public void RefreshClanInfo(uint httpOp = 0, LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x472DB20 Offset: 0x472DB20 VA: 0x472DB20
	private void NotifyErrorMessage(object[] param) { }

	// RVA: 0x472DE70 Offset: 0x472DE70 VA: 0x472DE70
	private void NotifyErrorMessageWithParam(object[] param) { }

	// RVA: 0x472DCF4 Offset: 0x472DCF4 VA: 0x472DCF4
	private string GetErrorMsgKey(string errormsgS) { }

	// RVA: 0x472199C Offset: 0x472199C VA: 0x472199C
	public ClanMember GetMyClanMemeberInfo() { }

	// RVA: 0x472E178 Offset: 0x472E178 VA: 0x472E178
	public ClanMember FindDeputyCaptain() { }

	// RVA: 0x472E02C Offset: 0x472E02C VA: 0x472E02C
	public ClanMember GetClanMemberById(ulong id) { }

	// RVA: 0x472E304 Offset: 0x472E304 VA: 0x472E304
	public List<ClanMember> SearchClanMemberInClientData(string info, List<ClanMember> tarClanMembers) { }

	// RVA: 0x472377C Offset: 0x472377C VA: 0x472377C
	public void SetDeputyCaptain(ulong deputyCaptainId) { }

	// RVA: 0x472E7A0 Offset: 0x472E7A0 VA: 0x472E7A0
	public List<ClanActivenessRecord> get_WeeklyActivenessRecords() { }

	// RVA: 0x472E800 Offset: 0x472E800 VA: 0x472E800
	public void RequestClanMainPageInfo() { }

	// RVA: 0x472EAD0 Offset: 0x472EAD0 VA: 0x472EAD0
	public List<ClanMember> GetBiggestPreweeklyActivenessMembers(int rankNum = 3) { }

	// RVA: 0x472EE5C Offset: 0x472EE5C VA: 0x472EE5C
	public void SetClanMemberClanWarData(List<GuildWarMemberInfo> data) { }

	// RVA: 0x472F228 Offset: 0x472F228 VA: 0x472F228
	public List<GuildWarTitleRecordInfo> GetClanWarHistoryTitleListByClanId(ulong clanId) { }

	// RVA: 0x472F2E4 Offset: 0x472F2E4 VA: 0x472F2E4
	public void RequestClanActivenessLeaderBoard() { }

	// RVA: 0x472F4B4 Offset: 0x472F4B4 VA: 0x472F4B4
	private void RequestClanRegionHonorLeaderBoard(CSLeaderboardReq req) { }

	// RVA: 0x472F678 Offset: 0x472F678 VA: 0x472F678
	private void RequestClanGlobalHonorLeaderBoard(CSLeaderboardReq req) { }

	// RVA: 0x472F83C Offset: 0x472F83C VA: 0x472F83C
	public ClanLeaderboardItem GetRegionLeaderBoardItem(ulong clanId) { }

	// RVA: 0x472F968 Offset: 0x472F968 VA: 0x472F968
	public ClanLeaderboardItem GetGlobalLeaderBoardItem(ulong clanId) { }

	// RVA: 0x472FA94 Offset: 0x472FA94 VA: 0x472FA94
	public void RequestClanWarTitleRecord(ulong clanId) { }

	// RVA: 0x472FD50 Offset: 0x472FD50 VA: 0x472FD50
	public List<ClanLuckyBagInfoDesc> get_ClanLuckyBagInfoDescList() { }

	// RVA: 0x472FE1C Offset: 0x472FE1C VA: 0x472FE1C
	public void set_ShouldSingleRewardTagVfxShow(bool value) { }

	// RVA: 0x472FE84 Offset: 0x472FE84 VA: 0x472FE84
	public bool get_ShouldSingleRewardTagVfxShow() { }

	// RVA: 0x472FEE4 Offset: 0x472FEE4 VA: 0x472FEE4
	public ulong get_NewMemberId() { }

	// RVA: 0x472FF44 Offset: 0x472FF44 VA: 0x472FF44
	public void set_NewMemberId(ulong value) { }

	// RVA: 0x472FFAC Offset: 0x472FFAC VA: 0x472FFAC
	public void set_IsInClanNavigation(bool value) { }

	// RVA: 0x4730014 Offset: 0x4730014 VA: 0x4730014
	public bool get_IsInClanNavigation() { }

	// RVA: 0x4730074 Offset: 0x4730074 VA: 0x4730074
	public void set_IsDuringReadyStatus(bool value) { }

	// RVA: 0x47300DC Offset: 0x47300DC VA: 0x47300DC
	public bool get_IsDuringReadyStatus() { }

	// RVA: 0x473013C Offset: 0x473013C VA: 0x473013C
	public void ProcessClanLuckyBagInfo(CSClanLuckyBagInfoDescRes res) { }

	// RVA: 0x4730350 Offset: 0x4730350 VA: 0x4730350
	private void CalcMyLuckyBagPoints() { }

	// RVA: 0x47303AC Offset: 0x47303AC VA: 0x47303AC
	public ClanLuckyBagInfoDesc GetLuckyBagInfoDescByLevel(uint level) { }

	// RVA: 0x4730470 Offset: 0x4730470 VA: 0x4730470
	public void ProcessClanActivenessAwardDesc(List<ClanActivenessAwardDesc> clanActivenessAwardDesc) { }

	// RVA: 0x47307BC Offset: 0x47307BC VA: 0x47307BC
	public void ProcessClanActiveShowDesc(List<ClanActiveShowDesc> descs) { }

	// RVA: 0x4730938 Offset: 0x4730938 VA: 0x4730938
	public List<ClientClanActivenessAwardDesc> GetClanActivenessAwardDescs(uint curClanLevel) { }

	// RVA: 0x4730D08 Offset: 0x4730D08 VA: 0x4730D08
	public List<ClientClanActivenessAwardDesc> GetClanPersonalActivenessAwardDescs(uint curClanLevel) { }

	// RVA: 0x4731098 Offset: 0x4731098 VA: 0x4731098
	public void UpdateClanActivenessAwardTipsNum() { }

	// RVA: 0x4731508 Offset: 0x4731508 VA: 0x4731508
	public void UpdateClanPersonalActivenessAwardTipsNum() { }

	// RVA: 0x472D5C0 Offset: 0x472D5C0 VA: 0x472D5C0
	public void RequestClanActivenessAwardClaimedInfo(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x47318B0 Offset: 0x47318B0 VA: 0x47318B0
	public void RequestClaimClanActivenessAward(List<ClientClanActivenessAwardDesc> needClaimAwardDescs) { }

	// RVA: 0x4731B08 Offset: 0x4731B08 VA: 0x4731B08
	private void OnClanActiveWndClosed() { }

	// RVA: 0x472D870 Offset: 0x472D870 VA: 0x472D870
	public void RequestClanPersonalActivenessAwardClaimedInfo(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4731BC8 Offset: 0x4731BC8 VA: 0x4731BC8
	public void RequestClaimClanPersonalActivenessAward(List<ClientClanActivenessAwardDesc> needClaimAwardDescs) { }

	// RVA: 0x473115C Offset: 0x473115C VA: 0x473115C
	public List<ClientClanActivenessAwardDesc> GetCanClaimedClanActivenessAward() { }

	// RVA: 0x47315CC Offset: 0x47315CC VA: 0x47315CC
	public List<ClientClanActivenessAwardDesc> GetCanClaimedClanPersonalActivenessAward() { }

	// RVA: 0x4723698 Offset: 0x4723698 VA: 0x4723698
	private void SetMyClanWeekId() { }

	// RVA: 0x4731EE8 Offset: 0x4731EE8 VA: 0x4731EE8
	public bool get_HasFriendClanInfoRequested() { }

	// RVA: 0x4731F48 Offset: 0x4731F48 VA: 0x4731F48
	public void set_HasFriendClanInfoRequested(bool value) { }

	// RVA: 0x4731FB0 Offset: 0x4731FB0 VA: 0x4731FB0
	public Dictionary<ulong, List<FriendAccountInfo>> get_FriendClanIdToFriendInfo() { }

	// RVA: 0x4732008 Offset: 0x4732008 VA: 0x4732008
	public Dictionary<ulong, ulong> get_DictFriendIdToClanId() { }

	// RVA: 0x4732068 Offset: 0x4732068 VA: 0x4732068
	public void GetFriendClanList(bool isShuffle = false, bool forceNotify = false) { }

	// RVA: 0x4732BC8 Offset: 0x4732BC8 VA: 0x4732BC8
	public void RequestGetClanInfoByClanId(ulong clanId) { }

	// RVA: 0x4732D48 Offset: 0x4732D48 VA: 0x4732D48
	public void BatchGetAssistClanInfoByClanIDs(List<ulong> clanIds, bool needRefreshAssist = false, bool needUpdateAssistData = false) { }

	// RVA: 0x47328B4 Offset: 0x47328B4 VA: 0x47328B4
	public void BatchGetClanInfoByClanIDs(List<ulong> clanIds, bool isShuffle, bool forceNotify) { }

	// RVA: 0x473312C Offset: 0x473312C VA: 0x473312C
	public void ProcessFriendAssistClanInfoReq(CSClanInfoBundleRes res) { }

	// RVA: 0x47334D8 Offset: 0x47334D8 VA: 0x47334D8
	public void ProcessFriendClanInfoReq(CSClanInfoBundleRes res) { }

	// RVA: 0x47333F4 Offset: 0x47333F4 VA: 0x47333F4
	public void DictClanIdToAssistClanInfoAddItem(ClanInfo clanInfo) { }

	// RVA: 0x4733854 Offset: 0x4733854 VA: 0x4733854
	public void DictClanIdToClanInfoAddItem(ClanInfo clanInfo) { }

	// RVA: 0x4733938 Offset: 0x4733938 VA: 0x4733938
	public void SortClanRecList(List<ClanInfo> clanList) { }

	// RVA: 0x4733AA0 Offset: 0x4733AA0 VA: 0x4733AA0
	private void ComputeClanListPriority(List<ClanInfo> clanList) { }

	// RVA: 0x4733D6C Offset: 0x4733D6C VA: 0x4733D6C
	public void ProcessClanInfoFilter(uint clanAreaId, uint clanLevel, List<uint> clanTags, EClanApproval approvalState, uint playerLevel, uint brRank, uint csRank) { }

	// RVA: 0x47340F8 Offset: 0x47340F8 VA: 0x47340F8
	private bool CheckCanClanDisplay(ClanInfo info, uint clanAreaId, uint clanLevel, List<uint> clanTags, EClanApproval approvalState, uint playerLevel, uint brRank, uint csRank) { }

	// RVA: 0x473455C Offset: 0x473455C VA: 0x473455C
	private List<ClanInfo> GetFilteredFriendClanInfo(List<ClanInfo> clanList, uint clanAreaId, uint clanLevel, List<uint> clanTags, EClanApproval approvalState, uint playerLevel, uint brRank, uint csRank) { }

	// RVA: 0x4734968 Offset: 0x4734968 VA: 0x4734968
	private void Shuffle(List<ClanInfo> infoList) { }

	// RVA: 0x4733090 Offset: 0x4733090 VA: 0x4733090
	public void ShuffleFriendClanList() { }

	// RVA: 0x4734AA8 Offset: 0x4734AA8 VA: 0x4734AA8
	public void ClanPromotionPurchasing() { }

	// RVA: 0x4734D24 Offset: 0x4734D24 VA: 0x4734D24
	public string GetClanLevelRuleDesc(string key) { }

	// RVA: 0x47354A0 Offset: 0x47354A0 VA: 0x47354A0
	public List<FriendAccountInfo> get_ClanInviteRecommendInfoList() { }

	// RVA: 0x4727FA8 Offset: 0x4727FA8 VA: 0x4727FA8
	public ClanInviteeExtraInfo GetClanInviteeExtraInfo(ulong accountId) { }

	// RVA: 0x4735500 Offset: 0x4735500 VA: 0x4735500
	public void ProcessClanDiamondAwardSettingDesc(ClanDiamondAwardSettingDesc diamondAwardSettingDesc) { }

	// RVA: 0x4735568 Offset: 0x4735568 VA: 0x4735568
	public bool CheckHasPlayRecord() { }

	// RVA: 0x4724344 Offset: 0x4724344 VA: 0x4724344
	public bool CheckClanPrivilegeIsExpire() { }

	// RVA: 0x47357A0 Offset: 0x47357A0 VA: 0x47357A0
	public bool CheckIsClanPrivilegeItemID(uint itemID) { }

	// RVA: 0x4735820 Offset: 0x4735820 VA: 0x4735820
	public bool CanBuyClanPrivilege() { }

	// RVA: 0x473597C Offset: 0x473597C VA: 0x473597C
	public long GetClanPrivilegeRemainTimeStamp() { }

	// RVA: 0x47358A8 Offset: 0x47358A8 VA: 0x47358A8
	public long GetWaitClanPrivilegeTimeStamp() { }

	// RVA: 0x4735AE8 Offset: 0x4735AE8 VA: 0x4735AE8
	public bool CheckClanPrivilegeBubbleNeedShow() { }

	// RVA: 0x4735DC4 Offset: 0x4735DC4 VA: 0x4735DC4
	public void RequestClanPrivilegeRecords(bool isForce = false) { }

	// RVA: 0x47360F0 Offset: 0x47360F0 VA: 0x47360F0
	public void RequestClanInviteRecommend(bool isForce = false) { }

	// RVA: 0x473643C Offset: 0x473643C VA: 0x473643C
	private void FillClanRecommendExtraInfo(FriendAccountInfo accountInfo, Dictionary<ulong, ClanInviteeExtraInfo> extraInfoMap) { }

	// RVA: 0x47365D4 Offset: 0x47365D4 VA: 0x47365D4
	public void RequestClaimClanPrivilegeAward() { }

	// RVA: 0x47367BC Offset: 0x47367BC VA: 0x47367BC
	private void AddEmojiToClanMessage() { }

	// RVA: 0x4736A14 Offset: 0x4736A14 VA: 0x4736A14
	private bool CheckEmoteCanReply(ClanTrendMsgInfo trendInfo, uint emojiID) { }

	// RVA: 0x4736008 Offset: 0x4736008 VA: 0x4736008
	private bool CheckClanPrivilegeRecordValid() { }

	// RVA: 0x4736B8C Offset: 0x4736B8C VA: 0x4736B8C
	public void UpdateClanPrivilegeExpireTime(long expireTime) { }

	// RVA: 0x4736C68 Offset: 0x4736C68 VA: 0x4736C68
	public bool CheckPrivilegeIsEquipped() { }

	// RVA: 0x4736EAC Offset: 0x4736EAC VA: 0x4736EAC
	public void EquipClanPrivilege() { }

	// RVA: 0x47370BC Offset: 0x47370BC VA: 0x47370BC
	public void UpdateClanMemberPrivilegeTime(ulong accountId, long expireTime) { }

	// RVA: 0x47372D4 Offset: 0x47372D4 VA: 0x47372D4
	public string GetClanHackerRemindDetail(bool isMail = false) { }

	// RVA: 0x4737A58 Offset: 0x4737A58 VA: 0x4737A58
	public bool IsClanMemberHacker(ulong accountId) { }

	// RVA: 0x4737BF4 Offset: 0x4737BF4 VA: 0x4737BF4
	public string GetClanHackerTipDetail() { }

	// RVA: 0x4737FC0 Offset: 0x4737FC0 VA: 0x4737FC0
	public void .ctor() { }

	// RVA: 0x4739118 Offset: 0x4739118 VA: 0x4739118
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x47391A0 Offset: 0x47391A0 VA: 0x47391A0
	private void <RequestReadClanApplicationList>b__243_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x47392D8 Offset: 0x47392D8 VA: 0x47392D8
	private void <RequestExchangeClanBadge>b__244_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4739670 Offset: 0x4739670 VA: 0x4739670
	private void <RequestApplyDeputyCaptain>b__245_0(HttpErrorCode errorCode, object obj) { }

	[CompilerGenerated]
	// RVA: 0x473983C Offset: 0x473983C VA: 0x473983C
	private void <RequestClanList>b__247_0(HttpErrorCode errorCode, object obj) { }

	[CompilerGenerated]
	// RVA: 0x4739930 Offset: 0x4739930 VA: 0x4739930
	private void <SearchClanList>b__248_0(HttpErrorCode errorCode, object obj) { }

	[CompilerGenerated]
	// RVA: 0x4739CFC Offset: 0x4739CFC VA: 0x4739CFC
	private void <SearchClanList>b__253_0(HttpErrorCode errorCode, object obj) { }

	[CompilerGenerated]
	// RVA: 0x4739F58 Offset: 0x4739F58 VA: 0x4739F58
	private void <DismissClan>b__262_0(HttpErrorCode errorCode, object obj) { }

	[CompilerGenerated]
	// RVA: 0x473A014 Offset: 0x473A014 VA: 0x473A014
	private void <RequestActivityTrigger>b__268_0(HttpErrorCode errorCode, object obj) { }

	[CompilerGenerated]
	// RVA: 0x473A028 Offset: 0x473A028 VA: 0x473A028
	private void <ExtendClanScale>b__275_0(HttpErrorCode errorCode, object obj) { }

	[CompilerGenerated]
	// RVA: 0x473A454 Offset: 0x473A454 VA: 0x473A454
	private void <RequestClanRegionHonorLeaderBoard>b__349_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x473A58C Offset: 0x473A58C VA: 0x473A58C
	private void <RequestClanGlobalHonorLeaderBoard>b__350_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x473A6C4 Offset: 0x473A6C4 VA: 0x473A6C4
	private void <RequestClanActivenessAwardClaimedInfo>b__391_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x473A990 Offset: 0x473A990 VA: 0x473A990
	private void <RequestClanPersonalActivenessAwardClaimedInfo>b__394_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x473AC5C Offset: 0x473AC5C VA: 0x473AC5C
	private void <BatchGetClanInfoByClanIDs>b__413_0(HttpErrorCode errorCode, object obj) { }

	[CompilerGenerated]
	// RVA: 0x473ADF8 Offset: 0x473ADF8 VA: 0x473ADF8
	private void <ClanPromotionPurchasing>b__425_0(HttpErrorCode errorCode, object obj) { }

	[CompilerGenerated]
	// RVA: 0x473AFA8 Offset: 0x473AFA8 VA: 0x473AFA8
	private void <RequestClanPrivilegeRecords>b__440_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x473B090 Offset: 0x473B090 VA: 0x473B090
	private void <RequestClanInviteRecommend>b__441_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x473B638 Offset: 0x473B638 VA: 0x473B638
	private void <RequestClaimClanPrivilegeAward>b__445_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x473B800 Offset: 0x473B800 VA: 0x473B800
	public void <>iFixBaseProxy_OnCleanup() { }

	// RVA: 0x473B808 Offset: 0x473B808 VA: 0x473B808
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x473B810 Offset: 0x473B810 VA: 0x473B810
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LuckyBagState // TypeDefIndex: 25569
{

	// Fields
	public int value__; // 0x0
	public const UIModelClan.LuckyBagState None = 0;
	public const UIModelClan.LuckyBagState Expired = 1;
	public const UIModelClan.LuckyBagState DrawOver = 2;
	public const UIModelClan.LuckyBagState Drawed = 3;
	public const UIModelClan.LuckyBagState CanDraw = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum BoxStatus // TypeDefIndex: 25570
{

	// Fields
	public int value__; // 0x0
	public const UIModelClan.BoxStatus None = 0;
	public const UIModelClan.BoxStatus Unavailable = 1;
	public const UIModelClan.BoxStatus Available = 2;
	public const UIModelClan.BoxStatus Claimed = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25571
{

	// Fields
	public static readonly UIModelClan.<>c <>9; // 0x0
	public static Predicate<ClanMember> <>9__178_0; // 0x8
	public static Comparison<ClanActiveShowDesc> <>9__202_0; // 0x10
	public static Comparison<ClanBadgeItemInfo> <>9__220_0; // 0x18
	public static Comparison<ClanActivenessRecord> <>9__266_0; // 0x20
	public static Func<PresenceInfo, ulong> <>9__270_0; // 0x28
	public static Func<ClanMember, bool> <>9__270_1; // 0x30
	public static Action<HttpErrorCode, object> <>9__278_0; // 0x38
	public static Action <>9__283_1; // 0x40
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__301_0; // 0x48
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__305_2; // 0x50
	public static Predicate<ClanMember> <>9__333_0; // 0x58
	public static Comparison<ClanActivenessRecord> <>9__340_1; // 0x60
	public static Func<ClanMember, bool> <>9__341_0; // 0x68
	public static Func<ClanMember, ulong> <>9__341_1; // 0x70
	public static Func<ClanMember, uint> <>9__341_2; // 0x78
	public static Comparison<ClanActiveShowDesc> <>9__386_0; // 0x80
	public static Comparison<ClientClanActivenessAwardDesc> <>9__387_0; // 0x88
	public static Comparison<ClientClanActivenessAwardDesc> <>9__388_0; // 0x90
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__392_1; // 0x98
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__395_1; // 0xA0
	public static Comparison<ClanInfo> <>9__418_0; // 0xA8

	// Methods

	// RVA: 0x4742A8C Offset: 0x4742A8C VA: 0x4742A8C
	private static void .cctor() { }

	// RVA: 0x4742AF0 Offset: 0x4742AF0 VA: 0x4742AF0
	public void .ctor() { }

	// RVA: 0x4742AF8 Offset: 0x4742AF8 VA: 0x4742AF8
	internal bool <get_SelfTopClanMemberList>b__178_0(ClanMember temp) { }

	// RVA: 0x4742B88 Offset: 0x4742B88 VA: 0x4742B88
	internal int <get_ClanActiveShowList>b__202_0(ClanActiveShowDesc a, ClanActiveShowDesc b) { }

	// RVA: 0x4742BB4 Offset: 0x4742BB4 VA: 0x4742BB4
	internal int <SortTotalBagdeInfoList>b__220_0(ClanBadgeItemInfo a, ClanBadgeItemInfo b) { }

	// RVA: 0x4742C8C Offset: 0x4742C8C VA: 0x4742C8C
	internal int <AddMyActiveness>b__266_0(ClanActivenessRecord x, ClanActivenessRecord y) { }

	// RVA: 0x4742CB4 Offset: 0x4742CB4 VA: 0x4742CB4
	internal ulong <RefreshMemberPresences>b__270_0(PresenceInfo e) { }

	// RVA: 0x4742CCC Offset: 0x4742CCC VA: 0x4742CCC
	internal bool <RefreshMemberPresences>b__270_1(ClanMember a) { }

	// RVA: 0x4742D78 Offset: 0x4742D78 VA: 0x4742D78
	internal void <InviteToClan>b__278_0(HttpErrorCode errorCode, object obj) { }

	// RVA: 0x4742EB8 Offset: 0x4742EB8 VA: 0x4742EB8
	internal void <RequestAcceptClanInvitation>b__283_1() { }

	// RVA: 0x4742F34 Offset: 0x4742F34 VA: 0x4742F34
	internal CommonRewardItemInfo <GetRewardWndCfg_ByBatchDrawLuckyBagResult>b__301_0(BaseItemInfo item) { }

	// RVA: 0x4742F40 Offset: 0x4742F40 VA: 0x4742F40
	internal CommonRewardItemInfo <RequestDrawClanLuckyBag>b__305_2(BaseItemInfo item) { }

	// RVA: 0x4742F4C Offset: 0x4742F4C VA: 0x4742F4C
	internal bool <FindDeputyCaptain>b__333_0(ClanMember m) { }

	// RVA: 0x4742F6C Offset: 0x4742F6C VA: 0x4742F6C
	internal int <RequestClanMainPageInfo>b__340_1(ClanActivenessRecord x, ClanActivenessRecord y) { }

	// RVA: 0x4742F94 Offset: 0x4742F94 VA: 0x4742F94
	internal bool <GetBiggestPreweeklyActivenessMembers>b__341_0(ClanMember x) { }

	// RVA: 0x4742FB4 Offset: 0x4742FB4 VA: 0x4742FB4
	internal ulong <GetBiggestPreweeklyActivenessMembers>b__341_1(ClanMember x) { }

	// RVA: 0x4742FDC Offset: 0x4742FDC VA: 0x4742FDC
	internal uint <GetBiggestPreweeklyActivenessMembers>b__341_2(ClanMember member) { }

	// RVA: 0x4742FF4 Offset: 0x4742FF4 VA: 0x4742FF4
	internal int <ProcessClanActiveShowDesc>b__386_0(ClanActiveShowDesc a, ClanActiveShowDesc b) { }

	// RVA: 0x4743020 Offset: 0x4743020 VA: 0x4743020
	internal int <GetClanActivenessAwardDescs>b__387_0(ClientClanActivenessAwardDesc a, ClientClanActivenessAwardDesc b) { }

	// RVA: 0x474304C Offset: 0x474304C VA: 0x474304C
	internal int <GetClanPersonalActivenessAwardDescs>b__388_0(ClientClanActivenessAwardDesc a, ClientClanActivenessAwardDesc b) { }

	// RVA: 0x4743078 Offset: 0x4743078 VA: 0x4743078
	internal CommonRewardItemInfo <RequestClaimClanActivenessAward>b__392_1(BaseItemInfo item) { }

	// RVA: 0x4743084 Offset: 0x4743084 VA: 0x4743084
	internal CommonRewardItemInfo <RequestClaimClanPersonalActivenessAward>b__395_1(BaseItemInfo item) { }

	// RVA: 0x4743090 Offset: 0x4743090 VA: 0x4743090
	internal int <SortClanRecList>b__418_0(ClanInfo a, ClanInfo b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass219_0 // TypeDefIndex: 25572
{

	// Fields
	public UnlockedClanBadgeInfo unlockBadge; // 0x10

	// Methods

	// RVA: 0x47430FC Offset: 0x47430FC VA: 0x47430FC
	public void .ctor() { }

	// RVA: 0x4743104 Offset: 0x4743104 VA: 0x4743104
	internal bool <GetClanTotalBadgeInfoList>b__0(ClanBadgeItemInfo a) { }

	// RVA: 0x4743134 Offset: 0x4743134 VA: 0x4743134
	internal bool <GetClanTotalBadgeInfoList>b__1(ClanBadgeItemInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass240_0 // TypeDefIndex: 25573
{

	// Fields
	public UIModelClan <>4__this; // 0x10
	public int i; // 0x18
	public Predicate<ClanApplicationAndInvitationInfo> <>9__0; // 0x20

	// Methods

	// RVA: 0x4743164 Offset: 0x4743164 VA: 0x4743164
	public void .ctor() { }

	// RVA: 0x474316C Offset: 0x474316C VA: 0x474316C
	internal bool <SetClanApplicationDataRead>b__0(ClanApplicationAndInvitationInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass241_0 // TypeDefIndex: 25574
{

	// Fields
	public ulong applicantID; // 0x10

	// Methods

	// RVA: 0x4743210 Offset: 0x4743210 VA: 0x4743210
	public void .ctor() { }

	// RVA: 0x4743218 Offset: 0x4743218 VA: 0x4743218
	internal bool <RemoveDataFromClanApplicationList>b__0(ClanApplicationReadInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass244_0 // TypeDefIndex: 25575
{

	// Fields
	public CSExchangeClanBadgeRes data; // 0x10

	// Methods

	// RVA: 0x474323C Offset: 0x474323C VA: 0x474323C
	public void .ctor() { }

	// RVA: 0x4743244 Offset: 0x4743244 VA: 0x4743244
	internal bool <RequestExchangeClanBadge>b__1(ClanBadgeItemInfo item) { }

	// RVA: 0x4743274 Offset: 0x4743274 VA: 0x4743274
	internal bool <RequestExchangeClanBadge>b__2(ClanBadgeItemInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass249_0 // TypeDefIndex: 25576
{

	// Fields
	public Vector3 position; // 0x10

	// Methods

	// RVA: 0x47432A4 Offset: 0x47432A4 VA: 0x47432A4
	public void .ctor() { }

	// RVA: 0x47432AC Offset: 0x47432AC VA: 0x47432AC
	internal void <GetClanInfoByClanIdForQRScan>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass255_0 // TypeDefIndex: 25577
{

	// Fields
	public UIModelClan <>4__this; // 0x10
	public string waitKey; // 0x18
	public Action suc; // 0x20

	// Methods

	// RVA: 0x4743AAC Offset: 0x4743AAC VA: 0x4743AAC
	public void .ctor() { }

	// RVA: 0x4743AB4 Offset: 0x4743AB4 VA: 0x4743AB4
	internal void <RequestMyClanInfoInternal>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass260_0 // TypeDefIndex: 25578
{

	// Fields
	public UIModelClan <>4__this; // 0x10
	public bool sendRecruitToWorld; // 0x18
	public string name; // 0x20
	public string slogan; // 0x28
	public uint entry_type; // 0x30
	public uint entry_level; // 0x34
	public uint entry_rank; // 0x38
	public uint entry_csrank; // 0x3C
	public List<uint> tags; // 0x40

	// Methods

	// RVA: 0x4743B98 Offset: 0x4743B98 VA: 0x4743B98
	public void .ctor() { }

	// RVA: 0x4743BA0 Offset: 0x4743BA0 VA: 0x4743BA0
	internal void <RequestCreateClan>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass261_0 // TypeDefIndex: 25579
{

	// Fields
	public UIModelClan <>4__this; // 0x10
	public ulong playerid; // 0x18
	public EClanOperation operate; // 0x20

	// Methods

	// RVA: 0x4743FF8 Offset: 0x4743FF8 VA: 0x4743FF8
	public void .ctor() { }

	// RVA: 0x4744000 Offset: 0x4744000 VA: 0x4744000
	internal void <OperateClan>b__1(HttpErrorCode errorCode, object obj) { }

	// RVA: 0x4744418 Offset: 0x4744418 VA: 0x4744418
	internal void <OperateClan>b__2(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass261_1 // TypeDefIndex: 25580
{

	// Fields
	public CSChangeMemberTypeReq req; // 0x10
	public UIModelClan.<>c__DisplayClass261_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x4744914 Offset: 0x4744914 VA: 0x4744914
	public void .ctor() { }

	// RVA: 0x474491C Offset: 0x474491C VA: 0x474491C
	internal void <OperateClan>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass267_0 // TypeDefIndex: 25581
{

	// Fields
	public UIModelClan <>4__this; // 0x10
	public CSClanIDReq req; // 0x18
	public bool refreshPresent; // 0x20
	public bool forcePresence; // 0x21
	public object[] inviteData; // 0x28

	// Methods

	// RVA: 0x4744D24 Offset: 0x4744D24 VA: 0x4744D24
	public void .ctor() { }

	// RVA: 0x4744D2C Offset: 0x4744D2C VA: 0x4744D2C
	internal void <RequestMemberList>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass271_0 // TypeDefIndex: 25582
{

	// Fields
	public UIModelClan <>4__this; // 0x10
	public string announcement; // 0x18
	public string slogan; // 0x20
	public uint entryType; // 0x28
	public uint areaId; // 0x2C
	public uint playStyle; // 0x30
	public uint entry_level; // 0x34
	public uint entry_rank; // 0x38
	public uint entry_cs_rank; // 0x3C
	public uint[] tags; // 0x40
	public bool use_custom_badge; // 0x48

	// Methods

	// RVA: 0x474595C Offset: 0x474595C VA: 0x474595C
	public void .ctor() { }

	// RVA: 0x4745964 Offset: 0x4745964 VA: 0x4745964
	internal void <ModifyClanInfo>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass273_0 // TypeDefIndex: 25583
{

	// Fields
	public UIModelClan <>4__this; // 0x10
	public ClanIconType type; // 0x18
	public bool useCustomBadge; // 0x1C
	public uint badge_id; // 0x20
	public bool CloseWindow; // 0x24

	// Methods

	// RVA: 0x4745BEC Offset: 0x4745BEC VA: 0x4745BEC
	public void .ctor() { }

	// RVA: 0x4745BF4 Offset: 0x4745BF4 VA: 0x4745BF4
	internal void <ModifyClanBadge>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass274_0 // TypeDefIndex: 25584
{

	// Fields
	public UIModelClan <>4__this; // 0x10
	public string name; // 0x18

	// Methods

	// RVA: 0x4745E18 Offset: 0x4745E18 VA: 0x4745E18
	public void .ctor() { }

	// RVA: 0x4745E20 Offset: 0x4745E20 VA: 0x4745E20
	internal void <ModifyClanName>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass276_0 // TypeDefIndex: 25585
{

	// Fields
	public UIModelClan <>4__this; // 0x10
	public UIModelGameAssistantIntroduction modelGameAssist; // 0x18

	// Methods

	// RVA: 0x474627C Offset: 0x474627C VA: 0x474627C
	public void .ctor() { }

	// RVA: 0x4746284 Offset: 0x4746284 VA: 0x4746284
	internal void <RequestClanApplication>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass279_0 // TypeDefIndex: 25586
{

	// Fields
	public UIModelClan <>4__this; // 0x10
	public ulong inviteeId; // 0x18
	public bool needRefreshAssist; // 0x20

	// Methods

	// RVA: 0x474667C Offset: 0x474667C VA: 0x474667C
	public void .ctor() { }

	// RVA: 0x4746684 Offset: 0x4746684 VA: 0x4746684
	internal void <RequestApproveJoinClanApplication>b__0(HttpErrorCode errorCode, object obj) { }

	// RVA: 0x474676C Offset: 0x474676C VA: 0x474676C
	internal void <RequestApproveJoinClanApplication>b__1(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass283_0 // TypeDefIndex: 25587
{

	// Fields
	public UIModelClan <>4__this; // 0x10
	public ulong clanid; // 0x18
	public MailInfo mailInfo; // 0x20
	public bool needRefreshAssist; // 0x28

	// Methods

	// RVA: 0x4746854 Offset: 0x4746854 VA: 0x4746854
	public void .ctor() { }

	// RVA: 0x474685C Offset: 0x474685C VA: 0x474685C
	internal void <RequestAcceptClanInvitation>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass284_0 // TypeDefIndex: 25588
{

	// Fields
	public uint entryType; // 0x10
	public UIModelClan <>4__this; // 0x18
	public ulong clanid; // 0x20

	// Methods

	// RVA: 0x4746D88 Offset: 0x4746D88 VA: 0x4746D88
	public void .ctor() { }

	// RVA: 0x4746D90 Offset: 0x4746D90 VA: 0x4746D90
	internal void <RequestApplyForJoinClan>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass290_0 // TypeDefIndex: 25589
{

	// Fields
	public UIModelClan <>4__this; // 0x10
	public Action suc; // 0x18

	// Methods

	// RVA: 0x4747314 Offset: 0x4747314 VA: 0x4747314
	public void .ctor() { }

	// RVA: 0x474731C Offset: 0x474731C VA: 0x474731C
	internal void <ExitClan>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass298_0 // TypeDefIndex: 25590
{

	// Fields
	public UIModelClan <>4__this; // 0x10
	public bool isRefreshRequest; // 0x18

	// Methods

	// RVA: 0x4747658 Offset: 0x4747658 VA: 0x4747658
	public void .ctor() { }

	// RVA: 0x4747660 Offset: 0x4747660 VA: 0x4747660
	internal void <RequestClanLuckyBagsInfo>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass300_0 // TypeDefIndex: 25591
{

	// Fields
	public UIModelClan <>4__this; // 0x10
	public bool needResend; // 0x18
	public List<ulong> alreadyDisposeExistLuckyBag; // 0x20
	public List<ulong> alreadyDisposeSuccessLuckyBag; // 0x28
	public int originSuccessLuckyBag; // 0x30
	public Action <>9__2; // 0x38
	public Action <>9__3; // 0x40

	// Methods

	// RVA: 0x4747CAC Offset: 0x4747CAC VA: 0x4747CAC
	public void .ctor() { }

	// RVA: 0x4747CB4 Offset: 0x4747CB4 VA: 0x4747CB4
	internal void <RequestDrawAllClanLuckyBag>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4748714 Offset: 0x4748714 VA: 0x4748714
	internal void <RequestDrawAllClanLuckyBag>b__2() { }

	// RVA: 0x474873C Offset: 0x474873C VA: 0x474873C
	internal void <RequestDrawAllClanLuckyBag>b__3() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass300_1 // TypeDefIndex: 25592
{

	// Fields
	public List<DrawClanLuckyBagResultInfo> luckyBagResultInfoList; // 0x10
	public int i; // 0x18

	// Methods

	// RVA: 0x4748704 Offset: 0x4748704 VA: 0x4748704
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass300_2 // TypeDefIndex: 25593
{

	// Fields
	public int j; // 0x10
	public UIModelClan.<>c__DisplayClass300_1 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x474870C Offset: 0x474870C VA: 0x474870C
	public void .ctor() { }

	// RVA: 0x47487BC Offset: 0x47487BC VA: 0x47487BC
	internal bool <RequestDrawAllClanLuckyBag>b__1(ClanLuckyBag bag) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass303_0 // TypeDefIndex: 25594
{

	// Fields
	public List<ulong> curDisposeSuccessLuckyBag; // 0x10
	public int i; // 0x18
	public Predicate<ClanLuckyBag> <>9__0; // 0x20

	// Methods

	// RVA: 0x4748864 Offset: 0x4748864 VA: 0x4748864
	public void .ctor() { }

	// RVA: 0x474886C Offset: 0x474886C VA: 0x474886C
	internal bool <ShowBatchBrawLuckyBagTips>b__0(ClanLuckyBag a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass305_0 // TypeDefIndex: 25595
{

	// Fields
	public ulong bag_id; // 0x10
	public UIModelClan <>4__this; // 0x18
	public ClanLuckyBag luckyBag; // 0x20

	// Methods

	// RVA: 0x47488E4 Offset: 0x47488E4 VA: 0x47488E4
	public void .ctor() { }

	// RVA: 0x47488EC Offset: 0x47488EC VA: 0x47488EC
	internal bool <RequestDrawClanLuckyBag>b__0(ClanLuckyBag item) { }

	// RVA: 0x4748910 Offset: 0x4748910 VA: 0x4748910
	internal void <RequestDrawClanLuckyBag>b__1(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass319_0 // TypeDefIndex: 25596
{

	// Fields
	public ulong bag_id; // 0x10

	// Methods

	// RVA: 0x4749068 Offset: 0x4749068 VA: 0x4749068
	public void .ctor() { }

	// RVA: 0x4749070 Offset: 0x4749070 VA: 0x4749070
	internal bool <MarkLuckyBagAsClaimed>b__0(ClanLuckyBag x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass323_0 // TypeDefIndex: 25597
{

	// Fields
	public ulong accountID; // 0x10

	// Methods

	// RVA: 0x4749094 Offset: 0x4749094 VA: 0x4749094
	public void .ctor() { }

	// RVA: 0x474909C Offset: 0x474909C VA: 0x474909C
	internal bool <FindClanMemberByID>b__0(ClanMember member) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass334_0 // TypeDefIndex: 25598
{

	// Fields
	public ulong id; // 0x10

	// Methods

	// RVA: 0x47490CC Offset: 0x47490CC VA: 0x47490CC
	public void .ctor() { }

	// RVA: 0x47490D4 Offset: 0x47490D4 VA: 0x47490D4
	internal bool <GetClanMemberById>b__0(ClanMember m) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass340_0 // TypeDefIndex: 25599
{

	// Fields
	public UIModelClan <>4__this; // 0x10
	public CSGetClanMainPageInfoReq req; // 0x18

	// Methods

	// RVA: 0x4749104 Offset: 0x4749104 VA: 0x4749104
	public void .ctor() { }

	// RVA: 0x474910C Offset: 0x474910C VA: 0x474910C
	internal void <RequestClanMainPageInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass342_0 // TypeDefIndex: 25600
{

	// Fields
	public GuildWarMemberInfo item; // 0x10

	// Methods

	// RVA: 0x47499AC Offset: 0x47499AC VA: 0x47499AC
	public void .ctor() { }

	// RVA: 0x47499B4 Offset: 0x47499B4 VA: 0x47499B4
	internal bool <SetClanMemberClanWarData>b__0(ClanMember x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass351_0 // TypeDefIndex: 25601
{

	// Fields
	public ulong clanId; // 0x10

	// Methods

	// RVA: 0x47499EC Offset: 0x47499EC VA: 0x47499EC
	public void .ctor() { }

	// RVA: 0x47499F4 Offset: 0x47499F4 VA: 0x47499F4
	internal bool <GetRegionLeaderBoardItem>b__0(ClanLeaderboardItem x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass352_0 // TypeDefIndex: 25602
{

	// Fields
	public ulong clanId; // 0x10

	// Methods

	// RVA: 0x4749A18 Offset: 0x4749A18 VA: 0x4749A18
	public void .ctor() { }

	// RVA: 0x4749A20 Offset: 0x4749A20 VA: 0x4749A20
	internal bool <GetGlobalLeaderBoardItem>b__0(ClanLeaderboardItem x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass353_0 // TypeDefIndex: 25603
{

	// Fields
	public UIModelClan <>4__this; // 0x10
	public ulong clanId; // 0x18

	// Methods

	// RVA: 0x4749A44 Offset: 0x4749A44 VA: 0x4749A44
	public void .ctor() { }

	// RVA: 0x4749A4C Offset: 0x4749A4C VA: 0x4749A4C
	internal void <RequestClanWarTitleRecord>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass392_0 // TypeDefIndex: 25604
{

	// Fields
	public UIModelClan <>4__this; // 0x10
	public List<ClientClanActivenessAwardDesc> needClaimAwardDescs; // 0x18

	// Methods

	// RVA: 0x4749BA0 Offset: 0x4749BA0 VA: 0x4749BA0
	public void .ctor() { }

	// RVA: 0x4749BA8 Offset: 0x4749BA8 VA: 0x4749BA8
	internal void <RequestClaimClanActivenessAward>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass395_0 // TypeDefIndex: 25605
{

	// Fields
	public UIModelClan <>4__this; // 0x10
	public List<ClientClanActivenessAwardDesc> needClaimAwardDescs; // 0x18

	// Methods

	// RVA: 0x474A0D0 Offset: 0x474A0D0 VA: 0x474A0D0
	public void .ctor() { }

	// RVA: 0x474A0D8 Offset: 0x474A0D8 VA: 0x474A0D8
	internal void <RequestClaimClanPersonalActivenessAward>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass410_0 // TypeDefIndex: 25606
{

	// Fields
	public FriendAccountInfo info; // 0x10

	// Methods

	// RVA: 0x474A600 Offset: 0x474A600 VA: 0x474A600
	public void .ctor() { }

	// RVA: 0x474A608 Offset: 0x474A608 VA: 0x474A608
	internal bool <GetFriendClanList>b__0(FriendAccountInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass412_0 // TypeDefIndex: 25607
{

	// Fields
	public UIModelClan <>4__this; // 0x10
	public bool needRefreshAssist; // 0x18
	public bool needUpdateAssistData; // 0x19

	// Methods

	// RVA: 0x474A638 Offset: 0x474A638 VA: 0x474A638
	public void .ctor() { }

	// RVA: 0x474A640 Offset: 0x474A640 VA: 0x474A640
	internal void <BatchGetAssistClanInfoByClanIDs>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass421_0 // TypeDefIndex: 25608
{

	// Fields
	public uint tagId; // 0x10

	// Methods

	// RVA: 0x474AA14 Offset: 0x474AA14 VA: 0x474AA14
	public void .ctor() { }

	// RVA: 0x474AA1C Offset: 0x474AA1C VA: 0x474AA1C
	internal bool <CheckCanClanDisplay>b__0(uint id) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass422_0 // TypeDefIndex: 25609
{

	// Fields
	public ClanInfo clanInfo; // 0x10

	// Methods

	// RVA: 0x474AA2C Offset: 0x474AA2C VA: 0x474AA2C
	public void .ctor() { }

	// RVA: 0x474AA34 Offset: 0x474AA34 VA: 0x474AA34
	internal bool <GetFilteredFriendClanInfo>b__0(ClanInfo info) { }
}
