// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class HippoInventoryEquipItem // TypeDefIndex: 7349
{

	// Fields
	[ProtoMember(1)]
	public EHippoInventory.EquipType equip_type; // 0x10
	[ProtoMember(2)]
	public uint equip_slot; // 0x14
	[ProtoMember(3)]
	public HippoInventoryItem item; // 0x18

	// Methods

	// RVA: 0x3A90FCC Offset: 0x3A90FCC VA: 0x3A90FCC
	public void .ctor() { }
}
