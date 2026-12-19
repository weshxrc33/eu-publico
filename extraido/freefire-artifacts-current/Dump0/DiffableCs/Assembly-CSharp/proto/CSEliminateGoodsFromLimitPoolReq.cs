// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSEliminateGoodsFromLimitPoolReq // TypeDefIndex: 8217
{

	// Fields
	[ProtoMember(1)]
	public uint lottery_id; // 0x10
	[ProtoMember(2)]
	public uint lottery_sub_id; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] eliminated_goods; // 0x18

	// Methods

	// RVA: 0x3BAB44C Offset: 0x3BAB44C VA: 0x3BAB44C
	public void .ctor() { }
}
