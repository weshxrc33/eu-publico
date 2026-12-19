// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetChampionshipConfigRes // TypeDefIndex: 8470
{

	// Fields
	[ProtoMember(1)]
	public ChampionshipOpenInfoDesc open_info; // 0x10
	[ProtoMember(2)]
	public List<ChampionshipScoreRewardDesc> reward_infos; // 0x18
	[ProtoMember(3)]
	public ChampionshipSettingDesc setting_info; // 0x20

	// Methods

	// RVA: 0x3C9992C Offset: 0x3C9992C VA: 0x3C9992C
	public void .ctor() { }
}
