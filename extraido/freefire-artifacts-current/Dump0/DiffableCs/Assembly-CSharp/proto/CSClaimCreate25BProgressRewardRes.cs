// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimCreate25BProgressRewardRes // TypeDefIndex: 9598
{

	// Fields
	[ProtoMember(1)]
	public ExchangeChangeData rewards; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18

	// Methods

	// RVA: 0x3DAF4DC Offset: 0x3DAF4DC VA: 0x3DAF4DC
	public void .ctor() { }
}
