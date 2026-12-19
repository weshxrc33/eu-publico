// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RelayMartShopDesc : IMessage // TypeDefIndex: 11050
{

	// Fields
	[ProtoMember(1)]
	public uint relay_mart_id; // 0x10
	[ProtoMember(2)]
	public uint item_id; // 0x14
	[ProtoMember(3)]
	public uint item_num; // 0x18
	[ProtoMember(4)]
	public uint item_duration; // 0x1C
	[ProtoMember(5)]
	public uint item_price; // 0x20
	[ProtoMember(6)]
	public uint sort_id; // 0x24
	[DefaultValue("")]
	[ProtoMember(7)]
	public string big_reward_vfx; // 0x28
	[ProtoMember(8)]
	public uint mart_goods_id; // 0x30
	[ProtoMember(9)]
	public bool if_big_reward; // 0x34
	[ProtoMember(10)]
	[DefaultValue("")]
	public string big_reward_cdn_icon_small; // 0x38
	[ProtoMember(11)]
	[DefaultValue("")]
	public string big_reward_cdn_icon_big_bg; // 0x40
	[DefaultValue("")]
	[ProtoMember(12)]
	public string big_reward_cdn_icon_big_item; // 0x48

	// Methods

	// RVA: 0x40B13BC Offset: 0x40B13BC VA: 0x40B13BC
	public void .ctor() { }

	// RVA: 0x40B1450 Offset: 0x40B1450 VA: 0x40B1450 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
