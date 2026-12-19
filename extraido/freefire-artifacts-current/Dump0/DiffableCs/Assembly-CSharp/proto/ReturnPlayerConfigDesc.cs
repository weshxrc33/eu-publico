// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ReturnPlayerConfigDesc : IMessage // TypeDefIndex: 10473
{

	// Fields
	[ProtoMember(1)]
	public long return_player_time_secs; // 0x10
	[ProtoMember(2)]
	public long return_playerKeep_time_secs; // 0x18

	// Methods

	// RVA: 0x3EC7040 Offset: 0x3EC7040 VA: 0x3EC7040
	public void .ctor() { }

	// RVA: 0x3EC7048 Offset: 0x3EC7048 VA: 0x3EC7048 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
