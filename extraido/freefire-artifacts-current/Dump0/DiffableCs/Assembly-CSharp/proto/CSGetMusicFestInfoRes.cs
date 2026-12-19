// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetMusicFestInfoRes // TypeDefIndex: 8814
{

	// Fields
	[ProtoMember(1)]
	public List<MusicFestPuzzleDetail> puzzles; // 0x10
	[ProtoMember(2)]
	public List<MusicFestTradeRecord> unreceived_tokens; // 0x18
	[ProtoMember(3)]
	public MusicFestRewardsInfo rewards_info; // 0x20
	[ProtoMember(4)]
	public uint send_cnt; // 0x28

	// Methods

	// RVA: 0x3CA22A4 Offset: 0x3CA22A4 VA: 0x3CA22A4
	public void .ctor() { }
}
