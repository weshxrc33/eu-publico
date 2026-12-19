// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class HippoInventoryGSEnterInfo // TypeDefIndex: 7351
{

	// Fields
	[ProtoMember(1)]
	public uint enter_gs_version; // 0x10
	[ProtoMember(2)]
	public List<HippoInventoryEquipItem> equip_items; // 0x18
	[ProtoMember(3)]
	public uint safe_box_level; // 0x20
	[ProtoMember(4)]
	public uint warehouse_level; // 0x24
	[ProtoMember(5)]
	public uint equip_slot_price; // 0x28
	[ProtoMember(6)]
	public uint total_price; // 0x2C
	[ProtoMember(7)]
	public List<HippoInventoryVirtualParam> virtual_params; // 0x30
	[ProtoMember(8)]
	public uint data_flags; // 0x38
	[ProtoMember(9)]
	public uint in_gs_unlock_ts; // 0x3C

	// Methods

	// RVA: 0x3A90FD4 Offset: 0x3A90FD4 VA: 0x3A90FD4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum DataFlag // TypeDefIndex: 7350
{

	// Fields
	public int value__; // 0x0
	public const HippoInventoryGSEnterInfo.DataFlag None = 0;
	public const HippoInventoryGSEnterInfo.DataFlag Success = 1;
	public const HippoInventoryGSEnterInfo.DataFlag InGameServer = 2;
	public const HippoInventoryGSEnterInfo.DataFlag BagFull = 4;
}
