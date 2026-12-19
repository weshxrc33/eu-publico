// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSCreateCupTeamReq // TypeDefIndex: 7715
{

	// Fields
	[ProtoMember(1)]
	public uint cup_type; // 0x10
	[ProtoMember(2)]
	public uint cup_id; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string team_name; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string country_or_area; // 0x20
	[ProtoMember(5)]
	public uint head_pic; // 0x28
	[ProtoMember(6)]
	public uint banner_id; // 0x2C

	// Methods

	// RVA: 0x3A9A368 Offset: 0x3A9A368 VA: 0x3A9A368
	public void .ctor() { }
}
