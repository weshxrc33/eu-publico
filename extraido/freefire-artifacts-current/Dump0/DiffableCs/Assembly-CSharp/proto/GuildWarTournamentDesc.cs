// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GuildWarTournamentDesc : IMessage // TypeDefIndex: 10343
{

	// Fields
	[ProtoMember(1)]
	public uint season_id; // 0x10
	[ProtoMember(2)]
	public uint season_type; // 0x14
	[ProtoMember(3)]
	public uint round_type; // 0x18
	[ProtoMember(4)]
	public uint round_id; // 0x1C
	[ProtoMember(5)]
	public uint season_round_id; // 0x20
	[ProtoMember(6)]
	public uint point_param_id; // 0x24
	[ProtoMember(7)]
	public long season_start_time; // 0x28
	[ProtoMember(8)]
	public long season_end_time; // 0x30
	[ProtoMember(9)]
	public long pre_heat_start_time; // 0x38
	[ProtoMember(10)]
	public long match_start_time; // 0x40
	[ProtoMember(11)]
	public long match_end_time; // 0x48
	[ProtoMember(12)]
	public long settlement_end_time; // 0x50
	[ProtoMember(13)]
	public uint point_advance; // 0x58
	[ProtoMember(14)]
	public uint rank_advance; // 0x5C
	[ProtoMember(15)]
	public uint award_limit; // 0x60
	[ProtoMember(16)]
	public List<AwardDesc> awards; // 0x68
	[ProtoMember(17)]
	public bool slap_is_open; // 0x70
	[ProtoMember(18)]
	[DefaultValue("")]
	public string slap_cdn; // 0x78
	[ProtoMember(19)]
	public uint rank_qualification; // 0x80
	[ProtoMember(20)]
	public uint point_qualification; // 0x84

	// Methods

	// RVA: 0x3EBB510 Offset: 0x3EBB510 VA: 0x3EBB510
	public void .ctor() { }

	// RVA: 0x3EBB5C8 Offset: 0x3EBB5C8 VA: 0x3EBB5C8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
