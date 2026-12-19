// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountLWHonorWinInfo // TypeDefIndex: 7460
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public ulong[] win_opponents; // 0x18

	// Methods

	// RVA: 0x3A93310 Offset: 0x3A93310 VA: 0x3A93310
	public void .ctor() { }
}
