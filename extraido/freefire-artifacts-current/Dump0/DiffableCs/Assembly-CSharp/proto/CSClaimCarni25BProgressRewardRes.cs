// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimCarni25BProgressRewardRes // TypeDefIndex: 9895
{

	// Fields
	[ProtoMember(1)]
	public ExchangeChangeData rewards; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18

	// Methods

	// RVA: 0x3DB5670 Offset: 0x3DB5670 VA: 0x3DB5670
	public void .ctor() { }
}
