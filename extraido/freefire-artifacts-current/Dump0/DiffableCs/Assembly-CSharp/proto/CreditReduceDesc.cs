// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CreditReduceDesc : IMessage // TypeDefIndex: 10763
{

	// Fields
	[ProtoMember(1)]
	public ECreditScore.ReportType report_type; // 0x10
	[ProtoMember(2)]
	public uint behavior_rule_id; // 0x14
	[ProtoMember(3)]
	public uint credit_reduce; // 0x18
	[ProtoMember(5)]
	public bool ignore_extra_punish; // 0x1C
	[ProtoMember(6)]
	public uint main_report_type; // 0x20
	[ProtoMember(7)]
	public uint credit_punish_times; // 0x24
	[ProtoMember(8)]
	public uint extra_credit_reduce; // 0x28
	[ProtoMember(9)]
	public uint credit_reduce_max; // 0x2C
	[ProtoMember(10)]
	public uint reporter_cnt; // 0x30
	[ProtoMember(11)]
	public uint violation_rate; // 0x34
	[ProtoMember(12)]
	public uint backtracking_day_cnt; // 0x38
	[ProtoMember(13)]
	public uint backtracking_match_cnt_limit; // 0x3C
	[ProtoMember(14)]
	public uint rank_sort; // 0x40
	[ProtoMember(15)]
	public bool only_in_game; // 0x44

	// Methods

	// RVA: 0x3FC1480 Offset: 0x3FC1480 VA: 0x3FC1480
	public void .ctor() { }

	// RVA: 0x3FC1488 Offset: 0x3FC1488 VA: 0x3FC1488 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
