// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class TopUpTeamInvitationNtf // TypeDefIndex: 2448
{

	// Fields
	[ProtoMember(1)]
	public ulong friend_account_id; // 0x10
	[ProtoMember(2)]
	public long request_timestamp; // 0x18
	[ProtoMember(3)]
	public TopUpTeam team_info; // 0x20

	// Methods

	// RVA: 0x2317514 Offset: 0x2317514 VA: 0x2317514
	public void .ctor() { }
}
