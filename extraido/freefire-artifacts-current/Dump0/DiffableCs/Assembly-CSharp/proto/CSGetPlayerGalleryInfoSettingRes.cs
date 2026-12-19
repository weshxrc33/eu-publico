// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetPlayerGalleryInfoSettingRes // TypeDefIndex: 7538
{

	// Fields
	[ProtoMember(1)]
	public uint version; // 0x10
	[ProtoMember(2)]
	public List<GalleryShowInfo> left_info_items; // 0x18
	[ProtoMember(3)]
	public List<GalleryShowInfo> right_info_items; // 0x20
	[ProtoMember(4)]
	public List<BasicEPInfo> bp_list; // 0x28
	[ProtoMember(5)]
	public CSPlayerRankingSeasonStatsRes br_ranking_stats; // 0x30
	[ProtoMember(6)]
	public CSPlayerCSRankingSeasonStatsRes cs_ranking_stats; // 0x38
	[ProtoMember(9)]
	public CSGetAccountWeaponExpInfoRes weapon_exp; // 0x40
	[ProtoMember(10)]
	public List<AchievementEntryInfo> ach_entries_info; // 0x48
	[ProtoMember(11)]
	public PlayerCSPeakSeasonStats cs_peak_stats; // 0x50
	[ProtoMember(12)]
	public GallerySocialMediaInfo social_media_info; // 0x58

	// Methods

	// RVA: 0x3A943B4 Offset: 0x3A943B4 VA: 0x3A943B4
	public void .ctor() { }
}
