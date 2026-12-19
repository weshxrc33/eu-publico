// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TournamentInfo // TypeDefIndex: 6724
{

	// Fields
	[ProtoMember(1)]
	public uint last_round_tournament_point; // 0x10
	[ProtoMember(2)]
	public uint current_round_tournament_point; // 0x14
	[ProtoMember(3)]
	public uint total_tournament_point; // 0x18
	[ProtoMember(4)]
	public bool is_qualified; // 0x1C
	[ProtoMember(5)]
	public List<GuildWarLeaderboardInfo> leaderboard_info; // 0x20

	// Methods

	// RVA: 0x3A86188 Offset: 0x3A86188 VA: 0x3A86188
	public void .ctor() { }
}
