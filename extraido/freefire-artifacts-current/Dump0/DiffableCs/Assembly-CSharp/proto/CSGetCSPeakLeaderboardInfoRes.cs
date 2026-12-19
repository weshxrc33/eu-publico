// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCSPeakLeaderboardInfoRes // TypeDefIndex: 9701
{

	// Fields
	[ProtoMember(1)]
	public uint area_id; // 0x10
	[ProtoMember(2)]
	public long choose_area_time; // 0x18
	[ProtoMember(3)]
	public CSPeakAreaLeaderboardInfoWithTitle area_leaderboard_info; // 0x20
	[ProtoMember(4)]
	public List<CSPeakPlayerTitleInfo> region_titles; // 0x28
	[ProtoMember(5)]
	public bool is_first_title_receive; // 0x30
	[ProtoMember(6)]
	public bool is_season_title_receive; // 0x31
	[ProtoMember(7)]
	public bool change_area_after_season_end; // 0x32

	// Methods

	// RVA: 0x3DB1A08 Offset: 0x3DB1A08 VA: 0x3DB1A08
	public void .ctor() { }
}
