// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class MatchmakingPlayer // TypeDefIndex: 1980
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public ulong conn_id; // 0x18
	[ProtoMember(3)]
	public ulong group_id; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string noti_region; // 0x28
	[ProtoMember(5)]
	public AccountMatchInfo basic_info; // 0x30
	[ProtoMember(6)]
	public bool is_hacker; // 0x38
	[ProtoMember(7)]
	public uint using_version; // 0x3C
	[ProtoMember(8)]
	[DefaultValue("")]
	public string ip_region; // 0x40
	[ProtoMember(9)]
	public uint emulator_score; // 0x48
	[ProtoMember(10)]
	public uint hacker_cdt_id; // 0x4C
	[ProtoMember(11)]
	public List<AccountIDCPingInfo> ping_list; // 0x50
	[DefaultValue("")]
	[ProtoMember(12)]
	public string pre_group_idc; // 0x58
	[ProtoMember(13)]
	public uint plat_id; // 0x60
	[ProtoMember(14)]
	public List<AccountIDCPingInfo> proxy_ping_list; // 0x68
	[ProtoMember(15)]
	public List<AccountIDCPingInfo> voice_ping_list; // 0x70
	[ProtoMember(16)]
	public List<AccountIDCPingInfo> pre_group_ping_list; // 0x78
	[DefaultValue("")]
	[ProtoMember(17)]
	public string gp_player_id; // 0x80
	[ProtoMember(18)]
	[DefaultValue("")]
	public string ugc_social_url; // 0x88
	[ProtoMember(19)]
	[DefaultValue("")]
	public string client_version_code; // 0x90

	// Methods

	// RVA: 0x220AC00 Offset: 0x220AC00 VA: 0x220AC00
	public void .ctor() { }
}
