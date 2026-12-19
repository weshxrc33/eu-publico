// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GuildWarLeaderboardInfo // TypeDefIndex: 6725
{

	// Fields
	[ProtoMember(1)]
	public uint leaderboard_id; // 0x10
	[ProtoMember(2)]
	public uint rank; // 0x14
	[ProtoMember(3)]
	public uint score; // 0x18
	[ProtoMember(4)]
	public ELeaderboard.LeaderboardMainType leaderboard_main_type; // 0x1C

	// Methods

	// RVA: 0x3A86214 Offset: 0x3A86214 VA: 0x3A86214
	public void .ctor() { }
}
