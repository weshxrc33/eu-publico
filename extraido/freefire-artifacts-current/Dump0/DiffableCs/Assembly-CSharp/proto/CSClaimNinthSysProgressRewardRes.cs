// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimNinthSysProgressRewardRes // TypeDefIndex: 10076
{

	// Fields
	[ProtoMember(1)]
	public ExchangeChangeData rewards; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18

	// Methods

	// RVA: 0x3DBA3D4 Offset: 0x3DBA3D4 VA: 0x3DBA3D4
	public void .ctor() { }
}
