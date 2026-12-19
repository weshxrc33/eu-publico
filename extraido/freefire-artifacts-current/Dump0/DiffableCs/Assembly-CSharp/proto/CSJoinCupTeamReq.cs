// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSJoinCupTeamReq // TypeDefIndex: 7722
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[ProtoMember(2)]
	public bool recruit_by_chat; // 0x18
	[ProtoMember(3)]
	public uint applicant_tier; // 0x1C
	[ProtoMember(4)]
	public CupGroupMemberInfo group_member_info; // 0x20

	// Methods

	// RVA: 0x3A9A40C Offset: 0x3A9A40C VA: 0x3A9A40C
	public void .ctor() { }
}
