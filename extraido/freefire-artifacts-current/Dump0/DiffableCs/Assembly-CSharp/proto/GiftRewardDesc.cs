// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GiftRewardDesc // TypeDefIndex: 10416
{

	// Fields
	[ProtoMember(1)]
	public EStore.GiftRankType rank_tab_id; // 0x10
	[ProtoMember(2)]
	public uint gift_item_num; // 0x14
	[ProtoMember(3)]
	public EInventory.AwardType reward_item_type; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string reward_item_name; // 0x20
	[ProtoMember(5)]
	public uint reward_item_id; // 0x28
	[ProtoMember(6)]
	public uint reward_item_num; // 0x2C
	[ProtoMember(7)]
	public uint award_time; // 0x30

	// Methods

	// RVA: 0x3EC35C8 Offset: 0x3EC35C8 VA: 0x3EC35C8
	public void .ctor() { }
}
