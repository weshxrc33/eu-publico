// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPeakTournamentSeasonInfoDesc : IMessage // TypeDefIndex: 10991
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string season_name; // 0x18
	[ProtoMember(3)]
	public long season_open_timestamp; // 0x20
	[ProtoMember(4)]
	public long season_end_timestamp; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string daily_open_time; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string daily_end_time; // 0x38
	[ProtoMember(7)]
	public uint starting_rp; // 0x40
	[ProtoMember(8)]
	public uint map_id; // 0x44
	[ProtoMember(9, IsPacked = true)]
	public uint[] season_award_preview_point; // 0x48
	[ProtoMember(10)]
	public uint end_countdown; // 0x50
	[ProtoMember(11)]
	public uint rank; // 0x54
	[ProtoMember(12)]
	public uint pre_rank; // 0x58
	[ProtoMember(13)]
	public long reward_end_timestamp; // 0x60
	[ProtoMember(14)]
	public long title_end_timestamp; // 0x68
	[ProtoMember(15)]
	public long leaderboard_award_offset_sec; // 0x70
	[DefaultValue("")]
	[ProtoMember(16)]
	public string name_id; // 0x78
	[ProtoMember(17)]
	public uint peak_point_display; // 0x80
	[ProtoMember(18)]
	[DefaultValue("")]
	public string season_open_time; // 0x88
	[DefaultValue("")]
	[ProtoMember(19)]
	public string season_end_time; // 0x90
	[ProtoMember(20)]
	public uint last_season_rank; // 0x98
	[ProtoMember(21)]
	public uint open_countdown; // 0x9C
	[ProtoMember(22)]
	public uint pre_group_mode; // 0xA0
	[ProtoMember(23)]
	public uint special_offseason; // 0xA4

	// Methods

	// RVA: 0x40AE9D8 Offset: 0x40AE9D8 VA: 0x40AE9D8
	public void .ctor() { }

	// RVA: 0x40AEA8C Offset: 0x40AEA8C VA: 0x40AEA8C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
