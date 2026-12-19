// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimEighthBCircleRewardRes // TypeDefIndex: 9659
{

	// Fields
	[ProtoMember(1)]
	public ExchangeChangeData rewards; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public uint cur_progress; // 0x20

	// Methods

	// RVA: 0x3DB072C Offset: 0x3DB072C VA: 0x3DB072C
	public void .ctor() { }
}
