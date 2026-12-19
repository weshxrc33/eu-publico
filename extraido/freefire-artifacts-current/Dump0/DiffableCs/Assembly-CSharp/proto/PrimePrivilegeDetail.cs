// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PrimePrivilegeDetail : IMessage // TypeDefIndex: 7364
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint prime_level; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public List<EPrime.PrivilegeID> privilege_id_list; // 0x20
	[ProtoMember(4)]
	public int monthly_points; // 0x28
	[ProtoMember(5)]
	public int annually_points; // 0x2C
	[ProtoMember(6)]
	public int sum_points; // 0x30
	[ProtoMember(7)]
	public uint sharee_remain_times; // 0x34

	// Methods

	// RVA: 0x3A9177C Offset: 0x3A9177C VA: 0x3A9177C
	public void .ctor() { }

	// RVA: 0x3A91808 Offset: 0x3A91808 VA: 0x3A91808 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
