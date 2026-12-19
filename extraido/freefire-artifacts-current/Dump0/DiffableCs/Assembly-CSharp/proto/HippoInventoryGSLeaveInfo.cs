// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class HippoInventoryGSLeaveInfo // TypeDefIndex: 7352
{

	// Fields
	[ProtoMember(1)]
	public uint enter_gs_version; // 0x10
	[ProtoMember(2)]
	public List<HippoInventoryEquipItem> equip_items; // 0x18
	[ProtoMember(3)]
	public int money_delta; // 0x20

	// Methods

	// RVA: 0x3A910B4 Offset: 0x3A910B4 VA: 0x3A910B4
	public void .ctor() { }
}
