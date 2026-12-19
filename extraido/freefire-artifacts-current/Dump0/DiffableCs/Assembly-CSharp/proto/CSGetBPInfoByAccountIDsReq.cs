// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetBPInfoByAccountIDsReq // TypeDefIndex: 8270
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public ulong[] account_ids; // 0x10
	[ProtoMember(2)]
	public bool need_share_exp_info; // 0x18

	// Methods

	// RVA: 0x3BB07B8 Offset: 0x3BB07B8 VA: 0x3BB07B8
	public void .ctor() { }
}
