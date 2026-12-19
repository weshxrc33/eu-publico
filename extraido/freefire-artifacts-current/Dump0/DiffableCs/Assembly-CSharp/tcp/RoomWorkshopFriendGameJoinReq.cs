// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomWorkshopFriendGameJoinReq // TypeDefIndex: 2208
{

	// Fields
	[ProtoMember(1)]
	public ulong target_room_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string code; // 0x18
	[ProtoMember(3)]
	public List<AccountIDCPingInfo> ping_list; // 0x20
	[ProtoMember(4)]
	public List<AccountIDCPingInfo> proxy_ping_list; // 0x28
	[ProtoMember(5, IsPacked = true)]
	public uint[] available_maps; // 0x30
	[ProtoMember(6)]
	public List<MapVersionInfo> map_versions; // 0x38
	[DefaultValue("")]
	[ProtoMember(7)]
	public string language; // 0x40
	[ProtoMember(8)]
	public RoomPlatformDetail platform_detail; // 0x48
	[ProtoMember(9)]
	public ulong original_room_id; // 0x50
	[ProtoMember(10)]
	public ulong inviter_id; // 0x58
	[ProtoMember(11)]
	[DefaultValue("")]
	public string gp_player_id; // 0x60
	[ProtoMember(12)]
	public ulong target_account_id; // 0x68
	[ProtoMember(13)]
	public uint join_type; // 0x70
	[ProtoMember(14)]
	public long workshop_update_time; // 0x78

	// Methods

	// RVA: 0x220DF84 Offset: 0x220DF84 VA: 0x220DF84
	public void .ctor() { }
}
