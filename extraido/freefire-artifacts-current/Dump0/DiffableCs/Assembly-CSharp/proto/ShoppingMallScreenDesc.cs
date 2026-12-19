// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ShoppingMallScreenDesc : IMessage // TypeDefIndex: 10408
{

	// Fields
	[ProtoMember(1)]
	public uint index_id; // 0x10
	[ProtoMember(2)]
	public uint sort_id; // 0x14
	[ProtoMember(3)]
	public uint size_id; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string language; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string advertisement_url; // 0x28
	[ProtoMember(6)]
	public uint ad_start_time; // 0x30
	[DefaultValue("")]
	[ProtoMember(7)]
	public string ad_start_time_str; // 0x38
	[ProtoMember(8)]
	public uint ad_end_time; // 0x40
	[DefaultValue("")]
	[ProtoMember(9)]
	public string ad_end_time_str; // 0x48
	[ProtoMember(10)]
	public bool time_is_show; // 0x50
	[ProtoMember(11)]
	public uint go_pos; // 0x54
	[ProtoMember(12)]
	[DefaultValue("")]
	public string sub_go_pos; // 0x58
	[ProtoMember(13)]
	public uint go_pos_type; // 0x60
	[ProtoMember(14)]
	public uint item_id; // 0x64
	[ProtoMember(15)]
	public bool model_is_show; // 0x68
	[ProtoMember(16)]
	public uint tag; // 0x6C
	[ProtoMember(17)]
	public uint discount; // 0x70
	[ProtoMember(18)]
	public bool class_is_open; // 0x74
	[ProtoMember(19)]
	public uint anim_id; // 0x78
	[ProtoMember(20)]
	[DefaultValue("")]
	public string preview_title; // 0x80
	[ProtoMember(21)]
	public uint preview_type; // 0x88
	[ProtoMember(23)]
	public bool is_effect; // 0x8C
	[ProtoMember(24)]
	[DefaultValue("")]
	public string bg_cdn; // 0x90
	[ProtoMember(25)]
	[DefaultValue("")]
	public string sub_bg_cdn; // 0x98
	[ProtoMember(26)]
	public uint shopping_mall_type; // 0xA0
	[ProtoMember(27)]
	public uint num_id; // 0xA4
	[ProtoMember(28)]
	[DefaultValue("")]
	public string ad_count_down; // 0xA8
	[ProtoMember(29)]
	public uint ad_count_down_timestamp; // 0xB0
	[ProtoMember(30)]
	public bool is_prime; // 0xB4

	// Methods

	// RVA: 0x3EC273C Offset: 0x3EC273C VA: 0x3EC273C
	public void .ctor() { }

	// RVA: 0x3EC2820 Offset: 0x3EC2820 VA: 0x3EC2820 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
