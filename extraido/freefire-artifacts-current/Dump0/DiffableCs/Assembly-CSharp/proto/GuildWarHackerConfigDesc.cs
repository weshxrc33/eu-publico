// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GuildWarHackerConfigDesc // TypeDefIndex: 10335
{

	// Fields
	[ProtoMember(1)]
	public uint season_hacker_number; // 0x10
	[ProtoMember(2)]
	public uint guild_point_reduce; // 0x14
	[ProtoMember(3)]
	public bool guild_war_ban; // 0x18
	[ProtoMember(4)]
	public bool tournament_ban; // 0x19
	[ProtoMember(5)]
	public long punishment_duration; // 0x20

	// Methods

	// RVA: 0x3DC3230 Offset: 0x3DC3230 VA: 0x3DC3230
	public void .ctor() { }
}
