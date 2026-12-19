// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FFWSWeaponInfoDesc // TypeDefIndex: 10624
{

	// Fields
	[ProtoMember(1)]
	public uint weapon_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string weapon_icon; // 0x18
	[ProtoMember(3)]
	public uint weight; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string weapon_name; // 0x28

	// Methods

	// RVA: 0x3FBB604 Offset: 0x3FBB604 VA: 0x3FBB604
	public void .ctor() { }
}
