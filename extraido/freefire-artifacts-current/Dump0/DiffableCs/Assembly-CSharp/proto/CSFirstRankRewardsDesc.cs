// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSFirstRankRewardsDesc : IMessage // TypeDefIndex: 10501
{

	// Fields
	[ProtoMember(1)]
	public uint rank_sort; // 0x10
	[ProtoMember(2)]
	public AwardDesc award; // 0x18

	// Methods

	// RVA: 0x3FB652C Offset: 0x3FB652C VA: 0x3FB652C
	public void .ctor() { }

	// RVA: 0x3FB6534 Offset: 0x3FB6534 VA: 0x3FB6534 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
