// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetAllAchievementDescRes // TypeDefIndex: 9067
{

	// Fields
	[ProtoMember(1)]
	public List<AchievementEntryDesc> ach_entries_desc; // 0x10
	[ProtoMember(2)]
	public List<AchievementConfigDesc> total_ach_level_config; // 0x18
	[ProtoMember(3)]
	public List<AchievementConfigDesc> battle_ach_level_config; // 0x20
	[ProtoMember(4)]
	public List<AchievementConfigDesc> career_ach_level_config; // 0x28
	[ProtoMember(5)]
	public List<AchievementConfigDesc> collection_ach_level_config; // 0x30
	[ProtoMember(6)]
	public List<AchievementSeasonYearDesc> season_year_config; // 0x38
	[ProtoMember(7)]
	public List<AchievementSpecialPageDesc> special_page_config; // 0x40

	// Methods

	// RVA: 0x3CAB210 Offset: 0x3CAB210 VA: 0x3CAB210
	public void .ctor() { }
}
