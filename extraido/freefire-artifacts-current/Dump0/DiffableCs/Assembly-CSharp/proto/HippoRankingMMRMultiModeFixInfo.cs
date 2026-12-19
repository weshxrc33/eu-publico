// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class HippoRankingMMRMultiModeFixInfo // TypeDefIndex: 7285
{

	// Fields
	[ProtoMember(1)]
	public uint rank_type; // 0x10
	[ProtoMember(2)]
	public uint other_rank_mmr_start; // 0x14
	[ProtoMember(3)]
	public uint other_rank_mmr_end; // 0x18
	[ProtoMember(4)]
	public int mmr_delta; // 0x1C
	[ProtoMember(5)]
	public uint difficulty; // 0x20

	// Methods

	// RVA: 0x3A8FA14 Offset: 0x3A8FA14 VA: 0x3A8FA14
	public void .ctor() { }
}
