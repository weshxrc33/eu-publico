// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomWorkshopFriendGameJoinCheckNtf // TypeDefIndex: 2207
{

	// Fields
	[ProtoMember(1)]
	public ulong target_room_id; // 0x10
	[ProtoMember(2)]
	public bool need_code; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string workshop_code; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string workshop_name; // 0x28
	[ProtoMember(5)]
	public uint map_id; // 0x30
	[ProtoMember(6)]
	public uint game_mode; // 0x34

	// Methods

	// RVA: 0x220DF10 Offset: 0x220DF10 VA: 0x220DF10
	public void .ctor() { }
}
