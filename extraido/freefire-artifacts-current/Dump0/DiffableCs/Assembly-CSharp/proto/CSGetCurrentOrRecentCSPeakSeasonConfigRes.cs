// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCurrentOrRecentCSPeakSeasonConfigRes : IMessage // TypeDefIndex: 9690
{

	// Fields
	[ProtoMember(1)]
	public CSPeakTournamentSeasonInfoDesc season_info; // 0x10
	[ProtoMember(2)]
	public List<CSPeakTournamentAwardDesc> season_award; // 0x18
	[ProtoMember(3)]
	public CSPeakTournamentEnergyParamDesc energy_param; // 0x20
	[ProtoMember(4)]
	public List<CSPeakTournamentCDNDesc> cdn_desc; // 0x28
	[ProtoMember(5)]
	public CSPeakTournamentPointCalParamDesc cal_param; // 0x30
	[ProtoMember(6)]
	public uint next_season_id; // 0x38
	[ProtoMember(7)]
	public List<CSPeakPreTeamPointDesc> pre_team_descs; // 0x40

	// Methods

	// RVA: 0x3DB0F5C Offset: 0x3DB0F5C VA: 0x3DB0F5C
	public void .ctor() { }

	// RVA: 0x3DB1090 Offset: 0x3DB1090 VA: 0x3DB1090 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
