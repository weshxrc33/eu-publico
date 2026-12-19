// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ApproveCupTeamInvitationReq // TypeDefIndex: 1706
{

	// Fields
	[ProtoMember(1)]
	public ulong invitee_id; // 0x10
	[ProtoMember(2)]
	public ulong cup_team_id; // 0x18
	[ProtoMember(3)]
	public uint cup_type; // 0x20
	[ProtoMember(4)]
	public uint cup_id; // 0x24

	// Methods

	// RVA: 0x2201D70 Offset: 0x2201D70 VA: 0x2201D70
	public void .ctor() { }
}
