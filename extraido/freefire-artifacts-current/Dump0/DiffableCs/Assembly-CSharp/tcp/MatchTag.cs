// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class MatchTag // TypeDefIndex: 2377
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string fighting_style_br; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string landing_point; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string skydiving_dominates; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string communication_br; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string communication_cs; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string tolerance_tag_cs; // 0x38
	[ProtoMember(7)]
	public uint gem_consume_num; // 0x40
	[ProtoMember(8)]
	public int is_real_newbie; // 0x44
	[ProtoMember(9)]
	[DefaultValue("")]
	public string act_tag; // 0x48
	[ProtoMember(10)]
	public int act_30d; // 0x50
	[DefaultValue("")]
	[ProtoMember(11)]
	public string rescue_prefer; // 0x58
	[DefaultValue("")]
	[ProtoMember(12)]
	public string add_prefer; // 0x60
	[ProtoMember(13)]
	[DefaultValue("")]
	public string rush_prefer; // 0x68
	[ProtoMember(14)]
	[DefaultValue("")]
	public string huddle_prefer; // 0x70
	[ProtoMember(15)]
	public int is_pay_180d; // 0x78
	[ProtoMember(16)]
	public uint cs_win_restart_correlation; // 0x7C
	[ProtoMember(17)]
	public uint cs_target_rank_sensitive; // 0x80
	[ProtoMember(18)]
	public List<MatchScoreTag> score_tags; // 0x88
	[ProtoMember(19)]
	[DefaultValue("")]
	public string br_bot_point_tolerance; // 0x90
	[DefaultValue("")]
	[ProtoMember(20)]
	public string cs_bot_point_tolerance; // 0x98

	// Methods

	// RVA: 0x2313C58 Offset: 0x2313C58 VA: 0x2313C58
	public void .ctor() { }
}
