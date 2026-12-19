// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class HippoInventoryGSEnterInfo : IMessage // TypeDefIndex: 2411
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

	// RVA: 0x23158CC Offset: 0x23158CC VA: 0x23158CC
	public void .ctor() { }

	// RVA: 0x23159AC Offset: 0x23159AC VA: 0x23159AC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
