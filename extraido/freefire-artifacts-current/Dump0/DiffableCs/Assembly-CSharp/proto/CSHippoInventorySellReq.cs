// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSHippoInventorySellReq // TypeDefIndex: 9609
{

	// Fields
	[ProtoMember(1)]
	public List<CSHippoInventorySellReq.SellInfo> sell_list; // 0x10

	// Methods

	// RVA: 0x3DAF908 Offset: 0x3DAF908 VA: 0x3DAF908
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class SellInfo // TypeDefIndex: 9608
{

	// Fields
	[ProtoMember(1)]
	public ulong inst_id; // 0x10
	[ProtoMember(2)]
	public uint amount; // 0x18
	[ProtoMember(3)]
	public EHippoInventory.EquipType equip_type; // 0x1C

	// Methods

	// RVA: 0x3DAF994 Offset: 0x3DAF994 VA: 0x3DAF994
	public void .ctor() { }
}
