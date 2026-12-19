// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetFFWS2022BGuessingInfoRes // TypeDefIndex: 9226
{

	// Fields
	[ProtoMember(1)]
	public List<FFWSTeamInfoDesc> team_infos; // 0x10
	[ProtoMember(2)]
	public List<FFWSWeaponInfoDesc> weapon_info; // 0x18
	[ProtoMember(3)]
	public List<FFWSGuessingAwardDesc> awards; // 0x20
	[ProtoMember(4)]
	public List<FFWSTeamResultsDesc> team_results; // 0x28
	[ProtoMember(5)]
	public List<FFWSWeaponResultsDesc> weapon_results; // 0x30
	[ProtoMember(6)]
	public List<FFWS2022BGuessingEntry> guess_entries; // 0x38

	// Methods

	// RVA: 0x3CAFCE0 Offset: 0x3CAFCE0 VA: 0x3CAFCE0
	public void .ctor() { }
}
