// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetHippoInventoryAccountInfoRes // TypeDefIndex: 9604
{

	// Fields
	[ProtoMember(1)]
	public List<HippoInventoryEquipItem> items; // 0x10
	[ProtoMember(2)]
	public List<HippoInventoryStorePurchase> store_purchases; // 0x18
	[ProtoMember(3)]
	public uint money; // 0x20
	[ProtoMember(4)]
	public uint safe_box_level; // 0x24
	[ProtoMember(5)]
	public uint warehouse_level; // 0x28
	[ProtoMember(6)]
	public uint bag_weight; // 0x2C
	[ProtoMember(7)]
	public uint safe_box_weight; // 0x30
	[ProtoMember(8)]
	public uint warehouse_weight; // 0x34
	[ProtoMember(9)]
	public List<HippoInventoryVirtualParam> virtual_params; // 0x38

	// Methods

	// RVA: 0x3DAF6B4 Offset: 0x3DAF6B4 VA: 0x3DAF6B4
	public void .ctor() { }
}
