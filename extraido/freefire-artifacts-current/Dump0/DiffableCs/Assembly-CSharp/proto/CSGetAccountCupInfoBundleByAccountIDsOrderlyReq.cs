// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetAccountCupInfoBundleByAccountIDsOrderlyReq // TypeDefIndex: 7713
{

	// Fields
	[ProtoMember(1)]
	public uint cup_type; // 0x10
	[ProtoMember(2)]
	public uint cup_id; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public ulong[] account_ids; // 0x18
	[ProtoMember(4)]
	public bool need_team_info; // 0x20

	// Methods

	// RVA: 0x3A9A2FC Offset: 0x3A9A2FC VA: 0x3A9A2FC
	public void .ctor() { }
}
