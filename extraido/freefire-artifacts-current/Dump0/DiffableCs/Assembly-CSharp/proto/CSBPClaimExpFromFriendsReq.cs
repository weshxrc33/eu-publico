// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSBPClaimExpFromFriendsReq // TypeDefIndex: 8278
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public ulong[] friend_account_ids; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] friend_tags; // 0x18
	[ProtoMember(3)]
	public uint friend_num; // 0x20

	// Methods

	// RVA: 0x3BB09B0 Offset: 0x3BB09B0 VA: 0x3BB09B0
	public void .ctor() { }
}
