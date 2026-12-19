// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class UGCMatchStats // TypeDefIndex: 8877
{

	// Fields
	[ProtoMember(1)]
	public bool is_draw; // 0x10
	[ProtoMember(2)]
	public int mode_template_id; // 0x14
	[ProtoMember(3)]
	public ulong self_account_id; // 0x18
	[ProtoMember(4)]
	public ulong self_team_index; // 0x20
	[ProtoMember(5, IsPacked = true)]
	public int[] score_type_to_show; // 0x28
	[ProtoMember(6)]
	public List<UGCTeamStats> all_team_stats; // 0x30
	[DefaultValue("")]
	[ProtoMember(7)]
	public string map_name; // 0x38
	[ProtoMember(8, IsPacked = true)]
	public int[] rank_to_score_rule; // 0x40
	[ProtoMember(9)]
	public bool use_custom_result; // 0x48
	[ProtoMember(10)]
	public long vip_survival_time; // 0x50

	// Methods

	// RVA: 0x3CA3570 Offset: 0x3CA3570 VA: 0x3CA3570
	public void .ctor() { }
}
