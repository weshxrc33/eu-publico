// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupInviteNtf : IMessage // TypeDefIndex: 1801
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public GroupMemberInfo inviter_info; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] map_ids; // 0x20
	[ProtoMember(5)]
	public uint game_mode; // 0x28
	[ProtoMember(6)]
	public uint group_mode; // 0x2C
	[ProtoMember(7)]
	public uint match_mode; // 0x30
	[DefaultValue("")]
	[ProtoMember(8)]
	public string secret_code; // 0x38
	[ProtoMember(9)]
	public EGroup.InviteeType target_type; // 0x40
	[ProtoMember(10)]
	public uint difficulty; // 0x44
	[ProtoMember(11)]
	public List<string> topic_workshop_codes; // 0x48
	[ProtoMember(12)]
	public ulong social_match_id; // 0x50
	[ProtoMember(13)]
	public uint social_mode; // 0x58
	[ProtoMember(14)]
	public uint member_cnt; // 0x5C

	// Methods

	// RVA: 0x22029F8 Offset: 0x22029F8 VA: 0x22029F8
	public void .ctor() { }

	// RVA: 0x2202AB0 Offset: 0x2202AB0 VA: 0x2202AB0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
