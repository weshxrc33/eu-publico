// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GamePatternAffix : IMessage // TypeDefIndex: 10891
{

	// Fields
	[ProtoMember(1)]
	public uint game_pattern; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] affixes; // 0x18

	// Methods

	// RVA: 0x40A9E28 Offset: 0x40A9E28 VA: 0x40A9E28
	public void .ctor() { }

	// RVA: 0x40A9E30 Offset: 0x40A9E30 VA: 0x40A9E30 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
