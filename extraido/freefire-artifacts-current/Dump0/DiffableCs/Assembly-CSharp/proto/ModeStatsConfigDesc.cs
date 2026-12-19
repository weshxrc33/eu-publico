// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ModeStatsConfigDesc // TypeDefIndex: 10872
{

	// Fields
	[ProtoMember(1)]
	public uint game_mode; // 0x10
	[ProtoMember(2)]
	public uint season_id; // 0x14
	[ProtoMember(3)]
	public bool cs_rank_display; // 0x18
	[ProtoMember(4)]
	public bool br_rank_display; // 0x19
	[ProtoMember(5)]
	public bool kill_display; // 0x1A
	[ProtoMember(6)]
	public bool death_display; // 0x1B
	[ProtoMember(7)]
	public bool assist_display; // 0x1C
	[ProtoMember(8)]
	public bool kda_display; // 0x1D
	[ProtoMember(9)]
	public bool matches_display; // 0x1E
	[ProtoMember(10)]
	public uint gopos; // 0x20
	[ProtoMember(11)]
	[DefaultValue("")]
	public string sub_gopos; // 0x28
	[ProtoMember(12)]
	public uint order; // 0x30
	[ProtoMember(13)]
	public uint size; // 0x34
	[ProtoMember(14, IsPacked = true)]
	public uint[] score_keys; // 0x38
	[ProtoMember(15, IsPacked = true)]
	public uint[] score_params; // 0x40
	[ProtoMember(16)]
	public long start_time; // 0x48
	[ProtoMember(17)]
	public long end_time; // 0x50
	[ProtoMember(18)]
	public ELeaderboard.LeaderboardMainType main_type; // 0x58

	// Methods

	// RVA: 0x40A8D7C Offset: 0x40A8D7C VA: 0x40A8D7C
	public void .ctor() { }
}
