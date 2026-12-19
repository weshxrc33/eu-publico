// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GachaInfo // TypeDefIndex: 8220
{

	// Fields
	[ProtoMember(1)]
	public uint chest_id; // 0x10
	[ProtoMember(2)]
	public uint lottery_count_weekly; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] exchanged_reward_list; // 0x18
	[ProtoMember(4)]
	public long next_free_time; // 0x20
	[ProtoMember(5)]
	public uint not_got_num; // 0x28
	[ProtoMember(6)]
	public uint limit_purchase_count_one; // 0x2C
	[ProtoMember(7)]
	public uint limit_purchase_count_ten; // 0x30
	[ProtoMember(8)]
	public uint first_draw_reward_num; // 0x34
	[ProtoMember(10)]
	public uint total_lottery_count; // 0x38
	[ProtoMember(11, IsPacked = true)]
	public uint[] removed_rewards_id_list; // 0x40
	[ProtoMember(13)]
	public int first_max_reward_lottery_count; // 0x48
	[ProtoMember(14)]
	public uint limit_purchase_count_ten2; // 0x4C
	[ProtoMember(15)]
	public uint limit_purchase_count_ten3; // 0x50
	[ProtoMember(16, IsPacked = true)]
	public uint[] limited_pool_item_ids; // 0x58
	public UIModelGacha.LuckySpinState lucky_spin_state; // 0x60

	// Methods

	// RVA: 0x3BABE10 Offset: 0x3BABE10 VA: 0x3BABE10
	public void .ctor() { }
}
