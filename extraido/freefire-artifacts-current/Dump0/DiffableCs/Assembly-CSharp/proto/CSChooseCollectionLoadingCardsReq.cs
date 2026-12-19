// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSChooseCollectionLoadingCardsReq // TypeDefIndex: 7771
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public CollectionLoadingCardItem loading_card; // 0x18
	[ProtoMember(3)]
	public ulong shard_key; // 0x20
	[ProtoMember(4)]
	public uint game_mode; // 0x28

	// Methods

	// RVA: 0x3A9AEE4 Offset: 0x3A9AEE4 VA: 0x3A9AEE4
	public void .ctor() { }
}
