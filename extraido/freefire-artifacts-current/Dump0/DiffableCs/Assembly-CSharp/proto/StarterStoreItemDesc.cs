// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class StarterStoreItemDesc : IMessage // TypeDefIndex: 10426
{

	// Fields
	[ProtoMember(1)]
	public uint store_id; // 0x10
	[ProtoMember(2)]
	public uint item_id; // 0x14
	[ProtoMember(3)]
	public uint item_cnt; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string name; // 0x20
	[ProtoMember(5)]
	public uint award_time; // 0x28
	[ProtoMember(6)]
	public uint sort_id; // 0x2C
	[ProtoMember(7)]
	public uint limited_purchase_times; // 0x30
	[ProtoMember(8)]
	public uint go_pos; // 0x34
	[ProtoMember(9)]
	public uint diamond_price; // 0x38
	[ProtoMember(10)]
	public uint original_diamond_price; // 0x3C
	[ProtoMember(11)]
	public uint gold_price; // 0x40
	[DefaultValue("")]
	[ProtoMember(12)]
	public string language; // 0x48
	[ProtoMember(13)]
	[DefaultValue("")]
	public string image_url; // 0x50
	[ProtoMember(15)]
	public uint recommend; // 0x58
	[ProtoMember(16)]
	public uint sub_type; // 0x5C
	[ProtoMember(17)]
	public uint purchase_times; // 0x60
	[ProtoMember(18)]
	public long added_timestamp; // 0x68
	[ProtoMember(19)]
	public long expire_timestamp; // 0x70
	[ProtoMember(20)]
	public uint go_system; // 0x78

	// Methods

	// RVA: 0x3EC4180 Offset: 0x3EC4180 VA: 0x3EC4180
	public void .ctor() { }

	// RVA: 0x3EC4204 Offset: 0x3EC4204 VA: 0x3EC4204 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
