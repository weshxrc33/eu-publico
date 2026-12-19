// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BooyahgoMiniGameSettingDesc // TypeDefIndex: 10607
{

	// Fields
	[ProtoMember(1)]
	public uint max_node; // 0x10
	[ProtoMember(2)]
	public uint ticket_id; // 0x14
	[ProtoMember(3)]
	public uint token_id; // 0x18
	[ProtoMember(4)]
	public List<AwardDesc> awards; // 0x20
	[ProtoMember(5)]
	public uint forward_step; // 0x28
	[ProtoMember(6)]
	public uint trapped_step; // 0x2C
	[ProtoMember(7)]
	public uint buff_multiple; // 0x30
	[ProtoMember(8)]
	public uint buff_time; // 0x34
	[ProtoMember(9)]
	public uint token_num; // 0x38
	[ProtoMember(10)]
	public uint start_token_num; // 0x3C
	[ProtoMember(11)]
	public uint skull_king_move_rounds; // 0x40
	[ProtoMember(12)]
	public uint skull_king_max_rounds; // 0x44
	[ProtoMember(13)]
	public uint points_per_step; // 0x48
	[ProtoMember(14)]
	public uint skull_king_left_pos; // 0x4C
	[ProtoMember(15)]
	public uint skull_king_right_pos; // 0x50
	[ProtoMember(16)]
	public uint skull_king_move1_weight; // 0x54
	[ProtoMember(17)]
	public uint skull_king_move2_weight; // 0x58
	[ProtoMember(18)]
	public uint ranking_start_time; // 0x5C
	[ProtoMember(19)]
	public uint ranking_end_time; // 0x60
	[DefaultValue("")]
	[ProtoMember(20)]
	public string phase1_story; // 0x68
	[DefaultValue("")]
	[ProtoMember(21)]
	public string phase2_story; // 0x70
	[ProtoMember(22)]
	[DefaultValue("")]
	public string phase3_story; // 0x78
	[ProtoMember(23)]
	public uint phase1_num; // 0x80
	[ProtoMember(24)]
	public uint phase2_num; // 0x84
	[ProtoMember(25)]
	public uint phase3_num; // 0x88

	// Methods

	// RVA: 0x3FBA644 Offset: 0x3FBA644 VA: 0x3FBA644
	public void .ctor() { }
}
