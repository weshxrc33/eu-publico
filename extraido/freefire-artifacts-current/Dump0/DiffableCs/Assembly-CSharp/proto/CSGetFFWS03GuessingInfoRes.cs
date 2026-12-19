// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetFFWS03GuessingInfoRes // TypeDefIndex: 8764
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
	public List<FFWS03GuessingEntry> guess_entries; // 0x38

	// Methods

	// RVA: 0x3CA13F0 Offset: 0x3CA13F0 VA: 0x3CA13F0
	public void .ctor() { }
}
