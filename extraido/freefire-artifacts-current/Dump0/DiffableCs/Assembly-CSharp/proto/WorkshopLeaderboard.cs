// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopLeaderboard // TypeDefIndex: 7106
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string leaderboard_name; // 0x10
	[ProtoMember(2)]
	public EWorkshop.LeaderboardOrderType order_type; // 0x18
	[ProtoMember(3)]
	public List<WorkshopLeaderboardContent> contents; // 0x20
	[ProtoMember(4)]
	public uint first_order_index; // 0x28
	[ProtoMember(5)]
	public uint last_order_index; // 0x2C
	[ProtoMember(6)]
	public long clear_start_time; // 0x30
	[ProtoMember(7)]
	public uint clear_interval_hours; // 0x38
	[ProtoMember(8)]
	public List<DataStorageLeaderboardAwardInfo> award_infos; // 0x40
	[DefaultValue("")]
	[ProtoMember(9)]
	public string relative_sheet_name; // 0x48
	[ProtoMember(10)]
	public List<WorkshopRelativeSheetHeader> relative_sheet_header; // 0x50
	[ProtoMember(11)]
	public List<WorkshopLeaderboardHeader> leaderboard_header; // 0x58
	[ProtoMember(12)]
	public bool is_account_id; // 0x60
	[ProtoMember(13)]
	public List<WorkshopLeaderboardLocalizationNames> leaderboard_localization_names; // 0x68
	[ProtoMember(14)]
	public uint clear_interval_unit; // 0x70
	[ProtoMember(15)]
	public bool disable_auto_clear; // 0x74
	[ProtoMember(16)]
	public int timezone_offset; // 0x78
	[ProtoMember(17)]
	public bool timezone_set_by_player; // 0x7C

	// Methods

	// RVA: 0x3A8C8F0 Offset: 0x3A8C8F0 VA: 0x3A8C8F0
	public void .ctor() { }
}
