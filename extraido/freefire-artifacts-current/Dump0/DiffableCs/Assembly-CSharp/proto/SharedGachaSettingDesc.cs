// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SharedGachaSettingDesc : IMessage // TypeDefIndex: 11108
{

	// Fields
	[ProtoMember(1)]
	public uint chest_id; // 0x10
	[ProtoMember(2)]
	public uint chest_sub_id; // 0x14
	[ProtoMember(3)]
	public uint show_type; // 0x18
	[ProtoMember(4)]
	public uint chest_model_id; // 0x1C
	[ProtoMember(5, IsPacked = true)]
	public List<ESharedGacha.RareType> rare_item_type; // 0x20
	[ProtoMember(6)]
	public uint free_cd; // 0x28
	[ProtoMember(7)]
	public bool is_tab_vfx; // 0x2C
	[ProtoMember(8)]
	public uint max_cap; // 0x30
	[ProtoMember(9)]
	public uint min_s; // 0x34
	[ProtoMember(10)]
	public uint min_a; // 0x38
	[ProtoMember(11, IsPacked = true)]
	public uint[] req_item; // 0x40
	[ProtoMember(12, IsPacked = true)]
	public uint[] req_item_num; // 0x48
	[ProtoMember(13)]
	public bool first_switch; // 0x50
	[ProtoMember(14)]
	public uint free_switch_cd; // 0x54
	[ProtoMember(15)]
	public uint switch_min_s; // 0x58
	[ProtoMember(16)]
	public uint switch_min_a; // 0x5C
	[ProtoMember(17, IsPacked = true)]
	public uint[] switch_req_item; // 0x60
	[ProtoMember(18, IsPacked = true)]
	public uint[] switch_req_item_num; // 0x68
	[ProtoMember(19)]
	public uint hist_bullet_max; // 0x70
	[ProtoMember(20)]
	[DefaultValue("")]
	public string s_tier_cdn; // 0x78
	[ProtoMember(21)]
	public uint bubble_ratio_good; // 0x80
	[ProtoMember(22)]
	public uint bubble_ratio_bad; // 0x84
	[ProtoMember(23)]
	public double low_num_percentage; // 0x88
	[ProtoMember(24, IsPacked = true)]
	public List<ESharedGacha.RareType> low_num_tier; // 0x90
	[ProtoMember(25)]
	[DefaultValue("")]
	public string background_vfx; // 0x98
	[ProtoMember(26)]
	[DefaultValue("")]
	public string lobby_entrance_vfx; // 0xA0
	[ProtoMember(27, IsPacked = true)]
	public List<ESharedGacha.RareType> bullet_tier; // 0xA8
	[ProtoMember(28, IsPacked = true)]
	public List<ESharedGacha.RareType> sticker_tier; // 0xB0

	// Methods

	// RVA: 0x41B1138 Offset: 0x41B1138 VA: 0x41B1138
	public void .ctor() { }

	// RVA: 0x41B127C Offset: 0x41B127C VA: 0x41B127C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
