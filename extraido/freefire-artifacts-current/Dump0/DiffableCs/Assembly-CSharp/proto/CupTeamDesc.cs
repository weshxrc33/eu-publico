// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CupTeamDesc : IMessage // TypeDefIndex: 10649
{

	// Fields
	[ProtoMember(1)]
	public uint limit_num; // 0x10
	[ProtoMember(2)]
	public uint clean_time; // 0x14
	[ProtoMember(3)]
	public uint player_apply_num; // 0x18
	[ProtoMember(4)]
	public uint team_invite_num; // 0x1C
	[ProtoMember(5)]
	public uint team_join_cd; // 0x20
	[ProtoMember(6)]
	public uint team_exit_cd; // 0x24

	// Methods

	// RVA: 0x3FBC090 Offset: 0x3FBC090 VA: 0x3FBC090
	public void .ctor() { }

	// RVA: 0x3FBC098 Offset: 0x3FBC098 VA: 0x3FBC098 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
