// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class InventoryItemExceedMaxNum : IMessage // TypeDefIndex: 7812
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint cnt; // 0x14

	// Methods

	// RVA: 0x3B99DA4 Offset: 0x3B99DA4 VA: 0x3B99DA4
	public void .ctor() { }

	// RVA: 0x3B99DAC Offset: 0x3B99DAC VA: 0x3B99DAC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
