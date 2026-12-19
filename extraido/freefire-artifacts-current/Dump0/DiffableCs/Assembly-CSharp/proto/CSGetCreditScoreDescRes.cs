// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCreditScoreDescRes : IMessage // TypeDefIndex: 9048
{

	// Fields
	[ProtoMember(1)]
	public CreditSettingDesc credit_setting_desc; // 0x10
	[ProtoMember(2)]
	public CreditSwitchDesc credit_switch_desc; // 0x18
	[ProtoMember(3)]
	public List<CreditPunishDesc> credit_punish_desc; // 0x20
	[ProtoMember(4)]
	public CreditAwardDesc credit_award_desc; // 0x28
	[ProtoMember(5)]
	public List<CreditReduceDesc> credit_reduce_desc_list; // 0x30
	[ProtoMember(6)]
	public List<CreditPenaltyDesc> credit_penalty_desc_list; // 0x38
	[ProtoMember(7)]
	public BehavioralPointsDesc credit_behavior_desc; // 0x40
	[ProtoMember(8)]
	public List<CreditAutoReportDesc> credit_auto_report_desc; // 0x48
	[ProtoMember(9)]
	public PhotoWallReportDesc photo_wall_report_desc; // 0x50

	// Methods

	// RVA: 0x3CA9E78 Offset: 0x3CA9E78 VA: 0x3CA9E78
	public void .ctor() { }

	// RVA: 0x3CAA000 Offset: 0x3CAA000 VA: 0x3CAA000 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
