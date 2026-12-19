// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AreaLeaderboardSettingDesc : IMessage // TypeDefIndex: 10322
{

	// Fields
	[ProtoMember(1)]
	public long choose_area_time; // 0x10
	[ProtoMember(2)]
	public bool auto_choose_area; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] hide_leaderboard_type; // 0x20

	// Methods

	// RVA: 0x3DC20D8 Offset: 0x3DC20D8 VA: 0x3DC20D8
	public void .ctor() { }

	// RVA: 0x3DC20E0 Offset: 0x3DC20E0 VA: 0x3DC20E0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
