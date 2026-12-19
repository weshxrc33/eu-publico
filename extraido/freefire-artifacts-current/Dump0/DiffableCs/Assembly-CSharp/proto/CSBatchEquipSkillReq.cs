// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSBatchEquipSkillReq // TypeDefIndex: 8057
{

	// Fields
	[ProtoMember(1)]
	public uint avatar_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] slot_ids; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] skill_ids; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public List<EProfile.EquipSource> equip_sources; // 0x28
	[ProtoMember(5)]
	public ulong group_id; // 0x30
	[ProtoMember(6)]
	public ulong room_id; // 0x38

	// Methods

	// RVA: 0x3BA548C Offset: 0x3BA548C VA: 0x3BA548C
	public void .ctor() { }
}
