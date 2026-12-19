// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GuildWarLeaderboardTitleDesc // TypeDefIndex: 10337
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint leaderboard_type; // 0x14
	[ProtoMember(3)]
	public uint title_type; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string name; // 0x20

	// Methods

	// RVA: 0x3DC3240 Offset: 0x3DC3240 VA: 0x3DC3240
	public void .ctor() { }
}
