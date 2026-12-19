// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BRFirstRankRewardsDesc : IMessage // TypeDefIndex: 10378
{

	// Fields
	[ProtoMember(1)]
	public uint rank_sort; // 0x10
	[ProtoMember(2)]
	public AwardDesc award; // 0x18

	// Methods

	// RVA: 0x3EBE5CC Offset: 0x3EBE5CC VA: 0x3EBE5CC
	public void .ctor() { }

	// RVA: 0x3EBE5D4 Offset: 0x3EBE5D4 VA: 0x3EBE5D4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
