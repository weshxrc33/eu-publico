// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSReportPlayerBehaviorReq // TypeDefIndex: 9047
{

	// Fields
	[ProtoMember(1)]
	public ulong offender_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string offender_nickname; // 0x18
	[ProtoMember(3)]
	public ulong match_id; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public List<ECreditScore.ReportType> report_types; // 0x28
	[ProtoMember(5)]
	public uint offender_head_pic; // 0x30
	[ProtoMember(6)]
	public ExternalIconInfo offender_external_icon_info; // 0x38
	[ProtoMember(7)]
	public uint game_mode; // 0x40
	[ProtoMember(8)]
	public uint match_mode; // 0x44

	// Methods

	// RVA: 0x3CA9DC0 Offset: 0x3CA9DC0 VA: 0x3CA9DC0
	public void .ctor() { }
}
