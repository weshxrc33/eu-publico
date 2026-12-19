// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ReceiveGuildWarTitleReq // TypeDefIndex: 1677
{

	// Fields
	[ProtoMember(1)]
	public ulong clan_id; // 0x10
	[ProtoMember(2)]
	public List<GuildWarPlayerTitleInfo> guild_war_title_info; // 0x18
	[ProtoMember(3)]
	public List<GuildTitleLeaderboardInfo> leaderboard_info; // 0x20

	// Methods

	// RVA: 0x22018D4 Offset: 0x22018D4 VA: 0x22018D4
	public void .ctor() { }
}
