// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSRandomClanListReq // TypeDefIndex: 7996
{

	// Fields
	[ProtoMember(1)]
	public EClan.ClanMainType clan_list_type; // 0x10
	[ProtoMember(2)]
	public uint area_id; // 0x14
	[ProtoMember(4)]
	public uint clan_level; // 0x18
	[ProtoMember(5, IsPacked = true)]
	public uint[] tags; // 0x20
	[ProtoMember(6)]
	public uint entry_type; // 0x28
	[ProtoMember(7)]
	public uint level; // 0x2C
	[ProtoMember(8)]
	public uint rank; // 0x30
	[ProtoMember(9)]
	public uint cs_rank; // 0x34

	// Methods

	// RVA: 0x3BA3298 Offset: 0x3BA3298 VA: 0x3BA3298
	public void .ctor() { }
}
