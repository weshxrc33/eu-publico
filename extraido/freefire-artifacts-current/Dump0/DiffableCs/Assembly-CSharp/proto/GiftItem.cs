// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GiftItem : IMessage // TypeDefIndex: 8376
{

	// Fields
	[ProtoMember(1)]
	public uint commodity_id; // 0x10
	[ProtoMember(2)]
	public uint sort_id; // 0x14
	[ProtoMember(3)]
	public uint item_id; // 0x18
	[ProtoMember(4)]
	public uint coins_price; // 0x1C
	[ProtoMember(5)]
	public uint gems_price; // 0x20
	[ProtoMember(6)]
	public uint tag_type; // 0x24
	[ProtoMember(7)]
	public uint tag_value; // 0x28
	[ProtoMember(8)]
	public uint type_override; // 0x2C
	[ProtoMember(9)]
	public bool is_original_type_remain; // 0x30
	[ProtoMember(10)]
	public bool is_exclusive; // 0x31
	[DefaultValue("")]
	[ProtoMember(11)]
	public string image_url; // 0x38
	[ProtoMember(12)]
	public bool is_quick_gift_recommended; // 0x40
	[ProtoMember(13)]
	public uint award_time; // 0x44
	[ProtoMember(14)]
	public long expire_timestamp; // 0x48
	[ProtoMember(15)]
	public uint display_rare; // 0x50
	[ProtoMember(16)]
	public uint discount_price; // 0x54
	[ProtoMember(17)]
	public long discount_start; // 0x58
	[ProtoMember(18)]
	public long discount_end; // 0x60

	// Methods

	// RVA: 0x3C970FC Offset: 0x3C970FC VA: 0x3C970FC
	public void .ctor() { }

	// RVA: 0x3C97160 Offset: 0x3C97160 VA: 0x3C97160 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
