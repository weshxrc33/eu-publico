// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimChaos24BProgressRewardRes // TypeDefIndex: 9388
{

	// Fields
	[ProtoMember(1)]
	public ExchangeChangeData rewards; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18

	// Methods

	// RVA: 0x3CB3F18 Offset: 0x3CB3F18 VA: 0x3CB3F18
	public void .ctor() { }
}
