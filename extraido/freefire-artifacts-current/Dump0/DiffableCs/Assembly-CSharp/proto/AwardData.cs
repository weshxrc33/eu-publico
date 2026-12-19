// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AwardData : IMessage // TypeDefIndex: 6613
{

	// Fields
	[ProtoMember(1)]
	public List<Item> items; // 0x10
	[ProtoMember(2)]
	public uint coins; // 0x18
	[ProtoMember(3)]
	public uint gems; // 0x1C
	[ProtoMember(4)]
	public uint exps; // 0x20
	[ProtoMember(5)]
	public uint activeness; // 0x24
	[ProtoMember(6)]
	public uint accelerators; // 0x28
	[ProtoMember(8)]
	public List<LikeItem> like_items; // 0x30
	[ProtoMember(9)]
	public uint active_points; // 0x38
	[ProtoMember(10)]
	public List<HippoInventoryItem> hippo_items; // 0x40
	[ProtoMember(11)]
	public uint hippo_money; // 0x48

	// Methods

	// RVA: 0x3986240 Offset: 0x3986240 VA: 0x3986240
	public void .ctor() { }

	// RVA: 0x3986374 Offset: 0x3986374 VA: 0x3986374 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
