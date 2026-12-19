// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WeaponSkinCustom : IMessage // TypeDefIndex: 6781
{

	// Fields
	[ProtoMember(1)]
	public uint weapon_id; // 0x10
	[ProtoMember(2)]
	public uint unique_id; // 0x14
	[ProtoMember(3)]
	public uint skin_id; // 0x18
	[ProtoMember(4)]
	public uint power_id; // 0x1C
	[ProtoMember(5)]
	public uint skill_id; // 0x20
	[ProtoMember(6)]
	public bool is_selected; // 0x24
	[ProtoMember(7, IsPacked = true)]
	public uint[] random_skin_ids; // 0x28
	public bool hasCustomed; // 0x30

	// Methods

	// RVA: 0x3A87494 Offset: 0x3A87494 VA: 0x3A87494
	public void .ctor() { }

	// RVA: 0x3A8749C Offset: 0x3A8749C VA: 0x3A8749C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
