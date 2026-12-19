// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountPresence // TypeDefIndex: 6628
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string noti_region; // 0x18
	[ProtoMember(3)]
	public EPresence.AccountPresence presence; // 0x20
	[ProtoMember(4)]
	public long update_time; // 0x28
	[ProtoMember(5)]
	public long login_time; // 0x30
	[ProtoMember(6)]
	public ulong group_id; // 0x38
	[ProtoMember(7)]
	[DefaultValue("")]
	public string group_region; // 0x40
	[DefaultValue("")]
	[ProtoMember(8)]
	public string lock_region; // 0x48
	[ProtoMember(9)]
	public uint match_mode; // 0x50
	[ProtoMember(10)]
	public uint game_mode; // 0x54
	[ProtoMember(11)]
	public uint map_id; // 0x58
	[ProtoMember(13)]
	public uint group_member_cnt; // 0x5C
	[ProtoMember(14)]
	public uint group_mode; // 0x60
	[ProtoMember(15)]
	public EPresence.AccountSocialStatus social_status; // 0x64
	[ProtoMember(16)]
	[DefaultValue("")]
	public string workshop_code; // 0x68
	[DefaultValue("")]
	[ProtoMember(17)]
	public string workshop_name; // 0x70
	[ProtoMember(18)]
	public ulong room_id; // 0x78
	[ProtoMember(19)]
	public EPresence.SocialPresence social_presence; // 0x80
	[ProtoMember(20)]
	public SocialRecommendLabels social_recommend_labels; // 0x88
	[ProtoMember(21)]
	public uint room_type; // 0x90
	[ProtoMember(22)]
	public uint room_member_cnt; // 0x94
	[ProtoMember(23)]
	public uint room_max_member_cnt; // 0x98
	[ProtoMember(24)]
	public EPresence.AccountCraftLandEditStatus craft_land_edit_status; // 0x9C
	[ProtoMember(25)]
	public bool enable_halfway_join; // 0xA0
	[ProtoMember(26)]
	public bool disable_friend_spectate; // 0xA1

	// Methods

	// RVA: 0x398B7BC Offset: 0x398B7BC VA: 0x398B7BC
	public void .ctor() { }
}
