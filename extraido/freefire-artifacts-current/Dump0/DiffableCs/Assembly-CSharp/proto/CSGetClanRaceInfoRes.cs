// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetClanRaceInfoRes // TypeDefIndex: 7973
{

	// Fields
	[ProtoMember(2)]
	public uint stage; // 0x10
	[ProtoMember(3)]
	public bool is_open; // 0x14
	[ProtoMember(4)]
	public List<ClanRaceRewardsDesc> rewards; // 0x18
	[ProtoMember(5)]
	public uint race_point; // 0x20
	[ProtoMember(6)]
	public uint latest_race_week_id; // 0x24
	[ProtoMember(7)]
	public List<RaceAwardExchange> exchange_info; // 0x28
	[ProtoMember(10)]
	public ClanRaceOpenInfo clan_race_open_info; // 0x30

	// Methods

	// RVA: 0x3BA290C Offset: 0x3BA290C VA: 0x3BA290C
	public void .ctor() { }
}
