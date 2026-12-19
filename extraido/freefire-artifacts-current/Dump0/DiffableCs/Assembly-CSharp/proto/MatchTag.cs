// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MatchTag // TypeDefIndex: 7276
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string fighting_style_br; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string landing_point; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string skydiving_dominates; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string communication_br; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string communication_cs; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string tolerance_tag_cs; // 0x38
	[ProtoMember(7)]
	public uint gem_consume_num; // 0x40
	[ProtoMember(8)]
	public int is_real_newbie; // 0x44
	[DefaultValue("")]
	[ProtoMember(9)]
	public string act_tag; // 0x48
	[ProtoMember(10)]
	public int act_30d; // 0x50
	[ProtoMember(11)]
	[DefaultValue("")]
	public string rescue_prefer; // 0x58
	[DefaultValue("")]
	[ProtoMember(12)]
	public string add_prefer; // 0x60
	[ProtoMember(13)]
	[DefaultValue("")]
	public string rush_prefer; // 0x68
	[DefaultValue("")]
	[ProtoMember(14)]
	public string huddle_prefer; // 0x70
	[ProtoMember(15)]
	public int is_pay_180d; // 0x78
	[ProtoMember(17)]
	public uint cs_high_win_rate; // 0x7C
	[ProtoMember(18)]
	public uint cs_target_rank_sensitive; // 0x80
	[ProtoMember(19)]
	public List<MatchScoreTag> score_tags; // 0x88
	[ProtoMember(20)]
	[DefaultValue("")]
	public string br_bot_point_tolerance; // 0x90
	[ProtoMember(21)]
	[DefaultValue("")]
	public string cs_bot_point_tolerance; // 0x98

	// Methods

	// RVA: 0x3A8F300 Offset: 0x3A8F300 VA: 0x3A8F300
	public void .ctor() { }
}
