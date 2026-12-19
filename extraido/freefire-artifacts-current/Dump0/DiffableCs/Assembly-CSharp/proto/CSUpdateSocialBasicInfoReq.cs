// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSUpdateSocialBasicInfoReq // TypeDefIndex: 8738
{

	// Fields
	[ProtoMember(1)]
	public ESocial.Gender gender; // 0x10
	[ProtoMember(2)]
	public ESocial.Language language; // 0x14
	[ProtoMember(3)]
	public ESocial.TimeOnline time_online; // 0x18
	[ProtoMember(4)]
	public ESocial.TimeActive time_active; // 0x1C
	[ProtoMember(5, IsPacked = true)]
	public List<ESocial.PlayerBattleTagID> battle_tag; // 0x20
	[ProtoMember(6, IsPacked = true)]
	public List<ESocial.SocialTag> social_tag; // 0x28
	[ProtoMember(7)]
	public ESocial.ModePrefer mode_prefer; // 0x30
	[ProtoMember(8)]
	[DefaultValue("")]
	public string signature; // 0x38
	[ProtoMember(9)]
	public ESocial.RankShow rank_show; // 0x40
	[ProtoMember(11, IsPacked = true)]
	public uint[] weapon_power_select_titles; // 0x48
	[ProtoMember(12, IsPacked = true)]
	public uint[] guild_war_select_titles; // 0x50
	[ProtoMember(13)]
	public ulong group_id; // 0x58
	[ProtoMember(14)]
	public ulong room_id; // 0x60
	[ProtoMember(15)]
	public List<AreaLeaderboardSelectTitle> area_leaderboard_select_titles; // 0x68
	[ProtoMember(16, IsPacked = true)]
	public uint[] cs_peak_select_titles; // 0x70

	// Methods

	// RVA: 0x3CA0BB4 Offset: 0x3CA0BB4 VA: 0x3CA0BB4
	public void .ctor() { }
}
