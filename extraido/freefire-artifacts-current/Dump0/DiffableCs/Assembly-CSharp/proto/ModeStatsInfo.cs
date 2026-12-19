// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ModeStatsInfo : IMessage // TypeDefIndex: 6659
{

	// Fields
	[ProtoMember(1)]
	public uint game_mode; // 0x10
	[ProtoMember(2)]
	public uint score; // 0x14

	// Methods

	// RVA: 0x3A85098 Offset: 0x3A85098 VA: 0x3A85098
	public void .ctor() { }

	// RVA: 0x3A850A0 Offset: 0x3A850A0 VA: 0x3A850A0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
