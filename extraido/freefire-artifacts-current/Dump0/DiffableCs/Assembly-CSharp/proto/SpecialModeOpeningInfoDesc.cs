// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SpecialModeOpeningInfoDesc // TypeDefIndex: 10860
{

	// Fields
	[ProtoMember(1)]
	public uint special_mode_event_id; // 0x10
	[ProtoMember(2)]
	public uint match_mode; // 0x14
	[ProtoMember(3)]
	public uint game_mode; // 0x18
	[ProtoMember(4)]
	public bool is_open; // 0x1C
	[ProtoMember(5)]
	public long start_time; // 0x20
	[ProtoMember(6)]
	public long end_time; // 0x28
	[ProtoMember(7)]
	public uint special_mode_config_id; // 0x30
	[DefaultValue("")]
	[ProtoMember(8)]
	public string title_key; // 0x38
	[ProtoMember(9)]
	[DefaultValue("")]
	public string cdn_link; // 0x40
	[ProtoMember(10)]
	[DefaultValue("")]
	public string icon_res; // 0x48
	[ProtoMember(11)]
	public uint protect_times; // 0x50
	[ProtoMember(12)]
	public uint rank_limit; // 0x54
	[ProtoMember(13)]
	public uint default_state; // 0x58
	[ProtoMember(14)]
	public long normal_match_time; // 0x60
	[ProtoMember(15)]
	public long hacker_match_time; // 0x68
	[ProtoMember(16)]
	public long emulator_match_time; // 0x70
	[ProtoMember(17)]
	public uint rank_sort_id_limit; // 0x78
	[ProtoMember(19)]
	public bool display_no_interact; // 0x7C
	[ProtoMember(20)]
	public bool is_bot_open; // 0x7D
	[ProtoMember(21)]
	public uint event_open_id; // 0x80
	[DefaultValue("")]
	[ProtoMember(22)]
	public string affixes_description_key; // 0x88
	[ProtoMember(23, IsPacked = true)]
	public uint[] lobby_display_affixes; // 0x90
	private uint[] m_FilteredLobbyDisplayAffixes; // 0x98

	// Methods

	// RVA: 0x40A8534 Offset: 0x40A8534 VA: 0x40A8534
	public void .ctor() { }

	// RVA: 0x40A85C8 Offset: 0x40A85C8 VA: 0x40A85C8
	public uint[] GetLobbyDisplayAffixes() { }
}
