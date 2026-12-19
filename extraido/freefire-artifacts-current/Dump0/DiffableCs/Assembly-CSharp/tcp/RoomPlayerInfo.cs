// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomPlayerInfo // TypeDefIndex: 2136
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public ulong account_id; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string nickname; // 0x20
	[ProtoMember(4)]
	public uint emulator_score; // 0x28
	[ProtoMember(5)]
	public uint head_pic; // 0x2C
	[ProtoMember(6)]
	public bool ready; // 0x30
	[ProtoMember(7)]
	public uint banner_id; // 0x34
	[ProtoMember(8)]
	public uint role; // 0x38
	[ProtoMember(9, IsPacked = true)]
	public uint[] available_maps; // 0x40
	[ProtoMember(10)]
	public uint pin_id; // 0x48
	[ProtoMember(11)]
	public uint using_version; // 0x4C
	[ProtoMember(12)]
	public uint rank; // 0x50
	[ProtoMember(13)]
	public uint ranking_points; // 0x54
	[ProtoMember(14)]
	public uint cs_rank; // 0x58
	[ProtoMember(15)]
	public uint cs_ranking_points; // 0x5C
	[ProtoMember(16)]
	public ulong voice_id; // 0x60
	[ProtoMember(17)]
	public uint peak_rank_pos; // 0x68
	[ProtoMember(18)]
	public uint cs_peak_rank_pos; // 0x6C
	[ProtoMember(19)]
	public ERoom.PlayerPatchOptionalResStatus patch_optional_res_status; // 0x70
	[ProtoMember(20)]
	public bool is_matchmaking; // 0x74
	[ProtoMember(21)]
	public bool is_offline; // 0x75
	[ProtoMember(22)]
	public ExternalIconInfo external_icon_info; // 0x78
	[ProtoMember(23)]
	public AccountMatchVeteranData veteran_data; // 0x80
	[ProtoMember(24)]
	[DefaultValue("")]
	public string lock_region; // 0x88
	[ProtoMember(25, IsPacked = true)]
	public uint[] skills; // 0x90
	[ProtoMember(26, IsPacked = true)]
	public uint[] pet_skills; // 0x98
	[ProtoMember(27, IsPacked = true)]
	public uint[] loadouts; // 0xA0
	[ProtoMember(28)]
	public uint loadout_v2; // 0xA8
	[ProtoMember(29)]
	public BadgeInfo badge_info; // 0xB0
	[ProtoMember(31)]
	public PrimePrivilegeDetail prime_privilege_detail; // 0xB8
	[ProtoMember(32)]
	public List<MapVersionInfo> map_versions; // 0xC0
	[ProtoMember(35)]
	public uint cs_peak_points; // 0xC8
	[ProtoMember(36)]
	public bool display_cs_peak_point; // 0xCC
	[ProtoMember(37)]
	public uint avatar_frame; // 0xD0
	[ProtoMember(38)]
	public AntiAddictionAgeAuthInfo br_auth_info; // 0xD8
	[ProtoMember(39)]
	public GuardianTextChatSetting text_chat_setting; // 0xE0
	[ProtoMember(40)]
	public GuardianVoiceChatSetting voice_chat_setting; // 0xE8
	[ProtoMember(41, IsPacked = true)]
	public uint[] available_active_skills; // 0xF0
	[ProtoMember(42)]
	public uint pet_id; // 0xF8
	[ProtoMember(44)]
	public AntiAddictionAgeAuthInfo tr_auth_info; // 0x100
	[ProtoMember(45)]
	public bool from_workshop_friendgame_join; // 0x108

	// Methods

	// RVA: 0x220D094 Offset: 0x220D094 VA: 0x220D094
	public void .ctor() { }
}
