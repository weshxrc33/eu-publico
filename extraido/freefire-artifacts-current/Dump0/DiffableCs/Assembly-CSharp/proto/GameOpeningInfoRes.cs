// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GameOpeningInfoRes // TypeDefIndex: 10289
{

	// Fields
	[ProtoMember(1)]
	public GameOpeningInfoDescList opening_info_list; // 0x10
	[ProtoMember(2)]
	public long timezone_offset_secs; // 0x18
	[ProtoMember(3)]
	public GameModeNameList game_mode_name_list; // 0x20
	[ProtoMember(4)]
	public ModeLevelLimitDescList mode_level_limit_list; // 0x28
	[ProtoMember(5)]
	public RankingLevelLimitDescList ranking_level_limit_list; // 0x30
	[ProtoMember(6)]
	public GameModeIntegrateDescList game_mode_integrate_list; // 0x38
	[ProtoMember(7)]
	public List<SpecialModeOpeningInfoDesc> special_mode_opening_list; // 0x40
	[ProtoMember(9)]
	public List<SpectateModeDesc> spectate_mode_list; // 0x48
	[ProtoMember(10)]
	public List<MMCertainMapDesc> mm_certain_map_list; // 0x50
	[ProtoMember(11)]
	public List<GameplayAffixEventStyleDesc> gameplay_affix_event_style_list; // 0x58
	[ProtoMember(12)]
	public List<LevelVisualStyleSettingDesc> level_visual_style_list; // 0x60

	// Methods

	// RVA: 0x3DC0F50 Offset: 0x3DC0F50 VA: 0x3DC0F50
	public void .ctor() { }
}
