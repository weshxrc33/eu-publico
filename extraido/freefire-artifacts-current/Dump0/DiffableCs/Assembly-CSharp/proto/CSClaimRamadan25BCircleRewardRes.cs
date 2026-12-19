// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimRamadan25BCircleRewardRes // TypeDefIndex: 9578
{

	// Fields
	[ProtoMember(1)]
	public ExchangeChangeData rewards; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public uint cur_progress; // 0x20

	// Methods

	// RVA: 0x3DAF080 Offset: 0x3DAF080 VA: 0x3DAF080
	public void .ctor() { }
}
