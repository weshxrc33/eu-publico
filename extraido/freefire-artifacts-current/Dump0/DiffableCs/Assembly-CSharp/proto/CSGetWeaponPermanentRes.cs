// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWeaponPermanentRes : IMessage // TypeDefIndex: 7822
{

	// Fields
	[ProtoMember(1)]
	public List<WeaponSkinPermanentDesc> weapon_skin_permanent; // 0x10
	[ProtoMember(2)]
	public List<WeaponPokedexDesc> weapon_pokedex; // 0x18
	[ProtoMember(3)]
	public List<WeaponSkinPermanentGoPosDesc> weapon_skin_permanent_go_pos; // 0x20

	// Methods

	// RVA: 0x3B9AC00 Offset: 0x3B9AC00 VA: 0x3B9AC00
	public void .ctor() { }

	// RVA: 0x3B9AD34 Offset: 0x3B9AD34 VA: 0x3B9AD34 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
