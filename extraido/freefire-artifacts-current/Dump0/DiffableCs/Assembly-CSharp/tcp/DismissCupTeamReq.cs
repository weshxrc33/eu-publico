// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class DismissCupTeamReq // TypeDefIndex: 1707
{

	// Fields
	[ProtoMember(1)]
	public ulong cup_team_id; // 0x10
	[ProtoMember(2)]
	public ulong dismisser_id; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string cup_team_name; // 0x20
	[ProtoMember(4)]
	public uint cup_type; // 0x28
	[ProtoMember(5)]
	public uint cup_id; // 0x2C

	// Methods

	// RVA: 0x2201D78 Offset: 0x2201D78 VA: 0x2201D78
	public void .ctor() { }
}
