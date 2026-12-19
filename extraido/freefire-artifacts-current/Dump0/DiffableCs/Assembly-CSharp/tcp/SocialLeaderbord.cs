// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class SocialLeaderbord // TypeDefIndex: 2402
{

	// Methods

	// RVA: 0x2314F40 Offset: 0x2314F40 VA: 0x2314F40
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class LeaderboardData // TypeDefIndex: 2400
{

	// Fields
	[ProtoMember(1)]
	public uint br_rank; // 0x10
	[ProtoMember(2)]
	public uint cs_rank; // 0x14
	[ProtoMember(3)]
	public float br_head_kill_rate; // 0x18
	[ProtoMember(4)]
	public uint br_streak_wins; // 0x1C
	[ProtoMember(5)]
	public uint cs_streak_wins; // 0x20
	[ProtoMember(6)]
	public uint ep_level; // 0x24
	[ProtoMember(7)]
	public uint clan_weekly_activeness; // 0x28
	[ProtoMember(8)]
	public uint guild_war_points; // 0x2C
	[ProtoMember(9)]
	public uint br_peak_rank_pos; // 0x30
	[ProtoMember(10)]
	public uint cs_peak_rank_pos; // 0x34
	[ProtoMember(11)]
	public uint br_ranking_points; // 0x38
	[ProtoMember(12)]
	public uint cs_ranking_points; // 0x3C
	[ProtoMember(13)]
	public int prime_annually_points; // 0x40

	// Methods

	// RVA: 0x2314F48 Offset: 0x2314F48 VA: 0x2314F48
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum LeaderboardType // TypeDefIndex: 2401
{

	// Fields
	public int value__; // 0x0
	public const SocialLeaderbord.LeaderboardType NONE = 0;
	public const SocialLeaderbord.LeaderboardType BR_RANK = 1;
	public const SocialLeaderbord.LeaderboardType CS_RANK = 2;
	public const SocialLeaderbord.LeaderboardType BR_HEAD_KILL_RATE = 3;
	public const SocialLeaderbord.LeaderboardType BR_STREAK_WINS = 4;
	public const SocialLeaderbord.LeaderboardType CS_STREAK_WINS = 5;
	public const SocialLeaderbord.LeaderboardType EP_LEVEL = 6;
	public const SocialLeaderbord.LeaderboardType CLAN_WEEKLY_ACTIVENESS = 7;
	public const SocialLeaderbord.LeaderboardType GUILD_WAR_POINTS = 8;
	public const SocialLeaderbord.LeaderboardType PRIME = 9;
}
