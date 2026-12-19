// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetDigitaluniverseSettingsBRes // TypeDefIndex: 9105
{

	// Fields
	[ProtoMember(1)]
	public DigitaluniverseBSettingDesc main_setting; // 0x10
	[ProtoMember(2)]
	public List<DigitaluniverseBCharMissionDesc> charactergate_missions; // 0x18
	[ProtoMember(3)]
	public List<DigitaluniverseBCharStoryDesc> charactergate_storys; // 0x20
	[ProtoMember(4)]
	public List<DigitaluniverseBMissionRewardDesc> mission_awards; // 0x28
	[ProtoMember(5)]
	public List<DigitaluniverseBMapMissionDesc> mapgate_missions; // 0x30
	[ProtoMember(6)]
	public List<DigitaluniverseBStoreRecommendDesc> store_recommends; // 0x38
	[ProtoMember(7)]
	public List<DigitaluniverseBSpecialEntranceDesc> special_entrances; // 0x40
	[ProtoMember(8)]
	public List<DigitaluniverseBCoreRulesDesc> core_rules; // 0x48
	[ProtoMember(9)]
	public List<DigitaluniverseBThreeDesc> three_descs; // 0x50
	[ProtoMember(10)]
	public List<DigitaluniverseBPostcardDesc> postcards; // 0x58
	[ProtoMember(11)]
	public List<DigitaluniverseBStarCraftValueDesc> star_craft_value_descs; // 0x60
	[ProtoMember(12)]
	public DigitaluniverseBStarCraftConfigDesc star_craft_config_desc; // 0x68
	[ProtoMember(13)]
	public List<DigitaluniverseBStarCraftCdFreshDesc> star_craft_cd_fresh_descs; // 0x70
	[ProtoMember(14)]
	public List<DigitaluniverseBStarCraftTargetDesc> star_craft_target_descs; // 0x78

	// Methods

	// RVA: 0x3CABF48 Offset: 0x3CABF48 VA: 0x3CABF48
	public void .ctor() { }
}
