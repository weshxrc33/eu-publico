// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSReportWorkshopCodeReq // TypeDefIndex: 8856
{

	// Fields
	[ProtoMember(1)]
	public uint report_type; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string workshop_code; // 0x18
	[ProtoMember(3)]
	public uint report_channel; // 0x20
	[ProtoMember(4)]
	public ulong match_id; // 0x28
	[ProtoMember(5)]
	public uint map_scene; // 0x30
	[ProtoMember(6, IsPacked = true)]
	public uint[] violation_issues; // 0x38
	[DefaultValue("")]
	[ProtoMember(7)]
	public string violation_issue_text; // 0x40
	[ProtoMember(8, IsPacked = true)]
	public uint[] other_issues; // 0x48
	[DefaultValue("")]
	[ProtoMember(9)]
	public string other_issue_text; // 0x50

	// Methods

	// RVA: 0x3CA2D5C Offset: 0x3CA2D5C VA: 0x3CA2D5C
	public void .ctor() { }
}
