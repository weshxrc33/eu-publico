// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSEquipSkillReq // TypeDefIndex: 8055
{

	// Fields
	[ProtoMember(1)]
	public uint avatar_id; // 0x10
	[ProtoMember(2)]
	public uint slot_id; // 0x14
	[ProtoMember(3)]
	public uint skill_id; // 0x18
	[ProtoMember(4)]
	public ulong group_id; // 0x20
	[ProtoMember(5)]
	public ulong room_id; // 0x28
	[ProtoMember(6)]
	public EProfile.EquipSource equip_source; // 0x30

	// Methods

	// RVA: 0x3BA53F8 Offset: 0x3BA53F8 VA: 0x3BA53F8
	public void .ctor() { }
}
