// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimTrea25BProgressRewardRes // TypeDefIndex: 9915
{

	// Fields
	[ProtoMember(1)]
	public ExchangeChangeData rewards; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18

	// Methods

	// RVA: 0x3DB5C6C Offset: 0x3DB5C6C VA: 0x3DB5C6C
	public void .ctor() { }
}
