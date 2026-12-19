// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class WeaponExpUpdateInfo // TypeDefIndex: 1570
{

	// Fields
	[ProtoMember(1)]
	public uint weapon_id; // 0x10
	[ProtoMember(2)]
	public uint pre_exp; // 0x14
	[ProtoMember(3)]
	public uint added_exp; // 0x18
	[ProtoMember(4)]
	public bool has_entry_v2; // 0x1C

	// Methods

	// RVA: 0x2200684 Offset: 0x2200684 VA: 0x2200684
	public void .ctor() { }
}
