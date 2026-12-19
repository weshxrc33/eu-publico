// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PlayerCSPeakSeasonStats // TypeDefIndex: 7373
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint season_id; // 0x18
	[ProtoMember(3)]
	public uint games_played; // 0x1C
	[ProtoMember(4)]
	public uint wins; // 0x20
	[ProtoMember(5)]
	public uint kills; // 0x24
	[ProtoMember(6)]
	public uint deaths; // 0x28
	[ProtoMember(7)]
	public uint assists; // 0x2C
	[ProtoMember(8)]
	public uint damage; // 0x30
	[ProtoMember(9)]
	public uint triple_kills; // 0x34
	[ProtoMember(10)]
	public uint quadra_kills; // 0x38
	[ProtoMember(11)]
	public uint head_shot_kills; // 0x3C
	[ProtoMember(12)]
	public uint mvp_count; // 0x40
	[ProtoMember(13)]
	public uint double_kills; // 0x44
	[ProtoMember(14)]
	public uint knock_downs; // 0x48
	[ProtoMember(15)]
	public uint revivals; // 0x4C
	[ProtoMember(16)]
	public double rating_points; // 0x50
	[ProtoMember(17)]
	public CSPeakIconicWeaponInfo cs_peak_iconic_weapon_info; // 0x58

	// Methods

	// RVA: 0x3A91B08 Offset: 0x3A91B08 VA: 0x3A91B08
	public void .ctor() { }
}
