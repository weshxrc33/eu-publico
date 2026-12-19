// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetHippoInventoryDescRes // TypeDefIndex: 9602
{

	// Fields
	[ProtoMember(1)]
	public List<HippoWarehouseLevelDesc> warehouse_levels; // 0x10
	[ProtoMember(2)]
	public List<HippoStoreDesc> stores; // 0x18
	[ProtoMember(3)]
	public uint default_bag_capacity; // 0x20
	[ProtoMember(4)]
	public uint default_safebox_capacity; // 0x24
	[ProtoMember(5)]
	public List<HippoValueLimitDesc> value_limit_list; // 0x28
	[ProtoMember(6)]
	public uint free_buy_allow_value; // 0x30
	[ProtoMember(7)]
	public uint free_buy_max_value; // 0x34

	// Methods

	// RVA: 0x3DAF4FC Offset: 0x3DAF4FC VA: 0x3DAF4FC
	public void .ctor() { }
}
