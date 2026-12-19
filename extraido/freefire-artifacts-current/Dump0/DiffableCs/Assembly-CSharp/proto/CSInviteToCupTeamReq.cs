// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSInviteToCupTeamReq // TypeDefIndex: 7725
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[ProtoMember(2)]
	public ulong invitee_id; // 0x18
	[ProtoMember(3)]
	public CupGroupMemberInfo group_member_info; // 0x20

	// Methods

	// RVA: 0x3A9A424 Offset: 0x3A9A424 VA: 0x3A9A424
	public void .ctor() { }
}
