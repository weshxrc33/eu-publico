// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WeaponAwardInfo // TypeDefIndex: 9059
{

	// Fields
	[ProtoMember(1)]
	public uint weapon_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] awarded_level_list; // 0x18

	// Methods

	// RVA: 0x3CAAFC4 Offset: 0x3CAAFC4 VA: 0x3CAAFC4
	public void .ctor() { }
}
