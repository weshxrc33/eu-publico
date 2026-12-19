// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSCreateTeamReq // TypeDefIndex: 8446
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string team_name; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string contact_info; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string country_or_area; // 0x20
	[ProtoMember(4)]
	public uint head_pic; // 0x28
	[ProtoMember(5)]
	public uint banner_id; // 0x2C
	[ProtoMember(6)]
	public uint scale_type; // 0x30
	[ProtoMember(7)]
	public ulong group_id; // 0x38

	// Methods

	// RVA: 0x3C9893C Offset: 0x3C9893C VA: 0x3C9893C
	public void .ctor() { }
}
