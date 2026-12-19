// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WeaponPowerTitleRecordInfo // TypeDefIndex: 6997
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint leaderboard_type; // 0x18
	[ProtoMember(3)]
	public uint weapon_id; // 0x1C
	[ProtoMember(4)]
	public WeaponPowerTitleInfo best_title; // 0x20
	[ProtoMember(5)]
	public uint country_amount; // 0x28
	[ProtoMember(6)]
	public uint area_amount; // 0x2C
	[ProtoMember(7)]
	public uint city_amount; // 0x30
	[ProtoMember(8)]
	public uint season_id; // 0x34
	[ProtoMember(9)]
	public uint weapon_power; // 0x38
	[ProtoMember(10)]
	public uint weapon_headshot; // 0x3C
	[ProtoMember(11)]
	public uint weapon_kill; // 0x40

	// Methods

	// RVA: 0x3A8A610 Offset: 0x3A8A610 VA: 0x3A8A610
	public void .ctor() { }
}
