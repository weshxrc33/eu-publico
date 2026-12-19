// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BRRatingRankUpgradeDesc : IMessage // TypeDefIndex: 11034
{

	// Fields
	[ProtoMember(1)]
	public uint rank_bound; // 0x10
	[ProtoMember(2)]
	public uint gold_streak; // 0x14
	[ProtoMember(3)]
	public uint silver_streak; // 0x18
	[ProtoMember(4)]
	public uint extra_rank; // 0x1C
	[ProtoMember(5)]
	public uint rank_upgrade_cd; // 0x20

	// Methods

	// RVA: 0x40B06A8 Offset: 0x40B06A8 VA: 0x40B06A8
	public void .ctor() { }

	// RVA: 0x40B06B0 Offset: 0x40B06B0 VA: 0x40B06B0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
