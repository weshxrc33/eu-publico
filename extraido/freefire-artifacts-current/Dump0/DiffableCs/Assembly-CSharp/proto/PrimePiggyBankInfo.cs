// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PrimePiggyBankInfo // TypeDefIndex: 7366
{

	// Fields
	[ProtoMember(1)]
	public uint t_month; // 0x10
	[ProtoMember(2)]
	public EPrime.PiggyBankState state; // 0x14
	[ProtoMember(3)]
	public uint real_gem_spend; // 0x18
	[ProtoMember(4)]
	public uint balance; // 0x1C
	[ProtoMember(5)]
	public long expire_time; // 0x20
	[ProtoMember(6, IsPacked = true)]
	public uint[] received_ids; // 0x28

	// Methods

	// RVA: 0x3A919F8 Offset: 0x3A919F8 VA: 0x3A919F8
	public void .ctor() { }
}
