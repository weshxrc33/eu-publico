// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class IAPStoreDesc : IMessage // TypeDefIndex: 10429
{

	// Fields
	[ProtoMember(1)]
	public uint store_id; // 0x10
	[ProtoMember(2)]
	public uint bundle_id; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string bundle_name; // 0x18
	[ProtoMember(4)]
	public uint price_item_id; // 0x20
	[ProtoMember(5)]
	public float price; // 0x24
	[ProtoMember(6)]
	public uint discount_price_rebate_id; // 0x28
	[ProtoMember(7)]
	public uint discount_price_item_id; // 0x2C
	[ProtoMember(8)]
	public float discount_price; // 0x30
	[ProtoMember(10)]
	public uint diamond_price; // 0x34
	[ProtoMember(11)]
	public uint discount_diamond_price; // 0x38
	[ProtoMember(12)]
	public uint diamond_bonus; // 0x3C
	[ProtoMember(13)]
	public bool is_remain_diamond; // 0x40
	[ProtoMember(14)]
	public bool is_nonconsumable; // 0x41
	[ProtoMember(15)]
	public EStore.IapStoreType store_type; // 0x44
	[ProtoMember(16)]
	[DefaultValue("")]
	public string web_link; // 0x48
	[ProtoMember(17)]
	public uint activity_id; // 0x50
	[ProtoMember(18)]
	public bool is_not_test_owned; // 0x54
	[ProtoMember(19)]
	[DefaultValue("")]
	public string slogan; // 0x58
	[ProtoMember(20)]
	public uint bundle_type; // 0x60

	// Methods

	// RVA: 0x3EC47BC Offset: 0x3EC47BC VA: 0x3EC47BC
	public void .ctor() { }

	// RVA: 0x3EC4840 Offset: 0x3EC4840 VA: 0x3EC4840 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
