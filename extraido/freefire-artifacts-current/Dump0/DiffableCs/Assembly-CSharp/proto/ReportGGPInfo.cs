// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ReportGGPInfo : IMessage // TypeDefIndex: 7189
{

	// Fields
	[ProtoMember(1)]
	public bool is_report_to_ggp; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string ggp_url; // 0x18
	[ProtoMember(3)]
	public long ut_flag; // 0x20
	[ProtoMember(4)]
	public bool is_transfer_report; // 0x28
	[ProtoMember(5)]
	public bool is_enable_ggp; // 0x29
	[ProtoMember(6)]
	[DefaultValue("")]
	public string content; // 0x30
	[ProtoMember(7)]
	public bool is_get_feature; // 0x38
	[ProtoMember(8)]
	public bool is_get_flag; // 0x39
	[ProtoMember(9)]
	public bool is_enable_tcp; // 0x3A
	[ProtoMember(10)]
	[DefaultValue("")]
	public string gin_token; // 0x40

	// Methods

	// RVA: 0x3A8DC10 Offset: 0x3A8DC10 VA: 0x3A8DC10
	public void .ctor() { }

	// RVA: 0x3A8DC94 Offset: 0x3A8DC94 VA: 0x3A8DC94 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
