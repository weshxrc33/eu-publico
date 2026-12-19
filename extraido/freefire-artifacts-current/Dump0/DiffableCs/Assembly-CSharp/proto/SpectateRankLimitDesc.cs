// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SpectateRankLimitDesc : IMessage // TypeDefIndex: 10893
{

	// Fields
	[ProtoMember(1)]
	public uint match_mode; // 0x10
	[ProtoMember(2)]
	public uint rank; // 0x14
	[ProtoMember(3)]
	public uint rank_sort_id; // 0x18
	[ProtoMember(4)]
	public uint level_limit; // 0x1C
	[ProtoMember(5)]
	public uint limit_rank_sort_id; // 0x20

	// Methods

	// RVA: 0x40AA060 Offset: 0x40AA060 VA: 0x40AA060
	public void .ctor() { }

	// RVA: 0x40AA068 Offset: 0x40AA068 VA: 0x40AA068 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
