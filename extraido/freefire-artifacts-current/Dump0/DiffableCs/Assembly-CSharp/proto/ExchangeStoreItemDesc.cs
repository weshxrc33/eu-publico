// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ExchangeStoreItemDesc : IMessage // TypeDefIndex: 10418
{

	// Fields
	[ProtoMember(1)]
	public uint store_id; // 0x10
	[ProtoMember(2)]
	public uint commodity_id; // 0x14
	[ProtoMember(3)]
	public uint sort_id; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string name; // 0x20
	[ProtoMember(5)]
	public uint item_id; // 0x28
	[ProtoMember(6)]
	public uint currency_id; // 0x2C
	[DefaultValue("")]
	[ProtoMember(7)]
	public string currency_name; // 0x30
	[ProtoMember(8)]
	public uint currency_price; // 0x38
	[ProtoMember(9)]
	public uint tag_type; // 0x3C
	[ProtoMember(10)]
	public uint tag_value; // 0x40
	[ProtoMember(11)]
	public uint limited_purchase_times; // 0x44
	[ProtoMember(12)]
	public uint purchase_times; // 0x48
	[DefaultValue("")]
	[ProtoMember(13)]
	public string added_time; // 0x50
	[ProtoMember(14)]
	[DefaultValue("")]
	public string expire_time; // 0x58
	[ProtoMember(15)]
	[DefaultValue("")]
	public string language; // 0x60
	[DefaultValue("")]
	[ProtoMember(16)]
	public string image_url; // 0x68
	[ProtoMember(17)]
	[DefaultValue("")]
	public string real_image_url; // 0x70
	[ProtoMember(18)]
	public uint gems_cost; // 0x78
	[ProtoMember(19)]
	public uint min_clan_level; // 0x7C
	[ProtoMember(20)]
	public uint award_time; // 0x80
	[ProtoMember(21)]
	public long expire_timestamp; // 0x88
	[ProtoMember(22)]
	public uint limited_purchase_type; // 0x90
	[ProtoMember(23)]
	public long added_timestamp; // 0x98
	[ProtoMember(24)]
	public long prime_start_time; // 0xA0

	// Methods

	// RVA: 0x3EC3858 Offset: 0x3EC3858 VA: 0x3EC3858
	public void .ctor() { }

	// RVA: 0x3EC391C Offset: 0x3EC391C VA: 0x3EC391C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
