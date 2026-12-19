// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimBM26SysProgressRewardRes // TypeDefIndex: 10082
{

	// Fields
	[ProtoMember(1)]
	public ExchangeChangeData rewards; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18

	// Methods

	// RVA: 0x3DBA488 Offset: 0x3DBA488 VA: 0x3DBA488
	public void .ctor() { }
}
