// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimSF50BProgressRewardRes // TypeDefIndex: 9710
{

	// Fields
	[ProtoMember(1)]
	public ExchangeChangeData rewards; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18

	// Methods

	// RVA: 0x3DB1E1C Offset: 0x3DB1E1C VA: 0x3DB1E1C
	public void .ctor() { }
}
