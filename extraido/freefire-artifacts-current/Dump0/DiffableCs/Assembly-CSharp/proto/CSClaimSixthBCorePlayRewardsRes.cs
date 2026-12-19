// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimSixthBCorePlayRewardsRes // TypeDefIndex: 8670
{

	// Fields
	[ProtoMember(1)]
	public AwardData rewards; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_box_progress; // 0x18

	// Methods

	// RVA: 0x3C9F784 Offset: 0x3C9F784 VA: 0x3C9F784
	public void .ctor() { }
}
