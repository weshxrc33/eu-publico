// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSProcessInviteToClanReq // TypeDefIndex: 7959
{

	// Fields
	[ProtoMember(1)]
	public ulong inviter_id; // 0x10
	[ProtoMember(2)]
	public ulong clan_id; // 0x18
	[ProtoMember(3)]
	public bool is_clan_war_recruit; // 0x20
	[ProtoMember(4)]
	public bool is_admin; // 0x21
	[ProtoMember(5)]
	public ulong invitee_id; // 0x28

	// Methods

	// RVA: 0x3BA2614 Offset: 0x3BA2614 VA: 0x3BA2614
	public void .ctor() { }
}
