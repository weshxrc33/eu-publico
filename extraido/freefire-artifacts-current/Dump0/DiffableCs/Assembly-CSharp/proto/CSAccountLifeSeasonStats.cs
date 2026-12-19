// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSAccountLifeSeasonStats // TypeDefIndex: 8477
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint championship_type; // 0x18
	[ProtoMember(3)]
	public List<AccountSeasonStats> stats; // 0x20

	// Methods

	// RVA: 0x3C99A6C Offset: 0x3C99A6C VA: 0x3C99A6C
	public void .ctor() { }
}
