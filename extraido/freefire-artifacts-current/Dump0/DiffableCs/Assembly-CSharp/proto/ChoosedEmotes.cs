// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ChoosedEmotes : IMessage // TypeDefIndex: 6820
{

	// Fields
	[ProtoMember(1)]
	public List<ChoosedEmote> emotes; // 0x10

	// Methods

	// RVA: 0x3A879D8 Offset: 0x3A879D8 VA: 0x3A879D8
	public void .ctor() { }

	// RVA: 0x3A87A64 Offset: 0x3A87A64 VA: 0x3A87A64 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
