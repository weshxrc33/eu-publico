// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SASysMatchData // TypeDefIndex: 10162
{

	// Fields
	[ProtoMember(1)]
	public uint match_index; // 0x10
	[ProtoMember(2)]
	public uint add_prestige; // 0x14
	[ProtoMember(3)]
	public ulong match_id; // 0x18
	[ProtoMember(4)]
	public uint game_mode; // 0x20
	[ProtoMember(5)]
	public uint match_mode; // 0x24
	[ProtoMember(6)]
	public uint ranking_rating_point; // 0x28
	[ProtoMember(7)]
	public uint rank; // 0x2C
	[ProtoMember(8)]
	public uint kills; // 0x30
	[ProtoMember(9)]
	public uint assists; // 0x34
	[ProtoMember(10)]
	public uint headshot_count; // 0x38
	[ProtoMember(11)]
	public bool is_win_mvp; // 0x3C
	[ProtoMember(12)]
	public ERanking.RankingMedalType ranking_medal_type; // 0x40
	[ProtoMember(13, IsPacked = true)]
	public uint[] match_event_achievements; // 0x48
	[ProtoMember(15)]
	public SASysMatchData.MatchTag tag; // 0x50
	[ProtoMember(16)]
	public uint end_time; // 0x54
	[ProtoMember(17, IsPacked = true)]
	public uint[] personal_medals; // 0x58
	[ProtoMember(18)]
	public uint damage; // 0x60
	[ProtoMember(19)]
	public uint revival_count; // 0x64
	[ProtoMember(20)]
	public uint map_id; // 0x68
	[ProtoMember(21)]
	public SASysMatchData.MatchTag next_tag; // 0x6C

	// Methods

	// RVA: 0x3DBB42C Offset: 0x3DBB42C VA: 0x3DBB42C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MatchTag // TypeDefIndex: 10161
{

	// Fields
	public int value__; // 0x0
	public const SASysMatchData.MatchTag NONE = 0;
	public const SASysMatchData.MatchTag SPECIAL_HIGHLIGHT = 1;
	public const SASysMatchData.MatchTag NORMAL_HIGHLIGHT = 2;
	public const SASysMatchData.MatchTag GOLD_MEDAL = 3;
	public const SASysMatchData.MatchTag SILVER_MEDAL = 4;
	public const SASysMatchData.MatchTag MULTI_BADGE = 5;
	public const SASysMatchData.MatchTag WIN_MVP = 6;
}
