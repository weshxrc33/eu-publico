// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetGiftRankRewardRes // TypeDefIndex: 8362
{

	// Fields
	[ProtoMember(1)]
	public AwardDesc award; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] rewarded_list; // 0x18

	// Methods

	// RVA: 0x3C95B2C Offset: 0x3C95B2C VA: 0x3C95B2C
	public void .ctor() { }
}
