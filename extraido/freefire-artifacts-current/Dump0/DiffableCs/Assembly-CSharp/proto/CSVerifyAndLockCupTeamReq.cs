// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSVerifyAndLockCupTeamReq // TypeDefIndex: 7743
{

	// Fields
	[ProtoMember(1)]
	public uint cup_type; // 0x10
	[ProtoMember(2)]
	public uint cup_id; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public ulong[] member_account_ids; // 0x18

	// Methods

	// RVA: 0x3A9A7F0 Offset: 0x3A9A7F0 VA: 0x3A9A7F0
	public void .ctor() { }
}
