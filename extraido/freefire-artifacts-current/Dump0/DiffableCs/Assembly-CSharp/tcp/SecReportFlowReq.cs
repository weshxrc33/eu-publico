// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class SecReportFlowReq // TypeDefIndex: 1590
{

	// Fields
	[ProtoMember(1)]
	public uint plat_id; // 0x10
	[ProtoMember(2)]
	public uint area_id; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string open_id; // 0x18
	[ProtoMember(4)]
	public ulong battle_id; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string be_report_open_id; // 0x28
	[ProtoMember(6)]
	public uint be_report_camp; // 0x30
	[ProtoMember(7)]
	public uint complaint_type; // 0x34
	[DefaultValue("")]
	[ProtoMember(8)]
	public string sec_report_data; // 0x38
	[ProtoMember(9)]
	public uint is_special_mode; // 0x40
	[ProtoMember(10)]
	public uint be_report_plat_id; // 0x44
	[ProtoMember(11, IsPacked = true)]
	public uint[] complaint_sub_type; // 0x48
	[DefaultValue("")]
	[ProtoMember(12)]
	public string be_report_client_version; // 0x50
	[ProtoMember(13)]
	public uint be_report_using_version; // 0x58

	// Methods

	// RVA: 0x2200A20 Offset: 0x2200A20 VA: 0x2200A20
	public void .ctor() { }
}
