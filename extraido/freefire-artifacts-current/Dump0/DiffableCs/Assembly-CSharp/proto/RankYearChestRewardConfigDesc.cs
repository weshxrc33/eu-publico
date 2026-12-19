// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankYearChestRewardConfigDesc // TypeDefIndex: 11135
{

	// Fields
	[ProtoMember(1)]
	public uint year_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] months; // 0x18
	[ProtoMember(3)]
	public uint small_reward_pool_id; // 0x20
	[ProtoMember(4)]
	public uint middle_reward_pool_id; // 0x24
	[ProtoMember(5)]
	public uint big_reward_pool_id; // 0x28
	[ProtoMember(6)]
	public uint small_reward_pool_weight; // 0x2C
	[ProtoMember(7)]
	public uint middle_reward_pool_weight; // 0x30
	[ProtoMember(8)]
	public uint big_reward_pool_weight; // 0x34
	[ProtoMember(9)]
	public uint weight_up_required_count; // 0x38
	[ProtoMember(10)]
	public uint weight_up_num; // 0x3C
	[ProtoMember(11)]
	public uint common_reward_streak_threshold; // 0x40

	// Methods

	// RVA: 0x41B2C18 Offset: 0x41B2C18 VA: 0x41B2C18
	public void .ctor() { }
}
