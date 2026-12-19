// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomWorkshopFriendGameInviteNtf // TypeDefIndex: 2210
{

	// Fields
	[ProtoMember(1)]
	public ulong target_room_id; // 0x10
	[ProtoMember(2)]
	public ulong inviter_id; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string inviter_nickname; // 0x20
	[ProtoMember(4)]
	public uint inviter_head_pic; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string workshop_code; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string workshop_name; // 0x38
	[ProtoMember(7)]
	public uint map_id; // 0x40
	[ProtoMember(8)]
	public uint game_mode; // 0x44

	// Methods

	// RVA: 0x220E0DC Offset: 0x220E0DC VA: 0x220E0DC
	public void .ctor() { }
}
