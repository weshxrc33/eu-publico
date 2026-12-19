// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class PrimePrivilegeDetail : IMessage // TypeDefIndex: 2418
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint prime_level; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] privilege_id_list; // 0x20
	[ProtoMember(4)]
	public int monthly_points; // 0x28
	[ProtoMember(5)]
	public int annually_points; // 0x2C
	[ProtoMember(6)]
	public int sum_points; // 0x30

	// Methods

	// RVA: 0x23162FC Offset: 0x23162FC VA: 0x23162FC
	public void .ctor() { }

	// RVA: 0x2316304 Offset: 0x2316304 VA: 0x2316304 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
