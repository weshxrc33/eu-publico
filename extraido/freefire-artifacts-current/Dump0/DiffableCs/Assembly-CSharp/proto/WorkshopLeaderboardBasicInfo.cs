// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopLeaderboardBasicInfo // TypeDefIndex: 7103
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string leaderboard_name; // 0x10
	[ProtoMember(2)]
	public long create_time; // 0x18
	[ProtoMember(3)]
	public EWorkshop.LeaderboardOrderType order_type; // 0x20
	[ProtoMember(4)]
	public uint count; // 0x24
	[ProtoMember(5)]
	public long min_score; // 0x28
	[ProtoMember(6)]
	public long clear_start_time; // 0x30
	[ProtoMember(7)]
	public uint clear_interval_hours; // 0x38
	[ProtoMember(8)]
	public long last_clear_time; // 0x40
	[ProtoMember(9)]
	public List<DataStorageLeaderboardAwardInfo> award_infos; // 0x48
	[ProtoMember(10)]
	public List<WorkshopRelativeSheetHeader> relative_sheet_header; // 0x50
	[ProtoMember(11)]
	public List<WorkshopLeaderboardHeader> leaderboard_header; // 0x58
	[ProtoMember(12)]
	public bool is_account_id; // 0x60
	[ProtoMember(13)]
	[DefaultValue("")]
	public string relative_sheet_name; // 0x68
	[ProtoMember(14)]
	public List<WorkshopLeaderboardLocalizationNames> leaderboard_localization_names; // 0x70
	[ProtoMember(15)]
	public uint clear_interval_unit; // 0x78
	[ProtoMember(16)]
	public bool disable_auto_clear; // 0x7C
	[ProtoMember(17)]
	public int timezone_offset; // 0x80
	[ProtoMember(18)]
	public bool timezone_set_by_player; // 0x84
	[ProtoMember(19)]
	[ProtoMap]
	public Dictionary<string, WorkshopLeaderboardRegionSettings> region_setting; // 0x88

	// Methods

	// RVA: 0x3A8C654 Offset: 0x3A8C654 VA: 0x3A8C654
	public void .ctor() { }
}
