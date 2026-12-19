// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NB2ReSysSettingDesc // TypeDefIndex: 10967
{

	// Fields
	[ProtoMember(1)]
	public uint token_id; // 0x10
	[ProtoMember(2)]
	public uint share_activity_id; // 0x14
	[ProtoMember(3)]
	public uint consume_num; // 0x18
	[ProtoMember(4)]
	public uint title_task_id; // 0x1C
	[ProtoMember(5)]
	public uint newbie_success_rate_up; // 0x20
	[ProtoMember(6)]
	public uint first_rank; // 0x24
	[ProtoMember(7)]
	public uint second_rank; // 0x28
	[ProtoMember(8)]
	public uint cycle_consume_num; // 0x2C
	[ProtoMember(9)]
	public uint additional_price; // 0x30
	[ProtoMember(10)]
	public uint additional_original_price; // 0x34
	[ProtoMember(11)]
	public uint grand_prize_id; // 0x38
	[ProtoMember(12)]
	public AwardDesc grand_prize_award; // 0x40
	[ProtoMember(13)]
	public uint title_item_id; // 0x48
	[ProtoMember(14)]
	public uint last_grand_prize_part_id; // 0x4C
	[ProtoMember(15)]
	public long lobby_show_interval; // 0x50
	[ProtoMember(16)]
	public long lobby_failed_interval; // 0x58
	[ProtoMember(17)]
	public long interface_failed_interval; // 0x60
	[ProtoMember(18)]
	public long konan_failed_interval; // 0x68
	[ProtoMember(19)]
	public uint special_token_id; // 0x70

	// Methods

	// RVA: 0x40AD6BC Offset: 0x40AD6BC VA: 0x40AD6BC
	public void .ctor() { }
}
