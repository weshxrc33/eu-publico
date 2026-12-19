// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SocialBasicInfo : IMessage // TypeDefIndex: 7003
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public ESocial.Gender gender; // 0x18
	[ProtoMember(3)]
	public ESocial.Language language; // 0x1C
	[ProtoMember(4)]
	public ESocial.TimeOnline time_online; // 0x20
	[ProtoMember(5)]
	public ESocial.TimeActive time_active; // 0x24
	[ProtoMember(6, IsPacked = true)]
	public List<ESocial.PlayerBattleTagID> battle_tag; // 0x28
	[ProtoMember(7, IsPacked = true)]
	public List<ESocial.SocialTag> social_tag; // 0x30
	[ProtoMember(8)]
	public ESocial.ModePrefer mode_prefer; // 0x38
	[ProtoMember(9)]
	[DefaultValue("")]
	public string signature; // 0x40
	[ProtoMember(10)]
	public ESocial.RankShow rank_show; // 0x48
	[ProtoMember(11, IsPacked = true)]
	public uint[] battle_tag_count; // 0x50
	[ProtoMember(13)]
	public long signature_ban_expire_time; // 0x58
	[ProtoMember(14)]
	public LeaderboardTitleInfo leaderboard_titles; // 0x60
	[ProtoMember(15)]
	[DefaultValue("")]
	public string photo_wall_url; // 0x68

	// Methods

	// RVA: 0x3A8A7CC Offset: 0x3A8A7CC VA: 0x3A8A7CC
	public void .ctor() { }

	// RVA: 0x3A8A8E8 Offset: 0x3A8A8E8 VA: 0x3A8A8E8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
