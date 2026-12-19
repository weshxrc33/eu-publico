// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimGlooWorldProgressRewardRes // TypeDefIndex: 9480
{

	// Fields
	[ProtoMember(1)]
	public ExchangeChangeData rewards; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18

	// Methods

	// RVA: 0x3DACAF0 Offset: 0x3DACAF0 VA: 0x3DACAF0
	public void .ctor() { }
}
