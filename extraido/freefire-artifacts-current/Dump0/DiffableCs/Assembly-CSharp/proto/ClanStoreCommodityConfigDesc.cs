// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClanStoreCommodityConfigDesc : IMessage // TypeDefIndex: 10419
{

	// Fields
	[ProtoMember(1)]
	public uint store_id; // 0x10
	[ProtoMember(2)]
	public uint commodity_id; // 0x14
	[ProtoMember(3)]
	public uint clan_level; // 0x18
	[ProtoMember(4)]
	public uint limited_purchase_times; // 0x1C
	[ProtoMember(5)]
	public uint commodity_group; // 0x20
	[ProtoMember(6)]
	public uint commodity_group_sort; // 0x24

	// Methods

	// RVA: 0x3EC3BBC Offset: 0x3EC3BBC VA: 0x3EC3BBC
	public void .ctor() { }

	// RVA: 0x3EC3BC4 Offset: 0x3EC3BC4 VA: 0x3EC3BC4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
