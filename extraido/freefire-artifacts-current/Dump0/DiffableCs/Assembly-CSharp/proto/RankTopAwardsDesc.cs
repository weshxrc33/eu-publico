// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankTopAwardsDesc : IMessage // TypeDefIndex: 10375
{

	// Fields
	[ProtoMember(1)]
	public uint rank; // 0x10
	[ProtoMember(2)]
	public List<AwardDesc> season_awards; // 0x18
	[ProtoMember(3)]
	public uint rank_master_level; // 0x20

	// Methods

	// RVA: 0x3EBDC68 Offset: 0x3EBDC68 VA: 0x3EBDC68
	public void .ctor() { }

	// RVA: 0x3EBDCF4 Offset: 0x3EBDCF4 VA: 0x3EBDCF4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
