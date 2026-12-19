// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LeaderBoardInfo // TypeDefIndex: 26355
{

	// Fields
	public ulong account_id; // 0x10
	public string name; // 0x18
	public uint badge_id; // 0x20
	public uint current_rank; // 0x24
	public uint last_rank; // 0x28
	public float score; // 0x2C
	public long play_time; // 0x30
	public uint win_times; // 0x38
	public uint kill_times; // 0x3C
	public float win_rating; // 0x40
	public float kill_rating; // 0x44
	public float kda; // 0x48
	public string portrait; // 0x50
	public uint ladder_rank; // 0x58
	public uint peak_rank_pos; // 0x5C
	public uint ep_Badge_cnt; // 0x60
	public int has_EP; // 0x64
	public string region; // 0x68
	public uint honor; // 0x70
	public uint clanlevel; // 0x74
	public double leaderboard_score; // 0x78
	public float kill_death_rating; // 0x80
	public uint external_type; // 0x84
	public uint cs_rank; // 0x88
	public uint cs_rankpoint; // 0x8C
	public uint cs_peak_rank_pos; // 0x90
	public uint br_rank; // 0x94
	public uint br_rankpoint; // 0x98
	public int cs_daily_delta_ranking_points; // 0x9C
	public int daily_delta_ranking_points; // 0xA0
	public uint periodic_rank; // 0xA4
	public uint periodic_ranking_points; // 0xA8
	public uint cs_peak_tournament_points; // 0xAC
	public uint cs_peak_tournament_pos; // 0xB0
	public ulong clan_id; // 0xB8
	public uint clan_active_points; // 0xC0
	public uint clan_active_points_total; // 0xC4
	public uint clanArms; // 0xC8
	public BaseProfileInfo profile_info; // 0xD0
	public TeamLeaderboardProfile team_profile_info; // 0xD8
	public uint[] SelectedItemSlots; // 0xE0
	public ulong limited_event_score; // 0xE8
	public Dictionary<uint, Dictionary<uint, HuntingGroundLikePVERecords>> HGSnowFriendsRecordDict; // 0xF0
	public bool hideInfo; // 0xF8
	public ClanInfo clan_info; // 0x100
	public uint m_nofityID; // 0x108
	public uint RankIconDisplayType; // 0x10C
	public string custom_badge; // 0x110
	public bool use_custom_badge; // 0x118
	public uint realScore; // 0x11C
	public uint realRank; // 0x120
	public bool IsFriendLeaderBoard; // 0x124
	public uint hippo_rank; // 0x128
	public uint hippo_ranking_points; // 0x12C
	public uint hippo_total_profit; // 0x130
	public uint hippo_total_worth; // 0x134
	public Dictionary<uint, uint> LimitedTimeRankScore; // 0x138
	public bool PrimeLeaderboardAnonymous; // 0x140
	public uint PrimeLevel; // 0x144
	public int PrimePointsMonthly; // 0x148
	public int PrimePointsYearly; // 0x14C
	public int PrimePointsTotally; // 0x150
	public uint headshot_kills; // 0x154
	public uint headshots; // 0x158
	public uint hitCount; // 0x15C
	public bool isAccountProfileNull; // 0x160

	// Methods

	// RVA: 0x49D25F4 Offset: 0x49D25F4 VA: 0x49D25F4
	public HuntingGroundLikePVERecords GetHGSnowFriendsRecordByGameModeAndDifficulty(uint gamemode, uint difficulty) { }

	[IDTag(0)]
	// RVA: 0x49D26EC Offset: 0x49D26EC VA: 0x49D26EC
	private static void SetLeaderBoardInfo(LeaderBoardInfo info, AccountLeaderboardItem item) { }

	[IDTag(2)]
	// RVA: 0x49D2AAC Offset: 0x49D2AAC VA: 0x49D2AAC
	private static void SetLeaderBoardInfo(LeaderBoardInfo info, ClanInfo item) { }

	[IDTag(1)]
	// RVA: 0x49D2B9C Offset: 0x49D2B9C VA: 0x49D2B9C
	private static void SetLeaderBoardInfo(LeaderBoardInfo info, ClanLeaderboardItem item) { }

	[IDTag(3)]
	// RVA: 0x49D2D14 Offset: 0x49D2D14 VA: 0x49D2D14
	private static void SetLeaderBoardInfo(LeaderBoardInfo info, TeamLeaderboardItem item) { }

	// RVA: 0x49D2958 Offset: 0x49D2958 VA: 0x49D2958
	private static void SetLeaderBoardStatsData(LeaderBoardInfo info, AccountInfoWithStats stat) { }

	// RVA: 0x49D2E0C Offset: 0x49D2E0C VA: 0x49D2E0C
	public static DetailedTCStats parseDetailTcStats(string detailed_stats) { }

	// RVA: 0x49D2FE0 Offset: 0x49D2FE0 VA: 0x49D2FE0
	private static DetailStats parseDetailStats(string detailed_stats) { }

	[IDTag(0)]
	// RVA: 0x49CD7D8 Offset: 0x49CD7D8 VA: 0x49CD7D8
	public static LeaderBoardInfo op_Implicit(AccountLeaderboardItem item) { }

	[IDTag(2)]
	// RVA: 0x49CE1D8 Offset: 0x49CE1D8 VA: 0x49CE1D8
	public static LeaderBoardInfo op_Implicit(ClanInfo item) { }

	[IDTag(1)]
	// RVA: 0x49CDFD4 Offset: 0x49CDFD4 VA: 0x49CDFD4
	public static LeaderBoardInfo op_Implicit(ClanLeaderboardItem item) { }

	[IDTag(3)]
	// RVA: 0x49CEC84 Offset: 0x49CEC84 VA: 0x49CEC84
	public static LeaderBoardInfo op_Implicit(TeamLeaderboardItem item) { }

	// RVA: 0x49D31B4 Offset: 0x49D31B4 VA: 0x49D31B4
	public void .ctor(FriendAccountInfo info, uint type, bool is_ranking) { }

	// RVA: 0x49D38D0 Offset: 0x49D38D0 VA: 0x49D38D0
	public void .ctor(FriendAccountInfo info) { }

	// RVA: 0x49D0D14 Offset: 0x49D0D14 VA: 0x49D0D14
	public void .ctor() { }

	// RVA: 0x49D3B90 Offset: 0x49D3B90 VA: 0x49D3B90
	public uint GetChampionshipTrailKills() { }
}
