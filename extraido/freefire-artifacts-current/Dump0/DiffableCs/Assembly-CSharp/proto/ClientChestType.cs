// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClientChestType : IMessage // TypeDefIndex: 8221
{

	// Fields
	[ProtoMember(1)]
	public uint chest_id; // 0x10
	[ProtoMember(2)]
	public uint priority; // 0x14
	[ProtoMember(3)]
	public uint coin_type; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string start_time; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string end_time; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string chest_name; // 0x30
	[ProtoMember(7, IsPacked = true)]
	public uint[] exchange_itemid; // 0x38
	[ProtoMember(8)]
	public uint free_type; // 0x40
	[ProtoMember(9)]
	public uint chest_activity; // 0x44
	[ProtoMember(10)]
	public uint chest_model_id; // 0x48
	[ProtoMember(11)]
	public long start_time_stamp; // 0x50
	[ProtoMember(12)]
	public long end_time_stamp; // 0x58
	[ProtoMember(13)]
	public uint once_price; // 0x60
	[ProtoMember(14)]
	public uint ten_price; // 0x64
	[ProtoMember(15)]
	public uint exchange_once_num; // 0x68
	[ProtoMember(16)]
	public uint exchange_ten_num; // 0x6C
	[ProtoMember(20)]
	public uint once_num; // 0x70
	[ProtoMember(21)]
	public uint ten_num; // 0x74
	[ProtoMember(22)]
	public long limit_start_time; // 0x78
	[ProtoMember(23)]
	public long limit_end_time; // 0x80
	[ProtoMember(24)]
	public uint limit_num_one; // 0x88
	[ProtoMember(25, IsPacked = true)]
	public uint[] limit_price_one; // 0x90
	[ProtoMember(26)]
	public uint limit_num_ten; // 0x98
	[ProtoMember(27, IsPacked = true)]
	public uint[] limit_price_ten; // 0xA0
	[ProtoMember(28)]
	public long discount_start_time; // 0xA8
	[ProtoMember(29)]
	public long discount_end_time; // 0xB0
	[ProtoMember(30)]
	public uint discount_price_one; // 0xB8
	[ProtoMember(31)]
	public uint discount_price_ten; // 0xBC
	[ProtoMember(32)]
	public uint show_model_male; // 0xC0
	[ProtoMember(33)]
	public uint show_model_female; // 0xC4
	[ProtoMember(34)]
	public uint rare_item_max; // 0xC8
	[ProtoMember(36)]
	public uint second_level_count; // 0xCC
	[ProtoMember(37)]
	public uint third_level_count; // 0xD0
	[ProtoMember(38, IsPacked = true)]
	public uint[] extra_reward_reset_day; // 0xD8
	[ProtoMember(39)]
	public uint chest_sub_id; // 0xE0
	[ProtoMember(41)]
	public uint chest_model_id2; // 0xE4
	[ProtoMember(42)]
	public bool drop_probability_switch; // 0xE8
	[ProtoMember(43)]
	public uint open_priority_switch; // 0xEC
	[ProtoMember(45)]
	public ELottery.Type type; // 0xF0
	[ProtoMember(46)]
	public uint forge_tab_id; // 0xF4
	[ProtoMember(47)]
	public uint extra_reward_icon; // 0xF8
	[ProtoMember(48)]
	public uint chest_hint_color; // 0xFC
	[ProtoMember(49)]
	public long drop_up_start_time; // 0x100
	[ProtoMember(50)]
	public long drop_up_end_time; // 0x108
	[ProtoMember(52)]
	public uint limit_type; // 0x110
	[ProtoMember(53)]
	public uint drop_up_price; // 0x114
	[ProtoMember(55, IsPacked = true)]
	public uint[] show_type; // 0x118
	[ProtoMember(57, IsPacked = true)]
	public uint[] multi_once_price; // 0x120
	[ProtoMember(58, IsPacked = true)]
	public uint[] price_one_type; // 0x128
	[ProtoMember(60)]
	public uint energy_gacha_buff_price; // 0x130
	[ProtoMember(61)]
	public uint energy_gacha_buff_reset_price; // 0x134
	[ProtoMember(62)]
	public uint legend_cloth_id; // 0x138
	[ProtoMember(64)]
	public uint independent_entrance_type; // 0x13C
	[ProtoMember(65)]
	public bool is_tab_vfx; // 0x140
	[ProtoMember(66)]
	public List<ChestLayoutDesc> layouts; // 0x148
	[ProtoMember(67)]
	public uint animation_type; // 0x150
	[ProtoMember(68)]
	public bool is_cdn_quality; // 0x154
	[ProtoMember(69)]
	public bool lucky_hide; // 0x155
	[ProtoMember(70)]
	public uint is_token_tower_vfx; // 0x158
	[ProtoMember(71, IsPacked = true)]
	public uint[] token_max; // 0x160
	[ProtoMember(72)]
	[DefaultValue("")]
	public string entrance_bubble; // 0x168
	[ProtoMember(73)]
	public uint change_skin_type; // 0x170
	[ProtoMember(74)]
	public bool is_fresher; // 0x174
	[ProtoMember(75)]
	public uint number_of_rounds; // 0x178
	[ProtoMember(76)]
	public uint is_multiple_jackpot; // 0x17C
	[ProtoMember(79)]
	public bool is_custom; // 0x180
	[ProtoMember(80, IsPacked = true)]
	public uint[] multi_model_id; // 0x188
	[ProtoMember(81)]
	public List<ClientDoubleWheelPrice> double_wheel_prices; // 0x190
	[ProtoMember(82)]
	public uint max_reward_id; // 0x198
	[ProtoMember(83)]
	public uint max_reward_expected_times; // 0x19C
	[ProtoMember(84)]
	public long prime_start_time; // 0x1A0
	[ProtoMember(85)]
	[DefaultValue("")]
	public string chest_rule; // 0x1A8
	[ProtoMember(96)]
	public uint lucky_remind_switch; // 0x1B0
	[ProtoMember(97)]
	public uint custom_type; // 0x1B4
	[ProtoMember(98, IsPacked = true)]
	public uint[] exchange_item_id2; // 0x1B8
	[ProtoMember(99)]
	public uint exchange_once_num2; // 0x1C0
	[ProtoMember(100)]
	public uint exchange_ten_num2; // 0x1C4
	[ProtoMember(101, IsPacked = true)]
	public uint[] extra_reward_cnts; // 0x1C8
	[ProtoMember(102)]
	public List<ChestMultiPrice> multi_price_list; // 0x1D0
	[ProtoMember(103, IsPacked = true)]
	public uint[] discount_price_one_list; // 0x1D8
	[ProtoMember(104)]
	public List<DiscountMultiPrice> discount_multi_price_list; // 0x1E0
	[ProtoMember(105)]
	public uint discount_type; // 0x1E8
	[ProtoMember(106, IsPacked = true)]
	public uint[] discount_price_ten_list; // 0x1F0
	[ProtoMember(107)]
	public bool ban_free_spin; // 0x1F8

	// Methods

	// RVA: 0x3BABE18 Offset: 0x3BABE18 VA: 0x3BABE18
	public void .ctor() { }

	// RVA: 0x3BAC004 Offset: 0x3BAC004 VA: 0x3BAC004 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
