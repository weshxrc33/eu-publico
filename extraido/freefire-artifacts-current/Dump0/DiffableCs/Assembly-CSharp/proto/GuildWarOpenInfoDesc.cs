// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GuildWarOpenInfoDesc : IMessage, IComparable<GuildWarOpenInfoDesc> // TypeDefIndex: 10338
{

	// Fields
	[ProtoMember(1)]
	public uint season_id; // 0x10
	[ProtoMember(2)]
	public uint round_id; // 0x14
	[ProtoMember(3)]
	public long season_start_time; // 0x18
	[ProtoMember(4)]
	public long season_end_time; // 0x20
	[ProtoMember(5)]
	public long pre_heat_start_time; // 0x28
	[ProtoMember(6)]
	public long match_start_time; // 0x30
	[ProtoMember(7)]
	public long match_end_time; // 0x38
	[ProtoMember(8)]
	public long settlement_end_time; // 0x40
	[ProtoMember(9)]
	public bool slap_is_open; // 0x48
	[DefaultValue("")]
	[ProtoMember(10)]
	public string slap_cdn; // 0x50
	[ProtoMember(11)]
	public List<AwardDesc> awards; // 0x58
	[ProtoMember(12)]
	public uint award_limit; // 0x60
	[ProtoMember(13)]
	public bool is_final_round; // 0x64
	[ProtoMember(14)]
	[DefaultValue("")]
	public string award_cdn; // 0x68
	[DefaultValue("")]
	[ProtoMember(15)]
	public string guild_war_icon_cdn; // 0x70
	[DefaultValue("")]
	[ProtoMember(16)]
	public string which_day; // 0x78
	[ProtoMember(17)]
	public bool barrage_is_open; // 0x80
	[ProtoMember(18)]
	public List<AwardDesc> per_round_awards; // 0x88
	[ProtoMember(19)]
	public uint per_round_award_score_limit; // 0x90
	[ProtoMember(20)]
	public long part1_end_time; // 0x98
	[ProtoMember(21)]
	public long part2_start_time; // 0xA0
	[ProtoMember(22)]
	public long part2_end_time; // 0xA8
	[ProtoMember(23)]
	public long part3_start_time; // 0xB0
	[ProtoMember(25)]
	[DefaultValue("")]
	public string part1_which_day; // 0xB8
	[DefaultValue("")]
	[ProtoMember(26)]
	public string part2_which_day; // 0xC0
	[ProtoMember(27)]
	[DefaultValue("")]
	public string part3_which_day; // 0xC8
	[ProtoMember(28)]
	public long part1_settlement_end_time; // 0xD0
	[ProtoMember(29)]
	public long part2_settlement_end_time; // 0xD8
	[ProtoMember(30)]
	public uint season_type; // 0xE0
	[ProtoMember(31)]
	public uint point_param_id; // 0xE4
	[ProtoMember(33)]
	public AwardDesc top_award; // 0xE8

	// Methods

	// RVA: 0x3DC32A4 Offset: 0x3DC32A4 VA: 0x3DC32A4
	public void .ctor() { }

	// RVA: 0x3DC33E0 Offset: 0x3DC33E0 VA: 0x3DC33E0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }

	// RVA: 0x3DC3A2C Offset: 0x3DC3A2C VA: 0x3DC3A2C Slot: 5
	public int CompareTo(GuildWarOpenInfoDesc other) { }
}
