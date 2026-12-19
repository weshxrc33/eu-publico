// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomSpectateReq // TypeDefIndex: 2113
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string code; // 0x18
	[ProtoMember(3)]
	public ulong group_id; // 0x20
	[ProtoMember(4)]
	public bool is_solo; // 0x28
	[ProtoMember(5)]
	public List<JoinRoomPlayerInfo> players; // 0x30
	[ProtoMember(6)]
	public List<AccountIDCPingInfo> ping_list; // 0x38
	[ProtoMember(7, IsPacked = true)]
	public uint[] available_maps; // 0x40
	[ProtoMember(8)]
	public ERoom.Type room_type; // 0x48
	[DefaultValue("")]
	[ProtoMember(9)]
	public string language; // 0x50
	[ProtoMember(10)]
	public List<AccountIDCPingInfo> proxy_ping_list; // 0x58
	[ProtoMember(11)]
	public List<MapVersionInfo> map_versions; // 0x60
	[ProtoMember(13)]
	public long workshop_update_time; // 0x68

	// Methods

	// RVA: 0x220C5C0 Offset: 0x220C5C0 VA: 0x220C5C0
	public void .ctor() { }
}
