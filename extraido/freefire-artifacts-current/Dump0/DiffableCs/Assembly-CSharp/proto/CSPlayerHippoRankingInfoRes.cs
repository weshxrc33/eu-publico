// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPlayerHippoRankingInfoRes // TypeDefIndex: 9560
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint season_id; // 0x18
	[ProtoMember(3)]
	public uint rank; // 0x1C
	[ProtoMember(4)]
	public uint max_rank; // 0x20
	[ProtoMember(5)]
	public uint ranking_points; // 0x24
	[ProtoMember(6)]
	public bool show_rank; // 0x28
	[ProtoMember(7)]
	public HippoRankingInfo last_season_info; // 0x30
	[ProtoMember(8)]
	public uint ranking_bot_points; // 0x38
	[ProtoMember(9)]
	public uint peak_rank_pos; // 0x3C
	[ProtoMember(10)]
	public bool reset_reward; // 0x40
	[ProtoMember(11)]
	public uint season_reset_rank; // 0x44
	[ProtoMember(12)]
	public uint games_played; // 0x48
	[ProtoMember(13)]
	public uint streak_wins; // 0x4C
	[ProtoMember(14)]
	public bool show_br_rank; // 0x50
	[ProtoMember(15)]
	public uint mmr; // 0x54
	[ProtoMember(16)]
	public int streak_result_total; // 0x58
	[ProtoMember(17)]
	public uint rank_group; // 0x5C
	[ProtoMember(18)]
	public uint total_profit; // 0x60

	// Methods

	// RVA: 0x3DAEAC4 Offset: 0x3DAEAC4 VA: 0x3DAEAC4
	public void .ctor() { }
}
