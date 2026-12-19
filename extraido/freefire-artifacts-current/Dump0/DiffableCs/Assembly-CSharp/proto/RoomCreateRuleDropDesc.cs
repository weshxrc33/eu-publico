// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RoomCreateRuleDropDesc // TypeDefIndex: 10297
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string suffix; // 0x18
	[ProtoMember(3)]
	public uint room_type; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string loc_key; // 0x28
	[ProtoMember(6)]
	public ERoom.DropPresetState unlimited_ammo_switch; // 0x30
	[ProtoMember(8)]
	public ERoom.DropPresetState air_drop_switch; // 0x34
	[ProtoMember(10)]
	public ERoom.DropPresetState loadout_switch; // 0x38
	[ProtoMember(11)]
	public ERoom.DropPresetState car_drop_switch; // 0x3C
	[ProtoMember(12)]
	public uint drop_type; // 0x40
	[ProtoMember(13)]
	public ERoom.DropPresetState air_ship_switch; // 0x44
	[ProtoMember(14)]
	public ERoom.DropPresetState ban_gun_skin_attr; // 0x48
	[ProtoMember(15)]
	public ERoom.DropPresetState hide_enemy_fashion; // 0x4C
	[ProtoMember(16)]
	public ERoom.DropPresetState friendly_fire; // 0x50
	[ProtoMember(17)]
	public ERoom.DropPresetState hide_hud; // 0x54
	[ProtoMember(18)]
	public uint revival; // 0x58
	[DefaultValue("")]
	[ProtoMember(19)]
	public string describe_key; // 0x60
	[ProtoMember(20)]
	public ERoom.DropPresetState save_zone_speed; // 0x68
	[ProtoMember(21)]
	public ERoom.DropPresetState save_zone_damage; // 0x6C
	[ProtoMember(22)]
	public ERoom.DropPresetState auto_revival; // 0x70
	[DefaultValue("")]
	[ProtoMember(23)]
	public string cdn_link; // 0x78
	[ProtoMember(24)]
	public ERoom.DropPresetState head_shot_only; // 0x80
	[ProtoMember(25)]
	public ERoom.DropPresetState br_weapon_box; // 0x84
	[ProtoMember(26)]
	public ERoom.DropPresetState unlimited_throwables_switch; // 0x88
	[ProtoMember(27, IsPacked = true)]
	public uint[] game_modes; // 0x90
	[ProtoMember(28)]
	public ERoom.DropPresetState item_generator; // 0x98
	[ProtoMember(29)]
	public ERoom.DropPresetState br_move_safe_zone; // 0x9C
	[ProtoMember(30)]
	public ERoom.DropPresetState game_affix; // 0xA0
	[ProtoMember(31)]
	public ERoom.DropPresetState skill_bp; // 0xA4
	[ProtoMember(32)]
	public ERoom.DropPresetState skill_switch; // 0xA8
	[DefaultValue("")]
	[ProtoMember(33)]
	public string default_cs_round; // 0xB0
	[ProtoMember(34)]
	[DefaultValue("")]
	public string default_cs_init_eco; // 0xB8
	[ProtoMember(35)]
	[DefaultValue("")]
	public string default_airdrop_type; // 0xC0
	[DefaultValue("")]
	[ProtoMember(36)]
	public string tag_key; // 0xC8
	[DefaultValue("")]
	[ProtoMember(37)]
	public string color; // 0xD0
	[DefaultValue("")]
	[ProtoMember(38)]
	public string preset_image; // 0xD8
	[ProtoMember(39)]
	public bool is_hot; // 0xE0
	[ProtoMember(40, IsPacked = true)]
	public uint[] skill_limited; // 0xE8
	[ProtoMember(41)]
	public ERoom.DropPresetState solo_active_skill; // 0xF0

	// Methods

	// RVA: 0x3DC1214 Offset: 0x3DC1214 VA: 0x3DC1214
	public void .ctor() { }
}
