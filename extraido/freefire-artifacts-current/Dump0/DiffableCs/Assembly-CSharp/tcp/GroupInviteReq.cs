// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupInviteReq // TypeDefIndex: 1800
{

	// Fields
	[ProtoMember(1)]
	public ulong invitee_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string invitee_region; // 0x18
	[ProtoMember(3)]
	public EGroup.InviteChannelType channel_type; // 0x20
	[ProtoMember(4)]
	public EGroup.InviteeType invitee_type; // 0x24
	[ProtoMember(5)]
	[DefaultValue("")]
	public string deeplink; // 0x28
	[ProtoMember(6)]
	public uint push_type; // 0x30
	[ProtoMember(7)]
	public uint difficulty; // 0x34
	[ProtoMember(8)]
	public List<string> topic_workshop_codes; // 0x38
	[ProtoMember(9)]
	public ulong social_match_id; // 0x40
	[ProtoMember(10)]
	public uint social_mode; // 0x48

	// Methods

	// RVA: 0x2202930 Offset: 0x2202930 VA: 0x2202930
	public void .ctor() { }
}
