// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSModifyTeamInfoReq // TypeDefIndex: 8456
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string team_name; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string country_or_area; // 0x20
	[ProtoMember(4)]
	public uint head_pic; // 0x28
	[ProtoMember(5)]
	public uint banner_id; // 0x2C

	// Methods

	// RVA: 0x3C98A08 Offset: 0x3C98A08 VA: 0x3C98A08
	public void .ctor() { }
}
