// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSRankTopAwardsDesc : IMessage // TypeDefIndex: 10497
{

	// Fields
	[ProtoMember(1)]
	public uint rank; // 0x10
	[ProtoMember(2)]
	public List<AwardDesc> season_awards; // 0x18
	[ProtoMember(3)]
	public uint rank_master_level; // 0x20

	// Methods

	// RVA: 0x3FB5F14 Offset: 0x3FB5F14 VA: 0x3FB5F14
	public void .ctor() { }

	// RVA: 0x3FB5FA0 Offset: 0x3FB5FA0 VA: 0x3FB5FA0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
