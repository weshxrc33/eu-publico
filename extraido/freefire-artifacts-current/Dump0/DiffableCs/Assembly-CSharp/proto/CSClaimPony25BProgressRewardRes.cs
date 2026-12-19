// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimPony25BProgressRewardRes // TypeDefIndex: 9645
{

	// Fields
	[ProtoMember(1)]
	public ExchangeChangeData rewards; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18

	// Methods

	// RVA: 0x3DB0444 Offset: 0x3DB0444 VA: 0x3DB0444
	public void .ctor() { }
}
