// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class JoinRoomPlayerInfo // TypeDefIndex: 2116
{

	// Fields
	[ProtoMember(1)]
	public ulong conn_id; // 0x10
	[ProtoMember(2)]
	public uint emulator_score; // 0x18
	[ProtoMember(3)]
	public AccountMatchInfo basic_info; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public uint[] available_maps; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string country_code; // 0x30
	[ProtoMember(6)]
	public uint using_version; // 0x38
	[ProtoMember(7)]
	[DefaultValue("")]
	public string language; // 0x40
	[ProtoMember(8)]
	public List<MapVersionInfo> map_versions; // 0x48
	[DefaultValue("")]
	[ProtoMember(9)]
	public string gp_player_id; // 0x50
	[ProtoMember(10)]
	public uint plat_id; // 0x58
	[DefaultValue("")]
	[ProtoMember(11)]
	public string client_version_code; // 0x60
	[ProtoMember(12)]
	public List<WorkshopMapVersionInfo> workshop_map_versions; // 0x68

	// Methods

	// RVA: 0x220C764 Offset: 0x220C764 VA: 0x220C764
	public void .ctor() { }
}
