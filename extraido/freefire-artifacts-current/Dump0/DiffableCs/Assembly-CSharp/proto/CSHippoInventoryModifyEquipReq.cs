// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSHippoInventoryModifyEquipReq // TypeDefIndex: 9618
{

	// Fields
	[ProtoMember(1)]
	public List<CSHippoInventoryModifyEquipReq.ModifyInfo> modify_list; // 0x10
	[ProtoMember(2)]
	public ulong group_id; // 0x18
	[ProtoMember(3)]
	public ulong room_id; // 0x20

	// Methods

	// RVA: 0x3DAFBDC Offset: 0x3DAFBDC VA: 0x3DAFBDC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class ModifyInfo // TypeDefIndex: 9617
{

	// Fields
	[ProtoMember(1)]
	public CSHippoInventoryModifyEquipReq.ModifyInfo.Type type; // 0x10
	[ProtoMember(11)]
	public EHippoInventory.EquipType moveto_src_equip_type; // 0x14
	[ProtoMember(12)]
	public ulong moveto_src_inst_id; // 0x18
	[ProtoMember(13)]
	public uint moveto_src_item_id; // 0x20
	[ProtoMember(14)]
	public EHippoInventory.EquipType moveto_dst_equip_type; // 0x24
	[ProtoMember(15)]
	public uint moveto_dst_slot; // 0x28
	[ProtoMember(16)]
	public uint moveto_amount; // 0x2C
	[ProtoMember(21)]
	public EHippoInventory.EquipType attachment_equip_src_equip_type; // 0x30
	[ProtoMember(22)]
	public ulong attachment_equip_src_inst_id; // 0x38
	[ProtoMember(23)]
	public EHippoInventory.EquipType attachment_equip_dst_equip_type; // 0x40
	[ProtoMember(24)]
	public ulong attachment_equip_dst_inst_id; // 0x48
	[ProtoMember(25)]
	public uint attachment_equip_dst_slot; // 0x50
	[ProtoMember(26)]
	public uint attachment_equip_src_item_id; // 0x54
	[ProtoMember(31)]
	public EHippoInventory.EquipType attachment_unequip_src_equip_type; // 0x58
	[ProtoMember(32)]
	public ulong attachment_unequip_src_inst_id; // 0x60
	[ProtoMember(33)]
	public uint attachment_unequip_src_slot; // 0x68
	[ProtoMember(34)]
	public EHippoInventory.EquipType attachment_unequip_dst_equip_type; // 0x6C
	[ProtoMember(41)]
	public EHippoInventory.EquipType attachment_move_src_equip_type; // 0x70
	[ProtoMember(42)]
	public ulong attachment_move_src_inst_id; // 0x78
	[ProtoMember(43)]
	public uint attachment_move_src_slot; // 0x80
	[ProtoMember(44)]
	public EHippoInventory.EquipType attachment_move_dst_equip_type; // 0x84
	[ProtoMember(45)]
	public ulong attachment_move_dst_inst_id; // 0x88
	[ProtoMember(46)]
	public uint attachment_move_dst_slot; // 0x90
	[ProtoMember(51)]
	public uint purchases_store_id; // 0x94
	[ProtoMember(52)]
	public uint purchases_amount; // 0x98
	[ProtoMember(53)]
	public bool purchases_free_buy; // 0x9C

	// Methods

	// RVA: 0x3DAFC68 Offset: 0x3DAFC68 VA: 0x3DAFC68
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Type // TypeDefIndex: 9616
{

	// Fields
	public int value__; // 0x0
	public const CSHippoInventoryModifyEquipReq.ModifyInfo.Type MoveTo = 0;
	public const CSHippoInventoryModifyEquipReq.ModifyInfo.Type AttachmentEquip = 1;
	public const CSHippoInventoryModifyEquipReq.ModifyInfo.Type AttachmentUnEquip = 2;
	public const CSHippoInventoryModifyEquipReq.ModifyInfo.Type AttachmentMove = 3;
	public const CSHippoInventoryModifyEquipReq.ModifyInfo.Type Purchases = 4;
}
