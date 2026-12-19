// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class WeaponSkinCustom // TypeDefIndex: 2366
{

	// Fields
	[ProtoMember(1)]
	public uint weapon_id; // 0x10
	[ProtoMember(2)]
	public uint unique_id; // 0x14
	[ProtoMember(3)]
	public uint skin_id; // 0x18
	[ProtoMember(4)]
	public uint power_id; // 0x1C
	[ProtoMember(5)]
	public uint skill_id; // 0x20
	[ProtoMember(6, IsPacked = true)]
	public uint[] random_skin_ids; // 0x28

	// Methods

	// RVA: 0x2313B7C Offset: 0x2313B7C VA: 0x2313B7C
	public void .ctor() { }
}
