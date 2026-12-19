// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetAccountWeaponExpInfoRes // TypeDefIndex: 9057
{

	// Fields
	[ProtoMember(1)]
	public List<WeaponExpInfo> weapon_exp_info_list; // 0x10
	[ProtoMember(2)]
	public List<WeaponAwardInfo> weapon_award_info_list; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] pinned_weapons; // 0x20
	[ProtoMember(4)]
	public List<WeaponExpRank> weapon_exp_rank_list; // 0x28

	// Methods

	// RVA: 0x3CAAE88 Offset: 0x3CAAE88 VA: 0x3CAAE88
	public void .ctor() { }
}
