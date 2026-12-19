// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSChooseSlotsAndShowReq // TypeDefIndex: 7784
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] slots; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] shows; // 0x18
	[ProtoMember(3)]
	public ulong group_id; // 0x20
	[ProtoMember(4)]
	public ulong room_id; // 0x28
	[ProtoMember(5)]
	public List<PveSlotInfo> pve_slots; // 0x30
	[ProtoMember(6)]
	public List<WeaponSkinCustom> changed_weapon_skin_custom; // 0x38
	[ProtoMember(7)]
	public List<RandomSkinInfo> random_shows; // 0x40
	[ProtoMember(8)]
	public ulong shard_key; // 0x48
	[ProtoMember(9)]
	public uint game_mode; // 0x50

	// Methods

	// RVA: 0x3A9B844 Offset: 0x3A9B844 VA: 0x3A9B844
	public void .ctor() { }
}
