// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimFlame25BProgressRewardRes // TypeDefIndex: 9802
{

	// Fields
	[ProtoMember(1)]
	public ExchangeChangeData rewards; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public uint flame_level; // 0x20

	// Methods

	// RVA: 0x3DB39C8 Offset: 0x3DB39C8 VA: 0x3DB39C8
	public void .ctor() { }
}
