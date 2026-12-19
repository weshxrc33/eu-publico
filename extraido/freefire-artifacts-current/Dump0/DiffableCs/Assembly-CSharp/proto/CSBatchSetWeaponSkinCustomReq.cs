// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSBatchSetWeaponSkinCustomReq // TypeDefIndex: 7848
{

	// Fields
	[ProtoMember(1)]
	public List<CSSetWeaponSkinCustomReq> skin_custom; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] slots; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] shows; // 0x20
	[ProtoMember(4)]
	public ulong group_id; // 0x28
	[ProtoMember(5)]
	public ulong room_id; // 0x30
	[ProtoMember(6)]
	public List<PveSlotInfo> pve_slots; // 0x38
	[ProtoMember(7)]
	public ulong shard_key; // 0x40
	[ProtoMember(8)]
	public uint game_mode; // 0x48

	// Methods

	// RVA: 0x3B9B6C4 Offset: 0x3B9B6C4 VA: 0x3B9B6C4
	public void .ctor() { }
}
