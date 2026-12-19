// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSLotteryRes // TypeDefIndex: 8205
{

	// Fields
	[ProtoMember(1)]
	public List<ExchangedAward> lottery_goods; // 0x10
	[ProtoMember(2)]
	public List<ExchangedAward> reward_goods; // 0x18
	[ProtoMember(4)]
	public uint lottery_count_weekly; // 0x20
	[ProtoMember(5)]
	public long next_free_time; // 0x28
	[ProtoMember(6)]
	public uint limit_purchase_count_one; // 0x30
	[ProtoMember(7)]
	public uint limit_purchase_count_ten; // 0x34
	[ProtoMember(8)]
	public uint not_got_num; // 0x38
	[ProtoMember(9)]
	public uint first_draw_reward_num; // 0x3C
	[ProtoMember(10)]
	public List<ExchangeItemNum> exchange_item_num; // 0x40
	[ProtoMember(11)]
	public bool has_big_reward; // 0x48
	[ProtoMember(12, IsPacked = true)]
	public uint[] act_goods_ids; // 0x50
	[ProtoMember(13)]
	public uint act_progress; // 0x58
	[ProtoMember(14)]
	public uint energy_gacha_buff_display_one; // 0x5C
	[ProtoMember(15)]
	public uint energy_gacha_buff_display_ten; // 0x60
	[ProtoMember(16)]
	public uint total_lottery_count; // 0x64
	[ProtoMember(17)]
	public bool is_lucky_spin; // 0x68
	[ProtoMember(18, IsPacked = true)]
	public uint[] new_removed_award_id_list; // 0x70
	[ProtoMember(19)]
	public List<ItemTagInfo> new_tag_items; // 0x78
	[ProtoMember(21)]
	public uint big_reward_sequence; // 0x80
	[ProtoMember(22, IsPacked = true)]
	public uint[] reward_goods_rare_ids; // 0x88
	[ProtoMember(23)]
	public int first_max_reward_lottery_count; // 0x90
	[ProtoMember(24, IsPacked = true)]
	public uint[] reward_lucky_points; // 0x98
	[ProtoMember(25)]
	public uint limit_purchase_count_ten2; // 0xA0
	[ProtoMember(26)]
	public uint limit_purchase_count_ten3; // 0xA4
	[ProtoMember(27, IsPacked = true)]
	public uint[] limited_pool_item_ids; // 0xA8
	[ProtoMember(28, IsPacked = true)]
	public uint[] completion_extra_reward_ctd_values; // 0xB0

	// Methods

	// RVA: 0x3BAAAB0 Offset: 0x3BAAAB0 VA: 0x3BAAAB0
	public void .ctor() { }
}
