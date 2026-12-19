// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSHippoInventoryRepairReq // TypeDefIndex: 9614
{

	// Fields
	[ProtoMember(1)]
	public List<CSHippoInventoryRepairReq.RepairInfo> repair_list; // 0x10
	[ProtoMember(2)]
	public ulong group_id; // 0x18
	[ProtoMember(3)]
	public ulong room_id; // 0x20

	// Methods

	// RVA: 0x3DAFABC Offset: 0x3DAFABC VA: 0x3DAFABC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class RepairInfo // TypeDefIndex: 9613
{

	// Fields
	[ProtoMember(1)]
	public ulong inst_id; // 0x10
	[ProtoMember(2)]
	public uint cost_money; // 0x18
	[ProtoMember(3)]
	public EHippoInventory.EquipType equip_type; // 0x1C

	// Methods

	// RVA: 0x3DAFB48 Offset: 0x3DAFB48 VA: 0x3DAFB48
	public void .ctor() { }
}
