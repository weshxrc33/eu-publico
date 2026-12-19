// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSBPClaimExpFromFriendsRes // TypeDefIndex: 8279
{

	// Fields
	[ProtoMember(1)]
	public uint claimed_exp; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public ulong[] claimed_account_ids; // 0x18

	// Methods

	// RVA: 0x3BB09B8 Offset: 0x3BB09B8 VA: 0x3BB09B8
	public void .ctor() { }
}
