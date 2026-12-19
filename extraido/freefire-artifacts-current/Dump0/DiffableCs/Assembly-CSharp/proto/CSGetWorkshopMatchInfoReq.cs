// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWorkshopMatchInfoReq // TypeDefIndex: 8868
{

	// Fields
	[ProtoMember(1)]
	public uint player_cnt; // 0x10
	[ProtoMember(2)]
	public EWorkshop.MatchPoolType match_pool_type; // 0x14
	[ProtoMember(3)]
	public bool is_in_group; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public ulong[] member_ids; // 0x20

	// Methods

	// RVA: 0x3CA3200 Offset: 0x3CA3200 VA: 0x3CA3200
	public void .ctor() { }
}
