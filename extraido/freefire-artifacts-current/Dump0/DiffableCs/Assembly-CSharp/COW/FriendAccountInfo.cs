// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FriendAccountInfo : IComparable<FriendAccountInfo>, IGameAssistItemData, IEventContext // TypeDefIndex: 25905
{

	// Fields
	private static readonly Dictionary<uint, int> AccountPresenceSortOrder; // 0x0
	public ulong account_id; // 0x10
	public uint account_type; // 0x18
	public string nickname; // 0x20
	public uint level; // 0x28
	public uint exp; // 0x2C
	public EPresence.AccountPresence presence; // 0x30
	public EPresence.SocialPresence socialPresence; // 0x34
	public EPresence.AccountCraftLandEditStatus craftlandPresence; // 0x38
	public NDBAPALGBFN presenceGameMode; // 0x3C
	public JAOINJHFCPM presenceMatchMode; // 0x40
	public uint presenceMapID; // 0x44
	public string external_id; // 0x48
	public ulong external_platform_id; // 0x50
	public string workshop_code; // 0x58
	public string workshop_map; // 0x60
	public uint external_type; // 0x68
	public EAccountAdscription account_adscription; // 0x6C
	public string external_name; // 0x70
	public string portrait; // 0x78
	public string region; // 0x80
	public ulong groupId; // 0x88
	public double solo_score; // 0x90
	public double duo_score; // 0x98
	public double quad_score; // 0xA0
	public AccountInfoWithStats solo_stats_ranking; // 0xA8
	public AccountInfoWithStats duo_stats_ranking; // 0xB0
	public AccountInfoWithStats quad_stats_ranking; // 0xB8
	public AccountInfoWithStats solo_stats_casual; // 0xC0
	public AccountInfoWithStats duo_stats_casual; // 0xC8
	public AccountInfoWithStats quad_stats_casual; // 0xD0
	public AccountInfoWithStats cs_stats; // 0xD8
	public bool is_friend; // 0xE0
	public uint friend_intimacy; // 0xE4
	public uint rank; // 0xE8
	public uint ranking_points; // 0xEC
	public uint peak_rank_pos; // 0xF0
	public uint csrank; // 0xF4
	public uint csranking_points; // 0xF8
	public uint cspeak_rank_pos; // 0xFC
	public uint periodic_rank; // 0x100
	public uint periodic_ranking_points; // 0x104
	public uint hippo_rank; // 0x108
	public uint hippo_ranking_points; // 0x10C
	public uint hippo_total_profit; // 0x110
	public uint hippo_total_worth; // 0x114
	public int daily_delta_ranking_points; // 0x118
	public int cs_daily_delta_ranking_points; // 0x11C
	public bool hide_personal_info; // 0x120
	public string clan_name; // 0x128
	public ulong clan_id; // 0x130
	public ulong championship_team_id; // 0x138
	public string championship_team_name; // 0x140
	public uint championship_team_member_num; // 0x148
	public uint banner_id; // 0x14C
	public uint headpic_id; // 0x150
	public uint pin_id; // 0x154
	public uint title_id; // 0x158
	public uint ep_badgeId; // 0x15C
	public bool is_ep; // 0x160
	public uint ep_badge_count; // 0x164
	public bool ShowRank; // 0x168
	public bool ShowCSRank; // 0x169
	public bool ShowBRRank; // 0x16A
	public bool ShowBRRatingCertification; // 0x16B
	public RankingCertificationSummary br_rating_certification; // 0x170
	public bool ShowCSRatingCertification; // 0x178
	public RankingCertificationSummary cs_rating_certification; // 0x180
	public bool ShowCSPeakTournamentRank; // 0x188
	public uint cs_peak_tournament_rank_pos; // 0x18C
	public uint cs_peak_points; // 0x190
	public long LastLoginAt; // 0x198
	public uint Role; // 0x1A0
	public bool FriendSpectateDisable; // 0x1A4
	public bool isCommonFriend; // 0x1A5
	public bool isClanmate; // 0x1A6
	public bool isRecentMate; // 0x1A7
	public bool is_cs_ranking_ban; // 0x1A8
	public EClanInviteRecommendTier ClanRecommendTier; // 0x1AC
	public bool ClanRecommendIsGold; // 0x1B0
	public bool ClanRecommendIsSilver; // 0x1B1
	public bool ClanRecommendIsMvp; // 0x1B2
	public double ClanRecommendScore; // 0x1B8
	public uint ClanRecommendKillCount; // 0x1C0
	public uint ClanRecommendRescueCount; // 0x1C4
	public uint ClanRecommendReviveCount; // 0x1C8
	public Dictionary<uint, uint> LimitedTimeRankScore; // 0x1D0
	public uint friendNumInSameChampionshipTeam; // 0x1D8
	public long updateTime; // 0x1E0
	public long createTime; // 0x1E8
	public uint veteranTag; // 0x1F0
	public EAttendance.PreVeteranActionType preVeteranType; // 0x1F4
	public ESocial.Gender gender; // 0x1F8
	public ESocial.Language language; // 0x1FC
	public ESocial.ModePrefer modePrefer; // 0x200
	public ESocial.TimeActive timeActive; // 0x204
	public string signature; // 0x208
	public List<SocialHighLight> social_highlights; // 0x210
	public SocialHighLight br_social_highlight; // 0x218
	public SocialHighLight cs_social_highlight; // 0x220
	public SocialHighLight common_social_highlight; // 0x228
	public LeaderboardTitleInfo leaderboard_title; // 0x230
	public ulong RoomID; // 0x238
	public uint RoomType; // 0x240
	public uint RoomMember; // 0x244
	public uint RoomMaxMember; // 0x248
	public uint social_status; // 0x24C
	public bool isOnlyId; // 0x250
	public uint group_member_cnt; // 0x254
	public uint group_mode; // 0x258
	public bool HalfwayJoinEnabled; // 0x25C
	public EGroup.PlayerDisplayState display_state; // 0x260
	public ERecommandReason recommand_reason; // 0x264
	public uint priority; // 0x268
	public List<HuntingGroundLikePVEInfo> HGSnowRecords; // 0x270
	public string externalIcon; // 0x278
	public EAccount.ExternalIconStatus externalIconStatus; // 0x280
	public EAccount.ExternalIconShowType externalIconShowType; // 0x284
	public string releaseVersion; // 0x288
	public ulong veteranExpireTime; // 0x290
	public uint friendIntimacyValue; // 0x298
	[CompilerGenerated]
	private ulong <UGCFriendIntimacyVersion>k__BackingField; // 0x2A0
	public bool membership_state; // 0x2A8
	public BadgeInfo equipBadgeInfo; // 0x2B0
	public PrimePrivilegeDetail primeInfo; // 0x2B8
	public WorkshopAccountSummaryInfo workshop_summary_info; // 0x2C0
	public uint avatarFrameID; // 0x2C8
	private ELobbyAssistDataType m_SubType; // 0x2CC
	private ulong m_AssistId; // 0x2D0
	private bool m_HasRead; // 0x2D8
	public bool HasAddDataToRead; // 0x2D9
	private bool m_NeedHideLine; // 0x2DA

	// Properties
	public ulong UGCFriendIntimacyVersion { get; set; }
	public string ReleaseVersion { get; set; }
	public bool HasRead { get; set; }
	public ELobbyAssistDataType SubType { get; set; }
	public bool NeedHideLine { get; set; }
	public ulong Assist_Id { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x483CA18 Offset: 0x483CA18 VA: 0x483CA18
	public ulong get_UGCFriendIntimacyVersion() { }

	[CompilerGenerated]
	// RVA: 0x483CA20 Offset: 0x483CA20 VA: 0x483CA20
	public void set_UGCFriendIntimacyVersion(ulong value) { }

	// RVA: 0x483CA28 Offset: 0x483CA28 VA: 0x483CA28
	public string get_ReleaseVersion() { }

	// RVA: 0x483CAD8 Offset: 0x483CAD8 VA: 0x483CAD8
	public void set_ReleaseVersion(string value) { }

	// RVA: 0x483CB40 Offset: 0x483CB40 VA: 0x483CB40 Slot: 11
	public bool get_HasRead() { }

	// RVA: 0x483CBA0 Offset: 0x483CBA0 VA: 0x483CBA0 Slot: 12
	public void set_HasRead(bool value) { }

	// RVA: 0x483CC00 Offset: 0x483CC00 VA: 0x483CC00 Slot: 7
	public ELobbyAssistDataType get_SubType() { }

	// RVA: 0x483CC60 Offset: 0x483CC60 VA: 0x483CC60 Slot: 8
	public void set_SubType(ELobbyAssistDataType value) { }

	// RVA: 0x483CCC8 Offset: 0x483CCC8 VA: 0x483CCC8 Slot: 9
	public bool get_NeedHideLine() { }

	// RVA: 0x483CD28 Offset: 0x483CD28 VA: 0x483CD28 Slot: 10
	public void set_NeedHideLine(bool value) { }

	// RVA: 0x483CD90 Offset: 0x483CD90 VA: 0x483CD90 Slot: 5
	public ulong get_Assist_Id() { }

	// RVA: 0x483CDF0 Offset: 0x483CDF0 VA: 0x483CDF0 Slot: 6
	public void set_Assist_Id(ulong value) { }

	// RVA: 0x483CE58 Offset: 0x483CE58 VA: 0x483CE58
	public void .ctor() { }

	// RVA: 0x483CF2C Offset: 0x483CF2C VA: 0x483CF2C
	public void .ctor(ulong id, bool friend_flag) { }

	// RVA: 0x483D024 Offset: 0x483D024 VA: 0x483D024
	public void CopyFromAccountInfoWithPresence(AccountInfoWithPresence info) { }

	// RVA: 0x483D828 Offset: 0x483D828 VA: 0x483D828
	private void ProcessSocialHighlight(List<SocialHighLight> socialhighlights) { }

	// RVA: 0x483D6D4 Offset: 0x483D6D4 VA: 0x483D6D4
	private AccountInfoWithStats CreateEmptyAccountInfoStats() { }

	// RVA: 0x483DBDC Offset: 0x483DBDC VA: 0x483DBDC
	public void CopyFromBaseProfileInfo(BaseProfileInfo info) { }

	// RVA: 0x483DD94 Offset: 0x483DD94 VA: 0x483DD94
	public void CopyFromAccountInfoBasic(AccountInfoBasic info) { }

	// RVA: 0x483D798 Offset: 0x483D798 VA: 0x483D798
	public void SetSocialInfo(SocialBasicInfo info) { }

	// RVA: 0x483E088 Offset: 0x483E088 VA: 0x483E088
	public void SetRecommandReson(ERecommandReason recommandReason) { }

	// RVA: 0x483E0F0 Offset: 0x483E0F0 VA: 0x483E0F0 Slot: 4
	public int CompareTo(FriendAccountInfo other) { }

	// RVA: 0x483E628 Offset: 0x483E628 VA: 0x483E628 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x483E714 Offset: 0x483E714 VA: 0x483E714 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x483E778 Offset: 0x483E778 VA: 0x483E778
	public Dictionary<uint, int> GetAccountPresenceSortOrder() { }

	// RVA: 0x483E82C Offset: 0x483E82C VA: 0x483E82C Slot: 14
	public bool CheckAssistStateIsFit(bool checkNewMessage) { }

	// RVA: 0x483E8E0 Offset: 0x483E8E0 VA: 0x483E8E0 Slot: 13
	public bool CheckCanAddToList() { }

	// RVA: 0x483EA94 Offset: 0x483EA94 VA: 0x483EA94 Slot: 15
	public void AddDataToViewList(uint index, List<IGameAssistItemData> list) { }

	// RVA: 0x483EDA4 Offset: 0x483EDA4 VA: 0x483EDA4
	public bool InSceneEdit() { }

	// RVA: 0x483EE20 Offset: 0x483EE20 VA: 0x483EE20
	private static void .cctor() { }

	// RVA: 0x483EF98 Offset: 0x483EF98 VA: 0x483EF98
	public bool <>iFixBaseProxy_Equals(object P0) { }

	// RVA: 0x483EFA0 Offset: 0x483EFA0 VA: 0x483EFA0
	public int <>iFixBaseProxy_GetHashCode() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass159_0 // TypeDefIndex: 25904
{

	// Fields
	public FriendAccountInfo <>4__this; // 0x10
	public FriendAccountInfo other; // 0x18

	// Methods

	// RVA: 0x483E620 Offset: 0x483E620 VA: 0x483E620
	public void .ctor() { }

	// RVA: 0x483EFA8 Offset: 0x483EFA8 VA: 0x483EFA8
	internal bool <CompareTo>b__0(TeamMemberWithAccountInfo e) { }

	// RVA: 0x483EFE0 Offset: 0x483EFE0 VA: 0x483EFE0
	internal bool <CompareTo>b__1(TeamMemberWithAccountInfo e) { }
}
