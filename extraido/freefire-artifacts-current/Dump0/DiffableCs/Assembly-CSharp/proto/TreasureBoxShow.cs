// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TreasureBoxShow : IMessage // TypeDefIndex: 7875
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public List<TreasureBoxShowData> treasure_boxes; // 0x18

	// Methods

	// RVA: 0x3B9D908 Offset: 0x3B9D908 VA: 0x3B9D908
	public void .ctor() { }

	// RVA: 0x3B9D994 Offset: 0x3B9D994 VA: 0x3B9D994 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
