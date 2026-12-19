// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class HippoInventoryChangeInfo // TypeDefIndex: 7355
{

	// Fields
	[ProtoMember(1)]
	public HippoInventoryChangeInfo.Type type; // 0x10
	[ProtoMember(10)]
	public EHippoInventory.EquipType item_equip_type; // 0x14
	[ProtoMember(11)]
	public HippoInventoryEquipItem item; // 0x18
	[ProtoMember(12)]
	public ulong del_item_inst_id; // 0x20
	[ProtoMember(13)]
	public int money_delta; // 0x28
	[ProtoMember(14)]
	public uint money; // 0x2C
	[ProtoMember(15)]
	public uint safe_box_level; // 0x30
	[ProtoMember(16)]
	public uint warehouse_level; // 0x34
	[ProtoMember(17)]
	public uint store_id; // 0x38
	[ProtoMember(18)]
	public uint store_purchase_amount; // 0x3C
	[ProtoMember(19)]
	public uint weight; // 0x40
	[ProtoMember(20)]
	public EHippoInventory.VirtualParamType virtual_param_type; // 0x44
	[ProtoMember(21)]
	public uint virtual_param_val; // 0x48

	// Methods

	// RVA: 0x3A91148 Offset: 0x3A91148 VA: 0x3A91148
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Type // TypeDefIndex: 7354
{

	// Fields
	public int value__; // 0x0
	public const HippoInventoryChangeInfo.Type None = 0;
	public const HippoInventoryChangeInfo.Type Item = 1;
	public const HippoInventoryChangeInfo.Type DelItem = 2;
	public const HippoInventoryChangeInfo.Type Money = 3;
	public const HippoInventoryChangeInfo.Type SafeBoxLevel = 4;
	public const HippoInventoryChangeInfo.Type WarehouseLevel = 5;
	public const HippoInventoryChangeInfo.Type StorePurchase = 6;
	public const HippoInventoryChangeInfo.Type BagWeight = 7;
	public const HippoInventoryChangeInfo.Type SafeBoxWeight = 8;
	public const HippoInventoryChangeInfo.Type WarehouseWeight = 9;
	public const HippoInventoryChangeInfo.Type VirtualParam = 10;
}
