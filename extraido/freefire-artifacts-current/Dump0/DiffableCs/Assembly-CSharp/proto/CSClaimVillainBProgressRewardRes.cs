// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimVillainBProgressRewardRes // TypeDefIndex: 9281
{

	// Fields
	[ProtoMember(1)]
	public AwardData rewards; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18

	// Methods

	// RVA: 0x3CB0E30 Offset: 0x3CB0E30 VA: 0x3CB0E30
	public void .ctor() { }
}
