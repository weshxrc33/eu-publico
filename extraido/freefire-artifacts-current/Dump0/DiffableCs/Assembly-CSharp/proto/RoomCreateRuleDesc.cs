// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RoomCreateRuleDesc // TypeDefIndex: 10296
{

	// Fields
	[ProtoMember(1)]
	public uint map_id; // 0x10
	[ProtoMember(2)]
	public uint game_mode; // 0x14
	[ProtoMember(3)]
	public uint group_mode; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] members; // 0x20
	[ProtoMember(5, IsPacked = true)]
	public uint[] spectators; // 0x28
	[ProtoMember(6)]
	public uint room_type; // 0x30
	[ProtoMember(7)]
	public uint min_member_cnt; // 0x34
	[ProtoMember(8)]
	public bool enable_voice_chat; // 0x38
	[ProtoMember(9, IsPacked = true)]
	public uint[] enter_level_limit; // 0x40
	[ProtoMember(10)]
	public bool enable_room_afk; // 0x48
	[ProtoMember(11)]
	public bool enable_score_board; // 0x49
	[ProtoMember(12)]
	public bool enable_in_game_voice; // 0x4A
	[ProtoMember(13)]
	public uint id; // 0x4C
	[ProtoMember(14)]
	public uint show_win; // 0x50

	// Methods

	// RVA: 0x3DC120C Offset: 0x3DC120C VA: 0x3DC120C
	public void .ctor() { }
}
