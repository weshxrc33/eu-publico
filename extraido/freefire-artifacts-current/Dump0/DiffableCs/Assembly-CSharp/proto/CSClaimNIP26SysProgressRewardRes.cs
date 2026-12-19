// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimNIP26SysProgressRewardRes // TypeDefIndex: 10194
{

	// Fields
	[ProtoMember(1)]
	public ExchangeChangeData rewards; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18

	// Methods

	// RVA: 0x3DBBCF4 Offset: 0x3DBBCF4 VA: 0x3DBBCF4
	public void .ctor() { }
}
