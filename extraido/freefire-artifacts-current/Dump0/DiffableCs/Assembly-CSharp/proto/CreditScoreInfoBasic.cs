// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CreditScoreInfoBasic : IMessage // TypeDefIndex: 6657
{

	// Fields
	[ProtoMember(1)]
	public uint credit_score; // 0x10
	[ProtoMember(2)]
	public bool is_init; // 0x14
	[ProtoMember(3)]
	public ECreditScore.RewardState reward_state; // 0x18
	[ProtoMember(4)]
	public uint periodic_summary_like_cnt; // 0x1C
	[ProtoMember(5)]
	public uint periodic_summary_illegal_cnt; // 0x20
	[ProtoMember(7)]
	public uint weekly_match_cnt; // 0x24
	[ProtoMember(8)]
	public long periodic_summary_start_time; // 0x28
	[ProtoMember(9)]
	public long periodic_summary_end_time; // 0x30
	[ProtoMember(10)]
	public ECreditScore.SummaryLevel periodic_summary_level; // 0x38
	[ProtoMember(11)]
	public PhotoWallReportInfo photo_wall_report_info; // 0x40

	// Methods

	// RVA: 0x3A84D8C Offset: 0x3A84D8C VA: 0x3A84D8C
	public void .ctor() { }

	// RVA: 0x3A84D94 Offset: 0x3A84D94 VA: 0x3A84D94 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
