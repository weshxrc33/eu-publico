// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AwardDataTCP : IMessage // TypeDefIndex: 1560
{

	// Fields
	[ProtoMember(1)]
	public List<ItemTCP> items; // 0x10
	[ProtoMember(2)]
	public uint coins; // 0x18
	[ProtoMember(3)]
	public uint gems; // 0x1C

	// Methods

	// RVA: 0x21FFA04 Offset: 0x21FFA04 VA: 0x21FFA04
	public void .ctor() { }

	// RVA: 0x21FFA90 Offset: 0x21FFA90 VA: 0x21FFA90 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
