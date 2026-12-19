// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetFollowsRes // TypeDefIndex: 8971
{

	// Fields
	[ProtoMember(1)]
	public List<AccountInfoBasic> follows; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public ulong[] pinned_creators; // 0x18

	// Methods

	// RVA: 0x3CA6288 Offset: 0x3CA6288 VA: 0x3CA6288
	public void .ctor() { }
}
