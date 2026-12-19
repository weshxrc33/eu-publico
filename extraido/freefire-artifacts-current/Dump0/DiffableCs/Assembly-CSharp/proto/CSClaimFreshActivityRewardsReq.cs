// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimFreshActivityRewardsReq // TypeDefIndex: 8501
{

	// Fields
	[ProtoMember(2)]
	public bool is_daily; // 0x10
	[ProtoMember(3, IsPacked = true)]
	public uint[] activity_ids; // 0x18

	// Methods

	// RVA: 0x3C9A1BC Offset: 0x3C9A1BC VA: 0x3C9A1BC
	public void .ctor() { }
}
