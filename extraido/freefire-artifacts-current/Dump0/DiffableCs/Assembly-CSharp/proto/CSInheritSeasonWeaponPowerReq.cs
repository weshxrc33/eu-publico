// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSInheritSeasonWeaponPowerReq // TypeDefIndex: 9341
{

	// Fields
	[ProtoMember(1)]
	public uint match_mode; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] weapon_id_list; // 0x18

	// Methods

	// RVA: 0x3CB296C Offset: 0x3CB296C VA: 0x3CB296C
	public void .ctor() { }
}
