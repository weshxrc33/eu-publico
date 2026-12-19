// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RelayMartSettingDesc : IMessage // TypeDefIndex: 11049
{

	// Fields
	[ProtoMember(1)]
	public uint relay_mart_id; // 0x10
	[ProtoMember(2)]
	public long start_time_stamp; // 0x18
	[ProtoMember(3)]
	public long end_time_stamp; // 0x20
	[ProtoMember(4)]
	public uint first_discount; // 0x28
	[ProtoMember(5)]
	public uint second_discount; // 0x2C
	[ProtoMember(6)]
	public uint final_discount; // 0x30
	[DefaultValue("")]
	[ProtoMember(7)]
	public string special_bg_cdn; // 0x38
	[DefaultValue("")]
	[ProtoMember(8)]
	public string special_coupon_cdn; // 0x40
	[ProtoMember(9)]
	public List<string> back_up_codes; // 0x48
	[ProtoMember(10)]
	public uint discount_number; // 0x50
	[ProtoMember(11)]
	public uint diamond_return_ratio; // 0x54
	[DefaultValue("")]
	[ProtoMember(12)]
	public string diamond_return_role_resource; // 0x58
	[ProtoMember(13)]
	public uint discount_lock_time; // 0x60
	[DefaultValue("")]
	[ProtoMember(14)]
	public string special_title_cdn; // 0x68
	[ProtoMember(15)]
	[DefaultValue("")]
	public string lobby_ui_fx; // 0x70
	[ProtoMember(16)]
	public uint friend_share_max_num; // 0x78
	[ProtoMember(17)]
	public uint friend_public_max_num; // 0x7C
	[ProtoMember(18)]
	public uint other_public_max_num; // 0x80
	[ProtoMember(19)]
	public List<string> language; // 0x88
	[ProtoMember(20)]
	public bool if_pop_up_show; // 0x90

	// Methods

	// RVA: 0x40B0F04 Offset: 0x40B0F04 VA: 0x40B0F04
	public void .ctor() { }

	// RVA: 0x40B1020 Offset: 0x40B1020 VA: 0x40B1020 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
