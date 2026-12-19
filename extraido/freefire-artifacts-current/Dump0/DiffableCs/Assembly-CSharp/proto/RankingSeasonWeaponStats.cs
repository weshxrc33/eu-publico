// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankingSeasonWeaponStats // TypeDefIndex: 7253
{

	// Fields
	[ProtoMember(1)]
	public uint weapon_id; // 0x10
	[ProtoMember(2)]
	public uint use_times; // 0x14
	[ProtoMember(7)]
	public WeaponPowerTitleInfo title; // 0x18
	[ProtoMember(8)]
	public uint total_damage; // 0x20
	[ProtoMember(9)]
	public uint total_kills; // 0x24
	[ProtoMember(10)]
	public ERanking.SeasonReplayWeaponTag tag; // 0x28
	[ProtoMember(11)]
	public uint tag_value; // 0x2C

	// Methods

	// RVA: 0x3A8ED88 Offset: 0x3A8ED88 VA: 0x3A8ED88
	public void .ctor() { }
}
