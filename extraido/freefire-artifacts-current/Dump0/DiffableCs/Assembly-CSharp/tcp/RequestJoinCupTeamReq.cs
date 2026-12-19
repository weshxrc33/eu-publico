// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RequestJoinCupTeamReq // TypeDefIndex: 1702
{

	// Fields
	[ProtoMember(1)]
	public ulong applicant_id; // 0x10
	[ProtoMember(2)]
	public uint cup_type; // 0x18
	[ProtoMember(3)]
	public uint cup_id; // 0x1C
	[ProtoMember(4)]
	public uint applicant_tier; // 0x20
	[ProtoMember(5)]
	public CupGroupMemberInfo group_member_info; // 0x28

	// Methods

	// RVA: 0x2201CE4 Offset: 0x2201CE4 VA: 0x2201CE4
	public void .ctor() { }
}
