// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCSPeakSeasonInfoRes // TypeDefIndex: 9689
{

	// Fields
	[ProtoMember(1)]
	public CSPeakTournamentSeasonInfoDesc season_info; // 0x10
	[ProtoMember(2)]
	public List<CSPeakTournamentAwardDesc> season_award; // 0x18
	[ProtoMember(3)]
	public CSPeakTournamentEnergyParamDesc energy_param; // 0x20

	// Methods

	// RVA: 0x3DB0ED0 Offset: 0x3DB0ED0 VA: 0x3DB0ED0
	public void .ctor() { }
}
