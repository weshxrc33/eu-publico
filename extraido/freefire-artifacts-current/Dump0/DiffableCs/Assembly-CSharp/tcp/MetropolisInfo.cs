// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class MetropolisInfo // TypeDefIndex: 2367
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] weapon_ids; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] vehicle_ids; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] flight_ids; // 0x20
	[ProtoMember(4)]
	public uint used_bonus_times; // 0x28

	// Methods

	// RVA: 0x2313B84 Offset: 0x2313B84 VA: 0x2313B84
	public void .ctor() { }
}
