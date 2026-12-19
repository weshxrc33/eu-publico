// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PrimeStoreItemDesc : IMessage // TypeDefIndex: 10428
{

	// Fields
	[ProtoMember(1)]
	public uint store_id; // 0x10
	[ProtoMember(2)]
	public uint commodity_id; // 0x14
	[ProtoMember(3)]
	public uint item_type; // 0x18
	[ProtoMember(4)]
	public uint item_id; // 0x1C
	[ProtoMember(5)]
	public uint sort_id; // 0x20
	[ProtoMember(6)]
	public uint award_num; // 0x24
	[ProtoMember(7)]
	public uint award_time; // 0x28
	[ProtoMember(8)]
	public uint coins_price; // 0x2C
	[ProtoMember(9)]
	public uint gems_price; // 0x30
	[ProtoMember(10)]
	public uint discount_price; // 0x34
	[ProtoMember(11)]
	[DefaultValue("")]
	public string tag_key; // 0x38
	[DefaultValue("")]
	[ProtoMember(12)]
	public string language; // 0x40
	[DefaultValue("")]
	[ProtoMember(13)]
	public string image_url; // 0x48
	[ProtoMember(14)]
	public EInventory.AwardType return_type; // 0x50
	[ProtoMember(15)]
	public uint return_id; // 0x54
	[ProtoMember(16)]
	public uint return_num; // 0x58
	[ProtoMember(17)]
	public uint purchase_times; // 0x5C

	// Methods

	// RVA: 0x3EC4554 Offset: 0x3EC4554 VA: 0x3EC4554
	public void .ctor() { }

	// RVA: 0x3EC45D8 Offset: 0x3EC45D8 VA: 0x3EC45D8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
