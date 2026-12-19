// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BPSubscribe : IMessage // TypeDefIndex: 10396
{

	// Fields
	[ProtoMember(1)]
	public uint ep_event_id; // 0x10
	[ProtoMember(2)]
	public bool is_subscribe_open; // 0x14
	[ProtoMember(3)]
	public long start_time; // 0x18
	[ProtoMember(4)]
	public long end_time; // 0x20
	[ProtoMember(5)]
	public uint item_id; // 0x28
	[ProtoMember(6)]
	public uint rebate_id; // 0x2C
	[ProtoMember(7)]
	public uint bundle_item_id; // 0x30
	[ProtoMember(8)]
	public uint bundle_rebate_id; // 0x34
	[ProtoMember(9)]
	public uint subscribe_bonus; // 0x38
	[ProtoMember(10)]
	[DefaultValue("")]
	public string bundle_cdn_setting; // 0x40
	[ProtoMember(11)]
	public uint rebate_percentage; // 0x48
	[ProtoMember(12)]
	public uint bundle_rebate_percentage; // 0x4C
	[ProtoMember(13)]
	[DefaultValue("")]
	public string price; // 0x50
	[ProtoMember(14)]
	[DefaultValue("")]
	public string bundle_price; // 0x58
	[ProtoMember(15)]
	public uint discount_item_id; // 0x60
	[ProtoMember(16)]
	public uint discount_bundle_item_id; // 0x64
	[ProtoMember(17)]
	public uint subscribe_pp1_unlock_extra_level; // 0x68
	[ProtoMember(18)]
	public uint subscribe_pp2_unlock_extra_level; // 0x6C
	[ProtoMember(19)]
	public bool is_ios_close; // 0x70
	[DefaultValue("")]
	[ProtoMember(20)]
	public string discount_price; // 0x78
	[DefaultValue("")]
	[ProtoMember(21)]
	public string bundle_discount_price; // 0x80

	// Methods

	// RVA: 0x3EC0C84 Offset: 0x3EC0C84 VA: 0x3EC0C84
	public void .ctor() { }

	// RVA: 0x3EC0D28 Offset: 0x3EC0D28 VA: 0x3EC0D28 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
