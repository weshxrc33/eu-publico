// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimEighthBProgressRewardRes // TypeDefIndex: 9655
{

	// Fields
	[ProtoMember(1)]
	public ExchangeChangeData rewards; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18

	// Methods

	// RVA: 0x3DB070C Offset: 0x3DB070C VA: 0x3DB070C
	public void .ctor() { }
}
