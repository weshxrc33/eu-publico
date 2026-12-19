// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimNB2ReSysProgressRewardRes // TypeDefIndex: 10131
{

	// Fields
	[ProtoMember(1)]
	public ExchangeChangeData rewards; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18

	// Methods

	// RVA: 0x3DBAE2C Offset: 0x3DBAE2C VA: 0x3DBAE2C
	public void .ctor() { }
}
