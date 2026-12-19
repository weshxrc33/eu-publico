// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetAccountWeaponPowerTitleRecordRes // TypeDefIndex: 9345
{

	// Fields
	[ProtoMember(1)]
	public WeaponPowerTitleRecords records; // 0x10
	[ProtoMember(2)]
	public List<WeaponExpInfo> weapon_exp_info_list; // 0x18
	[ProtoMember(3)]
	public SelectedItems items; // 0x20
	[ProtoMember(4)]
	public List<WeaponAwardInfo> weapon_award_info_list; // 0x28

	// Methods

	// RVA: 0x3CB2A10 Offset: 0x3CB2A10 VA: 0x3CB2A10
	public void .ctor() { }
}
