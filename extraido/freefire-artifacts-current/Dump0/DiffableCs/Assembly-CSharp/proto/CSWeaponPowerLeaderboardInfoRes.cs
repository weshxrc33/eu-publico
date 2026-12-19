// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSWeaponPowerLeaderboardInfoRes // TypeDefIndex: 9335
{

	// Fields
	[ProtoMember(1)]
	public uint area_id; // 0x10
	[ProtoMember(2)]
	public long choose_area_time; // 0x18
	[ProtoMember(3)]
	public List<WeaponPowerPlayerTitleInfo> titles; // 0x20
	[ProtoMember(4)]
	public List<WeaponPowerLeaderboardInfo> leaderboards; // 0x28

	// Methods

	// RVA: 0x3CB2660 Offset: 0x3CB2660 VA: 0x3CB2660
	public void .ctor() { }
}
