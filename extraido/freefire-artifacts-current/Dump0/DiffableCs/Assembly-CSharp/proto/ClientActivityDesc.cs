// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClientActivityDesc : IMessage // TypeDefIndex: 7928
{

	// Fields
	[ProtoMember(1)]
	public uint group_id; // 0x10
	[ProtoMember(2)]
	public uint activity_id; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string act_title; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string act_text; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string award_context; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string image_url; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string image_url_for_lobby; // 0x38
	[ProtoMember(8)]
	public uint activity_type; // 0x40
	[ProtoMember(9)]
	public uint sort_id; // 0x44
	[ProtoMember(10)]
	public uint is_process_show; // 0x48
	[ProtoMember(11)]
	public uint act_tag; // 0x4C
	[ProtoMember(12)]
	public uint gos_pos; // 0x50
	[ProtoMember(13)]
	public long start_time; // 0x58
	[ProtoMember(14)]
	public long end_time; // 0x60
	[ProtoMember(15)]
	public uint cdt_value; // 0x68
	[ProtoMember(16)]
	public List<AwardDesc> awards; // 0x70
	[ProtoMember(17)]
	public List<Item> exchange_items; // 0x78
	[ProtoMember(18)]
	public long show_time; // 0x80
	[ProtoMember(19)]
	public uint table_type; // 0x88
	[DefaultValue("")]
	[ProtoMember(20)]
	public string original_start_time; // 0x90
	[ProtoMember(21)]
	[DefaultValue("")]
	public string original_end_time; // 0x98
	[DefaultValue("")]
	[ProtoMember(22)]
	public string image_url_for_top_up; // 0xA0
	[ProtoMember(23)]
	public uint affiliate_table; // 0xA8
	[ProtoMember(24)]
	public uint activity_class; // 0xAC
	[ProtoMember(25, IsPacked = true)]
	public long[] hint_reset_time; // 0xB0
	[ProtoMember(26)]
	public uint pre_cdt_gos_pos; // 0xB8
	[ProtoMember(27, IsPacked = true)]
	public uint[] pre_cdt_item_ids; // 0xC0
	[ProtoMember(28)]
	public uint min_level; // 0xC8
	[ProtoMember(29)]
	public uint max_level; // 0xCC
	[ProtoMember(30)]
	public bool big_prize; // 0xD0
	[ProtoMember(31)]
	public EActivity.SubType sub_type; // 0xD4
	[ProtoMember(32)]
	public long stop_show_time; // 0xD8
	[ProtoMember(33)]
	public EActivity.CircleType circle_type; // 0xE0
	[ProtoMember(34)]
	public uint award_expression; // 0xE4
	[ProtoMember(35)]
	public EActivity.ConditionType cdt; // 0xE8
	[ProtoMember(36)]
	public EActivity.PreConditionType pre_cdt1; // 0xEC
	[ProtoMember(37)]
	public uint pre_cdv1; // 0xF0
	[DefaultValue("")]
	[ProtoMember(38)]
	public string sub_gos_pos; // 0xF8
	[ProtoMember(39)]
	public uint row_id; // 0x100
	[ProtoMember(40)]
	public uint act_style; // 0x104
	[ProtoMember(41)]
	public uint top_fixed_pix; // 0x108
	[ProtoMember(42)]
	public uint row_pix; // 0x10C
	[ProtoMember(43)]
	public List<ActivityRowDesc> row_infos; // 0x110
	[ProtoMember(44)]
	public uint recharge_show; // 0x118
	[ProtoMember(45)]
	public EActivity.PreConditionType pre_cdt2; // 0x11C
	[ProtoMember(46)]
	public uint pre_cdv2; // 0x120
	[ProtoMember(47)]
	public bool is_stay_after_finished; // 0x124
	[ProtoMember(48)]
	public bool is_hide_goto; // 0x125
	[ProtoMember(49)]
	public long show_end_time; // 0x128
	[ProtoMember(50)]
	public bool is_hide_end_time; // 0x130
	[ProtoMember(51)]
	public uint show_end_time_style; // 0x134
	[ProtoMember(52)]
	public long real_end_time; // 0x138
	[ProtoMember(53)]
	public uint red_dot_refresh_interval; // 0x140
	[ProtoMember(54)]
	public EActivity.MultiCdtValuesType multi_cdt_values_type; // 0x144
	[ProtoMember(55, IsPacked = true)]
	public uint[] multi_cdt_values; // 0x148
	[ProtoMember(56)]
	public List<AwardDescList> multi_cdt_awards; // 0x150
	[ProtoMember(57)]
	public bool multi_claim; // 0x158
	[ProtoMember(58)]
	public uint max_data; // 0x15C
	[ProtoMember(59)]
	public uint activity_reward_limit_id; // 0x160
	public int MultiCdtStageIndex; // 0x164

	// Properties
	public bool IsMultiCdtStage { get; }

	// Methods

	// RVA: 0x3BA092C Offset: 0x3BA092C VA: 0x3BA092C
	public void .ctor() { }

	// RVA: 0x3BA0B60 Offset: 0x3BA0B60 VA: 0x3BA0B60 Slot: 4
	public void ParseFrom(ProtoReader reader) { }

	// RVA: 0x3BA16D4 Offset: 0x3BA16D4 VA: 0x3BA16D4
	public bool get_IsMultiCdtStage() { }

	// RVA: 0x3BA16E4 Offset: 0x3BA16E4 VA: 0x3BA16E4
	public ClientActivityDesc CloneAsMultiCdtStage(int stageIndex) { }
}
