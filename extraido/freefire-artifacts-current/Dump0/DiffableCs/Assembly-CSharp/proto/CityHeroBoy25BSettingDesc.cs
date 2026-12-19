// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CityHeroBoy25BSettingDesc // TypeDefIndex: 10941
{

	// Fields
	[ProtoMember(1)]
	public uint share_activity_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] egg_activity_ids; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] pre_egg_activity_ids; // 0x20
	[ProtoMember(4)]
	public uint egg_activity_end_hour; // 0x28

	// Methods

	// RVA: 0x40ACCC4 Offset: 0x40ACCC4 VA: 0x40ACCC4
	public void .ctor() { }
}
