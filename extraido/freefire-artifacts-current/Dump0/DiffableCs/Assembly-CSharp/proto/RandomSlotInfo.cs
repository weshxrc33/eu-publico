// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RandomSlotInfo : IMessage // TypeDefIndex: 7210
{

	// Fields
	[ProtoMember(1)]
	public uint slot; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] skin_ids; // 0x18
	[ProtoMember(3)]
	public EInventory.SlotChooseType choose_type; // 0x20

	// Methods

	// RVA: 0x3A8DE4C Offset: 0x3A8DE4C VA: 0x3A8DE4C
	public void .ctor() { }

	// RVA: 0x3A8DE54 Offset: 0x3A8DE54 VA: 0x3A8DE54 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
