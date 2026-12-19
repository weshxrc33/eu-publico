// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class InGameReport // TypeDefIndex: 7594
{

	// Fields
	[ProtoMember(1)]
	public ECreditScore.ReportType report_type; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public ulong[] reported_account_ids; // 0x18
	[ProtoMember(3)]
	public bool ignore_reporter_cnt; // 0x20

	// Methods

	// RVA: 0x3A95B78 Offset: 0x3A95B78 VA: 0x3A95B78
	public void .ctor() { }
}
