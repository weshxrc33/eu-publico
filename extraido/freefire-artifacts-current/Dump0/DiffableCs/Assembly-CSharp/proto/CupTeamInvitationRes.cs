// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CupTeamInvitationRes // TypeDefIndex: 7734
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint tier; // 0x18
	[ProtoMember(3)]
	public ulong team_id; // 0x20
	[ProtoMember(4)]
	public uint cup_type; // 0x28
	[ProtoMember(5)]
	public uint cup_id; // 0x2C
	[ProtoMember(6)]
	public ulong inviter_id; // 0x30
	[ProtoMember(7)]
	public ulong create_at; // 0x38

	// Methods

	// RVA: 0x3A9A55C Offset: 0x3A9A55C VA: 0x3A9A55C
	public void .ctor() { }
}
