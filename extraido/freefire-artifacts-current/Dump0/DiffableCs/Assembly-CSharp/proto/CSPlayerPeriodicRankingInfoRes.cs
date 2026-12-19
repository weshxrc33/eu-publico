// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPlayerPeriodicRankingInfoRes // TypeDefIndex: 9027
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
	public uint cur_rank_points; // 0x28
	[ProtoMember(7)]
	public uint ranking_protect_points; // 0x2C
	[ProtoMember(8)]
	public uint games_played; // 0x30
	[ProtoMember(9)]
	public uint game_round_played; // 0x34
	[ProtoMember(10)]
	public PeriodicRankingInfo last_season_info; // 0x38
	[ProtoMember(11)]
	public uint wins; // 0x40
	[ProtoMember(12)]
	public uint kills; // 0x44
	[ProtoMember(13)]
	public uint damage; // 0x48
	[ProtoMember(14)]
	public uint head_shot_kills; // 0x4C
	[ProtoMember(15)]
	public uint assists; // 0x50
	[ProtoMember(16)]
	public uint deaths; // 0x54
	[ProtoMember(17)]
	public uint double_kills; // 0x58
	[ProtoMember(18)]
	public uint four_kills; // 0x5C
	[ProtoMember(19)]
	public bool reset_reward; // 0x60
	[ProtoMember(20)]
	public uint season_reset_rank; // 0x64
	[ProtoMember(21)]
	public uint ranking_bot_points; // 0x68

	// Methods

	// RVA: 0x3CA9934 Offset: 0x3CA9934 VA: 0x3CA9934
	public void .ctor() { }
}
