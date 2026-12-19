// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetMysteryShopInfoNewRes // TypeDefIndex: 8400
{

	// Fields
	[ProtoMember(2)]
	public uint shop_id; // 0x10
	[ProtoMember(3)]
	public uint discount; // 0x14
	[ProtoMember(4)]
	public uint discount_show; // 0x18
	[ProtoMember(5)]
	public List<MysteryPoolStoreItemNew> normal_reward_list; // 0x20
	[ProtoMember(6)]
	public List<MysteryPoolStoreItemNew> grand_reward_list; // 0x28
	[ProtoMember(7)]
	public uint unlock_amount; // 0x30
	[ProtoMember(8)]
	public uint cost_gems; // 0x34
	[ProtoMember(9)]
	public ulong gp_model_id1; // 0x38
	[ProtoMember(10)]
	public ulong gp_model_id2; // 0x40
	[ProtoMember(11)]
	public uint swiper_interval; // 0x48
	[ProtoMember(12)]
	public uint is_custom; // 0x4C
	[ProtoMember(13)]
	public uint probability_switch; // 0x50
	[ProtoMember(14)]
	public uint extra_draw_chance; // 0x54
	[ProtoMember(15)]
	public bool pity_triggered; // 0x58
	[ProtoMember(16)]
	public uint no_upgrade_draw_times; // 0x5C
	[ProtoMember(17)]
	public uint task_guarantee_num; // 0x60
	[ProtoMember(18)]
	public uint task_complete_count; // 0x64
	[ProtoMember(19)]
	public uint max_task_complete_count; // 0x68
	[ProtoMember(20)]
	public List<MysteryShopTask> tasks; // 0x70
	[ProtoMember(21)]
	public uint draw_times; // 0x78

	// Methods

	// RVA: 0x3C97BD8 Offset: 0x3C97BD8 VA: 0x3C97BD8
	public void .ctor() { }
}
