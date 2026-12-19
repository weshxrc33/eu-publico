// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ChestSpecialExchangeDesc // TypeDefIndex: 10412
{

	// Fields
	[ProtoMember(1)]
	public uint forge_tab_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string tab_name; // 0x18
	[ProtoMember(3)]
	public uint item_id; // 0x20
	[ProtoMember(4)]
	public uint item_num; // 0x24
	[ProtoMember(5)]
	public uint sort_id; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string added_time; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string expire_time; // 0x38
	[ProtoMember(8)]
	public uint limited_purchase_times; // 0x40
	[ProtoMember(9)]
	[DefaultValue("")]
	public string language; // 0x48
	[ProtoMember(10)]
	[DefaultValue("")]
	public string image_url; // 0x50
	[ProtoMember(12)]
	public List<AwardDesc> exchange_items; // 0x58
	[ProtoMember(13)]
	public uint reward_level; // 0x60
	[ProtoMember(14)]
	[DefaultValue("")]
	public string real_image_url; // 0x68
	[ProtoMember(15)]
	public uint purchase_times; // 0x70
	[ProtoMember(16)]
	public uint item_duration; // 0x74
	[ProtoMember(17)]
	[DefaultValue("")]
	public string effect_icon; // 0x78
	[ProtoMember(18)]
	public uint id; // 0x80
	[ProtoMember(19)]
	public uint type; // 0x84
	[ProtoMember(20)]
	public uint quick_show; // 0x88
	[ProtoMember(21)]
	public bool is_max_reward; // 0x8C

	// Methods

	// RVA: 0x3EC3078 Offset: 0x3EC3078 VA: 0x3EC3078
	public void .ctor() { }
}
