// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WeaponPowerSwitchDesc : IMessage // TypeDefIndex: 10851
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint match_mode; // 0x14
	[ProtoMember(3)]
	public uint id_weapon_skin; // 0x18
	[ProtoMember(4)]
	public uint type; // 0x1C

	// Methods

	// RVA: 0x40A794C Offset: 0x40A794C VA: 0x40A794C
	public void .ctor() { }

	// RVA: 0x40A7954 Offset: 0x40A7954 VA: 0x40A7954 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
