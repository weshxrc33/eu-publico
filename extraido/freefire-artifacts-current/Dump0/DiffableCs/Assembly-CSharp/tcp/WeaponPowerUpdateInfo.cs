// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class WeaponPowerUpdateInfo // TypeDefIndex: 2464
{

	// Fields
	[ProtoMember(1)]
	public uint weapon_id; // 0x10
	[ProtoMember(2)]
	public uint pre_power; // 0x14
	[ProtoMember(3)]
	public int delta_power; // 0x18
	public string WeaponName; // 0x20

	// Methods

	// RVA: 0x2317674 Offset: 0x2317674 VA: 0x2317674
	public void .ctor() { }

	// RVA: 0x23176D4 Offset: 0x23176D4 VA: 0x23176D4
	private void OnConstructor() { }
}
