// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WeaponPowerSettingDesc : IMessage // TypeDefIndex: 10850
{

	// Fields
	[ProtoMember(1)]
	public uint weapon_num_limit; // 0x10
	[ProtoMember(2)]
	public uint active_increase_param; // 0x14
	[ProtoMember(3)]
	public uint weapon_exp_inherit_limit; // 0x18
	[ProtoMember(4)]
	public uint weapon_unlock_num; // 0x1C
	[ProtoMember(5)]
	public uint br_weapon_power_inherit_limit; // 0x20
	[ProtoMember(6)]
	public uint cs_weapon_power_inherit_limit; // 0x24

	// Methods

	// RVA: 0x40A784C Offset: 0x40A784C VA: 0x40A784C
	public void .ctor() { }

	// RVA: 0x40A7854 Offset: 0x40A7854 VA: 0x40A7854 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
