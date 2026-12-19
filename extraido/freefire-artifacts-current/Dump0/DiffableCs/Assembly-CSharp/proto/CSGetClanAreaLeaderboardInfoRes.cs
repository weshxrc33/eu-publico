// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetClanAreaLeaderboardInfoRes // TypeDefIndex: 8034
{

	// Fields
	[ProtoMember(1)]
	public uint area_id; // 0x10
	[ProtoMember(2)]
	public long choose_area_time; // 0x18
	[ProtoMember(3)]
	public List<GuildWarPlayerTitleInfo> titles; // 0x20
	[ProtoMember(4)]
	public List<ClanAreaLeaderboardInfo> leaderboards; // 0x28
	[ProtoMember(5)]
	public bool area_id_delete; // 0x30

	// Methods

	// RVA: 0x3BA48B8 Offset: 0x3BA48B8 VA: 0x3BA48B8
	public void .ctor() { }
}
