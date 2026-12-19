// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimNB1ReSysProgressRewardRes // TypeDefIndex: 10111
{

	// Fields
	[ProtoMember(1)]
	public ExchangeChangeData rewards; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18

	// Methods

	// RVA: 0x3DBAA24 Offset: 0x3DBAA24 VA: 0x3DBAA24
	public void .ctor() { }
}
