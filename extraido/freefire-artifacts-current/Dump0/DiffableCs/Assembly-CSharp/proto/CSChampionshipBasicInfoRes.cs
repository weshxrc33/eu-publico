// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSChampionshipBasicInfoRes : IMessage // TypeDefIndex: 8459
{

	// Fields
	[ProtoMember(1)]
	public List<ChampionshipOpenInfoDesc> open_infos; // 0x10
	[ProtoMember(4)]
	public uint limited_level; // 0x18
	[ProtoMember(5)]
	public uint limited_rank; // 0x1C
	[ProtoMember(6)]
	public List<ChampionshipScoreRewardDesc> reward_infos; // 0x20
	[ProtoMember(7)]
	public List<ChampionshipSettingDesc> setting_infos; // 0x28
	[ProtoMember(8)]
	public List<ChampionshipScoreBaseDesc> score_bases; // 0x30
	[ProtoMember(10)]
	public List<ChampionshipNameOverwriteDesc> name_overwrite_infos; // 0x38
	[ProtoMember(11)]
	public List<ChampionshipTeamDesc> team_settings; // 0x40
	[ProtoMember(12)]
	public bool isInBlacklist; // 0x48
	[ProtoMember(13)]
	public uint upper_limited_level; // 0x4C
	[ProtoMember(14)]
	public uint upper_limited_rank; // 0x50

	// Methods

	// RVA: 0x3C98B6C Offset: 0x3C98B6C VA: 0x3C98B6C
	public void .ctor() { }

	// RVA: 0x3C98D8C Offset: 0x3C98D8C VA: 0x3C98D8C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
