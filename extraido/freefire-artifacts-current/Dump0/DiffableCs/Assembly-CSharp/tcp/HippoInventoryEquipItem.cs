// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class HippoInventoryEquipItem : IMessage // TypeDefIndex: 2409
{

	// Fields
	[ProtoMember(1)]
	public uint equip_type; // 0x10
	[ProtoMember(2)]
	public uint equip_slot; // 0x14
	[ProtoMember(3)]
	public HippoInventoryItem item; // 0x18

	// Methods

	// RVA: 0x2315690 Offset: 0x2315690 VA: 0x2315690
	public void .ctor() { }

	// RVA: 0x2315698 Offset: 0x2315698 VA: 0x2315698 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
