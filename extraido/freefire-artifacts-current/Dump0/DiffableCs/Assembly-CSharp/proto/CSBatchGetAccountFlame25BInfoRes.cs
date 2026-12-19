// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSBatchGetAccountFlame25BInfoRes // TypeDefIndex: 9805
{

	// Fields
	[ProtoMember(1)]
	public List<CSBatchGetAccountFlame25BInfoRes.AccountFlame25BInfo> account_infos; // 0x10

	// Methods

	// RVA: 0x3DB39D8 Offset: 0x3DB39D8 VA: 0x3DB39D8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class AccountFlame25BInfo // TypeDefIndex: 9804
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public Flame25BPublicAccountInfo info; // 0x18

	// Methods

	// RVA: 0x3DB3A64 Offset: 0x3DB3A64 VA: 0x3DB3A64
	public void .ctor() { }
}
