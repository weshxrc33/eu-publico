// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSModifyCupTeamInfoReq // TypeDefIndex: 7729
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string team_name; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string country_or_area; // 0x20
	[ProtoMember(4)]
	public uint head_pic; // 0x28
	[ProtoMember(5)]
	public uint banner_id; // 0x2C

	// Methods

	// RVA: 0x3A9A444 Offset: 0x3A9A444 VA: 0x3A9A444
	public void .ctor() { }
}
