// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSChooseSlotsReq // TypeDefIndex: 7777
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] slots; // 0x10
	[ProtoMember(2)]
	public ulong group_id; // 0x18
	[ProtoMember(3)]
	public ulong room_id; // 0x20
	[ProtoMember(4)]
	public List<PveSlotInfo> pve_slots; // 0x28
	[ProtoMember(5)]
	public List<WeaponSkinCustom> changed_weapon_skin_custom; // 0x30
	[ProtoMember(6)]
	public ulong shard_key; // 0x38
	[ProtoMember(7)]
	public uint game_mode; // 0x40

	// Methods

	// RVA: 0x3A9AF14 Offset: 0x3A9AF14 VA: 0x3A9AF14
	public void .ctor() { }
}
