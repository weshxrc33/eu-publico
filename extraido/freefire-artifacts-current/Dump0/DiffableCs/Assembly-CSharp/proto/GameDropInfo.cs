// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GameDropInfo // TypeDefIndex: 10371
{

	// Fields
	[ProtoMember(1)]
	public uint drop_id; // 0x10
	[ProtoMember(2)]
	public uint item_id; // 0x14
	[ProtoMember(3)]
	public uint start_time; // 0x18
	[ProtoMember(4)]
	public uint end_time; // 0x1C
	[ProtoMember(5)]
	public uint match_mode; // 0x20
	[ProtoMember(7)]
	public uint map_id; // 0x24
	[ProtoMember(8)]
	public int group_mode; // 0x28
	[ProtoMember(9)]
	public uint rank; // 0x2C
	[ProtoMember(10)]
	public uint time; // 0x30
	[ProtoMember(11)]
	public uint max_drop_count; // 0x34
	[ProtoMember(12)]
	public uint region_max_drop_count; // 0x38
	[ProtoMember(13)]
	public uint time_span; // 0x3C
	[ProtoMember(14)]
	public bool is_mail_notice; // 0x40
	[ProtoMember(15)]
	[DefaultValue("")]
	public string event_detail_url; // 0x48
	[ProtoMember(16)]
	public uint award_time; // 0x50
	[ProtoMember(17, IsPacked = true)]
	public uint[] game_mode; // 0x58
	[ProtoMember(18)]
	public uint pve_difficulty; // 0x60
	[ProtoMember(19)]
	public uint pve_round_id; // 0x64
	[ProtoMember(20)]
	public bool is_ugc; // 0x68
	[ProtoMember(21)]
	public bool is_big_event_token; // 0x69

	// Methods

	// RVA: 0x3EBD6E4 Offset: 0x3EBD6E4 VA: 0x3EBD6E4
	public void .ctor() { }
}
