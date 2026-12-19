// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ApproveInvitationReq // TypeDefIndex: 1666
{

	// Fields
	[ProtoMember(1)]
	public ulong invitee_id; // 0x10
	[ProtoMember(2)]
	public ulong clan_id; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string clan_channel_secret; // 0x20

	// Methods

	// RVA: 0x220162C Offset: 0x220162C VA: 0x220162C
	public void .ctor() { }
}
