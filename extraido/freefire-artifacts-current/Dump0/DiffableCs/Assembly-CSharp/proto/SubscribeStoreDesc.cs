// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SubscribeStoreDesc // TypeDefIndex: 10493
{

	// Fields
	[ProtoMember(1)]
	public uint store_id; // 0x10
	[ProtoMember(2)]
	public uint sort_id; // 0x14
	[ProtoMember(3)]
	public long added_time; // 0x18
	[ProtoMember(4)]
	public long expire_time; // 0x20
	[ProtoMember(5)]
	public ESubscription.SubscribeType subscribe_type; // 0x28
	[ProtoMember(6)]
	public uint item_id; // 0x2C
	[DefaultValue("")]
	[ProtoMember(7)]
	public string item_name; // 0x30
	[ProtoMember(8)]
	public uint price_item_id; // 0x38
	[ProtoMember(9)]
	public uint price_rebate_id; // 0x3C
	[ProtoMember(10)]
	public float price; // 0x40
	[ProtoMember(11)]
	public ESubscription.PriceType price_type; // 0x44
	[ProtoMember(12)]
	public ESubscription.TagType tag_type; // 0x48
	[DefaultValue("")]
	[ProtoMember(13)]
	public string icon_url; // 0x50
	[ProtoMember(14)]
	[DefaultValue("")]
	public string preview_url; // 0x58
	[ProtoMember(15)]
	public uint subscribe_bonus; // 0x60
	[DefaultValue("")]
	[ProtoMember(16)]
	public string language; // 0x68
	[DefaultValue("")]
	[ProtoMember(17)]
	public string real_icon_url; // 0x70
	[ProtoMember(18)]
	[DefaultValue("")]
	public string real_preview_url; // 0x78
	[ProtoMember(19)]
	public float intro_price; // 0x80
	[ProtoMember(20)]
	public uint intro_time; // 0x84
	[ProtoMember(21)]
	public uint ep_value_gems; // 0x88
	[ProtoMember(22)]
	public uint ep_award_id1; // 0x8C
	[ProtoMember(23)]
	public uint ep_award_id2; // 0x90
	[ProtoMember(24)]
	public uint ep_award_id3; // 0x94
	[ProtoMember(25)]
	public uint ep_award_id4; // 0x98
	[ProtoMember(26)]
	public uint ep_award_id5; // 0x9C
	[ProtoMember(27)]
	public uint ep_award_id6; // 0xA0
	[ProtoMember(28)]
	public bool is_half_open; // 0xA4

	// Methods

	// RVA: 0x3FB5740 Offset: 0x3FB5740 VA: 0x3FB5740
	public void .ctor() { }
}
