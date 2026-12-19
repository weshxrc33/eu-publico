// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NB1ReSysWarmUpSettingDesc // TypeDefIndex: 10921
{

	// Fields
	[ProtoMember(1)]
	public uint token_id; // 0x10
	[ProtoMember(2)]
	public uint share_activity_id; // 0x14
	[ProtoMember(3)]
	public uint multiple_consume_count; // 0x18
	[ProtoMember(4)]
	public uint consume_num; // 0x1C
	[ProtoMember(5)]
	public uint go_pos; // 0x20
	[DefaultValue("")]
	[ProtoMember(6)]
	public string sub_go_pos; // 0x28
	[ProtoMember(7)]
	public uint additional_price; // 0x30
	[ProtoMember(8)]
	public uint additional_original_price; // 0x34
	[ProtoMember(9)]
	public uint last_grand_prize_part_id; // 0x38
	[ProtoMember(10)]
	public AwardDesc award; // 0x40
	[ProtoMember(11)]
	public AwardDesc title_award; // 0x48
	[ProtoMember(12)]
	public uint joint_prob; // 0x50
	[ProtoMember(13)]
	public uint joint_progress; // 0x54
	[ProtoMember(14)]
	public uint joint_prob_increase; // 0x58
	[ProtoMember(15)]
	public uint joint_pity_count; // 0x5C
	[ProtoMember(16)]
	public uint loading_card_id; // 0x60
	[ProtoMember(17)]
	public uint nb1_bundle_id; // 0x64

	// Methods

	// RVA: 0x40ABC08 Offset: 0x40ABC08 VA: 0x40ABC08
	public void .ctor() { }
}
