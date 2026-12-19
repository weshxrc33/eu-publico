// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CollectionLoadingCardItem // TypeDefIndex: 7322
{

	// Fields
	[ProtoMember(1)]
	public uint pre_loading_card_id; // 0x10
	[ProtoMember(2)]
	public uint cur_loading_card_id; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] random_card_ids; // 0x18

	// Methods

	// RVA: 0x3A906BC Offset: 0x3A906BC VA: 0x3A906BC
	public void .ctor() { }
}
