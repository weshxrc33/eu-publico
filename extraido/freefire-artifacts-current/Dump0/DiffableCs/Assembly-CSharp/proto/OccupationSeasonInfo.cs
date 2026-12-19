// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class OccupationSeasonInfo : IMessage // TypeDefIndex: 7295
{

	// Fields
	[ProtoMember(1)]
	public uint season_id; // 0x10
	[ProtoMember(2)]
	public uint game_mode; // 0x14
	[ProtoMember(3)]
	public OccupationInfo info; // 0x18
	[ProtoMember(4)]
	public uint match_mode; // 0x20
	[ProtoMember(5)]
	public uint extend_val; // 0x24

	// Methods

	// RVA: 0x3A8FD48 Offset: 0x3A8FD48 VA: 0x3A8FD48
	public void .ctor() { }

	// RVA: 0x3A8FD50 Offset: 0x3A8FD50 VA: 0x3A8FD50 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
