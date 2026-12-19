// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MatchReplayReporter // TypeDefIndex: 9183
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string nickname; // 0x18
	[ProtoMember(3)]
	public ECreditScore.ReportType report_type; // 0x20
	[ProtoMember(4)]
	public uint reporter_time_ms; // 0x24
	[ProtoMember(5)]
	public uint main_reason; // 0x28
	[ProtoMember(6, IsPacked = true)]
	public uint[] sub_reason; // 0x30

	// Methods

	// RVA: 0x3CAEBF4 Offset: 0x3CAEBF4 VA: 0x3CAEBF4
	public void .ctor() { }
}
