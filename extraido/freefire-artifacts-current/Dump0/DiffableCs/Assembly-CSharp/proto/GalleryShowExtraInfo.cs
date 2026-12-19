// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GalleryShowExtraInfo // TypeDefIndex: 7327
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string region; // 0x10
	[ProtoMember(2)]
	public uint level; // 0x18
	[ProtoMember(3)]
	public uint rank; // 0x1C
	[ProtoMember(4)]
	public uint max_level; // 0x20
	[ProtoMember(5)]
	public ulong friend_id; // 0x28
	[ProtoMember(6)]
	public uint item_id; // 0x30
	[ProtoMember(7)]
	public uint item_extra_id; // 0x34
	[ProtoMember(8)]
	public uint value; // 0x38
	[DefaultValue("")]
	[ProtoMember(9)]
	public string key; // 0x40
	[ProtoMember(10)]
	public long expire_time; // 0x48
	[ProtoMember(11)]
	public ulong leaderboard_id; // 0x50
	[ProtoMember(12)]
	public uint weapon_id; // 0x58
	[ProtoMember(13)]
	public uint title_cfg_id; // 0x5C
	[ProtoMember(14)]
	public ulong clan_id; // 0x60
	[ProtoMember(15)]
	public long create_time; // 0x68
	[ProtoMember(16)]
	public uint series_id; // 0x70
	[ProtoMember(17)]
	public uint num_id; // 0x74
	[DefaultValue("")]
	[ProtoMember(18)]
	public string clan_name; // 0x78
	[ProtoMember(19)]
	public uint clan_level; // 0x80
	[ProtoMember(20)]
	public uint clan_frame_id; // 0x84
	[ProtoMember(21)]
	public uint clan_badge_id; // 0x88
	[ProtoMember(22)]
	public bool clan_use_custom_badge; // 0x8C
	[ProtoMember(23)]
	[DefaultValue("")]
	public string clan_custom_badge; // 0x90
	[ProtoMember(24)]
	public uint clan_glory_num; // 0x98
	[ProtoMember(25)]
	public EFriend.SparkState spark_state; // 0x9C
	[ProtoMember(26)]
	public uint spark_level; // 0xA0
	[ProtoMember(27)]
	public uint spark_login_streak_days; // 0xA4
	[ProtoMember(28)]
	public uint spark_appearance_stage; // 0xA8
	[ProtoMember(29)]
	public OccupationSeasonInfo occupation; // 0xB0
	[DefaultValue("")]
	[ProtoMember(30)]
	public string country_code; // 0xB8
	[ProtoMember(31)]
	public uint year_obtained; // 0xC0

	// Methods

	// RVA: 0x3A90768 Offset: 0x3A90768 VA: 0x3A90768
	public void .ctor() { }
}
