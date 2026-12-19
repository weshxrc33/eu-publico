// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BigEventPassSettingDesc // TypeDefIndex: 10640
{

	// Fields
	[ProtoMember(1)]
	public uint event_id; // 0x10
	[ProtoMember(2)]
	public uint big_event_badge_id; // 0x14
	[ProtoMember(3)]
	public EInventory.AwardType badge_exchange_item_type; // 0x18
	[ProtoMember(4)]
	public uint badge_exchange_item_id; // 0x1C
	[ProtoMember(5)]
	public uint badge_exchange_rate; // 0x20
	[ProtoMember(6)]
	public uint cost_gems; // 0x24
	[ProtoMember(7)]
	public uint show_gem_price; // 0x28
	[ProtoMember(8)]
	public uint show_discount; // 0x2C
	[ProtoMember(9)]
	public List<BigEventEPAward> rewards; // 0x30
	[DefaultValue("")]
	[ProtoMember(10)]
	public string default_reward_cdn; // 0x38
	[ProtoMember(11)]
	public uint show_grand_reward; // 0x40
	[DefaultValue("")]
	[ProtoMember(12)]
	public string show_special_reward; // 0x48
	[ProtoMember(13)]
	public uint max_badge_exchange; // 0x50
	[ProtoMember(14)]
	[DefaultValue("")]
	public string show_ep_reward_cdn_url; // 0x58
	[ProtoMember(15)]
	public EInventory.AwardType big_event_badge_type; // 0x60

	// Methods

	// RVA: 0x3FBBC44 Offset: 0x3FBBC44 VA: 0x3FBBC44
	public void .ctor() { }
}
