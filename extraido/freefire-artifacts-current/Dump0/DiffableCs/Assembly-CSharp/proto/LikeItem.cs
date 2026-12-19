// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LikeItem : IMessage // TypeDefIndex: 7217
{

	// Fields
	[ProtoMember(1)]
	public EInventory.LikeItemType like_item_type; // 0x10
	[ProtoMember(2)]
	public uint cnt; // 0x14

	// Methods

	// RVA: 0x3A8E110 Offset: 0x3A8E110 VA: 0x3A8E110
	public void .ctor() { }

	// RVA: 0x3A8E118 Offset: 0x3A8E118 VA: 0x3A8E118 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
