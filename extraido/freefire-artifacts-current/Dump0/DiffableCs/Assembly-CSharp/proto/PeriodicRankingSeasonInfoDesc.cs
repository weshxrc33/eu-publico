// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PeriodicRankingSeasonInfoDesc // TypeDefIndex: 10742
{

	// Fields
	[ProtoMember(1)]
	public uint game_mode; // 0x10
	[ProtoMember(2)]
	public uint id; // 0x14
	[ProtoMember(3)]
	public long open_time; // 0x18
	[ProtoMember(4)]
	public long end_time; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string season_name; // 0x28
	[ProtoMember(6)]
	public uint starting_ranking_point; // 0x30
	[DefaultValue("")]
	[ProtoMember(7)]
	public string map_id; // 0x38
	[ProtoMember(8)]
	public uint season_award_id; // 0x40
	[ProtoMember(9)]
	public uint season_award_rank; // 0x44
	[ProtoMember(10)]
	[DefaultValue("")]
	public string season_award_url; // 0x48
	[DefaultValue("")]
	[ProtoMember(11)]
	public string season_bg_url; // 0x50
	[ProtoMember(12)]
	public uint season_peak_award_id; // 0x58
	[ProtoMember(13)]
	public uint season_peak_award_rank; // 0x5C
	[ProtoMember(14)]
	public long pre_dict_time; // 0x60
	[DefaultValue("")]
	[ProtoMember(15)]
	public string new_season_tip; // 0x68
	[ProtoMember(16)]
	[DefaultValue("")]
	public string season_reward_bg_url; // 0x70
	[ProtoMember(17)]
	public uint award_sessions; // 0x78
	[ProtoMember(18, IsPacked = true)]
	public uint[] season_award_preview_rank; // 0x80
	[ProtoMember(19)]
	public uint map_limit_num; // 0x88
	[ProtoMember(20)]
	public bool if_new_inherit; // 0x8C
	[ProtoMember(21)]
	[DefaultValue("")]
	public string season_name_bg_url; // 0x90
	[ProtoMember(22)]
	[DefaultValue("")]
	public string season_label_gradient_top; // 0x98
	[ProtoMember(23)]
	[DefaultValue("")]
	public string season_label_gradient_bottom; // 0xA0
	[DefaultValue("")]
	[ProtoMember(24)]
	public string game_mode_entrance_icon; // 0xA8
	[DefaultValue("")]
	[ProtoMember(25)]
	public string game_mode_season_entrance_bg_url; // 0xB0

	// Properties
	public string BriefSeasonName { get; }
	public string DetailedSeasonName { get; }

	// Methods

	// RVA: 0x3FC0160 Offset: 0x3FC0160 VA: 0x3FC0160
	public void .ctor() { }

	// RVA: 0x3FC0264 Offset: 0x3FC0264 VA: 0x3FC0264
	public string get_BriefSeasonName() { }

	// RVA: 0x3FC02F4 Offset: 0x3FC02F4 VA: 0x3FC02F4
	public string get_DetailedSeasonName() { }

	// RVA: 0x3FC0424 Offset: 0x3FC0424 VA: 0x3FC0424
	public bool IsThemeTitleUsed() { }

	// RVA: 0x3FC0444 Offset: 0x3FC0444 VA: 0x3FC0444
	public string GetPreferredSeasonNameThanDetailed() { }

	// RVA: 0x3FC04C0 Offset: 0x3FC04C0 VA: 0x3FC04C0
	public string GetPreferredSeasonNameThanBrief() { }
}
