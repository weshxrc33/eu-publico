// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupAcceptJoinReq // TypeDefIndex: 1804
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public ulong joiner_account_id; // 0x18
	[ProtoMember(8)]
	public EGroup.InviteeType invitee_type; // 0x20

	// Methods

	// RVA: 0x2203008 Offset: 0x2203008 VA: 0x2203008
	public void .ctor() { }
}
