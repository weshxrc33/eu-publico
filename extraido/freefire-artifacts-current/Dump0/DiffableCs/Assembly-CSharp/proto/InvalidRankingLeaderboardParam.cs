// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class InvalidRankingLeaderboardParam : IMessage // TypeDefIndex: 10376
{

	// Fields
	[ProtoMember(1)]
	public uint games_played; // 0x10
	[ProtoMember(2)]
	public float KD; // 0x14
	[ProtoMember(3)]
	public float win_rate; // 0x18
	[ProtoMember(4)]
	public uint min_games; // 0x1C
	[ProtoMember(5)]
	public float combine_KD; // 0x20
	[ProtoMember(6)]
	public float combine_Headshot; // 0x24
	[ProtoMember(7)]
	public uint min_rank; // 0x28
	[ProtoMember(8)]
	public uint min_rank_sort_id; // 0x2C
	[ProtoMember(9)]
	public uint new_sorting_season_id; // 0x30

	// Methods

	// RVA: 0x3EBDF1C Offset: 0x3EBDF1C VA: 0x3EBDF1C
	public void .ctor() { }

	// RVA: 0x3EBDF24 Offset: 0x3EBDF24 VA: 0x3EBDF24 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
