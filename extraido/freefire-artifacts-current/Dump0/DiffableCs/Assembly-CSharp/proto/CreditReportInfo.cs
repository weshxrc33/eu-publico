// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CreditReportInfo // TypeDefIndex: 9054
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string nickname; // 0x10
	[ProtoMember(2)]
	public uint status; // 0x18
	[ProtoMember(3)]
	public long report_time; // 0x20
	[ProtoMember(4)]
	public uint report_type; // 0x28
	[ProtoMember(5)]
	public ulong unique_id; // 0x30
	[ProtoMember(6)]
	public ulong be_reported_id; // 0x38

	// Methods

	// RVA: 0x3CAAD4C Offset: 0x3CAAD4C VA: 0x3CAAD4C
	public void .ctor() { }
}
