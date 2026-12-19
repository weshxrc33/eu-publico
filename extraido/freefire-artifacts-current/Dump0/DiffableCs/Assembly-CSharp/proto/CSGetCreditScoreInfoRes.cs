// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCreditScoreInfoRes // TypeDefIndex: 9049
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint credit_score; // 0x18
	[ProtoMember(3)]
	public bool is_init; // 0x1C
	[ProtoMember(4)]
	public ECreditScore.RewardState reward_state; // 0x20
	[ProtoMember(5)]
	public uint periodic_summary_like_cnt; // 0x24
	[ProtoMember(6)]
	public uint periodic_summary_illegal_cnt; // 0x28
	[ProtoMember(8)]
	public uint weekly_match_cnt; // 0x2C
	[ProtoMember(9)]
	public long periodic_summary_start_time; // 0x30
	[ProtoMember(10)]
	public long periodic_summary_end_time; // 0x38
	[ProtoMember(11)]
	public ECreditScore.SummaryLevel periodic_summary_level; // 0x40
	[ProtoMember(12)]
	public List<CreditPunishOtherInfo> credit_punish_other_info; // 0x48
	[ProtoMember(13)]
	public PhotoWallReportInfo photo_wall_report_info; // 0x50

	// Methods

	// RVA: 0x3CAAAF0 Offset: 0x3CAAAF0 VA: 0x3CAAAF0
	public void .ctor() { }
}
