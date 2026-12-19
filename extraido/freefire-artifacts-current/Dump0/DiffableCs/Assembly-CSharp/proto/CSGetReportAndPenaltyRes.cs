// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetReportAndPenaltyRes // TypeDefIndex: 9053
{

	// Fields
	[ProtoMember(1)]
	public List<CreditReportInfo> credit_repoter_list; // 0x10
	[ProtoMember(2)]
	public List<CreditPenaltyInfo> credit_penalty_list; // 0x18
	[ProtoMember(3)]
	public List<CreditCompensationInfo> credit_compensation_list; // 0x20

	// Methods

	// RVA: 0x3CAAC18 Offset: 0x3CAAC18 VA: 0x3CAAC18
	public void .ctor() { }
}
