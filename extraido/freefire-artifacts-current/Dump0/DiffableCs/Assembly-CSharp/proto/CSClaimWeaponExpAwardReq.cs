// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimWeaponExpAwardReq // TypeDefIndex: 9061
{

	// Fields
	[ProtoMember(1)]
	public uint weapon_id; // 0x10
	[ProtoMember(2)]
	public uint award_level; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] award_level_list; // 0x18

	// Methods

	// RVA: 0x3CAAFD4 Offset: 0x3CAAFD4 VA: 0x3CAAFD4
	public void .ctor() { }
}
