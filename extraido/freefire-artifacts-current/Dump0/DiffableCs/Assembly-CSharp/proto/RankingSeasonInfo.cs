// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankingSeasonInfo : IMessage // TypeDefIndex: 10349
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public long open_time; // 0x18
	[ProtoMember(3)]
	public long end_time; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string season_name; // 0x28
	[ProtoMember(5)]
	public uint starting_ranking_points; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string map_id; // 0x38
	[ProtoMember(7)]
	public uint season_award_id; // 0x40
	[ProtoMember(8)]
	public uint season_award_rank; // 0x44
	[ProtoMember(9)]
	[DefaultValue("")]
	public string season_award_url; // 0x48
	[DefaultValue("")]
	[ProtoMember(10)]
	public string season_bg_url; // 0x50
	[ProtoMember(11)]
	public uint season_peak_award_id; // 0x58
	[ProtoMember(12)]
	public uint season_peak_award_rank; // 0x5C
	[ProtoMember(13)]
	public bool heroic_mark_switch; // 0x60
	[ProtoMember(14)]
	[DefaultValue("")]
	public string new_season_tip; // 0x68
	[ProtoMember(15)]
	[DefaultValue("")]
	public string season_reward_bg_url; // 0x70
	[ProtoMember(16)]
	public uint award_sessions; // 0x78
	[ProtoMember(17, IsPacked = true)]
	public uint[] season_award_preview_rank; // 0x80
	[ProtoMember(18)]
	public uint big_reward_id; // 0x88
	[ProtoMember(19)]
	[DefaultValue("")]
	public string season_name_url; // 0x90
	[ProtoMember(20)]
	public bool show_season_theme; // 0x98
	[DefaultValue("")]
	[ProtoMember(21)]
	public string season_theme_name; // 0xA0
	[ProtoMember(22)]
	public uint end_count_down; // 0xA8

	// Methods

	// RVA: 0x3EBBD54 Offset: 0x3EBBD54 VA: 0x3EBBD54
	public void .ctor() { }

	// RVA: 0x3EBBE28 Offset: 0x3EBBE28 VA: 0x3EBBE28 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
