// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomSpectateIngamePlayerReq // TypeDefIndex: 2165
{

	// Fields
	[ProtoMember(1)]
	public ulong spectate_account_id; // 0x10
	[ProtoMember(2)]
	public List<AccountIDCPingInfo> ping_list; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] available_maps; // 0x20
	[ProtoMember(4)]
	public uint system_platform; // 0x28
	[ProtoMember(5)]
	public MatchClientInfo client_info; // 0x30
	[ProtoMember(6)]
	public ulong room_id; // 0x38
	[ProtoMember(7)]
	[DefaultValue("")]
	public string language; // 0x40
	[ProtoMember(8)]
	public List<AccountIDCPingInfo> proxy_ping_list; // 0x48
	[ProtoMember(9)]
	public List<MapVersionInfo> map_versions; // 0x50

	// Methods

	// RVA: 0x220D648 Offset: 0x220D648 VA: 0x220D648
	public void .ctor() { }
}
