// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankYearChestConfigDesc // TypeDefIndex: 11134
{

	// Fields
	[ProtoMember(1)]
	public uint year_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] game_modes; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] match_modes; // 0x20
	[ProtoMember(4)]
	public uint required_minutes; // 0x28
	[ProtoMember(5)]
	public uint chest_count; // 0x2C
	[ProtoMember(6)]
	public uint weekly_chest_limit; // 0x30
	[ProtoMember(7)]
	public uint chest_limit; // 0x34
	[ProtoMember(8)]
	public uint near_chest_show_minutes; // 0x38
	[ProtoMember(9)]
	public uint near_guarantee_show_count; // 0x3C
	[ProtoMember(10)]
	public uint big_reward_guarantee; // 0x40
	[ProtoMember(11)]
	public uint middle_reward_guarantee; // 0x44
	[ProtoMember(12, IsPacked = true)]
	public uint[] update_tip_display; // 0x48
	[ProtoMember(13)]
	public long update_tip_start_time; // 0x50
	[ProtoMember(14)]
	public long update_tip_end_time; // 0x58
	[ProtoMember(15)]
	public uint update_tip_display_duration; // 0x60
	[ProtoMember(16)]
	[DefaultValue("")]
	public string reward_weight_update_tip_key; // 0x68
	[ProtoMember(17)]
	public bool time_chest_switch; // 0x70
	[ProtoMember(18)]
	public uint open_times; // 0x74

	// Methods

	// RVA: 0x41B2BB4 Offset: 0x41B2BB4 VA: 0x41B2BB4
	public void .ctor() { }
}
