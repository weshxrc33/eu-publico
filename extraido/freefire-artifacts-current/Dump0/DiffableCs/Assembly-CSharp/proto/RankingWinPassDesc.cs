// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankingWinPassDesc : IMessage // TypeDefIndex: 10797
{

	// Fields
	[ProtoMember(1)]
	public uint season_start; // 0x10
	[ProtoMember(2)]
	public uint season_end; // 0x14
	[ProtoMember(3)]
	public uint stage; // 0x18
	[ProtoMember(4)]
	public uint progress; // 0x1C
	[ProtoMember(5)]
	public List<AwardDesc> awards; // 0x20
	[ProtoMember(6)]
	public ERanking.WinPassType type; // 0x28
	[ProtoMember(7)]
	public bool pre_show; // 0x2C
	[ProtoMember(8)]
	public uint win_rank_rate; // 0x30

	// Methods

	// RVA: 0x3FC30BC Offset: 0x3FC30BC VA: 0x3FC30BC
	public void .ctor() { }

	// RVA: 0x3FC3148 Offset: 0x3FC3148 VA: 0x3FC3148 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
