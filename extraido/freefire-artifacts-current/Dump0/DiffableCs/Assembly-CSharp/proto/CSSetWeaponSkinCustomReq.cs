// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSetWeaponSkinCustomReq // TypeDefIndex: 7847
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
	public uint[] slots; // 0x28
	[ProtoMember(8, IsPacked = true)]
	public uint[] shows; // 0x30
	[ProtoMember(9)]
	public ulong group_id; // 0x38
	[ProtoMember(10)]
	public ulong room_id; // 0x40
	[ProtoMember(11)]
	public List<PveSlotInfo> pve_slots; // 0x48
	[ProtoMember(12, IsPacked = true)]
	public uint[] random_skin_ids; // 0x50
	[ProtoMember(13)]
	public ulong shard_key; // 0x58
	[ProtoMember(14)]
	public uint game_mode; // 0x60

	// Methods

	// RVA: 0x3B9B638 Offset: 0x3B9B638 VA: 0x3B9B638
	public void .ctor() { }
}
