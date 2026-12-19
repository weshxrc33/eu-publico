// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RandomSkinInfo : IMessage // TypeDefIndex: 7211
{

	// Fields
	[ProtoMember(1)]
	public EInventory.CollectionType collection_type; // 0x10
	[ProtoMember(2)]
	public uint unique_id; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] skin_ids; // 0x18

	// Methods

	// RVA: 0x3A8DF60 Offset: 0x3A8DF60 VA: 0x3A8DF60
	public void .ctor() { }

	// RVA: 0x3A8DF68 Offset: 0x3A8DF68 VA: 0x3A8DF68 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
