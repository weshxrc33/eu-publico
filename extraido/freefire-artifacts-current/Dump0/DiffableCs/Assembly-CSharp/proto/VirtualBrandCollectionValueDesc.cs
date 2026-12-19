// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VirtualBrandCollectionValueDesc : IMessage // TypeDefIndex: 10253
{

	// Fields
	[ProtoMember(1)]
	public uint vb_set_id; // 0x10
	[ProtoMember(2)]
	public uint item_id; // 0x14
	[ProtoMember(3)]
	public uint collection_value; // 0x18

	// Methods

	// RVA: 0x3DBDB78 Offset: 0x3DBDB78 VA: 0x3DBDB78
	public void .ctor() { }

	// RVA: 0x3DBDB80 Offset: 0x3DBDB80 VA: 0x3DBDB80 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
