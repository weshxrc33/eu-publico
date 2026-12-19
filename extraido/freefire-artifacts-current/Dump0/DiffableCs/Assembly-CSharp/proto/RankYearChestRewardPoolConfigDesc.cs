// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankYearChestRewardPoolConfigDesc // TypeDefIndex: 11136
{

	// Fields
	[ProtoMember(1)]
	public uint pool_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] reward_ids; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] reward_nums; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public uint[] reward_weights; // 0x28
	[ProtoMember(6, IsPacked = true)]
	public uint[] reward_durations; // 0x30
	[ProtoMember(7, IsPacked = true)]
	public uint[] reward_tiers; // 0x38
	[ProtoMember(8, IsPacked = true)]
	public uint[] pool_item_ids; // 0x40
	[ProtoMember(9, IsPacked = true)]
	public List<EInventory.AwardType> reward_item_types; // 0x48
	[ProtoMember(10, IsPacked = true)]
	public uint[] drop_limits; // 0x50
	[ProtoMember(11)]
	public List<AwardDescList> repeat_change_item_lists; // 0x58

	// Methods

	// RVA: 0x41B2C20 Offset: 0x41B2C20 VA: 0x41B2C20
	public void .ctor() { }
}
