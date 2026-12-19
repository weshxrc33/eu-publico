// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSInviteToClanReq // TypeDefIndex: 7958
{

	// Fields
	[ProtoMember(1)]
	public ulong invitee_id; // 0x10
	[ProtoMember(2)]
	public EClan.InvitationType invitation_type; // 0x18
	[ProtoMember(3)]
	public bool is_friend; // 0x1C
	[ProtoMember(4)]
	public ClanInviteeExtraInfo invitee_extra_info; // 0x20

	// Methods

	// RVA: 0x3BA260C Offset: 0x3BA260C VA: 0x3BA260C
	public void .ctor() { }
}
