// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AvatarSkillSlot : IMessage // TypeDefIndex: 6642
{

	// Fields
	[ProtoMember(1)]
	public uint slot_id; // 0x10
	[ProtoMember(2)]
	public uint skill_id; // 0x14
	[ProtoMember(3)]
	public EProfile.EquipSource equip_source; // 0x18

	// Methods

	// RVA: 0x3A83004 Offset: 0x3A83004 VA: 0x3A83004
	public void .ctor() { }

	// RVA: 0x3A8300C Offset: 0x3A8300C VA: 0x3A8300C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
