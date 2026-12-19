// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class InviteToCupTeamReq // TypeDefIndex: 1705
{

	// Fields
	[ProtoMember(1)]
	public ulong inviter_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string inviter_name; // 0x18
	[ProtoMember(3)]
	public ulong cup_team_id; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string cup_team_name; // 0x28
	[ProtoMember(5)]
	public uint cup_type; // 0x30
	[ProtoMember(6)]
	public uint cup_id; // 0x34
	[ProtoMember(7)]
	public uint team_tier; // 0x38
	[ProtoMember(8)]
	public CupGroupMemberInfo group_member_info; // 0x40

	// Methods

	// RVA: 0x2201CFC Offset: 0x2201CFC VA: 0x2201CFC
	public void .ctor() { }
}
