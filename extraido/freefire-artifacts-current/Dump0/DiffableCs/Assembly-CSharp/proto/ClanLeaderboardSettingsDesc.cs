// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClanLeaderboardSettingsDesc : IMessage // TypeDefIndex: 10330
{

	// Fields
	[ProtoMember(1)]
	public long choose_area_time; // 0x10
	[ProtoMember(2)]
	public bool auto_choose_area; // 0x18
	[ProtoMember(3)]
	public bool active_leaderboard_is_open; // 0x19
	[ProtoMember(4)]
	public long active_leaderboard_open_time; // 0x20

	// Methods

	// RVA: 0x3DC2C2C Offset: 0x3DC2C2C VA: 0x3DC2C2C
	public void .ctor() { }

	// RVA: 0x3DC2C34 Offset: 0x3DC2C34 VA: 0x3DC2C34 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
